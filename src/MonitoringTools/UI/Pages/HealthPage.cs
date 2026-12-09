using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using MonitoringTools.Core;
using MonitoringTools.Core.Health;
using MonitoringTools.UI.Dialogs;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        private string _healthDrive;
        private readonly Dictionary<string, List<CleanupTarget>> _healthTargets = new Dictionary<string, List<CleanupTarget>>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _healthUnticked = new HashSet<string>();
        private CancellationTokenSource _healthCts;
        private string _healthStatus, _healthStatusTone;
        private List<FolderSize> _healthFolders;
        private string _healthFoldersOf, _healthFolderProgress;
        private bool _healthBusy;
        private Action _healthLivePaint;

        /// <summary>Sample drives the captures show instead of this machine's own, so a public screenshot never carries real drive labels. Null in normal use.</summary>
        internal static List<DriveReport> DrivesForCapture { get; set; }

        /// <summary>Selects the drive the Clean up and Largest folders cards work on (used by the Low disk space warning).</summary>
        public void HealthSelectDrive(string root) { _healthDrive = root; }

        // The Storage and health page: live readings, the four warnings and their limits, every drive, clean-up and the largest folders.
        private FrameworkElement HealthPage()
        {
            bool drivesPage = _subKey == "network.drives";
            var root = drivesPage
                ? PageRoot("Network and system", "Drives", "Every drive with its free space, what can be cleaned up safely and which folders take the most room.")
                : PageRoot("Network and system", "Health", "Live processor, memory and temperature readings, and the warnings that pop up when one stays too high or a drive runs low.");
            _healthLivePaint = null;
            var watch = App.Health;
            if (watch != null && watch.Drives.Count == 0) watch.RefreshDrivesNow();
            var drives = DrivesForCapture ?? watch?.Drives ?? StorageCleanup.Drives();
            if (_healthDrive == null || !drives.Any(d => string.Equals(d.Root, _healthDrive, StringComparison.OrdinalIgnoreCase)))
                _healthDrive = drives.FirstOrDefault()?.Root;

            var drive = drives.FirstOrDefault(d => string.Equals(d.Root, _healthDrive, StringComparison.OrdinalIgnoreCase));
            if (drivesPage)
            {
                var section = AddSectionTabs(root, "network.drives", ("drives", "Drives"), ("clean", "Clean up"), ("folders", "Largest folders"));
                if (section == "drives") root.Children.Add(HealthDrivesCard(drives));
                else if (drive == null)
                    root.Children.Add(EmptyCard(Icons.Archive, "No drive to work on", "Windows reported no ready drives, so there is nothing to clean up or scan.", "Check again", () => { App.Health?.RefreshDrivesNow(); Navigate("health", animate: false); }));
                else
                {
                    root.Children.Add(HealthDrivePicker(drives));
                    root.Children.Add(section == "clean" ? HealthCleanCard(drive) : HealthFoldersCard(drive));
                }
            }
            else
            {
                var section = AddSectionTabs(root, "network.health", ("live", "Live readings"), ("warnings", "Warnings"));
                if (section == "warnings") root.Children.Add(HealthWarningsCard());
                else
                {
                    if (watch == null)
                        root.Children.Add(StateBanner(Icons.Pulse, "Readings are not running", "The readings start when the background app runs. Nothing was changed. Your warning limits are kept.", true));
                    root.Children.Add(HealthLiveCard());
                    root.Children.Add(HealthWindowsToolsCard());
                }
            }

            // the live card repaints in place on each reading, while this page is open
            if (watch != null && _healthLivePaint != null)
            {
                void OnSample()
                {
                    if (_current != "health") { watch.Sampled -= OnSample; return; }
                    _healthLivePaint?.Invoke();
                }
                watch.Sampled += OnSample;
                Closed += (s, e) => watch.Sampled -= OnSample;
            }
            return root;
        }

        // -------------------------------------------------------------- live readings

        private FrameworkElement HealthLiveCard()
        {
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("Live readings", "Read every five seconds from Windows. The small lines show the last six minutes."));
            var grid = new UniformGrid3();
            var cpu = Gauge("Processor", Icons.Bolt, out var cpuVal, out var cpuSub, out var cpuBar, out var cpuLine);
            var ram = Gauge("Memory", Icons.Monitor, out var ramVal, out var ramSub, out var ramBar, out var ramLine);
            var tmp = Gauge("Temperature", Icons.Chip, out var tmpVal, out var tmpSub, out var tmpBar, out var tmpLine);
            grid.Add(cpu); grid.Add(ram); grid.Add(tmp);
            sp.Children.Add(grid.Panel);

            _healthLivePaint = () =>
            {
                var w = App.Health;
                var s = w?.Latest;
                List<HealthSample> recent;
                if (w == null) recent = new List<HealthSample>(); else lock (w.Recent) recent = w.Recent.ToList();
                var set = Settings.Current;
                if (s == null)
                {
                    foreach (var t in new[] { cpuVal, ramVal, tmpVal }) t.Text = "…";
                    cpuSub.Text = ramSub.Text = tmpSub.Text = w == null ? "Readings start when the background app runs." : "Reading…";
                    return;
                }
                cpuVal.Text = s.CpuPercent.HasValue ? $"{s.CpuPercent:0}%" : "…";
                cpuSub.Text = $"Warns at {set.CpuOverloadPercent}% for {set.HealthSustainSeconds} s · {Environment.ProcessorCount} logical processors";
                SetBar(cpuBar, s.CpuPercent ?? 0, set.CpuOverloadPercent);
                ramVal.Text = s.RamPercent.HasValue ? $"{s.RamPercent:0}%" : "…";
                ramSub.Text = s.RamTotalBytes > 0 ? $"{StorageCleanup.Size((long)s.RamFreeBytes)} free of {StorageCleanup.Size((long)s.RamTotalBytes)} · warns at {set.RamOverloadPercent}%" : "Not reported";
                SetBar(ramBar, s.RamPercent ?? 0, set.RamOverloadPercent);
                if (s.CpuTempC.HasValue)
                {
                    tmpVal.Text = $"{s.CpuTempC:0} °C";
                    tmpSub.Text = $"Hottest sensor{(string.IsNullOrEmpty(s.TempSource) ? "" : " (" + s.TempSource + ")")} · warns at {set.CpuHotC} °C";
                    SetBar(tmpBar, s.CpuTempC.Value / 110.0 * 100, set.CpuHotC / 110.0 * 100);
                }
                else
                {
                    tmpVal.Text = "—";
                    tmpSub.Text = "Not reported by this computer. Windows publishes no thermal zone here, so the hot warning cannot open.";
                    tmpBar.Value = 0;
                }
                Spark(cpuLine, recent.Select(x => x.CpuPercent).ToList(), 100);
                Spark(ramLine, recent.Select(x => x.RamPercent).ToList(), 100);
                Spark(tmpLine, recent.Select(x => x.CpuTempC).ToList(), 110);
            };
            _healthLivePaint();
            return Card(sp);
        }

        /// <summary>Three equal columns when there is room, two in a mid-size window and one when narrow, so no gauge is ever hidden.</summary>
        private sealed class UniformGrid3
        {
            public readonly System.Windows.Controls.Primitives.UniformGrid Panel = new System.Windows.Controls.Primitives.UniformGrid { Columns = 3 };
            public UniformGrid3()
            {
                Panel.SizeChanged += (s, e) =>
                {
                    double w = e.NewSize.Width;
                    int cols = w >= 690 ? 3 : w >= 440 ? 2 : 1;
                    if (Panel.Columns != cols) Panel.Columns = cols;
                };
            }
            public void Add(FrameworkElement e) { e.Margin = new Thickness(0, 0, 12, 12); Panel.Children.Add(e); }
        }

        private static FrameworkElement Gauge(string label, string icon, out TextBlock value, out TextBlock sub, out ProgressBar bar, out Polyline line)
        {
            var b = new Border { Background = Ui.Res("B.Sunken"), CornerRadius = new CornerRadius(20), Padding = new Thickness(16, 14, 16, 14) };
            var sp = new StackPanel();
            var head = new StackPanel { Orientation = Orientation.Horizontal };
            head.Children.Add(Ui.IconChip(icon, Ui.Res("B.Mint"), Ui.Res("B.MintWash"), 28, 15));
            head.Children.Add(new TextBlock { Text = label, Foreground = Ui.Res("B.TextSoft"), FontSize = 13, FontFamily = Ui.Font("F.Body"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) });
            sp.Children.Add(head);
            value = new TextBlock { Text = "…", FontFamily = Ui.Font("F.Display"), FontSize = 32, Foreground = Ui.Res("B.Text"), Margin = new Thickness(0, 8, 0, 4) };
            sp.Children.Add(value);
            bar = DialogParts.Bar();
            sp.Children.Add(bar);
            line = new Polyline { Stroke = Ui.Res("B.Mint"), StrokeThickness = 1.6, Height = 30, Stretch = Stretch.None, Margin = new Thickness(0, 8, 0, 0), StrokeLineJoin = PenLineJoin.Round };
            sp.Children.Add(new Border { Height = 30, ClipToBounds = true, Child = line, Margin = new Thickness(0, 8, 0, 0) });
            line.Margin = new Thickness(0);
            sub = new TextBlock { Foreground = Ui.Res("B.TextMute"), FontSize = 11.5, FontFamily = Ui.Font("F.Body"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) };
            sp.Children.Add(sub);
            b.Child = sp;
            Search.SearchScope.SetItem(b, "live reading");
            return b;
        }

        private static void SetBar(ProgressBar bar, double percent, double limit)
        {
            bar.Foreground = Ui.Res(percent >= limit ? "B.Danger" : percent >= limit - 10 ? "B.Amber" : "B.Mint");
            double target = Math.Clamp(percent, 0, 100) * 10;
            if (Ui.Reduced) bar.Value = target;
            else bar.BeginAnimation(System.Windows.Controls.Primitives.RangeBase.ValueProperty,
                new System.Windows.Media.Animation.DoubleAnimation(target, TimeSpan.FromMilliseconds(420)) { EasingFunction = Ui.Spring });
        }

        private static void Spark(Polyline line, List<double?> values, double max)
        {
            line.Points.Clear();
            const double w = 228, h = 28;
            int n = values.Count;
            if (n < 2) return;
            for (int i = 0; i < n; i++)
            {
                if (!values[i].HasValue) continue;
                line.Points.Add(new Point(w * i / Math.Max(1, 71), h - Math.Clamp(values[i].Value / max, 0, 1) * h + 1));
            }
        }

        // -------------------------------------------------------------- warnings and limits

        private FrameworkElement HealthWarningsCard()
        {
            var s = Settings.Current;
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("Warnings", "Each opens a dialog on top of your work (it never takes the keyboard). Dismiss keeps it quiet until the reading drops; Snooze keeps it quiet for an hour. Game mode holds them until you stop playing."));
            sp.Children.Add(Switch("Health warnings", "Turns all four warnings on or off. On by default.", s.HealthWatchEnabled, v => s.HealthWatchEnabled = v));

            sp.Children.Add(Switch("Processor too hot", "Opens when the hottest temperature sensor stays at or above the limit for 30 seconds. On by default.", s.CpuHotEnabled, v => s.CpuHotEnabled = v, "B.Danger"));
            sp.Children.Add(Choice("Too hot at", new[] { ("80 °C", 80), ("85 °C", 85), ("90 °C", 90), ("95 °C", 95) }, s.CpuHotC, v => s.CpuHotC = v, "90 °C by default."));
            sp.Children.Add(Switch("Processor overloaded", "Opens when the processor stays busy above the limit for the time below. On by default.", s.CpuOverloadEnabled, v => s.CpuOverloadEnabled = v, "B.Amber"));
            sp.Children.Add(Choice("Overloaded at", new[] { ("80%", 80), ("90%", 90), ("95%", 95) }, s.CpuOverloadPercent, v => s.CpuOverloadPercent = v, "90% by default."));
            sp.Children.Add(Switch("Memory overloaded", "Opens when memory in use stays above the limit for the time below. On by default.", s.RamOverloadEnabled, v => s.RamOverloadEnabled = v, "B.Amber"));
            sp.Children.Add(Choice("Memory full at", new[] { ("80%", 80), ("85%", 85), ("90%", 90), ("95%", 95) }, s.RamOverloadPercent, v => s.RamOverloadPercent = v, "90% by default."));
            sp.Children.Add(Choice("How long before it warns", new[] { ("30 seconds", 30), ("1 minute", 60), ("2 minutes", 120) }, s.HealthSustainSeconds, v => s.HealthSustainSeconds = v, "A short spike never opens a dialog. 1 minute by default; the hot warning waits at most 30 seconds."));
            sp.Children.Add(Switch("Low disk space", "Opens when a drive has less free than both limits below. On by default.", s.LowDiskEnabled, v => s.LowDiskEnabled = v, "B.Danger"));
            sp.Children.Add(Choice("Low under this share free", new[] { ("5%", 5), ("10%", 10), ("15%", 15), ("20%", 20) }, s.LowDiskPercent, v => s.LowDiskPercent = v, "10% by default."));
            sp.Children.Add(Choice("…and under this much free", new[] { ("5 GB", 5), ("10 GB", 10), ("20 GB", 20), ("50 GB", 50) }, s.LowDiskGb, v => s.LowDiskGb = v, "20 GB by default, so a large drive with plenty of room is never called low."));

            var previews = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            previews.Children.Add(new TextBlock { Text = "Preview with sample readings:", Style = Ui.Style("T.Body"), Foreground = Ui.Res("B.TextMute"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 8) });
            foreach (var kind in new[] { HealthKind.CpuHot, HealthKind.CpuOverload, HealthKind.RamOverload, HealthKind.LowDisk })
            {
                var k = kind;
                previews.Children.Add(Ui.Button(HealthAlertDialog.TitleFor(new HealthAlert { Kind = k }), () => App.Current.ShowHealthAlert(SampleAlert(k)), "Btn.Chip"));
            }
            sp.Children.Add(previews);

            var snoozed = (s.HealthSnoozed ?? new Dictionary<string, DateTime>()).Where(kv => kv.Value > DateTime.Now).ToList();
            if (snoozed.Count > 0)
            {
                var line = string.Join(", ", snoozed.Select(kv => SnoozeName(kv.Key) + " until " + kv.Value.ToString("HH:mm")));
                var row = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
                row.Children.Add(new TextBlock { Text = "Snoozed: " + line, Style = Ui.Style("T.Body"), Foreground = Ui.Res("B.Amber"), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
                row.Children.Add(Ui.Button("Clear snoozes", () =>
                {
                    foreach (var kv in snoozed) { s.HealthSnoozed.Remove(kv.Key); App.Health?.Forget(kv.Key); }
                    Settings.Save();
                    Navigate("health", animate: false);
                }, "Btn.Ghost", Icons.Close));
                sp.Children.Add(row);
            }
            return Card(sp, "#FF4A3A22");
        }

        private static string SnoozeName(string key) => key switch
        {
            HealthWatch.KeyCpuHot => "Processor too hot",
            HealthWatch.KeyCpuLoad => "Processor overloaded",
            HealthWatch.KeyRam => "Memory overloaded",
            _ => "Low disk space on " + key.Substring(HealthWatch.KeyDiskPrefix.Length).TrimEnd('\\'),
        };

        /// <summary>A warning filled with sample readings, clearly a preview: it is not logged and its buttons do the real thing.</summary>
        private static HealthAlert SampleAlert(HealthKind k)
        {
            var s = App.Health?.Latest ?? new HealthSample { CpuPercent = 96, RamPercent = 93, RamTotalBytes = 16UL << 30, RamFreeBytes = 1UL << 30, CpuTempC = 94, TempSource = "sample" };
            var set = Settings.Current;
            var drive = App.Health?.Drives.FirstOrDefault() ?? new DriveReport { Root = "C:\\", Label = "Sample", TotalBytes = 256L << 30, FreeBytes = 9L << 30 };
            return k switch
            {
                HealthKind.CpuHot => new HealthAlert { Kind = k, Key = "preview:" + HealthWatch.KeyCpuHot, Value = Math.Max(set.CpuHotC + 3, s.CpuTempC ?? 0), Limit = set.CpuHotC, Sample = new HealthSample { CpuTempC = set.CpuHotC + 3, TempSource = "sample" }, Since = DateTime.Now.AddSeconds(-40) },
                HealthKind.CpuOverload => new HealthAlert { Kind = k, Key = "preview:" + HealthWatch.KeyCpuLoad, Value = 97, Limit = set.CpuOverloadPercent, Sample = new HealthSample { CpuPercent = 97 }, Since = DateTime.Now.AddSeconds(-75) },
                HealthKind.RamOverload => new HealthAlert { Kind = k, Key = "preview:" + HealthWatch.KeyRam, Value = 94, Limit = set.RamOverloadPercent, Sample = new HealthSample { RamPercent = 94, RamTotalBytes = s.RamTotalBytes, RamFreeBytes = s.RamTotalBytes / 16 }, Since = DateTime.Now.AddSeconds(-70) },
                _ => new HealthAlert { Kind = k, Key = "preview:" + HealthWatch.KeyDiskPrefix + drive.Root, Drive = drive, Value = drive.FreePercent, Limit = set.LowDiskPercent, Since = DateTime.Now },
            };
        }

        // -------------------------------------------------------------- drives

        /// <summary>Chips that choose which drive Clean up and Largest folders work on.</summary>
        private FrameworkElement HealthDrivePicker(List<DriveReport> drives)
        {
            var wrap = new WrapPanel { Margin = new Thickness(0, 0, 0, Appearance.Gap(14)), Tag = "drive-picker" };
            System.Windows.Automation.AutomationProperties.SetName(wrap, "Choose the drive");
            foreach (var d in drives)
            {
                var drive = d;
                bool on = string.Equals(d.Root, _healthDrive, StringComparison.OrdinalIgnoreCase);
                var b = Ui.Button(d.Root.TrimEnd('\\'), () => { _healthDrive = drive.Root; _healthStatus = null; Navigate("health", animate: false); }, "Btn.Chip", DialogParts.DiskIcon);
                b.Background = Ui.Res(on ? "B.SecondaryContainer" : "B.Raised");
                b.Foreground = Ui.Res(on ? "B.OnSecondaryContainer" : "B.TextSoft");
                b.Margin = new Thickness(0, 0, 8, 8);
                System.Windows.Automation.AutomationProperties.SetName(b, "Work on drive " + d.Root.TrimEnd('\\'));
                wrap.Children.Add(b);
            }
            return wrap;
        }

        private FrameworkElement HealthDrivesCard(List<DriveReport> drives)
        {
            var set = Settings.Current;
            var sp = new StackPanel();
            sp.Children.Add(TitleWithAction(CardTitle("Drives", "Every fixed and removable drive. Choose one to clean it up and see its largest folders."),
                Ui.Button("Refresh", () => { App.Health?.RefreshDrivesNow(); Navigate("health", animate: false); }, "Btn.Ghost", Icons.Restart)));
            if (drives.Count == 0) sp.Children.Add(DialogParts.Hint("Windows reported no ready drives."));
            foreach (var d in drives)
            {
                var drive = d;
                bool low = HealthRules.IsLow(d.FreeBytes, d.TotalBytes, set.LowDiskPercent, set.LowDiskGb);
                bool selected = string.Equals(d.Root, _healthDrive, StringComparison.OrdinalIgnoreCase);
                bool ignored = set.LowDiskIgnored.Contains(d.Root, StringComparer.OrdinalIgnoreCase);
                var row = new Button { Style = Ui.Style("Btn.Row"), Height = double.NaN, MinHeight = 76, HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 8) };
                row.Background = Ui.Res(selected ? "B.MintWash" : "B.Sunken");
                var g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition());
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var used = new TextBlock { Text = $"{100 - d.FreePercent:0}% used", FontSize = 13, FontFamily = Ui.Font("F.Body"), Foreground = Ui.Res("B.TextSoft"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 0, 0, 0) };
                Grid.SetColumn(used, 2);
                g.Children.Add(used);
                var chip = Ui.IconChip(DialogParts.DiskIcon, Ui.Res(low ? "B.Danger" : "B.Mint"), Ui.Res(low ? "B.DangerWash" : "B.MintWash"), 36, 18);
                chip.Margin = new Thickness(0, 0, 14, 0);
                g.Children.Add(chip);
                var info = new StackPanel();
                var top = new WrapPanel();
                // The drive name gets its own wrapping line: in the wrap panel a long name was cut at large text sizes.
                info.Children.Add(LiteralText(new TextBlock { Text = d.Display, FontSize = 15, FontFamily = Ui.Font("F.Body"), FontWeight = FontWeights.Medium, Foreground = Ui.Res("B.Text"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 2) }));
                top.Children.Add(LiteralText(new TextBlock { Text = d.Format + (d.Type == System.IO.DriveType.Removable ? " · removable" : ""), FontSize = 12, Foreground = Ui.Res("B.TextMute"), Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center }));
                if (d.IsSystem) { var p = DialogParts.Pill("Windows drive", "plain"); p.Margin = new Thickness(0, 0, 6, 0); top.Children.Add(p); }
                if (low) { var p = DialogParts.Pill("Low on space", "danger"); p.Margin = new Thickness(0, 0, 6, 0); top.Children.Add(p); }
                if (ignored) top.Children.Add(DialogParts.Pill("No low space warning", "amber"));
                info.Children.Add(top);
                var bar = DialogParts.Bar();
                bar.Margin = new Thickness(0, 8, 0, 6);
                bar.Foreground = Ui.Res(low ? "B.Danger" : d.FreePercent < 20 ? "B.Amber" : "B.Mint");
                bar.Value = Math.Clamp(1000 - d.FreePercent * 10, 0, 1000);
                info.Children.Add(bar);
                info.Children.Add(new TextBlock { Text = $"{StorageCleanup.Size(d.FreeBytes)} free of {StorageCleanup.Size(d.TotalBytes)} ({d.FreePercent:0.0}% free)", TextWrapping = TextWrapping.Wrap, FontSize = 12, Foreground = Ui.Res("B.TextSoft"), FontFamily = Ui.Font("F.Body") });
                Grid.SetColumn(info, 1);
                g.Children.Add(info);
                row.Content = g;
                row.ToolTip = "Clean up and scan " + d.Root.TrimEnd('\\');
                System.Windows.Automation.AutomationProperties.SetName(row, $"{d.Display}, {StorageCleanup.Size(d.FreeBytes)} free of {StorageCleanup.Size(d.TotalBytes)}{(low ? ", low on space" : "")}{(selected ? ", selected" : "")}");
                row.Click += (s, e) => { _healthDrive = drive.Root; _healthStatus = null; Navigate("health", animate: false); };
                var menu = new ContextMenu();
                var ignore = new MenuItem { Header = ignored ? "Warn when this drive is low" : "Never warn about this drive" };
                ignore.Click += (s, e) =>
                {
                    if (ignored) set.LowDiskIgnored.RemoveAll(x => string.Equals(x, drive.Root, StringComparison.OrdinalIgnoreCase)); else set.LowDiskIgnored.Add(drive.Root);
                    Settings.Save();
                    Navigate("health", animate: false);
                };
                var open = new MenuItem { Header = "Open in File Explorer" };
                open.Click += (s, e) => OpenFolder(drive.Root);
                menu.Items.Add(open); menu.Items.Add(ignore);
                row.ContextMenu = menu;
                Search.SearchScope.SetItem(row, "drive");
                sp.Children.Add(row);
            }
            sp.Children.Add(DialogParts.Hint("Right-click a drive to open it or to stop the low space warning for it."));
            return Card(sp);
        }

        // -------------------------------------------------------------- clean up

        private FrameworkElement HealthCleanCard(DriveReport drive)
        {
            var sp = new StackPanel();
            if (!_healthTargets.TryGetValue(drive.Root, out var targets))
            {
                targets = StorageCleanup.TargetsFor(drive.Root);
                _healthTargets[drive.Root] = targets;
                // the two that remove something you might still want start unticked
                foreach (var t in targets.Where(t => t.IsRecycleBin || t.Id == "update-cache")) _healthUnticked.Add(drive.Root + "|" + t.Id);
            }
            var scan = Ui.Button(targets.Any(t => t.Scanned) ? "Scan again" : "Scan", () => HealthScan(drive.Root), "Btn.Ghost", Icons.Search);
            scan.IsEnabled = !_healthBusy;
            sp.Children.Add(TitleWithAction(CardTitle("Clean up " + drive.Display, "Leftovers that are safe to remove. Removal is permanent, so you are asked first. Files in use are skipped, never forced."), scan));

            foreach (var t in targets)
            {
                var target = t;
                string key = drive.Root + "|" + t.Id;
                var cb = new CheckBox { IsChecked = !_healthUnticked.Contains(key), IsEnabled = !_healthBusy, Margin = new Thickness(0, 4, 0, 8), VerticalContentAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch };
                var g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition());
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var text = new StackPanel { Margin = new Thickness(6, 0, 0, 0) };
                var titleRow = new WrapPanel();
                titleRow.Children.Add(new TextBlock { Text = t.Title, FontSize = 14, Foreground = Ui.Res("B.Text"), FontFamily = Ui.Font("F.Body"), Margin = new Thickness(0, 0, 8, 0) });
                if (t.NeedsAdmin && !ServiceHost.IsElevated) titleRow.Children.Add(DialogParts.Pill("needs administrator for some files", "amber"));
                text.Children.Add(titleRow);
                text.Children.Add(new TextBlock { Text = t.Detail, FontSize = 12, Foreground = Ui.Res("B.TextMute"), FontFamily = Ui.Font("F.Body"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
                g.Children.Add(text);
                var size = new TextBlock
                {
                    Text = !t.Scanned ? "not scanned" : t.Bytes == 0 ? "nothing to clear" : $"{StorageCleanup.Size(t.Bytes)} · {t.Files:N0} {(t.Files == 1 ? "item" : "items")}",
                    FontSize = 12.5, FontFamily = Ui.Font("F.Body"), Foreground = Ui.Res(t.Scanned && t.Bytes > 0 ? "B.Text" : "B.TextMute"), Margin = new Thickness(12, 0, 0, 0)
                };
                Grid.SetColumn(size, 1);
                g.Children.Add(size);
                cb.Content = g;
                cb.Checked += (s, e) => _healthUnticked.Remove(key);
                cb.Unchecked += (s, e) => _healthUnticked.Add(key);
                Search.SearchScope.SetItem(cb, "clean-up item");
                sp.Children.Add(cb);
            }

            long total = targets.Where(t => t.Scanned && !_healthUnticked.Contains(drive.Root + "|" + t.Id)).Sum(t => t.Bytes);
            var bar = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            var clean = Ui.Button(targets.Any(t => t.Scanned) ? $"Clean selected ({StorageCleanup.Size(total)})" : "Clean selected", () => HealthClean(drive), "Btn.Accent", Icons.Trash);
            clean.IsEnabled = !_healthBusy;
            bar.Children.Add(clean);
            if (_healthBusy) bar.Children.Add(Ui.Button("Cancel", () => _healthCts?.Cancel(), "Btn.Ghost", Icons.Close));
            int chosenCount = targets.Count(t => !_healthUnticked.Contains(drive.Root + "|" + t.Id));
            bar.Children.Add(new TextBlock { Text = $"{chosenCount} of {targets.Count} chosen", Style = Ui.Style("T.Body"), Foreground = Ui.Res("B.TextMute"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) });
            sp.Children.Add(bar);
            if (!string.IsNullOrEmpty(_healthStatus))
            {
                var b = DialogParts.Banner(_healthStatusTone == "danger" ? Icons.Close : _healthStatusTone == "amber" ? Icons.Clock : Icons.Check, _healthStatus, _healthStatusTone ?? "plain");
                b.Margin = new Thickness(0, 12, 0, 0);
                System.Windows.Automation.AutomationProperties.SetLiveSetting(b, System.Windows.Automation.AutomationLiveSetting.Polite);
                sp.Children.Add(b);
            }
            return Card(sp);
        }

        private async void HealthScan(string root)
        {
            if (_healthBusy) return;
            _healthBusy = true;
            _healthCts = new CancellationTokenSource();
            _healthStatus = "Measuring what each item would free…"; _healthStatusTone = "amber";
            Navigate("health", animate: false);
            try
            {
                await StorageCleanup.ScanAsync(root, _healthTargets[root], _healthCts.Token);
                long total = _healthTargets[root].Sum(t => t.Bytes);
                _healthStatus = $"Found {StorageCleanup.Size(total)} that can be cleared on {root.TrimEnd('\\')}."; _healthStatusTone = "plain";
            }
            catch (OperationCanceledException) { _healthStatus = "Scan stopped."; _healthStatusTone = "amber"; }
            catch (Exception ex) { _healthStatus = "The scan failed: " + ex.Message; _healthStatusTone = "danger"; Log.Warn("Clean-up scan: " + ex.Message); }
            finally { _healthBusy = false; }
            if (_current == "health") Navigate("health", animate: false);
        }

        private void HealthClean(DriveReport drive)
        {
            if (_healthBusy) return;
            var chosen = _healthTargets[drive.Root].Where(t => !_healthUnticked.Contains(drive.Root + "|" + t.Id)).ToList();
            if (chosen.Count == 0) { _healthStatus = "Tick at least one item to clean."; _healthStatusTone = "amber"; Navigate("health", animate: false); return; }
            bool scanned = chosen.All(t => t.Scanned);
            string size = scanned ? StorageCleanup.Size(chosen.Sum(t => t.Bytes)) : "everything in them";
            var ask = new ConfirmWindow($"Clean {chosen.Count} {(chosen.Count == 1 ? "item" : "items")} on {drive.Root.TrimEnd('\\')}?",
                $"This permanently removes {size} from: {string.Join(", ", chosen.Select(t => t.Title))}. It cannot be undone, and nothing goes to the Recycle Bin. Files a program has open are skipped.",
                "Clean up", danger: true) { Owner = this };
            ask.Confirmed += async _ =>
            {
                _healthBusy = true;
                _healthCts = new CancellationTokenSource();
                _healthStatus = "Cleaning…"; _healthStatusTone = "amber";
                Navigate("health", animate: false);
                try
                {
                    var r = await StorageCleanup.CleanAsync(drive.Root, chosen, new Progress<string>(t => { _healthStatus = "Cleaning " + t + "…"; }), _healthCts.Token);
                    _healthStatus = $"Freed {StorageCleanup.Size(r.FreedBytes)} on {drive.Root.TrimEnd('\\')}: {r.Removed:N0} {(r.Removed == 1 ? "item" : "items")} removed"
                        + (r.Skipped > 0 ? $", {r.Skipped:N0} in use or not allowed stayed." : ".") + (r.Notes.Count > 0 ? " " + string.Join(" ", r.Notes) : "");
                    _healthStatusTone = r.Skipped > 0 || r.Notes.Count > 0 ? "amber" : "plain";
                    NotificationLog.Add("Notice", "Cleaned " + drive.Root.TrimEnd('\\'), "Freed " + StorageCleanup.Size(r.FreedBytes));
                    App.Toasts?.ShowNotice("Clean-up finished", $"Freed {StorageCleanup.Size(r.FreedBytes)} on {drive.Root.TrimEnd('\\')}.", App.Toasts.Mint, 4, icon: Icons.Check);
                    foreach (var t in chosen) t.Scanned = false;
                    App.Health?.RefreshDrivesNow();
                }
                catch (OperationCanceledException) { _healthStatus = "Clean-up stopped. What was already removed stays removed."; _healthStatusTone = "amber"; }
                catch (Exception ex) { _healthStatus = "The clean-up failed: " + ex.Message; _healthStatusTone = "danger"; Log.Warn("Clean-up: " + ex.Message); }
                finally { _healthBusy = false; }
                if (_current == "health") Navigate("health", animate: false);
            };
            ask.Show();
        }

        // -------------------------------------------------------------- largest folders

        private FrameworkElement HealthFoldersCard(DriveReport drive)
        {
            var sp = new StackPanel();
            bool mine = string.Equals(_healthFoldersOf, drive.Root, StringComparison.OrdinalIgnoreCase);
            var action = Ui.Button(mine && _healthFolders != null ? "Scan again" : "Scan " + drive.Root.TrimEnd('\\'), () => HealthScanFolders(drive.Root), "Btn.Ghost", Icons.Search);
            action.IsEnabled = !_healthBusy;
            sp.Children.Add(TitleWithAction(CardTitle("Largest folders on " + drive.Display, "What is using the space, measured folder by folder at the top of the drive. Nothing is changed; open a folder to decide yourself."), action));
            if (mine && _healthFolderProgress != null)
            {
                var row = new WrapPanel();
                row.Children.Add(LiteralText(new TextBlock { Text = "Measuring " + _healthFolderProgress, Style = Ui.Style("T.Body"), Foreground = Ui.Res("B.TextSoft"), TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 560, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) }));
                row.Children.Add(Ui.Button("Cancel", () => _healthCts?.Cancel(), "Btn.Ghost", Icons.Close));
                sp.Children.Add(row);
            }
            if (mine && _healthFolders != null)
            {
                long top = Math.Max(1, _healthFolders.FirstOrDefault()?.Bytes ?? 1);
                foreach (var f in _healthFolders)
                {
                    var folder = f;
                    var g = new Grid { Margin = new Thickness(0, 4, 0, 6) };
                    g.ColumnDefinitions.Add(new ColumnDefinition());
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    var info = new StackPanel();
                    info.Children.Add(LiteralText(new TextBlock { Text = f.Path, FontSize = 13, FontFamily = Ui.Font("F.Mono"), Foreground = Ui.Res("B.Text"), TextTrimming = TextTrimming.CharacterEllipsis }));
                    var bar = DialogParts.Bar(); bar.Height = 6; bar.Margin = new Thickness(0, 5, 0, 0);
                    bar.Value = 1000.0 * f.Bytes / top;
                    info.Children.Add(bar);
                    g.Children.Add(info);
                    var size = new TextBlock { Text = StorageCleanup.Size(f.Bytes) + (f.Unreadable > 0 ? " +" : ""), FontSize = 13, FontFamily = Ui.Font("F.Body"), Foreground = Ui.Res("B.Text"), Margin = new Thickness(14, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center, ToolTip = f.Unreadable > 0 ? "Some files here could not be read, so the folder is at least this big." : null };
                    Grid.SetColumn(size, 1); g.Children.Add(size);
                    var open = Ui.Button("", () => OpenFolder(folder.Path), "Btn.Icon", Icons.Folder);
                    open.ToolTip = "Open in File Explorer";
                    System.Windows.Automation.AutomationProperties.SetName(open, "Open " + f.Path + " in File Explorer");
                    Grid.SetColumn(open, 2); g.Children.Add(open);
                    Search.SearchScope.SetItem(g, "large folder");
                    sp.Children.Add(g);
                }
                if (_healthFolders.Count == 0) sp.Children.Add(DialogParts.Hint("No folders could be read at the top of this drive."));
            }
            return Card(sp);
        }

        private async void HealthScanFolders(string root)
        {
            if (_healthBusy) return;
            _healthBusy = true;
            _healthCts = new CancellationTokenSource();
            _healthFoldersOf = root; _healthFolders = null; _healthFolderProgress = root;
            Navigate("health", animate: false);
            DateTime lastPaint = DateTime.MinValue;
            try
            {
                var progress = new Progress<string>(p =>
                {
                    _healthFolderProgress = p;
                    if ((DateTime.Now - lastPaint).TotalMilliseconds > 700 && _current == "health") { lastPaint = DateTime.Now; Navigate("health", animate: false); }
                });
                _healthFolders = await StorageCleanup.LargestFoldersAsync(root, 15, progress, _healthCts.Token);
            }
            catch (OperationCanceledException) { _healthFolders = new List<FolderSize>(); }
            catch (Exception ex) { Log.Warn("Folder scan: " + ex.Message); _healthFolders = new List<FolderSize>(); }
            finally { _healthBusy = false; _healthFolderProgress = null; }
            if (_current == "health") Navigate("health", animate: false);
        }

        private static void OpenFolder(string path)
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", "\"" + path + "\"") { UseShellExecute = true }); }
            catch (Exception ex) { Log.Warn("Open folder: " + ex.Message); }
        }

        // -------------------------------------------------------------- Windows tools

        private FrameworkElement HealthWindowsToolsCard()
        {
            var sp = new StackPanel();
            sp.Children.Add(CardTitle("More from Windows", "Windows' own tools for what this page does not clear, such as old Windows versions and system restore points."));
            var row = new WrapPanel();
            row.Children.Add(Ui.Button("Storage settings", () => { try { Process.Start(new ProcessStartInfo("ms-settings:storagesense") { UseShellExecute = true }); } catch (Exception ex) { Log.Warn(ex.Message); } }, "Btn.Ghost", Icons.Gear));
            row.Children.Add(Ui.Button("Disk Cleanup", () => { try { Process.Start(new ProcessStartInfo("cleanmgr.exe") { UseShellExecute = true }); } catch (Exception ex) { Log.Warn(ex.Message); } }, "Btn.Ghost", Icons.Trash));
            row.Children.Add(Ui.Button("Task Manager", () => { try { Process.Start(new ProcessStartInfo("taskmgr.exe") { UseShellExecute = true }); } catch (Exception ex) { Log.Warn(ex.Message); } }, "Btn.Ghost", Icons.Lines));
            sp.Children.Add(row);
            return Card(sp);
        }
    }
}
