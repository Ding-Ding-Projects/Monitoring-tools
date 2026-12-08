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
using L = MonitoringTools.Core.Language;

namespace MonitoringTools.UI.WebStudio
{
    /// <summary>
    /// Deploy to AWS (design/web-studio, board 6): sign in through the AWS command line's own browser page, confirm the
    /// account and region with a real identity call, read every billed resource and choose the reach with the required
    /// tick, deploy with stages and a live log, get the link only after it answers, and manage exactly what was created.
    /// </summary>
    public sealed class AwsWizardWindow : Window
    {
        private static readonly string[] Steps = { "Sign in", "Confirm the account", "Cost and reach", "Deploy", "Manage" };
        private static readonly string[] Regions = { "us-east-1", "us-east-2", "us-west-2", "ca-central-1", "eu-west-1", "eu-west-2", "eu-central-1", "ap-east-1", "ap-southeast-1", "ap-southeast-2", "ap-northeast-1", "sa-east-1" };

        private readonly SiteProject _p;
        private readonly Action<SiteDeployment> _recorded;
        private readonly StackPanel _rail = new StackPanel { Margin = new Thickness(14, 20, 14, 20) };
        private readonly ContentControl _main = new ContentControl { IsTabStop = false, Focusable = false };
        private readonly StackPanel _plan = new StackPanel();
        private readonly TextBox _log = new TextBox { IsReadOnly = true, TextWrapping = TextWrapping.NoWrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, MinHeight = 140, MaxHeight = 220, Margin = new Thickness(0, 10, 0, 0) };
        private int _step;
        private string _profile;
        private string _code;
        private AwsIdentity _who;
        private bool _ack;
        private CancellationTokenSource _cts;
        private readonly string[] _stageStates = Enumerable.Repeat("waiting", 6).ToArray();
        private SiteDeployment _last;
        /// <summary>True for the appliance image target (an EC2 instance from the imported image), false for the container service.</summary>
        private readonly bool _image;
        private string TargetId => _image ? SiteDeploy.AwsImage : SiteDeploy.Aws;
        private string[] StageList => _image ? SiteAws.ImageStageNames : SiteAws.StageNames;
        private string LinkUrl => _image ? _p.Aws.InstanceUrl : _p.Aws.Url;
        // what the AWS command line said, read off the window's thread and kept, so drawing a step never waits on it
        private bool _loaded, _checkingWho;
        private string _version, _whoError, _whoFor;
        private System.Collections.Generic.List<AwsProfile> _profiles = new System.Collections.Generic.List<AwsProfile>();

        public AwsWizardWindow(Window owner, SiteProject p, Action<SiteDeployment> recorded, bool image = false)
        {
            _p = p; _recorded = recorded; _image = image;
            _p.Aws ??= new AwsSettings();
            Owner = owner;
            Title = "Deploy " + p.Title + " to AWS" + (image ? " as an appliance" : "");
            Width = Math.Min(1180, Ui.WorkArea.Width - 60); Height = Math.Min(800, Ui.WorkArea.Height - 60);
            MinWidth = 760; MinHeight = 480;
            WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen;
            Background = Ui.Res("B.Window");
            AutomationProperties.SetName(this, Title);
            SourceInitialized += (a, b) => Native.ApplyDarkChrome(this);
            Closing += (s, e) => _cts?.Cancel();
            _log.Style = Ui.Style("Input.Multi");
            _log.FontFamily = Ui.Font("F.Mono");
            AutomationProperties.SetName(_log, "Deployment log");
            Content = Build();
            _step = _p.Aws.Resources.Count > 0 ? 4 : 0;
            Render();
            Loaded += (s, e) => LoadCli();
            ElementMenu.Attach(this);
        }

        /// <summary>For captures and the surface sweep: shows one step without running anything.</summary>
        internal void ShowStepForCapture(int step) { _step = Math.Clamp(step, 0, 4); Render(); }

        private static TextBlock Text(string t, double size = 13, string brush = "B.Text", FontWeight? weight = null)
        {
            var b = new TextBlock { Text = t, FontSize = size, TextWrapping = TextWrapping.Wrap, FontWeight = weight ?? FontWeights.Normal };
            b.SetResourceReference(TextBlock.ForegroundProperty, brush);
            return b;
        }

