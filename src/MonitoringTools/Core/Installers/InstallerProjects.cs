using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.Installers
{
    /// <summary>One installer format the engine builds.</summary>
    public sealed record InstallerTarget(string Id, string Label, string Tool, string Output, bool Installable);

    /// <summary>
    /// Installer projects: where new ones go, the recent list, and creating, loading, saving and converting through the
    /// engine. A project is kept as the engine's own JSON, so fields this app does not edit (custom page layouts, the
    /// settings page) survive every save untouched.
    /// </summary>
    public static class InstallerProjects
    {
        public static readonly IReadOnlyList<InstallerTarget> Targets = new[]
        {
            new InstallerTarget("inno", "Inno Setup", "inno", "{0}-inno-setup.exe", true),
            new InstallerTarget("nsis", "NSIS", "nsis", "{0}-nsis-setup.exe", true),
            new InstallerTarget("wix", "WiX MSI", "wix", "{0}.msi", true),
            new InstallerTarget("sfx", "7-Zip self-extractor", "sevenzip", "{0}-portable.exe", false),
            new InstallerTarget("zip", "Portable zip", "sevenzip", "{0}-portable.zip", false),
            new InstallerTarget("squirrel", "Squirrel.Windows", "squirrel", "Setup.exe, RELEASES and the full .nupkg", true),
        };

        public static string Root
        {
            get { var d = Path.Combine(Settings.DataDir, "installer-builder", "projects"); Directory.CreateDirectory(d); return d; }
        }

        private static string RecentFile => Path.Combine(Settings.DataDir, "installer-builder", "recent.json");

        /// <summary>Project files opened or made here, newest first, that still exist.</summary>
        public static List<string> Recent()
        {
            try
            {
                if (!File.Exists(RecentFile)) return new List<string>();
                return (JsonSerializer.Deserialize<List<string>>(File.ReadAllText(RecentFile)) ?? new List<string>()).Where(File.Exists).ToList();
            }
            catch (Exception) { return new List<string>(); }
        }

        public static void Remember(string file)
        {
            var list = Recent();
            list.RemoveAll(f => string.Equals(f, file, StringComparison.OrdinalIgnoreCase));
            list.Insert(0, Path.GetFullPath(file));
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(RecentFile));
                File.WriteAllText(RecentFile, JsonSerializer.Serialize(list.Take(20).ToList()));
            }
            catch (IOException) { }
            Settings.Current.InstallerLastProject = file;
        }

        /// <summary>Letters and digits only, as the engine names its outputs.</summary>
        public static string Slug(string s)
        {
            var t = new string((s ?? "").Where(char.IsLetterOrDigit).ToArray());
            return t.Length == 0 ? "App" : t;
        }

        /// <summary>A new project file in its own folder under the projects folder, never over an existing one.</summary>
        public static string NewFilePath(string name)
        {
            var slug = Slug(name);
            var dir = Path.Combine(Root, slug);
            for (int i = 2; Directory.Exists(dir); i++) dir = Path.Combine(Root, slug + "-" + i);
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, slug + ".isproj.json");
        }

        /// <summary>The output file name a target writes, from the project's name and version.</summary>
        public static string OutputName(JsonObject p, InstallerTarget t)
        {
            var custom = Str(p, "outputName");
            var b = custom.Length > 0 ? custom : Slug(Str(p, "name")) + "-" + Str(p, "version");
            return t.Output.Contains("{0}") ? string.Format(t.Output, b) : t.Output;
        }

        // -------------------------------------------------------------- reading and writing fields

        public static string Str(JsonObject o, string key) => o?[key] is JsonValue v && v.TryGetValue<string>(out var s) ? s : "";
        public static bool Bool(JsonObject o, string key) => o?[key] is JsonValue v && v.TryGetValue<bool>(out var b) && b;
        public static JsonObject Obj(JsonObject o, string key)
        {
            if (o[key] is JsonObject x) return x;
            var n = new JsonObject(); o[key] = n; return n;
        }
        public static JsonArray Arr(JsonObject o, string key)
        {
            if (o[key] is JsonArray x) return x;
            var n = new JsonArray(); o[key] = n; return n;
        }

        // -------------------------------------------------------------- engine operations

        public static async Task<(JsonObject Project, List<string> Errors)> LoadAsync(InstallerEngineInfo e, string file, CancellationToken ct = default)
        {
            var r = await InstallerEngine.RunAsync(e, "load", new[] { file }, ct: ct);
            return Parse(r);
        }

        public static async Task<(JsonObject Project, List<string> Errors)> SaveAsync(InstallerEngineInfo e, string file, JsonObject p, CancellationToken ct = default)
        {
            var r = await InstallerEngine.RunAsync(e, "save", new[] { file }, p.ToJsonString(), ct: ct);
            return Parse(r);
        }

        private static (JsonObject, List<string>) Parse(JsonElement r)
        {
            var project = JsonNode.Parse(r.GetProperty("project").GetRawText()) as JsonObject;
            var errors = r.TryGetProperty("errors", out var es) && es.ValueKind == JsonValueKind.Array ? es.EnumerateArray().Select(x => x.GetString()).ToList() : new List<string>();
            return (project, errors);
        }

        /// <summary>A project for an app folder: the folder is the payload, and the engine guesses the main program.</summary>
        public static async Task<string> NewFromFolderAsync(InstallerEngineInfo e, string folder, CancellationToken ct = default)
        {
            var name = Path.GetFileName(folder.TrimEnd('\\', '/'));
            var guess = await InstallerEngine.RunAsync(e, "guess", new[] { folder, name }, ct: ct);
            var main = guess.TryGetProperty("mainExe", out var m) ? m.GetString() ?? "" : "";
            var (product, version, publisher) = Describe(main.Length > 0 ? Path.Combine(folder, main) : null, name);
            var init = new JsonObject
            {
                ["name"] = product, ["version"] = version, ["publisher"] = publisher, ["mainExe"] = main,
                ["payload"] = new JsonArray(new JsonObject { ["source"] = Path.GetFullPath(folder), ["dest"] = "" }),
            };
            return await CreateAsync(e, product, init, ct);
        }

        /// <summary>A project for a single program: the program is the payload and the main program.</summary>
        public static async Task<string> NewFromProgramAsync(InstallerEngineInfo e, string exe, CancellationToken ct = default)
        {
            var (product, version, publisher) = Describe(exe, Path.GetFileNameWithoutExtension(exe));
            var init = new JsonObject
            {
                ["name"] = product, ["version"] = version, ["publisher"] = publisher, ["mainExe"] = Path.GetFileName(exe),
                ["payload"] = new JsonArray(new JsonObject { ["source"] = Path.GetFullPath(exe), ["dest"] = "" }),
            };
            return await CreateAsync(e, product, init, ct);
        }

        private static async Task<string> CreateAsync(InstallerEngineInfo e, string name, JsonObject init, CancellationToken ct)
        {
            var file = NewFilePath(name);
            await InstallerEngine.RunAsync(e, "new", new[] { file }, init.ToJsonString(), ct: ct);
            Remember(file);
            return file;
        }

        /// <summary>Name, version and publisher from a program's own version information, with safe fallbacks.</summary>
        internal static (string Name, string Version, string Publisher) Describe(string exe, string fallbackName)
        {
            string name = fallbackName, version = "1.0.0", publisher = Environment.UserName;
            try
            {
                if (exe != null && File.Exists(exe))
                {
                    var v = FileVersionInfo.GetVersionInfo(exe);
                    if (!string.IsNullOrWhiteSpace(v.ProductName)) name = v.ProductName.Trim();
                    if (v.ProductMajorPart + v.ProductMinorPart + v.ProductBuildPart > 0) version = v.ProductMajorPart + "." + v.ProductMinorPart + "." + v.ProductBuildPart;
                    if (!string.IsNullOrWhiteSpace(v.CompanyName)) publisher = v.CompanyName.Trim();
                }
            }
            catch (Exception) { }
            // The engine refuses names a file name cannot hold; keep only what it accepts.
            string Clean(string s, string fb) { var t = new string((s ?? "").Where(c => c >= ' ' && "<>:\"/\\|?*".IndexOf(c) < 0).ToArray()).Trim(); return t.Length == 0 ? fb : (t.Length > 80 ? t.Substring(0, 80) : t); }
            return (Clean(name, "My App"), version, Clean(publisher, "Publisher"));
        }

        /// <summary>Converts an existing installer into a project, through the engine's readers. The installer is never run
        /// unless <paramref name="capture"/> is on, which installs it for this user into a throwaway folder and removes it.</summary>
        public static async Task<(string ProjectFile, JsonElement Report)> ConvertAsync(InstallerEngineInfo e, string installer, bool capture, Action<string> log, CancellationToken ct = default)
        {
            // The engine makes its own folder, named after the app it reads, inside an empty one.
            var outDir = Path.Combine(Root, "converted", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(outDir);
            var args = new List<string> { installer, outDir };
            if (capture) args.Add("capture");
            var r = await InstallerEngine.RunAsync(e, "convert", args, onLine: l => { var t = l.Text("line"); if (t != null) log?.Invoke(t); }, ct: ct);
            var file = r.GetProperty("projectFile").GetString();
            Remember(file);
            return (file, r.GetProperty("report").Clone());
        }
    }
}
