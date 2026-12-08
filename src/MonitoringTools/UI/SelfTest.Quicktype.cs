using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// quicktype Studio inside the app. Each check would turn red if a release shipped without the studio, wrote it
        /// half-way, let the window reach anything but its own files, or showed a page that is not the browser edition.
        /// </summary>
        private static async Task QuicktypeChecksAsync()
        {
            Check("quicktype: the build carries the studio's browser edition with its version stamp", () =>
            {
                if (!QuicktypeBundle.HasBundle) return "no studio in this build";
                var v = QuicktypeBundle.Version;
                if (string.IsNullOrWhiteSpace(v) || !v.Contains('·')) return "version stamp " + (v ?? "missing");
                return null;
            });

            Check("quicktype: the studio is written once, completely, to a folder of its own", () =>
            {
                var dir = QuicktypeBundle.Extract();
                if (dir == null) return "nothing was written";
                if (!File.Exists(Path.Combine(dir, ".complete"))) return "no completion marker";
                var index = Path.Combine(dir, "index.html");
                if (!File.Exists(index)) return "no index.html";
                var html = File.ReadAllText(index);
                if (!html.Contains("content=\"browser\"")) return "the page is not the browser edition";
                if (!html.Contains("default-src 'self'")) return "the page lost its content policy";
                if (Directory.GetDirectories(Path.GetDirectoryName(dir), Path.GetFileName(dir) + ".tmp-*").Length > 0) return "a half-written copy was left behind";
                var again = QuicktypeBundle.Extract();
                if (again != dir) return "a second open wrote a different folder";
                return null;
            });

            Check("quicktype: only the studio's own files, data and blob addresses are allowed", () =>
            {
                var host = "https://" + QuicktypeWindow.Host + "/";
                foreach (var ok in new[] { host + "index.html", host + "assets/worker.js", "data:font/woff2;base64,AA", "blob:" + host + "5f1c", "about:blank" })
                    if (!QuicktypeWindow.IsOwn(ok)) return "refused " + ok;
                foreach (var bad in new[] { null, "", "https://example.com/", "http://" + QuicktypeWindow.Host + "/index.html", "https://" + QuicktypeWindow.Host + ".example.com/",
                                            "https://studio.monitoring-tools.invalidx/", "blob:https://example.com/1", "file:///C:/Windows/win.ini", "ws://" + QuicktypeWindow.Host + "/" })
                    if (QuicktypeWindow.IsOwn(bad)) return "allowed " + (bad ?? "null");
                return null;
            });

            if (QuicktypeWindow.RuntimeVersion() == null)
            {
                Check("quicktype: the window opens the studio from inside the app and nothing else is fetched", () => "the WebView2 runtime is not installed on this computer");
                return;
            }

            await CheckAsync("quicktype: the window opens the studio from inside the app and nothing else is fetched", async () =>
            {
                var w = QuicktypeWindow.Open();
                try
                {
                    var done = await Task.WhenAny(w.Loaded2.Task, Task.Delay(60000));
                    if (done != w.Loaded2.Task) return "the studio did not finish loading in a minute";
                    if (!w.Loaded2.Task.Result) return "the studio page did not load";
                    string state = null;
                    for (var i = 0; i < 60; i++)
                    {
                        var raw = await w.Web.CoreWebView2.ExecuteScriptAsync(
                            "(document.querySelector('meta[name=\"studio-edition\"]')||{}).content + '|' + location.host + '|' + document.body.innerText.length");
                        state = JsonSerializer.Deserialize<string>(raw);
                        var parts = state.Split('|');
                        if (parts.Length == 3 && int.TryParse(parts[2], out var n) && n > 40) break;
                        await Task.Delay(500);
                    }
                    var p = state?.Split('|') ?? Array.Empty<string>();
                    if (p.Length != 3 || p[0] != "browser") return "edition " + state;
                    if (p[1] != QuicktypeWindow.Host) return "served from " + p[1];
                    if (!int.TryParse(p[2], out var len) || len <= 40) return "the page stayed empty";
                    if (w.Refused != 0) return w.Refused + " requests to other places were made";
                    return null;
                }
                finally { w.Close(); }
            });
        }
    }
}
