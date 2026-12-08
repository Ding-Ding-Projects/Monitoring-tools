using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MonitoringTools.Core;
using MonitoringTools.Core.WebStudio;
using MonitoringTools.UI.Dialogs;

namespace MonitoringTools.UI.WebStudio
{
    /// <summary>
    /// The web studio: build a web app or site by dragging elements onto a page, configure every element in the
    /// inspector, preview it in the browser and deploy it in one click. The window has four parts: the top bar, the left
    /// panel (Elements, Layers, Pages), the canvas and the inspector. Every change goes through <see cref="Change"/>, which
    /// records it for undo, saves the project shortly after and refreshes the canvas, the layers and the preview.
    /// </summary>
    public sealed partial class WebStudioWindow : Window
    {
        private static WebStudioWindow _open;

        /// <summary>Opens the studio, or brings the open one forward.</summary>
        public static void Open()
        {
            if (_open != null) { if (_open.WindowState == WindowState.Minimized) _open.WindowState = WindowState.Normal; _open.Activate(); return; }
            _open = new WebStudioWindow();
            _open.Closed += (s, e) => _open = null;
            _open.Show();
            _open.Activate();
        }

        /// <summary>
        /// Opens the studio for the project site's "Open in Monitoring Tools": offers to import the project file the page
        /// just saved in Downloads, as a new project. With no recent file it says where to look instead.
        /// </summary>
        internal static void OpenFromSite(FileInfo file)
        {
            Open();
            var w = _open;
            if (w == null) return;
            if (file == null)
            {
                w._statusAction.Text = Core.Language.T("The project site asked to open a project, but there is no site.project.json from the last 15 minutes in your Downloads folder. Choose Import a project file… in the Projects menu to pick it.");
                return;
            }
            var ago = DateTime.UtcNow - file.LastWriteTimeUtc;
            var when = ago.TotalMinutes < 1 ? Core.Language.T("less than a minute ago") : string.Format(Core.Language.T("{0} minutes ago"), (int)Math.Round(ago.TotalMinutes));
            var dlg = new ConfirmWindow(Core.Language.T("Import the project from the project site?"),
                string.Format(Core.Language.T("{0} was saved in your Downloads folder {1}. It opens as a new project; nothing you already have is replaced."), file.FullName, when),
                Core.Language.T("Import")) { Owner = w };
            var go = false;
            dlg.Confirmed += _ => go = true;
            dlg.ShowDialog();
            if (go) w.ImportFrom(file.FullName);
        }

        internal const string NewFormat = "MonitoringTools.WebStudio.New", MoveFormat = "MonitoringTools.WebStudio.Move";

        private SiteProject _p;
        private SitePage _page;
        private string _sel;
        private string _bp = Breakpoints.Desktop;
        private string _leftTab = "elements";
        private string _inspTab = "content";
        private readonly SiteHistory _history = new SiteHistory();
        private readonly SitePreviewServer _preview = new SitePreviewServer();
        private readonly DispatcherTimer _saveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
        private readonly HashSet<string> _collapsed = new HashSet<string>(StringComparer.Ordinal);

