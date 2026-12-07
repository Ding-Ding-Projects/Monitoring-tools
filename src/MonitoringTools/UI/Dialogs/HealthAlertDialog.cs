using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MonitoringTools.Core;
using MonitoringTools.Core.Health;

namespace MonitoringTools.UI.Dialogs
{
    /// <summary>
    /// The warning that opens when the processor runs too hot, the processor or memory stays overloaded, or a drive runs
    /// low on space. It shows the reading live while it is open, what is using the most, and three ways out: the main action
    /// (open the Storage and health manager, or clean up the drive), Snooze for an hour, or Dismiss (quiet until it clears).
    /// It stays on top but never takes the keyboard from what you are typing.
    /// </summary>
    public sealed class HealthAlertDialog : ToolDialogWindow
    {
        private readonly HealthAlert _alert;
        private readonly TextBlock _value = new TextBlock { FontFamily = Ui.Font("F.Display"), FontSize = 40, Foreground = Ui.Res("B.Text") };
        private readonly TextBlock _limit = new TextBlock { FontFamily = Ui.Font("F.Body"), FontSize = 12.5, Foreground = Ui.Res("B.TextSoft"), TextWrapping = TextWrapping.Wrap };
        private readonly ProgressBar _bar = DialogParts.Bar();
        private readonly StackPanel _procs = new StackPanel();
        private readonly Func<HealthSample> _live;
        private readonly Action<string> _openManager;

        /// <summary>Raised once when the dialog closes: "snooze", "dismiss" or "action".</summary>
        public event Action<string> Finished;
        private string _how = "dismiss";

        public HealthAlertDialog(HealthAlert alert, Func<HealthSample> live, Func<bool, List<ProcessUse>> topProcesses, Action<string> openManager)
            : base(TitleFor(alert))
        {
            _alert = alert; _live = live; _openManager = openManager;
            Topmost = true; ShowActivated = false;
            _bar.Height = 10;
            var danger = alert.Kind == HealthKind.CpuHot || alert.Kind == HealthKind.LowDisk;
            _bar.Foreground = Ui.Res(danger ? "B.Danger" : "B.Amber");

            var sp = new StackPanel();
            sp.Children.Add(_value);
            sp.Children.Add(_bar);
            _limit.Margin = new Thickness(0, 8, 0, 0);
            sp.Children.Add(_limit);
            sp.Children.Add(Advice(alert));

            if (alert.Kind != HealthKind.LowDisk)
            {
                sp.Children.Add(DialogParts.Label(alert.Kind == HealthKind.RamOverload ? "Using the most memory" : "Using the most processor"));
                _procs.Children.Add(DialogParts.Hint("Reading the busiest programs…"));
                sp.Children.Add(_procs);
                bool byCpu = alert.Kind != HealthKind.RamOverload;
                Task.Run(() =>
                {
                    topProcesses(byCpu);                        // the first call starts the processor clock
                    System.Threading.Thread.Sleep(1500);
                    return topProcesses(byCpu);
                }).ContinueWith(t => Dispatcher.BeginInvoke(new Action(() => ShowProcesses(t.IsCompletedSuccessfully ? t.Result : null, byCpu))));
            }

            var snooze = Ui.Button("Snooze 1 hour", () => Finish("snooze"), "Btn.Ghost", Icons.Clock);
            snooze.ToolTip = "Stays quiet for an hour even if the reading stays high.";
            var dismiss = Ui.Button("Dismiss", () => Finish("dismiss"), "Btn.Ghost");
            dismiss.ToolTip = "Stays quiet until the reading goes back down, then can warn again (Esc).";
            var helpers = new List<Button> { dismiss, snooze };
            if (alert.Kind != HealthKind.LowDisk)
            {
                var tm = Ui.Button("Task Manager", () => { try { Process.Start(new ProcessStartInfo("taskmgr.exe") { UseShellExecute = true }); } catch (Exception ex) { Log.Warn("Task Manager: " + ex.Message); } }, "Btn.Ghost", Icons.Lines);
                helpers.Insert(0, tm);
            }
            var primary = Ui.Button(alert.Kind == HealthKind.LowDisk ? "Clean up " + alert.Drive.Root.TrimEnd('\\') : "Open the manager", OnPrimary, "Btn.Accent",
                alert.Kind == HealthKind.LowDisk ? Icons.Trash : Icons.Pulse);
            // helpers wrap on their own row; the filled main action sits whole on the right below them, as on the design board
            var helperRow = new WrapPanel { Margin = new Thickness(0, 16, 0, 0) };
            foreach (var h in helpers) { h.Margin = new Thickness(0, 0, 8, 8); helperRow.Children.Add(h); }
            sp.Children.Add(helperRow);
            primary.HorizontalAlignment = HorizontalAlignment.Right;
            primary.Margin = new Thickness(0, 4, 0, 0);
            primary.ToolTip = "Ctrl+Enter";
            sp.Children.Add(primary);

            ShowView("form", sp, 520, TitleFor(alert), SubFor(alert), IconFor(alert),
                Ui.Res(danger ? "B.Danger" : "B.Amber"), Ui.Res(danger ? "B.DangerWash" : "B.AmberWash"));
            AutomationProperties.SetLiveSetting(_value, AutomationLiveSetting.Polite);
            Paint(alert.Sample);
            if (App.Health != null) App.Health.Sampled += OnSampled;
            Closed += (s, e) => { if (App.Health != null) App.Health.Sampled -= OnSampled; Finished?.Invoke(_how); };
            Loaded += (s, e) => { if (!Ui.Reduced) Ui.Rise(sp, 40, 12, 380); };
        }

