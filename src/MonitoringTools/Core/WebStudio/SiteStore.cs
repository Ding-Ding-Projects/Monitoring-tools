using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>
    /// Where web studio projects live: one folder per project under the app's data folder, holding site.project.json and a
    /// versions folder with the project as it was at each deployment, so any deployed version can be rolled back to.
    /// </summary>
    public static class SiteStore
    {
        public static string Root
        {
            get { var d = Path.Combine(Settings.DataDir, "web-studio"); Directory.CreateDirectory(d); return d; }
        }

        public static string FolderOf(SiteProject p) => Path.Combine(Root, SiteGenerator.Slug(p.Name));
        public static string FileOf(SiteProject p) => Path.Combine(FolderOf(p), "site.project.json");

        public static IReadOnlyList<string> List() =>
            Directory.EnumerateDirectories(Root).Where(d => File.Exists(Path.Combine(d, "site.project.json"))).Select(Path.GetFileName).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();

        public static SiteProject Load(string name)
        {
            var f = Path.Combine(Root, SiteGenerator.Slug(name), "site.project.json");
            return File.Exists(f) ? SiteProject.FromJson(File.ReadAllText(f)) : null;
        }

        public static SiteProject LoadFile(string path) => SiteProject.FromJson(File.ReadAllText(path));

        /// <summary>Writes the project through a temporary file, so a crash mid-write never leaves half a project.</summary>
        public static void Save(SiteProject p)
        {
            var dir = FolderOf(p);
            Directory.CreateDirectory(dir);
            var tmp = Path.Combine(dir, "site.project.json.tmp");
            File.WriteAllText(tmp, p.ToJson());
            File.Move(tmp, FileOf(p), overwrite: true);
        }

        public static void SaveVersion(SiteProject p)
        {
            var dir = Path.Combine(FolderOf(p), "versions");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "v" + p.Version + ".json"), p.ToJson());
        }

        public static SiteProject LoadVersion(SiteProject p, int version)
        {
            var f = Path.Combine(FolderOf(p), "versions", "v" + version + ".json");
            return File.Exists(f) ? SiteProject.FromJson(File.ReadAllText(f)) : null;
        }

        /// <summary>Writes the generated site into a folder, replacing what an earlier build left there.</summary>
        public static string Export(SiteProject p, string folder)
        {
            if (Directory.Exists(Path.Combine(folder, "public"))) Directory.Delete(Path.Combine(folder, "public"), true);
            foreach (var kv in SiteGenerator.Generate(p))
            {
                var path = Path.Combine(folder, kv.Key.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, kv.Value);
            }
            return folder;
        }

        public static string NewName(string stem = "my-site")
        {
            var taken = new HashSet<string>(List(), StringComparer.OrdinalIgnoreCase);
            var n = SiteGenerator.Slug(stem);
            if (!taken.Contains(n)) return n;
            for (int i = 2; ; i++) if (!taken.Contains(n + "-" + i)) return n + "-" + i;
        }

        /// <summary>A blank project with one page and the default theme.</summary>
        public static SiteProject Blank(string name)
        {
            var p = new SiteProject { Name = SiteGenerator.Slug(name), Title = name };
            p.Tokens["brand"] = "#C2410C"; p.Tokens["ink"] = "#2B211A"; p.Tokens["paper"] = "#FBF8F3"; p.Tokens["line"] = "#E3D8CB";
            p.Pages.Add(SitePage.Blank("Home", "/"));
            return p;
        }

        /// <summary>A small café site that shows every kind of setting at work: a starting point, not real business data.</summary>
        public static SiteProject Sample(string name)
        {
            var p = Blank(name);
            p.Title = "Harbour Café";
            var home = p.Pages[0].Root;
            var nav = SiteElement.New("navbar"); nav.Props["brand"] = "Harbour Café"; nav.Props["items"] = "Menu|/menu\nAbout|/about\nVisit|#visit";
            home.Children.Add(nav);
            var hero = SiteElement.New("section"); hero.Name = "Hero";
            var cols = SiteElement.New("columns"); cols.Style["align-items"] = "center";
            var stack = SiteElement.New("stack");
            var h = SiteElement.New("heading"); h.Props["level"] = "1"; h.Props["text"] = "Fresh bread, slow coffee, right on the water."; h.Style["font-size"] = "40px"; h.Style["line-height"] = "1.15";
            h.Overrides[Breakpoints.Phone] = new Dictionary<string, string> { ["font-size"] = "30px" };
            var t = SiteElement.New("text"); t.Props["text"] = "Open every day from 7. Breakfast until noon, pastries until they run out.";
            var btns = SiteElement.New("stack"); btns.Name = "Buttons"; btns.Props["direction"] = "row"; btns.Props["wrap"] = "true";
            var b1 = SiteElement.New("button"); b1.Name = "Book a table"; b1.Props["text"] = "Book a table"; b1.Props["href"] = "/reservations"; b1.Style["hover:background"] = "#9A3412";
            b1.Overrides[Breakpoints.Phone] = new Dictionary<string, string> { ["width"] = "100%" };
            var b2 = SiteElement.New("button"); b2.Name = "See the menu"; b2.Props["text"] = "See the menu"; b2.Props["href"] = "/menu"; b2.Style["background"] = "transparent"; b2.Style["color"] = "var(--ink)"; b2.Style["border"] = "1px solid #C9B8A6";
            btns.Children.Add(b1); btns.Children.Add(b2);
            stack.Children.Add(h); stack.Children.Add(t); stack.Children.Add(btns);
            var img = SiteElement.New("image"); img.Props["alt"] = "The café terrace by the water"; img.Style["min-height"] = "260px";
            cols.Children.Add(stack); cols.Children.Add(img);
            hero.Children.Add(cols); home.Children.Add(hero);
            var week = SiteElement.New("section"); week.Name = "This week"; week.Props["anchor"] = "menu";
            var wh = SiteElement.New("heading"); wh.Props["text"] = "This week";
            var grid = SiteElement.New("grid");
            var card = SiteElement.New("card"); card.Props["collection"] = "Menu items";
            grid.Children.Add(card);
            week.Children.Add(wh); week.Children.Add(grid); home.Children.Add(week);
            var foot = SiteElement.New("footer"); foot.Props["text"] = "© Harbour Café"; foot.Props["items"] = "Menu|/menu\nAbout|/about";
            home.Children.Add(foot);
            p.Collections.Add(new SiteCollection
            {
                Name = "Menu items", Fields = new List<string> { "name", "price" },
                Rows = new List<Dictionary<string, string>>
                {
                    new Dictionary<string, string> { ["name"] = "Cardamom bun", ["price"] = "4.50" },
                    new Dictionary<string, string> { ["name"] = "Harbour breakfast", ["price"] = "14.00" },
                    new Dictionary<string, string> { ["name"] = "Iced oat latte", ["price"] = "5.25" },
                }
            });
            var menu = SitePage.Blank("Menu", "/menu");
            menu.Root.Children.Add(nav.CopyWithNewIds());
            var mh = SiteElement.New("heading"); mh.Props["level"] = "1"; mh.Props["text"] = "Menu";
            var ms = SiteElement.New("section"); ms.Children.Add(mh); ms.Children.Add(grid.CopyWithNewIds());
            menu.Root.Children.Add(ms);
            p.Pages.Add(menu);
            return p;
        }
    }

    /// <summary>Undo and redo as whole-project snapshots with a label for each change.</summary>
    public sealed class SiteHistory
    {
        private readonly List<(string Json, string Label)> _past = new List<(string, string)>();
        private readonly List<(string Json, string Label)> _future = new List<(string, string)>();
        public const int Limit = 200;

        public string LastLabel { get; private set; } = "";
        public bool CanUndo => _past.Count > 1;
        public bool CanRedo => _future.Count > 0;
        public IReadOnlyList<string> Labels => _past.Select(x => x.Label).ToList();

        public void Push(SiteProject p, string label)
        {
            var json = p.ToJson();
            if (_past.Count > 0 && _past[_past.Count - 1].Json == json) return;
            _past.Add((json, label));
            if (_past.Count > Limit) _past.RemoveAt(0);
            _future.Clear();
            LastLabel = label;
        }

        public SiteProject Undo()
        {
            if (!CanUndo) return null;
            var top = _past[_past.Count - 1];
            _past.RemoveAt(_past.Count - 1);
            _future.Add(top);
            LastLabel = "Undid " + top.Label;
            return SiteProject.FromJson(_past[_past.Count - 1].Json);
        }

        public SiteProject Redo()
        {
            if (!CanRedo) return null;
            var top = _future[_future.Count - 1];
            _future.RemoveAt(_future.Count - 1);
            _past.Add(top);
            LastLabel = "Redid " + top.Label;
            return SiteProject.FromJson(top.Json);
        }
    }
}
