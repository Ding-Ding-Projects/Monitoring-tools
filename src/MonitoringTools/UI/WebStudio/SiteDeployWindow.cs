using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using MonitoringTools.Core;
using MonitoringTools.Core.WebStudio;
using MonitoringTools.UI.Dialogs;

namespace MonitoringTools.UI.WebStudio
{
    /// <summary>
    /// The Deploy panel: pick a target, read exactly what will happen, deploy in one click, follow each stage and the live
    /// log, open the verified link, and roll back to any earlier version. A target that cannot run here stays visible with
    /// the reason, and billed targets list what would be billed before anything could be created.
    /// </summary>
    public sealed class SiteDeployWindow : Window
    {
        private readonly SiteProject _p;
        private readonly Action<SiteDeployment> _recorded;
        private System.Collections.Generic.IReadOnlyList<DeployTarget> _targets;
        private string _target = SiteDeploy.Local;
        private bool _docker;
        private HostMachine _host;
        private string _awsCli;
        private readonly System.Collections.Generic.List<ApplianceFile> _applianceFiles = new System.Collections.Generic.List<ApplianceFile>();
        private CancellationTokenSource _cts;

        private readonly StackPanel _targetList = new StackPanel();
        private readonly StackPanel _plan = new StackPanel();
        private readonly StackPanel _stages = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        private readonly TextBox _log = new TextBox { IsReadOnly = true, TextWrapping = TextWrapping.NoWrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, MinHeight = 160, MaxHeight = 260 };
        private readonly ContentControl _result = new ContentControl { IsTabStop = false, Focusable = false };
        private readonly StackPanel _history = new StackPanel();
        private Button _go, _cancel;

        public SiteDeployWindow(Window owner, SiteProject p, Action<SiteDeployment> recorded)
        {
            _p = p; _recorded = recorded;
            Owner = owner;
            Title = "Deploy " + p.Title;
            Width = Math.Min(1180, Ui.WorkArea.Width - 60); Height = Math.Min(820, Ui.WorkArea.Height - 60);
            MinWidth = 640; MinHeight = 480;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = Ui.Res("B.Window");
            AutomationProperties.SetName(this, "Deploy " + p.Title);
            SourceInitialized += (a, b) => Native.ApplyDarkChrome(this);
            _log.Style = Ui.Style("Input.Multi");
            _log.FontFamily = Ui.Font("F.Mono");
            AutomationProperties.SetName(_log, "Deployment log");
            Content = Build();
            Closing += (s, e) => _cts?.Cancel();
            Loaded += async (s, e) =>
            {
                Say("Checking for Docker…");
                _docker = await Task.Run(() => SiteDeploy.DockerReady());
                _awsCli = await Task.Run(() => SiteAws.Version());
                _host = DefaultHost();
                _targets = SiteDeploy.Targets(_p, _docker, _host, _awsCli);
                RenderTargets(); RenderPlan(); RenderHistory(); RenderStages(-1, null);
                Say("");
            };
            ElementMenu.Attach(this);
        }

        private static TextBlock Text(string t, double size = 13, string brush = "B.Text", FontWeight? weight = null)
        {
            var b = new TextBlock { Text = t, FontSize = size, TextWrapping = TextWrapping.Wrap, FontWeight = weight ?? FontWeights.Normal };
            b.SetResourceReference(TextBlock.ForegroundProperty, brush);
            return b;
        }

        private static TextBlock Caption(string t)
        {
            var c = Text(t.ToUpperInvariant(), 11.5, "B.TextMute", FontWeights.Medium);
            c.Margin = new Thickness(0, 0, 0, 8);
            return c;
        }

