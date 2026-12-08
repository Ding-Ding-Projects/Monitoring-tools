using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MonitoringTools.Clip;
using MonitoringTools.Core;
using MonitoringTools.Core.Health;
using MonitoringTools.Minecraft;
using MonitoringTools.UI.Search;

namespace MonitoringTools.UI
{
    /// <summary>One thing on Home that needs attention, with the action that fixes it.</summary>
    internal sealed record HomeProblem(string Key, string Title, string Sub, bool Danger, string ActionLabel, string TargetSubKey);

    /// <summary>What Home reads from the app. Built from live data in normal use and from fixed values in the self-test.</summary>
    internal sealed class HomeFacts
    {
        public bool Online = true;
        public string OfflineHeadline;
        public string StatusLine = "";
        public List<DriveReport> Drives = new List<DriveReport>();
        public bool OllamaLost;

        public static HomeFacts Read()
        {
            var net = App.Net?.Current;
            var f = new HomeFacts { Online = net == null || net.Online, OfflineHeadline = net?.Headline, OllamaLost = ControlCentreWindow.OllamaWentAway };
            try { f.StatusLine = App.Tray?.State().status ?? ""; } catch { }
            if (App.Health != null) f.Drives = App.Health.Drives.ToList();
            return f;
        }
    }

    public partial class ControlCentreWindow
    {
        // -------------------------------------------------------------- Ollama watch, so Home can say it stopped answering

        private static DateTime _ollamaAt = DateTime.MinValue;
        private static bool _ollamaUp, _ollamaEverUp, _ollamaProbing;
        private static int _ollamaModels = -1;
        internal static bool OllamaWentAway => _ollamaEverUp && !_ollamaUp;

        private void KickOllamaProbe()
        {
            if (_ollamaProbing || DateTime.UtcNow - _ollamaAt < TimeSpan.FromSeconds(30)) return;
            _ollamaProbing = true;
            _ = Task.Run(async () =>
            {
                bool up = false; int models = -1;
                try { up = await Ollama.VersionAsync() != null; if (up) models = (await Ollama.ModelsAsync()).Count; } catch { }
                _ollamaAt = DateTime.UtcNow; _ollamaProbing = false;
                bool changed = up != _ollamaUp || models != _ollamaModels;
                _ollamaUp = up; _ollamaModels = models; if (up) _ollamaEverUp = true;
                if (changed) _ = Dispatcher.BeginInvoke(new Action(() => { if (_current == "overview" && !SearchField.AnyActive) Navigate("overview", animate: false); }));
            });
        }

        // -------------------------------------------------------------- quick actions

        private sealed record QuickAction(string Id, string Label, string Icon, Action Run);

        private static readonly string[] DefaultQuickActions = { "test", "board", "convert", "shortcut" };

        private IReadOnlyList<QuickAction> AllQuickActions() => new[]
        {
            new QuickAction("test", "Test connection", Icons.Wifi, async () =>
            {
                NavigateSub("network.internet");
                try { await App.PublicIp.CheckAsync(); } catch { }
                if (_current == "network") Navigate("network", animate: false);
            }),
            new QuickAction("board", "New blank board", Icons.Wand, () => DrawingWindow.OpenBlank()),
            new QuickAction("webstudio", "Open the web studio", Icons.Globe, () => WebStudio.WebStudioWindow.Open()),
            new QuickAction("quicktype", "Open quicktype Studio", Icons.Code, () => QuicktypeWindow.Open(this)),
            new QuickAction("installers", "Open the installer builder", Icons.Box, () => Installers.InstallerBuilderWindow.Open(this)),
            new QuickAction("testmachines", "Open test machines", Icons.Monitor, () => TestMachines.TestMachinesWindow.Open(this)),
            new QuickAction("convert", "Convert a file", Icons.Bolt, () =>
            {
                var dlg = new Microsoft.Win32.OpenFileDialog { Title = "Choose a video, audio or picture file", Multiselect = true,
                    Filter = "Video, audio and pictures|" + string.Join(";", ClipItem.VideoExt.Concat(ClipItem.AudioExt).Concat(ClipItem.ImageExt).Select(e => "*" + e)) + "|All files|*.*" };
                if (dlg.ShowDialog(this) == true) ConvertDialog.Open(dlg.FileNames);
            }),
            new QuickAction("shortcut", "New shortcut", Icons.Code, () => { NavigateSub("automation.shortcuts"); NewShortcut(); }),
            new QuickAction("history", "Open clipboard history", Icons.Clipboard, () => NavigateSub("clipboard.history")),
            new QuickAction("clean", "Clean up a drive", Icons.Archive, () => NavigateSub("network.drives")),
            new QuickAction("minecraft", "Minecraft servers", Icons.Box, () => NavigateSub("servers.minecraft")),
            new QuickAction("ai", "Local AI models", Icons.Chip, () => NavigateSub("servers.ai")),
        };

