using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MonitoringTools.Core;
using MonitoringTools.Core.Installers;
using MonitoringTools.UI.Dialogs;
using L = MonitoringTools.Core.Language;
using P = MonitoringTools.Core.Installers.InstallerProjects;

namespace MonitoringTools.UI.Installers
{
    // The project tabs: every part of the engine's project that is edited here, saved through the engine a moment after
    // each change. What is not edited here (the settings page and custom page layouts) stays visible and says so.
    public sealed partial class InstallerBuilderWindow
    {
        private static readonly (string Id, string Label, string Icon)[] Tabs =
        {
            ("product", "Product", Icons.Gear), ("payload", "Payload", Icons.Folder), ("targets", "Targets", Icons.Box),
            ("system", "System changes", Icons.Wand), ("setup", "Setup pages", Icons.Monitor), ("signing", "Signing", Icons.Key),
        };

        private List<(string Rel, long Size)> _payloadFiles;
        private string _payloadProblem;

        private FrameworkElement ProjectView()
        {
            var sp = new StackPanel();
            ShowErrors();
            sp.Children.Add(Own(_errorHost));
            var chips = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            foreach (var (id, label, icon) in Tabs)
            {
                var t = id;
                var b = Ui.Button(label, () => { _tab = t; Render(); }, _tab == id ? "Btn.Accent" : "Btn.Chip", icon);
                b.Margin = new Thickness(0, 0, 6, 6);
                AutomationProperties.SetName(b, L.T(label) + (_tab == id ? ", " + L.T("open") : ""));
                chips.Children.Add(b);
            }
            var build = Ui.Button("Build all", () => { _view = "build"; Render(); _ = Guard(() => BuildTargets(null)); }, "Btn.Accent", Icons.Bolt);
            build.Margin = new Thickness(10, 0, 6, 6);
            chips.Children.Add(build);
            sp.Children.Add(chips);
            sp.Children.Add(_tab switch
            {
                "payload" => PayloadTab(),
                "targets" => TargetsTab(),
                "system" => SystemTab(),
                "setup" => SetupTab(),
                "signing" => SigningTab(),
                _ => ProductTab(),
            });
            return Scroll(sp);
        }

        // -------------------------------------------------------------- field helpers

        private TextBox Box(JsonObject o, string key, string name, bool mono = false)
        {
            var tb = new TextBox { Style = Ui.Style("Input"), Text = P.Str(o, key) };
            if (mono) tb.FontFamily = Ui.Font("F.Mono");
            AutomationProperties.SetName(tb, L.T(name));
            tb.TextChanged += (s, e) => { o[key] = tb.Text; Changed(); };
            return tb;
        }

        private FrameworkElement Field(JsonObject o, string key, string label, string hint = null, bool mono = false) => Labelled(label, Box(o, key, label, mono), hint);

        private FrameworkElement Switch(JsonObject o, string key, string title, string sub, Action after = null)
        {
            var cb = DialogParts.SwitchRow(title, sub, P.Bool(o, key), out var row);
            cb.Checked += (s, e) => { o[key] = true; Changed(); after?.Invoke(); };
            cb.Unchecked += (s, e) => { o[key] = false; Changed(); after?.Invoke(); };
            return row;
        }

        private FrameworkElement Options(JsonObject o, string key, string name, params (string Id, string Label)[] options)
        {
            var current = P.Str(o, key);
            var seg = new Segmented(name, options.Select(x => new Choice(x.Id, x.Label)), options.Any(x => x.Id == current) ? current : options[0].Id) { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 12) };
            seg.Changed += id => { o[key] = id; Changed(); };
            return seg;
        }

        private FrameworkElement FilePick(JsonObject o, string key, string label, string filter, string hint = null)
        {
            var box = Box(o, key, label);
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.Children.Add(box);
            var browse = Ui.Button("Browse…", () =>
            {
                var dlg = new Microsoft.Win32.OpenFileDialog { Title = L.T(label), Filter = filter };
                if (dlg.ShowDialog(this) == true) box.Text = Relative(dlg.FileName);
            }, "Btn.Ghost", Icons.Folder);
            browse.Margin = new Thickness(8, 0, 0, 0);
            AutomationProperties.SetName(browse, L.T("Browse for") + " " + L.T(label));
            Grid.SetColumn(browse, 1); g.Children.Add(browse);
            return Labelled(label, g, hint);
        }