        private static TextBlock Literal(string t, double size = 13, string brush = "B.Text", bool mono = false)
        {
            var b = Text(t, size, brush);
            if (mono) b.FontFamily = Ui.Font("F.Mono");
            L.SetLiteral(b, true);
            return b;
        }

        private FrameworkElement Build()
        {
            var g = new Grid();
            var railCol = new ColumnDefinition { Width = new GridLength(220) };
            g.ColumnDefinitions.Add(railCol);
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var railBox = new Border { Child = new ScrollViewer { Content = _rail, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false }, BorderThickness = new Thickness(0, 0, 1, 0) };
            railBox.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            railBox.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            g.Children.Add(railBox);
            // the steps rail narrows in a small window, so the step itself keeps the room
            SizeChanged += (s, e) => railCol.Width = new GridLength(e.NewSize.Width / Appearance.TextScale < 940 ? 176 : 220);

            var main = new Border { Child = _main, Padding = new Thickness(26, 24, 26, 24) };
            var side = new Border { BorderThickness = new Thickness(1, 0, 0, 0), Padding = new Thickness(20, 22, 20, 22) };
            side.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            side.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            var sideStack = new StackPanel();
            sideStack.Children.Add(Text("THE PLAN", 11.5, "B.TextMute", FontWeights.Medium));
            _plan.Margin = new Thickness(0, 8, 0, 18);
            sideStack.Children.Add(_plan);
            sideStack.Children.Add(Text("ALWAYS", 11.5, "B.TextMute", FontWeights.Medium));
            foreach (var t in new[] { "No key or password is typed here, logged or saved.", "Internal unless you choose internet-facing.", "The link is shown only after it answers.", "Only resources it created, tagged and recorded." })
            { var x = Text("•  " + L.T(t), 12.5, "B.TextSoft"); x.Margin = new Thickness(0, 6, 0, 0); L.SetLiteral(x, true); sideStack.Children.Add(x); }
            side.Child = sideStack;
            // The step and the plan side by side while both have room; the plan goes under the step in a small window.
            var panes = new Panes(0, (main, 380, 1), (side, 260, 0.42));
            Grid.SetColumn(panes, 1); g.Children.Add(panes);
            return g;
        }

        private void Render()
        {
            _rail.Children.Clear();
            for (int i = 0; i < Steps.Length; i++)
            {
                var row = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(10, 9, 10, 9), Margin = new Thickness(0, 0, 0, 4) };
                if (i == _step) row.SetResourceReference(Border.BackgroundProperty, "B.SecondaryContainer");
                // a grid, not a horizontal stack, so a long step name wraps inside the rail instead of running past it
                var sp = new Grid();
                sp.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                sp.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var n = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(13), Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Top };
                n.SetResourceReference(Border.BackgroundProperty, i < _step ? "B.Mint" : "B.Raised");
                var nt = new TextBlock { Text = i < _step ? "✓" : (i + 1).ToString(), FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                nt.SetResourceReference(TextBlock.ForegroundProperty, i < _step ? "B.MintInk" : "B.Text");
                n.Child = nt; sp.Children.Add(n);
                var label = Text(Steps[i], 13.5, i == _step ? "B.Text" : "B.TextSoft", i == _step ? FontWeights.Medium : FontWeights.Normal);
                label.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(label, 1);
                sp.Children.Add(label);
                row.Child = sp;
                AutomationProperties.SetName(row, L.T(Steps[i]) + (i == _step ? ", " + L.T("current step") : i < _step ? ", " + L.T("done") : ""));
                _rail.Children.Add(row);
            }
            _plan.Children.Clear();
            int k = 1;
            foreach (var line in SiteDeploy.Targets(_p, true, null, "x").First(t => t.Id == TargetId).Plan)
            { var x = Text(k++ + ".  " + L.T(line), 12.5, "B.Text"); x.Margin = new Thickness(0, 6, 0, 0); L.SetLiteral(x, true); _plan.Children.Add(x); }
            _main.Content = _step switch { 0 => SignIn(), 1 => Confirm(), 2 => CostAndReach(), 3 => Deploying(), _ => Manage() };
        }

