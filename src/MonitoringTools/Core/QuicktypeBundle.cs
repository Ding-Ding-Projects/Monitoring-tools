using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace MonitoringTools.Core
{
    /// <summary>
    /// quicktype Studio, the reference type generator and JSON editor (Ding-Ding-Projects/quicktype, studio/), built as its
    /// browser edition from a pinned commit by the build workflow and embedded in the app under quicktype/. It is written
    /// to a folder of its own on first use and served from there to the studio window only.
    /// </summary>
    public static class QuicktypeBundle
    {
        private const string Prefix = "quicktype/";
        private static readonly Assembly Asm = typeof(QuicktypeBundle).Assembly;

        private static string[] Names() => Asm.GetManifestResourceNames().Where(n => n.StartsWith(Prefix, StringComparison.Ordinal)).OrderBy(n => n, StringComparer.Ordinal).ToArray();

        /// <summary>True when this build carries the studio. Builds made without the studio step leave it out.</summary>
        public static bool HasBundle => Names().Any(n => n == Prefix + "index.html");

        /// <summary>"24.0.0 · 7c9fb26" from the stamp the build writes beside the studio, or null.</summary>
        public static string Version
        {
            get
            {
                using var s = Asm.GetManifestResourceStream(Prefix + "STUDIO_VERSION.txt");
                if (s == null) return null;
                using var r = new StreamReader(s, Encoding.UTF8);
                return r.ReadToEnd().Trim();
            }
        }

        /// <summary>A short fingerprint of the embedded files, so a new build writes a fresh folder.</summary>
        public static string Tag()
        {
            using var sha = SHA256.Create();
            var sb = new StringBuilder();
            foreach (var n in Names())
            {
                using var s = Asm.GetManifestResourceStream(n);
                sb.Append(n).Append(':').Append(s?.Length ?? 0).Append('\n');
            }
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()))).Substring(0, 12).ToLowerInvariant();
        }

        /// <summary>Where the studio's files are written: the app's local folder, one folder per build of the studio.</summary>
        public static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MonitoringTools", "quicktype-studio", Tag());

        /// <summary>The WebView2 profile for the studio, kept apart from anything else.</summary>
        public static string ProfileFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MonitoringTools", "webview2-quicktype");

        /// <summary>Writes the studio's files once per build and returns the folder; null when the build has no studio.</summary>
        public static string Extract()
        {
            if (!HasBundle) return null;
            var dir = Folder;
            var done = Path.Combine(dir, ".complete");
            if (File.Exists(done)) return dir;
            var tmp = dir + ".tmp-" + Guid.NewGuid().ToString("N").Substring(0, 6);
            foreach (var n in Names())
            {
                var rel = n.Substring(Prefix.Length).Replace('\\', '/');
                if (rel.Contains("..")) continue;
                var path = Path.Combine(tmp, rel.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                using var src = Asm.GetManifestResourceStream(n);
                using var dst = File.Create(path);
                src.CopyTo(dst);
            }
            File.WriteAllText(Path.Combine(tmp, ".complete"), DateTime.UtcNow.ToString("o"));
            try
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
                Directory.Move(tmp, dir);
            }
            catch (IOException) when (File.Exists(done)) { try { Directory.Delete(tmp, true); } catch { } }
            return dir;
        }
    }
}
