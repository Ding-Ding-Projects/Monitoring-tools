using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MonitoringTools.Core.WebStudio;

namespace MonitoringTools.UI.WebStudio
{
    /// <summary>The left panel: the element palette, the layers tree and the pages list.</summary>
    public sealed partial class WebStudioWindow
    {
        private string _paletteFilter = "";
        private TextBox _paletteSearch;

        private void RenderLeft()
        {
            _leftTabs.Children.Clear();
            foreach (var (id, label, icon) in new[] { ("elements", "Elements", "M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM16.5 13v7M13 16.5h7"), ("layers", "Layers", "M12 3l9 5-9 5-9-5zM3 13l9 5 9-5"), ("pages", "Pages", Icons.File) })
            {
                var tab = id;
                var b = Ui.Button(label, () => { _leftTab = tab; RenderLeft(); }, _leftTab == tab ? "Btn.Accent" : "Btn.Ghost", icon);
                b.Margin = new Thickness(0, 0, 6, 6);
                AutomationProperties.SetName(b, label + (_leftTab == tab ? " (open)" : ""));
                _leftTabs.Children.Add(b);
            }
            _leftHost.Content = _leftTab == "layers" ? LayersPanel() : _leftTab == "pages" ? PagesPanel() : ElementsPanel();
        }

        private static TextBlock Caption(string text)
        {
            var t = new TextBlock { Text = text, FontSize = 11.5, FontWeight = FontWeights.Medium, Margin = new Thickness(14, 12, 14, 6), TextWrapping = TextWrapping.Wrap };
            t.SetResourceReference(TextBlock.ForegroundProperty, "B.TextMute");
            return t;
        }

        private static ScrollViewer Scroll(FrameworkElement content) =>
            new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false };

        // -------------------------------------------------------------- elements

        private StackPanel _paletteList;

        private FrameworkElement ElementsPanel()
        {
            var dock = new DockPanel();
            if (_paletteSearch == null)
            {
                _paletteSearch = new TextBox { Style = Ui.Style("Input"), FontFamily = Ui.Font("F.Body"), FontSize = 13, Margin = new Thickness(12, 2, 12, 6), ToolTip = "Search elements" };
                AutomationProperties.SetName(_paletteSearch, "Search elements");
                _paletteSearch.TextChanged += (s, e) => { _paletteFilter = _paletteSearch.Text.Trim(); FillPalette(); };
            }
            if (_paletteSearch.Parent is Panel old) old.Children.Remove(_paletteSearch);
            DockPanel.SetDock(_paletteSearch, Dock.Top);
            dock.Children.Add(_paletteSearch);
            _paletteList = new StackPanel { Margin = new Thickness(0, 0, 0, 16) };
            FillPalette();
            dock.Children.Add(Scroll(_paletteList));
            return dock;
        }