        private readonly ContentControl _leftHost = new ContentControl { IsTabStop = false, Focusable = false };
        private readonly ContentControl _inspectorHost = new ContentControl { IsTabStop = false, Focusable = false };
        private readonly WrapPanel _leftTabs = new WrapPanel { Margin = new Thickness(10, 10, 10, 6) };
        private readonly TextBlock _projectText = new TextBlock { FontSize = 13, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        private readonly TextBlock _savedText = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 10, 0), TextWrapping = TextWrapping.Wrap };
        private readonly TextBlock _statusLeft = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        private readonly TextBlock _statusAction = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(18, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
        private readonly TextBlock _crumb = new TextBlock { FontSize = 12.5, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        private readonly TextBlock _dropHint = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
        private Segmented _bpSeg;
        private Button _undoBtn, _redoBtn;
        private Grid _body;

        private static string LastFile => Path.Combine(SiteStore.Root, "last-project.txt");

        public WebStudioWindow()
        {
            Title = "Web studio";
            Width = Math.Min(1400, Ui.WorkArea.Width - 40); Height = Math.Min(900, Ui.WorkArea.Height - 40);
            MinWidth = Math.Min(720, Ui.WorkArea.Width - 40); MinHeight = Math.Min(520, Ui.WorkArea.Height - 40);
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Ui.Res("B.Window");
            AutomationProperties.SetName(this, "Web studio");
            SourceInitialized += (a, b) => Native.ApplyDarkChrome(this);
            foreach (var t in new[] { _projectText, _crumb }) t.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            foreach (var t in new[] { _savedText, _statusLeft, _statusAction, _dropHint }) t.SetResourceReference(TextBlock.ForegroundProperty, "B.TextSoft");

            _p = OpenLast();
            Content = BuildShell();
            Load(_p, "Opened " + _p.Title);

            _saveTimer.Tick += (s, e) => { _saveTimer.Stop(); SaveNow(); };
            PreviewKeyDown += OnKey;
            SizeChanged += (s, e) => FitColumns();
            Closing += (s, e) => { _saveTimer.Stop(); SaveNow(); _preview.Dispose(); };
            ElementMenu.Attach(this);
        }

        private static SiteProject OpenLast()
        {
            try
            {
                if (File.Exists(LastFile))
                {
                    var p = SiteStore.Load(File.ReadAllText(LastFile).Trim());
                    if (p != null) return p;
                }
                var first = SiteStore.List().FirstOrDefault();
                if (first != null) { var p = SiteStore.Load(first); if (p != null) return p; }
            }
            catch { }
            var sample = SiteStore.Sample(SiteStore.NewName("harbour-cafe"));
            try { SiteStore.Save(sample); } catch { }
            return sample;
        }

        // -------------------------------------------------------------- shell

        private FrameworkElement BuildShell()
        {
            var root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // top bar
            var bar = new WrapPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 8, 10, 8) };
            var logo = Ui.IconChip(Icons.Globe, Ui.Res("B.MintInk"), Ui.Res("B.Mint"), 32, 18);
            logo.Margin = new Thickness(0, 0, 10, 8);
            bar.Children.Add(logo);
            var title = new TextBlock { Text = "Web studio", FontSize = 16, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 8) };
            title.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            bar.Children.Add(title);
            var projBtn = new Button { Style = Ui.Style("Btn.Chip"), Content = _projectText, Margin = new Thickness(0, 0, 0, 8), ToolTip = "Projects: new, open, sample, import" };
            Ui.LetGrow(projBtn);
            AutomationProperties.SetName(projBtn, "Projects");
            projBtn.Click += (s, e) => ProjectMenu(projBtn);
            bar.Children.Add(projBtn);
            _savedText.Margin = new Thickness(10, 0, 16, 8);
            bar.Children.Add(_savedText);
            _undoBtn = IconButton(Icons.Restart, "Undo (Ctrl+Z)", Undo, flip: true);
            _redoBtn = IconButton(Icons.Restart, "Redo (Ctrl+Y)", Redo);
            bar.Children.Add(_undoBtn); bar.Children.Add(_redoBtn);
            _bpSeg = new Segmented("Breakpoint", new[] { new Choice(Breakpoints.Desktop, "Desktop 1280"), new Choice(Breakpoints.Tablet, "Tablet 768"), new Choice(Breakpoints.Phone, "Phone 390") }, _bp)
            { Margin = new Thickness(8, 0, 8, 8), VerticalAlignment = VerticalAlignment.Center };
            _bpSeg.Changed += id => { _bp = id; RenderCanvas(); RenderInspector(); };
            bar.Children.Add(_bpSeg);
            var preview = Ui.Button("Preview", PreviewInBrowser, "Btn.Ghost", Icons.Play);
            preview.ToolTip = "Opens the real pages in your browser, served from this computer only.";
            bar.Children.Add(preview);
            bar.Children.Add(Ui.Button("Export", Export, "Btn.Ghost", Icons.Folder));
            var deploy = Ui.Button("Deploy", OpenDeploy, "Btn.Accent", Icons.Bolt);
            bar.Children.Add(deploy);
            var barBorder = new Border { Child = bar, BorderThickness = new Thickness(0, 0, 0, 1) };
            barBorder.SetResourceReference(Border.BackgroundProperty, "B.Raised");
            barBorder.SetResourceReference(Border.BorderBrushProperty, "B.Line");
            root.Children.Add(barBorder);