        public HealthKind Kind => _alert.Kind;
        public string Key => _alert.Key;
        public string ValueText => _value.Text;

        private void OnSampled()
        {
            if (_alert.Kind == HealthKind.LowDisk)
            {
                var d = App.Health?.Drives.FirstOrDefault(x => string.Equals(x.Root, _alert.Drive.Root, StringComparison.OrdinalIgnoreCase));
                if (d != null) _alert.Drive = d;
                Paint(null);
                return;
            }
            Paint(_live());
        }

        private void Paint(HealthSample s)
        {
            switch (_alert.Kind)
            {
                case HealthKind.CpuHot:
                    double t = s?.CpuTempC ?? _alert.Value;
                    _value.Text = $"{t:0} °C";
                    _bar.Value = Math.Clamp(t / 110.0 * 1000, 0, 1000);
                    _limit.Text = $"Limit {_alert.Limit:0} °C, over it since {_alert.Since:HH:mm}." + (string.IsNullOrEmpty(s?.TempSource ?? _alert.Sample?.TempSource) ? "" : " Sensor: " + (s?.TempSource ?? _alert.Sample.TempSource) + ".");
                    break;
                case HealthKind.CpuOverload:
                    double c = s?.CpuPercent ?? _alert.Value;
                    _value.Text = $"{c:0}%";
                    _bar.Value = c * 10;
                    _limit.Text = $"Limit {_alert.Limit:0}%, over it since {_alert.Since:HH:mm}. {Environment.ProcessorCount} logical processors.";
                    break;
                case HealthKind.RamOverload:
                    double r = s?.RamPercent ?? _alert.Value;
                    var smp = s ?? _alert.Sample;
                    _value.Text = $"{r:0}%";
                    _bar.Value = r * 10;
                    _limit.Text = $"Limit {_alert.Limit:0}%, over it since {_alert.Since:HH:mm}. "
                        + (smp != null && smp.RamTotalBytes > 0 ? $"{StorageCleanup.Size((long)smp.RamFreeBytes)} free of {StorageCleanup.Size((long)smp.RamTotalBytes)}." : "");
                    break;
                case HealthKind.LowDisk:
                    var d = _alert.Drive;
                    _value.Text = StorageCleanup.Size(d.FreeBytes) + " free";
                    _bar.Value = Math.Clamp((100 - d.FreePercent) * 10, 0, 1000);
                    _limit.Text = $"{d.Display}: {d.FreePercent:0.0}% free of {StorageCleanup.Size(d.TotalBytes)}. The warning opens under {Settings.Current.LowDiskPercent}% and {Settings.Current.LowDiskGb} GB free.";
                    break;
            }
        }