        private async void LoadCli()
        {
            _loaded = false; Render();
            var (v, list) = await Task.Run(() => { var ver = SiteAws.Version(); return (ver, ver == null ? new System.Collections.Generic.List<AwsProfile>() : SiteAws.Profiles()); });
            _version = v; _profiles = list; _loaded = true;
            Render();
        }

        /// <summary>Asks AWS who is signed in for the chosen profile and region, off the window's thread.</summary>
        private async void CheckWho(string region)
        {
            if (_checkingWho) return;
            _checkingWho = true; _who = null; _whoError = null; _whoFor = _profile + "|" + region;
            var profile = _profile;
            var (who, err) = await Task.Run(() => SiteAws.Identity(profile, region));
            _who = who; _whoError = err; _checkingWho = false;
            Render();
        }

        private static StackPanel Head(string title, string lead)
        {
            var sp = new StackPanel();
            var h = Text(title, 22); h.FontWeight = FontWeights.Normal; sp.Children.Add(h);
            var l = Text(lead, 14, "B.TextSoft"); l.Margin = new Thickness(0, 4, 0, 18); l.MaxWidth = 640; l.HorizontalAlignment = HorizontalAlignment.Left; sp.Children.Add(l);
            return sp;
        }

        private static WrapPanel Buttons(params Button[] b)
        {
            var w = new WrapPanel { Margin = new Thickness(0, 14, 0, 0) };
            foreach (var x in b) if (x != null) w.Children.Add(x);
            return w;
        }

        // -------------------------------------------------------------- 1. sign in

        private FrameworkElement SignIn()
        {
            var sp = Head("Sign in with the AWS command line", "The AWS command line opens AWS's own sign-in page in your browser. Your password and code are typed only there.");
            if (!_loaded) { sp.Children.Add(Text("Looking for the AWS command line on this computer…", 13, "B.TextSoft")); return sp; }
            var version = _version;
            if (version == null)
            {
                sp.Children.Add(DialogParts.Banner(Icons.Help, L.T("The AWS command line was not found. Install it, then come back to this step."), "amber"));
                sp.Children.Add(Buttons(Ui.Button("Install the AWS command line", () => Launch("winget", "install --id Amazon.AWSCLI -e"), "Btn.Accent", Icons.Plus), Ui.Button("Check again", LoadCli, "Btn.Ghost", Icons.Restart)));
                return sp;
            }
            sp.Children.Add(Literal(string.Format(L.T("AWS CLI {0} found on this computer."), version), 13, "B.Mint"));
            if (_code != null)
            {
                var wait = new StackPanel { Margin = new Thickness(0, 16, 0, 0) };
                wait.Children.Add(Text("Finish signing in on AWS's page", 17, "B.Text", FontWeights.Medium));
                wait.Children.Add(Text("If AWS asks for a code, it should match:", 13, "B.TextSoft"));
                var c = Literal(_code, 26, "B.Mint", true); c.Margin = new Thickness(0, 8, 0, 8); wait.Children.Add(c);
                wait.Children.Add(Buttons(Ui.Button("Cancel", () => { _cts?.Cancel(); }, "Btn.Ghost")));
                sp.Children.Add(wait);
                return sp;
            }
            var cap = Text("Profiles", 12.5, "B.TextSoft", FontWeights.Medium); cap.Margin = new Thickness(0, 16, 0, 8); sp.Children.Add(cap);
            var profiles = _profiles;
            if (profiles.Count == 0) sp.Children.Add(Text("No profile yet. Set one up; the AWS command line asks for your sign-in address and opens AWS's page.", 13, "B.TextSoft"));
            _profile ??= _p.Aws.Profile is { Length: > 0 } pp && profiles.Any(x => x.Name == pp) ? pp : profiles.FirstOrDefault()?.Name;
            foreach (var pr in profiles)
            {
                var name = pr.Name;
                var g = new StackPanel();
                g.Children.Add(Literal(pr.Name, 14));
                g.Children.Add(Literal((pr.Sso ? L.T("single sign-on") : L.T("saved credentials")) + (pr.Region.Length > 0 ? " · " + pr.Region : ""), 12, "B.TextSoft", true));
                var b = new Button { Style = Ui.Style("Btn.Row"), Content = g, Height = double.NaN, MinHeight = 54, Padding = new Thickness(14, 10, 14, 10), Margin = new Thickness(0, 0, 0, 8), HorizontalContentAlignment = HorizontalAlignment.Stretch };
                b.SetResourceReference(Control.BackgroundProperty, name == _profile ? "B.SecondaryContainer" : "B.Raised");
                AutomationProperties.SetName(b, name + (name == _profile ? ", " + L.T("chosen") : ""));
                b.Click += (s, e) => { _profile = name; Render(); };
                sp.Children.Add(b);
            }
            var go = Ui.Button("Sign in in the browser", SignInNow, "Btn.Accent", Icons.Globe);
            go.IsEnabled = _profile != null;
            var next = Ui.Button("Already signed in: check", () => { if (_profile != null) { _step = 1; _whoFor = null; Render(); } }, "Btn.Ghost", Icons.Check);
            next.IsEnabled = _profile != null;
            sp.Children.Add(Buttons(go, next, Ui.Button("Set up a profile", () => Launch("cmd.exe", "/k \"" + SiteAws.AwsExe() + "\" configure sso"), "Btn.Ghost", Icons.Plus)));
            var note = DialogParts.Banner(Icons.Shield, L.T("The sign-in stays in the AWS command line's own cache. This app never reads, copies or logs it, and Sign out clears it."), "plain");
            note.Margin = new Thickness(0, 14, 0, 0);
            sp.Children.Add(note);
            return sp;
        }

