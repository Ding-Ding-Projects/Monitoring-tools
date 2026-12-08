using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MonitoringTools.Core.WebStudio;
using MonitoringTools.UI.Dialogs;

namespace MonitoringTools.UI.WebStudio
{
    /// <summary>
    /// The inspector: every setting of the selected element in nine sections, or the page and site settings when the page
    /// itself is selected. Layout and style values follow the breakpoint chosen in the top bar: at tablet or phone they
    /// are saved as overrides for that width only and marked with a dot.
    /// </summary>
    public sealed partial class WebStudioWindow
    {
        private static readonly (string Id, string Label, string Icon)[] Sections =
        {
            ("content", "Content", "M5 4h14v16H5zM8 8h8M8 12h8M8 16h5"),
            ("layout", "Layout", "M3 3h18v18H3zM3 9h18M9 9v12"),
            ("style", "Style", Icons.Palette),
            ("states", "States", "M12 4a8 8 0 1 1 0 16 8 8 0 0 1 0-16zM12 4v16"),
            ("responsive", "Responsive", "M2 5h13v10H2zM16 8h6v11h-6zM6 19h6"),
            ("data", "Data", "M5 6c0-1.7 3.1-3 7-3s7 1.3 7 3-3.1 3-7 3-7-1.3-7-3zM5 6v12c0 1.7 3.1 3 7 3s7-1.3 7-3V6"),
            ("actions", "Actions", Icons.Bolt),
            ("a11y", "Access", "M12 3a1.6 1.6 0 1 1 0 3.2A1.6 1.6 0 0 1 12 3zM5 8l7 1.5L19 8M12 9.5V14l-3 6M12 14l3 6"),
            ("advanced", "Advanced", Icons.Gear),
        };

        private void RenderInspector()
        {
            if (_page == null) return;
            var e = _sel == null ? null : _page.Root.Walk().FirstOrDefault(x => x.Id == _sel);
            _inspectorHost.Content = e == null || e == _page.Root ? PageInspector() : ElementInspector(e);
        }

        private static TextBlock Muted(string text, double size = 12)
        {
            var t = new TextBlock { Text = text, FontSize = size, TextWrapping = TextWrapping.Wrap };
            t.SetResourceReference(TextBlock.ForegroundProperty, "B.TextMute");
            return t;
        }

        private static TextBlock Heading(string text)
        {
            var t = new TextBlock { Text = text, FontSize = 12, FontWeight = FontWeights.Medium, Margin = new Thickness(0, 14, 0, 4), TextWrapping = TextWrapping.Wrap };
            t.SetResourceReference(TextBlock.ForegroundProperty, "B.TextSoft");
            return t;
        }

        // -------------------------------------------------------------- element