        internal IReadOnlyList<string> QuickActionIds => AllQuickActions().Select(a => a.Id).ToList();

        internal List<string> ChosenQuickActions()
        {
            var valid = new HashSet<string>(QuickActionIds);
            var chosen = Settings.Current.HomeQuickActions;
            return chosen == null ? DefaultQuickActions.ToList() : chosen.Where(valid.Contains).Distinct().ToList();
        }

        internal void SetQuickActions(IEnumerable<string> ids)
        {
            Settings.Current.HomeQuickActions = ids.Distinct().ToList();
            Settings.Save();
        }

        private bool _homeEditing;

        // -------------------------------------------------------------- problems

        internal static List<HomeProblem> HomeProblems(HomeFacts f)
        {
            var list = new List<HomeProblem>();
            var set = Settings.Current;
            if (!f.Online)
                list.Add(new HomeProblem("offline", "No internet connection", "The offline details and the line checks are on the Internet page.", true, "Open Internet", "network.internet"));
            foreach (var d in f.Drives)
            {
                if (set.LowDiskIgnored != null && set.LowDiskIgnored.Contains(d.Root, StringComparer.OrdinalIgnoreCase)) continue;
                if (!HealthRules.IsLow(d.FreeBytes, d.TotalBytes, set.LowDiskPercent, set.LowDiskGb)) continue;
                list.Add(new HomeProblem("disk:" + d.Root, $"Drive {d.Root.TrimEnd('\\')} is {100 - d.FreePercent:0}% full", $"{Ollama.Bytes(d.FreeBytes)} free. The drive manager shows what can be cleared safely.", false, "Clean up", "network.drives"));
            }
            if (f.OllamaLost)
                list.Add(new HomeProblem("ollama", "Ollama stopped answering", "It answered earlier in this session. The troubleshooter works offline.", true, "Troubleshoot", "servers.ai"));
            return list;
        }

        // -------------------------------------------------------------- the page

        private FrameworkElement HomePage()
        {
            KickOllamaProbe();
            return BuildHome(HomeFacts.Read());
        }