        private void FillPalette()
        {
            if (_paletteList == null) return;
            var sp = _paletteList;
            sp.Children.Clear();
            var hint = new TextBlock { Text = "Drag onto the page or the layers, or press Enter on a tile to add it after the selection.", FontSize = 11.5, Margin = new Thickness(14, 0, 14, 4), TextWrapping = TextWrapping.Wrap };
            hint.SetResourceReference(TextBlock.ForegroundProperty, "B.TextMute");
            sp.Children.Add(hint);
            int shown = 0;
            foreach (var cat in ElementCatalog.Categories)
            {
                var kinds = ElementCatalog.Kinds.Where(k => k.Category == cat && (_paletteFilter.Length == 0 || k.Label.IndexOf(_paletteFilter, StringComparison.OrdinalIgnoreCase) >= 0 || Core.Language.T(k.Label).IndexOf(_paletteFilter, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
                if (kinds.Count == 0) continue;
                sp.Children.Add(Caption(cat.ToUpperInvariant()));
                var wrap = new WrapPanel { Margin = new Thickness(10, 0, 6, 0) };
                foreach (var k in kinds) { wrap.Children.Add(Tile(k)); shown++; }
                sp.Children.Add(wrap);
            }
            if (shown == 0) sp.Children.Add(Caption("No element matches. Clear the search to see all of them."));
        }

        private Button Tile(ElementKind k)
        {
            var content = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
            var icon = Ui.Icon(k.Icon, Ui.Res("B.Mint"), 20, 1.8);
            icon.HorizontalAlignment = HorizontalAlignment.Center;
            content.Children.Add(icon);
            var t = new TextBlock { Text = k.Label, FontSize = 11.5, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };
            t.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            content.Children.Add(t);
            var b = new Button { Style = Ui.Style("Btn.Row"), Content = content, Width = 80, MinHeight = 68, Height = double.NaN, Padding = new Thickness(4, 8, 4, 8), Margin = new Thickness(0, 0, 4, 4), HorizontalContentAlignment = HorizontalAlignment.Center, ToolTip = "Add " + k.Label + " (drag, or press Enter)" };
            b.SetResourceReference(Control.BackgroundProperty, "B.Raised");
            AutomationProperties.SetName(b, "Add " + k.Label);
            b.Click += (s, e) => AddElement(k.Type);
            Point start = default; bool pressed = false;
            b.PreviewMouseLeftButtonDown += (s, e) => { start = e.GetPosition(b); pressed = true; };
            b.PreviewMouseLeftButtonUp += (s, e) => pressed = false;
            b.PreviewMouseMove += (s, e) =>
            {
                if (!pressed || e.LeftButton != MouseButtonState.Pressed) return;
                var pos = e.GetPosition(b);
                if (Math.Abs(pos.X - start.X) < 6 && Math.Abs(pos.Y - start.Y) < 6) return;
                pressed = false;
                b.Opacity = 0.4;
                _dropHint.Text = string.Format(Core.Language.T("Dragging {0}: drop it on the page or in Layers. Esc cancels."), k.Label);
                try { DragDrop.DoDragDrop(b, new DataObject(NewFormat, k.Type), DragDropEffects.Copy); }
                finally { b.Opacity = 1; _dropHint.Text = ""; ClearDropMarks(); }
            };
            return b;
        }

        // -------------------------------------------------------------- layers

        private FrameworkElement LayersPanel()
        {
            var sp = new StackPanel { Margin = new Thickness(8, 4, 8, 16) };
            var pageRow = LayerRow(_page.Root, 0);
            sp.Children.Add(pageRow);
            void Add(SiteElement parent, int depth)
            {
                if (_collapsed.Contains(parent.Id)) return;
                foreach (var c in parent.Children)
                {
                    sp.Children.Add(LayerRow(c, depth));
                    if (c.Children.Count > 0) Add(c, depth + 1);
                }
            }
            Add(_page.Root, 1);
            if (_page.Root.Children.Count == 0) sp.Children.Add(Caption("This page is empty. Drag an element from Elements onto the page."));
            return Scroll(sp);
        }

        private Button LayerRow(SiteElement e, int depth)
        {
            var kind = ElementCatalog.Get(e.Type);
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bool hasKids = e.Children.Count > 0;
            var chev = new Button { Style = Ui.Style("Btn.Icon"), Width = 24, Height = 24, Padding = new Thickness(0), Visibility = hasKids ? Visibility.Visible : Visibility.Hidden, Focusable = hasKids };
            var cp = Ui.Icon(Icons.Chevron, Ui.Res("B.TextMute"), 12, 2);
            if (_collapsed.Contains(e.Id)) { cp.RenderTransformOrigin = new Point(0.5, 0.5); cp.RenderTransform = new RotateTransform(-90); }
            chev.Content = cp;
            AutomationProperties.SetName(chev, (_collapsed.Contains(e.Id) ? "Expand " : "Collapse ") + e.Name);
            chev.Click += (s, a) => { a.Handled = true; if (!_collapsed.Remove(e.Id)) _collapsed.Add(e.Id); RenderLeft(); };
            g.Children.Add(chev);
            var icon = Ui.Icon(kind?.Icon ?? Icons.Box, Ui.Res(e.Id == _sel ? "B.Mint" : "B.TextSoft"), 15, 1.8);
            icon.Margin = new Thickness(2, 0, 8, 0); icon.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(icon, 1); g.Children.Add(icon);
            // The name and the element type share one column, the type under the name, so a narrow panel or large text still
            // leaves the name the whole row to wrap in.
            var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 3, 0, 3) };
            var name = new TextBlock { Text = e.Name + (e.Hidden ? "  (hidden)" : "") + (e.Locked ? "  (locked)" : ""), FontSize = 13, TextWrapping = TextWrapping.Wrap };
            name.SetResourceReference(TextBlock.ForegroundProperty, e.Hidden ? "B.TextMute" : "B.Text");
            texts.Children.Add(name);
            var tag = new TextBlock { Text = e.Type, FontSize = 11, FontFamily = Ui.Font("F.Mono"), TextWrapping = TextWrapping.Wrap };
            tag.SetResourceReference(TextBlock.ForegroundProperty, "B.TextMute");
            Core.Language.SetLiteral(tag, true);
            texts.Children.Add(tag);
            Grid.SetColumn(texts, 2); g.Children.Add(texts);

            var b = new Button { Style = Ui.Style("Btn.Row"), Content = g, MinHeight = 34, Height = double.NaN, Padding = new Thickness(4 + depth * 14, 2, 10, 2), Margin = new Thickness(0, 0, 0, 2), Tag = e.Id, AllowDrop = true };
            if (e.Id == _sel || (e == _page.Root && _sel == null)) b.SetResourceReference(Control.BackgroundProperty, "B.SecondaryContainer");
            AutomationProperties.SetName(b, e.Name + ", " + (kind?.Label ?? e.Type) + (e.Id == _sel ? ", selected" : ""));
            b.Click += (s, a) => Select(e == _page.Root ? null : e.Id);
            if (e != _page.Root)
            {
                Point start = default; bool pressed = false;
                b.PreviewMouseLeftButtonDown += (s, a) => { start = a.GetPosition(b); pressed = true; };
                b.PreviewMouseLeftButtonUp += (s, a) => pressed = false;
                b.PreviewMouseMove += (s, a) =>
                {
                    if (!pressed || a.LeftButton != MouseButtonState.Pressed || e.Locked) return;
                    var pos = a.GetPosition(b);
                    if (Math.Abs(pos.Y - start.Y) < 6 && Math.Abs(pos.X - start.X) < 6) return;
                    pressed = false;
                    try { DragDrop.DoDragDrop(b, new DataObject(MoveFormat, e.Id), DragDropEffects.Move); }
                    finally { ClearDropMarks(); _dropHint.Text = ""; }
                };
            }
            b.DragOver += (s, a) => { a.Effects = DropTarget(e, a.Data, out var label) ? (a.Data.GetDataPresent(NewFormat) ? DragDropEffects.Copy : DragDropEffects.Move) : DragDropEffects.None; MarkDrop(b, label); a.Handled = true; };
            b.DragLeave += (s, a) => ClearDropMarks();
            b.Drop += (s, a) => { a.Handled = true; ClearDropMarks(); DropOn(e, a.Data); };
            return b;
        }

        // -------------------------------------------------------------- pages

        private FrameworkElement PagesPanel()
        {
            var sp = new StackPanel { Margin = new Thickness(8, 4, 8, 16) };
            foreach (var page in _p.Pages)
            {
                var pg = page;
                var g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var icon = Ui.Icon(Icons.File, Ui.Res(pg == _page ? "B.Mint" : "B.TextSoft"), 15, 1.8);
                icon.Margin = new Thickness(0, 0, 10, 0); icon.VerticalAlignment = VerticalAlignment.Center;
                g.Children.Add(icon);
                var n = new TextBlock { Text = pg.Name, FontSize = 13, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
                n.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
                Grid.SetColumn(n, 1); g.Children.Add(n);
                var r = new TextBlock { Text = pg.Route, FontSize = 11.5, FontFamily = Ui.Font("F.Mono"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
                r.SetResourceReference(TextBlock.ForegroundProperty, "B.TextMute");
                Grid.SetColumn(r, 2); g.Children.Add(r);
                var b = new Button { Style = Ui.Style("Btn.Row"), Content = g, MinHeight = 42, Height = double.NaN, Padding = new Thickness(12, 4, 12, 4), Margin = new Thickness(0, 0, 0, 2) };
                if (pg == _page) b.SetResourceReference(Control.BackgroundProperty, "B.SecondaryContainer");
                AutomationProperties.SetName(b, pg.Name + " page, " + pg.Route + (pg == _page ? ", open" : ""));
                b.Click += (s, e) => { _page = pg; _sel = null; RenderAll(); };
                sp.Children.Add(b);
            }
            var add = Ui.Button("New page", () =>
            {
                int i = _p.Pages.Count + 1;
                while (_p.Pages.Any(x => x.Name == "Page " + i || x.Route == "/page-" + i)) i++;
                var np = SitePage.Blank("Page " + i, "/page-" + i);
                Change("Added a page", () => _p.Pages.Add(np));
                _page = np; _sel = null; RenderAll();
            }, "Btn.Ghost", Icons.Plus);
            add.Margin = new Thickness(4, 10, 0, 0); add.HorizontalAlignment = HorizontalAlignment.Left;
            sp.Children.Add(add);
            if (_p.Pages.Count > 1)
            {
                var del = Ui.Button("Remove this page", () =>
                {
                    var gone = _page;
                    var dlg = new ConfirmWindow("Remove the page " + gone.Name + "?", "Its elements go with it. Undo brings it back.", "Remove", danger: true);
                    dlg.Confirmed += _ => { Change("Removed the page " + gone.Name, () => _p.Pages.Remove(gone)); _page = _p.Pages[0]; _sel = null; RenderAll(); };
                    dlg.Show();
                }, "Btn.Danger", Icons.Trash);
                del.Margin = new Thickness(4, 6, 0, 0); del.HorizontalAlignment = HorizontalAlignment.Left;
                sp.Children.Add(del);
            }
            sp.Children.Add(Caption("Select the page itself (Esc) to rename it, change its route, or edit the site's theme."));
            return Scroll(sp);
        }
    }
}