        private FrameworkElement ElementInspector(SiteElement e)
        {
            var kind = ElementCatalog.Get(e.Type);
            var dock = new DockPanel();

            // header: icon, name, type and id, then the element's own actions
            var head = new StackPanel { Margin = new Thickness(14, 12, 14, 8) };
            var top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var chip = Ui.IconChip(kind?.Icon ?? Icons.Box, SelBrush, new SolidColorBrush(Color.FromArgb(0x38, 0x8A, 0xB4, 0xFF)), 36, 20);
            chip.Margin = new Thickness(0, 0, 10, 0);
            top.Children.Add(chip);
            var nameBox = new TextBox { Style = Ui.Style("Input"), Text = e.Name, FontFamily = Ui.Font("F.Body"), FontSize = 14, ToolTip = "Element name, as Layers shows it" };
            AutomationProperties.SetName(nameBox, "Element name");
            Commit(nameBox, v => { if (v.Trim().Length > 0 && v != e.Name) Change("Renamed " + e.Name + " to " + v.Trim(), () => e.Name = v.Trim()); });
            Grid.SetColumn(nameBox, 1); top.Children.Add(nameBox);
            head.Children.Add(top);
            var meta = Muted((kind?.Label ?? e.Type) + " · " + e.Id, 11.5);
            meta.FontFamily = Ui.Font("F.Mono"); meta.Margin = new Thickness(46, 4, 0, 6);
            head.Children.Add(meta);
            var acts = new WrapPanel();
            var hide = Ui.Button(e.Hidden ? "Show" : "Hide", () => Change(e.Hidden ? "Showed " + e.Name : "Hid " + e.Name, () => e.Hidden = !e.Hidden, rebuildInspector: true), "Btn.Chip");
            var lockB = Ui.Button(e.Locked ? "Unlock" : "Lock", () => Change(e.Locked ? "Unlocked " + e.Name : "Locked " + e.Name, () => e.Locked = !e.Locked, rebuildInspector: true), "Btn.Chip");
            var dup = Ui.Button("Duplicate", DuplicateSelected, "Btn.Chip");
            var del = Ui.Button("Remove", DeleteSelected, "Btn.Chip");
            foreach (var b in new[] { hide, lockB, dup, del }) { b.Margin = new Thickness(0, 0, 6, 6); Ui.LetGrow(b); acts.Children.Add(b); }
            head.Children.Add(acts);

            // section chips
            var chips = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            foreach (var (id, label, icon) in Sections)
            {
                var sec = id;
                var b = Ui.Button(label, () => { _inspTab = sec; RenderInspector(); }, _inspTab == sec ? "Btn.Accent" : "Btn.Chip", icon);
                b.Margin = new Thickness(0, 0, 6, 6);
                AutomationProperties.SetName(b, label + " settings" + (_inspTab == sec ? " (open)" : ""));
                chips.Children.Add(b);
            }
            head.Children.Add(chips);
            var headBorder = new Border { Child = head, BorderThickness = new Thickness(0, 0, 0, 1) };
            headBorder.SetResourceReference(Border.BorderBrushProperty, "B.Line");
            DockPanel.SetDock(headBorder, Dock.Top);
            dock.Children.Add(headBorder);

            var body = new StackPanel { Margin = new Thickness(14, 4, 14, 24) };
            switch (_inspTab)
            {
                case "layout":
                    body.Children.Add(BreakpointNote());
                    foreach (var f in ElementCatalog.Layout) body.Children.Add(StyleRow(e, f));
                    break;
                case "style":
                    body.Children.Add(BreakpointNote());
                    foreach (var f in ElementCatalog.Style) body.Children.Add(StyleRow(e, f));
                    break;
                case "states":
                    body.Children.Add(Muted("Hover and keyboard focus. Written as :hover and :focus-visible rules; visitors who ask for reduced motion get no transition."));
                    foreach (var f in ElementCatalog.States) body.Children.Add(StyleRow(e, f, desktopOnly: true));
                    break;
                case "responsive": ResponsiveSection(e, body); break;
                case "data":
                    foreach (var f in ElementCatalog.Data) body.Children.Add(PropRow(e, f));
                    body.Children.Add(Heading("Collections in this site"));
                    body.Children.Add(Muted(_p.Collections.Count == 0 ? "None yet. Add one from the page settings (press Esc)." : string.Join(", ", _p.Collections.Select(c => c.Name + " (" + string.Join(", ", c.Fields) + ")"))));
                    var bound = e.Prop("bind-text");
                    if (bound.Length > 0) body.Children.Add(Muted("Shows now: " + (SiteGenerator.Resolve(_p, bound) ?? "nothing: no such collection field or setting")));
                    break;
                case "actions":
                    foreach (var f in ElementCatalog.Actions) body.Children.Add(PropRow(e, f));
                    break;
                case "a11y":
                    foreach (var f in ElementCatalog.Accessibility) body.Children.Add(PropRow(e, f));
                    body.Children.Add(ContrastNote(e));
                    break;
                case "advanced":
                    foreach (var f in ElementCatalog.Advanced) body.Children.Add(PropRow(e, f));
                    break;
                default:
                    if (kind == null || kind.Content.Count == 0) body.Children.Add(Muted("This element has no content settings. Its look is in Layout and Style."));
                    else foreach (var f in kind.Content) body.Children.Add(PropRow(e, f));
                    break;
            }
            if (_compactInspector)
            {
                // In a short window the header scrolls with the settings, so the section chips never squeeze the settings out.
                dock.Children.Remove(headBorder);
                return Scroll(new StackPanel { Children = { headBorder, body } });
            }
            dock.Children.Add(Scroll(body));
            return dock;
        }

