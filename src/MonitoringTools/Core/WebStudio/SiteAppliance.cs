using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>The appliance image settings kept with the project.</summary>
    public sealed class ApplianceSettings
    {
        /// <summary>Lower-case host name of the device, on the network and in Tailscale; empty uses the project's name.</summary>
        public string Device { get; set; } = "";
        public int LoginPort { get; set; } = 8099;
        public int SizeMb { get; set; } = 4096;
        public bool Raw { get; set; } = true;
        public bool Vhdx { get; set; } = true;
        public bool Qcow2 { get; set; } = true;
    }

    /// <summary>One image file the appliance build wrote, with its SHA-256 sum from the build's SHA256SUMS.</summary>
    public sealed class ApplianceFile
    {
        public string Path, Sha256;
        public long Bytes;
    }

    /// <summary>
    /// Builds a bootable appliance image of a web studio project with Docker: the site's image, Tailscale and the private
    /// network sign-in page, saved and assembled into a minimal system by the appliance kit (shipped inside the app), then
    /// booted in QEMU inside Docker. The files are handed over only after the site and the sign-in page answered there.
    /// No password, key or token goes into the image.
    /// </summary>
    public static class SiteAppliance
    {
        public static readonly string[] StageNames = { "Build the site image", "Save the three images", "Assemble the system", "Write the image files", "Test boot and check health", "Ready" };
        public const string TailscaleImage = "tailscale/tailscale:stable";
        private static readonly Regex DeviceRx = new Regex("^[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?$");

        public static string DeviceOf(SiteProject p)
        {
            var d = (p.Appliance?.Device ?? "").Trim().ToLowerInvariant();
            return d.Length > 0 ? d : SiteGenerator.Slug(p.Name);
        }

        /// <summary>Null when the settings can be built; otherwise what to change.</summary>
        public static string Validate(SiteProject p)
        {
            var a = p.Appliance ?? new ApplianceSettings();
            if (!DeviceRx.IsMatch(DeviceOf(p))) return "The device name uses lower-case letters, digits and dashes, and starts and ends with a letter or digit.";
            if (a.LoginPort < 1 || a.LoginPort > 65535) return "The sign-in page port is a number from 1 to 65535.";
            if (a.LoginPort == p.Port) return "The sign-in page needs its own port, not the site's port " + p.Port + ".";
            if (a.SizeMb < 2048 || a.SizeMb > 65536) return "The disk size is from 2 GB to 64 GB.";
            if (!a.Raw && !a.Vhdx && !a.Qcow2) return "Choose at least one image format.";
            return null;
        }

        public static string FormatsOf(ApplianceSettings a) =>
            string.Join(",", new[] { a.Raw ? "img" : null, a.Vhdx ? "vhdx" : null, a.Qcow2 ? "qcow2" : null }.Where(x => x != null));

        public static string FolderOf(SiteProject p, int version) => Path.Combine(SiteStore.FolderOf(p), "appliance", "v" + version);
        public static string OutName(SiteProject p) => SiteGenerator.Slug(p.Name) + "-" + p.Version;

        // -------------------------------------------------------------- the kit inside the app

        /// <summary>The kit files embedded in the app, by their path inside the kit.</summary>
        public static IReadOnlyDictionary<string, string> KitFiles()
        {
            var asm = Assembly.GetExecutingAssembly();
            var files = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var name in asm.GetManifestResourceNames().Where(n => n.StartsWith("appliance/", StringComparison.Ordinal)))
            {
                using var s = asm.GetManifestResourceStream(name);
                using var r = new StreamReader(s, Encoding.UTF8);
                files[name.Substring("appliance/".Length).Replace('\\', '/')] = r.ReadToEnd();
            }
            return files;
        }

        /// <summary>Writes the kit into a folder with Unix line endings, which the shell scripts and the server's tools need.</summary>
        public static void WriteKit(string folder)
        {
            foreach (var (rel, text) in KitFiles())
            {
                if (rel == "README.md" || rel.EndsWith("/README.md", StringComparison.Ordinal)) continue;
                var path = Path.Combine(folder, rel.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, text.Replace("\r\n", "\n"), new UTF8Encoding(false));
            }
        }

        /// <summary>A short fingerprint of the kit, so its images are rebuilt only when the kit changes.</summary>
        public static string KitTag()
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var all = string.Join("\n", KitFiles().OrderBy(k => k.Key, StringComparer.Ordinal).Select(k => k.Key + "\n" + k.Value.Replace("\r\n", "\n")));
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(all))).Substring(0, 12).ToLowerInvariant();
        }

        public static string SiteImage(SiteProject p) => "monitoring-tools-site-" + SiteGenerator.Slug(p.Name) + ":" + p.Version;
        public static string SignInImage(string tag) => "monitoring-tools-sign-in:" + tag;
        public static string KitImage(string tag) => "monitoring-tools-appliance-kit:" + tag;

        private static string Yaml(string s) => (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ").Replace("\r", "");

        /// <summary>The Compose file started at boot, from the kit's template: only images, names and ports are filled in.</summary>
        public static string Compose(SiteProject p, string kitTag)
        {
            var template = KitFiles().TryGetValue("kit/compose.template.yaml", out var t) ? t : throw new InvalidOperationException("The appliance kit is missing from this build.");
            return template.Replace("\r\n", "\n")
                .Replace("{{SITE_IMAGE}}", SiteImage(p))
                .Replace("{{TAILSCALE_IMAGE}}", TailscaleImage)
                .Replace("{{LOGIN_IMAGE}}", SignInImage(kitTag))
                .Replace("{{APP_NAME}}", Yaml(string.IsNullOrWhiteSpace(p.Title) ? p.Name : p.Title))
                .Replace("{{APP_PORT}}", p.Port.ToString())
                .Replace("{{LOGIN_PORT}}", (p.Appliance?.LoginPort ?? 8099).ToString())
                .Replace("{{DEVICE}}", DeviceOf(p));
        }

        // -------------------------------------------------------------- the build

        /// <summary>
        /// Builds and boot-tests the appliance image of the project. Progress goes to <paramref name="stage"/> and every
        /// output line to <paramref name="log"/>. Returns the deployment record; <paramref name="files"/> gets the image
        /// files only when the test boot passed.
        /// </summary>
        public static async Task<SiteDeployment> BuildAsync(SiteProject p, Action<int, string> stage, Action<string> log, List<ApplianceFile> files, CancellationToken ct)
        {
            var started = DateTime.Now;
            var rec = new SiteDeployment { Version = p.Version, Target = SiteDeploy.Appliance, At = started };
            p.Appliance ??= new ApplianceSettings();
            var bad = Validate(p);
            if (bad != null) return Fail(rec, started, bad);
            var root = FolderOf(p, p.Version);
            var kit = Path.Combine(root, "kit"); var input = Path.Combine(root, "in"); var output = Path.Combine(root, "out"); var site = Path.Combine(SiteStore.FolderOf(p), "build");
            int at = 0;
            try
            {
                foreach (var d in new[] { input, output }) { if (Directory.Exists(d)) Directory.Delete(d, true); Directory.CreateDirectory(d); }
                WriteKit(kit);
                var tag = KitTag();
                var name = OutName(p);

                stage(at = 0, "running");
                SiteStore.SaveVersion(p);
                SiteStore.Export(p, site);
                if (await Docker("build -t " + SiteImage(p) + " .", site, log, ct) != 0) return Failed(rec, started, stage, at, "The site image did not build. The log above says why.");
                if (await Docker("build -t " + SignInImage(tag) + " .", Path.Combine(kit, "kit", "tailscale-login"), log, ct) != 0) return Failed(rec, started, stage, at, "The sign-in page image did not build. The log above says why.");
                if (await Docker("pull " + TailscaleImage, root, log, ct) != 0) return Failed(rec, started, stage, at, "The Tailscale image could not be downloaded. Check the internet connection and try again.");
                if (await Docker("build -t " + KitImage(tag) + " .", Path.Combine(kit, "kit"), log, ct) != 0) return Failed(rec, started, stage, at, "The appliance kit did not build. The log above says why.");
                stage(at, "done");

                stage(at = 1, "running");
                File.WriteAllText(Path.Combine(input, "compose.yaml"), Compose(p, tag), new UTF8Encoding(false));
                if (await Docker("save -o \"" + Path.Combine(input, "images.tar") + "\" " + SiteImage(p) + " " + TailscaleImage + " " + SignInImage(tag), root, log, ct) != 0)
                    return Failed(rec, started, stage, at, "The images could not be saved for the appliance.");
                log("images  " + new FileInfo(Path.Combine(input, "images.tar")).Length / (1024 * 1024) + " MB saved");
                stage(at, "done");

                stage(at = 2, "running");
                var a = p.Appliance;
                var env = "-e OUT_NAME=" + name + " -e DEVICE=" + DeviceOf(p) + " -e VERSION=" + p.Version + " -e APP_PORT=" + p.Port + " -e LOGIN_PORT=" + a.LoginPort + " -e SIZE_MB=" + a.SizeMb + " -e FORMATS=" + FormatsOf(a);
                // the "write" lines mark the switch from assembling to writing the files
                bool writing = false;
                int code = await Docker("run --rm -v \"" + input + ":/in:ro\" -v \"" + output + ":/out\" " + env + " " + KitImage(tag), root, line =>
                {
                    log(line);
                    if (!writing && line.Contains("  write ")) { writing = true; stage(2, "done"); stage(3, "running"); at = 3; }
                }, ct);
                if (code != 0) return Failed(rec, started, stage, at, "The appliance could not be assembled (exit " + code + "). The log above says why.");
                if (!writing) { stage(2, "done"); stage(3, "running"); at = 3; }
                stage(at = 3, "done");

                stage(at = 4, "running");
                // the test boots the first file written, through a throwaway overlay, so the file itself is never changed
                var disk = "/out/" + name + "." + FormatsOf(a).Split(',')[0];
                code = await Docker("run --rm -e BOOT_TIMEOUT=1500 -e APP_PORT=" + p.Port + " -e LOGIN_PORT=" + a.LoginPort + " -v \"" + output + ":/out\" --entrypoint boot-test.sh " + KitImage(tag) + " " + disk + " uefi", root, log, ct);
                if (code != 0)
                {
                    // An image that did not boot and answer is not handed over.
                    foreach (var f in Directory.EnumerateFiles(output).Where(f => !f.EndsWith(".log", StringComparison.OrdinalIgnoreCase))) File.Delete(f);
                    return Failed(rec, started, stage, at, "The test boot did not answer, so no image was handed over. The boot log is in " + output + ".");
                }
                stage(at, "done");

                files.Clear();
                files.AddRange(ReadSums(output));
                stage(at = 5, "done");
                rec.Ok = true; rec.Url = output; rec.Seconds = (DateTime.Now - started).TotalSeconds;
                rec.Note = "booted and answered; " + string.Join(", ", files.Select(f => System.IO.Path.GetFileName(f.Path)));
                return rec;
            }
            catch (OperationCanceledException) { stage(at, "failed"); return Fail(rec, started, "Cancelled. Nothing was handed over."); }
            catch (Exception ex) { stage(at, "failed"); return Fail(rec, started, ex.Message); }
        }

        /// <summary>The image files listed in SHA256SUMS that are present, with their sums.</summary>
        public static List<ApplianceFile> ReadSums(string folder)
        {
            var list = new List<ApplianceFile>();
            var sums = Path.Combine(folder, "SHA256SUMS");
            if (!File.Exists(sums)) return list;
            foreach (var line in File.ReadAllLines(sums))
            {
                var m = Regex.Match(line.Trim(), "^([0-9a-f]{64})\\s+\\*?(.+)$");
                if (!m.Success) continue;
                var path = Path.Combine(folder, m.Groups[2].Value.Trim());
                if (File.Exists(path)) list.Add(new ApplianceFile { Path = path, Sha256 = m.Groups[1].Value, Bytes = new FileInfo(path).Length });
            }
            return list;
        }

        private static SiteDeployment Failed(SiteDeployment rec, DateTime started, Action<int, string> stage, int at, string why)
        {
            stage(at, "failed");
            return Fail(rec, started, why);
        }

        private static SiteDeployment Fail(SiteDeployment rec, DateTime started, string why)
        {
            rec.Ok = false; rec.Note = why; rec.Seconds = (DateTime.Now - started).TotalSeconds;
            return rec;
        }

        private static async Task<int> Docker(string args, string dir, Action<string> log, CancellationToken ct)
        {
            log("docker  " + args);
            var psi = new ProcessStartInfo("docker", args)
            {
                WorkingDirectory = dir, UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
            };
            using var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };
            proc.OutputDataReceived += (s, e) => { if (e.Data != null) log("        " + e.Data); };
            proc.ErrorDataReceived += (s, e) => { if (e.Data != null) log("        " + e.Data); };
            if (!proc.Start()) return -1;
            proc.BeginOutputReadLine(); proc.BeginErrorReadLine();
            try { await proc.WaitForExitAsync(ct); }
            catch (OperationCanceledException) { try { proc.Kill(true); } catch { } throw; }
            return proc.ExitCode;
        }
    }
}