            // body: left panel | canvas | inspector, with splitters
            _body = new Grid();
            _body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(284), MinWidth = 200 });
            _body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 240 });
            _body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(340), MinWidth = 260 });

            var left = new DockPanel();
            DockPanel.SetDock(_leftTabs, Dock.Top);
            left.Children.Add(_leftTabs);
            left.Children.Add(_leftHost);
            var leftBorder = new Border { Child = left };
            leftBorder.SetResourceReference(Border.BackgroundProperty, "B.Surface");
            Grid.SetColumn(leftBorder, 0); _body.Children.Add(leftBorder);

            _body.Children.Add(Splitter(1));
            var canvas = BuildCanvasArea();
            Grid.SetColumn(canvas, 2); _body.Children.Add(canvas);
            _body.Children.Add(Splitter(3));

            var inspBorder = new Border { Child = _inspectorHost };
            inspBorder.SetResourceReference(Border.BackgroundProperty, "B.Surface");
            Grid.SetColumn(inspBorder, 4); _body.Children.Add(inspBorder);
            Grid.SetRow(_body, 1); root.Children.Add(_body);

            // status bar
            var status = new WrapPanel { Margin = new Thickness(14, 6, 14, 6) };
            status.Children.Add(_statusLeft);
            status.Children.Add(_statusAction);
            var keys = new TextBlock { Text = "Ctrl+Z undo · Ctrl+Y redo · Ctrl+D duplicate · Del remove · Ctrl+S save · Esc select the page", FontSize = 12, Margin = new Thickness(18, 0, 0, 0), TextWrapping = TextWrapping.Wrap };
            keys.SetResourceReference(TextBlock.ForegroundProperty, "B.TextMute");
            status.Children.Add(keys);
            var statusBorder = new Border { Child = status, BorderThickness = new Thickness(0, 1, 0, 0) };
            statusBorder.SetResourceReference(Border.BackgroundProperty, "B.Raised");
            statusBorder.SetResourceReference(Border.BorderBrushProperty, "B.Line");
            Grid.SetRow(statusBorder, 2); root.Children.Add(statusBorder);
            return root;
        }

        private static GridSplitter Splitter(int column)
        {
            var g = new GridSplitter { Width = 5, HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch, ResizeBehavior = GridResizeBehavior.PreviousAndNext, Focusable = false, ToolTip = "Drag to resize" };
            g.SetResourceReference(Control.BackgroundProperty, "B.Line");
            Grid.SetColumn(g, column);
            return g;
        }

        private bool _compactInspector;

        /// <summary>
        /// Shares the width between the panels and the canvas. In a small window, or with large text or display scaling, the
        /// side panels narrow and the canvas may shrink further, so the three always fit and nothing is cut at the edge. In a
        /// short window the inspector's header scrolls with its settings.
        /// </summary>
        private void FitColumns()
        {
            if (_body == null || ActualWidth <= 0) return;
            // Text size scales the whole window's layout, so the room the panels really have is the width divided by it.
            double w = ActualWidth / Appearance.TextScale;
            double left = w >= 1180 ? 284 : w >= 960 ? 232 : 196;
            double insp = w >= 1180 ? 340 : w >= 960 ? 290 : 262;
            _body.ColumnDefinitions[0].MinWidth = Math.Min(200, left);
            _body.ColumnDefinitions[0].Width = new GridLength(left);
            _body.ColumnDefinitions[2].MinWidth = w >= 960 ? 240 : 160;
            _body.ColumnDefinitions[4].MinWidth = Math.Min(260, insp);
            _body.ColumnDefinitions[4].Width = new GridLength(insp);
            bool compact = ActualHeight > 0 && ActualHeight / Appearance.TextScale < 760;
            if (compact != _compactInspector) { _compactInspector = compact; RenderInspector(); }
        }

        private static Button IconButton(string icon, string name, Action click, bool flip = false)
        {
            var path = Ui.Icon(icon, Ui.Res("B.TextSoft"), 18);
            if (flip) { path.RenderTransformOrigin = new Point(0.5, 0.5); path.RenderTransform = new ScaleTransform(-1, 1); }
            var b = new Button { Style = Ui.Style("Btn.Icon"), Content = path, ToolTip = name, Margin = new Thickness(0, 0, 2, 8) };
            AutomationProperties.SetName(b, name);
            b.Click += (s, e) => click();
            return b;
        }

        // -------------------------------------------------------------- project and changes

        private void Load(SiteProject p, string label)
        {
            _p = p;
            _page = _p.Pages.FirstOrDefault(x => x == _page) ?? _p.Pages[0];
            if (_sel != null && _p.Find(_sel).Element == null) _sel = null;
            _history.Push(_p, label);
            try { File.WriteAllText(LastFile, _p.Name); } catch { }
            RenderAll();
        }

        /// <summary>The one way the project changes: apply the edit, record it for undo, save soon, refresh.</summary>
        internal void Change(string label, Action edit, bool rebuildInspector = false)
        {
            if (_page != null) { var keep = _page.Name; edit(); _page = _p.Pages.FirstOrDefault(x => x.Name == keep) ?? _page; } else edit();
            _history.Push(_p, label);
            _saveTimer.Stop(); _saveTimer.Start();
            _savedText.Text = Core.Language.T("Saving…");
            RenderCanvas(); RenderLeft(); RenderStatus();
            if (rebuildInspector) RenderInspector();
            if (_preview.Running) _preview.Update(_p);
        }

        private void SaveNow()
        {
            try { SiteStore.Save(_p); _savedText.Text = string.Format(Core.Language.T("Saved · version {0}"), _p.Version); }
            catch (Exception ex) { _savedText.Text = Core.Language.T("Not saved: ") + ex.Message; }
        }

        private void Undo()
        {
            var p = _history.Undo();
            if (p == null) return;
            var page = _page?.Name; _p = p; _page = _p.Pages.FirstOrDefault(x => x.Name == page) ?? _p.Pages[0];
            if (_sel != null && _p.Find(_sel).Element == null) _sel = null;
            _saveTimer.Stop(); _saveTimer.Start();
            RenderAll();
        }

        private void Redo()
        {
            var p = _history.Redo();
            if (p == null) return;
            var page = _page?.Name; _p = p; _page = _p.Pages.FirstOrDefault(x => x.Name == page) ?? _p.Pages[0];
            if (_sel != null && _p.Find(_sel).Element == null) _sel = null;
            _saveTimer.Stop(); _saveTimer.Start();
            RenderAll();
        }

        private void RenderAll()
        {
            _projectText.Text = _p.Title + "  ·  " + _p.Name;
            _savedText.Text = string.Format(Core.Language.T("Saved · version {0}"), _p.Version);
            RenderLeft(); RenderCanvas(); RenderInspector(); RenderStatus();
        }

        private void RenderStatus()
        {
            int n = _page.Root.Walk().Count() - 1;
            _statusLeft.Text = string.Format(Core.Language.T(n == 1 ? "{0} element on {1}" : "{0} elements on {1}"), n, _page.Name);
            _statusAction.Text = _history.LastLabel;
            if (_undoBtn != null) { _undoBtn.IsEnabled = _history.CanUndo; _redoBtn.IsEnabled = _history.CanRedo; }
            var sel = _sel == null ? null : _p.Find(_sel).Element;
            _crumb.Text = sel == null ? _page.Name : _page.Name + "  ›  " + string.Join("  ›  ", PathTo(sel).Select(x => x.Name));
        }

        private IEnumerable<SiteElement> PathTo(SiteElement e)
        {
            var chain = new List<SiteElement>();
            var cur = e;
            while (cur != null && cur != _page.Root) { chain.Insert(0, cur); cur = _page.Root.ParentOf(cur.Id); }
            return chain;
        }

        /// <summary>For captures and the surface sweep: the open project, and a way to show one panel, section and width.</summary>
        internal SiteProject Project => _p;
        internal void ShowForCapture(string leftTab = null, string inspectorTab = null, string breakpoint = null)
        {
            if (leftTab != null) _leftTab = leftTab;
            if (inspectorTab != null) _inspTab = inspectorTab;
            if (breakpoint != null) { _bp = breakpoint; _bpSeg?.Select(breakpoint, raise: false); }
            RenderCanvas(); RenderLeft(); RenderInspector(); RenderStatus();
        }

        internal void Select(string id)
        {
            if (_sel == id) return;
            _sel = id;
            RenderCanvas(); RenderLeft(); RenderInspector(); RenderStatus();
        }

        // -------------------------------------------------------------- structure edits

        /// <summary>Where a new element goes: into the selected container, after the selected element, or at the end of the page.</summary>
        private (SiteElement Parent, int Index) InsertPoint()
        {
            var sel = _sel == null ? null : _page.Root.Walk().FirstOrDefault(x => x.Id == _sel);
            if (sel == null) return (_page.Root, _page.Root.Children.Count);
            if (ElementCatalog.IsContainer(sel.Type)) return (sel, sel.Children.Count);
            var parent = _page.Root.ParentOf(sel.Id) ?? _page.Root;
            return (parent, parent.Children.IndexOf(sel) + 1);
        }

        internal void AddElement(string type, SiteElement parent = null, int index = -1)
        {
            var kind = ElementCatalog.Get(type);
            if (kind == null) return;
            var e = SiteElement.New(type);
            if (parent == null) { var ip = InsertPoint(); parent = ip.Parent; index = ip.Index; }
            Change("Added " + kind.Label, () => parent.Children.Insert(Math.Max(0, Math.Min(index < 0 ? parent.Children.Count : index, parent.Children.Count)), e));
            Select(e.Id);
            RenderInspector();
        }

        /// <summary>Moves an element to a new parent and position. Refuses to move an element into itself or its own children.</summary>
        internal bool MoveElement(string id, SiteElement parent, int index)
        {
            var e = _page.Root.Walk().FirstOrDefault(x => x.Id == id);
            if (e == null || e.Locked || e.Contains(parent.Id)) return false;
            var from = _page.Root.ParentOf(id);
            if (from == null) return false;
            Change("Moved " + e.Name, () =>
            {
                int old = from.Children.IndexOf(e);
                from.Children.RemoveAt(old);
                if (from == parent && old < index) index--;
                parent.Children.Insert(Math.Max(0, Math.Min(index, parent.Children.Count)), e);
            });
            return true;
        }

        private void DeleteSelected()
        {
            var e = _sel == null ? null : _page.Root.Walk().FirstOrDefault(x => x.Id == _sel);
            if (e == null || e == _page.Root) return;
            if (e.Locked) { _statusAction.Text = Core.Language.T("That element is locked. Unlock it in the inspector first."); return; }
            var parent = _page.Root.ParentOf(e.Id);
            Change("Removed " + e.Name, () => parent.Children.Remove(e));
            _sel = null; RenderInspector(); RenderCanvas(); RenderLeft(); RenderStatus();
        }

        private void DuplicateSelected()
        {
            var e = _sel == null ? null : _page.Root.Walk().FirstOrDefault(x => x.Id == _sel);
            if (e == null || e == _page.Root) return;
            var parent = _page.Root.ParentOf(e.Id);
            var copy = e.CopyWithNewIds();
            Change("Duplicated " + e.Name, () => parent.Children.Insert(parent.Children.IndexOf(e) + 1, copy));
            Select(copy.Id);
        }

        private void OnKey(object sender, KeyEventArgs e)
        {
            bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) != 0, shift = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;
            bool typing = Keyboard.FocusedElement is TextBox;
            if (ctrl && e.Key == Key.Z && !typing) { e.Handled = true; if (shift) Redo(); else Undo(); }
            else if (ctrl && e.Key == Key.Y && !typing) { e.Handled = true; Redo(); }
            else if (ctrl && e.Key == Key.S) { e.Handled = true; SaveNow(); }
            else if (ctrl && e.Key == Key.D && !typing) { e.Handled = true; DuplicateSelected(); }
            else if (e.Key == Key.Delete && !typing) { e.Handled = true; DeleteSelected(); }
            else if (e.Key == Key.Escape && !typing && _sel != null) { e.Handled = true; Select(null); }
        }

        // -------------------------------------------------------------- projects

        private void ProjectMenu(FrameworkElement anchor)
        {
            var m = new ContextMenu { PlacementTarget = anchor, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
            MenuItem Item(string text, Action a) { var i = new MenuItem { Header = text }; i.Click += (s, e) => a(); m.Items.Add(i); return i; }
            Item("New blank project", () => { SaveNow(); var p = SiteStore.Blank(SiteStore.NewName("my-site")); SiteStore.Save(p); _sel = null; _page = null; Load(p, "New project"); });
            Item("New from the café sample", () => { SaveNow(); var p = SiteStore.Sample(SiteStore.NewName("harbour-cafe")); SiteStore.Save(p); _sel = null; _page = null; Load(p, "New project from the sample"); });
            Item("Import a project file…", ImportProject);
            Item("Rename this project…", RenameProject);
            m.Items.Add(new Separator());
            foreach (var name in SiteStore.List())
            {
                var n = name;
                var i = Item(n, () => { SaveNow(); var p = SiteStore.Load(n); if (p != null) { _sel = null; _page = null; Load(p, "Opened " + p.Title); } });
                i.IsChecked = string.Equals(n, _p.Name, StringComparison.OrdinalIgnoreCase);
            }
            m.Items.Add(new Separator());
            Item("Open the projects folder", () => Process.Start(new ProcessStartInfo(SiteStore.Root) { UseShellExecute = true }));
            m.IsOpen = true;
        }

        private void ImportProject()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Title = "Choose a web studio project", Filter = "Web studio project|site.project.json;*.json|All files|*.*" };
            if (dlg.ShowDialog(this) != true) return;
            ImportFrom(dlg.FileName);
        }

        private void ImportFrom(string file)
        {
            try
            {
                var p = SiteStore.LoadFile(file);
                p.Name = SiteStore.NewName(p.Name);
                SiteStore.Save(p);
                _sel = null; _page = null;
                Load(p, "Imported " + p.Title);
            }
            catch (Exception ex) { _statusAction.Text = Core.Language.T("That file is not a web studio project: ") + ex.Message; }
        }

        private void RenameProject()
        {
            var box = new TextBox { Style = Ui.Style("Input"), Text = _p.Title, Margin = new Thickness(0, 8, 0, 12), FontFamily = Ui.Font("F.Body"), FontSize = 14 };
            var ok = Ui.Button("Rename", null, "Btn.Accent");
            var cancel = Ui.Button("Cancel", null, "Btn.Ghost");
            var sp = new StackPanel { Margin = new Thickness(20) };
            var label = new TextBlock { Text = "Site title", FontSize = 13, TextWrapping = TextWrapping.Wrap };
            label.SetResourceReference(TextBlock.ForegroundProperty, "B.TextSoft");
            sp.Children.Add(label); sp.Children.Add(box);
            var row = new WrapPanel(); row.Children.Add(ok); row.Children.Add(cancel); sp.Children.Add(row);
            var w = new Window { Title = "Rename project", Owner = this, Width = 420, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner, ResizeMode = ResizeMode.NoResize, Content = sp, Background = Ui.Res("B.Window") };
            w.SourceInitialized += (a, b) => Native.ApplyDarkChrome(w);
            ok.Click += (s, e) => { var t = box.Text.Trim(); if (t.Length > 0) Change("Renamed the site", () => _p.Title = t, rebuildInspector: true); _projectText.Text = _p.Title + "  ·  " + _p.Name; w.Close(); };
            cancel.Click += (s, e) => w.Close();
            w.Loaded += (s, e) => { box.Focus(); box.SelectAll(); };
            w.ShowDialog();
        }

        // -------------------------------------------------------------- preview, export, deploy

        private void PreviewInBrowser()
        {
            try
            {
                _preview.Update(_p);
                _preview.Start();
                var route = _page.FileName == "index.html" ? "" : _page.FileName.Replace("index.html", "");
                Process.Start(new ProcessStartInfo(_preview.Url + route) { UseShellExecute = true });
                _statusAction.Text = string.Format(Core.Language.T("Preview at {0}, on this computer only. Edits show when you refresh."), _preview.Url);
            }
            catch (Exception ex) { _statusAction.Text = Core.Language.T("Preview could not start: ") + ex.Message; }
        }

        private void Export()
        {
            var dlg = new Microsoft.Win32.OpenFolderDialog { Title = "Choose a folder for the generated site" };
            if (dlg.ShowDialog(this) != true) return;
            try
            {
                var folder = Path.Combine(dlg.FolderName, SiteGenerator.Slug(_p.Name));
                SiteStore.Export(_p, folder);
                _statusAction.Text = string.Format(Core.Language.T("Exported to {0}: pages, stylesheet, Dockerfile, compose.yaml and the project."), folder);
                Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true });
            }
            catch (Exception ex) { _statusAction.Text = Core.Language.T("Export failed: ") + ex.Message; }
        }

        private void OpenDeploy()
        {
            SaveNow();
            var w = new SiteDeployWindow(this, _p, rec =>
            {
                Change(rec.Ok ? "Deployed version " + rec.Version : "Deployment of version " + rec.Version + " failed", () => _p.Deployments.Add(rec));
                SaveNow();
            });
            w.ShowDialog();
            SaveNow();   // keeps settings chosen in Deploy, such as the appliance image's
            RenderAll();
        }
    }
}