        private FrameworkElement BreakpointNote()
        {
            if (_bp == Breakpoints.Desktop) return Muted("Editing desktop values. Switch to Tablet or Phone in the top bar to set values for that width only.");
            var t = new TextBlock { Text = string.Format(Core.Language.T("Editing {0} values: what you set here applies at that width only and is marked with a dot."), Core.Language.T(_bp == Breakpoints.Phone ? "phone" : "tablet")), FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = SelBrush };
            return t;
        }

        private void ResponsiveSection(SiteElement e, StackPanel body)
        {
            body.Children.Add(Muted("Layout and style values set for one width override the desktop value there. The top bar's breakpoint decides which width you are editing."));
            foreach (var bp in new[] { Breakpoints.Tablet, Breakpoints.Phone })
            {
                body.Children.Add(Heading((bp == Breakpoints.Phone ? "Phone" : "Tablet") + " · " + Breakpoints.Media(bp)));
                if (!e.Overrides.TryGetValue(bp, out var o) || o.Count == 0) { body.Children.Add(Muted("No overrides: it looks like desktop, scaled to the width.")); continue; }
                foreach (var kv in o.ToList())
                {
                    var row = new Grid { Margin = new Thickness(0, 2, 0, 2) };
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    var t = new TextBlock { Text = "●  " + kv.Key + ": " + kv.Value, FontSize = 12.5, FontFamily = Ui.Font("F.Mono"), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
                    t.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
                    row.Children.Add(t);
                    var key = kv.Key; var which = bp;
                    var reset = Ui.Button("Reset", () => Change("Reset " + key + " on " + which, () => e.SetStyle(key, null, which), rebuildInspector: true), "Btn.Chip");
                    reset.Margin = new Thickness(8, 0, 0, 0);
                    Grid.SetColumn(reset, 1); row.Children.Add(reset);
                    body.Children.Add(row);
                }
                var which2 = bp;
                var all = Ui.Button("Reset " + (bp == Breakpoints.Phone ? "phone" : "tablet") + " to desktop", () => Change("Reset " + which2 + " to desktop for " + e.Name, () => e.ResetBreakpoint(which2), rebuildInspector: true), "Btn.Ghost");
                all.HorizontalAlignment = HorizontalAlignment.Left; all.Margin = new Thickness(0, 6, 0, 0);
                body.Children.Add(all);
            }
        }

        private FrameworkElement ContrastNote(SiteElement e)
        {
            Color? Parse(string v)
            {
                var b = Css(v) as SolidColorBrush;
                return b?.Color;
            }
            var fg = Parse(e.StyleAt("color", Breakpoints.Desktop) ?? "var(--ink)");
            var bg = Parse(e.StyleAt("background", Breakpoints.Desktop) ?? "var(--paper)");
            if (fg == null || bg == null) return Muted("Contrast: set a text colour and a solid fill to check them.");
            double L(Color c)
            {
                double Ch(byte x) { double s = x / 255.0; return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4); }
                return 0.2126 * Ch(c.R) + 0.7152 * Ch(c.G) + 0.0722 * Ch(c.B);
            }
            double l1 = L(fg.Value), l2 = L(bg.Value);
            double ratio = (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
            bool pass = ratio >= 4.5;
            var t = new TextBlock { Text = string.Format(CultureInfo.CurrentCulture, Core.Language.T(pass ? "Contrast {0:0.0} : 1. Passes AA for body text." : "Contrast {0:0.0} : 1. Below 4.5 : 1, so body text is hard to read. Darken the text or lighten the fill."), ratio), FontSize = 12.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 0) };
            t.SetResourceReference(TextBlock.ForegroundProperty, pass ? "B.Mint" : "B.Amber");
            return t;
        }