        private void ShowProcesses(List<ProcessUse> list, bool byCpu)
        {
            _procs.Children.Clear();
            if (list == null || list.Count == 0) { _procs.Children.Add(DialogParts.Hint("Windows did not list the programs.")); return; }
            foreach (var p in list)
            {
                var g = new Grid { Margin = new Thickness(0, 3, 0, 3) };
                g.ColumnDefinitions.Add(new ColumnDefinition());
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var name = new TextBlock { Text = p.Name, FontFamily = Ui.Font("F.Mono"), FontSize = 12.5, Foreground = Ui.Res("B.Text"), TextTrimming = TextTrimming.CharacterEllipsis };
                Core.Language.SetLiteral(name, true);
                var use = new TextBlock
                {
                    Text = byCpu ? (p.CpuPercent.HasValue ? $"{p.CpuPercent:0.0}% processor" : "processor not readable") + ", " + StorageCleanup.Size(p.MemoryBytes) : StorageCleanup.Size(p.MemoryBytes),
                    FontFamily = Ui.Font("F.Body"), FontSize = 12, Foreground = Ui.Res("B.TextSoft"), Margin = new Thickness(12, 0, 0, 0)
                };
                Grid.SetColumn(use, 1);
                g.Children.Add(name); g.Children.Add(use);
                _procs.Children.Add(g);
            }
        }

        private static FrameworkElement Advice(HealthAlert a)
        {
            string text = a.Kind switch
            {
                HealthKind.CpuHot => "Heat this high can make the computer slow itself down or switch off. Close heavy programs, check the fans and vents are clear, and keep a laptop on a hard surface.",
                HealthKind.CpuOverload => "The processor has been nearly fully busy for a while, so everything feels slow. The list below shows what is using it.",
                HealthKind.RamOverload => "Memory is nearly full, so Windows is swapping to the drive and programs slow down. Closing the programs below frees it.",
                _ => "When a drive is nearly full, updates fail and programs cannot save. The manager shows what can be cleared and which folders are largest.",
            };
            var b = DialogParts.Banner(IconFor(a), text, a.Kind == HealthKind.CpuHot || a.Kind == HealthKind.LowDisk ? "danger" : "amber");
            b.Margin = new Thickness(0, 14, 0, 0);
            return b;
        }

        public static string TitleFor(HealthAlert a) => a.Kind switch
        {
            HealthKind.CpuHot => "Processor too hot",
            HealthKind.CpuOverload => "Processor overloaded",
            HealthKind.RamOverload => "Memory overloaded",
            _ => "Low disk space",
        };

        private static string SubFor(HealthAlert a) => a.Kind switch
        {
            HealthKind.LowDisk => a.Drive.Display + " is nearly full",
            HealthKind.CpuHot => "The hottest sensor is over your limit",
            _ => "Over your limit for " + Math.Max(1, (int)Math.Round((DateTime.Now - a.Since).TotalSeconds)) + " seconds",
        };

        private static string IconFor(HealthAlert a) => a.Kind switch
        {
            HealthKind.CpuHot => Icons.Chip,
            HealthKind.CpuOverload => Icons.Bolt,
            HealthKind.RamOverload => Icons.Monitor,
            _ => DialogParts.DiskIcon,
        };

        private void Finish(string how) { _how = how; Close(); }

        protected override void OnEscape() => Finish("dismiss");

        /// <summary>Self-test seam: the same path as pressing Esc.</summary>
        internal void PressEscapeForTest() => OnEscape();

        protected override void OnPrimary()
        {
            _how = "action";
            _openManager?.Invoke(_alert.Kind == HealthKind.LowDisk ? _alert.Drive.Root : null);
            Close();
        }
    }
}