        internal FrameworkElement BuildHome(HomeFacts facts)
        {
            var s = Settings.Current;
            var net = App.Net?.Current;
            var problems = HomeProblems(facts);
            string headline;
            if (!facts.Online) headline = facts.OfflineHeadline ?? "Offline";
            else if (problems.Count == 1) headline = "One thing needs a look";
            else if (problems.Count > 1) headline = problems.Count + " things need a look";
            else headline = App.ShouldSuppress
                ? (App.Games.IsGaming ? Core.Language.Headline("game.mode", App.Games.ActiveGame) : App.IsSnoozed ? Core.Language.Headline("snooze", App.SnoozeUntil.ToString("HH:mm")) : "Quiet while you play")
                : "Everything is quiet";
            var root = PageRoot("Home", headline, string.IsNullOrWhiteSpace(facts.StatusLine) ? null : facts.StatusLine);

            // problems first; the strip is not built at all when nothing is wrong
            if (problems.Count > 0)
            {
                var strip = new CardGrid { Columns = 2, MinColumnWidth = 320, Margin = new Thickness(0, 0, -14, 0), Tag = "home-problems" };
                AutomationProperties.SetName(strip, Core.Language.T("Needs a look"));
                foreach (var p in problems) strip.Children.Add(ProblemCard(p));
                root.Children.Add(strip);
            }

            var tiles = new CardGrid { Columns = 4, MinColumnWidth = 200, Margin = new Thickness(0, 0, -14, 0) };
            int ti = 0;
            void AddTile(string label, string value, string sub, Brush accent, string subKey)
                => tiles.Children.Add(LinkTile(Tile(label, value, sub, accent, null, ti++), label, value, subKey));
            bool online = facts.Online;
            AddTile("Internet", online ? "Online" : "Offline",
                online && net != null ? $"Gateway {(net.GatewayMs >= 0 ? net.GatewayMs + " ms" : "silent")}, DNS {(net.DnsMs >= 0 ? net.DnsMs + " ms" : "not answering")}" : online ? "Checking the gateway and DNS" : "No answer from the line",
                online ? Ui.Res("B.Mint") : Ui.Res("B.Amber"), "network.internet");
            string dnsName = null; try { dnsName = DnsSwitcher.ActiveProfileName(); } catch { }
            AddTile("DNS", dnsName ?? "System default", s.DnsProfiles.Count == 1 ? "1 saved profile" : $"{s.DnsProfiles.Count} saved profiles", Ui.Res("B.Text"), "network.dns");
            var h = App.History;
            AddTile("Clipboard today", h.Today == 1 ? "1 copy" : $"{h.Today} copies",
                Counted((h.TextCount, "text", "text"), (h.LinkCount, "link", "links"), (h.FileCount, "file", "files"), (h.MediaCount, "picture or clip", "pictures and clips")), Ui.Res("B.Text"), "clipboard.history");
            var hs = App.Health?.Latest;
            AddTile("Health", hs == null ? "Waiting" : $"CPU {hs.CpuPercent:0}%",
                hs == null ? "Readings start when the background app runs." : $"Memory {hs.RamPercent:0}%" + (hs.CpuTempC is double tc ? $", {tc:0} °C" : ""), Ui.Res("B.Text"), "network.health");
            int servers = ServerManager.Servers.Count, running = ServerManager.Servers.Count(x => McState.Cached(x).State == McRunState.Running);
            AddTile("Minecraft", servers == 0 ? "None yet" : running == 1 ? "1 running" : $"{running} running", servers == 0 ? "Create one from Minecraft" : $"{servers} {(servers == 1 ? "server" : "servers")} set up", Ui.Res("B.Text"), "servers.minecraft");
            AddTile("Local AI", _ollamaModels >= 0 ? (_ollamaModels == 1 ? "1 model" : $"{_ollamaModels} models") : (OllamaWentAway ? "Not answering" : "Not running"),
                _ollamaUp ? "Ollama is answering" : "Start it from Local AI", OllamaWentAway ? Ui.Res("B.Danger") : Ui.Res("B.Text"), "servers.ai");
            AddTile("Game mode", !s.GameModeEnabled ? "Off" : App.Games.IsGaming ? App.Games.ActiveGame : "Standing by",
                $"{s.GameProcesses.Count} {(s.GameProcesses.Count == 1 ? "game" : "games")} watched", Ui.Res("B.Violet"), "automation.game");
            string updValue = AutoUpdater.ReadyVersion != null ? "v" + AutoUpdater.ReadyVersion.ToString(3) + " ready"
                : AutoUpdater.State == AutoUpdater.Phase.Failed ? "Check failed" : AutoUpdater.State == AutoUpdater.Phase.Downloading ? "Downloading" : AutoUpdater.State == AutoUpdater.Phase.UpToDate ? "Up to date" : "v" + AutoUpdater.Current.ToString(3);
            string checkedAt = AutoUpdater.LastChecked is DateTime lc ? "checked " + lc.ToString("HH:mm") : "";
            // The installed version is said once: as the value when nothing else is going on, otherwise under it.
            string updSub = updValue == "v" + AutoUpdater.Current.ToString(3) ? (checkedAt.Length > 0 ? "Installed, " + checkedAt : "Installed version")
                : "v" + AutoUpdater.Current.ToString(3) + (checkedAt.Length > 0 ? ", " + checkedAt : "");
            AddTile("Updates", updValue, updSub, Ui.Res("B.Text"), "settings.about");
            root.Children.Add(tiles);

            // recently copied, quick actions, latest activity
            // Recently copied gets the full width: its rows carry two buttons and squeezed titles were unreadable.
            var row = new CardGrid { Columns = 2, MinColumnWidth = 290, Margin = new Thickness(0, 0, -14, 0) };
            var recent = new StackPanel();
            recent.Children.Add(TitleWithAction(CardTitle("Recently copied"), Ui.Button("All copies", () => NavigateSub("clipboard.history"), "Btn.Ghost")));
            if (App.History.Items.Count == 0) recent.Children.Add(Ui.Text("Nothing yet. Copy something and it shows up here."));
            foreach (var it in App.History.Items.Take(4)) recent.Children.Add(HistoryRow(it));
            root.Children.Add(Card(recent));
            row.Children.Add(Wrap(QuickActionsCard()));
            row.Children.Add(Wrap(ActivityCard(5, null, "Latest activity")));
            root.Children.Add(row);

            // what the old overview held stays here until its own home is built
            root.Children.Add(LiveCard());
            var lists = new CardGrid { Columns = 2, MinColumnWidth = 300, Margin = new Thickness(0, 0, -14, 0) };
            lists.Children.Add(Wrap(OutagesCard(4)));
            lists.Children.Add(Wrap(QuickCommandsCard()));
            root.Children.Add(lists);
            return root;
        }

