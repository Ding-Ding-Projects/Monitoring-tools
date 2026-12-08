using System.Collections.Generic;
using System.IO;
using MonitoringTools.Core.WebStudio;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// Writes projects and the app's generated files for the project site's parity check (scripts/studio-parity.mjs):
        /// the café sample and a project with every element, every kind of setting, and text that needs encoding. The build
        /// then generates the same projects with the site's own generator and compares every file.
        /// </summary>
        private static void WebParityFiles(string dir)
        {
            Check("web studio: writes its projects and generated files for the project site's parity check", () =>
            {
                var root = Path.Combine(dir, "parity");
                foreach (var (name, p) in new[] { ("sample", SiteStore.Sample("harbour-cafe")), ("every-element", EveryElementProject()) })
                {
                    var folder = Path.Combine(root, name);
                    if (Directory.Exists(folder)) Directory.Delete(folder, true);
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "project.json"), p.ToJson());
                    foreach (var kv in SiteGenerator.Generate(p))
                    {
                        var path = Path.Combine(folder, "files", kv.Key.Replace('/', Path.DirectorySeparatorChar));
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                        File.WriteAllText(path, kv.Value);
                    }
                }
                return File.Exists(Path.Combine(root, "every-element", "files", "public", "index.html")) ? null : "nothing was written";
            });
        }

        /// <summary>One of every element, with hover, focus, breakpoint overrides, attributes, actions, a binding and encoded text.</summary>
        internal static SiteProject EveryElementProject()
        {
            var p = SiteStore.Blank("Every element · café ☕");
            p.Tokens["lang"] = "en-CA"; p.Tokens["radius"] = "14px";
            p.Collections.Add(new SiteCollection { Name = "Menu items", Fields = new List<string> { "name", "price" }, Rows = new List<Dictionary<string, string>> { new() { ["name"] = "Crème brûlée", ["price"] = "6.50" }, new() { ["name"] = "Tea & toast", ["price"] = "" } } });
            var home = p.Pages[0].Root;
            foreach (var cat in ElementCatalog.Categories)
            {
                var section = SiteElement.New("section"); section.Name = cat; section.Props["anchor"] = cat.ToLowerInvariant().Replace(' ', '-');
                foreach (var k in ElementCatalog.Kinds)
                {
                    if (k.Category != cat) continue;
                    var e = SiteElement.New(k.Type);
                    if (k.Container) e.Children.Add(SiteElement.New("text"));
                    section.Children.Add(e);
                }
                home.Children.Add(section);
            }
            SiteElement Of(string type) { foreach (var e in home.Walk()) if (e.Type == type) return e; return null; }
            var h = Of("heading"); h.Props["text"] = "Grand opening <soon> & \"free\" coffee 😀"; h.Props["bind-text"] = "Menu items.name"; h.Style["hover:color"] = "#9A3412"; h.Style["focus:outline"] = "2px dashed #000";
            h.Overrides[Breakpoints.Tablet] = new Dictionary<string, string> { ["font-size"] = "32px" }; h.Overrides[Breakpoints.Phone] = new Dictionary<string, string> { ["font-size"] = "26px", ["text-align"] = "center" };
            var t = Of("text"); t.Props["text"] = "Line one\nLine two, l'été"; t.Props["aria-label"] = "Opening hours"; t.Props["role"] = "region"; t.Props["lang"] = "fr";
            var b = Of("button"); b.Props["on-click"] = "copy-text"; b.Props["on-click-target"] = "HARBOUR10"; b.Props["attrs"] = "data-coupon=\"yes\"\nonclick=alert(1)\nstyle=color:red\ntitle=Copy the code";
            var l = Of("link"); l.Props["on-click"] = "open-link"; l.Props["on-click-target"] = "https://example.com/menu?a=1&b=2"; l.Props["newtab"] = "true";
            var rich = Of("richtext"); rich.Props["html"] = "<p onclick=\"x()\">Hi <script>alert(1)</script><a href=\"javascript:bad()\">there</a></p>";
            var c = Of("chart"); c.Props["data"] = "Mon|3\nTue|5.5\nWed|4.25\nThu|x\nFri|7";
            var m = Of("map"); m.Props["place"] = "Harbour Café, 1 Pier Rd & Co";
            var g = Of("gallery"); g.Props["items"] = "/img/a.jpg\n/img/b.webp"; g.Props["columns"] = "9";
            var car = Of("carousel"); car.Props["items"] = "/img/slide.png\nJust text\nhttps://example.com/x.svg";
            var tb = Of("table"); tb.Props["rows"] = "Item|Price|Note\nBun|4.50\nTea|3|Hot";
            var card = Of("card"); card.Props["collection"] = "menu items";
            var grid = Of("grid"); grid.Props["columns"] = "4"; grid.Props["css"] = "letter-spacing: .2px;";
            var stack = Of("stack"); stack.Props["direction"] = "row"; stack.Props["wrap"] = "true"; stack.Props["html-id"] = "main-stack"; stack.Props["class"] = "hero tight";
            var input = Of("input"); input.Props["kind"] = "textarea"; input.Props["required"] = "true"; input.Props["placeholder"] = "Say \"hi\"";
            var img = Of("image"); img.Props["src"] = "/img/terrace.jpg"; img.Style["opacity"] = ".9"; img.Style["width"] = "{bad}";
            var icon = Of("icon"); icon.Props["label"] = "Star";
            var list = Of("list"); list.Props["numbered"] = "true";
            var vid = Of("video"); vid.Props["src"] = "/v/tour.mp4";
            var menu = SitePage.Blank("Visit us", "/visit/today");
            menu.Root.Children.Add(SiteElement.New("navbar"));
            menu.Root.Style["background"] = "#FFF8F0";
            p.Pages.Add(menu);
            return p;
        }
    }
}