        private FrameworkElement PropRow(SiteElement e, FieldSpec f) =>
            FieldRow(f, () => e.Prop(f.Key), v => Change((v.Length == 0 ? "Cleared " : "Changed ") + f.Label + " on " + e.Name, () => { if (v.Length == 0) e.Props.Remove(f.Key); else e.Props[f.Key] = v; }), false);

        private FrameworkElement StyleRow(SiteElement e, FieldSpec f, bool desktopOnly = false)
        {
            var bp = desktopOnly ? Breakpoints.Desktop : _bp;
            return FieldRow(f, () => e.StyleAt(f.Key, bp) ?? "", v => Change((v.Length == 0 ? "Cleared " : "Changed ") + f.Label + (bp == Breakpoints.Desktop ? "" : " (" + bp + ")") + " on " + e.Name, () => e.SetStyle(f.Key, v, bp)), e.IsOverridden(f.Key, bp));
        }

        // -------------------------------------------------------------- one field

        private FrameworkElement FieldRow(FieldSpec f, Func<string> get, Action<string> set, bool overridden)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            var labelRow = new Grid();
            labelRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            labelRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var label = new TextBlock { Text = (overridden ? "●  " : "") + Core.Language.T(f.Label), FontSize = 12, FontWeight = FontWeights.Medium, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
            if (overridden) label.Foreground = SelBrush; else label.SetResourceReference(TextBlock.ForegroundProperty, "B.TextSoft");
            labelRow.Children.Add(label);
            var current = get() ?? "";
            if (current.Length > 0 && f.Kind != FieldKind.Switch)
            {
                var reset = new Button { Style = Ui.Style("Btn.Chip"), Content = Core.Language.T("Reset"), Margin = new Thickness(8, 0, 0, 0), ToolTip = "Clear this value" };
                Ui.LetGrow(reset);
                AutomationProperties.SetName(reset, "Reset " + f.Label);
                reset.Click += (s, a) => { set(""); RenderInspector(); };
                Grid.SetColumn(reset, 1); labelRow.Children.Add(reset);
            }
            sp.Children.Add(labelRow);

            FrameworkElement control;
            switch (f.Kind)
            {
                case FieldKind.Choice:
                    {
                        var choices = f.Choices.Select(c => new Choice(c, c.Length == 0 ? Core.Language.T("Default") : c)).ToList();
                        if (!choices.Any(c => c.Id == current)) choices.Insert(0, new Choice(current, current));
                        var dd = new Dropdown(f.Label, choices, current) { Margin = new Thickness(0, 4, 0, 0) };
                        dd.Changed += id => { set(id ?? ""); };
                        control = dd; break;
                    }
                case FieldKind.Switch:
                    {
                        var cb = new CheckBox { Style = Ui.Style("Switch"), IsChecked = current == "true", Content = new TextBlock { Text = Core.Language.T(f.Label), TextWrapping = TextWrapping.Wrap }, Margin = new Thickness(0, 4, 0, 0) };
                        AutomationProperties.SetName(cb, Core.Language.T(f.Label));
                        AutomationProperties.SetName(cb, f.Label);
                        cb.Checked += (s, a) => set("true");
                        cb.Unchecked += (s, a) => set("");
                        label.Visibility = Visibility.Collapsed;
                        control = cb; break;
                    }
                case FieldKind.Multiline:
                    {
                        var tb = new TextBox { Style = Ui.Style("Input.Multi"), Text = current, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 90, MaxHeight = 220, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(0, 4, 0, 0) };
                        AutomationProperties.SetName(tb, f.Label);
                        Commit(tb, v => { if (v != (get() ?? "")) set(v); }, multiline: true);
                        control = tb; break;
                    }
                default:
                    {
                        var tb = new TextBox { Style = Ui.Style("Input"), Text = current, Margin = new Thickness(0, 4, 0, 0) };
                        if (f.Kind == FieldKind.Text) tb.FontFamily = Ui.Font("F.Body");
                        AutomationProperties.SetName(tb, f.Label);
                        Commit(tb, v => { if (v != (get() ?? "")) set(v.Trim()); });
                        if (f.Kind == FieldKind.Color)
                        {
                            var g = new Grid { Margin = new Thickness(0, 4, 0, 0) };
                            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                            var sw = new Border { Width = 28, Height = 28, CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 8, 0), Background = Css(current) ?? Brushes.Transparent, VerticalAlignment = VerticalAlignment.Center };
                            sw.SetResourceReference(Border.BorderBrushProperty, "B.LineStrong");
                            tb.TextChanged += (s, a) => sw.Background = Css(tb.Text) ?? Brushes.Transparent;
                            tb.Margin = new Thickness(0);
                            g.Children.Add(sw); Grid.SetColumn(tb, 1); g.Children.Add(tb);
                            control = g;
                        }
                        else control = tb;
                        break;
                    }
            }
            sp.Children.Add(control);
            if (!string.IsNullOrEmpty(f.Help)) { var h = Muted(f.Help, 11.5); h.Margin = new Thickness(0, 4, 0, 0); sp.Children.Add(h); }
            return sp;
        }

