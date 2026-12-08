using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace MonitoringTools.Core
{
    /// <summary>
    /// The monitoring-tools: link that the project site's web studio uses to hand a project to this app. The link names
    /// only what to open, never a file or a setting: the app then looks in the Downloads folder for the project file the
    /// page saved a moment before, and asks before importing it as a new project. Anything else is ignored.
    /// </summary>
    public static class UrlProtocol
    {
        public const string Scheme = "monitoring-tools";
        public const string WebStudioImport = "web-studio/import";

        /// <summary>The key under HKCU that registers the link. Tests point it at a scratch key.</summary>
        internal static string KeyPath = @"Software\Classes\" + Scheme;
        /// <summary>The Downloads folder. Tests point it at a scratch folder.</summary>
        internal static Func<string> DownloadsFor = DefaultDownloads;
        /// <summary>Where a link waits for the running app to pick it up. Tests point it at a scratch file.</summary>
        internal static Func<string> RequestFileFor = () => Path.Combine(Settings.DataDir, "open-request.txt");

        /// <summary>How recent the project file must be: the page saves it just before it opens the link.</summary>
        public static readonly TimeSpan Fresh = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan RequestLife = TimeSpan.FromMinutes(2);
        private static readonly Regex ProjectName = new Regex(@"^site\.project ?(\(\d{1,3}\))?\.json$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static bool IsLink(string arg) => arg != null && arg.TrimStart().StartsWith(Scheme + ":", StringComparison.OrdinalIgnoreCase);

        /// <summary>The action a link asks for, or null for anything this version does not offer.</summary>
        public static string Parse(string arg)
        {
            if (!IsLink(arg)) return null;
            var rest = arg.Trim().Substring(Scheme.Length + 1);
            if (rest.IndexOfAny(new[] { '?', '#', '\\', '%', ' ', '"' }) >= 0) return null;
            rest = rest.Trim('/');
            return string.Equals(rest, WebStudioImport, StringComparison.OrdinalIgnoreCase) ? WebStudioImport : null;
        }

        /// <summary>Registers the link to start this program for the current user only. Called at every start.</summary>
        public static void Ensure(string exe)
        {
            try
            {
                using var k = Registry.CurrentUser.CreateSubKey(KeyPath, true);
                k.SetValue("", "URL:Monitoring Tools");
                k.SetValue("URL Protocol", "");
                using (var icon = k.CreateSubKey("DefaultIcon", true)) icon.SetValue("", "\"" + exe + "\",0");
                using (var cmd = k.CreateSubKey(@"shell\open\command", true)) cmd.SetValue("", "\"" + exe + "\" \"%1\"");
            }
            catch (Exception ex) { Log.Warn("Could not register the monitoring-tools link: " + ex.Message); }
        }

        /// <summary>The command the link runs, or null when it is not registered.</summary>
        public static string Registered()
        {
            try { using var c = Registry.CurrentUser.OpenSubKey(KeyPath + @"\shell\open\command"); return c?.GetValue("") as string; }
            catch { return null; }
        }

        public static void Remove()
        {
            try { Registry.CurrentUser.DeleteSubKeyTree(KeyPath, false); }
            catch (Exception ex) { Log.Warn("Could not remove the monitoring-tools link: " + ex.Message); }
        }

        /// <summary>Leaves the action for the running app, or for the app about to start.</summary>
        public static void Queue(string action)
        {
            try
            {
                var f = RequestFileFor();
                Directory.CreateDirectory(Path.GetDirectoryName(f));
                File.WriteAllText(f, action + "\n" + DateTime.UtcNow.ToString("o"));
            }
            catch (Exception ex) { Log.Warn("Could not pass the link to the app: " + ex.Message); }
        }

        /// <summary>The waiting action, taken once. A request older than two minutes is dropped.</summary>
        public static string TakePending()
        {
            try
            {
                var f = RequestFileFor();
                if (!File.Exists(f)) return null;
                var lines = File.ReadAllLines(f);
                File.Delete(f);
                if (lines.Length < 2 || !DateTime.TryParse(lines[1], null, System.Globalization.DateTimeStyles.RoundtripKind, out var at)) return null;
                if (DateTime.UtcNow - at.ToUniversalTime() > RequestLife) return null;
                return lines[0] == WebStudioImport ? WebStudioImport : null;
            }
            catch { return null; }
        }

        /// <summary>The newest site.project.json the browser saved in Downloads in the last 15 minutes, or null.</summary>
        public static FileInfo FindProjectFile(DateTime nowUtc)
        {
            try
            {
                var dir = DownloadsFor();
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return null;
                return new DirectoryInfo(dir).EnumerateFiles("*.json", SearchOption.TopDirectoryOnly)
                    .Where(f => ProjectName.IsMatch(f.Name) && f.Length > 0 && f.Length < 16L * 1024 * 1024)
                    .Where(f => nowUtc - f.LastWriteTimeUtc <= Fresh && f.LastWriteTimeUtc - nowUtc <= TimeSpan.FromMinutes(1))
                    .OrderByDescending(f => f.LastWriteTimeUtc).FirstOrDefault();
            }
            catch { return null; }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid rfid, uint flags, IntPtr token, out IntPtr path);
        private static readonly Guid DownloadsFolder = new Guid("374DE290-123F-4565-9164-39C4925E467B");

        private static string DefaultDownloads()
        {
            try
            {
                if (SHGetKnownFolderPath(DownloadsFolder, 0, IntPtr.Zero, out var p) == 0)
                {
                    try { return Marshal.PtrToStringUni(p); } finally { Marshal.FreeCoTaskMem(p); }
                }
            }
            catch { }
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        }
    }
}
