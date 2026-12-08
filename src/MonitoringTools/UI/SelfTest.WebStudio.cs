using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using MonitoringTools.Core.WebStudio;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// The web studio's project, generator, history and preview server. Each check would turn red if a setting in the
        /// inspector stopped reaching the built site, undo lost a change, or unsafe markup got through.
        /// </summary>
        private static async Task WebStudioChecksAsync(string dir)
        {
            await FoldersChecksAsync(dir);
            await WebHostChecksAsync(dir);
            WebApplianceChecks(dir);
            await WebAwsChecksAsync();
            await QuicktypeChecksAsync();
            await InstallerBuilderChecksAsync(dir);
            await TestMachineChecksAsync(dir);
            SiteLinkChecks(dir);
            WebParityFiles(dir);
            var sample = SiteStore.Sample("selftest-site");

            Check("web studio: the sample builds pages, a stylesheet, a Dockerfile with a health check and a Compose file", () =>
            {
                var files = SiteGenerator.Generate(sample);
                foreach (var need in new[] { "public/index.html", "public/menu/index.html", "public/site.css", "public/health", "Dockerfile", "compose.yaml", "site.project.json" })
                    if (!files.ContainsKey(need)) return "missing " + need;
                if (!files["Dockerfile"].Contains("HEALTHCHECK")) return "the Dockerfile has no health check";
                if (!files["compose.yaml"].Contains("\"" + sample.Port + ":80\"")) return "the Compose file does not publish the project's port";
                var html = files["public/index.html"];
                if (!html.Contains("<nav") || !html.Contains("<h1") || !html.Contains("Fresh bread")) return "the home page lost its navigation or heading";
                if (!html.Contains("href=\"/reservations\"")) return "the button's link did not reach the page";
                if (!html.Contains("Cardamom bun") || !html.Contains("Iced oat latte")) return "the card did not repeat for each row of the collection";
                if (!html.Contains("<a class=\"skip\" href=\"#main\">")) return "no skip link";
                return null;
            });

            Check("web studio: hover settings and phone overrides become CSS, and clearing one removes it", () =>
            {
                var p = sample.Clone();
                var btn = p.Pages[0].Root.Walk().First(e => e.Name == "Book a table");
                var css = SiteGenerator.Generate(p)["public/site.css"];
                if (!css.Contains(".el-" + btn.Id + ":hover{background:#9A3412;}")) return "the hover fill is not in the stylesheet";
                if (!css.Contains("@media (max-width: 560px){.el-" + btn.Id + "{width:100%;}}")) return "the phone override is not in the stylesheet";
                btn.SetStyle("letter-spacing", ".4px", Breakpoints.Tablet);
                css = SiteGenerator.Generate(p)["public/site.css"];
                if (!css.Contains("@media (max-width: 900px){.el-" + btn.Id + "{letter-spacing:.4px;}}")) return "a tablet override did not reach the stylesheet";
                btn.SetStyle("letter-spacing", "", Breakpoints.Tablet);
                css = SiteGenerator.Generate(p)["public/site.css"];
                if (css.Contains("letter-spacing:.4px")) return "clearing the tablet value left it in the stylesheet";
                if (btn.Overrides.ContainsKey(Breakpoints.Tablet)) return "an empty tablet override was kept";
                return null;
            });

            Check("web studio: scripts, event attributes and javascript: links never reach the built site", () =>
            {
                var p = SiteStore.Blank("selftest-safe");
                var rich = SiteElement.New("richtext"); rich.Props["html"] = "<p onclick=\"steal()\">Hi</p><script>alert(1)</script><a href=\"javascript:alert(2)\">x</a>";
                var b = SiteElement.New("button"); b.Props["href"] = "javascript:alert(3)"; b.Props["attrs"] = "onmouseover=alert(4)\ndata-track=hero";
                p.Pages[0].Root.Children.Add(rich); p.Pages[0].Root.Children.Add(b);
                var html = SiteGenerator.Generate(p)["public/index.html"];
                if (html.Contains("<script>alert") || html.Contains("onclick") || html.Contains("onmouseover") || html.Contains("javascript:")) return "unsafe markup got through";
                if (!html.Contains("data-track=\"hero\"")) return "an ordinary attribute was dropped";
                return null;
            });

            Check("web studio: undo and redo walk back and forward through changes", () =>
            {
                var p = SiteStore.Blank("selftest-undo");
                var h = new SiteHistory();
                h.Push(p, "start");
                p.Pages[0].Root.Children.Add(SiteElement.New("heading")); h.Push(p, "added a heading");
                p.Pages[0].Root.Children.Add(SiteElement.New("text")); h.Push(p, "added text");
                var back = h.Undo();
                if (back == null || back.Pages[0].Root.Children.Count != 1) return "undo did not remove the last element";
                back = h.Undo();
                if (back == null || back.Pages[0].Root.Children.Count != 0) return "a second undo did not reach the start";
                var fwd = h.Redo();
                if (fwd == null || fwd.Pages[0].Root.Children.Count != 1) return "redo did not bring the heading back";
                return null;
            });

            Check("web studio: a project saves and loads back unchanged, and an element cannot contain itself", () =>
            {
                var path = Path.Combine(dir, "webstudio-roundtrip.json");
                File.WriteAllText(path, sample.ToJson());
                var back = SiteStore.LoadFile(path);
                if (back.ToJson() != sample.ToJson()) return "the project changed on the way through a file";
                var grid = back.Pages[0].Root.Walk().First(e => e.Type == "grid");
                var card = grid.Children[0];
                if (!grid.Contains(card.Id) || card.Contains(grid.Id)) return "containment is wrong, so a move into itself would not be refused";
                return null;
            });

            await CheckAsync("web studio: preview serves the pages on 127.0.0.1 and answers 404 for anything else", async () =>
            {
                using var server = new SitePreviewServer();
                server.Update(sample);
                server.Start();
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                var home = await http.GetStringAsync(server.Url);
                if (!home.Contains("Fresh bread")) return "the home page did not come back";
                var menu = await http.GetAsync(server.Url + "menu/");
                if (!menu.IsSuccessStatusCode) return "the menu page did not come back";
                var missing = await http.GetAsync(server.Url + "nope.html");
                if ((int)missing.StatusCode != 404) return "an unknown address answered " + (int)missing.StatusCode;
                if (!server.Url.StartsWith("http://127.0.0.1:", StringComparison.Ordinal)) return "the preview is not bound to this computer only";
                return null;
            });

            Check("web studio: every palette element builds, and targets that cannot run here say why", () =>
            {
                var p = SiteStore.Blank("selftest-all");
                foreach (var k in ElementCatalog.Kinds) p.Pages[0].Root.Children.Add(SiteElement.New(k.Type));
                var html = SiteGenerator.Generate(p)["public/index.html"];
                foreach (var k in ElementCatalog.Kinds)
                {
                    var e = p.Pages[0].Root.Children.First(x => x.Type == k.Type);
                    if (k.Type != "spacer" && !html.Contains("el-" + e.Id)) return k.Label + " did not reach the page";
                }
                var targets = SiteDeploy.Targets(p, dockerReady: false);
                if (targets.Count != 5) return "expected five deploy targets";
                if (targets.Any(t => string.IsNullOrWhiteSpace(t.Blocked))) return "a target that cannot run here shows no reason";
                if (targets.Where(t => t.Billed).Any(t => t.BilledResources.Length == 0)) return "a billed target lists nothing it would bill";
                return null;
            });
        }
    }
}