        /// <summary>Calls <paramref name="commit"/> with the text when the box loses focus or Enter is pressed (Ctrl+Enter in a multi-line box).</summary>
        private static void Commit(TextBox tb, Action<string> commit, bool multiline = false)
        {
            tb.LostKeyboardFocus += (s, e) => commit(tb.Text);
            tb.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter && (!multiline || (Keyboard.Modifiers & ModifierKeys.Control) != 0)) { e.Handled = true; commit(tb.Text); }
            };
        }

        // -------------------------------------------------------------- page and site

        private FrameworkElement PageInspector()
        {
            var sp = new StackPanel { Margin = new Thickness(14, 12, 14, 24) };
            var title = new TextBlock { Text = _page.Name, FontSize = 18, FontWeight = FontWeights.Medium, TextWrapping = TextWrapping.Wrap };
            title.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            sp.Children.Add(title);
            var sub = Muted("Page " + _page.Route + " · " + (_page.Root.Walk().Count() - 1) + " elements. Select an element on the page or in Layers to see every setting it has.");
            sub.Margin = new Thickness(0, 4, 0, 6);
            sp.Children.Add(sub);

            sp.Children.Add(Heading("Page"));
            var page = _page;
            sp.Children.Add(FieldRow(new FieldSpec("name", "Page name", FieldKind.Text), () => page.Name, v => { if (v.Length > 0) Change("Renamed the page to " + v, () => page.Name = v, rebuildInspector: true); }, false));
            sp.Children.Add(FieldRow(new FieldSpec("route", "Route", FieldKind.Text, "Starts with /. Two pages cannot share a route."), () => page.Route, v =>
            {
                var r = "/" + v.Trim().Trim('/');
                if (_p.Pages.Any(x => x != page && x.Route == r)) { _statusAction.Text = string.Format(Core.Language.T("Another page already uses {0}."), r); RenderInspector(); return; }
                Change("Changed the route of " + page.Name + " to " + r, () => page.Route = r, rebuildInspector: true);
            }, false));
            foreach (var f in ElementCatalog.Layout.Where(x => x.Key == "padding" || x.Key == "gap")) sp.Children.Add(StyleRow(page.Root, f));
            sp.Children.Add(StyleRow(page.Root, ElementCatalog.Style[0]));

            sp.Children.Add(Heading("Site"));
            sp.Children.Add(FieldRow(new FieldSpec("title", "Site title", FieldKind.Text), () => _p.Title, v => { if (v.Length > 0) Change("Renamed the site to " + v, () => _p.Title = v); _projectText.Text = _p.Title + "  ·  " + _p.Name; }, false));
            sp.Children.Add(FieldRow(new FieldSpec("port", "Port on this computer", FieldKind.Number, "Used when deploying to this computer. 1024 to 65535."), () => _p.Port.ToString(CultureInfo.InvariantCulture), v =>
            {
                if (int.TryParse(v, out var port) && port >= 1024 && port <= 65535) Change("Changed the port to " + port, () => _p.Port = port);
                else { _statusAction.Text = Core.Language.T("The port must be a number from 1024 to 65535."); RenderInspector(); }
            }, false));

            sp.Children.Add(Heading("Theme tokens"));
            sp.Children.Add(Muted("Elements can use these as var(--brand), var(--ink) and so on. Change a token and every element that uses it follows."));
            foreach (var (key, label, kind) in new[] { ("brand", "Brand colour", FieldKind.Color), ("ink", "Text colour", FieldKind.Color), ("paper", "Page colour", FieldKind.Color), ("line", "Line colour", FieldKind.Color), ("font", "Font", FieldKind.Text), ("radius", "Corner radius", FieldKind.Length), ("lang", "Language", FieldKind.Text) })
            {
                var k = key;
                sp.Children.Add(FieldRow(new FieldSpec(k, label, kind), () => _p.Tokens.TryGetValue(k, out var t) ? t : "", v => Change("Changed the " + label.ToLowerInvariant() + " token", () => { if (v.Length == 0) _p.Tokens.Remove(k); else _p.Tokens[k] = v; }), false));
            }

            sp.Children.Add(Heading("Data collections"));
            sp.Children.Add(Muted("Each collection is a small table: the first line names the fields, each further line is a row, cells split by |. Cards repeat for each row; Text from binds to a field."));
            foreach (var c in _p.Collections.ToList())
            {
                var coll = c;
                sp.Children.Add(FieldRow(new FieldSpec("coll", coll.Name + " · " + coll.Rows.Count + " rows", FieldKind.Multiline), () => CollectionText(coll), v => Change("Edited the collection " + coll.Name, () => ParseCollection(coll, v), rebuildInspector: true), false));
                var rm = Ui.Button("Remove " + coll.Name, () => Change("Removed the collection " + coll.Name, () => _p.Collections.Remove(coll), rebuildInspector: true), "Btn.Chip");
                rm.HorizontalAlignment = HorizontalAlignment.Left; rm.Margin = new Thickness(0, 6, 0, 0);
                sp.Children.Add(rm);
            }
            var add = Ui.Button("Add a collection", () =>
            {
                int i = _p.Collections.Count + 1;
                Change("Added a collection", () => _p.Collections.Add(new SiteCollection { Name = "Collection " + i, Fields = new List<string> { "name", "detail" }, Rows = new List<Dictionary<string, string>> { new Dictionary<string, string> { ["name"] = "First", ["detail"] = "Its detail" } } }), rebuildInspector: true);
            }, "Btn.Ghost", Icons.Plus);
            add.HorizontalAlignment = HorizontalAlignment.Left; add.Margin = new Thickness(0, 10, 0, 0);
            sp.Children.Add(add);

            sp.Children.Add(Heading("Deployments"));
            if (_p.Deployments.Count == 0) sp.Children.Add(Muted("Not deployed yet. Deploy in the top bar builds, ships and checks it in one click."));
            foreach (var d in _p.Deployments.OrderByDescending(x => x.At).Take(6))
                sp.Children.Add(Muted("v" + d.Version + " · " + d.Target + " · " + d.At.ToString("yyyy-MM-dd HH:mm") + " · " + (d.Ok ? "live at " + d.Url : "failed: " + d.Note)));
            return Scroll(sp);
        }

        private static string CollectionText(SiteCollection c) =>
            string.Join("|", c.Fields) + "\n" + string.Join("\n", c.Rows.Select(r => string.Join("|", c.Fields.Select(f => r.TryGetValue(f, out var v) ? v : ""))));

        private static void ParseCollection(SiteCollection c, string text)
        {
            var lines = (text ?? "").Replace("\r", "").Split('\n').Where(l => l.Trim().Length > 0).ToList();
            if (lines.Count == 0) { c.Rows.Clear(); return; }
            c.Fields = lines[0].Split('|').Select(x => x.Trim()).Where(x => x.Length > 0).Distinct().ToList();
            c.Rows = lines.Skip(1).Select(l =>
            {
                var cells = l.Split('|');
                var row = new Dictionary<string, string>(StringComparer.Ordinal);
                for (int i = 0; i < c.Fields.Count; i++) row[c.Fields[i]] = i < cells.Length ? cells[i].Trim() : "";
                return row;
            }).ToList();
        }
    }
}
