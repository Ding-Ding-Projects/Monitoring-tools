using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using MonitoringTools.Core.WebStudio;

namespace MonitoringTools.UI.WebStudio
{
    /// <summary>
    /// The canvas: the page drawn at the chosen breakpoint's width and scaled to fit, every element selectable by click
    /// and a drop target for new and moved elements. It is a faithful sketch of the generated page; Preview shows the
    /// real HTML in the browser.
    /// </summary>
    public sealed partial class WebStudioWindow
    {
        private static readonly Brush SelBrush = new SolidColorBrush(Color.FromRgb(0x8A, 0xB4, 0xFF));
        private static readonly Brush DropBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0x8F, 0xB1));
        private ScrollViewer _canvasScroll;
        private Border _sheet;
        private readonly List<Control> _dropMarked = new List<Control>();
        private readonly List<Border> _dropFrames = new List<Border>();

        private FrameworkElement BuildCanvasArea()
        {
            var dock = new DockPanel();
            var top = new WrapPanel { Margin = new Thickness(14, 8, 14, 8) };
            top.Children.Add(_crumb);
            top.Children.Add(_dropHint);
            var topBorder = new Border { Child = top, BorderThickness = new Thickness(0, 0, 0, 1) };
            topBorder.SetResourceReference(Border.BorderBrushProperty, "B.Line");
            DockPanel.SetDock(topBorder, Dock.Top);
            dock.Children.Add(topBorder);
            _sheet = new Border { Background = new SolidColorBrush(Color.FromRgb(0xFB, 0xF8, 0xF3)), CornerRadius = new CornerRadius(6), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(24), AllowDrop = true, SnapsToDevicePixels = true };
            _sheet.Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 24, ShadowDepth = 4, Opacity = 0.35 };
            AutomationProperties.SetName(_sheet, "The page being edited");
            _sheet.MouseLeftButtonDown += (s, e) => { if (e.OriginalSource == _sheet) Select(null); };
            _sheet.DragOver += (s, e) => { e.Effects = DropTarget(_page.Root, e.Data, out var label) ? Effect(e.Data) : DragDropEffects.None; _dropHint.Text = label; e.Handled = true; };
            _sheet.Drop += (s, e) => { e.Handled = true; ClearDropMarks(); DropOn(_page.Root, e.Data); };
            _canvasScroll = new ScrollViewer { Content = _sheet, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Focusable = false };
            _canvasScroll.SetResourceReference(Control.BackgroundProperty, "B.Sunken");
            _canvasScroll.SizeChanged += (s, e) => FitSheet();
            dock.Children.Add(_canvasScroll);
            return dock;
        }

        private static DragDropEffects Effect(IDataObject d) => d.GetDataPresent(NewFormat) ? DragDropEffects.Copy : DragDropEffects.Move;

        private void FitSheet()
        {
            if (_sheet == null || _canvasScroll == null) return;
            double w = Breakpoints.Width(_bp);
            double avail = Math.Max(200, _canvasScroll.ViewportWidth - 48);
            double s = Math.Min(1, avail / w);
            _sheet.Width = w;
            _sheet.LayoutTransform = s < 0.999 ? new ScaleTransform(s, s) : Transform.Identity;
        }

        private void RenderCanvas()
        {
            if (_sheet == null || _page == null) return;
            _dropFrames.Clear();
            var body = new StackPanel { MinHeight = 520 };
            foreach (var e in _page.Root.Children) body.Children.Add(Frame(e, true));
            if (_page.Root.Children.Count == 0)
                body.Children.Add(EmptyDrop("This page is empty. Drag elements here from the Elements panel.", 320));
            _sheet.Child = body;
            ApplyBox(_sheet, _page.Root);
            FitSheet();
            RenderStatus();
        }

        // -------------------------------------------------------------- one element

        /// <summary>The element drawn inside a frame that shows selection and takes clicks and drops.</summary>
        private Border Frame(SiteElement e, bool block)
        {
            var visual = Visual(e);
            var frame = new Border { Child = visual, BorderThickness = new Thickness(2), BorderBrush = Brushes.Transparent, Tag = e.Id, AllowDrop = true, Background = Brushes.Transparent, Cursor = Cursors.Arrow };
            if (e.Hidden) frame.Opacity = 0.35;
            if (e.Id == _sel)
            {
                frame.BorderBrush = SelBrush;
                frame.BorderThickness = new Thickness(2);
            }
            AutomationProperties.SetName(frame, e.Name + (e.Id == _sel ? ", selected" : ""));
            frame.MouseEnter += (s, a) => { if (e.Id != _sel) frame.BorderBrush = new SolidColorBrush(Color.FromArgb(0x80, 0x8A, 0xB4, 0xFF)); };
            frame.MouseLeave += (s, a) => { if (e.Id != _sel && !_dropFrames.Contains(frame)) frame.BorderBrush = Brushes.Transparent; };
            frame.MouseLeftButtonDown += (s, a) => { a.Handled = true; Select(e.Id); };
            Point start = default; bool pressed = false;
            frame.PreviewMouseLeftButtonDown += (s, a) => { if (a.Source == frame || IsOwnVisual(frame, a.OriginalSource as DependencyObject)) { start = a.GetPosition(frame); pressed = true; } };
            frame.PreviewMouseLeftButtonUp += (s, a) => pressed = false;
            frame.MouseMove += (s, a) =>
            {
                if (!pressed || a.LeftButton != MouseButtonState.Pressed || e.Locked || e.Id != _sel) return;
                var pos = a.GetPosition(frame);
                if (Math.Abs(pos.X - start.X) < 8 && Math.Abs(pos.Y - start.Y) < 8) return;
                pressed = false; a.Handled = true;
                try { DragDrop.DoDragDrop(frame, new DataObject(MoveFormat, e.Id), DragDropEffects.Move); }
                finally { ClearDropMarks(); _dropHint.Text = ""; }
            };
            frame.DragOver += (s, a) =>
            {
                a.Handled = true;
                bool ok = DropTarget(e, a.Data, out var label);
                a.Effects = ok ? Effect(a.Data) : DragDropEffects.None;
                ClearDropMarks();
                if (ok) { frame.BorderBrush = DropBrush; _dropFrames.Add(frame); }
                _dropHint.Text = label;
            };
            frame.DragLeave += (s, a) => { if (e.Id != _sel) frame.BorderBrush = Brushes.Transparent; };
            frame.Drop += (s, a) => { a.Handled = true; ClearDropMarks(); DropOn(e, a.Data); };
            if (e.Id == _sel)
            {
                var tag = new Border { Background = SelBrush, CornerRadius = new CornerRadius(5), Padding = new Thickness(6, 1, 6, 1), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(-2, -20, 0, 0), IsHitTestVisible = false };
                tag.Child = new TextBlock { Text = (ElementCatalog.Get(e.Type)?.Label ?? e.Type) + " · " + e.Name, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(Color.FromRgb(0x0B, 0x1B, 0x33)) };
                frame.Child = null;
                var g = new Grid();
                g.Children.Add(visual);
                g.Children.Add(tag);
                frame.Child = g;
                tag.VerticalAlignment = VerticalAlignment.Top;
            }
            return frame;
        }

        private static bool IsOwnVisual(Border frame, DependencyObject d)
        {
            try
            {
                for (var cur = d; cur != null; cur = cur is Visual || cur is System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(cur) : LogicalTreeHelper.GetParent(cur))
                {
                    if (cur == frame) return true;
                    if (cur is Border b && b.Tag is string && b != frame) return false;
                }
            }
            catch (InvalidOperationException) { }
            return false;
        }

        private FrameworkElement EmptyDrop(string text, double height = 72)
        {
            var t = new TextBlock { Text = text, FontSize = 13, Foreground = new SolidColorBrush(Color.FromRgb(0x8A, 0x7A, 0x6B)), TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12) };
            var r = new Border { Child = t, MinHeight = height, BorderThickness = new Thickness(1.5), CornerRadius = new CornerRadius(8), BorderBrush = new SolidColorBrush(Color.FromRgb(0xC9, 0xB8, 0xA6)), Margin = new Thickness(4), IsHitTestVisible = false };
            return r;
        }

        private FrameworkElement Visual(SiteElement e)
        {
            Brush ink = new SolidColorBrush(Color.FromRgb(0x2B, 0x21, 0x1A));
            Brush soft = new SolidColorBrush(Color.FromRgb(0x5C, 0x4B, 0x3D));
            Brush line = Css("var(--line)") ?? Brushes.Tan;
            var brand = Css("var(--brand)") ?? Brushes.OrangeRed;
            TextBlock T(string text, double size, FontWeight weight, Brush fg = null)
                => new TextBlock { Text = text, FontSize = size, FontWeight = weight, Foreground = fg ?? ink, TextWrapping = TextWrapping.Wrap };
            IEnumerable<string[]> Lines(string key, int parts) => e.Prop(key).Replace("\r", "").Split('\n').Where(l => l.Trim().Length > 0)
                .Select(l => { var a = l.Split('|'); return Enumerable.Range(0, parts).Select(i => i < a.Length ? a[i].Trim() : "").ToArray(); });
            string BoundText(string key) { var b = e.Prop("bind-text"); var v = b.Length > 0 ? SiteGenerator.Resolve(_p, b) : null; return v ?? e.Prop(key); }

            FrameworkElement v;
            var kind = ElementCatalog.Get(e.Type);
            if (kind != null && kind.Container)
            {
                Panel panel;
                double gap = Px(e.StyleAt("gap", _bp)) ?? (e.Type == "section" || e.Type == "container" || e.Type == "card" ? 8 : 0);
                int cols = int.TryParse(e.Prop("columns", e.Type == "grid" ? "3" : "2"), out var c) ? Math.Max(1, Math.Min(12, c)) : 2;
                if (_bp == Breakpoints.Phone && !e.IsOverridden("grid-template-columns", _bp)) cols = 1;
                if (e.Type == "grid" || e.Type == "columns") panel = new UniformGrid { Columns = cols };
                else if (e.Type == "stack" && e.Prop("direction") == "row") panel = e.Prop("wrap") == "true" ? (Panel)new WrapPanel() : new StackPanel { Orientation = Orientation.Horizontal };
                else panel = new StackPanel();
                bool horizontal = panel is UniformGrid || panel is WrapPanel || (panel is StackPanel sp0 && sp0.Orientation == Orientation.Horizontal);
                if (e.Type == "card" && e.Prop("collection").Length > 0)
                {
                    var coll = _p.Collections.FirstOrDefault(x => string.Equals(x.Name, e.Prop("collection"), StringComparison.OrdinalIgnoreCase));
                    var repeat = new UniformGrid { Columns = 1 };
                    if (coll != null)
                        foreach (var row in coll.Rows.Take(12))
                        {
                            var card = new StackPanel();
                            foreach (var f in coll.Fields) if (row.TryGetValue(f, out var val)) card.Children.Add(T(val, f == coll.Fields.FirstOrDefault() ? 14 : 12.5, f == coll.Fields.FirstOrDefault() ? FontWeights.SemiBold : FontWeights.Normal, f == coll.Fields.FirstOrDefault() ? ink : soft));
                            var cb = new Border { Child = card, Margin = new Thickness(0, 0, 0, 8) };
                            ApplyBox(cb, e);
                            repeat.Children.Add(cb);
                        }
                    else repeat.Children.Add(EmptyDrop("No collection named " + e.Prop("collection") + ". Add it in the page's data settings.", 48));
                    var tag = T("Repeats for each row of " + e.Prop("collection"), 11, FontWeights.Medium, soft);
                    var wrapCard = new StackPanel(); wrapCard.Children.Add(tag); wrapCard.Children.Add(repeat);
                    return wrapCard;
                }
                foreach (var child in e.Children)
                {
                    var f = Frame(child, !horizontal);
                    f.Margin = horizontal ? new Thickness(0, 0, gap, gap) : new Thickness(0, 0, 0, gap);
                    panel.Children.Add(f);
                }
                if (e.Children.Count == 0) panel.Children.Add(EmptyDrop("Drop elements into this " + (kind.Label.ToLowerInvariant()), 64));
                var box = new Border { Child = panel };
                ApplyBox(box, e);
                v = box;
            }
            else
            {
                switch (e.Type)
                {
                    case "heading":
                        {
                            int lv = int.TryParse(e.Prop("level", "2"), out var l) ? l : 2;
                            double size = Px(e.StyleAt("font-size", _bp)) ?? (lv == 1 ? 38 : lv == 2 ? 28 : lv == 3 ? 21 : 17);
                            v = T(BoundText("text"), size, FontWeights.Bold); break;
                        }
                    case "text": v = T(BoundText("text"), Px(e.StyleAt("font-size", _bp)) ?? 14.5, FontWeights.Normal, soft); break;
                    case "richtext": v = T(Regex.Replace(SiteGenerator.CleanHtml(e.Prop("html")), "<[^>]+>", ""), 14.5, FontWeights.Normal, soft); break;
                    case "image":
                        {
                            var g = new Grid { MinHeight = Px(e.StyleAt("min-height", _bp)) ?? 160 };
                            g.Children.Add(new Border { Background = new LinearGradientBrush(Color.FromRgb(0xE9, 0xC9, 0xA1), Color.FromRgb(0x7A, 0x3E, 0x1D), 45), CornerRadius = new CornerRadius(Px(e.StyleAt("border-radius", _bp)) ?? 0) });
                            var cap = T((e.Prop("src").Length > 0 ? "Picture: " + e.Prop("src") : "Picture") + (e.Prop("alt").Length > 0 ? "  ·  " + e.Prop("alt") : "  ·  no alternative text"), 11.5, FontWeights.Medium, Brushes.White);
                            cap.Margin = new Thickness(10); cap.VerticalAlignment = VerticalAlignment.Bottom;
                            g.Children.Add(cap);
                            v = g; break;
                        }
                    case "video":
                        {
                            var g = new Grid { MinHeight = 160, Background = new SolidColorBrush(Color.FromRgb(0x1B, 0x16, 0x12)) };
                            g.Children.Add(T("▶  Video" + (e.Prop("src").Length > 0 ? ": " + e.Prop("src") : ""), 13, FontWeights.Medium, Brushes.White));
                            ((TextBlock)g.Children[0]).HorizontalAlignment = HorizontalAlignment.Center; ((TextBlock)g.Children[0]).VerticalAlignment = VerticalAlignment.Center;
                            v = g; break;
                        }
                    case "icon": v = T(e.Prop("symbol"), Px(e.StyleAt("font-size", _bp)) ?? 24, FontWeights.Normal, brand); break;
                    case "button":
                    case "submit":
                        {
                            var b = new Border { Child = T(BoundText("text"), Px(e.StyleAt("font-size", _bp)) ?? 14, FontWeights.SemiBold), HorizontalAlignment = HorizontalAlignment.Left };
                            ApplyBox(b, e);
                            if (b.Padding == default) b.Padding = new Thickness(20, 10, 20, 10);
                            ((TextBlock)b.Child).Foreground = Css(e.StyleAt("color", _bp)) ?? Brushes.White;
                            if ((e.StyleAt("width", _bp) ?? "") == "100%") b.HorizontalAlignment = HorizontalAlignment.Stretch;
                            ((TextBlock)b.Child).HorizontalAlignment = HorizontalAlignment.Center;
                            v = b; break;
                        }
                    case "link": { var t = T(BoundText("text"), 14, FontWeights.Medium, brand); t.TextDecorations = TextDecorations.Underline; v = t; break; }
                    case "navbar":
                        {
                            var d = new DockPanel { LastChildFill = false };
                            var brandT = T(e.Prop("brand"), 16, FontWeights.Bold); DockPanel.SetDock(brandT, Dock.Left); d.Children.Add(brandT);
                            var items = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
                            foreach (var it in Lines("items", 2)) { var x = T(it[0], 13.5, FontWeights.Normal); x.Margin = new Thickness(18, 0, 0, 0); items.Children.Add(x); }
                            DockPanel.SetDock(items, Dock.Right); d.Children.Add(items);
                            var nb = new Border { Child = d, Padding = new Thickness(24, 14, 24, 14), BorderBrush = line, BorderThickness = new Thickness(0, 0, 0, 1) };
                            v = nb; break;
                        }
                    case "menu":
                        {
                            var w = new WrapPanel();
                            foreach (var it in Lines("items", 2)) { var x = T(it[0], 14, FontWeights.Medium, brand); x.Margin = new Thickness(0, 0, 16, 4); w.Children.Add(x); }
                            v = w; break;
                        }
                    case "footer":
                        {
                            var w = new WrapPanel();
                            w.Children.Add(T(e.Prop("text"), 12.5, FontWeights.Normal, soft));
                            foreach (var it in Lines("items", 2)) { var x = T(it[0], 12.5, FontWeights.Normal, brand); x.Margin = new Thickness(18, 0, 0, 0); w.Children.Add(x); }
                            v = new Border { Child = w, Padding = new Thickness(24, 16, 24, 16), BorderBrush = line, BorderThickness = new Thickness(0, 1, 0, 0) }; break;
                        }
                    case "list":
                        {
                            var sp = new StackPanel(); int i = 1;
                            foreach (var it in Lines("items", 1)) sp.Children.Add(T((e.Prop("numbered") == "true" ? (i++) + ".  " : "•  ") + it[0], 14, FontWeights.Normal, soft));
                            v = sp; break;
                        }
                    case "table":
                        {
                            var rows = Lines("rows", 8).ToList();
                            var g = new Grid();
                            int n = rows.Count == 0 ? 0 : Math.Min(8, e.Prop("rows").Replace("\r", "").Split('\n').First(l => l.Trim().Length > 0).Split('|').Length);
                            for (int ci = 0; ci < n; ci++) g.ColumnDefinitions.Add(new ColumnDefinition());
                            for (int r = 0; r < rows.Count; r++)
                            {
                                g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                                for (int ci = 0; ci < n; ci++)
                                {
                                    var cell = new Border { BorderBrush = line, BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(8, 6, 8, 6), Child = T(rows[r][ci], 13, r == 0 ? FontWeights.SemiBold : FontWeights.Normal) };
                                    Grid.SetRow(cell, r); Grid.SetColumn(cell, ci); g.Children.Add(cell);
                                }
                            }
                            v = g; break;
                        }
                    case "tabs":
                        {
                            var sp = new StackPanel(); var w = new WrapPanel(); bool first = true; string body = "";
                            foreach (var it in Lines("items", 2))
                            {
                                var chip = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(0, 0, 6, 6), BorderBrush = line, BorderThickness = new Thickness(1), Background = first ? brand : Brushes.Transparent, Child = T(it[0], 13, FontWeights.Medium, first ? Brushes.White : ink) };
                                if (first) body = it[1];
                                first = false; w.Children.Add(chip);
                            }
                            sp.Children.Add(w); sp.Children.Add(T(body, 13.5, FontWeights.Normal, soft));
                            v = sp; break;
                        }
                    case "accordion":
                        {
                            var sp = new StackPanel();
                            foreach (var it in Lines("items", 2)) sp.Children.Add(new Border { BorderBrush = line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 6), Child = T("▸  " + it[0], 14, FontWeights.SemiBold) });
                            v = sp; break;
                        }
                    case "carousel":
                        {
                            var w = new StackPanel { Orientation = Orientation.Horizontal };
                            foreach (var it in Lines("items", 1).Take(4)) w.Children.Add(new Border { Width = 220, MinHeight = 100, Margin = new Thickness(0, 0, 10, 0), CornerRadius = new CornerRadius(10), BorderBrush = line, BorderThickness = new Thickness(1), Background = Brushes.White, Padding = new Thickness(14), Child = T(it[0], 13.5, FontWeights.Medium) });
                            v = new ScrollViewer { Content = w, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false }; break;
                        }
                    case "gallery":
                        {
                            int cols = int.TryParse(e.Prop("columns", "3"), out var gc) ? Math.Max(1, Math.Min(6, gc)) : 3;
                            var ug = new UniformGrid { Columns = _bp == Breakpoints.Phone ? 1 : cols };
                            int count = Math.Max(cols, Lines("items", 1).Count());
                            for (int i = 0; i < count; i++) ug.Children.Add(new Border { Height = 90, Margin = new Thickness(0, 0, 8, 8), CornerRadius = new CornerRadius(8), Background = new LinearGradientBrush(Color.FromRgb(0xF3, 0xDF, 0xC6), Color.FromRgb(0xD9, 0xA8, 0x77), 45) });
                            v = ug; break;
                        }
                    case "pricing":
                        {
                            var sp = new StackPanel();
                            sp.Children.Add(T(e.Prop("plan"), 17, FontWeights.SemiBold)); sp.Children.Add(T(e.Prop("price"), 30, FontWeights.ExtraBold));
                            foreach (var it in Lines("items", 1)) sp.Children.Add(T("✓  " + it[0], 13.5, FontWeights.Normal, soft));
                            sp.Children.Add(new Border { Background = brand, CornerRadius = new CornerRadius(18), Padding = new Thickness(16, 8, 16, 8), Margin = new Thickness(0, 10, 0, 0), HorizontalAlignment = HorizontalAlignment.Left, Child = T(e.Prop("cta"), 13.5, FontWeights.SemiBold, Brushes.White) });
                            v = new Border { Child = sp, Padding = new Thickness(18), BorderBrush = line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14), Background = Brushes.White }; break;
                        }
                    case "testimonial":
                        {
                            var sp = new StackPanel();
                            sp.Children.Add(T("“" + e.Prop("quote") + "”", 16, FontWeights.Normal)); sp.Children.Add(T(e.Prop("who"), 12.5, FontWeights.Medium, soft));
                            v = new Border { Child = sp, Padding = new Thickness(16), BorderBrush = line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Background = Brushes.White }; break;
                        }
                    case "input":
                    case "select":
                        {
                            var sp = new StackPanel();
                            sp.Children.Add(T(e.Prop("label"), 13, FontWeights.Medium));
                            var boxText = e.Type == "select" ? (Lines("items", 1).FirstOrDefault()?[0] ?? "") + "   ▾" : e.Prop("placeholder");
                            sp.Children.Add(new Border { MinHeight = e.Prop("kind") == "textarea" ? 80 : 38, Margin = new Thickness(0, 4, 0, 0), CornerRadius = new CornerRadius(10), BorderBrush = line, BorderThickness = new Thickness(1), Background = Brushes.White, Padding = new Thickness(10, 8, 10, 8), Child = T(boxText, 13, FontWeights.Normal, soft) });
                            v = sp; break;
                        }
                    case "checkbox":
                    case "switch":
                        {
                            var sp = new StackPanel { Orientation = Orientation.Horizontal };
                            sp.Children.Add(new Border { Width = e.Type == "switch" ? 36 : 18, Height = 18, CornerRadius = new CornerRadius(e.Type == "switch" ? 9 : 4), BorderBrush = soft, BorderThickness = new Thickness(1.5), Margin = new Thickness(0, 0, 8, 0) });
                            sp.Children.Add(T(e.Prop("label"), 13.5, FontWeights.Normal));
                            v = sp; break;
                        }
                    case "chart":
                        {
                            var pts = Lines("data", 2).Select(x => (x[0], double.TryParse(x[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var dv) ? dv : 0)).ToList();
                            double max = pts.Count == 0 ? 1 : Math.Max(1e-9, pts.Max(x => x.Item2));
                            var ug = new UniformGrid { Rows = 1, Height = 150 };
                            foreach (var pt in pts)
                            {
                                var col = new DockPanel { Margin = new Thickness(4, 0, 4, 0) };
                                var lab = T(pt.Item1, 11, FontWeights.Normal, soft); lab.HorizontalAlignment = HorizontalAlignment.Center; DockPanel.SetDock(lab, Dock.Bottom); col.Children.Add(lab);
                                col.Children.Add(new Border { Background = brand, CornerRadius = new CornerRadius(5, 5, 0, 0), VerticalAlignment = VerticalAlignment.Bottom, Height = Math.Max(2, pt.Item2 / max * 120) });
                                ug.Children.Add(col);
                            }
                            v = ug; break;
                        }
                    case "map": { var t = T("Map: " + (e.Prop("place").Length > 0 ? e.Prop("place") : "no place set"), 14, FontWeights.Medium, brand); t.TextDecorations = TextDecorations.Underline; v = t; break; }
                    case "embed": v = new Border { Background = new SolidColorBrush(Color.FromRgb(0x1B, 0x16, 0x12)), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), Child = new TextBlock { Text = e.Prop("html"), FontFamily = Ui.Font("F.Mono"), FontSize = 12, Foreground = Brushes.Gainsboro, TextWrapping = TextWrapping.Wrap } }; break;
                    case "spacer": v = new Border { Height = Px(e.StyleAt("height", _bp)) ?? 32 }; break;
                    default: v = T(kind?.Label ?? e.Type, 13, FontWeights.Normal); break;
                }
                if (!(v is Border) && e.Type != "spacer")
                {
                    var wrap = new Border { Child = v };
                    ApplyBox(wrap, e, skipFill: e.Type == "button" || e.Type == "submit");
                    v = wrap;
                }
                else if (v is Border vb && e.Type != "button" && e.Type != "submit" && e.Type != "spacer") ApplyBox(vb, e, keepDefaults: true);
            }
            if (e.Type == "heading" || e.Type == "text" || e.Type == "link")
            {
                var align = e.StyleAt("text-align", _bp);
                if (((Border)v).Child is TextBlock tb) tb.TextAlignment = align == "center" ? TextAlignment.Center : align == "right" ? TextAlignment.Right : TextAlignment.Left;
                var col = Css(e.StyleAt("color", _bp));
                if (col != null && ((Border)v).Child is TextBlock tb2) tb2.Foreground = col;
            }
            return v;
        }

        /// <summary>Applies an element's box settings (fill, padding, margin, radius, border, width) to a canvas border.</summary>
        private void ApplyBox(Border b, SiteElement e, bool skipFill = false, bool keepDefaults = false)
        {
            var bg = Css(e.StyleAt("background", _bp));
            if (bg != null && !skipFill) b.Background = bg;
            if (e.Type == "button" || e.Type == "submit") b.Background = bg ?? Css("var(--brand)");
            var pad = Box(e.StyleAt("padding", _bp)); if (pad.HasValue) b.Padding = pad.Value; else if (!keepDefaults && e.Type == "section") b.Padding = new Thickness(32, 24, 32, 24);
            var mar = Box(e.StyleAt("margin", _bp)); if (mar.HasValue) b.Margin = mar.Value;
            var rad = Px(e.StyleAt("border-radius", _bp)); if (rad.HasValue) b.CornerRadius = new CornerRadius(Math.Min(rad.Value, 40));
            var border = e.StyleAt("border", _bp);
            if (!string.IsNullOrWhiteSpace(border))
            {
                var m = Regex.Match(border, @"(\d+(?:\.\d+)?)px\s+\w+\s+(.+)$");
                if (m.Success) { b.BorderThickness = new Thickness(double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)); b.BorderBrush = Css(m.Groups[2].Value.Trim()) ?? Brushes.Tan; }
            }
            var w = e.StyleAt("width", _bp); var pw = Px(w); if (pw.HasValue) { b.Width = pw.Value; b.HorizontalAlignment = HorizontalAlignment.Left; }
            var mw = Px(e.StyleAt("max-width", _bp)); if (mw.HasValue) b.MaxWidth = mw.Value;
            var mh = Px(e.StyleAt("min-height", _bp)); if (mh.HasValue && e.Type != "image") b.MinHeight = mh.Value;
            var op = e.StyleAt("opacity", _bp); if (op != null && double.TryParse(op, NumberStyles.Float, CultureInfo.InvariantCulture, out var o)) b.Opacity = Math.Max(0.1, Math.Min(1, o));
            if (e.StyleAt("display", _bp) == "none") b.Opacity = 0.25;
        }

        private static double? Px(string v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            var m = Regex.Match(v.Trim(), @"^(-?\d+(?:\.\d+)?)(px)?$");
            if (m.Success) return double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            var r = Regex.Match(v.Trim(), @"^(\d+(?:\.\d+)?)rem$");
            if (r.Success) return double.Parse(r.Groups[1].Value, CultureInfo.InvariantCulture) * 16;
            return null;
        }

        private static Thickness? Box(string v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            var parts = v.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(p => p == "auto" ? 0 : Px(p)).ToList();
            if (parts.Count == 0 || parts.Any(p => p == null)) return null;
            double a = parts[0].Value, b = parts.Count > 1 ? parts[1].Value : a, c = parts.Count > 2 ? parts[2].Value : a, d = parts.Count > 3 ? parts[3].Value : b;
            return new Thickness(d, a, b, c);
        }

        private Brush Css(string v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            v = v.Trim();
            var m = Regex.Match(v, @"^var\(--([a-z0-9-]+)\)$");
            if (m.Success) v = _p.Token(m.Groups[1].Value, null);
            if (string.IsNullOrWhiteSpace(v) || v == "transparent") return v == "transparent" ? Brushes.Transparent : null;
            try { return (Brush)new BrushConverter().ConvertFromInvariantString(v); }
            catch { return null; }
        }

        // -------------------------------------------------------------- drops

        /// <summary>Whether the dragged data can land on <paramref name="target"/>, and a sentence naming where it would go.</summary>
        private bool DropTarget(SiteElement target, IDataObject data, out string label)
        {
            label = "";
            string what;
            if (data.GetDataPresent(NewFormat)) what = ElementCatalog.Get(data.GetData(NewFormat) as string)?.Label ?? "element";
            else if (data.GetDataPresent(MoveFormat))
            {
                var id = data.GetData(MoveFormat) as string;
                var moving = _page.Root.Walk().FirstOrDefault(x => x.Id == id);
                if (moving == null) return false;
                if (moving.Contains(target.Id)) { label = Core.Language.T("An element cannot go inside itself."); return false; }
                what = moving.Name;
            }
            else return false;
            if (ElementCatalog.IsContainer(target.Type))
            {
                label = string.Format(Core.Language.T("Drop {0} into {1} · position {2}"), what, target == _page.Root ? _page.Name : target.Name, target.Children.Count + 1);
                return true;
            }
            var parent = _page.Root.ParentOf(target.Id) ?? _page.Root;
            label = string.Format(Core.Language.T("Drop {0} after {1} in {2}"), what, target.Name, parent == _page.Root ? _page.Name : parent.Name);
            return true;
        }

        private void DropOn(SiteElement target, IDataObject data)
        {
            _dropHint.Text = "";
            SiteElement parent; int index;
            if (ElementCatalog.IsContainer(target.Type)) { parent = target; index = target.Children.Count; }
            else { parent = _page.Root.ParentOf(target.Id) ?? _page.Root; index = parent.Children.IndexOf(target) + 1; }
            if (data.GetDataPresent(NewFormat)) AddElement(data.GetData(NewFormat) as string, parent, index);
            else if (data.GetDataPresent(MoveFormat))
            {
                var id = data.GetData(MoveFormat) as string;
                if (!MoveElement(id, parent, index)) _statusAction.Text = Core.Language.T("That move is not possible: an element cannot go inside itself, and locked elements stay put.");
            }
        }

        private void MarkDrop(Control row, string label)
        {
            ClearDropMarks();
            row.BorderBrush = DropBrush; row.BorderThickness = new Thickness(0, 0, 0, 2);
            _dropMarked.Add(row);
            _dropHint.Text = label;
        }

        private void ClearDropMarks()
        {
            foreach (var c in _dropMarked) { c.BorderThickness = new Thickness(0); c.ClearValue(Control.BorderBrushProperty); }
            _dropMarked.Clear();
            foreach (var f in _dropFrames) if (!(f.Tag is string id && id == _sel)) f.BorderBrush = Brushes.Transparent;
            _dropFrames.Clear();
        }
    }
}
