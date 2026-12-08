using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MonitoringTools.Core;
using static MonitoringTools.UI.Tabs.TabText;

namespace MonitoringTools.UI.Rail
{
    /// <summary>
    /// The grouped navigation rail: seven collapsible groups, each listing its sub-pages. The group that holds the current
    /// page opens, one group is open at a time, and at a narrow window the rail folds to icons whose groups open a flyout.
    /// </summary>
    internal sealed class NavRail
    {
        public const double WideWidth = 272, NarrowWidth = 76, NarrowBelow = 900;

        private readonly ControlCentreWindow _w;
        private readonly Action<string> _go;
        private readonly Dictionary<string, FrameworkElement> _bodies = new Dictionary<string, FrameworkElement>();
        private readonly Dictionary<string, Button> _headers = new Dictionary<string, Button>();
        private readonly Dictionary<string, Button> _items = new Dictionary<string, Button>();
        private readonly Dictionary<string, RotateTransform> _turns = new Dictionary<string, RotateTransform>();
        private readonly StackPanel _list = new StackPanel();
        private string _openGroup;
        private string _current;
        private bool _narrow;

        public NavRail(ControlCentreWindow w, Action<string> go)
        {
            _w = w; _go = go;
            w.RailScroll.Content = _list;
            AutomationProperties.SetName(_list, T("Pages"));
            w.SizeChanged += (s, e) => { var n = w.ActualWidth > 0 && w.ActualWidth < NarrowBelow; if (n != _narrow) { _narrow = n; Rebuild(); } };
            _narrow = w.ActualWidth > 0 && w.ActualWidth < NarrowBelow;
            Language.Changed += Rebuild;
            Appearance.Changed += Rebuild;
            w.Closed += (s, e) => { Language.Changed -= Rebuild; Appearance.Changed -= Rebuild; };
            Rebuild();
        }

        public bool IsNarrow => _narrow;
        public string OpenGroup => _openGroup;
        public IEnumerable<string> ItemKeys => _items.Keys;

        /// <summary>Marks a sub-page current and opens its group (closing the others) without navigating.</summary>
        public void Select(string subKey)
        {
            var sub = NavMap.Find(subKey);
            if (sub == null) return;
            _current = subKey;
            bool groupChanged = _openGroup != sub.GroupId;
            _openGroup = sub.GroupId;
            Paint();
            foreach (var g in NavMap.Groups) SetOpen(g.Id, g.Id == _openGroup && !_narrow, animate: groupChanged);
            if (_items.TryGetValue(subKey, out var b)) b.BringIntoView();
        }

        private void Rebuild()
        {
            _list.Children.Clear(); _bodies.Clear(); _headers.Clear(); _items.Clear(); _turns.Clear();
            _w.RailHost.Width = _narrow ? NarrowWidth : WideWidth;
            _w.AppName.Visibility = _narrow ? Visibility.Collapsed : Visibility.Visible;
            _w.FooterPanel.Visibility = _narrow ? Visibility.Collapsed : Visibility.Visible;
            _w.BrandPanel.Margin = new Thickness(_narrow ? 26 : 22, 14, 0, 12);
            _w.RailHost.SetResourceReference(Border.BackgroundProperty, Looks.Current == Looks.Graphite ? "B.Window" : "B.Ground");
            foreach (var g in NavMap.Groups)
            {
                var group = g;
                var block = new StackPanel { Margin = new Thickness(0, 0, 0, 2) };
                var head = BuildHeader(group);
                block.Children.Add(head);
                _headers[g.Id] = head;
                if (!_narrow)
                {
                    var body = new StackPanel { Margin = new Thickness(0, 2, 0, 6) };
                    AutomationProperties.SetName(body, T(g.Label));
                    foreach (var p in g.Pages)
                    {
                        var item = BuildItem(p);
                        _items[p.Key] = item;
                        body.Children.Add(item);
                    }
                    var clip = new Border { Child = body, ClipToBounds = true, Visibility = Visibility.Collapsed };
                    _bodies[g.Id] = clip;
                    block.Children.Add(clip);
                }
                _list.Children.Add(block);
            }
            if (_current != null)
            {
                var keep = _current; _current = null;
                var sub = NavMap.Find(keep);
                if (sub != null) { _openGroup = sub.GroupId; _current = keep; }
            }
            Paint();
            foreach (var g in NavMap.Groups) SetOpen(g.Id, g.Id == _openGroup && !_narrow, animate: false);
        }

