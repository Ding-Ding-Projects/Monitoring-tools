using System;
using System.IO;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    /// <summary>Checks for the monitoring-tools: link the project site's web studio opens.</summary>
    public static partial class SelfTest
    {
        private static void SiteLinkChecks(string dir)
        {
            Check("site link: only the exact web studio import link is taken; anything else is ignored", () =>
            {
                foreach (var ok in new[] { "monitoring-tools://web-studio/import", "monitoring-tools://web-studio/import/", "MONITORING-TOOLS:web-studio/import" })
                    if (UrlProtocol.Parse(ok) != UrlProtocol.WebStudioImport) return "refused " + ok;
                foreach (var bad in new[] { null, "", "monitoring-tools://", "monitoring-tools://web-studio/import?file=C:\\x.json", "monitoring-tools://web-studio/import#x",
                    "monitoring-tools://web-studio/import/../../x", "monitoring-tools://web-studio/delete", "monitoring-tools://web-studio/import%20x", "https://example.com/web-studio/import", "--selftest" })
                    if (UrlProtocol.Parse(bad) != null) return "took " + (bad ?? "null");
                return null;
            });

            Check("site link: the newest site.project.json saved in Downloads in the last 15 minutes is found, and no other file", () =>
            {
                var downloads = Path.Combine(dir, "site-link-downloads");
                if (Directory.Exists(downloads)) Directory.Delete(downloads, true);
                Directory.CreateDirectory(downloads);
                var old = UrlProtocol.DownloadsFor;
                try
                {
                    UrlProtocol.DownloadsFor = () => downloads;
                    var now = DateTime.UtcNow;
                    void Make(string name, double minutesAgo) { var f = Path.Combine(downloads, name); File.WriteAllText(f, "{\"pages\":[]}"); File.SetLastWriteTimeUtc(f, now.AddMinutes(-minutesAgo)); }
                    if (UrlProtocol.FindProjectFile(now) != null) return "found a file in an empty folder";
                    Make("site.project.json", 40);
                    if (UrlProtocol.FindProjectFile(now) != null) return "took a file saved 40 minutes ago";
                    Make("other.json", 1); Make("site.project.json.txt", 1); Make("my-site.project.json", 1);
                    if (UrlProtocol.FindProjectFile(now) != null) return "took a file with another name";
                    Make("site.project (1).json", 6); Make("site.project(2).json", 2);
                    var f = UrlProtocol.FindProjectFile(now);
                    if (f == null || f.Name != "site.project(2).json") return "did not take the newest renamed copy: " + (f?.Name ?? "none");
                    return null;
                }
                finally { UrlProtocol.DownloadsFor = old; }
            });

            Check("site link: a queued link is taken once, and one older than two minutes is dropped", () =>
            {
                var file = Path.Combine(dir, "site-link-request.txt");
                var old = UrlProtocol.RequestFileFor;
                try
                {
                    UrlProtocol.RequestFileFor = () => file;
                    UrlProtocol.Queue(UrlProtocol.WebStudioImport);
                    if (UrlProtocol.TakePending() != UrlProtocol.WebStudioImport) return "the queued link was not taken";
                    if (UrlProtocol.TakePending() != null) return "the link was taken twice";
                    File.WriteAllText(file, UrlProtocol.WebStudioImport + "\n" + DateTime.UtcNow.AddMinutes(-5).ToString("o"));
                    if (UrlProtocol.TakePending() != null) return "a five-minute-old link was taken";
                    File.WriteAllText(file, "web-studio/delete\n" + DateTime.UtcNow.ToString("o"));
                    if (UrlProtocol.TakePending() != null) return "an unknown action was taken from the request file";
                    return null;
                }
                finally { UrlProtocol.RequestFileFor = old; }
            });

            Check("site link: registering points the link at this program for the current user, and removing takes it away", () =>
            {
                var old = UrlProtocol.KeyPath;
                try
                {
                    UrlProtocol.KeyPath = @"Software\MonitoringTools-selftest-" + Environment.ProcessId + @"\Classes\monitoring-tools";
                    var exe = Path.Combine(dir, "Monitoring Tools.exe");
                    UrlProtocol.Ensure(exe);
                    var cmd = UrlProtocol.Registered();
                    if (cmd != "\"" + exe + "\" \"%1\"") return "the link runs " + (cmd ?? "nothing");
                    UrlProtocol.Remove();
                    if (UrlProtocol.Registered() != null) return "the link was still registered after removing it";
                    return null;
                }
                finally
                {
                    try { Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree(@"Software\MonitoringTools-selftest-" + Environment.ProcessId, false); } catch { }
                    UrlProtocol.KeyPath = old;
                }
            });
        }
    }
}
