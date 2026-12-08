using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using MonitoringTools.Core;
using MonitoringTools.Core.Installers;
using MonitoringTools.UI.Dialogs;
using L = MonitoringTools.Core.Language;

namespace MonitoringTools.UI.Installers
{
    /// <summary>
    /// The installer builder (design/installer-builder): a full front end to the Installer Studio engine installed on this
    /// computer. Projects, builds, install tests and conversions all run through the engine; this window never bundles,
    /// downloads or imitates it, and says so plainly when it is missing.
    /// </summary>
    public sealed partial class InstallerBuilderWindow : Window
    {
        private static InstallerBuilderWindow _open;

        public static InstallerBuilderWindow Open(Window owner = null)
        {
            if (_open != null) { if (_open.WindowState == WindowState.Minimized) _open.WindowState = WindowState.Normal; _open.Activate(); return _open; }
            _open = new InstallerBuilderWindow { Owner = owner };
            _open.Closed += (s, e) => _open = null;
            _open.Show();
            return _open;
        }

        private InstallerEngineInfo _engine;
        private List<JsonElement> _catalog = new List<JsonElement>();
        private List<(string Id, string Name)> _languages = new List<(string, string)>();
        private string _file;
        private JsonObject _p;
        private List<string> _errors = new List<string>();
        private string _view = "engine";
        private string _tab = "product";
        private CancellationTokenSource _cts;
        private readonly DispatcherTimer _saveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(600) };
        private bool _saving, _savePending;