        private FrameworkElement ProblemCard(HomeProblem p)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var icon = new ContentControl { Content = Ui.Icon(p.Danger ? Icons.Close : Icons.Help, Ui.Res(p.Danger ? "B.Danger" : "B.Amber"), 20, 2), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };
            g.Children.Add(icon);
            var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            text.Children.Add(new TextBlock { Text = p.Title, FontSize = 15, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, Foreground = Ui.Res("B.Text") });
            text.Children.Add(new TextBlock { Text = p.Sub, Style = Ui.Style("T.Body"), FontSize = 12.5, TextWrapping = TextWrapping.Wrap, Foreground = Ui.Res("B.TextSoft"), Margin = new Thickness(0, 2, 0, 0) });
            Grid.SetColumn(text, 1); g.Children.Add(text);
            var btn = Ui.Button(p.ActionLabel, () => NavigateSub(p.TargetSubKey), "Btn.Ghost");
            btn.Margin = new Thickness(12, 0, 0, 0); btn.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(btn, 2); g.Children.Add(btn);
            var c = new Border { CornerRadius = new CornerRadius(20), Padding = new Thickness(18, 14, 14, 14), Margin = new Thickness(0, 0, 14, 14), Child = g };
            c.SetResourceReference(Border.BackgroundProperty, p.Danger ? "B.DangerWash" : "B.AmberWash");
            AutomationProperties.SetName(c, Core.Language.T(p.Title) + ". " + Core.Language.T(p.Sub));
            return c;
        }

        /// <summary>Makes a status tile open its group page: a pointer click or Enter, with the destination written under the value.</summary>
        private FrameworkElement LinkTile(FrameworkElement tile, string label, string value, string subKey)
        {
            var sub = Rail.NavMap.Find(subKey);
            if (tile is Border card && card.Child is StackPanel sp && sub != null)
            {
                var link = new TextBlock { Text = Core.Language.T(Rail.NavMap.GroupOf(sub).Label) + " > " + Core.Language.T(sub.Label), FontSize = 12, FontWeight = FontWeights.Medium, Margin = new Thickness(0, 10, 0, 0), TextWrapping = TextWrapping.Wrap };
                link.SetResourceReference(TextBlock.ForegroundProperty, "B.Mint");
                sp.Children.Add(link);
                card.Cursor = Cursors.Hand; card.Focusable = true; card.FocusVisualStyle = null;
                AutomationProperties.SetName(card, $"{Core.Language.T(label)}: {Core.Language.T(value)}. {Core.Language.T("Opens")} {link.Text}");
                AutomationProperties.SetItemType(card, "link");
                card.MouseLeftButtonUp += (s, e) => { e.Handled = true; NavigateSub(subKey); };
                card.KeyDown += (s, e) => { if (e.Key == Key.Enter || e.Key == Key.Space) { e.Handled = true; NavigateSub(subKey); } };
                var keep = card.BorderThickness;
                card.GotKeyboardFocus += (s, e) => { card.BorderThickness = new Thickness(2); card.SetResourceReference(Border.BorderBrushProperty, "B.Mint"); };
                card.LostKeyboardFocus += (s, e) => { card.BorderThickness = keep; card.BorderBrush = Brushes.Transparent; };
            }
            return tile;
        }

