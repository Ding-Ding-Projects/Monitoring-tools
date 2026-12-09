using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Line = System.Windows.Shapes.Line;
using Polyline = System.Windows.Shapes.Polyline;
using Rectangle = System.Windows.Shapes.Rectangle;
using MonitoringTools.Clip;
using MonitoringTools.Core;
using MonitoringTools.Media;
using MonitoringTools.Minecraft;
using MonitoringTools.UI.Search;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow : Window
    {
        private readonly (string Id, string Label, string Icon)[] _sections =
        {
            ("overview", "Overview", Icons.Pulse),
            ("activity", "Activity", Icons.Lines),
            ("history", "Clipboard history", Icons.Clipboard),
            ("clipboard", "Clipboard", Icons.Text),
            ("shortcuts", "Shortcuts and scripts", Icons.Code),
            ("network", "Network and DNS", Icons.Wifi),
            ("game", "Game mode", Icons.Game),
            ("conversion", "Conversion", Icons.Bolt),
            ("minecraft", "Minecraft servers", Icons.Box),
            ("ollama", "Local AI models", Icons.Chip),
            ("tools", "Tools", Icons.Wand),
            ("vdisks", "Virtual disks", Dialogs.DialogParts.DiskIcon),
            ("health", "Storage and health", Icons.Chip),
            ("safety", "Safety and locks", Icons.Shield),
            ("service", "Service", Icons.Gear),
            ("appearance", "Appearance", Icons.Palette),
            ("language", "Language and voice", Icons.Translate),
            ("modes", "Modes", Icons.Moon),
            ("records", "Records and exports", Icons.Archive),
            ("help", "Help and docs", Icons.Help),
            ("about", "About and updates", Icons.Globe),
        };
        private string _current;
        private SearchField _pageSearch;
        public SearchField PageSearch => _pageSearch;
        internal string CurrentIdForTest => _current;
        public IEnumerable<string> SectionIds => _sections.Select(s => s.Id);
        private Shortcut _editing;
        private Tabs.TabStrip _tabs;
        private Rail.NavRail _rail;
        private string _subKey;
        internal string CurrentSubKeyForTest => _subKey;
        internal Rail.NavRail RailForTest => _rail;

        public ControlCentreWindow()
        {
            InitializeComponent();
            // never bigger than the screen: a 1080p display at 200 percent leaves about 960 by 500
            var wa = Ui.WorkArea;
            Width = Math.Min(Width, wa.Width);
            Height = Math.Min(Height, wa.Height);
            InitBulk();
            SourceInitialized += (s, e) => Native.ApplyDarkChrome(this);
            StateChanged += (s, e) => Shell.Margin = WindowState == WindowState.Maximized ? new Thickness(7) : new Thickness(0);
            FooterVersion.Text = "v" + (typeof(App).Assembly.GetName().Version?.ToString(3) ?? "1.0.0") + (ServiceHost.IsElevated ? ", admin" : "")
                + Environment.NewLine + BuildInfo.UpdatedLabel.Replace(" (UTC", Environment.NewLine + "(UTC");
            _tabs = new Tabs.TabStrip(this, _sections.Select(x => new Tabs.PageEntry(x.Id, x.Label, x.Icon)).ToList());
            _rail = new Rail.NavRail(this, NavigateSub);
            // a .vhd, .vhdx, .vhds, .avhd, .avhdx or .iso dropped anywhere on the window joins the virtual disk library
            AllowDrop = true;
            string[] DiskFiles(DragEventArgs e) => e.Data.GetData(DataFormats.FileDrop) is string[] f && f.Length > 0 && f.All(Core.Disks.DiskJobs.IsDiskFile) ? f : null;
            DragOver += (s, e) => { if (e.Handled || DiskFiles(e) == null) return; e.Effects = DragDropEffects.Link; e.Handled = true; };
            Drop += (s, e) =>
            {
                if (e.Handled) return;
                var disks = DiskFiles(e);
                if (disks == null) return;
                e.Handled = true;
                VdAdd(disks);
                VdSay(disks.Length == 1 ? "Added " + System.IO.Path.GetFileName(disks[0]) + " to the disk library." : $"Added {disks.Length} virtual disks to the disk library.", "B.Mint");
                ChooseSection("files.vdisks", "library");
                Navigate("vdisks");
            };
            App.History.Updated += () => { if ((_current == "history" || _current == "overview") && !SearchField.AnyActive) Navigate(_current, animate: false); };
            Activity.Changed += () => { if ((_current == "activity" || _current == "overview") && !SearchField.AnyActive) Navigate(_current, animate: false); };
            App.Net.Sampled += () =>
            {
                if (_current != "overview" || !IsActive || SearchField.AnyActive) return;
                // while someone reads the chart with the pointer or the arrow keys, only the chart takes the new probe, so the page does not jump under them
                if (_liveChart != null && (_liveChart.IsKeyboardFocusWithin || _liveChart.IsMouseOver))
                {
                    lock (App.Net.Samples) _liveChart.Update(App.Net.Samples.Select(x => new LiveChart.Sample(x.At, x.Gateway, x.Dns, x.Online)).ToList());
                    return;
                }
                Navigate(_current, animate: false);
            };
            PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control && _pageSearch != null) { _unfoldSearch?.Invoke(); _pageSearch.Box.Focus(); _pageSearch.Box.SelectAll(); e.Handled = true; }
            };
            Loaded += (s, e) =>
            {
                // Momentum: reopen on the page that was open last time
                var start = _tabs.StartupTab;
                if (Modes.Momentum && !string.IsNullOrEmpty(Settings.Current.LastPage) && SectionIds.Contains(Settings.Current.LastPage)) start = Settings.Current.LastPage;
                Navigate(start);
            };
            void OnLook() { AppName.Text = Appearance.DisplayName; LogoKit.ApplyToHeader(Logo, Appearance.LogoColor); if (_current != null && !Appearance.KeepPage) Navigate(_current, animate: false); }
            Appearance.Changed += OnLook;
            Closed += (s, e) => Appearance.Changed -= OnLook;
            Loaded += (s, e) => { AppName.Text = Appearance.DisplayName; LogoKit.ApplyToHeader(Logo, Appearance.LogoColor); };
            CommandPalette.Attach(this);
            ElementMenu.Attach(this, t =>
            {
                var words = SearchScope.Text(t).Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Take(3);
                var q = string.Join(" ", words);
                return _pageSearch == null || q.Length == 0 ? null : new[] { new ElementMenu.Item($"Search this page for “{q}”", Icons.Search, "Ctrl+F", () => { _pageSearch.State.SetRegex(false); _pageSearch.State.SetQuery(q); _pageSearch.Box.Focus(); }) };
            });
            RefreshStatus();
        }

        /// <summary>The rail and page ground for the look: Graphite's rail shares the window colour, the other looks set the
        /// rail on the darker ground, and Blueprint draws its grid behind the pages.</summary>
        private void ApplyShellLook()
        {
            TabHost.SetResourceReference(BackgroundProperty, Looks.Current == Looks.Graphite ? "B.Window" : "B.Ground");
            Scroller.Background = LookParts.PageBackground();
        }

        public void RefreshStatus()
        {
            var (_, status) = App.Tray.State();
            FooterState.Text = status;
            if (_current == "overview") Navigate("overview", animate: false);
        }

        // -------------------------------------------------------------- navigation

        public void Navigate(string id, bool animate = true)
        {
            var idx = Array.FindIndex(_sections, s => s.Id == id);
            if (idx < 0) idx = 0;
            id = _sections[idx].Id;
            int direction = _lastIdx < 0 || _lastIdx == idx ? 0 : idx > _lastIdx ? 1 : -1;
            _lastIdx = idx;
            bool changed = _current != id;
            _current = id;
            if (changed && Modes.Momentum && Settings.Current.LastPage != id) { Settings.Current.LastPage = id; Settings.Save(); }   // Momentum: remember the page for next time
            _tabs.Show(id);
            var sub = Rail.NavMap.Resolve(id, _subKey);
            _subKey = sub?.Key;
            if (_subKey != null) _rail?.Select(_subKey);

            FrameworkElement page = id switch
            {
                "overview" => HomePage(),
                "history" => HistoryPage(),
                "clipboard" => ClipboardPage(),
                "shortcuts" => ShortcutsPage(),
                "network" => NetworkPage(),
                "game" => GamePage(),
                "conversion" => ConversionPage(),
                "service" => ServicePage(),
                "activity" => ActivityPage(),
                "minecraft" => MinecraftPage(),
                "ollama" => OllamaPage(),
                "tools" => ToolsPage(),
                "vdisks" => VirtualDisksPage(),
                "health" => HealthPage(),
                "safety" => SafetyPage(),
                "appearance" => AppearancePage(),
                "language" => LanguagePage(),
                "modes" => ModesPage(),
                "records" => RecordsPage(),
                "help" => HelpPage(),
                "about" => AboutPage(),
                _ => HomePage(),
            };
            if (page is StackPanel sp && sp.Children.Count > 0)
            {
                var label = _sections[idx].Label;
                _pageSearch = new SearchField("page:" + id, "Search " + label.ToLowerInvariant());
                _pageSearch.SearchEverywhere = st => CommandPalette.OpenWith(st, this);
                sp.Children.Insert(SearchInsertIndex(sp), FoldableSearch(id, _pageSearch));
                SearchScope.Attach(sp, _pageSearch, id switch { "history" => "copies", "activity" => "entries", "shortcuts" => "shortcuts", _ => "settings and sections" });
            }
            else { _pageSearch = null; _unfoldSearch = null; }
            ApplyBreadcrumb(page, sub);
            Page.Content = page;
            ApplyShellLook();
            ElementStyles.ApplyAll(page, id);
            if (!animate) return;
            Scroller.ScrollToTop();
            // Shared axis: the page slides in from the side of the tab you moved toward, then its cards rise in order.
            Ui.SharedAxis(Page, direction);
            if (page is Panel p)
            {
                int i = 0;
                foreach (FrameworkElement c in p.Children) Ui.Rise(c, 60 + Math.Min(i++, 12) * 45, 14, 420);
            }
        }

        private int _lastIdx = -1;

        /// <summary>Opens a sub-page of the navigation rail by its key, such as "network.dns". The page that serves it opens, and the
        /// rail and the breadcrumb name the sub-page.</summary>
        public void NavigateSub(string key)
        {
            var sp = Rail.NavMap.Find(key);
            if (sp == null) return;
            _subKey = key;
            Navigate(sp.PageId);
        }

        /// <summary>Replaces the small label above a page title with "Group > Sub-page", the way the redesigned header shows where the page lives.</summary>
        private void ApplyBreadcrumb(FrameworkElement page, Rail.SubPage sub)
        {
            if (page is Grid wrap && wrap.Children.Count > 0 && wrap.Children[0] is FrameworkElement inner) page = inner;
            if (sub == null || !(page is StackPanel root) || root.Children.Count == 0) return;
            if (!(root.Children[0] is StackPanel head) || head.Children.Count < 2 || !(head.Children[1] is TextBlock)) return;
            head.Children.RemoveAt(0);
            head.Children.Insert(0, Breadcrumb(sub));
        }

        private FrameworkElement Breadcrumb(Rail.SubPage sub)
        {
            var group = Rail.NavMap.GroupOf(sub);
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            AutomationProperties.SetName(row, Core.Language.T(group.Label) + " > " + Core.Language.T(sub.Label));
            AutomationProperties.SetItemType(row, "breadcrumb");
            TextBlock Crumb(string text, bool link)
            {
                var t = new TextBlock { Text = Core.Language.T(text), FontSize = 12, FontWeight = FontWeights.Medium, FontFamily = Ui.Font("F.Body"), VerticalAlignment = VerticalAlignment.Center };
                t.SetResourceReference(TextBlock.ForegroundProperty, "B.Mint");
                if (link)
                {
                    t.Cursor = Cursors.Hand;
                    t.MouseLeftButtonUp += (s, e) => NavigateSub(group.Pages[0].Key);
                }
                return t;
            }
            row.Children.Add(Crumb(group.Label, true));
            var sep = Ui.Icon("M9 6l6 6-6 6", Ui.Res("B.TextMute"), 12, 2);
            sep.Margin = new Thickness(6, 0, 6, 0); sep.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(sep);
            row.Children.Add(Crumb(sub.Label, false));
            return row;
        }

        // -------------------------------------------------------------- building blocks

        private static StackPanel PageRoot(string eyebrow, string title, string sub = null)
        {
            var root = new StackPanel { MaxWidth = 900, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 20) };
            var head = new StackPanel { Margin = new Thickness(0, 4, 0, Appearance.Gap(22)) };
            head.Children.Add(LookParts.PageEyebrow(eyebrow));
            head.Children.Add(new TextBlock { Text = title, Style = Ui.Style("T.Title"), FontSize = 34, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) });
            if (sub != null) head.Children.Add(new TextBlock { Text = sub, Style = Ui.Style("T.Body"), Foreground = Ui.Res("B.TextMute"), Margin = new Thickness(0, 6, 0, 0), MaxWidth = 640, HorizontalAlignment = HorizontalAlignment.Left });
            root.Children.Add(head);
            return root;
        }

        /// <summary>A card's title with its action beside it: the title wraps in the room left, the action never sits on it.</summary>
        private static Grid TitleWithAction(FrameworkElement title, FrameworkElement action)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.Children.Add(title);
            action.HorizontalAlignment = HorizontalAlignment.Right; action.VerticalAlignment = VerticalAlignment.Top;
            action.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(action, 1);
            g.Children.Add(action);
            return g;
        }

        private static Border Card(UIElement child, string edge = null, double pad = 18)
        {
            var b = new Border
            {
                Background = Ui.Res("B.Surface"), CornerRadius = new CornerRadius(28), Padding = new Thickness(Appearance.Gap(pad + 4)),
                BorderBrush = edge == null ? Brushes.Transparent : Brushes.Transparent,
                BorderThickness = new Thickness(edge == null ? 0 : 1), Margin = new Thickness(0, 0, 0, Appearance.Gap(16)), Child = child
            };
            // the tinted edges are theme roles, so they follow light and dark
            if (edge != null)
            {
                string role = edge switch { "#FF3A2F5A" => "B.VioletWash", "#FF2B4A3F" => "B.SecondaryContainer", "#FF4A3A22" => "B.AmberWash", "#FF4A2525" => "B.DangerWash", "#FF3DD6A6" => "B.Mint", _ => null };
                if (role != null) b.SetResourceReference(Border.BorderBrushProperty, role);
                else b.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(edge));
            }
            // Material 3 filled card: a soft tonal lift on hover that glides instead of snapping. The look adds its outline
            // (Instrument, Blueprint, Pop) and Pop's hard shadow; Blueprint marks hover with the ink colour instead of a tint.
            var look = Looks.Current;
            LookParts.DecorateCard(b, keepOwnEdge: edge != null);
            var tint = new SolidColorBrush(((SolidColorBrush)Ui.Res("B.Surface")).Color);
            b.Background = tint;
            if (look.Grid)
            {
                if (edge == null)
                {
                    b.MouseEnter += (s, e) => b.SetResourceReference(Border.BorderBrushProperty, "B.Mint");
                    b.MouseLeave += (s, e) => b.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
                }
            }
            else
            {
                b.MouseEnter += (s, e) => { if (Ui.Reduced) tint.Color = ((SolidColorBrush)Ui.Res("B.Raised")).Color; else Ui.ColorTo(tint, ((SolidColorBrush)Ui.Res("B.Raised")).Color, 200); };
                b.MouseLeave += (s, e) => { if (Ui.Reduced) tint.Color = ((SolidColorBrush)Ui.Res("B.Surface")).Color; else Ui.ColorTo(tint, ((SolidColorBrush)Ui.Res("B.Surface")).Color, 260); };
            }
            if (look.Lift) Ui.Liftable(b);
            return b;
        }

        private static StackPanel CardTitle(string title, string sub = null)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 0, 0, Appearance.Gap(12)) };
            sp.Children.Add(new TextBlock { Text = title, Style = Ui.Style("T.Title"), FontSize = 16, TextWrapping = TextWrapping.Wrap });
            if (sub != null) sp.Children.Add(new TextBlock { Text = sub, Style = Ui.Style("T.Body"), Foreground = Ui.Res("B.TextMute"), Margin = new Thickness(0, 3, 0, 0) });
            return sp;
        }

        private static FrameworkElement Switch(string label, string sub, bool value, Action<bool> set, string accent = "B.Mint")
        {
            var cb = new CheckBox { Style = Ui.Style("Switch"), IsChecked = value, Tag = Ui.Res(accent), Margin = new Thickness(0, Appearance.Gap(4), 0, Appearance.Gap(10)) };
            var text = new StackPanel();
            text.Children.Add(new TextBlock { Text = label, Foreground = Ui.Res("B.Text"), FontSize = 14, FontFamily = Ui.Font("F.Body"), TextWrapping = TextWrapping.Wrap });
            if (sub != null) text.Children.Add(new TextBlock { Text = sub, Style = Ui.Style("T.Body"), FontSize = 12, Foreground = Ui.Res("B.TextMute"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            // The label, an info button explaining the setting and its default, then the text; the button sits inside the switch's content so the row stays one search item.
            // A grid, so the description wraps inside the space left of the switch instead of running under it (Cantonese and bilingual text is longer).
            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(text);
            var info = InfoIcon.ForSwitch(label, sub, () => cb.IsChecked == true);
            Grid.SetColumn(info, 1);
            row.Children.Add(info);
            cb.Content = row;
            SearchScope.SetItem(cb, (value ? "on " : "off ") + "setting switch");
            cb.Checked += (s, e) => { set(true); Settings.Save(); App.Tray.Refresh(); };
            cb.Unchecked += (s, e) => { set(false); Settings.Save(); App.Tray.Refresh(); };
            return cb;
        }

        private static FrameworkElement Choice<T>(string label, IEnumerable<(string Label, T Value)> options, T current, Action<T> set, string sub = null, bool literalOptions = false)
        {
            var sp = new StackPanel { Margin = new Thickness(0, Appearance.Gap(4), 0, Appearance.Gap(10)) };
            var opts = options.ToList();
            // a grid, so a long label wraps beside its info button instead of pushing it out of the card
            var labelRow = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            labelRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            labelRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            labelRow.Children.Add(new TextBlock { Text = label, Foreground = Ui.Res("B.Text"), FontSize = 14, FontFamily = Ui.Font("F.Body"), VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap });
            var labelInfo = InfoIcon.ForChoice(label, opts, () => current);
            Grid.SetColumn(labelInfo, 1);
            labelRow.Children.Add(labelInfo);
            sp.Children.Add(labelRow);
            if (!string.IsNullOrWhiteSpace(sub))
            {
                labelRow.Margin = new Thickness(0, 0, 0, 2);
                sp.Children.Add(new TextBlock { Text = sub, Style = Ui.Style("T.Body"), FontSize = 12, Foreground = Ui.Res("B.TextMute"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) });
            }
            var wrap = new WrapPanel();
            if (literalOptions) Core.Language.SetLiteral(wrap, true);   // the options are names (accounts, owners) that are not translated
            var buttons = new List<(Button B, T V)>();
            void Paint()
            {
                foreach (var (b, v) in buttons)
                {
                    bool on = EqualityComparer<T>.Default.Equals(v, current);
                    b.Background = on ? Ui.Res("B.Mint") : Ui.Res("B.Raised");
                    b.Foreground = on ? Ui.Res("B.MintInk") : Ui.Res("B.TextSoft");
                    b.BorderBrush = on ? Ui.Res("B.Mint") : Ui.Res("B.LineStrong");
                }
            }
            foreach (var (l, v) in options)
            {
                var val = v;
                var b = Ui.Button(l, null, "Btn.Chip");
                b.Click += (s, e) => { current = val; set(val); Settings.Save(); Paint(); };
                buttons.Add((b, v));
                wrap.Children.Add(b);
            }
            Paint();
            sp.Children.Add(wrap);
            SearchScope.SetItem(sp, "setting choice " + current);
            return sp;
        }

        /// <summary>A typed number setting: stores the value through <paramref name="set"/> and saves the settings when a valid number is committed.</summary>
        private static NumberField Number(string label, string sub, double value, double min, double max, double step, Action<double> set, string unit = null, int decimals = 0, bool snap = false)
            => new NumberField(label, sub, value, min, max, step, v => { set(v); Settings.Save(); }, unit, decimals, snap);

        /// <summary>
        /// One status tile on the overview: a label, the state in large type and a line of detail. Instrument shows the state
        /// in a readout window and Pop fills each tile with one of its three sticker colours (<paramref name="index"/>).
        /// </summary>
        private static FrameworkElement Tile(string label, string value, string sub, Brush accent, string edge = null, int index = 0)
        {
            var look = Looks.Current;
            var sp = new StackPanel();
            var labelText = new TextBlock { Text = label, Style = Ui.Style("T.Body"), FontSize = 13, Foreground = Ui.Res("B.TextSoft") };
            sp.Children.Add(labelText);
            var valueText = new TextBlock { Text = value, Style = Ui.Style("T.Title"), FontSize = 26, Foreground = accent, Margin = new Thickness(0, 6, 0, 6), TextTrimming = TextTrimming.CharacterEllipsis };
            var subText = new TextBlock { Text = sub, Style = Ui.Style("T.Body"), FontSize = 12.5, Foreground = Ui.Res("B.TextMute") };
            string fill = null, ink = null;
            if (look.Vibrant)
            {
                (fill, ink) = (index % 3) switch { 0 => ("B.TertiaryContainer", "B.OnTertiaryContainer"), 1 => ("B.MintWash", "B.OnPrimaryContainer"), _ => ("B.SecondaryContainer", "B.OnSecondaryContainer") };
                foreach (var t in new[] { labelText, valueText, subText }) t.SetResourceReference(TextBlock.ForegroundProperty, ink);
                edge = null;
            }
            sp.Children.Add(LookParts.Readout(valueText));
            sp.Children.Add(subText);
            var c = Card(sp, look.Vibrant ? null : edge, 16);
            if (fill != null)
            {
                c.SetResourceReference(Border.BackgroundProperty, fill);
                c.MouseEnter += (s, e) => c.SetResourceReference(Border.BackgroundProperty, fill);
            }
            c.Margin = new Thickness(0, 0, 14, Appearance.Gap(14));
            return SearchScope.SetItem(c);
        }

        /// <summary>"9 text, 2 links, 1 file and 1 picture": counts with the right singular or plural, empty kinds left out.</summary>
        private static string Counted(params (int N, string One, string Many)[] parts)
        {
            var items = parts.Where(p => p.N > 0).Select(p => $"{p.N} {(p.N == 1 ? p.One : p.Many)}").ToList();
            if (items.Count == 0) return "Nothing yet today";
            return items.Count == 1 ? items[0] : string.Join(", ", items.Take(items.Count - 1)) + " and " + items[^1];
        }

        private static TextBox Input(string text, double width = double.NaN, string hint = null)
        {
            var t = new FieldBox { Style = Ui.Style("Input"), Text = text ?? "", Margin = new Thickness(0, 0, 8, 8), ToolTip = hint };
            if (!double.IsNaN(width)) { t.PreferredWidth = width; t.HorizontalAlignment = HorizontalAlignment.Left; }
            return t;
        }

        // -------------------------------------------------------------- overview

        // -------------------------------------------------------------- bulk selection state (one reusable helper per list)

        private BulkSelect<ActivityEntry> _activityBulk;
        private BulkSelect<Shortcut> _shortcutBulk;
        private BulkSelect<string> _gameBulk;
        private BulkSelect<Outage> _outageBulk;

        private void InitBulk()
        {
            _activityBulk = new BulkSelect<ActivityEntry>(() => Navigate("activity", animate: false), "entries");
            _shortcutBulk = new BulkSelect<Shortcut>(() => Navigate("shortcuts", animate: false), "shortcuts");
            _gameBulk = new BulkSelect<string>(() => Navigate("game", animate: false), "games", StringComparer.OrdinalIgnoreCase);
            _outageBulk = new BulkSelect<Outage>(() => Navigate("activity", animate: false), "outages");
        }

        // -------------------------------------------------------------- history

        private FrameworkElement HistoryPage()
        {
            bool repo = ClipRepo.InUse;
            var root = PageRoot("Clipboard", "History", repo
                ? "Every copy, kept in a Git repository on this computer. Each copy, edit, pin and removal is a commit, and there is no limit."
                : $"The last {Settings.Current.HistorySize} copies, kept in memory only. Quitting the app forgets them. Turn on the repository under Repository to keep every copy.");
            var section = repo
                ? AddSectionTabs(root, "clipboard.history", ("copies", "All copies"), ("repo", "Repository"))
                : AddSectionTabs(root, "clipboard.history", ("memory", "In memory"), ("repo", "Repository"));
            if (section == "repo") { HistoryRepositorySection(root, repo); return root; }
            if (repo) { HistoryCopiesSection(root); return root; }
            if (App.History.Items.Count == 0)
            {
                root.Children.Add(EmptyCard(Icons.Clipboard, Core.Language.Headline("history.empty"), "Nothing yet. Copy something and it shows up here.", "Check the toast settings", () => NavigateSub("clipboard.toasts")));
                return root;
            }
            var list = new StackPanel();
            _historyRows.Clear();
            foreach (var it in App.History.Items) list.Children.Add(HistoryRow(it, selectable: true));
            // The bar lives inside the card so a page search that hides rows never hides the controls to select them.
            list.Children.Insert(0, BulkBar());
            root.Children.Add(Card(list, pad: 10));
            return root;
        }

        // ---- bulk actions on history: select mode, select all visible, copy, save, remove

        private bool _selecting;
        private readonly HashSet<ClipItem> _selected = new HashSet<ClipItem>();
        private readonly List<(ClipItem Item, FrameworkElement Row)> _historyRows = new List<(ClipItem, FrameworkElement)>();

        private FrameworkElement BulkBar()
        {
            _selected.IntersectWith(App.History.Items);
            var bar = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            var toggle = Ui.Button(_selecting ? "Done selecting" : "Select", () => { _selecting = !_selecting; if (!_selecting) _selected.Clear(); Navigate("history", animate: false); }, _selecting ? "Btn.Accent" : "Btn.Ghost");
            toggle.Margin = new Thickness(0, 0, 8, 0);
            bar.Children.Add(toggle);
            if (!_selecting) return bar;
            var count = new TextBlock { Text = $"{_selected.Count} selected", Style = Ui.Style("T.Body"), Foreground = Ui.Res("B.Text"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 12, 0) };
            AutomationProperties.SetLiveSetting(count, System.Windows.Automation.AutomationLiveSetting.Polite);
            bar.Children.Add(count);
            Button Act(string label, Action a, string style = "Btn.Ghost")
            {
                var b = Ui.Button(label, a, style);
                b.Margin = new Thickness(0, 0, 8, 0);
                b.IsEnabled = label.StartsWith("Select all") || _selected.Count > 0;
                bar.Children.Add(b);
                return b;
            }
            Act("Select all shown", () =>
            {
                foreach (var (it, row) in _historyRows) if (row.IsVisible) _selected.Add(it);
                Navigate("history", animate: false);
            });
            Act("Copy", () => ClipboardWatcher.SetText(string.Join(Environment.NewLine, Ordered().Select(TextFor))));
            Act("Save as text…", () =>
            {
                var d = new Microsoft.Win32.SaveFileDialog { FileName = "clipboard-history.txt", Filter = "Text|*.txt" };
                if (d.ShowDialog() == true) File.WriteAllText(d.FileName, string.Join(Environment.NewLine, Ordered().Select(TextFor)));
            });
            Act("Remove from history", () =>
            {
                var n = _selected.Count;
                var ok = new ConfirmWindow($"Remove {n} {(n == 1 ? "copy" : "copies")} from history?", "They are only removed from this list. Nothing on disk or on the clipboard changes.", "Remove", danger: true);
                ok.Confirmed += _ =>
                {
                    foreach (var it in _selected.ToList()) App.History.Items.Remove(it);
                    _selected.Clear();
                    Navigate("history", animate: false);
                };
                ok.Show();
            }, "Btn.Danger");
            return bar;
        }

        private IEnumerable<ClipItem> Ordered() => App.History.Items.Where(_selected.Contains);

        private static string TextFor(ClipItem it) =>
            it.Text ?? (it.Files.Length > 0 ? string.Join(Environment.NewLine, it.Files) : $"[{it.Kind.ToString().ToLowerInvariant()}]");

        private FrameworkElement HistoryRow(ClipItem it, bool selectable = false)
        {
            var g = new Grid { Margin = Appearance.Vertical(6, 4, 6, 4) };
            if (selectable && _selecting)
            {
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var cb = new CheckBox { IsChecked = _selected.Contains(it), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 12, 0) };
                AutomationProperties.SetName(cb, Core.Language.T("Select") + " " + (it.Preview ?? it.Kind.ToString())); Core.Language.SetLiteral(cb, true);   // the copied text is the person's own
                cb.Checked += (s, e) => { _selected.Add(it); Navigate("history", animate: false); };
                cb.Unchecked += (s, e) => { _selected.Remove(it); Navigate("history", animate: false); };
                g.Children.Add(cb);
            }
            int c0 = g.ColumnDefinitions.Count;
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var icon = it.Kind switch
            {
                ClipKind.Url => Icons.Link, ClipKind.Files => Icons.File, ClipKind.Image => Icons.Image, ClipKind.Audio => Icons.Audio,
                ClipKind.Json => Icons.Braces, ClipKind.Color => Icons.Palette, ClipKind.Email => Icons.Mail, ClipKind.Command => Icons.Bolt, _ => Icons.Text
            };
            var chip = Ui.IconChip(icon, Ui.Res("B.OnPrimaryContainer"), Ui.Res("B.MintWash"));
            Grid.SetColumn(chip, c0); g.Children.Add(chip);
            var mid = new StackPanel { Margin = new Thickness(12, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center };
            var prev = Core.PathDisplay.Shown(it.Preview ?? "").Replace("\r", " ").Replace("\n", " ");
            mid.Children.Add(LiteralText(new TextBlock { Text = prev.Length > 140 ? prev[..140] + "…" : prev, Foreground = Ui.Res("B.Text"), FontSize = 12, FontFamily = it.Kind == ClipKind.Files ? Ui.Font("F.Mono") : Ui.Font("F.Body"), TextTrimming = TextTrimming.CharacterEllipsis }));
            mid.Children.Add(Ui.Mono($"{it.Kind.ToString().ToLowerInvariant()} · {it.At:HH:mm:ss}", Ui.Res("B.TextMute"), 11));
            Grid.SetColumn(mid, c0 + 1); g.Children.Add(mid);
            var btns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var again = Ui.Button("Copy again", () => CopyAgain(it), "Btn.Ghost");
            again.Margin = new Thickness(0, 0, 8, 0);
            var acts = Ui.Button("Actions", () => App.Toasts.ShowClip(it), "Btn.Ghost");
            acts.Margin = new Thickness(0);
            btns.Children.Add(again); btns.Children.Add(acts);
            Grid.SetColumn(btns, c0 + 2); g.Children.Add(btns);
            var row = new Border { CornerRadius = new CornerRadius(12), Padding = new Thickness(6, Appearance.Gap(6), 6, Appearance.Gap(6)), Child = g, Background = Brushes.Transparent };
            SearchScope.SetItem(row, $"{it.Kind} {it.Text} {string.Join(" ", it.Files ?? Array.Empty<string>())}");
            if (selectable) _historyRows.Add((it, row));
            if (selectable && _selected.Contains(it)) row.Background = Ui.Res("B.SecondaryContainer");
            row.MouseEnter += (s, e) => row.Background = Ui.Res("B.Raised");
            row.MouseLeave += (s, e) => row.Background = selectable && _selected.Contains(it) ? Ui.Res("B.SecondaryContainer") : Brushes.Transparent;
            return row;
        }

        private static void CopyAgain(ClipItem it)
        {
            switch (it.Kind)
            {
                case ClipKind.Files when !it.IsPathText: ClipboardWatcher.SetFiles(it.Files); break;
                case ClipKind.Image when it.Image != null: ClipboardWatcher.SetImage(it.Image); break;
                default: if (it.Text != null) ClipboardWatcher.SetText(it.Text); else if (it.Files.Length > 0) ClipboardWatcher.SetText(string.Join(Environment.NewLine, it.Files)); break;
            }
        }

        // -------------------------------------------------------------- clipboard settings

        private FrameworkElement ClipboardPage() => _subKey == "clipboard.sounds" ? ClipboardSoundsPage() : ClipboardToastsPage();

        private FrameworkElement ClipboardToastsPage()
        {
            var s = Settings.Current;
            var root = PageRoot("Clipboard", "Toasts and behaviour", "What shows up in the corner when the clipboard changes, and when a copied install command runs by itself.");
            var section = AddSectionTabs(root, "clipboard.toasts", ("toasts", "Toasts"), ("install", "Install commands"));
            if (section == "install")
            {
                root.Children.Add(Card(InstallCommandsCard()));
                return root;
            }
            if (!s.ClipboardEnabled)
                root.Children.Add(StateBanner(Icons.Clipboard, "Clipboard toasts are off", "No card shows in the corner when you copy. The other switches below keep their values.", false, "Turn on toasts", () => { s.ClipboardEnabled = true; Settings.Save(); Navigate("clipboard", animate: false); }));
            var a = new StackPanel();
            a.Children.Add(Switch("Clipboard toasts", "Shows a small card in the corner for every copy. On by default.", s.ClipboardEnabled, v => s.ClipboardEnabled = v));
            a.Children.Add(Switch("Install results take over the screen", "Every installation that finishes or fails fills the screen: a short celebration that leaves by itself, or an alarm that stays until you dismiss it. Off, or in low stimulation or while a game runs, an ordinary notification is shown instead. On by default.", s.InstallTakeover, v => s.InstallTakeover = v));
            a.Children.Add(Switch("Keep open on hover", "Resting the pointer on a toast holds it open and shows its action buttons. On by default.", s.KeepOpenOnHover, v => s.KeepOpenOnHover = v));
            a.Children.Add(Switch("Render Markdown", "Shows headings, lists, code and links in the preview as formatted text instead of raw characters. On by default.", s.RenderMarkdown, v => s.RenderMarkdown = v));
            a.Children.Add(Switch("Skip password managers", "Copies the source app marks as private (password managers do this) never pop up or reach history. On by default.", s.IgnoreSensitiveSources, v => s.IgnoreSensitiveSources = v));
            a.Children.Add(Switch("Quick commands", "Runs :mp4, :push and your own shortcuts as soon as they land on the clipboard. On by default.", s.QuickCommandsEnabled, v => s.QuickCommandsEnabled = v));
            a.Children.Add(Number("Toast duration", "How long a toast stays on screen before it fades. Default: 3 s.", s.ToastSeconds, 1, 600, 0.5, v => s.ToastSeconds = v, "s", 1));
            root.Children.Add(Card(a));
            return root;
        }

        /// <summary>The media folder as it is set, without creating it, and whether the drive that holds it is there.</summary>
        internal static (string Path, bool DriveMissing) MediaFolderState()
        {
            var s = Settings.Current;
            var dir = string.IsNullOrWhiteSpace(s.MediaSaveFolder) ? System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Monitoring Tools") : s.MediaSaveFolder;
            string rootDir = null;
            try { rootDir = System.IO.Path.GetPathRoot(dir); } catch { }
            bool missing = !string.IsNullOrEmpty(rootDir) && !System.IO.Directory.Exists(rootDir);
            return (dir, missing);
        }

        /// <summary>How many saved pictures, sounds and text files the media folder holds. Null when it cannot be read.</summary>
        internal static (int Images, int Audio, int Text)? MediaCounts(string dir)
        {
            try
            {
                if (!System.IO.Directory.Exists(dir)) return (0, 0, 0);
                int img = 0, aud = 0, txt = 0;
                foreach (var f in System.IO.Directory.EnumerateFiles(dir))
                {
                    var ext = System.IO.Path.GetExtension(f).ToLowerInvariant();
                    if (MonitoringTools.Clip.ClipItem.ImageExt.Contains(ext)) img++;
                    else if (MonitoringTools.Clip.ClipItem.AudioExt.Contains(ext)) aud++;
                    else if (ext == ".txt" || ext == ".md") txt++;
                }
                return (img, aud, txt);
            }
            catch { return null; }
        }

        private FrameworkElement ClipboardSoundsPage()
        {
            var s = Settings.Current;
            var root = PageRoot("Clipboard", "Sounds and media", "Short cues when an action finishes, and the folder where saved clipboard pictures, sounds and text go.");
            root.MaxWidth = 1000;
            var (mediaDir, driveMissing) = MediaFolderState();
            if (driveMissing)
                root.Children.Add(StateBanner(Icons.Folder, "The media folder is not available", "The drive that holds " + mediaDir + " is not connected. Nothing was moved or changed. Connect the drive, or choose a folder on another drive and press Save.", true));
            if (!s.SoundsEnabled)
                root.Children.Add(StateBanner(Icons.Audio, "Sound effects are off", "No cue plays when an action finishes, fails, or the connection changes. The volume below keeps its value.", false, "Turn on sound effects", () => { s.SoundsEnabled = true; Settings.Save(); Sounds.Play(Cue.Success); Navigate("clipboard", animate: false); }));

            var snd = new StackPanel();
            snd.Children.Add(CardTitle("Sound effects", "Short cues when an action finishes, fails, or the connection drops and returns. Quiet during Windows quiet time, presentations and games."));
            snd.Children.Add(Switch("Sound effects", "Plays a short cue when an action finishes or fails, or when the connection drops and returns. Quiet during Windows quiet time, presentations and games. On by default.", s.SoundsEnabled, v => { s.SoundsEnabled = v; if (v) Sounds.Play(Cue.Success); }));
            snd.Children.Add(Number("Volume", "How loud the cues are. This does not change the Windows volume. Default: 60 %.", Math.Round(s.SoundVolume * 100), 0, 100, 5, v => { s.SoundVolume = v / 100.0; Sounds.Play(Cue.Success); }, "%"));
            var hear = new WrapPanel { Margin = new Thickness(0, 6, 0, 0), Tag = "hear-a-cue" };
            AutomationProperties.SetName(hear, "Hear a cue");
            foreach (var (label, cue) in new[] { ("Done", Cue.Complete), ("Failed", Cue.Warning), ("Offline", Cue.Warning), ("Back online", Cue.Restored) })
            {
                var c = cue;
                var b = Ui.Button(label, () => Sounds.Play(c), "Btn.Chip", Icons.Audio);
                b.Margin = new Thickness(0, 0, 8, 8);
                b.IsEnabled = s.SoundsEnabled;
                AutomationProperties.SetName(b, "Hear the " + label.ToLowerInvariant() + " cue");
                b.ToolTip = s.SoundsEnabled ? "Plays the sound used when something is " + label.ToLowerInvariant() + "." : "Turn on sound effects to hear it.";
                hear.Children.Add(b);
            }
            snd.Children.Add(hear);
            root.Children.Add(Card(snd));

            var m = new StackPanel();
            m.Children.Add(CardTitle("Media folder", "Saved clipboard images, audio and text go here."));
            var row = new WrapPanel();
            var box = Input(mediaDir, 460);
            row.Children.Add(box);
            row.Children.Add(Ui.Button("Save", () => { s.MediaSaveFolder = box.Text.Trim(); Settings.Save(); Navigate("clipboard", animate: false); }, "Btn.Accent"));
            var open = Ui.Button("Open", () => ActionProvider.Shell(s.ResolvedMediaFolder));
            open.IsEnabled = !driveMissing;
            row.Children.Add(open);
            m.Children.Add(row);
            var counts = driveMissing ? null : MediaCounts(mediaDir);
            m.Children.Add(Ui.Text(counts is { } c3
                ? $"{c3.Images} {(c3.Images == 1 ? "picture" : "pictures")}, {c3.Audio} {(c3.Audio == 1 ? "sound" : "sounds")} and {c3.Text} text {(c3.Text == 1 ? "file" : "files")} saved here."
                : "The saved files cannot be counted right now."));
            root.Children.Add(Card(m));
            return root;
        }

        // -------------------------------------------------------------- shortcuts and script editor

        internal FrameworkElement ShortcutsPage()
        {
            var s = Settings.Current;
            var root = PageRoot("Shortcuts", "Shortcuts and scripts",
                "Make your own :commands. Copy any path or text with :name on the end and your batch or PowerShell script runs with it.");

            // commit message for :push
            var push = new StackPanel();
            push.Children.Add(CardTitle(":push message", "Built in. Stages everything, commits with this message and pushes the current branch."));
            var pr = new WrapPanel();
            var template = Ui.Mono(string.IsNullOrWhiteSpace(s.CommitTemplate) ? "not set yet: the first :push will ask" : s.CommitTemplate, Ui.Res(string.IsNullOrWhiteSpace(s.CommitTemplate) ? "B.Amber" : "B.Text"), 12);
            template.TextWrapping = TextWrapping.Wrap;
            pr.Children.Add(new Border { Background = Ui.Res("B.Sunken"), CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 10, 8), Child = template });
            pr.Children.Add(Ui.Button("Edit", () =>
            {
                var d = new CommitTemplateWindow(continueAfter: false);
                d.Closed += (o, e) => Navigate("shortcuts", animate: false);
                d.Show();
            }));
            push.Children.Add(pr);
            if (string.IsNullOrWhiteSpace(s.CommitTemplate))
            {
                // The pointer says the message is not set, so the box to set it sits right here.
                var quick = QuickAdd.For(QuickKeys.CommitTemplate, showSettingsLink: false);
                quick.Saved += v => { template.Text = v; template.Foreground = Ui.Res("B.Text"); };   // stays put so the Saved check is seen
                push.Children.Add(quick);
            }
            root.Children.Add(Card(push));

            // list
            var list = new StackPanel();
            var add = Ui.Button("New shortcut", NewShortcut, "Btn.Accent", Icons.Plus);
            var head = TitleWithAction(CardTitle("Your shortcuts", s.Shortcuts.Count == 0 ? "None yet." : null), add);
            list.Children.Add(head);
            _shortcutBulk.Begin();
            _shortcutBulk.Prune(s.Shortcuts);
            if (s.Shortcuts.Count > 0) list.Children.Add(_shortcutBulk.Bar(ShortcutBulkActions()));
            var wrap = new WrapPanel();
            foreach (var sc in s.Shortcuts)
            {
                var x = sc;
                if (_shortcutBulk.Selecting)
                {
                    var line = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 4) };
                    line.Children.Add(new Border { Background = Ui.Res("B.MintWash"), CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 3, 8, 4), Child = Ui.Mono(":" + sc.Name, Ui.Res("B.OnPrimaryContainer")) });
                    line.Children.Add(LiteralText(new TextBlock { Text = string.IsNullOrWhiteSpace(sc.Description) ? sc.Shell.ToString() : sc.Shell + " · " + sc.Description, Style = Ui.Style("T.Body"), Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center }));
                    SearchScope.SetItem(line, $"{sc.Name} {sc.Shell} {sc.Description}");
                    list.Children.Add(_shortcutBulk.Wrap(sc, line, ":" + sc.Name));
                    continue;
                }
                var chip = Ui.Button(":" + sc.Name, () => { _editing = x; Navigate("shortcuts", animate: false); }, "Btn.Chip");
                if (_editing != null && _editing.Name == sc.Name) { chip.Background = Ui.Res("B.Mint"); chip.Foreground = Ui.Res("B.MintInk"); }
                chip.ToolTip = $"{sc.Shell} · {sc.Description}"; Core.Language.SetLiteral(chip, true);   // the description is the person's own
                SearchScope.SetItem(chip, $"{sc.Shell} {sc.Description}");
                wrap.Children.Add(chip);
            }
            list.Children.Add(wrap);
            root.Children.Add(Card(list));
            if (_guiding) root.Children.Add(ShortcutGuide.Build(sc => { _guiding = false; _editing = sc; Navigate("shortcuts", animate: false); }, () => { _guiding = false; Navigate("shortcuts", animate: false); }));

            if (_editing == null && s.Shortcuts.Count > 0) _editing = s.Shortcuts[0];
            if (_editing != null) root.Children.Add(Editor(_editing));
            return root;
        }

        private IEnumerable<BulkAction<Shortcut>> ShortcutBulkActions()
        {
            yield return new BulkAction<Shortcut>
            {
                Label = "Export as JSON…", Hint = "Save the chosen shortcuts, with their scripts, to one JSON file.",
                Run = items => BulkSelect<Shortcut>.SaveText("shortcuts.json", "JSON|*.json", ListActions.ShortcutsJson(items, Shortcuts.ReadScript), items.Count, items.Count == 1 ? "shortcut" : "shortcuts")
            };
            yield return new BulkAction<Shortcut>
            {
                Label = "Duplicate", Hint = "Make a copy of each chosen shortcut and its script under a new name ending in -copy.",
                Run = items =>
                {
                    var made = ListActions.Duplicate(items);
                    Settings.Save();
                    _shortcutBulk.SelectNone();
                    App.Toasts?.ShowNotice("Duplicated", made.Count == 0 ? "No copy could be made: no free name was left." : $"{made.Count} {(made.Count == 1 ? "shortcut" : "shortcuts")} copied: " + string.Join(", ", made.Select(m => ":" + m.Name)), App.Toasts.Mint, 4, icon: Icons.Code);
                    Navigate("shortcuts", animate: false);
                }
            };
            yield return new BulkAction<Shortcut>
            {
                Label = "Delete…", Danger = true, Hint = "Delete the chosen shortcuts and their script files, after a two-key confirmation.",
                Run = items =>
                {
                    int n = items.Count;
                    var chosen = items.ToList();
                    _shortcutBulk.ConfirmThen($"Delete {n} {(n == 1 ? "shortcut" : "shortcuts")}?", "The shortcuts and their script files are removed from this computer. This cannot be undone.", "Delete", () =>
                    {
                        if (_editing != null && chosen.Contains(_editing)) _editing = null;
                        ListActions.DeleteShortcuts(chosen);
                        Settings.Save();
                    });
                }
            };
        }

        private void NewShortcut()
        {
            // The guided form creates the shortcut step by step; name and shell are chosen there.
            _guiding = true;
            Navigate("shortcuts", animate: false);
        }

        private bool _guiding;

        private FrameworkElement Editor(Shortcut sc)
        {
            var root = new StackPanel();
            var top = new WrapPanel();
            var nameBox = Input(sc.Name, 180, "Name: letters, digits, - and _");
            var descBox = Input(sc.Description, 340, "What it does (shows as the chip tooltip)");
            top.Children.Add(new StackPanel { Children = { Ui.Mono("Name", Ui.Res("B.TextMute"), 11), nameBox } });
            top.Children.Add(new StackPanel { Children = { Ui.Mono("Description", Ui.Res("B.TextMute"), 11), descBox } });
            root.Children.Add(top);

            var shell = sc.Shell;
            root.Children.Add(Choice("Runs with", new[] { ("PowerShell", ScriptShell.PowerShell), ("Batch (.bat)", ScriptShell.Batch) }, shell, v => shell = v, "Whether the script is a PowerShell script (.ps1) or a batch file (.bat). Default: PowerShell."));
            bool showWin = sc.ShowWindow, elev = sc.RunElevated;
            var flags = new WrapPanel();
            var sw = Switch("Show a console window", "Lets the console window of the script appear while it runs. Off runs it hidden. Off by default.", showWin, v => showWin = v); ((FrameworkElement)sw).Margin = new Thickness(0, 0, 28, 8);
            flags.Children.Add(sw);
            flags.Children.Add(Switch("Run as administrator", "Runs the script with administrator rights, which asks for consent once per run unless the service already has them. Off by default.", elev, v => elev = v, "B.Amber"));
            root.Children.Add(flags);

            // editor with a line-number gutter
            var code = new TextBox
            {
                Text = Shortcuts.ReadScript(sc), AcceptsReturn = true, AcceptsTab = true, FontFamily = Ui.Font("F.Mono"), FontSize = 12,
                Foreground = Ui.Res("B.Text"), Background = Brushes.Transparent, BorderThickness = new Thickness(0), CaretBrush = Ui.Res("B.Mint"),
                SelectionBrush = Ui.Res("B.Mint"), VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                TextWrapping = TextWrapping.NoWrap, MinHeight = 260, MaxHeight = 420, Padding = new Thickness(4, 10, 10, 10)
            };
            var gutter = new TextBlock { FontFamily = Ui.Font("F.Mono"), FontSize = 12, Foreground = Ui.Res("B.TextMute"), TextAlignment = TextAlignment.Right, Padding = new Thickness(10, 10, 8, 10), MinWidth = 40 };
            var gutterScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Hidden, Content = gutter, IsHitTestVisible = false };
            void Lines() => gutter.Text = string.Join("\n", Enumerable.Range(1, Math.Max(1, code.LineCount < 1 ? code.Text.Split('\n').Length : code.LineCount)));
            code.TextChanged += (s, e) => Lines();
            code.Loaded += (s, e) => Lines();
            code.AddHandler(ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler((s, e) => gutterScroll.ScrollToVerticalOffset(e.VerticalOffset)));
            var edGrid = new Grid();
            edGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            edGrid.ColumnDefinitions.Add(new ColumnDefinition());
            edGrid.Children.Add(new Border { Background = Ui.Res("B.Ground"), CornerRadius = new CornerRadius(12, 0, 0, 12), Child = gutterScroll });
            Grid.SetColumn(code, 1);
            edGrid.Children.Add(code);
            var editorFrame = new Border { Background = Ui.Res("B.Sunken"), CornerRadius = new CornerRadius(12), BorderBrush = Ui.Res("B.LineStrong"), BorderThickness = new Thickness(1), Child = edGrid, Margin = new Thickness(0, 4, 0, 10) };
            code.GotKeyboardFocus += (s, e) => editorFrame.BorderBrush = Ui.Res("B.Mint");
            code.LostKeyboardFocus += (s, e) => editorFrame.BorderBrush = Ui.Res("B.LineStrong");
            if (string.IsNullOrWhiteSpace(code.Text)) root.Children.Add(ScriptPresets.Chips(shell, p => { code.Text = p.Body; }));
            root.Children.Add(editorFrame);

            // snippet inserts
            var snippets = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
            snippets.Children.Add(Ui.Mono("Insert", Ui.Res("B.TextMute"), 11));
            void Snip(string label, string ps, string bat)
            {
                var b = Ui.Button(label, () =>
                {
                    var text = shell == ScriptShell.Batch ? bat : ps;
                    var at = code.CaretIndex;
                    code.Text = code.Text.Insert(at, text);
                    code.CaretIndex = at + text.Length;
                    code.Focus();
                }, "Btn.Chip");
                b.Height = 26;
                snippets.Children.Add(b);
            }
            Snip("input path", "$Target", "%~1");
            Snip("folder of input", "(Split-Path -Parent $Target)", "%~dp1");
            Snip("name only", "[IO.Path]::GetFileNameWithoutExtension($Target)", "%~n1");
            Snip("today", "(Get-Date -Format 'yyyy-MM-dd')", "%date%");
            Snip("open in VS Code", "code \"$Target\"\r\n", "code \"%~1\"\r\n");
            Snip("zip next to it", "Compress-Archive -Path \"$Target\" -DestinationPath \"$Target.zip\" -Force\r\n", "tar -a -c -f \"%~1.zip\" \"%~1\"\r\n");
            Snip("copy to clipboard", "Set-Clipboard -Value \"$Target\"\r\n", "echo %~1| clip\r\n");
            root.Children.Add(snippets);

            // test run
            var test = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            var input = Input("", 380, "Test input (a path or any text)");
            var output = new TextBlock { Style = Ui.Style("T.Mono"), Foreground = Ui.Res("B.TextSoft"), Margin = new Thickness(0, 6, 0, 0) };
            var status = Ui.Mono("", Ui.Res("B.TextMute"), 11);

            Shortcut Commit()
            {
                var newName = nameBox.Text.Trim();
                if (!Shortcuts.IsValidName(newName) || Shortcuts.Reserved.Contains(newName.ToLowerInvariant()) || Formats.IsKnown(newName) && false)
                { status.Text = "Name must start with a letter: letters, digits, - and _ only, not 'push'."; status.Foreground = Ui.Res("B.Amber"); return null; }
                var clash = Shortcuts.Find(newName);
                if (clash != null && clash != sc) { status.Text = $":{newName} already exists."; status.Foreground = Ui.Res("B.Amber"); return null; }
                var oldPath = sc.ScriptPath;
                sc.Name = newName; sc.Description = descBox.Text.Trim(); sc.Shell = shell; sc.ShowWindow = showWin; sc.RunElevated = elev;
                if (!string.Equals(oldPath, sc.ScriptPath, StringComparison.OrdinalIgnoreCase)) try { File.Delete(oldPath); } catch { }
                Shortcuts.WriteScript(sc, code.Text);
                Settings.Save();
                status.Text = $"Saved. Copy something with :{sc.Name} on the end to run it."; status.Foreground = Ui.Res("B.Mint");
                return sc;
            }

            test.Children.Add(input);
            test.Children.Add(Ui.Button("Save and run", async () =>
            {
                if (Commit() == null) return;
                output.Text = "running…";
                var r = await Shortcuts.RunAsync(sc, input.Text);
                output.Text = $"exit {r.ExitCode} · {r.Took.TotalSeconds:0.00} s\n{ActionProvider.Tail(r.Output, 14)}";
            }, "Btn.Ghost", Icons.Play));
            root.Children.Add(test);

            var bar = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            bar.Children.Add(Ui.Button("Save", () => { if (Commit() != null) Navigate("shortcuts", animate: false); }, "Btn.Accent"));
            bar.Children.Add(Ui.Button("Open in editor", () => { Commit(); ExternalEditor.OpenAndTell(sc.ScriptPath); }));
            bar.Children.Add(Ui.Button("Open scripts folder", () => ActionProvider.Shell(Shortcuts.Folder)));
            bar.Children.Add(Ui.Button("Delete", () =>
            {
                try { File.Delete(sc.ScriptPath); } catch { }
                Settings.Current.Shortcuts.Remove(sc);
                Settings.Save();
                _editing = null;
                Navigate("shortcuts", animate: false);
            }, "Btn.Danger"));
            var historyHost = new StackPanel { Visibility = Visibility.Collapsed };
            bar.Children.Add(Ui.Button("History", () =>
            {
                if (historyHost.Visibility == Visibility.Visible) { historyHost.Visibility = Visibility.Collapsed; return; }
                if (historyHost.Children.Count == 0)
                    historyHost.Children.Add(HistoryPanel.Build(ScriptHistory.ScriptKey(sc.Name), () => code.Text, t => { code.Text = t; Commit(); }, "script"));
                historyHost.Visibility = Visibility.Visible;
            }, "Btn.Ghost", Icons.Restart));
            root.Children.Add(bar);
            root.Children.Add(historyHost);
            root.Children.Add(status);
            root.Children.Add(output);

            var card = new StackPanel();
            card.Children.Add(CardTitle("Edit :" + sc.Name));
            card.Children.Add(root);
            return Card(card);
        }

        // -------------------------------------------------------------- network and DNS

        private FrameworkElement NetworkPage()
        {
            var s = Settings.Current;
            if (_subKey == "network.dns") return DnsPage();
            var root = PageRoot("Network and system", "Internet", "The offline dialog stays on top until the line comes back or you dismiss it.");
            var section = AddSectionTabs(root, "network.internet", ("connection", "Connection"), ("ip", "Public IP"));
            if (section == "ip") { root.Children.Add(PublicIpCard()); return root; }
            var net = App.Net?.Current;
            if (net != null && !net.Online)
                root.Children.Add(StateBanner(Icons.WifiOff, net.Headline ?? "No internet connection", (net.Explanation ?? "The last check did not reach the internet.") + " Your settings were not changed.", true, "Test now", () => App.Net.ProbeNow()));
            var a = new StackPanel();
            a.Children.Add(Switch("Network alerts", "Shows a dialog when the internet drops and keeps it up until the line returns or you dismiss it. On by default.", s.NetworkEnabled, v => s.NetworkEnabled = v));
            a.Children.Add(Number("Check every", "How often the connection is tested. A shorter time notices a drop sooner and makes slightly more small requests. Default: 3 s.", s.ProbeIntervalSeconds, 1, 3600, 1, v => s.ProbeIntervalSeconds = (int)v, "s"));
            a.Children.Add(Number("Alert after", "How many failed checks in a row are needed before the dialog appears. A higher number avoids false alarms. Default: 2 in a row.", s.FailuresBeforeAlert, 1, 20, 1, v => s.FailuresBeforeAlert = (int)v, "checks"));
            var tools = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            tools.Children.Add(Ui.Button("Test now", () => App.Net.ProbeNow(), "Btn.Ghost", Icons.Wifi));
            tools.Children.Add(Ui.Button("Release & renew IP", async () =>
            {
                var rc = await Elevated.RunAsync("ipconfig /release", "ipconfig /renew", "ipconfig /flushdns");
                App.Toasts.ShowNotice(rc == 0 ? "IP address renewed" : rc == -2 ? "Cancelled" : "ipconfig finished", rc == 0 ? "Released, renewed and flushed DNS." : $"Exit code {rc}.", rc == 0 ? App.Toasts.Mint : App.Toasts.Amber, 4, icon: Icons.Bolt);
                App.Net.ProbeNow();
            }, "Btn.Ghost", Icons.Bolt));
            a.Children.Add(tools);
            root.Children.Add(Card(a));
            return root;
        }

        private FrameworkElement DnsPage()
        {
            var s = Settings.Current;
            var root = PageRoot("Network and system", "DNS", "Choose which DNS servers this computer uses. Switching needs administrator rights: one prompt, or none when the service runs elevated.");
            var d = new StackPanel();
            var active = DnsSwitcher.ActiveProfileName();
            d.Children.Add(CardTitle("DNS profiles", $"Now using {active ?? "unknown"} ({DnsSwitcher.CurrentServers()}). Switching needs admin rights: one prompt, or none when the service runs elevated."));
            foreach (var p in s.DnsProfiles.ToList())
            {
                var prof = p;
                // the name over its servers, the buttons beside them: nothing is squeezed on a narrow page
                var g = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                g.ColumnDefinitions.Add(new ColumnDefinition());
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var who = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
                var nm = new TextBlock { Text = p.Name, Foreground = p.Name == active ? Ui.Res("B.Mint") : Ui.Res("B.Text"), FontSize = 14, FontFamily = Ui.Font("F.Body"), FontWeight = p.Name == active ? FontWeights.SemiBold : FontWeights.Normal, TextWrapping = TextWrapping.Wrap };
                who.Children.Add(nm);
                var addr = Ui.Mono(p.ToString(), Ui.Res("B.TextSoft"));
                addr.TextWrapping = TextWrapping.Wrap; addr.Margin = new Thickness(0, 2, 0, 0);
                who.Children.Add(addr);
                g.Children.Add(who);
                var btns = new StackPanel { Orientation = Orientation.Horizontal };
                var use = Ui.Button(p.Name == active ? "In use" : "Use", () => UseDnsProfile(prof), p.Name == active ? "Btn.Ghost" : "Btn.Accent");
                use.Margin = new Thickness(0, 0, 8, 0);
                btns.Children.Add(use);
                if (!p.IsAutomatic)
                {
                    var del = Ui.Button("Remove", () => { s.DnsProfiles.Remove(prof); Settings.Save(); Navigate("network", animate: false); });
                    del.Margin = new Thickness(0);
                    btns.Children.Add(del);
                }
                btns.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(btns, 1); g.Children.Add(btns);
                d.Children.Add(g);
            }
            if (_dnsOffer != null) d.Children.Add(DnsSavedOffer());
            if (_dnsGuiding) d.Children.Add(DnsGuide());
            else d.Children.Add(Ui.Button("Add a profile…", () => { _dnsGuiding = true; Navigate("network", animate: false); }, "Btn.Accent", Icons.Plus));
            root.Children.Add(Card(d));
            return root;
        }

        // -------------------------------------------------------------- game mode

        private FrameworkElement GamePage()
        {
            var s = Settings.Current;
            var root = PageRoot("Game mode", "Suppress popups while gaming",
                "On by default. Toasts are held back while a listed game runs. An outage still going when you stop playing shows then. Quick commands still run.");
            var a = new StackPanel();
            a.Children.Add(Switch("Suppress while gaming", "Holds toasts and dialogs back while a listed game runs and shows them afterwards. " + (App.Games.IsGaming ? "Active now: " + App.Games.ActiveGame + ". " : "Standing by. ") + "On by default.", s.GameModeEnabled, v => s.GameModeEnabled = v, "B.Violet"));
            a.Children.Add(Switch("Any fullscreen app counts", "Treats any fullscreen window (exclusive fullscreen games, fullscreen video, presentations) like a game, even if it is not on the list. On by default.", s.GameModeFullscreen, v => s.GameModeFullscreen = v, "B.Violet"));
            a.Children.Add(Switch("Say when a game starts", "Shows a short notice when a game starts (for example \"Roblox detected\") and when it closes, so you know game mode is holding toasts back. The notice never takes focus from the game. On by default.", s.GameDetectedNotice, v => s.GameDetectedNotice = v, "B.Violet"));
            root.Children.Add(Card(a, "#FF3A2F5A"));

            var g = new StackPanel();
            g.Children.Add(CardTitle("Watched games", "Process names without .exe. Use process:Title to also match the window title (Minecraft Java runs as javaw)."));
            _gameBulk.Begin();
            _gameBulk.Prune(s.GameProcesses);
            if (s.GameProcesses.Count > 0)
                g.Children.Add(_gameBulk.Bar(new[]
                {
                    new BulkAction<string>
                    {
                        Label = "Remove selected", Hint = "Stop watching the chosen games. Restore defaults brings the built-in list back.",
                        Run = items =>
                        {
                            var chosen = items.ToList();
                            s.GameProcesses.RemoveAll(x => chosen.Contains(x, StringComparer.OrdinalIgnoreCase));
                            Settings.Save();
                            _gameBulk.SelectNone();
                            App.Toasts?.ShowNotice("Games removed", $"{chosen.Count} {(chosen.Count == 1 ? "game" : "games")} no longer watched.", App.Toasts.Mint, 3.5, icon: Icons.Game);
                            Navigate("game", animate: false);
                        }
                    },
                }));
            var wrap = new WrapPanel();
            foreach (var p in s.GameProcesses.ToList())
            {
                var proc = p;
                if (_gameBulk.Selecting)
                {
                    var line = new TextBlock { Text = proc, Foreground = Ui.Res("B.Text"), FontSize = 12, FontFamily = Ui.Font("F.Mono"), Margin = new Thickness(0, 5, 0, 5) }; Core.Language.SetLiteral(line, true);
                    SearchScope.SetItem(line, "watched game process");
                    g.Children.Add(_gameBulk.Wrap(proc, line, proc));
                    continue;
                }
                var chip = new Border { Height = 32, CornerRadius = new CornerRadius(16), Background = Ui.Res("B.VioletWash"), BorderBrush = Ui.Res("B.Line"), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 8, 8), Padding = new Thickness(12, 0, 4, 0) };
                var sp = new StackPanel { Orientation = Orientation.Horizontal };
                sp.Children.Add(LiteralText(new TextBlock { Text = proc, Foreground = Ui.Res("B.Violet"), FontSize = 12, FontFamily = Ui.Font("F.Mono"), VerticalAlignment = VerticalAlignment.Center }));
                var x = new Button { Style = Ui.Style("Btn.Row"), Width = 24, Height = 24, Padding = new Thickness(0), Margin = new Thickness(6, 0, 0, 0), Content = Ui.Icon(Icons.Close, Ui.Res("B.Violet"), 9, 2.5), ToolTip = "Remove" };
                x.Click += (o, e) => { s.GameProcesses.Remove(proc); Settings.Save(); Navigate("game", animate: false); };
                sp.Children.Add(x);
                chip.Child = sp;
                SearchScope.SetItem(chip, "watched game process");
                wrap.Children.Add(chip);
            }
            g.Children.Add(wrap);
            var add = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            var box = Input("", 260, "e.g. Valheim or javaw:Minecraft");
            add.Children.Add(box);
            add.Children.Add(Ui.Button("Add game", () =>
            {
                var v = box.Text.Trim();
                if (v.Length == 0) return;
                if (!s.GameProcesses.Contains(v, StringComparer.OrdinalIgnoreCase)) s.GameProcesses.Add(v);
                Settings.Save();
                Navigate("game", animate: false);
            }, "Btn.Ghost", Icons.Plus));
            add.Children.Add(Ui.Button("Restore defaults", () => { s.GameProcesses = new List<string>(Settings.GameDefaults); Settings.Save(); Navigate("game", animate: false); }));
            g.Children.Add(add);
            root.Children.Add(Card(g));
            return root;
        }

        // -------------------------------------------------------------- conversion

        private FrameworkElement ConversionPage()
        {
            var s = Settings.Current;
            var root = PageRoot("Files and media", "Convert", "Copy a file path, add :format on the end, and the converted file appears next to it with the same name.");
            var section = AddSectionTabs(root, "files.convert", ("try", "Try a command"), ("formats", "Formats"));
            if (section == "formats") { root.Children.Add(FormatListCard()); return root; }
            root.Children.Add(Playground());
            var ff = Converter.FindFfmpeg();
            var a = new StackPanel();
            a.Children.Add(CardTitle(ff == null ? "FFmpeg was not found" : "FFmpeg", ff == null ? "Video and audio conversion needs it. Nothing was converted or changed. Install it with winget, or point to an ffmpeg.exe you already have." : ff));
            var row = new WrapPanel();
            if (ff == null)
                row.Children.Add(Ui.Button("Install with winget", () => App.Toasts.ShowTask("Installing FFmpeg", "winget · Gyan.FFmpeg", async () =>
                {
                    var (p, r) = await Converter.InstallFfmpegDetailedAsync();
                    Dispatcher.Invoke(() =>
                    {
                        Navigate("conversion", animate: false);
                        var o = new InstallOutcome { Ok = p != null, What = "FFmpeg", Where = p ?? "winget", Command = "winget " + Converter.FfmpegInstallArgs, ExitCode = r.ExitCode, Took = r.Took, Source = "Conversion", OutputTail = p != null ? "" : ActionProvider.Tail(r.Output ?? "", 8) };
                        if (p == null) o.Recovery.Add(("Open Conversion", () => { InstallStage.Current?.Close(); Navigate("conversion", animate: false); }));
                        InstallStage.Show(o);
                    });
                    return (p != null, p != null ? "FFmpeg installed" : "Install did not finish", p ?? "Try winget install Gyan.FFmpeg in a terminal.");
                }), "Btn.Accent", Icons.Bolt));
            row.Children.Add(Ui.Button("Pick ffmpeg.exe", () =>
            {
                var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "ffmpeg.exe|ffmpeg.exe", Title = "Find ffmpeg.exe" };
                if (dlg.ShowDialog(this) == true && QuickKeys.Get(QuickKeys.Ffmpeg).Write(dlg.FileName) == null) Navigate("conversion", animate: false);
            }));
            a.Children.Add(row);
            root.Children.Add(Card(a, ff == null ? "#FF4A2525" : null));
            return root;
        }

        // -------------------------------------------------------------- service

        private FrameworkElement ServicePage()
        {
            var s = Settings.Current;
            var root = PageRoot("Service", "Background service", "Runs at sign-in under a small supervisor that restarts it if it ever crashes.");
            var a = new StackPanel();
            a.Children.Add(Switch("Start with Windows", "Starts the background service at sign-in so the watchers run without opening the app. On by default.", s.StartWithWindows, v => { s.StartWithWindows = v; Settings.Save(); ServiceHost.ApplyAutostart(); }));
            var adm = new CheckBox { Style = Ui.Style("Switch"), IsChecked = s.RunElevated, Tag = Ui.Res("B.Amber"), Margin = new Thickness(0, 4, 0, 10) };
            var admText = new StackPanel();
            admText.Children.Add(new TextBlock { Text = "Administrator rights", Foreground = Ui.Res("B.Text"), FontSize = 14, FontFamily = Ui.Font("F.Body") });
            admText.Children.Add(new TextBlock { Text = "Off by default. Turning it on asks once, then the service starts elevated at every sign-in until you turn it off here. Lets DNS switching and release and renew run without prompts.", Style = Ui.Style("T.Body"), FontSize = 12, Foreground = Ui.Res("B.TextMute"), Margin = new Thickness(0, 2, 0, 0) });
            adm.Content = admText;
            RoutedEventHandler flip = null;
            flip = async (o, e) =>
            {
                bool want = adm.IsChecked == true;
                var ok = await System.Threading.Tasks.Task.Run(() => ServiceHost.RequestElevation(want));
                if (!ok)
                {
                    adm.Checked -= flip; adm.Unchecked -= flip;
                    adm.IsChecked = !want;
                    adm.Checked += flip; adm.Unchecked += flip;
                    App.Toasts.ShowNotice("Administrator rights unchanged", "The prompt was declined or failed.", App.Toasts.Amber, 4, icon: Icons.Shield);
                    return;
                }
                Settings.Load();
                ServiceHost.RelaunchForElevationChange();
                App.Current.Quit(ServiceHost.ExitQuit);
            };
            adm.Checked += flip; adm.Unchecked += flip;
            a.Children.Add(adm);
            a.Children.Add(Ui.Mono($"running {(ServiceHost.IsElevated ? "elevated" : "as a standard user")} from {ServiceHost.ServiceExe}", Ui.Res("B.TextMute"), 11));
            root.Children.Add(Card(a));

            root.Children.Add(Card(CommandLineCard()));

            var b = new WrapPanel();
            b.Children.Add(Ui.Button("Restart service", () => App.Current.Quit(ServiceHost.ExitRestart), "Btn.Ghost", Icons.Restart));
            b.Children.Add(Ui.Button("Open log folder", () => ActionProvider.Shell(Log.Folder), "Btn.Ghost", Icons.Lines));
            b.Children.Add(Ui.Button("Open settings file", () => ActionProvider.Reveal(Path.Combine(Settings.DataDir, "settings.json")), "Btn.Ghost", Icons.File));
            b.Children.Add(Ui.Button("Quit until next sign-in", () => App.Current.Quit(ServiceHost.ExitQuit), "Btn.Ghost", Icons.Power));
            root.Children.Add(Card(b));

            var pw = new StackPanel();
            if (Modes.Blocks(ModeFeature.PersonalVocabulary))
            {
                pw.Children.Add(CardTitle("Personal wording"));
                pw.Children.Add(new TextBlock { Text = Modes.SchoolName + " is on. Personal wording is left out until it is off.", Style = Ui.Style("T.Body"), Foreground = Ui.Res("B.TextMute"), TextWrapping = TextWrapping.Wrap });
                root.Children.Add(Card(pw));
            }
            else
            {
            pw.Children.Add(CardTitle("Personal wording", "Optional. A local JSON file that swaps ordinary phrases in on-screen text for your own words. Drop it on any window, or choose it here. It never leaves this computer; paths, commands and code are never changed."));
            pw.Children.Add(new TextBlock
            {
                Text = PersonalWording.Active ? $"Loaded: {PersonalWording.Count} phrases" : "No file loaded. The app shows its original wording.",
                Style = Ui.Style("T.Body"), Foreground = Ui.Res(PersonalWording.Active ? "B.Mint" : "B.TextMute"), Margin = new Thickness(0, 0, 0, 10)
            });
            var pwRow = new WrapPanel();
            pwRow.Children.Add(Ui.Button(PersonalWording.Active ? "Replace file…" : "Choose file…", () => { WordingLayer.PickAndApply(this); Navigate("service", animate: false); }, "Btn.Accent", Icons.Text));
            if (PersonalWording.Active)
                pwRow.Children.Add(Ui.Button("Clear and restore original wording", () => { PersonalWording.Clear(); Navigate("service", animate: false); }, "Btn.Ghost", Icons.Restart));
            pw.Children.Add(pwRow);
            pw.Children.Add(Switch("Apply a copied wording file", "Copy the path of a valid wording file (or the file itself in Explorer) and it is applied at once, like a drop. Other JSON files are left alone. Default: on.",
                Settings.Current.ApplyCopiedWordingFile, v => { Settings.Current.ApplyCopiedWordingFile = v; Settings.Save(); }));
            pw.Children.Add(Ui.Mono("Format: {schemaVersion: 1, entries: {ordinary phrase: your words}} · up to 256 KiB", Ui.Res("B.TextMute"), 11));
            root.Children.Add(Card(pw));
            }

            var u = new StackPanel();
            u.Children.Add(CardTitle("Uninstall", "Stops the service, removes it from start-up and deletes the program."));
            u.Children.Add(Ui.Button("Uninstall service…", () =>
            {
                var dlg = new ConfirmWindow("Uninstall Monitoring Tools?",
                    "This stops the background service, removes it from start-up and deletes the program.",
                    "Uninstall", "Also remove settings, logs and scripts", danger: true);
                dlg.Confirmed += removeData =>
                {
                    ServiceHost.Uninstall(removeData);
                    App.Current.Quit(ServiceHost.ExitQuit);
                };
                dlg.Show();
            }, "Btn.Danger", Icons.Trash));
            root.Children.Add(Card(u, "#FF4A2525"));
            return root;
        }

        // -------------------------------------------------------------- teleport

        /// <summary>Scrolls to the control labelled <paramref name="label"/> on the current page and flashes it.</summary>
        public void Teleport(string label)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                var target = Find(Page, label);
                if (target == null) return;
                FrameworkElement host = target;
                for (var p = VisualTreeHelper.GetParent(target) as FrameworkElement; p != null && p != Page; p = VisualTreeHelper.GetParent(p) as FrameworkElement)
                    if (p is Border b && b.CornerRadius.TopLeft >= 12) { host = b; break; }
                host.BringIntoView();
                (target as FrameworkElement)?.Focus();
                var ring = host as Border;
                if (ring != null)
                {
                    var old = ring.BorderBrush;
                    var flash = new SolidColorBrush(Ui.C("C.Mint"));
                    ring.BorderBrush = flash;
                    var fade = new ColorAnimation(Ui.C("C.Line"), TimeSpan.FromMilliseconds(1600)) { BeginTime = TimeSpan.FromMilliseconds(600) };
                    fade.Completed += (s, e) => ring.BorderBrush = old;
                    flash.BeginAnimation(SolidColorBrush.ColorProperty, fade);
                }
                Ui.Rise(target, 0, 6, 300);
            }), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        private static FrameworkElement Find(DependencyObject root, string label)
        {
            int n = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < n; i++)
            {
                var c = VisualTreeHelper.GetChild(root, i);
                if (c is TextBlock t && string.Equals(t.Text, label, StringComparison.OrdinalIgnoreCase)) return t;
                if (c is Button b && b.Content is string bs && bs.StartsWith(label, StringComparison.OrdinalIgnoreCase)) return b;
                var deeper = Find(c, label);
                if (deeper != null) return deeper;
            }
            return null;
        }

        // -------------------------------------------------------------- live data cards

        private static FrameworkElement Wrap(FrameworkElement card)
        {
            card.Margin = new Thickness(0, 0, 14, 14);
            return card;
        }

        /// <summary>The live chart lives with the window and moves into each rebuilt overview, so its motion and scrub carry on.</summary>
        private LiveChart _liveChart;

        private FrameworkElement LiveCard()
        {
            var net = App.Net;
            List<(DateTime At, long Gateway, long Dns, bool Online)> samples;
            lock (net.Samples) samples = net.Samples.ToList();
            var up = DateTime.Now - net.StartedAt;
            var gws = samples.Where(x => x.Gateway >= 0).Select(x => x.Gateway).ToList();
            var dnss = samples.Where(x => x.Dns >= 0).Select(x => x.Dns).ToList();

            if (_liveChart == null) _liveChart = new LiveChart();
            switch (_liveChart.Parent)
            {
                case System.Windows.Controls.Decorator d: d.Child = null; break;
                case Panel p: p.Children.Remove(_liveChart); break;
            }
            _liveChart.Update(samples.Select(x => new LiveChart.Sample(x.At, x.Gateway, x.Dns, x.Online)));

            var sp = new StackPanel();
            var head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition());
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.Children.Add(CardTitle("Response times", "Every probe of the last few minutes. A gap or a shaded stretch is where a check failed."));
            var side = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12, 0, 0, 0) };
            double stale = _liveChart.StaleSeconds;
            var chip = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(10, 4, 12, 5), Margin = new Thickness(0, 0, 8, 6), VerticalAlignment = VerticalAlignment.Center };
            var chipRow = new StackPanel { Orientation = Orientation.Horizontal };
            var chipDot = new Border { Width = 8, Height = 8, CornerRadius = new CornerRadius(4), Margin = new Thickness(0, 0, 7, 0), VerticalAlignment = VerticalAlignment.Center };
            var chipText = new TextBlock { FontSize = 12.5, FontFamily = Ui.Font("F.Body"), VerticalAlignment = VerticalAlignment.Center };
            chipRow.Children.Add(chipDot); chipRow.Children.Add(chipText);
            chip.Child = chipRow;
            AutomationProperties.SetLiveSetting(chipText, System.Windows.Automation.AutomationLiveSetting.Polite);
            void Chip()
            {
                string bg, fg, text;
                if (samples.Count < 2) { bg = "B.Raised"; fg = "B.TextSoft"; text = "Waiting"; }
                else if (_liveChart.Paused) { bg = "B.Raised"; fg = "B.TextSoft"; text = "Paused"; }
                else if (stale > 0) { bg = "B.AmberWash"; fg = "B.Amber"; text = $"No new probe for {stale:0} s"; }
                else { bg = "B.SecondaryContainer"; fg = "B.OnSecondaryContainer"; text = "Live"; }
                chip.SetResourceReference(Border.BackgroundProperty, bg);
                chipText.SetResourceReference(TextBlock.ForegroundProperty, fg);
                chipDot.SetResourceReference(Border.BackgroundProperty, fg);
                chipText.Text = text;
                Core.Language.Refresh(chipText);
            }
            Chip();
            side.Children.Add(chip);
            var pause = Ui.Button(_liveChart.Paused ? "Resume" : "Pause", null, "Btn.Ghost", _liveChart.Paused ? Icons.Play : Icons.Pause);
            pause.Click += (s, e) =>
            {
                _liveChart.SetPaused(!_liveChart.Paused);
                if (!_liveChart.Paused) { lock (net.Samples) _liveChart.Update(net.Samples.Select(x => new LiveChart.Sample(x.At, x.Gateway, x.Dns, x.Online)).ToList()); }
                Navigate(_current, animate: false);
            };
            pause.Margin = new Thickness(0, 0, 0, 6);
            side.Children.Add(pause);
            Grid.SetColumn(side, 1);
            head.Children.Add(side);
            Ui.BesideOrBelow(head, side, 1, 0);
            sp.Children.Add(head);

            var legend = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            legend.Children.Add(Dot(Ui.Res("B.Mint"))); legend.Children.Add(new TextBlock { Text = "DNS", Style = Ui.Style("T.Body"), FontSize = 12.5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) });
            legend.Children.Add(Dot(Ui.Res("B.OnTertiaryContainer"))); legend.Children.Add(new TextBlock { Text = "Gateway", Style = Ui.Style("T.Body"), FontSize = 12.5, VerticalAlignment = VerticalAlignment.Center });
            sp.Children.Add(legend);
            sp.Children.Add(_liveChart);
            var words = new TextBlock { Text = _liveChart.Summary, Style = Ui.Style("T.Body"), FontSize = 12, Foreground = Ui.Res("B.TextMute"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 4) };
            sp.Children.Add(words);

            // statistics describe what the chart shows, so they start folded, with their figures in the header
            var stats = new CardGrid { Columns = 5, MinColumnWidth = 110, Margin = new Thickness(0, 4, 0, 4) };
            string upText = up.TotalHours >= 1 ? $"{(int)up.TotalHours} h {up.Minutes} m" : $"{up.Minutes} m {up.Seconds:00} s";
            string probes = net.ProbeCount > 0 ? net.ProbeCount.ToString("N0") : samples.Count.ToString("N0");
            stats.Children.Add(Stat("Uptime", upText));
            stats.Children.Add(Stat("Probes", probes));
            stats.Children.Add(Stat("Copies today", App.History.Today.ToString("N0")));
            stats.Children.Add(Stat("Gateway average", gws.Count > 0 ? $"{gws.Average():0} ms" : "–"));
            stats.Children.Add(Stat("DNS average", dnss.Count > 0 ? $"{dnss.Average():0} ms" : "–"));
            var fold = new Collapsible("overview.stats", "Statistics", stats, startOpen: false);
            fold.SetSummary($"Up {upText}, {probes} probes" + (dnss.Count > 0 ? $", DNS average {dnss.Average():0} ms" : ""));
            sp.Children.Add(fold);
            return Card(sp);
        }

        private static FrameworkElement Dot(Brush b) => new Border { Width = 8, Height = 8, CornerRadius = new CornerRadius(4), Background = b, Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };

        private static FrameworkElement Stat(string label, string value)
        {
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = label, Style = Ui.Style("T.Body"), FontSize = 12, Foreground = Ui.Res("B.TextMute") });
            sp.Children.Add(LookParts.Readout(new TextBlock { Text = value, Style = Ui.Style("T.Title"), FontSize = 18, Margin = new Thickness(0, 4, 8, 0) }));
            return sp;
        }

        private static FrameworkElement OutagesCard(int n)
        {
            var sp = new StackPanel();
            var list = Activity.RecentOutages(n);
            sp.Children.Add(CardTitle("Outages", list.Count == 0 ? "None since the service started. Nice and quiet." : null));
            foreach (var o in list)
            {
                var g = new Grid { Margin = new Thickness(0, 0, 0, 10) };
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition());
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.Children.Add(new Border { Width = 8, Height = 8, CornerRadius = new CornerRadius(4), Margin = new Thickness(0, 6, 12, 0), VerticalAlignment = VerticalAlignment.Top, Background = Ui.Res(o.End == null ? "B.Amber" : "B.TextMute") });
                var mid = new StackPanel();
                mid.Children.Add(new TextBlock { Text = o.Cause ?? "Connection lost", Foreground = Ui.Res("B.Text"), FontSize = 12, FontFamily = Ui.Font("F.Body"), TextTrimming = TextTrimming.CharacterEllipsis });
                mid.Children.Add(Ui.Mono($"{o.Start:ddd HH:mm}{(o.End == null ? " · ongoing" : "")}", Ui.Res("B.TextMute"), 11));
                Grid.SetColumn(mid, 1); g.Children.Add(mid);
                var len = Ui.Mono(o.Length.TotalHours >= 1 ? $"{(int)o.Length.TotalHours} h {o.Length.Minutes} m" : $"{(int)o.Length.TotalMinutes} m {o.Length.Seconds:00} s", Ui.Res(o.End == null ? "B.Amber" : "B.TextSoft"));
                Grid.SetColumn(len, 2); g.Children.Add(len);
                sp.Children.Add(g);
            }
            return Card(sp);
        }

        private static string KindIcon(ActivityKind k) => k switch
        {
            ActivityKind.Convert => Icons.Bolt, ActivityKind.Push => Icons.Git, ActivityKind.Shortcut => Icons.Code,
            ActivityKind.Files => Icons.File, ActivityKind.Network => Icons.Wifi, ActivityKind.Docker => Icons.Box, _ => Icons.Shield
        };

        private static FrameworkElement ActivityRow(ActivityEntry e)
        {
            var g = new Grid { Margin = new Thickness(0, 0, 0, Appearance.Gap(10)) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var accent = e.Ok ? Ui.Res("B.Mint") : Ui.Res("B.Amber");
            var wash = e.Ok ? Ui.Res("B.MintWash") : Ui.Res("B.AmberWash");
            g.Children.Add(Ui.IconChip(KindIcon(e.Kind), accent, wash, 28, 14));
            var mid = new StackPanel { Margin = new Thickness(12, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center };
            mid.Children.Add(new TextBlock { Text = e.Title, Foreground = Ui.Res("B.Text"), FontSize = 12, FontFamily = Ui.Font("F.Body"), TextTrimming = TextTrimming.CharacterEllipsis });
            if (!string.IsNullOrWhiteSpace(e.Detail)) mid.Children.Add(LiteralText(new TextBlock { Text = e.Detail, Style = Ui.Style("T.Mono"), FontSize = 11, Foreground = Ui.Res("B.TextMute"), TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis }));
            Grid.SetColumn(mid, 1); g.Children.Add(mid);
            var when = Ui.Mono(Ago(e.At), Ui.Res("B.TextMute"), 11);
            when.VerticalAlignment = VerticalAlignment.Center;
            var trailing = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            trailing.Children.Add(when);
            if (e.Reopen != null) trailing.Children.Add(Ui.Button("Open progress", e.Reopen, "Btn.Ghost"));
            Grid.SetColumn(trailing, 2); g.Children.Add(trailing);
            if (e.Kind == ActivityKind.Convert && e.Title.Contains(" → ")) Core.Language.SetLiteral(g, true);   // "file → file" is the person's own file names
            return SearchScope.SetItem(g, $"{e.Title} {e.Detail} {e.Kind} {(e.Ok ? "ok" : "failed")}");
        }

        private static string Ago(DateTime t)
        {
            var d = DateTime.Now - t;
            if (d.TotalSeconds < 60) return "now";
            if (d.TotalMinutes < 60) return $"{(int)d.TotalMinutes} m ago";
            if (d.TotalHours < 24) return $"{(int)d.TotalHours} h ago";
            return t.ToString("MMM d");
        }

        private static FrameworkElement ActivityCard(int n, ActivityKind? kind, string title, BulkSelect<ActivityEntry> bulk = null)
        {
            var sp = new StackPanel();
            var list = Activity.Recent(n, kind);
            sp.Children.Add(CardTitle(title, list.Count == 0 ? "Conversions, pushes, shortcuts, file jobs and outages show up here." : null));
            if (bulk != null && list.Count > 0)
            {
                bulk.Begin();
                bulk.Prune(list);
                // Inside the card, so a page search that hides rows never hides the controls to select them.
                sp.Children.Add(bulk.Bar(new[]
                {
                    new BulkAction<ActivityEntry> { Label = "Copy", Hint = "Copy the chosen entries to the clipboard as plain text, one per line.",
                        Run = items => BulkSelect<ActivityEntry>.CopyText(string.Join(Environment.NewLine, items.Select(ListActions.ActivityLine)), items.Count, items.Count == 1 ? "entry" : "entries") },
                    new BulkAction<ActivityEntry> { Label = "Export as text…", Hint = "Save the chosen entries to a text file.",
                        Run = items => BulkSelect<ActivityEntry>.SaveText("activity.txt", "Text|*.txt", string.Join(Environment.NewLine, items.Select(ListActions.ActivityLine)), items.Count, items.Count == 1 ? "entry" : "entries") },
                }));
            }
            foreach (var e in list) sp.Children.Add(bulk != null ? bulk.Wrap(e, ActivityRow(e), e.Title) : ActivityRow(e));
            return Card(sp);
        }

        private ActivityKind? _activityFilter;

        /// <summary>Opens a folded page search, for Ctrl+F; null when the page has none.</summary>
        private Action _unfoldSearch;

        /// <summary>
        /// The page's search bar with a button that folds it away into a small Search pill, kept folded or open per page.
        /// A folded search with an active query says what it is filtering by, so nothing is hidden silently.
        /// </summary>
        private FrameworkElement FoldableSearch(string id, SearchField search)
        {
            var key = "search:" + id;
            var host = new ContentControl { Focusable = false, IsTabStop = false };
            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition());
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(search);
            var fold = new Button { Style = Ui.Style("Btn.Ghost"), Content = Ui.Icon("M6 15l6-6 6 6", Ui.Res("B.TextSoft"), 16), Width = 40, Height = 40, Padding = new Thickness(0), Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Top };
            fold.ToolTip = "Fold the search bar";
            AutomationProperties.SetName(fold, "Fold the search bar");
            AutomationProperties.SetItemStatus(fold, "expanded");
            Grid.SetColumn(fold, 1);
            row.Children.Add(fold);
            var pillText = new TextBlock { Text = "Search", VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
            var pillRow = new StackPanel { Orientation = Orientation.Horizontal };
            pillRow.Children.Add(new ContentControl { Content = Ui.Icon(Icons.Search, Ui.Res("B.TextSoft"), 14), Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center, Focusable = false });
            pillRow.Children.Add(pillText);
            var pill = new Button { Style = Ui.Style("Btn.Chip"), Content = pillRow, HorizontalAlignment = HorizontalAlignment.Left };
            pill.Margin = new Thickness(0, 0, 0, Appearance.Gap(10));
            AutomationProperties.SetItemStatus(pill, "collapsed");
            void Label()
            {
                var q = search.State.IsActive ? search.State.Query : null;
                pillText.Text = q == null ? "Search" : $"Search, filter on: “{q}”";
                AutomationProperties.SetName(pill, q == null ? "Open the search bar" : $"Open the search bar. A filter is on: {q}");
                Core.Language.Refresh(pill);
            }
            void Show(bool open, bool save)
            {
                host.Content = open ? row : pill;
                if (!open) Label();
                if (save)
                {
                    Settings.Current.Folds ??= new Dictionary<string, bool>();
                    Settings.Current.Folds[key] = open;
                    Settings.Save();
                }
            }
            fold.Click += (s, e) => { Show(false, true); pill.Focus(); };
            pill.Click += (s, e) => { Show(true, true); search.Box.Focus(); };
            search.Filter += () => { if (host.Content == pill) Label(); };
            _unfoldSearch = () => { if (host.Content != row) Show(true, true); };
            bool start = !(Settings.Current.Folds != null && Settings.Current.Folds.TryGetValue(key, out var o) && !o);
            Show(start, false);
            return host;
        }

        private FrameworkElement ActivityPage()
        {
            var root = PageRoot("Activity", "What it has been doing", "Kept in memory while the service runs. The log folder keeps the full record.");
            var chips = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
            void Chip(string label, ActivityKind? k)
            {
                var b = Ui.Button(label, () => { _activityFilter = k; Navigate("activity", animate: false); }, "Btn.Chip");
                bool on = _activityFilter == k;
                b.Background = on ? Ui.Res("B.Mint") : Ui.Res("B.Raised");
                b.Foreground = on ? Ui.Res("B.MintInk") : Ui.Res("B.TextSoft");
                b.BorderBrush = on ? Ui.Res("B.Mint") : Ui.Res("B.LineStrong");
                chips.Children.Add(b);
            }
            Chip("All", null);
            Chip("Conversions", ActivityKind.Convert);
            Chip("Pushes", ActivityKind.Push);
            Chip("Shortcuts", ActivityKind.Shortcut);
            Chip("Files", ActivityKind.Files);
            Chip("Network", ActivityKind.Network);
            Chip("Docker", ActivityKind.Docker);
            var filters = new Collapsible("activity.filters", "Filters", chips, startOpen: true);
            if (_activityFilter != null) filters.SetBadge("1 filter on: " + _activityFilter switch { ActivityKind.Convert => "Conversions", ActivityKind.Push => "Pushes", ActivityKind.Shortcut => "Shortcuts", ActivityKind.Files => "Files", ActivityKind.Network => "Network", ActivityKind.Docker => "Docker", _ => _activityFilter.ToString() });
            root.Children.Add(filters);
            root.Children.Add(ActivityCard(100, _activityFilter, _activityFilter == null ? "Everything" : _activityFilter.ToString(), _activityBulk));
            root.Children.Add(OutagesBulkCard());
            root.Children.Add(Ui.Button("Open log folder", () => ActionProvider.Shell(Log.Folder), "Btn.Ghost", Icons.Lines));
            return root;
        }

        // -------------------------------------------------------------- public IP

        private FrameworkElement PublicIpCard()
        {
            var s = Settings.Current;
            var h = App.PublicIp.History;
            var sp = new StackPanel();
            var check = Ui.Button("Check now", async () => { await App.PublicIp.CheckAsync(); Navigate("network", animate: false); }, "Btn.Ghost", Icons.Restart);
            var head = TitleWithAction(CardTitle("Public IP", h.Current == null
                ? (App.PublicIp.LastError != null ? "Not checked yet: " + App.PublicIp.LastError : "Checking shortly…")
                : $"Last checked {h.LastChecked:HH:mm}. Every change pops a dialog and is committed to the history repository."), check);
            sp.Children.Add(head);

            if (h.Current != null)
            {
                var cur = h.Records.FirstOrDefault(r => r.Ip == h.Current);
                var big = new WrapPanel { Margin = new Thickness(0, 0, 0, 14) };
                big.Children.Add(new TextBlock { Text = h.Current, FontFamily = Ui.Font("F.Mono"), FontSize = 24, FontWeight = FontWeights.SemiBold, Foreground = Ui.Res("B.Violet"), Margin = new Thickness(0, 0, 14, 0) });
                if (cur != null) big.Children.Add(new TextBlock { Text = string.Join(" · ", new[] { cur.Org, cur.Place }.Where(x => !string.IsNullOrWhiteSpace(x))), Style = Ui.Style("T.Body"), VerticalAlignment = VerticalAlignment.Center });
                sp.Children.Add(big);

                // history table: IP, first seen, last seen, times, network
                var g = new Grid();
                foreach (var w in new[] { 1.3, 1.2, 1.2, 0.5, 2.0 }) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w, GridUnitType.Star) });
                void Cell(string text, int row, int col, Brush fg, bool mono = true)
                {
                    var t = new TextBlock { Text = text, Foreground = fg, FontSize = 12, FontFamily = Ui.Font(mono ? "F.Mono" : "F.Body"), Margin = new Thickness(0, 0, 10, 8), TextTrimming = TextTrimming.CharacterEllipsis };
                    Grid.SetRow(t, row); Grid.SetColumn(t, col); g.Children.Add(t);
                }
                g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                int c = 0;
                foreach (var label in new[] { "IP", "First seen", "Last seen", "Times", "Network" }) Cell(label, 0, c++, Ui.Res("B.TextMute"), false);
                int r0 = 1;
                foreach (var rec in h.Records.Take(12))
                {
                    g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                    var now = rec.Ip == h.Current;
                    Cell(rec.Ip, r0, 0, Ui.Res(now ? "B.Violet" : "B.Text"));
                    Cell(rec.FirstSeen.ToString("MMM d HH:mm"), r0, 1, Ui.Res("B.TextSoft"));
                    Cell(now ? "now" : rec.LastSeen.ToString("MMM d HH:mm"), r0, 2, Ui.Res(now ? "B.Mint" : "B.TextSoft"));
                    Cell(rec.Times.ToString(), r0, 3, Ui.Res("B.TextSoft"));
                    Cell(rec.Org ?? "", r0, 4, Ui.Res("B.TextMute"), false);
                    r0++;
                }
                sp.Children.Add(new Border { Background = Ui.Res("B.Sunken"), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 12, 14, 4), BorderBrush = Ui.Res("B.Line"), BorderThickness = new Thickness(1), Child = g, Margin = new Thickness(0, 0, 0, 14) });
            }

            sp.Children.Add(Switch("Watch the public IP", "Looks up your public IP address every few minutes and right after the network changes, and records every change. On by default.", s.PublicIpEnabled, v => s.PublicIpEnabled = v, "B.Violet"));
            sp.Children.Add(Number("Check every", "How often the public IP address is looked up. Default: 5 min.", s.PublicIpIntervalMinutes, 1, 1440, 1, v => s.PublicIpIntervalMinutes = (int)v, "min"));

            sp.Children.Add(Ui.Mono("History repository", Ui.Res("B.TextMute"), 11));
            var repo = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            repo.Children.Add(Ui.Mono(Net.PublicIpMonitor.RepoDir, Ui.Res("B.TextSoft")));
            sp.Children.Add(repo);
            var remoteRow = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            var remote = Input(s.IpHistoryRemote, 380, "Optional git remote URL, for example https://github.com/you/ip-history.git");
            remoteRow.Children.Add(remote);
            var status = Ui.Mono("", Ui.Res("B.TextMute"), 11);
            remoteRow.Children.Add(Ui.Button("Save remote", () => { s.IpHistoryRemote = remote.Text.Trim(); Settings.Save(); status.Text = "Saved. The next change pushes there."; }, "Btn.Ghost"));
            remoteRow.Children.Add(Ui.Button("Push now", async () =>
            {
                status.Text = "Pushing…";
                var (code, all) = await Net.PublicIpMonitor.PushNowAsync();
                status.Text = code == 0 ? "Pushed." : "Push failed: " + ActionProvider.Tail(all, 1);
            }, "Btn.Ghost", Icons.Git));
            remoteRow.Children.Add(Ui.Button("Open folder", () => ActionProvider.Shell(Net.PublicIpMonitor.RepoDir), "Btn.Ghost", Icons.Folder));
            sp.Children.Add(remoteRow);
            sp.Children.Add(status);
            return Card(sp, "#FF3A2F5A");
        }

        // -------------------------------------------------------------- command playground

        private string _playText = @"D:\Footage\clip.mov:mp4";

        private FrameworkElement Playground()
        {
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("Try a command", "Type what you would copy. It shows what will happen before anything runs."));
            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition());
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var box = Input(_playText);
            box.FontSize = 12; box.Height = 40;
            row.Children.Add(box);
            var run = Ui.Button("Run it", null, "Btn.Accent", Icons.Play);
            run.Height = 40; run.Margin = new Thickness(0, 0, 0, 8);
            Grid.SetColumn(run, 1);
            row.Children.Add(run);
            sp.Children.Add(row);
            var explain = new TextBlock { Style = Ui.Style("T.Body"), Margin = new Thickness(0, 4, 0, 0) };
            sp.Children.Add(explain);

            void Explain()
            {
                _playText = box.Text;
                var t = box.Text.Trim();
                var c = ClipItem.TryCommand(t);
                run.IsEnabled = c != null;
                explain.Foreground = Ui.Res(c != null ? "B.Mint" : "B.TextMute");
                if (c == null)
                {
                    explain.Text = t.LastIndexOf(':') > 2
                        ? "Not runnable yet: the path before the colon does not exist, or the word after it is not a format, :push or one of your shortcuts."
                        : "Format: a path, a colon, then a format such as mp4, gif, mp3 or webp. Also :push and your own :shortcuts.";
                    return;
                }
                switch (c.Kind)
                {
                    case CommandKind.Convert when Directory.Exists(c.SourcePath):
                        var n = Converter.CompatibleIn(c.SourcePath, c.Format).Count;
                        explain.Text = $"Converts {n} file{(n == 1 ? "" : "s")} in {Path.GetFileName(c.SourcePath.TrimEnd('\\'))} to {Formats.Find(c.Format).Label}, saved next to the originals.";
                        break;
                    case CommandKind.Convert:
                        explain.Text = $"Converts to {Formats.Find(c.Format).Label} → {Converter.OutputPathFor(c.SourcePath, Formats.Find(c.Format))}";
                        break;
                    case CommandKind.Push:
                        var repo = GitPush.FindRepoRoot(c.SourcePath);
                        explain.Text = repo == null ? "Not inside a git repository." :
                            $"Stages everything in {Path.GetFileName(repo)}, commits as \"{GitPush.Expand(Settings.Current.CommitTemplate.Length > 0 ? Settings.Current.CommitTemplate : GitPush.SuggestedTemplate, repo, "current branch", 0)}\" and pushes.";
                        break;
                    case CommandKind.Custom:
                        var sc = Shortcuts.Find(c.Format);
                        explain.Text = $"Runs :{sc.Name} ({sc.Shell}) with \"{c.SourcePath}\" as its input.";
                        break;
                }
            }
            box.TextChanged += (s, e) => Explain();
            run.Click += (s, e) => { var c = ClipItem.TryCommand(box.Text.Trim()); if (c != null) App.RunCommand(c); };
            Explain();
            return Card(sp, "#FF2B4A3F");
        }

        // -------------------------------------------------------------- about and updates

        private string _updateText;

        private FrameworkElement AboutPage()
        {
            var version = typeof(App).Assembly.GetName().Version?.ToString(3) ?? "1.0.0";
            var root = PageRoot("About", "Monitoring Tools " + version, "Clipboard toasts, internet watch and quick commands for Windows.");
            var a = new StackPanel();
            a.Children.Add(CardTitle("Updates", _updateText ?? AutoUpdater.Status));
            if (ComingSoonBlock() is FrameworkElement coming) a.Children.Add(coming);
            StartComingSoonWatch();
            a.Children.Add(Switch("Install updates by themselves", "Downloads each new release in the background, checks it against the checksum GitHub publishes, and installs it at a quiet moment: not during a conversion, a game, or a Minecraft server started here. The service is back in a few seconds; nothing to download or restart. On by default.", Settings.Current.AutoUpdate, v => { Settings.Current.AutoUpdate = v; Settings.Save(); }));
            var row = new WrapPanel();
            row.Children.Add(Ui.Button("Check now", async () => await RunUpdateCheck(version), "Btn.Accent", Icons.Restart));
            row.Children.Add(Ui.Button("Release notes", () => Markdown.Open("https://github.com/Ding-Ding-Projects/Monitoring-tools/releases"), "Btn.Ghost", Icons.Globe));
            row.Children.Add(Ui.Button("Project page", () => Markdown.Open("https://ding-ding-projects.github.io/Monitoring-tools/"), "Btn.Ghost", Icons.Link));
            a.Children.Add(row);
            root.Children.Add(Card(a));

            var p = new StackPanel();
            p.Children.Add(CardTitle("Where things live"));
            void Line(string k, string v, Action open)
            {
                var g = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
                g.ColumnDefinitions.Add(new ColumnDefinition());
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.Children.Add(new TextBlock { Text = k, Foreground = Ui.Res("B.TextMute"), FontSize = 12, FontFamily = Ui.Font("F.Body"), VerticalAlignment = VerticalAlignment.Center });
                var t = Ui.Mono(v, Ui.Res("B.TextSoft")); t.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(t, 1); g.Children.Add(t);
                var b = Ui.Button("Open", open); b.Margin = new Thickness(8, 0, 0, 0);
                Grid.SetColumn(b, 2); g.Children.Add(b);
                p.Children.Add(g);
            }
            Line("Program", ServiceHost.ServiceExe, () => ActionProvider.Reveal(ServiceHost.ServiceExe));
            Line("Settings", Path.Combine(Settings.DataDir, "settings.json"), () => ActionProvider.Reveal(Path.Combine(Settings.DataDir, "settings.json")));
            Line("Scripts", Shortcuts.Folder, () => ActionProvider.Shell(Shortcuts.Folder));
            Line("Logs", Log.Folder, () => ActionProvider.Shell(Log.Folder));
            Line("Saved media", Settings.Current.ResolvedMediaFolder, () => ActionProvider.Shell(Settings.Current.ResolvedMediaFolder));
            root.Children.Add(Card(p));

            var priv = new StackPanel();
            priv.Children.Add(CardTitle("Privacy", "Clipboard history stays in memory and is gone when the service stops. Copies that password managers mark private are skipped. The only network calls are the connectivity probes, this update check and, while About is open, reading the public record of a build in progress."));
            root.Children.Add(Card(priv));
            return root;
        }

        private async System.Threading.Tasks.Task RunUpdateCheck(string version)
        {
            _updateText = "Checking…";
            Navigate("about", animate: false);
            _updateText = SimulatedLatestTagForTest != null ? await CheckUpdates(version) : await CheckAndInstall();
            Navigate("about", animate: false);
        }

        /// <summary>The real path: download, verify and install now when nothing would be interrupted.</summary>
        private static async System.Threading.Tasks.Task<string> CheckAndInstall()
        {
            await AutoUpdater.CheckAsync(installWhenQuiet: true);
            var st = AutoUpdater.State;
            if ((st == AutoUpdater.Phase.Waiting || st == AutoUpdater.Phase.Installing) && AutoUpdater.ReadyVersion != null)
                return Core.Language.Headline("update.available", AutoUpdater.ReadyVersion.ToString(3)) + "\n" + AutoUpdater.Status;
            return AutoUpdater.Status;
        }

        /// <summary>Test hook for the self-test: the same work the Check for updates button does.</summary>
        internal System.Threading.Tasks.Task CheckUpdatesForTest() => RunUpdateCheck(typeof(App).Assembly.GetName().Version?.ToString(3) ?? "1.0.0");

        /// <summary>Test hook for the self-test: when set, the update check reads this tag instead of asking GitHub. Never set by the app itself.</summary>
        internal static string SimulatedLatestTagForTest;

        private static async System.Threading.Tasks.Task<string> CheckUpdates(string current)
        {
            try
            {
                if (SimulatedLatestTagForTest != null && Version.TryParse(SimulatedLatestTagForTest, out var fake) && Version.TryParse(current, out var here))
                    return fake > here ? Core.Language.Headline("update.available", fake.ToString()) + "\n" + $"You have {here}. It installs by itself in the background." : $"You are up to date ({here}).";
                using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(8) };
                http.DefaultRequestHeaders.UserAgent.ParseAdd("MonitoringTools/" + current);
                var json = await http.GetStringAsync("https://api.github.com/repos/Ding-Ding-Projects/Monitoring-tools/releases/latest");
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                var tag = doc.RootElement.GetProperty("tag_name").GetString()?.TrimStart('v') ?? "";
                if (Version.TryParse(tag, out var latest) && Version.TryParse(current, out var mine))
                    return latest > mine ? Core.Language.Headline("update.available", latest.ToString()) + "\n" + $"You have {mine}. It installs by itself in the background." : $"You are up to date ({mine}).";
                return "Could not read the latest version.";
            }
            catch (Exception ex) { return "Update check failed: " + ex.Message; }
        }

        // -------------------------------------------------------------- chrome

        private void OnMin(object s, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void OnMax(object s, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void OnClose(object s, RoutedEventArgs e) => Close();
    }
}
