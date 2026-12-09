using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MonitoringTools.Core;
using MonitoringTools.Core.TestMachines;
using MonitoringTools.UI.Dialogs;
using L = MonitoringTools.Core.Language;

namespace MonitoringTools.UI.TestMachines
{
    /// <summary>
    /// The test machine manager (design/test-machines): throwaway Windows 11 virtual machines managed through the test
    /// machine tooling installed on this computer. Every action runs the tooling and shows its answer; nothing here signs
    /// in to, restarts or prompts on this computer, and a machine is removed only after the super confirmation.
    /// </summary>
    public sealed partial class TestMachinesWindow : Window
    {
        private static TestMachinesWindow _open;

        public static TestMachinesWindow Open(Window owner = null)
        {
            if (_open != null) { if (_open.WindowState == WindowState.Minimized) _open.WindowState = WindowState.Normal; _open.Activate(); return _open; }
            _open = new TestMachinesWindow { Owner = owner };
            _open.Closed += (s, e) => _open = null;
            _open.Show();
            return _open;
        }

        private TestMachineToolInfo _tool;
        private List<TestMachine> _machines = new List<TestMachine>();
        private string _hv, _hvReason, _problem, _shotFile;
        private string _view = "machines";
        private string _busyName;
        private CancellationTokenSource _cts;

        private readonly ContentControl _main = new ContentControl { IsTabStop = false, Focusable = false };
        private readonly StackPanel _nav = new StackPanel { Margin = new Thickness(14, 16, 14, 16) };
        private readonly TextBox _log = new TextBox { IsReadOnly = true, TextWrapping = TextWrapping.Wrap, Height = 200, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        private readonly TextBlock _status = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0), TextWrapping = TextWrapping.Wrap };

        internal TaskCompletionSource<bool> Ready { get; } = new TaskCompletionSource<bool>();
        internal TestMachineToolInfo Tool => _tool;
        internal IReadOnlyList<TestMachine> Machines => _machines;
        internal string View => _view;

        /// <summary>For captures: shows one view.</summary>
        internal void ShowForCapture(string view) { _view = view; RenderNav(); Render(); }

        public TestMachinesWindow()
        {
            Title = "Test machines";
            Width = Math.Min(1240, Ui.WorkArea.Width - 40); Height = Math.Min(840, Ui.WorkArea.Height - 40);
            MinWidth = 720; MinHeight = 480;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Ui.Res("B.Window");
            AutomationProperties.SetName(this, "Test machines");
            SourceInitialized += (a, b) => Native.ApplyDarkChrome(this);
            _status.SetResourceReference(TextBlock.ForegroundProperty, "B.TextSoft");
            _log.Style = Ui.Style("Input.Multi");
            _log.FontFamily = Ui.Font("F.Mono");
            AutomationProperties.SetName(_log, "What the tooling said");
            Content = Build();
            Loaded += async (s, e) => { await Refresh(); Ready.TrySetResult(true); };
            Closing += (s, e) => _cts?.Cancel();
            ElementMenu.Attach(this);
        }

        // -------------------------------------------------------------- shell

        private static TextBlock Text(string t, double size = 13, string brush = "B.Text", FontWeight? weight = null)
        {
            var b = new TextBlock { Text = t, FontSize = size, TextWrapping = TextWrapping.Wrap, FontWeight = weight ?? FontWeights.Normal };
            b.SetResourceReference(TextBlock.ForegroundProperty, brush);
            return b;
        }

        private static TextBlock Caption(string t)
        {
            var c = Text(t.ToUpperInvariant(), 11.5, "B.TextMute", FontWeights.Medium);
            c.Margin = new Thickness(0, 14, 0, 8);
            return c;
        }