        private FrameworkElement QuickActionsCard()
        {
            var all = AllQuickActions();
            var chosen = ChosenQuickActions();
            var sp = new StackPanel();
            var edit = Ui.Button(_homeEditing ? "Done" : "Edit", () => { _homeEditing = !_homeEditing; Navigate("overview", animate: false); }, _homeEditing ? "Btn.Accent" : "Btn.Ghost");
            AutomationProperties.SetName(edit, Core.Language.T(_homeEditing ? "Done choosing quick actions" : "Choose quick actions"));
            sp.Children.Add(TitleWithAction(CardTitle("Quick actions", _homeEditing ? "Tick the actions to show on Home." : null), edit));
            if (_homeEditing)
            {
                foreach (var a in all)
                {
                    var qa = a;
                    var cb = new CheckBox { IsChecked = chosen.Contains(a.Id), Margin = new Thickness(0, 4, 0, 4), Content = new TextBlock { Text = Core.Language.T(a.Label), Foreground = Ui.Res("B.Text"), FontSize = 14 } };
                    AutomationProperties.SetName(cb, Core.Language.T(a.Label));
                    cb.Checked += (s, e) => { var cur = ChosenQuickActions(); if (!cur.Contains(qa.Id)) cur.Add(qa.Id); SetQuickActions(all.Select(x => x.Id).Where(cur.Contains)); };
                    cb.Unchecked += (s, e) => { var cur = ChosenQuickActions(); cur.Remove(qa.Id); SetQuickActions(cur); };
                    sp.Children.Add(cb);
                }
                var reset = Ui.Button("Reset to the defaults", () => { Settings.Current.HomeQuickActions = null; Settings.Save(); Navigate("overview", animate: false); }, "Btn.Ghost", Icons.Restart);
                reset.Margin = new Thickness(0, 10, 0, 0);
                sp.Children.Add(reset);
            }
            else
            {
                var wrap = new WrapPanel { Tag = "home-quick-actions" };
                foreach (var id in chosen)
                {
                    var a = all.First(x => x.Id == id);
                    var b = Ui.Button(a.Label, a.Run, "Btn.Chip", a.Icon);
                    b.Margin = new Thickness(0, 0, 8, 8);
                    wrap.Children.Add(b);
                }
                if (chosen.Count == 0) sp.Children.Add(Ui.Text("No quick actions chosen. Press Edit to pick some."));
                sp.Children.Add(wrap);
            }
            return Card(sp);
        }

        private FrameworkElement QuickCommandsCard()
        {
            var s = Settings.Current;
            var cheat = new StackPanel();
            cheat.Children.Add(CardTitle("Quick commands", "Copy a path with a command on the end. The command runs the moment it lands on the clipboard."));
            var g = new WrapPanel();
            foreach (var (cmd, what) in new[]
            {
                (":mp4", "video or audio to MP4"), (":gif", "video to animated GIF"), (":mp3", "extract or convert audio"),
                (":webp", "image to WebP"), (":png", "image or first frame to PNG"), (":push", "commit and push the repo"),
            }.Concat(s.Shortcuts.Select(x => (":" + x.Name, string.IsNullOrWhiteSpace(x.Description) ? "your shortcut" : x.Description))))
            {
                var item = new DockPanel { Margin = new Thickness(0, 0, 18, 10) };
                var cmdChip = new Border { Background = Ui.Res("B.MintWash"), CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 3, 8, 4), Child = Ui.Mono(cmd, Ui.Res("B.Mint")), VerticalAlignment = VerticalAlignment.Top };
                DockPanel.SetDock(cmdChip, Dock.Left);
                item.Children.Add(cmdChip);
                var whatText = new TextBlock { Text = what, Style = Ui.Style("T.Body"), Margin = new Thickness(8, 2, 0, 0), VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
                if (s.Shortcuts.Any(x => ":" + x.Name == cmd && !string.IsNullOrWhiteSpace(x.Description) && x.Description == what)) Core.Language.SetLiteral(whatText, true);
                item.Children.Add(whatText);
                g.Children.Add(item);
            }
            cheat.Children.Add(g);
            cheat.Children.Add(Ui.Mono(@"Example: D:\Footage\clip.mov:mp4   or   ""C:\Code\my-repo"":push", Ui.Res("B.TextMute")));
            return Card(cheat);
        }
    }
}