        private Button BuildHeader(NavGroup g)
        {
            // a minimum height, not a set one: a label that needs two lines (bilingual, large text) makes the row taller
            var b = new Button { Style = Ui.Style("Btn.Row"), MinHeight = 48, Height = double.NaN, Padding = new Thickness(_narrow ? 0 : 16, 6, 12, 6), Margin = new Thickness(0, 0, 0, 2) };
            b.HorizontalContentAlignment = _narrow ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
            var row = new Grid();
            string label = T(g.Label);
            var icon = new ContentControl { Content = Ui.Icon(g.Icon, Ui.Res("B.TextSoft"), 20, 1.8), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, _narrow ? 0 : 14, 0) };
            icon.Tag = "icon";
            if (_narrow)
            {
                b.Content = icon;
                b.ToolTip = label;
                AutomationProperties.SetName(b, label);
                b.Click += (s, e) => OpenFlyout(g, b);
                return b;
            }
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition());
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(icon);
            var text = new TextBlock { Text = Stacked(g.Label), FontSize = 14, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
            text.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            Language.SetLiteral(text, true);   // already in its final wording; the rail is rebuilt when the language changes
            Grid.SetColumn(text, 1); row.Children.Add(text);
            var count = new TextBlock { Text = g.Pages.Count.ToString(), FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 10, 0) };
            count.SetResourceReference(TextBlock.ForegroundProperty, "B.TextMute");
            Grid.SetColumn(count, 2); row.Children.Add(count);
            var turn = new RotateTransform(0);
            _turns[g.Id] = turn;
            var chev = Ui.Icon(Icons.Chevron, Ui.Res("B.TextMute"), 16, 2);
            chev.RenderTransformOrigin = new Point(0.5, 0.5); chev.RenderTransform = turn; chev.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(chev, 3); row.Children.Add(chev);
            b.Content = row;
            AutomationProperties.SetName(b, label);
            b.ToolTip = label;
            b.Click += (s, e) => Toggle(g.Id);
            return b;
        }

        private Button BuildItem(SubPage p)
        {
            var b = new Button { Style = Ui.Style("Btn.Row"), MinHeight = 40, Height = double.NaN, Padding = new Thickness(20, 6, 16, 6), Margin = new Thickness(30, 0, 0, 2), HorizontalContentAlignment = HorizontalAlignment.Left };
            var grid = new Grid();
            var bar = new Border { Width = 3, Height = 20, CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(-14, 0, 0, 0), Visibility = Visibility.Collapsed, Tag = "bar" };
            bar.SetResourceReference(Border.BackgroundProperty, "B.Mint");
            grid.Children.Add(bar);
            var t = new TextBlock { Text = Stacked(p.Label), FontSize = 14, FontWeight = FontWeights.Normal, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 0) };
            t.SetResourceReference(TextBlock.ForegroundProperty, "B.TextSoft");
            Language.SetLiteral(t, true);
            grid.Children.Add(t);
            b.Content = grid;
            AutomationProperties.SetName(b, T(p.Label));
            b.ToolTip = T(NavMap.GroupOf(p).Label) + " > " + T(p.Label);
            b.Click += (s, e) => _go(p.Key);
            return b;
        }

        private void OpenFlyout(NavGroup g, Button anchor)
        {
            var panel = new StackPanel { Margin = new Thickness(6) };
            var title = new TextBlock { Text = T(g.Label), FontWeight = FontWeights.Medium, FontSize = 13, Margin = new Thickness(12, 6, 12, 6) };
            title.SetResourceReference(TextBlock.ForegroundProperty, "B.TextMute");
            panel.Children.Add(title);
            var pop = new Popup { PlacementTarget = anchor, Placement = PlacementMode.Right, StaysOpen = false, AllowsTransparency = true, VerticalOffset = 0 };
            foreach (var p in g.Pages)
            {
                var sub = p;
                var item = new Button { Style = Ui.Style("Btn.Row"), Height = 40, Padding = new Thickness(14, 0, 18, 0), MinWidth = 200, HorizontalContentAlignment = HorizontalAlignment.Left };
                var t = new TextBlock { Text = T(p.Label), FontSize = 14 };
                t.SetResourceReference(TextBlock.ForegroundProperty, sub.Key == _current ? "B.Mint" : "B.Text");
                item.Content = t;
                AutomationProperties.SetName(item, T(g.Label) + " > " + T(p.Label));
                item.Click += (s, e) => { pop.IsOpen = false; _go(sub.Key); };
                panel.Children.Add(item);
            }
            var card = new Border { CornerRadius = new CornerRadius(16), BorderThickness = new Thickness(1), Child = panel, Margin = new Thickness(8), Padding = new Thickness(2) };
            card.SetResourceReference(Border.BackgroundProperty, "B.Surface");
            card.SetResourceReference(Border.BorderBrushProperty, "B.Line");
            card.Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 18, ShadowDepth = 4, Opacity = 0.35, Direction = 270 };
            pop.Child = card;
            pop.IsOpen = true;
            LastFlyout = pop;
        }

        internal Popup LastFlyout { get; private set; }

        private void Toggle(string groupId)
        {
            bool open = _bodies.TryGetValue(groupId, out var b) && b.Visibility == Visibility.Visible && b.Height != 0;
            _openGroup = open ? null : groupId;
            foreach (var g in NavMap.Groups) SetOpen(g.Id, g.Id == _openGroup, animate: true);
            Paint();
        }

        private void SetOpen(string groupId, bool open, bool animate)
        {
            if (_turns.TryGetValue(groupId, out var turn))
            {
                if (animate && !Ui.Reduced) turn.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(open ? 180 : 0, TimeSpan.FromMilliseconds(300)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
                else { turn.BeginAnimation(RotateTransform.AngleProperty, null); turn.Angle = open ? 180 : 0; }
            }
            if (!_bodies.TryGetValue(groupId, out var body)) return;
            if (_headers.TryGetValue(groupId, out var h)) AutomationProperties.SetHelpText(h, open ? T("Expanded") : T("Collapsed"));
            body.BeginAnimation(FrameworkElement.HeightProperty, null);
            if (!animate || Ui.Reduced)
            {
                body.Height = double.NaN;
                body.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
                return;
            }
            if (open)
            {
                body.Visibility = Visibility.Visible;
                body.Height = double.NaN;
                body.Measure(new Size(WideWidth, double.PositiveInfinity));
                double full = body.DesiredSize.Height;
                var a = new DoubleAnimation(0, full, TimeSpan.FromMilliseconds(300)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
                a.Completed += (s, e) => { body.BeginAnimation(FrameworkElement.HeightProperty, null); body.Height = double.NaN; };
                body.BeginAnimation(FrameworkElement.HeightProperty, a);
            }
            else if (body.Visibility == Visibility.Visible)
            {
                double from = body.ActualHeight;
                var a = new DoubleAnimation(from, 0, TimeSpan.FromMilliseconds(260)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
                a.Completed += (s, e) => { body.BeginAnimation(FrameworkElement.HeightProperty, null); body.Height = double.NaN; body.Visibility = Visibility.Collapsed; };
                body.BeginAnimation(FrameworkElement.HeightProperty, a);
            }
        }

        /// <summary>Colours the current sub-page, its group header and the bar beside it.</summary>
        private void Paint()
        {
            var cur = _current == null ? null : NavMap.Find(_current);
            foreach (var g in NavMap.Groups)
            {
                if (!_headers.TryGetValue(g.Id, out var h)) continue;
                bool holds = cur != null && cur.GroupId == g.Id;
                if (h.Content is ContentControl cc) cc.Content = Ui.Icon(g.Icon, Ui.Res(holds ? "B.Mint" : "B.TextSoft"), 20, 1.8);
                else if (h.Content is Grid row && row.Children[0] is ContentControl ic) ic.Content = Ui.Icon(g.Icon, Ui.Res(holds ? "B.Mint" : "B.TextSoft"), 20, 1.8);
                h.Background = _narrow && holds ? Ui.Res("B.SecondaryContainer") : Brushes.Transparent;
            }
            foreach (var kv in _items)
            {
                bool on = kv.Key == _current;
                var b = kv.Value;
                b.Background = on ? Ui.Res("B.SecondaryContainer") : Brushes.Transparent;
                if (b.Content is Grid grid)
                {
                    foreach (var child in grid.Children)
                    {
                        if (child is Border bar && (string)bar.Tag == "bar") bar.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
                        if (child is TextBlock t) { t.SetResourceReference(TextBlock.ForegroundProperty, on ? "B.OnSecondaryContainer" : "B.TextSoft"); t.FontWeight = on ? FontWeights.Medium : FontWeights.Normal; }
                    }
                }
                AutomationProperties.SetItemStatus(b, on ? T("Current page") : "");
            }
        }
    }
}