        /// <summary>A picked file is kept relative to the project when it is inside the project's folder, as the engine does.</summary>
        private string Relative(string abs)
        {
            var dir = Path.GetDirectoryName(Path.GetFullPath(_file));
            var rel = Path.GetRelativePath(dir, abs);
            return rel.StartsWith("..") || Path.IsPathRooted(rel) ? abs : rel;
        }

        private static Grid Pair(FrameworkElement a, FrameworkElement b)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 160 });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 160 });
            g.Children.Add(a); Grid.SetColumn(b, 2); g.Children.Add(b);
            return g;
        }

        // -------------------------------------------------------------- product

        private FrameworkElement ProductTab()
        {
            var sp = new StackPanel();
            sp.Children.Add(Pair(Field(_p, "name", "Name"), Field(_p, "version", "Version", "Numbers and dots, up to four parts.")));
            sp.Children.Add(Pair(Field(_p, "publisher", "Publisher"), Field(_p, "mainExe", "Main program", "An .exe inside the payload; the Payload tab lists them.")));
            sp.Children.Add(Field(_p, "description", "Description"));
            sp.Children.Add(Field(_p, "installDir", "Install folder", L.T("Empty uses the usual folder: ") + (P.Str(_p, "scope") == "machine" ? "{programfiles}\\" : "{localappdata}\\Programs\\") + P.Str(_p, "name")));
            sp.Children.Add(Labelled("Who it installs for", Options(_p, "scope", "Who it installs for", ("user", "For me"), ("machine", "For everyone")),
                "For me needs no administrator rights. For everyone asks Windows once, while installing, and is needed for services."));
            sp.Children.Add(Pair(FilePick(_p, "icon", "Icon", "Icons (*.ico)|*.ico"), FilePick(_p, "license", "License", "Text (*.txt;*.rtf)|*.txt;*.rtf")));
            var appId = Text(L.T("App identity (kept between versions, so a new version upgrades the old one): ") + P.Str(_p, "appId"), 12, "B.TextMute");
            appId.FontFamily = Ui.Font("F.Mono");
            sp.Children.Add(appId);
            sp.Children.Add(Pair(Field(_p, "outputName", "Output name", "Empty uses Name-Version."), Field(_p, "output", "Output folder", "Relative to the project; out by default.")));
            return sp;
        }

        // -------------------------------------------------------------- payload

        private async Task ExpandPayload()
        {
            if (_engine == null || _file == null) return;
            try
            {
                await SaveNow();
                var r = await InstallerEngine.RunAsync(_engine, "expand", new[] { _file });
                _payloadFiles = r.GetProperty("files").EnumerateArray().Select(f => (f.GetProperty("rel").GetString(), f.GetProperty("size").GetInt64())).ToList();
                _payloadProblem = null;
            }
            catch (Exception ex) { _payloadFiles = null; _payloadProblem = ex.Message; }
            if (_view == "project" && _tab == "payload") Render();
        }

        private FrameworkElement PayloadTab()
        {
            var sp = new StackPanel();
            var payload = P.Arr(_p, "payload");
            var drop = new Border { CornerRadius = new CornerRadius(16), BorderThickness = new Thickness(2), Padding = new Thickness(14), Margin = new Thickness(0, 0, 0, 12), AllowDrop = true };
            drop.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            var dropText = Text(L.T("Drop files or folders here to add them, or use the buttons."), 13, "B.TextSoft");
            dropText.HorizontalAlignment = HorizontalAlignment.Center;
            drop.Child = dropText;
            AutomationProperties.SetName(drop, L.T("Drop files or folders to add them to the payload"));
            drop.Drop += (s, e) =>
            {
                if (e.Data.GetData(DataFormats.FileDrop) is string[] paths) foreach (var x in paths) AddPayload(x);
            };
            sp.Children.Add(drop);
            sp.Children.Add(Row(
                Ui.Button("Add files…", () =>
                {
                    var dlg = new Microsoft.Win32.OpenFileDialog { Title = L.T("Add files"), Multiselect = true };
                    if (dlg.ShowDialog(this) == true) foreach (var f in dlg.FileNames) AddPayload(f);
                }, "Btn.Ghost", Icons.File),
                Ui.Button("Add a folder…", () =>
                {
                    var dlg = new Microsoft.Win32.OpenFolderDialog { Title = L.T("Add a folder") };
                    if (dlg.ShowDialog(this) == true) AddPayload(dlg.FolderName);
                }, "Btn.Ghost", Icons.Folder),
                Ui.Button("Open Installer Studio for a virtual disk", () => Launch(_engine.Exe), "Btn.Ghost", Icons.Archive)));
            sp.Children.Add(DialogParts.Hint(L.T("Adding files through a virtual disk opened in File Explorer is done in Installer Studio, which asks Windows for each attach.")));

            sp.Children.Add(Caption("Sources"));
            for (int i = 0; i < payload.Count; i++)
            {
                if (payload[i] is not JsonObject entry) continue;
                var idx = i;
                var g = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star), MinWidth = 140 });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 100 });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var src = Box(entry, "source", "Source"); src.IsReadOnly = true; src.FontFamily = Ui.Font("F.Mono");
                g.Children.Add(src);
                var dest = Box(entry, "dest", "Folder inside the install folder"); Grid.SetColumn(dest, 2); g.Children.Add(dest);
                var rm = Ui.Button("Remove", () => { payload.RemoveAt(idx); Changed(); Render(); _ = ExpandPayload(); }, "Btn.Ghost", Icons.Trash);
                rm.Margin = new Thickness(8, 0, 0, 0);
                AutomationProperties.SetName(rm, L.T("Remove") + " " + P.Str(entry, "source"));
                Grid.SetColumn(rm, 3); g.Children.Add(rm);
                sp.Children.Add(g);
            }
            if (payload.Count == 0) sp.Children.Add(Text(L.T("Nothing yet. Add the app's folder, or its program and the files beside it."), 13, "B.TextSoft"));

            sp.Children.Add(Caption("What gets installed"));
            if (_payloadProblem != null) sp.Children.Add(DialogParts.Banner(Icons.Warn, _payloadProblem, "amber"));
            else if (_payloadFiles == null) sp.Children.Add(Text(L.T("Reading the payload…"), 13, "B.TextSoft"));
            else
            {
                var exes = _payloadFiles.Where(f => f.Rel.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)).Select(f => f.Rel).ToList();
                sp.Children.Add(Text(string.Format(L.T("{0} files, {1}"), _payloadFiles.Count, Ui.Bytes(_payloadFiles.Sum(f => f.Size))), 13, "B.Text", FontWeights.Medium));
                if (exes.Count > 0)
                {
                    var main = P.Str(_p, "mainExe");
                    var dd = new Dropdown("Main program", exes.Select(x => new Choice(x, x)), exes.Contains(main) ? main : exes[0]) { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 8, 0, 8) };
                    if (!exes.Contains(main)) { _p["mainExe"] = exes[0]; Changed(); }
                    dd.Changed += id => { _p["mainExe"] = id; Changed(); };
                    sp.Children.Add(Labelled("Main program", dd, "Shortcuts, the finish page and file types open this program."));
                }
                var list = new StackPanel();
                foreach (var f in _payloadFiles.Take(400))
                {
                    var g = new Grid();
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    var n = Text(f.Rel, 12.5, string.Equals(f.Rel, P.Str(_p, "mainExe"), StringComparison.OrdinalIgnoreCase) ? "B.Text" : "B.TextSoft"); n.FontFamily = Ui.Font("F.Mono"); L.SetLiteral(n, true);
                    g.Children.Add(n);
                    var sz = Text(Ui.Bytes(f.Size), 12, "B.TextMute"); sz.Margin = new Thickness(12, 0, 0, 0); L.SetLiteral(sz, true);
                    Grid.SetColumn(sz, 1); g.Children.Add(sz);
                    list.Children.Add(g);
                }
                if (_payloadFiles.Count > 400) list.Children.Add(Text(string.Format(L.T("and {0} more"), _payloadFiles.Count - 400), 12, "B.TextMute"));
                sp.Children.Add(Card(list));
            }
            return sp;
        }

        private void AddPayload(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            P.Arr(_p, "payload").Add(new JsonObject { ["source"] = Relative(path), ["dest"] = "" });
            Changed(); Render();
            _ = ExpandPayload();
        }

        // -------------------------------------------------------------- targets

        /// <summary>Why a target cannot build here, or null when its toolchain is ready.</summary>
        internal string Blocked(InstallerTarget t)
        {
            var tool = _catalog.FirstOrDefault(x => x.GetProperty("id").GetString() == t.Tool);
            if (tool.ValueKind == JsonValueKind.Undefined) return L.T("The engine does not list a toolchain for it.");
            return tool.GetProperty("ready").GetBoolean() ? null : string.Format(L.T("Off until {0} is ready. Get it on the Engine and toolchains page."), tool.GetProperty("name").GetString());
        }

        private FrameworkElement TargetsTab()
        {
            var sp = new StackPanel();
            var targets = P.Obj(_p, "targets");
            foreach (var t in InstallerProjects.Targets)
            {
                var blocked = Blocked(t);
                var inner = new StackPanel();
                var cb = DialogParts.SwitchRow(t.Label, P.OutputName(_p, t), blocked == null && P.Bool(targets, t.Id), out var row);
                cb.IsEnabled = blocked == null;
                var id = t.Id;
                cb.Checked += (s, e) => { targets[id] = true; Changed(); };
                cb.Unchecked += (s, e) => { targets[id] = false; Changed(); };
                inner.Children.Add(row);
                if (blocked != null) inner.Children.Add(DialogParts.Hint(blocked));
                sp.Children.Add(Card(inner));
            }
            sp.Children.Add(Caption("Squirrel.Windows"));
            var sq = P.Obj(_p, "squirrel");
            sp.Children.Add(Pair(Field(sq, "id", "Package id", "Empty uses the app's name."), Field(sq, "channel", "Channel", "Letters, digits and -; empty for none.")));
            sp.Children.Add(Field(sq, "feedUrl", "Update feed address", "An https address where RELEASES and the packages are published.", true));
            sp.Children.Add(Pair(FilePick(sq, "loadingGif", "Loading picture", "GIF (*.gif)|*.gif"), FilePick(sq, "releaseNotes", "Release notes", "Markdown (*.md)|*.md|Text (*.txt)|*.txt")));
            sp.Children.Add(Switch(sq, "noDelta", "No delta package", "Build only the full package."));
            return sp;
        }

        // -------------------------------------------------------------- system changes

        private FrameworkElement ListEditor(string title, string hint, JsonArray items, Func<JsonObject> make, Func<JsonObject, FrameworkElement> editor)
        {
            var sp = new StackPanel();
            sp.Children.Add(Caption(title));
            if (hint != null) sp.Children.Add(DialogParts.Hint(L.T(hint)));
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] is not JsonObject o) continue;
                var idx = i;
                var inner = new StackPanel();
                inner.Children.Add(editor(o));
                var rm = Ui.Button("Remove", () => { items.RemoveAt(idx); Changed(); Render(); }, "Btn.Ghost", Icons.Trash);
                rm.HorizontalAlignment = HorizontalAlignment.Left;
                AutomationProperties.SetName(rm, L.T("Remove") + " " + L.T(title) + " " + (idx + 1));
                inner.Children.Add(rm);
                sp.Children.Add(Card(inner));
            }
            var add = Ui.Button("Add", () => { items.Add(make()); Changed(); Render(); }, "Btn.Ghost", Icons.Plus);
            add.HorizontalAlignment = HorizontalAlignment.Left; add.Margin = new Thickness(0, 6, 0, 0);
            AutomationProperties.SetName(add, L.T("Add") + " " + L.T(title));
            sp.Children.Add(add);
            return sp;
        }

        private FrameworkElement SystemTab()
        {
            var sp = new StackPanel();
            var sc = P.Obj(_p, "shortcuts");
            sp.Children.Add(Caption("Shortcuts and start"));
            sp.Children.Add(Switch(sc, "startMenu", "Start menu shortcut", "Opens the main program."));
            sp.Children.Add(Switch(sc, "desktop", "Desktop shortcut", "Offered on the shortcuts page, on by default."));
            sp.Children.Add(Switch(_p, "addToPath", "Put the install folder on PATH", "For your user only; uninstall takes it off again and leaves the rest of PATH exactly as it was."));
            sp.Children.Add(Switch(_p, "launchAfter", "Start the app after installing", "Offered on the finish page."));

            var pub = P.Str(_p, "publisher"); var name = P.Str(_p, "name");
            sp.Children.Add(ListEditor("Environment variables", "PATH and other list variables can only be appended or prepended, never replaced.", P.Arr(_p, "env"),
                () => new JsonObject { ["name"] = "", ["value"] = "", ["mode"] = "set" },
                o => { var s = new StackPanel(); s.Children.Add(Pair(Field(o, "name", "Name", null, true), Field(o, "value", "Value", null, true))); s.Children.Add(Options(o, "mode", "How it is written", ("set", "Set"), ("append", "Add to the end"), ("prepend", "Add to the front"))); return s; }));
            sp.Children.Add(ListEditor("Registry values", "Removed on uninstall.", P.Arr(_p, "registry"),
                () => new JsonObject { ["root"] = "HKCU", ["key"] = "Software\\" + (pub.Length > 0 ? pub : "Publisher") + "\\" + name, ["name"] = "", ["type"] = "string", ["value"] = "" },
                o => { var s = new StackPanel(); s.Children.Add(Options(o, "root", "Root", ("HKCU", "HKCU"), ("HKLM", "HKLM"))); s.Children.Add(Field(o, "key", "Key", null, true)); s.Children.Add(Pair(Field(o, "name", "Value name", "Empty for the default value."), Field(o, "value", "Data"))); s.Children.Add(Options(o, "type", "Type", ("string", "Text"), ("expand", "Text with variables"), ("dword", "Number"))); return s; }));
            sp.Children.Add(ListEditor("File types", "Opens the files with the main program. Uninstall clears a file type only if it still points at this app.", P.Arr(_p, "associations"),
                () => new JsonObject { ["ext"] = ".", ["description"] = "", ["icon"] = "" },
                o => Pair(Field(o, "ext", "Extension", "Like .myext."), Field(o, "description", "Description"))));
            sp.Children.Add(ListEditor("Windows services", "Services need an install for everyone.", P.Arr(_p, "services"),
                () => new JsonObject { ["name"] = "", ["displayName"] = "", ["description"] = "", ["exe"] = "", ["args"] = "", ["start"] = "auto" },
                o =>
                {
                    var s = new StackPanel();
                    s.Children.Add(Pair(Field(o, "name", "Service name", null, true), Field(o, "displayName", "Display name")));
                    s.Children.Add(Pair(Field(o, "exe", "Program", "An .exe inside the install folder.", true), Field(o, "args", "Arguments", null, true)));
                    s.Children.Add(Field(o, "description", "Description"));
                    s.Children.Add(Options(o, "start", "Starts", ("auto", "With Windows"), ("demand", "When asked"), ("disabled", "Never")));
                    return s;
                }));
            sp.Children.Add(ListEditor("Custom actions", "A program from the install folder, run after install or before uninstall.", P.Arr(_p, "actions"),
                () => new JsonObject { ["when"] = "install", ["exe"] = "", ["args"] = "", ["wait"] = true },
                o =>
                {
                    var s = new StackPanel();
                    s.Children.Add(Options(o, "when", "When", ("install", "After install"), ("uninstall", "Before uninstall")));
                    s.Children.Add(Pair(Field(o, "exe", "Program", null, true), Field(o, "args", "Arguments", null, true)));
                    s.Children.Add(Switch(o, "wait", "Wait for it to finish", "Setup carries on only after it ends."));
                    return s;
                }));

            sp.Children.Add(Caption("Prerequisites"));
            sp.Children.Add(DialogParts.Hint(L.T("Setup checks before installing. If one is missing it names it, offers the official download page and stops without changing anything.")));
            var prereqs = P.Arr(_p, "prereqs");
            foreach (var (id, label) in new[] { ("netfx48", ".NET Framework 4.8"), ("vcredist", "Visual C++ 2015-2022 (x64)"), ("webview2", "Microsoft Edge WebView2 Runtime") })
            {
                var has = prereqs.Any(x => x?.GetValue<string>() == id);
                var cb = DialogParts.SwitchRow(label, "", has, out var row);
                var pid = id;
                cb.Checked += (s, e) => { if (!prereqs.Any(x => x?.GetValue<string>() == pid)) prereqs.Add(pid); Changed(); };
                cb.Unchecked += (s, e) => { foreach (var x in prereqs.Where(x => x?.GetValue<string>() == pid).ToList()) prereqs.Remove(x); Changed(); };
                sp.Children.Add(row);
            }
            var cond = P.Obj(_p, "conditions");
            sp.Children.Add(Caption("Launch conditions"));
            sp.Children.Add(Options(cond, "minWindows", "Windows version", ("", "Any"), ("10", "Windows 10 or later"), ("11", "Windows 11")));
            sp.Children.Add(Switch(cond, "x64Only", "64-bit Windows only", "Setup stops on 32-bit Windows with that reason."));
            return sp;
        }

        // -------------------------------------------------------------- setup pages

        private FrameworkElement SetupTab()
        {
            var sp = new StackPanel();
            var pages = P.Obj(_p, "pages");
            sp.Children.Add(Caption("Pages"));
            foreach (var (id, label, sub) in new[] { ("welcome", "Welcome", "Name, version and publisher."), ("license", "License", "The license file, which must be accepted."), ("folder", "Install folder", "Can be changed."), ("shortcuts", "Shortcuts", "The desktop shortcut choice."), ("finish", "Finish", "Offers to start the app.") })
                sp.Children.Add(Switch(pages, id, label, sub));

            sp.Children.Add(Caption("Languages"));
            sp.Children.Add(DialogParts.Hint(L.T("Inno Setup and NSIS show a language picker; an MSI uses the first language.")));
            var langs = P.Arr(_p, "languages");
            var wrap = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            foreach (var (id, name) in _languages)
            {
                bool on = langs.Any(x => x?.GetValue<string>() == id);
                var lid = id;
                var b = Ui.Button(name, () =>
                {
                    var existing = langs.FirstOrDefault(x => x?.GetValue<string>() == lid);
                    if (existing != null) { if (langs.Count > 1) langs.Remove(existing); } else langs.Add(lid);
                    Changed(); Render();
                }, on ? "Btn.Accent" : "Btn.Chip");
                b.Margin = new Thickness(0, 0, 6, 6);
                AutomationProperties.SetName(b, name + (on ? ", " + L.T("on") : ", " + L.T("off")));
                L.SetLiteral(b, true);
                wrap.Children.Add(b);
            }
            sp.Children.Add(wrap);

            var theme = P.Obj(_p, "theme");
            sp.Children.Add(Caption("Look"));
            sp.Children.Add(Labelled("Wizard style", Options(theme, "style", "Wizard style", ("modern", "Modern"), ("classic", "Classic"))));
            sp.Children.Add(Labelled("Light or dark", Options(theme, "mode", "Light or dark", ("light", "Light"), ("dark", "Dark"), ("dynamic", "Follow Windows"))));
            sp.Children.Add(Labelled("Inno Setup palette", Options(theme, "palette", "Inno Setup palette", ("", "Default"), ("polar", "Polar"), ("slate", "Slate"), ("zircon", "Zircon"), ("windows11", "Windows 11"), ("stellar", "Stellar"))));
            sp.Children.Add(Field(theme, "backColor", "Background colour", "Like #1f2937; text colour is chosen to stay readable.", true));
            var br = P.Obj(_p, "branding");
            sp.Children.Add(Pair(FilePick(br, "wizardImage", "Side picture", "Bitmaps (*.bmp)|*.bmp", ".bmp only."), FilePick(br, "headerImage", "Header picture", "Bitmaps (*.bmp)|*.bmp", ".bmp only.")));

            var inputs = P.Obj(_p, "inputs");
            int fields = (inputs["fields"] as JsonArray)?.Count ?? 0, custom = (_p["customPages"] as JsonArray)?.Count ?? 0;
            sp.Children.Add(Caption("Settings page and custom pages"));
            var note = new StackPanel();
            note.Children.Add(Text(string.Format(L.T("This project has {0} settings fields and {1} custom pages. They are kept and built here."), fields, custom), 13, "B.Text"));
            note.Children.Add(Text(L.T("Placing their controls on the page is done in Installer Studio, which opens this same project."), 12.5, "B.TextSoft"));
            var open = Ui.Button("Open Installer Studio", () => Launch(_engine.Exe), "Btn.Ghost", Icons.Globe);
            open.HorizontalAlignment = HorizontalAlignment.Left; open.Margin = new Thickness(0, 8, 0, 0);
            note.Children.Add(open);
            sp.Children.Add(Card(note));
            return sp;
        }

        // -------------------------------------------------------------- signing

        private FrameworkElement SigningTab()
        {
            var sp = new StackPanel();
            var s = P.Obj(_p, "sign");
            bool on = P.Bool(s, "enabled");
            var mode = on ? (P.Str(s, "mode") == "pfx" ? "pfx" : "store") : "unsigned";
            // Unsigned is a full choice, and the default: every target builds, installs and passes the install test without a certificate.
            var seg = new Segmented("Signing", new[] { new Choice("unsigned", "Unsigned"), new Choice("store", "A certificate in my store"), new Choice("pfx", "A .pfx file") }, mode) { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 12) };
            seg.Changed += id =>
            {
                s["enabled"] = id != "unsigned";
                if (id != "unsigned") s["mode"] = id;
                Changed(); Render();
            };
            sp.Children.Add(Labelled("Signing", seg));
            if (!on)
            {
                sp.Children.Add(DialogParts.Banner(Icons.Check, L.T("These installers are built unsigned. Every target builds, installs and passes the install test without a certificate; each output is marked unsigned and nothing claims a signature. Windows SmartScreen may warn people who download an unsigned installer until it is known."), "plain"));
                return sp;
            }
            if (mode == "store") sp.Children.Add(Field(s, "thumbprint", "Thumbprint", "40 hex characters, for a certificate in your store.", true));
            else
            {
                sp.Children.Add(FilePick(s, "pfx", "Certificate file", "Certificates (*.pfx;*.p12)|*.pfx;*.p12"));
                sp.Children.Add(Field(s, "passwordEnv", "Password variable", "The name of an environment variable that holds the .pfx password at build time.", true));
                sp.Children.Add(DialogParts.Banner(Icons.Lock, L.T("The password itself is never asked for, saved in the project or shown in the log. Set the variable in the environment you build from."), "plain"));
            }
            sp.Children.Add(Field(s, "timestamp", "Timestamp server", null, true));
            sp.Children.Add(Field(s, "description", "Description shown by Windows"));
            sp.Children.Add(DialogParts.Hint(L.T("Signing uses signtool from the Windows SDK, and each output is checked for its signature after it is built. Switch back to Unsigned at any time.")));
            return sp;
        }
    }
}