        private readonly ContentControl _main = new ContentControl { IsTabStop = false, Focusable = false };
        private readonly StackPanel _left = new StackPanel { Margin = new Thickness(14, 16, 14, 16) };
        private readonly TextBlock _projectChip = new TextBlock { FontSize = 13, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        private readonly TextBlock _savedText = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
        private readonly ContentControl _errorHost = new ContentControl { IsTabStop = false, Focusable = false };
        private readonly TextBox _log = new TextBox { IsReadOnly = true, TextWrapping = TextWrapping.NoWrap, Height = 220, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto };

        /// <summary>For the self-test: finished once the engine search and the first view are done.</summary>
        internal TaskCompletionSource<bool> Ready { get; } = new TaskCompletionSource<bool>();
        internal InstallerEngineInfo Engine => _engine;
        internal string ProjectFile => _file;
        internal JsonObject Project => _p;
        internal string View => _view;

        /// <summary>For captures: shows one view and project tab.</summary>
        internal void ShowForCapture(string view, string tab = null)
        {
            _view = view; if (tab != null) _tab = tab;
            RenderLeft(); Render();
        }

        public InstallerBuilderWindow()
        {
            Title = "Installer builder";
            Width = Math.Min(1280, Ui.WorkArea.Width - 40); Height = Math.Min(860, Ui.WorkArea.Height - 40);
            MinWidth = 720; MinHeight = 480;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Ui.Res("B.Window");
            AutomationProperties.SetName(this, "Installer builder");
            SourceInitialized += (a, b) => Native.ApplyDarkChrome(this);
            _projectChip.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            _savedText.SetResourceReference(TextBlock.ForegroundProperty, "B.TextSoft");
            _log.Style = Ui.Style("Input.Multi");
            _log.FontFamily = Ui.Font("F.Mono");
            AutomationProperties.SetName(_log, "Build log");
            _saveTimer.Tick += async (s, e) => { _saveTimer.Stop(); await SaveNow(); };
            Content = Build();
            Loaded += async (s, e) => await Start();
            Closing += (s, e) => { _cts?.Cancel(); };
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
            sp.Children.Add(l);
            sp.Children.Add(field);
            if (hint != null) sp.Children.Add(DialogParts.Hint(hint));
            return sp;
        }

        private static FrameworkElement Row(params UIElement[] items)
        {
            var w = new WrapPanel { Margin = new Thickness(0, 4, 0, 8) };
            foreach (var i in items) { if (i is FrameworkElement f && f.Margin == default) f.Margin = new Thickness(0, 0, 8, 8); w.Children.Add(i); }
            return w;
        }

        private FrameworkElement Build()
        {
            var root = new DockPanel();
            var bar = new Border { Padding = new Thickness(16, 10, 12, 10), BorderThickness = new Thickness(0, 0, 0, 1) };
            bar.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            bar.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            DockPanel.SetDock(bar, Dock.Top);
            var top = new WrapPanel();
            var name = Text("Installer builder", 15, "B.Text", FontWeights.Medium);
            name.VerticalAlignment = VerticalAlignment.Center; name.Margin = new Thickness(0, 0, 14, 0);
            top.Children.Add(name);
            top.Children.Add(_projectChip);
            top.Children.Add(_savedText);
            bar.Child = top;
            root.Children.Add(bar);

            var leftBox = new Border { Child = new ScrollViewer { Content = _left, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false } };
            leftBox.SetResourceReference(Border.BackgroundProperty, "B.Surface");
            var mainBox = new Border { Child = _main, Padding = new Thickness(22, 18, 22, 22) };
            root.Children.Add(new Panes(0, (leftBox, 230, 0.32), (mainBox, 420, 1)));
            return root;
        }

        private async Task Start()
        {
            _main.Content = Text(L.T("Looking for Installer Studio on this computer…"), 13, "B.TextSoft");
            await Refresh();
            var last = Settings.Current.InstallerLastProject;
            if (_engine != null && !string.IsNullOrEmpty(last) && File.Exists(last)) await OpenProject(last, "project");
            Ready.TrySetResult(true);
        }

        /// <summary>Finds the engine again and reads its toolchains and languages.</summary>
        private async Task Refresh()
        {
            _engine = await Task.Run(InstallerEngine.Find);
            if (_engine != null)
            {
                try
                {
                    var tools = await InstallerEngine.RunAsync(_engine, "tools");
                    _catalog = tools.GetProperty("catalog").EnumerateArray().Select(x => x.Clone()).ToList();
                    var langs = await InstallerEngine.RunAsync(_engine, "languages");
                    _languages = langs.GetProperty("languages").EnumerateArray().Select(x => (x.GetProperty("id").GetString(), x.GetProperty("name").GetString())).ToList();
                }
                catch (Exception ex)
                {
                    _catalog = new List<JsonElement>();
                    _engineProblem = ex.Message;
                }
            }
            RenderLeft();
            Render();
        }

        private string _engineProblem;

        private void RenderLeft()
        {
            _left.Children.Clear();
            bool ok = _engine != null;
            Button Act(string label, string icon, Func<Task> run, string style = "Btn.Ghost")
            {
                var b = Ui.Button(label, async () => await Guard(run), style, icon);
                b.HorizontalAlignment = HorizontalAlignment.Stretch; b.HorizontalContentAlignment = HorizontalAlignment.Left;
                b.Margin = new Thickness(0, 0, 0, 6); b.IsEnabled = ok;
                _left.Children.Add(b);
                return b;
            }
            Act("New from a folder…", Icons.Plus, NewFromFolder, "Btn.Accent");
            Act("New from one program…", Icons.Code, NewFromProgram);
            Act("Convert an installer…", Icons.Wand, Convert);
            Act("Open a project…", Icons.Folder, OpenProjectDialog);
            var nav = Caption("This window");
            _left.Children.Add(nav);
            foreach (var (id, label, icon) in new[] { ("engine", "Engine and toolchains", Icons.Gear), ("project", "Project", Icons.Pencil), ("build", "Build and test", Icons.Bolt) })
            {
                var v = id;
                var b = Ui.Button(label, () => { _view = v; Render(); }, _view == id ? "Btn.Accent" : "Btn.Row", icon);
                b.HorizontalAlignment = HorizontalAlignment.Stretch; b.HorizontalContentAlignment = HorizontalAlignment.Left;
                b.Margin = new Thickness(0, 0, 0, 4);
                b.IsEnabled = id == "engine" || (ok && _p != null);
                AutomationProperties.SetName(b, L.T(label) + (_view == id ? ", " + L.T("open") : ""));
                _left.Children.Add(b);
            }
            var recent = InstallerProjects.Recent();
            if (recent.Count > 0)
            {
                _left.Children.Add(Caption("Recent"));
                foreach (var f in recent.Take(8))
                {
                    var file = f;
                    var b = Ui.Button(Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(f)), async () => await Guard(() => OpenProject(file, "project")),
                        string.Equals(f, _file, StringComparison.OrdinalIgnoreCase) ? "Btn.Accent" : "Btn.Row", Icons.Box);
                    b.HorizontalAlignment = HorizontalAlignment.Stretch; b.HorizontalContentAlignment = HorizontalAlignment.Left;
                    b.Margin = new Thickness(0, 0, 0, 4); b.IsEnabled = ok; b.ToolTip = f;
                    L.SetLiteral(b, true);
                    _left.Children.Add(b);
                }
            }
        }

