using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.Installers
{
    /// <summary>The Installer Studio engine found on this computer: its program and the folder its own code is in.</summary>
    public sealed record InstallerEngineInfo(string Exe, string AppRoot, string Version, string FoundBy);

    /// <summary>
    /// The installer builder's link to Installer Studio. Monitoring Tools never carries or downloads Installer Studio: it
    /// finds the copy installed on this computer and runs its engine without its window (Electron's ELECTRON_RUN_AS_NODE),
    /// through a small bridge script of its own that prints one JSON object per line. Every project read and written, every
    /// build, install test and conversion is the engine's own, so the results are exactly what Installer Studio produces.
    /// </summary>
    public static class InstallerEngine
    {
        /// <summary>For tests: answers Find instead of the real search.</summary>
        internal static Func<InstallerEngineInfo> FindOverride;
        /// <summary>For tests: runs the bridge with a different command (for example node and a checkout of the engine).</summary>
        internal static Func<InstallerEngineInfo, string> HostOverride;

        private static string LocalAppData => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        /// <summary>Where Installer Studio's own installer puts it: a Squirrel install under the user's local app data.</summary>
        public static string SquirrelRoot => Path.Combine(LocalAppData, "InstallerStudioApp");

        /// <summary>The engine, or null when Installer Studio is not on this computer.</summary>
        public static InstallerEngineInfo Find()
        {
            if (FindOverride != null) return FindOverride();
            var chosen = Settings.Current.InstallerStudioPath;
            if (!string.IsNullOrWhiteSpace(chosen))
            {
                var e = FromExe(chosen, "the program you chose");
                if (e != null) return e;
            }
            try
            {
                if (Directory.Exists(SquirrelRoot))
                {
                    foreach (var dir in Directory.GetDirectories(SquirrelRoot, "app-*").OrderByDescending(d => ParseVersion(Path.GetFileName(d).Substring(4))))
                    {
                        var e = FromExe(Path.Combine(dir, "InstallerStudio.exe"), "its installer");
                        if (e != null) return e;
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return null;
        }

        /// <summary>The engine behind a chosen InstallerStudio.exe, or null when that is not one.</summary>
        public static InstallerEngineInfo FromExe(string exe, string foundBy)
        {
            if (string.IsNullOrWhiteSpace(exe) || !File.Exists(exe)) return null;
            var dir = Path.GetDirectoryName(Path.GetFullPath(exe));
            // Squirrel's stub sits beside the app-* folders: follow it to the newest real copy.
            if (!File.Exists(Path.Combine(dir, "resources", "app.asar")) && !Directory.Exists(Path.Combine(dir, "resources", "app")))
            {
                var app = Directory.Exists(dir) ? Directory.GetDirectories(dir, "app-*").OrderByDescending(d => ParseVersion(Path.GetFileName(d).Substring(4))).FirstOrDefault() : null;
                if (app == null) return null;
                return FromExe(Path.Combine(app, Path.GetFileName(exe)), foundBy);
            }
            var root = File.Exists(Path.Combine(dir, "resources", "app.asar")) ? Path.Combine(dir, "resources", "app.asar") : Path.Combine(dir, "resources", "app");
            string version = null;
            try { version = FileVersionInfo.GetVersionInfo(exe).ProductVersion; } catch { }
            var folder = Path.GetFileName(dir);
            if (folder.StartsWith("app-", StringComparison.OrdinalIgnoreCase)) version = folder.Substring(4);
            return new InstallerEngineInfo(Path.GetFullPath(exe), root, string.IsNullOrWhiteSpace(version) ? "unknown version" : version.Trim(), foundBy);
        }

        private static Version ParseVersion(string s) => Version.TryParse(s, out var v) ? v : new Version(0, 0);

        // -------------------------------------------------------------- the bridge

        /// <summary>The bridge script, written once per build of the app beside the app's other data.</summary>
        public static string BridgeFile()
        {
            var asm = typeof(InstallerEngine).Assembly;
            using var s = asm.GetManifestResourceStream("installers/installer-bridge.js") ?? throw new InvalidOperationException("The installer bridge is missing from this build.");
            using var r = new StreamReader(s, Encoding.UTF8);
            var text = r.ReadToEnd();
            var tag = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).Substring(0, 12).ToLowerInvariant();
            var dir = Path.Combine(Settings.DataDir, "installer-builder");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, "installer-bridge-" + tag + ".js");
            if (!File.Exists(file)) File.WriteAllText(file, text, new UTF8Encoding(false));
            return file;
        }

        /// <summary>One line the bridge printed.</summary>
        public sealed class Line
        {
            public string Type { get; init; }
            public JsonElement Json { get; init; }
            public string Text(string name) => Json.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
            public long Number(string name) => Json.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt64() : 0;
        }

        /// <summary>
        /// Runs one engine operation and returns its result line. Every other line goes to <paramref name="onLine"/> as it
        /// arrives. An error line, a missing result or a non-zero exit throws with the engine's own words.
        /// </summary>
        public static async Task<JsonElement> RunAsync(InstallerEngineInfo e, string op, IEnumerable<string> args = null, string stdin = null, Action<Line> onLine = null, CancellationToken ct = default)
        {
            if (e == null) throw new InvalidOperationException("Installer Studio is not installed on this computer.");
            var psi = new ProcessStartInfo(HostOverride?.Invoke(e) ?? e.Exe)
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
            };
            psi.Environment["ELECTRON_RUN_AS_NODE"] = "1";
            psi.ArgumentList.Add(BridgeFile());
            psi.ArgumentList.Add(e.AppRoot);
            psi.ArgumentList.Add(op);
            foreach (var a in args ?? Array.Empty<string>()) psi.ArgumentList.Add(a ?? "");

            using var p = new Process { StartInfo = psi };
            p.Start();
            using var reg = ct.Register(() => { try { if (!p.HasExited) p.Kill(entireProcessTree: true); } catch { } });
            await p.StandardInput.WriteAsync(stdin ?? "");
            p.StandardInput.Close();
            var errTask = p.StandardError.ReadToEndAsync();
            JsonElement? result = null; string error = null;
            string raw;
            while ((raw = await p.StandardOutput.ReadLineAsync()) != null)
            {
                if (raw.Length == 0 || raw[0] != '{') continue;
                JsonElement json;
                try { using var doc = JsonDocument.Parse(raw); json = doc.RootElement.Clone(); } catch (JsonException) { continue; }
                var type = json.TryGetProperty("type", out var t) ? t.GetString() : "";
                if (type == "result") result = json;
                else if (type == "error") error = json.TryGetProperty("error", out var m) ? m.GetString() : "The engine stopped.";
                else onLine?.Invoke(new Line { Type = type, Json = json });
            }
            await p.WaitForExitAsync(CancellationToken.None);
            var stderr = await errTask;
            ct.ThrowIfCancellationRequested();
            if (error != null) throw new InstallerEngineException(error);
            if (result == null) throw new InstallerEngineException(string.IsNullOrWhiteSpace(stderr) ? "The engine gave no answer (exit code " + p.ExitCode + ")." : LastLines(stderr, 6));
            return result.Value;
        }

        private static string LastLines(string text, int n) => string.Join(Environment.NewLine, text.Replace("\r", "").Split('\n').Where(l => l.Trim().Length > 0).TakeLast(n));
    }

    /// <summary>The engine refused or failed, in its own words.</summary>
    public sealed class InstallerEngineException : Exception
    {
        public InstallerEngineException(string message) : base(message) { }
    }
}