        private static void Launch(string exe, string args)
        {
            try { Process.Start(new ProcessStartInfo(exe, args) { UseShellExecute = true }); } catch { }
        }

        private async void SignInNow()
        {
            if (_profile == null || _cts != null) return;
            _cts = new CancellationTokenSource();
            _code = "…";
            Render();
            var (ok, msg) = await SiteAws.SignInAsync(_profile, c => Dispatcher.BeginInvoke(new Action(() => { _code = c; Render(); })), _cts.Token);
            _cts.Dispose(); _cts = null; _code = null;
            if (ok) { _step = 1; _whoFor = null; }
            Render();
            if (!ok && _main.Content is StackPanel sp) sp.Children.Insert(2, DialogParts.Banner(Icons.Close, L.T("Sign-in did not finish:") + " " + msg, "danger"));
        }

        // -------------------------------------------------------------- 2. confirm

        private FrameworkElement Confirm()
        {
            var sp = Head("Is this the right account?", "Checked just now with a real identity call. Nothing has been created.");
            var region = _p.Aws.Region is { Length: > 0 } r ? r : (_profiles.FirstOrDefault(x => x.Name == _profile)?.Region is { Length: > 0 } pr ? pr : "us-east-1");
            if (_whoFor != _profile + "|" + region && !_checkingWho) CheckWho(region);
            if (_checkingWho) { sp.Children.Add(Text("Asking AWS who is signed in…", 13, "B.TextSoft")); return sp; }
            var who = _who;
            if (who == null)
            {
                sp.Children.Add(DialogParts.Banner(Icons.Close, _whoError ?? L.T("Not signed in."), "danger"));
                sp.Children.Add(Buttons(Ui.Button("Back to sign in", () => { _step = 0; Render(); }, "Btn.Accent"), Ui.Button("Check again", () => { _whoFor = null; Render(); }, "Btn.Ghost", Icons.Restart)));
                return sp;
            }
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            int row = 0;
            void Row(string k, string v)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var kt = Text(k, 13.5, "B.TextSoft"); kt.Margin = new Thickness(0, 8, 12, 8); Grid.SetRow(kt, row); grid.Children.Add(kt);
                var vt = Literal(v, 13, "B.Text", true); vt.Margin = new Thickness(0, 8, 0, 8); Grid.SetRow(vt, row); Grid.SetColumn(vt, 1); grid.Children.Add(vt);
                row++;
            }
            Row("Account", who.Account); Row("Signed in as", who.Arn); Row("Profile", _profile);
            sp.Children.Add(grid);
            var regCap = Text("Region", 12.5, "B.TextSoft", FontWeights.Medium); regCap.Margin = new Thickness(0, 10, 0, 6); sp.Children.Add(regCap);
            var regions = new ComboBox { Width = 220, HorizontalAlignment = HorizontalAlignment.Left, IsEditable = false };
            foreach (var x in Regions.Union(new[] { region })) regions.Items.Add(x);
            regions.SelectedItem = region;
            AutomationProperties.SetName(regions, "Region");
            regions.SelectionChanged += (s, e) => { _p.Aws.Region = (string)regions.SelectedItem; Render(); };
            sp.Children.Add(regions);
            sp.Children.Add(Buttons(
                Ui.Button("Yes, use this account", () => { _p.Aws.Profile = _profile; _p.Aws.Region = region; _p.Aws.Account = who.Account; _step = 2; Render(); }, "Btn.Accent", Icons.Check),
                Ui.Button("Sign out", () => { var pf = _profile; Task.Run(() => SiteAws.SignOut(pf)); _who = null; _whoFor = null; _step = 0; Render(); }, "Btn.Ghost")));
            return sp;
        }

        // -------------------------------------------------------------- 3. cost and reach

        private FrameworkElement CostAndReach()
        {
            var sp = Head("What it creates and who can reach it", _image
                ? string.Format(L.T("The appliance image becomes a machine image and an instance starts from it in the default network of {0}. Its security group opens only the site's port {1}."), _p.Aws.Region, _p.Port)
                : string.Format(L.T("The site's container runs on Fargate behind an Application Load Balancer in the default network of {0}."), _p.Aws.Region));
            if (_image)
            {
                var name = SiteAws.ImportBucket(_p, _p.Aws.Account);
                var store = Literal(string.Format(L.T("Temporary storage {0} holds the image while it is imported. It is listed under Manage and removed only when you confirm."), name), 12.5, "B.TextSoft");
                store.Margin = new Thickness(0, 0, 0, 10);
                sp.Children.Add(store);
            }
            var bill = new StackPanel();
            bill.Children.Add(Literal(string.Format(L.T("Billed to account {0} while it runs"), _p.Aws.Account), 14, "B.Amber"));
            foreach (var x in SiteDeploy.Targets(_p, true, null, "x").First(t => t.Id == TargetId).BilledResources) { var t = Text("•  " + L.T(x), 13); L.SetLiteral(t, true); bill.Children.Add(t); }
            var bb = new Border { Child = bill, Padding = new Thickness(14, 12, 14, 12), CornerRadius = new CornerRadius(16), BorderThickness = new Thickness(1) };
            bb.SetResourceReference(Border.BorderBrushProperty, "B.Amber");
            bb.SetResourceReference(Border.BackgroundProperty, "B.AmberWash");
            sp.Children.Add(bb);
            var reach = new Segmented("Who can reach it", new[] { new Choice("internal", "Internal only"), new Choice("internet-facing", "Internet-facing") }, _p.Aws.Scheme == "internet-facing" ? "internet-facing" : "internal") { Margin = new Thickness(0, 16, 0, 6), HorizontalAlignment = HorizontalAlignment.Left };
            reach.Changed += id => { _p.Aws.Scheme = id; Render(); };
            sp.Children.Add(reach);
            sp.Children.Add(Text(_p.Aws.Scheme == "internet-facing"
                ? "Anyone on the internet can open it. Choose this only on purpose; the site's own sign-in, if it has one, stays on."
                : "Reachable inside your AWS network, through a VPN or Tailscale. The default.", 12.5, _p.Aws.Scheme == "internet-facing" ? "B.Amber" : "B.TextSoft"));
            var tick = DialogParts.SwitchRow("I understand these resources are created in my account and cost money until I remove them.", "Nothing is created until this is on and you press Create and deploy.", _ack, out var tickRow);
            tick.Checked += (s, e) => { _ack = true; Render(); };
            tick.Unchecked += (s, e) => { _ack = false; Render(); };
            sp.Children.Add(tickRow);
            var go = Ui.Button("Create and deploy", Deploy, "Btn.Accent", Icons.Bolt);
            go.IsEnabled = _ack && _who != null;
            sp.Children.Add(Buttons(go, Ui.Button("Back", () => { _step = 1; Render(); }, "Btn.Ghost")));
            return sp;
        }

        // -------------------------------------------------------------- 4. deploy

        private void Log(string line) => Dispatcher.BeginInvoke(new Action(() =>
        {
            _log.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + line + Environment.NewLine);
            _log.ScrollToEnd();
        }));

        private async void Deploy()
        {
            if (!_ack || _who == null || _cts != null) return;
            if (_p.Deployments.Any(d => d.Version == _p.Version)) _p.Version++;
            for (int i = 0; i < _stageStates.Length; i++) _stageStates[i] = "waiting";
            _log.Clear(); _last = null;
            _step = 3; Render();
            _cts = new CancellationTokenSource();
            Action<int, string> stage = (i, st) => Dispatcher.BeginInvoke(new Action(() => { _stageStates[i] = st; if (_step == 3) Render(); }));
            var rec = _image
                ? await SiteAws.DeployImageAsync(_p, _p.Aws, _who, stage, Log, _cts.Token)
                : await SiteAws.DeployAsync(_p, _p.Aws, _who, stage, Log, _cts.Token);
            _cts.Dispose(); _cts = null;
            _last = rec;
            _recorded(rec);
            Render();
        }

        private FrameworkElement Deploying()
        {
            var sp = Head(_last == null ? "Deploying" : _last.Ok ? "Live and answering" : "The deployment did not finish", string.Format(L.T("Every resource is tagged {0} = {1} and recorded, so it can be updated or removed later."), SiteAws.TagKey, SiteGenerator.Slug(_p.Name)));
            for (int i = 0; i < StageList.Length; i++)
            {
                var st = _stageStates[i];
                var row = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
                var dot = new Border { Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Margin = new Thickness(0, 0, 10, 0), BorderThickness = new Thickness(2) };
                dot.SetResourceReference(Border.BorderBrushProperty, st == "done" ? "B.Mint" : st == "failed" ? "B.Danger" : st == "running" ? "B.Violet" : "B.TextMute");
                if (st == "done") dot.SetResourceReference(Border.BackgroundProperty, "B.Mint");
                row.Children.Add(dot);
                row.Children.Add(Text(StageList[i], 13.5, st == "waiting" ? "B.TextSoft" : "B.Text"));
                AutomationProperties.SetName(row, L.T(StageList[i]) + ", " + L.T(st));
                sp.Children.Add(row);
            }
            if (_cts != null) sp.Children.Add(Buttons(Ui.Button("Cancel", () => _cts?.Cancel(), "Btn.Ghost")));
            sp.Children.Add(_log.Parent is Panel old ? Detach(old) : _log);
            if (_last != null)
            {
                if (_last.Ok)
                {
                    var url = Literal(_last.Url, 15, "B.Mint", true); url.Margin = new Thickness(0, 12, 0, 6); sp.Children.Add(url);
                    sp.Children.Add(Buttons(
                        Ui.Button("Open", () => Launch(_last.Url, ""), "Btn.Accent", Icons.Globe),
                        Ui.Button("Copy link", () => { try { Clipboard.SetText(_last.Url); } catch { } }, "Btn.Ghost", Icons.Clipboard),
                        _image ? null : Ui.Button("Save the build workflow…", SaveWorkflow, "Btn.Ghost", Icons.Git)));
                }
                else
                {
                    var why = DialogParts.Banner(Icons.Close, _last.Note, "danger"); why.Margin = new Thickness(0, 12, 0, 0); sp.Children.Add(why);
                    sp.Children.Add(Buttons(Ui.Button("Check the link again", CheckAgain, "Btn.Accent", Icons.Restart), Ui.Button("Manage what was created", () => { _step = 4; Render(); }, "Btn.Ghost")));
                }
            }
            return sp;
        }

        private TextBox Detach(Panel old) { old.Children.Remove(_log); return _log; }

        private async void CheckAgain()
        {
            var link = LinkUrl;
            if (string.IsNullOrEmpty(link)) return;
            try
            {
                using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(6) };
                var r = await http.GetAsync(link + "health");
                Log("health  GET " + link + "health  " + (int)r.StatusCode);
                if (r.IsSuccessStatusCode)
                {
                    _last = new SiteDeployment { Version = _p.Version, Target = TargetId, At = DateTime.Now, Ok = true, Url = link, Note = _image ? "the instance answered" : "answered through the " + _p.Aws.Scheme + " load balancer" };
                    _recorded(_last);
                    _stageStates[5] = "done";
                }
            }
            catch (Exception ex) { Log("health  " + ex.Message); }
            Render();
        }

        private void SaveWorkflow()
        {
            var dlg = new Microsoft.Win32.SaveFileDialog { Title = L.T("Save the build workflow into the site's repository"), FileName = "deploy-aws.yml", Filter = "Workflow (*.yml)|*.yml" };
            if (dlg.ShowDialog(this) != true) return;
            System.IO.File.WriteAllText(dlg.FileName, SiteAws.Workflow(_p, _p.Aws));
            Log("saved   " + dlg.FileName + " (put it in .github/workflows; set AWS_ROLE_ARN to a role the repository may assume)");
        }

        // -------------------------------------------------------------- 5. manage

        private FrameworkElement Manage()
        {
            var sp = Head("Created by this app", "Only what this app created and tagged. Resources it did not create are never shown, changed or removed.");
            if (_p.Aws.Resources.Count == 0) sp.Children.Add(Text("Nothing created yet.", 13, "B.TextMute"));
            foreach (var r in _p.Aws.Resources)
            {
                var box = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
                box.Children.Add(Literal(r.Name + "  ·  " + L.T(r.Kind), 13.5));
                box.Children.Add(Literal(r.Id, 11.5, "B.TextSoft", true));
                sp.Children.Add(box);
            }
            foreach (var link in new[] { _p.Aws.Url, _p.Aws.InstanceUrl }.Where(x => !string.IsNullOrEmpty(x))) { var u = Literal(link, 13, "B.Mint", true); u.Margin = new Thickness(0, 4, 0, 0); sp.Children.Add(u); }
            var keepRegistry = DialogParts.SwitchRow("Also remove the container image repository", "Off by default: the images stay, so a later deploy is quick.", false, out var keepRow);
            sp.Children.Add(keepRow);
            var update = Ui.Button(string.Format(L.T("Update to version {0}"), _p.Version), () => { _step = 0; Render(); }, "Btn.Accent", Icons.Restart);
            var remove = Ui.Button("Remove all of these…", () => Remove(keepRegistry.IsChecked == true), "Btn.Ghost", Icons.Trash);
            remove.IsEnabled = _p.Aws.Resources.Count > 0 && _cts == null;
            sp.Children.Add(Buttons(update, remove));
            sp.Children.Add(_log.Parent is Panel old ? Detach(old) : _log);
            return sp;
        }

        private void Remove(bool includeRegistry)
        {
            var names = string.Join(Environment.NewLine, _p.Aws.Resources.Where(r => includeRegistry || r.Kind != "registry").Select(r => "• " + r.Name + " (" + L.T(r.Kind) + ")"));
            var dlg = new ConfirmWindow(L.T("Remove these AWS resources?"), names, L.T("Remove them"), danger: true) { Owner = this };
            dlg.Confirmed += async _ =>
            {
                _cts = new CancellationTokenSource();
                Render();
                var (removed, left) = await SiteAws.RemoveAsync(_p.Aws, includeRegistry, Log, _cts.Token);
                _cts.Dispose(); _cts = null;
                Log("removed " + removed.Count + (left.Count > 0 ? "; left " + left.Count + ": " + string.Join("; ", left) : ""));
                _recorded(new SiteDeployment { Version = _p.Version, Target = TargetId, At = DateTime.Now, Ok = left.Count == 0, Note = left.Count == 0 ? "removed everything it created" : "some resources were left: " + string.Join("; ", left) });
                Render();
            };
            dlg.ShowDialog();
        }
    }
}