        private void Render()
        {
            _projectChip.Text = _p == null ? "" : InstallerProjects.Str(_p, "name") + " · " + InstallerProjects.Str(_p, "version");
            L.SetLiteral(_projectChip, true);
            if (_engine == null) { _main.Content = MissingEngine(); return; }
            if (_view == "project" && _p != null) _main.Content = ProjectView();
            else if (_view == "build" && _p != null) _main.Content = BuildView();
            else if (_view == "convert") _main.Content = ConvertView();
            else _main.Content = EngineView();
        }

        /// <summary>Runs one action, showing the engine's words when it refuses instead of letting the window fall over.</summary>
        private async Task Guard(Func<Task> run)
        {
            try { await run(); }
            catch (OperationCanceledException) { Say(L.T("Stopped.")); }
            catch (Exception ex) { Problem(ex.Message); }
        }

        private void Say(string text) { _savedText.Text = text; }

        private void Problem(string text)
        {
            var sp = new StackPanel();
            sp.Children.Add(DialogParts.Banner(Icons.Warn, text, "amber"));
            _errorHost.Content = sp;
            if (!(_main.Content is FrameworkElement f && IsAncestor(f, _errorHost))) _main.Content = Scroll(Stack(_errorHost, _main.Content as UIElement));
        }

        private static bool IsAncestor(DependencyObject root, DependencyObject child)
        {
            for (var d = child; d != null; d = LogicalTreeHelper.GetParent(d)) if (d == root) return true;
            return false;
        }

        /// <summary>Takes a long-lived element out of the view it was last shown in, so a new view can hold it.</summary>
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

        private static StackPanel Stack(params UIElement[] items)
        {
            var sp = new StackPanel();
            foreach (var i in items) if (i != null) { if (i is FrameworkElement f) Own(f); sp.Children.Add(i); }
            return sp;
        }