        private static FrameworkElement Labelled(string label, FrameworkElement field, string hint = null)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            var l = Text(label, 12, "B.TextSoft", FontWeights.Medium); l.Margin = new Thickness(0, 0, 0, 6);
            sp.Children.Add(l); sp.Children.Add(field);
            if (hint != null) sp.Children.Add(DialogParts.Hint(L.T(hint)));
            return sp;
        }

        private static WrapPanel Row(params UIElement[] items)
        {
            var w = new WrapPanel { Margin = new Thickness(0, 4, 0, 8) };
            foreach (var i in items) w.Children.Add(i);
            return w;
        }

        private static Border Card(UIElement child)
        {
            var b = new Border { Child = child, CornerRadius = new CornerRadius(18), Padding = new Thickness(16, 14, 16, 12), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 12, 12) };
            b.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            b.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            return b;
        }

        private static ScrollViewer Scroll(UIElement content) => new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false };

        private static T Own<T>(T e) where T : FrameworkElement
        {
            switch (e.Parent)
            {
                case Panel p: p.Children.Remove(e); break;
                case ContentControl c: c.Content = null; break;
                case Decorator d: d.Child = null; break;
            }
            return e;
        }

        private FrameworkElement Build()
        {
            var root = new DockPanel();
            var bar = new Border { Padding = new Thickness(16, 10, 12, 10), BorderThickness = new Thickness(0, 0, 0, 1) };
            bar.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            bar.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            DockPanel.SetDock(bar, Dock.Top);
            var top = new WrapPanel();
            var name = Text("Test machines", 15, "B.Text", FontWeights.Medium); name.VerticalAlignment = VerticalAlignment.Center;
            top.Children.Add(name); top.Children.Add(_status);
            bar.Child = top;
            root.Children.Add(bar);
            var navBox = new Border { Child = new ScrollViewer { Content = _nav, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false } };
            navBox.SetResourceReference(Border.BackgroundProperty, "B.Surface");
            var mainBox = new Border { Child = _main, Padding = new Thickness(22, 18, 22, 22) };
            root.Children.Add(new Panes(0, (navBox, 210, 0.3), (mainBox, 440, 1)));
            return root;
        }

        private void RenderNav()
        {
            _nav.Children.Clear();
            foreach (var (id, label, icon) in new[] { ("machines", "Machines", Icons.Monitor), ("new", "New machine", Icons.Plus), ("install", "Install test", Icons.Box), ("build", "Fresh build", Icons.Terminal), ("runner", "Build runner", Icons.Server) })
            {
                var v = id;
                var b = Ui.Button(label, () => { _view = v; RenderNav(); Render(); }, _view == id ? "Btn.Accent" : "Btn.Row", icon);
                b.HorizontalAlignment = HorizontalAlignment.Stretch; b.HorizontalContentAlignment = HorizontalAlignment.Left; b.Margin = new Thickness(0, 0, 0, 4);
                b.IsEnabled = id == "machines" || _tool != null;
                AutomationProperties.SetName(b, L.T(label) + (_view == id ? ", " + L.T("open") : ""));
                _nav.Children.Add(b);
            }
            _nav.Children.Add(Caption("Always"));
            foreach (var t in new[] { "Your computer's sign-in, restart and administrator prompts are never touched.", "A typed password or token goes to the tooling once and is never kept.", "Remove takes the full confirmation." })
                _nav.Children.Add(Text(L.T(t), 12, "B.TextSoft"));
        }

        private void Render()
        {
            if (_tool == null) { _main.Content = Missing(); return; }
            _main.Content = _view switch
            {
                "new" => NewMachineView(),
                "install" => InstallTestView(),
                "build" => FreshBuildView(),
                "runner" => RunnerView(),
                _ => MachinesView(),
            };
        }

        private void Say(string text) => _status.Text = text;

        private void Log(string line)
        {
            _log.AppendText(line + Environment.NewLine);
            _log.ScrollToEnd();
        }

        /// <summary>Finds the tooling and lists the machines, the hypervisor and the media.</summary>
        internal async Task Refresh()
        {
            _tool = await Task.Run(TestMachineTool.Find);
            _problem = null;
            if (_tool != null)
            {
                try
                {
                    _machines = await TestMachineTool.ListAsync(_tool);
                    var hv = await TestMachineTool.RunAsync(_tool, new[] { "hv" });
                    _hv = TestMachineTool.Text(hv, "kind") + " " + TestMachineTool.Text(hv, "version");
                    _hvReason = TestMachineTool.Text(hv, "reason");
                }
                catch (Exception ex) { _problem = ex.Message; }
            }
            Say(_tool == null ? "" : string.Format(L.T(_machines.Count == 1 ? "{0} machine" : "{0} machines"), _machines.Count));
            RenderNav(); Render();
        }

        private async Task Guard(Func<Task> run)
        {
            try { await run(); }
            catch (OperationCanceledException) { Say(L.T("Stopped.")); }
            catch (Exception ex) { _problem = ex.Message; Render(); }
        }

        // -------------------------------------------------------------- missing tooling

        private FrameworkElement Missing()
        {
            var sp = new StackPanel { MaxWidth = 760, HorizontalAlignment = HorizontalAlignment.Left };
            sp.Children.Add(Text("The test machine tooling is not installed on this computer", 20));
            var d = Text("Test machines are created and run by the dcc tooling with VMware Workstation, or VirtualBox when VMware is not installed. Install the tooling and run dcc.bat install-cli once to put dcc on your PATH, or point to dcc.bat directly. Monitoring Tools never downloads it or carries a copy.", 13.5, "B.TextSoft");
            d.Margin = new Thickness(0, 8, 0, 14);
            sp.Children.Add(d);
            sp.Children.Add(Row(Ui.Button("Choose dcc.bat…", ChooseTool, "Btn.Accent", Icons.Folder), Ui.Button("Check again", async () => await Refresh(), "Btn.Ghost", Icons.Restart)));
            sp.Children.Add(DialogParts.Hint(L.T("Looked for: ") + TestMachineTool.Shim + (string.IsNullOrEmpty(Settings.Current.TestMachineToolPath) ? "" : " · " + Settings.Current.TestMachineToolPath)));
            return Scroll(sp);
        }

        private void ChooseTool()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Title = L.T("Choose dcc.bat"), Filter = "dcc.bat|dcc.bat|Batch files (*.bat)|*.bat" };
            if (dlg.ShowDialog(this) != true) return;
            if (TestMachineTool.FromBat(dlg.FileName, "the dcc.bat you chose") == null) { _problem = L.T("That is not the test machine tooling: its src\\dcc.ps1 was not found beside it."); Render(); return; }
            Settings.Current.TestMachineToolPath = dlg.FileName;
            Settings.Save();
            _ = Refresh();
        }

        // -------------------------------------------------------------- machines

        private FrameworkElement MachinesView()
        {
            var sp = new StackPanel();
            if (_problem != null) sp.Children.Add(DialogParts.Banner(Icons.Warn, _problem, "amber"));
            var pills = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            if (!string.IsNullOrWhiteSpace(_hv)) { var p = DialogParts.Pill(_hv.Trim() + (string.IsNullOrEmpty(_hvReason) ? "" : " · " + _hvReason), "mint"); p.Margin = new Thickness(0, 0, 6, 6); L.SetLiteral(p, true); pills.Children.Add(p); }
            var safe = DialogParts.Pill(L.T("This computer's sign-in and power are never touched"), "plain"); safe.Margin = new Thickness(0, 0, 6, 6); pills.Children.Add(safe);
            sp.Children.Add(pills);
            sp.Children.Add(Row(Ui.Button("Refresh", async () => await Guard(Refresh), "Btn.Ghost", Icons.Restart),
                                Ui.Button("New test machine", () => { _view = "new"; RenderNav(); Render(); }, "Btn.Accent", Icons.Plus),
                                Ui.Button("Check the evaluation media", async () => await Guard(CheckMedia), "Btn.Ghost", Icons.Shield)));
            if (_machines.Count == 0) sp.Children.Add(Text(L.T("No test machines yet. A new one installs Windows 11 by itself from Microsoft's evaluation media and takes about half an hour."), 13.5, "B.TextSoft"));
            var grid = new WrapPanel();
            foreach (var m in _machines) grid.Children.Add(MachineCard(m));
            sp.Children.Add(grid);
            if (_shotFile != null && File.Exists(_shotFile))
            {
                sp.Children.Add(Caption("Screenshot"));
                try
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit(); bmp.CacheOption = BitmapCacheOption.OnLoad; bmp.UriSource = new Uri(_shotFile); bmp.DecodePixelWidth = 900; bmp.EndInit();
                    var img = new Image { Source = bmp, MaxWidth = 900, HorizontalAlignment = HorizontalAlignment.Left, Stretch = Stretch.Uniform };
                    AutomationProperties.SetName(img, L.T("Screenshot of the test machine"));
                    sp.Children.Add(img);
                }
                catch (Exception) { }
                var path = Text(_shotFile, 12, "B.TextSoft"); path.FontFamily = Ui.Font("F.Mono"); L.SetLiteral(path, true);
                sp.Children.Add(path);
                sp.Children.Add(Row(Ui.Button("Show", () => { try { Process.Start("explorer.exe", "/select,\"" + _shotFile + "\""); } catch { } }, "Btn.Ghost", Icons.Folder)));
            }
            _log.Margin = new Thickness(0, 10, 0, 0);
            sp.Children.Add(Caption("What the tooling said"));
            sp.Children.Add(Own(_log));
            return Scroll(sp);
        }

        private FrameworkElement MachineCard(TestMachine m)
        {
            var sp = new StackPanel { Width = 300 };
            var head = new DockPanel();
            var pill = DialogParts.Pill(L.T(m.Running ? "Running" : m.Ready ? "Off" : m.Status), m.Running ? "mint" : "plain");
            DockPanel.SetDock(pill, Dock.Right);
            head.Children.Add(pill);
            var title = Text(m.Name, 16, "B.Text", FontWeights.Medium); L.SetLiteral(title, true);
            head.Children.Add(title);
            sp.Children.Add(head);
            void Kv(string k, string v)
            {
                var g = new Grid { Margin = new Thickness(0, 4, 0, 0) };
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(96) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.Children.Add(Text(L.T(k), 12.5, "B.TextSoft"));
                var val = Text(string.IsNullOrEmpty(v) ? "—" : v, 12.5, "B.Text"); val.FontFamily = Ui.Font("F.Mono"); L.SetLiteral(val, true);
                Grid.SetColumn(val, 1); g.Children.Add(val);
                sp.Children.Add(g);
            }
            Kv("Address", m.Running ? m.Ip : L.T("none while off"));
            Kv("Network", m.Network);
            Kv("Project", m.Project);
            Kv("Clean point", m.Baseline);
            Kv("System", m.Os + " · " + m.Hypervisor);
            if (m.Runners > 0) Kv("Runner", string.Format(L.T("{0} registered"), m.Runners));
            bool busy = _busyName != null;
            var acts = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
            Button A(string label, string icon, Func<Task> run, string style = "Btn.Ghost", bool enabled = true)
            {
                var b = Ui.Button(label, async () => await Guard(run), style, icon);
                b.IsEnabled = !busy && enabled; b.Margin = new Thickness(0, 0, 4, 4);
                AutomationProperties.SetName(b, L.T(label) + " " + m.Name);
                acts.Children.Add(b);
                return b;
            }
            if (m.Running) A("Stop", Icons.Stop, () => Act(m, "stop"));
            else A("Start", Icons.Play, () => Act(m, "start"), enabled: m.Ready);
            A("Reset", Icons.Restart, () => Act(m, "reset"), enabled: m.Ready);
            if (m.Running && m.Os == "windows") A("Connect", Icons.Globe, () => Act(m, "rdp"));
            if (m.Running) A("Screenshot", Icons.Camera, () => Screenshot(m));
            if (!string.IsNullOrEmpty(m.SharedFolder)) A("Shared folder", Icons.Folder, () => Act(m, "share"));
            A("Remove", Icons.Trash, () => { Remove(m); return Task.CompletedTask; }, "Btn.Ghost");
            sp.Children.Add(acts);
            if (!m.Running && m.Ready)
            {
                var net = new Segmented("Network for " + m.Name, new[] { new Choice("nat", "NAT"), new Choice("bridged", "Bridged"), new Choice("hostonly", "Host only") },
                    new[] { "nat", "bridged", "hostonly" }.Contains(m.Network) ? m.Network : "nat") { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 6, 0, 0) };
                net.Changed += async id => await Guard(() => Act(m, "net", id));
                sp.Children.Add(Labelled("Network", net, "Changed while it is off; bridged falls back to NAT when no address arrives."));
            }
            if (_busyName == m.Name) sp.Children.Add(Text(L.T("Working…"), 12.5, "B.TextSoft"));
            return Card(sp);
        }

        /// <summary>One lifecycle action on one machine, with its phases in the log.</summary>
        private async Task Act(TestMachine m, string verb, string extra = null)
        {
            _busyName = m.Name; Render();
            var args = new List<string> { verb, m.Name };
            if (extra != null) args.Add(extra);
            try
            {
                Log("dcc " + string.Join(" ", args));
                await TestMachineTool.RunAsync(_tool, args, onLine: l => Dispatcher.Invoke(() => Log(l)));
                Log(L.T("Done."));
            }
            finally { _busyName = null; }
            await Refresh();
        }

        private async Task Screenshot(TestMachine m)
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Test machines");
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, m.Name + " " + DateTime.Now.ToString("yyyy-MM-dd HH.mm.ss") + ".png");
            _busyName = m.Name; Render();
            try
            {
                await TestMachineTool.RunAsync(_tool, new[] { "shot", m.Name, file }, onLine: l => Dispatcher.Invoke(() => Log(l)));
                var screenshot = new FileInfo(file);
                if (!screenshot.Exists || screenshot.Length == 0)
                    throw new TestMachineException(L.T("The screenshot tool did not write a file at the requested path."));
                _shotFile = screenshot.FullName;
                Log(L.T("Screenshot saved: ") + _shotFile);
            }
            finally { _busyName = null; }
            Render();
        }

        private void Remove(TestMachine m)
        {
            var dlg = new ConfirmWindow(string.Format(L.T("Remove {0} and everything in it?"), m.Name),
                L.T("The virtual machine, its disks, its clean point and its saved guest password are deleted. A build runner registered on it is removed from its repository first. The folder shared with this computer is kept."),
                L.T("Remove it"), danger: true) { Owner = this };
            dlg.Confirmed += async _ => await Guard(async () =>
            {
                _busyName = m.Name; Render();
                try
                {
                    Log("dcc rm " + m.Name + " --yes");
                    await TestMachineTool.RunAsync(_tool, new[] { "rm", m.Name, "--yes" }, onLine: l => Dispatcher.Invoke(() => Log(l)));
                    Log(string.Format(L.T("{0} was removed."), m.Name));
                }
                finally { _busyName = null; }
                await Refresh();
            });
            dlg.ShowDialog();
        }

        private async Task CheckMedia()
        {
            Say(L.T("Checking the evaluation media…"));
            var r = await TestMachineTool.RunAsync(_tool, new[] { "media" }, onLine: l => Dispatcher.Invoke(() => Log(l)));
            Log(string.Format(L.T("Media {0} from {1}, SHA-256 {2}"), TestMachineTool.Text(r, "file"), TestMachineTool.Text(r, "host"), TestMachineTool.Text(r, "sha256")));
            Say(L.T("The evaluation media is verified."));
        }
    }
}