        private FrameworkElement Build()
        {
            var grid = new Grid { Margin = new Thickness(18) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 220 });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 220 });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.15, GridUnitType.Star), MinWidth = 240 });

            var left = new StackPanel();
            left.Children.Add(Caption("Where to deploy"));
            left.Children.Add(_targetList);
            Grid.SetColumn(Scroll(left), 0); grid.Children.Add(Wrap(left, 0));

            var mid = new StackPanel();
            mid.Children.Add(Caption("What happens, before anything is created"));
            mid.Children.Add(_plan);
            Grid.SetColumn(mid, 2); grid.Children.Add(Wrap(mid, 2));

            var right = new StackPanel();
            right.Children.Add(Caption("Deployment"));
            right.Children.Add(_stages);
            right.Children.Add(_log);
            right.Children.Add(_result);
            var hTitle = Text("Deployments of this project", 14, "B.Text", FontWeights.Medium);
            hTitle.Margin = new Thickness(0, 16, 0, 6);
            right.Children.Add(hTitle);
            right.Children.Add(_history);
            grid.Children.Add(Wrap(right, 4));
            return grid;
        }

        private static FrameworkElement Wrap(FrameworkElement content, int column)
        {
            var sv = Scroll(content);
            Grid.SetColumn(sv, column);
            return sv;
        }

        private static ScrollViewer Scroll(FrameworkElement content)
        {
            if (content.Parent is ScrollViewer existing) return existing;
            return new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false };
        }

        private void Say(string text) => _result.Content = string.IsNullOrEmpty(text) ? null : Text(text, 12.5, "B.TextSoft");

        // -------------------------------------------------------------- targets and plan

        private void RenderTargets()
        {
            _targetList.Children.Clear();
            foreach (var t in _targets)
            {
                var tg = t;
                var sp = new StackPanel();
                var name = Text(t.Name, 14.5, "B.Text", FontWeights.Medium);
                sp.Children.Add(name);
                var d = Text(t.Description, 12.5, "B.TextSoft"); d.Margin = new Thickness(0, 2, 0, 6);
                sp.Children.Add(d);
                var pills = new WrapPanel();
                if (t.Blocked == null) pills.Children.Add(Pill("Ready", "B.Mint"));
                else pills.Children.Add(Pill(t.Id == SiteDeploy.Host ? "Needs a hosting machine" : t.Blocked.StartsWith("Docker") ? "Docker not found" : t.Blocked.StartsWith("The AWS command line") ? "AWS command line not found" : t.Blocked.StartsWith("Build the appliance") ? "Needs an appliance image" : "Not available yet", "B.Amber"));
                if (t.Id == SiteDeploy.Host && _host != null) { var hp = Pill(_host.Name, "B.TextSoft"); Core.Language.SetLiteral(hp, true); pills.Children.Add(hp); }
                if (t.Billed) pills.Children.Add(Pill("Billed to your account", "B.Amber"));
                sp.Children.Add(pills);
                if (t.Blocked != null) { var why = Text(t.Blocked, 12, "B.TextMute"); why.Margin = new Thickness(0, 6, 0, 0); sp.Children.Add(why); }
                var b = new Button { Style = Ui.Style("Btn.Row"), Content = sp, Height = double.NaN, MinHeight = 64, Padding = new Thickness(14, 10, 14, 10), Margin = new Thickness(0, 0, 0, 8), HorizontalContentAlignment = HorizontalAlignment.Stretch };
                b.SetResourceReference(Control.BackgroundProperty, t.Id == _target ? "B.SecondaryContainer" : "B.Raised");
                AutomationProperties.SetName(b, t.Name + (t.Id == _target ? ", chosen" : "") + (t.Blocked != null ? ", " + t.Blocked : ""));
                b.Click += (s, e) => { if (_cts != null) return; _target = tg.Id; RenderTargets(); RenderPlan(); RenderHistory(); RenderStages(-1, null); };
                _targetList.Children.Add(b);
            }
        }

        private static Border Pill(string text, string brush)
        {
            var t = Text(text, 11.5, brush, FontWeights.Medium);
            var b = new Border { Child = t, CornerRadius = new CornerRadius(10), Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(0, 0, 6, 4), BorderThickness = new Thickness(1) };
            b.SetResourceReference(Border.BorderBrushProperty, brush);
            return b;
        }

        private DeployTarget Current => _targets?.FirstOrDefault(t => t.Id == _target);

        /// <summary>The machine used last for this project if it is still saved, else the first ready one, else the first one.</summary>
        private HostMachine DefaultHost()
        {
            var last = _p.Deployments.Where(d => d.Target == SiteDeploy.Host && d.HostId != null).OrderByDescending(d => d.At).Select(d => SiteHosts.Find(d.HostId)).FirstOrDefault(h => h != null);
            return last ?? SiteHosts.All.FirstOrDefault(h => h.Ready) ?? SiteHosts.All.FirstOrDefault();
        }

        private void Retarget()
        {
            if (_host != null && SiteHosts.Find(_host.Id) == null) _host = DefaultHost();
            _targets = SiteDeploy.Targets(_p, _docker, _host, _awsCli);
            RenderTargets(); RenderPlan(); RenderHistory();
        }

        private void OpenHost(HostMachine h) =>
            new HostMachineWindow(this, h, saved => { _host = SiteHosts.Find(saved.Id) ?? _host; Retarget(); }).Show();

        /// <summary>The hosting machines to choose from, above the plan, when the target is a machine over SSH.</summary>
        private FrameworkElement HostPicker()
        {
            var sp = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            var cap = Text("Hosting machine", 12.5, "B.TextSoft", FontWeights.Medium); cap.Margin = new Thickness(0, 0, 0, 6);
            sp.Children.Add(cap);
            foreach (var m in SiteHosts.All)
            {
                var mm = m;
                var g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var info = new StackPanel();
                var n = Text(m.Name, 13.5, "B.Text", FontWeights.Medium); Core.Language.SetLiteral(n, true); info.Children.Add(n);
                var l = Text(m.Label, 12, "B.TextSoft"); l.FontFamily = Ui.Font("F.Mono"); Core.Language.SetLiteral(l, true); info.Children.Add(l);
                g.Children.Add(info);
                var pill = Pill(m.Ready ? "Ready" : "Not ready", m.Ready ? "B.Mint" : "B.Amber"); pill.VerticalAlignment = VerticalAlignment.Center; pill.Margin = new Thickness(8, 0, 0, 0);
                Grid.SetColumn(pill, 1); g.Children.Add(pill);
                var b = new Button { Style = Ui.Style("Btn.Row"), Content = g, Height = double.NaN, MinHeight = 52, Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 6), HorizontalContentAlignment = HorizontalAlignment.Stretch };
                b.SetResourceReference(Control.BackgroundProperty, _host?.Id == m.Id ? "B.SecondaryContainer" : "B.Raised");
                AutomationProperties.SetName(b, m.Name + ", " + m.Label + (_host?.Id == m.Id ? ", chosen" : "") + ", " + (m.Ready ? "ready" : "not ready"));
                b.Click += (s, e) => { if (_cts != null) return; _host = mm; Retarget(); };
                sp.Children.Add(b);
            }
            var row = new WrapPanel { Margin = new Thickness(0, 2, 0, 0) };
            row.Children.Add(Ui.Button("Add a hosting machine", () => OpenHost(null), "Btn.Ghost", Icons.Plus));
            if (_host != null) row.Children.Add(Ui.Button(string.Format(Core.Language.T("Check or edit {0}"), _host.Name), () => OpenHost(_host), "Btn.Ghost", Icons.Server));
            sp.Children.Add(row);
            return sp;
        }

        private void RenderPlan()
        {
            _plan.Children.Clear();
            var t = Current;
            if (t == null) return;
            if (t.Id == SiteDeploy.Host) _plan.Children.Add(HostPicker());
            if (t.Id == SiteDeploy.Appliance) _plan.Children.Add(ApplianceOptions());
            int i = 1;
            foreach (var step in t.Plan)
            {
                var row = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var n = new Border { Width = 24, Height = 24, CornerRadius = new CornerRadius(12), Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Top, Child = new TextBlock { Text = (i++).ToString(), FontSize = 11.5, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } };
                n.SetResourceReference(Border.BackgroundProperty, "B.SecondaryContainer");
                ((TextBlock)n.Child).SetResourceReference(TextBlock.ForegroundProperty, "B.OnSecondaryContainer");
                row.Children.Add(n);
                var s = Text(step, 13); Grid.SetColumn(s, 1); row.Children.Add(s);
                _plan.Children.Add(row);
            }
            if (t.Billed)
            {
                var bill = new StackPanel { Margin = new Thickness(0, 6, 0, 10) };
                bill.Children.Add(Text("Billed to your AWS account while it runs", 13.5, "B.Amber", FontWeights.Medium));
                foreach (var r in t.BilledResources) bill.Children.Add(Text("•  " + r, 12.5, "B.TextSoft"));
                bill.Children.Add(Text("Internal is the default; internet-facing has to be chosen on purpose. Sign-in happens in the AWS command line's own browser page.", 12, "B.TextMute"));
                var bb = new Border { Child = bill, Padding = new Thickness(12), CornerRadius = new CornerRadius(14), BorderThickness = new Thickness(1) };
                bb.SetResourceReference(Border.BorderBrushProperty, "B.Amber");
                bb.SetResourceReference(Border.BackgroundProperty, "B.AmberWash");
                _plan.Children.Add(bb);
            }
            var row2 = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            _go = Ui.Button(t.Id == SiteDeploy.Aws || t.Id == SiteDeploy.AwsImage ? "Start the AWS wizard" : t.Billed ? "Create and deploy" : "Deploy version " + NextVersion(), Deploy, "Btn.Accent", Icons.Bolt);
            _go.IsEnabled = t.Blocked == null && _cts == null;
            if (t.Blocked != null) _go.ToolTip = t.Blocked;
            row2.Children.Add(_go);
            _cancel = Ui.Button("Cancel", () => _cts?.Cancel(), "Btn.Ghost");
            _cancel.IsEnabled = _cts != null;
            row2.Children.Add(_cancel);
            if (t.Id == SiteDeploy.Local)
                row2.Children.Add(Ui.Button("Stop the running site", async () => { Log("stop    removing the containers this studio started for " + _p.Name); var code = await SiteDeploy.StopLocalAsync(_p, Log); Say(code == 0 ? "Stopped. The image is kept, so roll back and deploy stay quick." : "Docker could not stop it (exit " + code + "). The log says why."); }, "Btn.Ghost", Icons.Pause));
            if (t.Id == SiteDeploy.Host && _host != null && t.Blocked == null)
            {
                var host = _host;
                row2.Children.Add(Ui.Button("Stop the running site", async () => { Log("stop    removing the containers this studio started for " + _p.Name + " on " + host.Name); var r = await SiteDeploy.StopHostAsync(_p, host); Log("        " + r.Out); Say(r.Code == 0 ? "Stopped on " + host.Name + ". Release folders are kept for roll back." : "It could not be stopped on " + host.Name + " (exit " + r.Code + "). The log says why."); }, "Btn.Ghost", Icons.Pause));
            }
            _plan.Children.Add(row2);
            var note = Text("Secrets go to the target's own secret store, never into the image, the project or the log.", 12, "B.TextMute");
            note.Margin = new Thickness(0, 8, 0, 0);
            _plan.Children.Add(note);
        }

        private int NextVersion() => _p.Deployments.Any(d => d.Version == _p.Version) ? _p.Version + 1 : _p.Version;

        // -------------------------------------------------------------- deploy

        private void RenderStages(int at, string state)
        {
            _stages.Children.Clear();
            var names = SiteDeploy.StagesFor(_target);
            for (int i = 0; i < names.Length; i++)
            {
                var st = _stageStates[i];
                var row = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                string brush = st == "done" ? "B.Mint" : st == "failed" ? "B.Danger" : st == "running" ? "B.Violet" : "B.TextMute";
                var dot = new Border { Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Margin = new Thickness(0, 0, 10, 0), BorderThickness = new Thickness(2) };
                dot.SetResourceReference(Border.BorderBrushProperty, brush);
                if (st == "done") dot.SetResourceReference(Border.BackgroundProperty, "B.Mint");
                dot.Child = new TextBlock { Text = st == "done" ? "✓" : st == "failed" ? "✕" : st == "running" ? "…" : "", FontSize = 11, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Foreground = st == "done" ? Ui.Res("B.MintInk") : Ui.Res("B.Text") };
                row.Children.Add(dot);
                var n = Text(names[i], 13.5, st == "waiting" ? "B.TextSoft" : "B.Text"); Grid.SetColumn(n, 1); row.Children.Add(n);
                var time = Text(_stageTimes[i] > TimeSpan.Zero ? _stageTimes[i].TotalSeconds.ToString("0.0") + " s" : (st == "running" ? "running" : ""), 12, "B.TextMute");
                time.FontFamily = Ui.Font("F.Mono"); Grid.SetColumn(time, 2); row.Children.Add(time);
                _stages.Children.Add(row);
            }
        }

        private readonly string[] _stageStates = Enumerable.Repeat("waiting", SiteDeploy.HostStageNames.Length).ToArray();
        private readonly TimeSpan[] _stageTimes = new TimeSpan[SiteDeploy.HostStageNames.Length];
        private readonly DateTime[] _stageStarted = new DateTime[SiteDeploy.HostStageNames.Length];

        /// <summary>Runs the deploy for the chosen target; the host is fixed when the deploy starts.</summary>
        private System.Threading.Tasks.Task<SiteDeployment> Run(SiteProject p, Action<int, string> stage)
        {
            if (_target == SiteDeploy.Host && _host != null) return SiteDeploy.DeployHostAsync(p, _host, stage, Log, _cts.Token);
            if (_target == SiteDeploy.Appliance) { p.Appliance = _p.Appliance; return SiteAppliance.BuildAsync(p, stage, Log, _applianceFiles, _cts.Token); }
            return SiteDeploy.DeployLocalAsync(p, stage, Log, _cts.Token);
        }

        private void Log(string line) => Dispatcher.BeginInvoke(new Action(() =>
        {
            _log.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + line + Environment.NewLine);
            _log.ScrollToEnd();
        }));

        private async void Deploy()
        {
            var t = Current;
            if (t == null || t.Blocked != null || _cts != null) return;
            if (t.Id == SiteDeploy.Appliance && SiteAppliance.Validate(_p) is string why) { Say(why); return; }
            if (t.Id == SiteDeploy.Aws || t.Id == SiteDeploy.AwsImage)
            {
                // the AWS targets have their own guided wizard: sign in, confirm, cost and reach, deploy, manage
                new AwsWizardWindow(this, _p, rec => { _recorded(rec); RenderHistory(); }, image: t.Id == SiteDeploy.AwsImage).ShowDialog();
                RenderPlan(); RenderHistory();
                return;
            }
            if (_p.Deployments.Any(d => d.Version == _p.Version)) _p.Version++;
            for (int i = 0; i < _stageStates.Length; i++) { _stageStates[i] = "waiting"; _stageTimes[i] = TimeSpan.Zero; }
            _log.Clear(); _result.Content = null;
            _cts = new CancellationTokenSource();
            RenderPlan(); RenderStages(-1, null);
            var rec = await Run(_p, (i, state) => Dispatcher.BeginInvoke(new Action(() =>
            {
                if (state == "running") _stageStarted[i] = DateTime.Now;
                else if (_stageStarted[i] != default) _stageTimes[i] = DateTime.Now - _stageStarted[i];
                _stageStates[i] = state;
                RenderStages(i, state);
            })));
            _cts.Dispose(); _cts = null;
            _recorded(rec);
            ShowResult(rec);
            RenderPlan(); RenderHistory();
        }

        private void ShowResult(SiteDeployment rec)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 12, 0, 0) };
            if (rec.Ok && rec.Target == SiteDeploy.Appliance)
            {
                sp.Children.Add(ApplianceResult(rec));
            }
            else if (rec.Ok)
            {
                sp.Children.Add(Text(string.Format(Core.Language.T("Live · version {0} · {1}"), rec.Version, rec.Note), 13, "B.Mint", FontWeights.Medium));
                var url = Text(rec.Url, 15, "B.Mint"); url.FontFamily = Ui.Font("F.Mono"); url.Margin = new Thickness(0, 4, 0, 8);
                sp.Children.Add(url);
                var row = new WrapPanel();
                row.Children.Add(Ui.Button("Open", () => Process.Start(new ProcessStartInfo(rec.Url) { UseShellExecute = true }), "Btn.Accent", Icons.Globe));
                row.Children.Add(Ui.Button("Copy link", () => { try { System.Windows.Clipboard.SetText(rec.Url); Say("Link copied."); } catch { } }, "Btn.Ghost", Icons.Clipboard));
                sp.Children.Add(row);
            }
            else
            {
                sp.Children.Add(Text("The deployment did not finish", 14, "B.Danger", FontWeights.Medium));
                sp.Children.Add(Text(rec.Note, 13, "B.Text"));
                var prev = _p.Deployments.Where(d => d.Ok && d.Target == rec.Target && d.HostId == rec.HostId && d.Version != rec.Version).OrderByDescending(d => d.At).FirstOrDefault();
                sp.Children.Add(Text(prev != null ? "Version " + prev.Version + " is the last one that went live; nothing removed it." : "Nothing was live before this attempt.", 12.5, "B.TextSoft"));
            }
            _result.Content = sp;
        }

        private void RenderHistory()
        {
            _history.Children.Clear();
            var list = _p.Deployments.Where(d => d.Target == _target && (_target != SiteDeploy.Host || d.HostId == _host?.Id)).OrderByDescending(d => d.At).Take(10).ToList();
            if (list.Count == 0) { _history.Children.Add(Text("None yet for this target.", 12.5, "B.TextMute")); return; }
            foreach (var d in list)
            {
                var dep = d;
                var row = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var v = Text("v" + d.Version, 12, "B.Text"); v.FontFamily = Ui.Font("F.Mono"); v.Margin = new Thickness(0, 0, 10, 0); v.VerticalAlignment = VerticalAlignment.Center;
                row.Children.Add(v);
                var info = new StackPanel();
                info.Children.Add(Text(d.At.ToString("yyyy-MM-dd HH:mm:ss"), 12.5));
                info.Children.Add(Text(d.Ok ? "live · " + d.Seconds.ToString("0") + " s · " + d.Url : "failed · " + d.Note, 12, d.Ok ? "B.TextSoft" : "B.Danger"));
                Grid.SetColumn(info, 1); row.Children.Add(info);
                if (d.Ok && d.Version != _p.Version && (_target == SiteDeploy.Local || (_target == SiteDeploy.Host && Current?.Blocked == null)))
                {
                    var rb = Ui.Button("Roll back", () => RollBack(dep), "Btn.Ghost");
                    rb.IsEnabled = _cts == null;
                    rb.Margin = new Thickness(8, 0, 0, 0);
                    Grid.SetColumn(rb, 2); row.Children.Add(rb);
                }
                _history.Children.Add(row);
            }
        }

        // -------------------------------------------------------------- appliance image

        /// <summary>The appliance image's settings, above the plan: formats, device name, sign-in page port and disk size.</summary>
        private FrameworkElement ApplianceOptions()
        {
            var a = _p.Appliance ??= new ApplianceSettings();
            var sp = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            var cap = Text("Image files to write", 12.5, "B.TextSoft", FontWeights.Medium); sp.Children.Add(cap);
            void Fmt(string title, string sub, bool on, Action<bool> set)
            {
                var cb = DialogParts.SwitchRow(title, sub, on, out var row);
                cb.Margin = new Thickness(0, 8, 0, 0);
                cb.Checked += (s, e) => { set(true); RefreshPlanText(); };
                cb.Unchecked += (s, e) => { set(false); RefreshPlanText(); };
                sp.Children.Add(row);
            }
            Fmt("Raw disk image (.img)", "Write it to a USB stick or a disk. Boots on UEFI and BIOS.", a.Raw, v => a.Raw = v);
            Fmt("Hyper-V (.vhdx)", "A Generation 2 virtual machine with Secure Boot off.", a.Vhdx, v => a.Vhdx = v);
            Fmt("Proxmox and QEMU (.qcow2)", "Import it as a virtual disk.", a.Qcow2, v => a.Qcow2 = v);

            var grid = new Grid { Margin = new Thickness(0, 12, 0, 0) };
            grid.ColumnDefinitions.Add(new ColumnDefinition()); grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) }); grid.ColumnDefinitions.Add(new ColumnDefinition());
            var device = new TextBox { Style = Ui.Style("Input"), Text = SiteAppliance.DeviceOf(_p), FontFamily = Ui.Font("F.Mono") };
            AutomationProperties.SetName(device, "Device name");
            device.LostFocus += (s, e) => { a.Device = device.Text.Trim().ToLowerInvariant(); RefreshPlanText(); };
            var left = new StackPanel(); left.Children.Add(Text("Device name", 12, "B.TextSoft", FontWeights.Medium)); left.Children.Add(device); left.Children.Add(DialogParts.Hint("On your network and in Tailscale."));
            ((FrameworkElement)left.Children[1]).Margin = new Thickness(0, 6, 0, 0);
            grid.Children.Add(left);
            var port = new TextBox { Style = Ui.Style("Input"), Text = a.LoginPort.ToString(), FontFamily = Ui.Font("F.Mono") };
            AutomationProperties.SetName(port, "Sign-in page port");
            port.LostFocus += (s, e) => { if (int.TryParse(port.Text.Trim(), out var n)) a.LoginPort = n; RefreshPlanText(); };
            var right = new StackPanel(); right.Children.Add(Text("Sign-in page port", 12, "B.TextSoft", FontWeights.Medium)); right.Children.Add(port); right.Children.Add(DialogParts.Hint(string.Format(Core.Language.T("Never the site's own port {0}."), _p.Port)));
            ((FrameworkElement)right.Children[1]).Margin = new Thickness(0, 6, 0, 0);
            Grid.SetColumn(right, 2); grid.Children.Add(right);
            sp.Children.Add(grid);

            var sizeCap = Text("Disk size", 12, "B.TextSoft", FontWeights.Medium); sizeCap.Margin = new Thickness(0, 12, 0, 6); sp.Children.Add(sizeCap);
            var size = new Segmented("Disk size", new[] { new Choice("2048", "2 GB"), new Choice("4096", "4 GB"), new Choice("8192", "8 GB"), new Choice("16384", "16 GB") }, a.SizeMb.ToString()) { HorizontalAlignment = HorizontalAlignment.Left };
            size.Changed += id => { a.SizeMb = int.Parse(id); };
            sp.Children.Add(size);
            sp.Children.Add(DialogParts.Hint("Room for the system, the images and the site's data."));
            var safe = DialogParts.Banner(Icons.Shield, Core.Language.T("No password, key or token goes into the image. Tailscale joins your network only when someone signs in on the sign-in page, in Tailscale's own browser page."), "plain");
            safe.Margin = new Thickness(0, 12, 0, 0);
            sp.Children.Add(safe);
            return sp;
        }

        /// <summary>Rebuilds the targets so the plan names the chosen formats and port.</summary>
        private void RefreshPlanText()
        {
            _targets = SiteDeploy.Targets(_p, _docker, _host, _awsCli);
            Dispatcher.BeginInvoke(new Action(RenderPlan), System.Windows.Threading.DispatcherPriority.Background);
        }

        /// <summary>The built image files with their sizes and SHA-256 sums, the folder, and how to boot each.</summary>
        private FrameworkElement ApplianceResult(SiteDeployment rec)
        {
            var sp = new StackPanel();
            sp.Children.Add(Text(string.Format(Core.Language.T("Booted and answered · version {0}"), rec.Version), 13.5, "B.Mint", FontWeights.Medium));
            var files = _applianceFiles.Count > 0 ? _applianceFiles : SiteAppliance.ReadSums(rec.Url ?? "");
            foreach (var f in files)
            {
                var box = new StackPanel { Margin = new Thickness(0, 8, 0, 0) };
                var n = Text(System.IO.Path.GetFileName(f.Path) + "   " + Ui.Bytes(f.Bytes), 13, "B.Text"); n.FontFamily = Ui.Font("F.Mono"); Core.Language.SetLiteral(n, true);
                box.Children.Add(n);
                var h = Text("SHA-256 " + f.Sha256, 11.5, "B.TextSoft"); h.FontFamily = Ui.Font("F.Mono"); Core.Language.SetLiteral(h, true);
                box.Children.Add(h);
                sp.Children.Add(box);
            }
            var row = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
            row.Children.Add(Ui.Button("Open the folder", () => { try { Process.Start(new ProcessStartInfo(rec.Url) { UseShellExecute = true }); } catch { } }, "Btn.Accent", Icons.Folder));
            row.Children.Add(Ui.Button("Copy the checksums", () => { try { System.Windows.Clipboard.SetText(string.Join(Environment.NewLine, files.Select(f => f.Sha256 + "  " + System.IO.Path.GetFileName(f.Path)))); Say("Checksums copied."); } catch { } }, "Btn.Ghost", Icons.Clipboard));
            sp.Children.Add(row);
            var how = Text("How to boot it", 13.5, "B.Text", FontWeights.Medium); how.Margin = new Thickness(0, 14, 0, 4); sp.Children.Add(how);
            var port = (_p.Appliance?.LoginPort ?? 8099);
            sp.Children.Add(Text(Core.Language.T("USB stick: write the .img with balenaEtcher or Rufus, then boot the PC from it."), 12.5, "B.TextSoft"));
            sp.Children.Add(Text(Core.Language.T("Hyper-V: a Generation 2 virtual machine with the .vhdx as its disk and Secure Boot off."), 12.5, "B.TextSoft"));
            sp.Children.Add(Text(Core.Language.T("Proxmox: import the .qcow2 with qm importdisk and set it as the boot disk."), 12.5, "B.TextSoft"));
            var after = Text(string.Format(Core.Language.T("Its console shows its address. Open port {0} for the site and port {1} to join your private network."), _p.Port, port), 12.5, "B.TextSoft");
            Core.Language.SetLiteral(after, true);
            after.Margin = new Thickness(0, 6, 0, 0);
            sp.Children.Add(after);
            return sp;
        }

        /// <summary>Deploys an earlier version exactly as it was, from the copy saved when it was deployed. The project being edited is not changed.</summary>
        private async void RollBack(SiteDeployment d)
        {
            var old = SiteStore.LoadVersion(_p, d.Version);
            if (old == null) { Say("The saved copy of version " + d.Version + " is missing, so it cannot be rolled back to."); return; }
            if (_cts != null) return;
            for (int i = 0; i < _stageStates.Length; i++) { _stageStates[i] = "waiting"; _stageTimes[i] = TimeSpan.Zero; }
            _log.Clear(); _result.Content = null;
            _cts = new CancellationTokenSource();
            RenderPlan(); RenderStages(-1, null);
            Log("roll back to version " + d.Version);
            var rec = await Run(old, (i, state) => Dispatcher.BeginInvoke(new Action(() => { _stageStates[i] = state; RenderStages(i, state); })));
            _cts.Dispose(); _cts = null;
            rec.Note = (rec.Ok ? "rolled back to version " + d.Version + "; " : "roll back failed: ") + rec.Note;
            _recorded(rec);
            ShowResult(rec);
            RenderPlan(); RenderHistory();
        }
    }
}