        private static ScrollViewer Scroll(UIElement content) => new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false };

        // -------------------------------------------------------------- engine

        private FrameworkElement MissingEngine()
        {
            var sp = new StackPanel { MaxWidth = 760, HorizontalAlignment = HorizontalAlignment.Left };
            sp.Children.Add(Text("Installer Studio is not installed on this computer", 20));
            var d = Text("The installer builder runs Installer Studio's own engine, so the installers it builds are exactly the ones Installer Studio builds. Install Installer Studio, then check again, or point to a copy you keep somewhere else. Monitoring Tools never downloads it or carries a copy.", 13.5, "B.TextSoft");
            d.Margin = new Thickness(0, 8, 0, 14);
            sp.Children.Add(d);
            var choose = Ui.Button("Choose InstallerStudio.exe…", ChooseEngine, "Btn.Accent", Icons.Folder);
            var again = Ui.Button("Check again", async () => await Refresh(), "Btn.Ghost", Icons.Restart);
            sp.Children.Add(Row(choose, again));
            sp.Children.Add(DialogParts.Hint(L.T("Looked in: ") + InstallerEngine.SquirrelRoot + (string.IsNullOrEmpty(Settings.Current.InstallerStudioPath) ? "" : " · " + Settings.Current.InstallerStudioPath)));
            return Scroll(sp);
        }

        private void ChooseEngine()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Title = L.T("Choose InstallerStudio.exe"), Filter = "InstallerStudio.exe|InstallerStudio.exe|Programs (*.exe)|*.exe" };
            if (dlg.ShowDialog(this) != true) return;
            var e = InstallerEngine.FromExe(dlg.FileName, "the program you chose");
            if (e == null) { Problem(L.T("That program is not Installer Studio: its engine was not found beside it.")); return; }
            Settings.Current.InstallerStudioPath = e.Exe;
            Settings.Save();
            _ = Refresh();
        }

        private FrameworkElement EngineView()
        {
            var sp = new StackPanel();
            sp.Children.Add(Own(_errorHost));
            var head = new StackPanel();
            head.Children.Add(Text(string.Format(L.T("Installer Studio {0} is ready"), _engine.Version), 18, "B.Text", FontWeights.Medium));
            var path = Text(_engine.Exe, 12, "B.TextSoft"); path.FontFamily = Ui.Font("F.Mono"); L.SetLiteral(path, true);
            head.Children.Add(path);
            head.Children.Add(Text(string.Format(L.T("Found by {0}."), L.T(_engine.FoundBy)), 12, "B.TextMute"));
            sp.Children.Add(Card(head));
            if (_engineProblem != null) sp.Children.Add(DialogParts.Banner(Icons.Warn, L.T("The engine did not answer: ") + _engineProblem, "amber"));
            sp.Children.Add(Row(Ui.Button("Check again", async () => { _engineProblem = null; await Refresh(); }, "Btn.Ghost", Icons.Restart),
                                Ui.Button("Open Installer Studio", () => Launch(_engine.Exe), "Btn.Ghost", Icons.Globe),
                                Ui.Button("Choose another copy…", ChooseEngine, "Btn.Ghost", Icons.Folder)));
            sp.Children.Add(Caption("Toolchains"));
            sp.Children.Add(DialogParts.Hint(L.T("Each download is checked against its pinned SHA-256 and installed for you only, with no administrator prompt.")));
            var list = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            foreach (var t in _catalog) list.Children.Add(ToolRow(t));
            sp.Children.Add(list);
            int missing = _catalog.Count(t => !t.GetProperty("ready").GetBoolean());
            if (missing > 0)
            {
                var getAll = Ui.Button(string.Format(L.T(missing == 1 ? "Get the {0} missing tool" : "Get the {0} missing tools"), missing), async () => await Guard(() => Acquire(null)), "Btn.Accent", Icons.Download);
                getAll.IsEnabled = _cts == null;
                sp.Children.Add(Row(getAll));
            }
            else sp.Children.Add(DialogParts.Banner(Icons.Check, L.T("Every toolchain is ready."), "mint"));
            sp.Children.Add(Own(_acquireProgress));
            return Scroll(sp);
        }

        private readonly StackPanel _acquireProgress = new StackPanel { Margin = new Thickness(0, 8, 0, 0) };

        private static Border Card(UIElement child)
        {
            var b = new Border { Child = child, CornerRadius = new CornerRadius(16), Padding = new Thickness(16, 14, 16, 14), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 0, 10) };
            b.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            b.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            return b;
        }

        private FrameworkElement ToolRow(JsonElement t)
        {
            bool ready = t.GetProperty("ready").GetBoolean();
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var left = new StackPanel();
            var title = Text(t.GetProperty("name").GetString() + " " + t.GetProperty("version").GetString(), 14, "B.Text", FontWeights.Medium); L.SetLiteral(title, true);
            left.Children.Add(title);
            left.Children.Add(Text(t.GetProperty("purpose").GetString(), 12.5, "B.TextSoft"));
            foreach (var s in t.GetProperty("sources").EnumerateArray())
            {
                var sha = s.GetProperty("sha256").GetString() ?? "";
                var line = Text(s.GetProperty("host").GetString() + " · " + s.GetProperty("file").GetString() + (sha.Length > 0 ? " · sha256 " + sha.Substring(0, Math.Min(16, sha.Length)) + "…" : ""), 11.5, "B.TextMute");
                line.FontFamily = Ui.Font("F.Mono"); L.SetLiteral(line, true);
                left.Children.Add(line);
            }
            g.Children.Add(left);
            var right = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
            right.Children.Add(DialogParts.Pill(L.T(ready ? "Ready" : "Missing"), ready ? "mint" : "amber"));
            if (!ready)
            {
                var step = t.GetProperty("step").GetString();
                var get = Ui.Button("Get", async () => await Guard(() => Acquire(step)), "Btn.Ghost", Icons.Download);
                get.Margin = new Thickness(0, 6, 0, 0); get.IsEnabled = _cts == null;
                AutomationProperties.SetName(get, L.T("Get") + " " + t.GetProperty("name").GetString());
                right.Children.Add(get);
            }
            Grid.SetColumn(right, 1); g.Children.Add(right);
            return Card(g);
        }

        private async Task Acquire(string step)
        {
            _cts = new CancellationTokenSource();
            _view = "engine"; Render();
            _acquireProgress.Children.Clear();
            var now = Text(L.T("Starting…"), 12.5, "B.TextSoft"); L.SetLiteral(now, true);
            var bar = DialogParts.Bar();
            var cancel = Ui.Button("Cancel", () => _cts?.Cancel(), "Btn.Ghost");
            _acquireProgress.Children.Add(now); _acquireProgress.Children.Add(bar); _acquireProgress.Children.Add(Row(cancel));
            try
            {
                await InstallerEngine.RunAsync(_engine, "acquire", step == null ? null : new[] { step }, onLine: l => Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (l.Type == "progress")
                    {
                        long got = l.Number("got"), total = l.Number("total");
                        bar.Value = total > 0 ? got * 1000.0 / total : 0;
                        now.Text = l.Text("file") + " · " + Ui.Bytes(got) + (total > 0 ? " / " + Ui.Bytes(total) : "");
                    }
                    else if (l.Text("line") is string line) now.Text = line;
                })), ct: _cts.Token);
            }
            finally { _cts?.Dispose(); _cts = null; }
            await Refresh();
        }

        private static void Launch(string exe)
        {
            try { Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true }); } catch { }
        }

        // -------------------------------------------------------------- projects

        private async Task NewFromFolder()
        {
            var dlg = new Microsoft.Win32.OpenFolderDialog { Title = L.T("Choose the app's folder") };
            if (dlg.ShowDialog(this) != true) return;
            Say(L.T("Making the project…"));
            var file = await InstallerProjects.NewFromFolderAsync(_engine, dlg.FolderName);
            await OpenProject(file, "project");
        }

        private async Task NewFromProgram()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Title = L.T("Choose the program"), Filter = "Programs (*.exe)|*.exe" };
            if (dlg.ShowDialog(this) != true) return;
            Say(L.T("Making the project…"));
            var file = await InstallerProjects.NewFromProgramAsync(_engine, dlg.FileName);
            await OpenProject(file, "project");
        }

        private async Task OpenProjectDialog()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Title = L.T("Open an installer project"), Filter = "Installer projects (*.isproj.json)|*.isproj.json|JSON (*.json)|*.json" };
            if (dlg.ShowDialog(this) != true) return;
            await OpenProject(dlg.FileName, "project");
        }

        internal async Task OpenProject(string file, string view)
        {
            var (p, errors) = await InstallerProjects.LoadAsync(_engine, file);
            _file = file; _p = p; _errors = errors; _view = view; _tab = "product";
            InstallerProjects.Remember(file);
            Settings.Save();
            _errorHost.Content = null;
            Say(L.T("Opened."));
            RenderLeft(); Render();
            _ = ExpandPayload();
        }

        /// <summary>Marks the project changed; it is saved through the engine a moment after the last change.</summary>
        private void Changed()
        {
            Say(L.T("Saving…"));
            _saveTimer.Stop(); _saveTimer.Start();
        }

        internal async Task SaveNow()
        {
            if (_p == null || _file == null) return;
            if (_saving) { _savePending = true; return; }
            _saving = true;
            try
            {
                var (_, errors) = await InstallerProjects.SaveAsync(_engine, _file, _p);
                _errors = errors;
                Say(errors.Count == 0 ? L.T("Saved.") : string.Format(L.T("Saved, with {0} to fix before building."), errors.Count));
                ShowErrors();
                _projectChip.Text = InstallerProjects.Str(_p, "name") + " · " + InstallerProjects.Str(_p, "version");
            }
            catch (Exception ex) { Problem(L.T("Not saved: ") + ex.Message); }
            finally { _saving = false; }
            if (_savePending) { _savePending = false; await SaveNow(); }
        }

        private void ShowErrors()
        {
            if (_errors.Count == 0) { _errorHost.Content = null; return; }
            var sp = new StackPanel();
            var head = Text(string.Format(L.T("{0} to fix before building"), _errors.Count), 13.5, "B.Text", FontWeights.Medium);
            sp.Children.Add(head);
            foreach (var e in _errors) { var t = Text("•  " + e, 12.5, "B.TextSoft"); L.SetLiteral(t, true); sp.Children.Add(t); }
            var b = new Border { Child = sp, CornerRadius = new CornerRadius(16), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 12) };
            b.SetResourceReference(Border.BackgroundProperty, "B.AmberWash");
            _errorHost.Content = b;
        }
    }
}
