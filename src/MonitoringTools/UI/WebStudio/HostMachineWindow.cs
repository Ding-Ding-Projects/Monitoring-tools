using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using MonitoringTools.Core;
using MonitoringTools.Core.WebStudio;
using MonitoringTools.UI.Dialogs;
using T = MonitoringTools.Core.Language;

namespace MonitoringTools.UI.WebStudio
{
    /// <summary>
    /// Adds or edits a hosting machine for deploys over SSH (design/web-studio, board 4). The form takes the address, user,
    /// port, folder and an optional key file; five read-only checks then run in order. A first contact stops at the host
    /// key and shows its fingerprint with the command to compare it; a changed key refuses everything until the old key is
    /// forgotten on purpose. The machine shows Ready in the Deploy panel only after all five checks pass.
    /// </summary>
    public sealed class HostMachineWindow : Window
    {
        private readonly HostMachine _h;
        private readonly Action<HostMachine> _saved;
        private readonly TextBox _name = Field("Name"), _address = Field("Address", mono: true), _user = Field("User", mono: true), _port = Field("SSH port", mono: true), _folder = Field("Folder on the server", mono: true);
        private readonly TextBlock _keyLine = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12 };
        private readonly StackPanel _checks = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };
        private readonly ContentControl _panel = new ContentControl { IsTabStop = false, Focusable = false };
        private readonly TextBlock _status = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12.5, Margin = new Thickness(0, 10, 0, 0) };
        private readonly StackPanel _savedList = new StackPanel();
        private readonly HostCheckState[] _state = new HostCheckState[5];
        private readonly string[] _note = new string[5];
        private Button _checkBtn;
        private CancellationTokenSource _cts;

        public HostMachineWindow(Window owner, HostMachine existing, Action<HostMachine> saved)
        {
            // a copy, so closing without saving leaves the saved machine as it was
            _h = existing != null ? System.Text.Json.JsonSerializer.Deserialize<HostMachine>(System.Text.Json.JsonSerializer.Serialize(existing)) : new HostMachine { User = Environment.UserName.ToLowerInvariant() };
            _saved = saved;
            Owner = owner;
            Title = existing == null ? "Add a hosting machine" : "Hosting machine " + existing.Name;
            Width = Math.Min(1120, Ui.WorkArea.Width - 60); Height = Math.Min(800, Ui.WorkArea.Height - 60);
            MinWidth = 720; MinHeight = 460;
            WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen;
            Background = Ui.Res("B.Window");
            AutomationProperties.SetName(this, Title);
            SourceInitialized += (a, b) => Native.ApplyDarkChrome(this);
            Closing += (s, e) => _cts?.Cancel();
            Content = Build();
            Load(_h);
            RenderChecks();
            RenderPanel(null);
            RenderSaved();
            ElementMenu.Attach(this);
        }

        private static TextBox Field(string name, bool mono = false)
        {
            var t = new TextBox { Style = Ui.Style("Input") };
            if (mono) t.FontFamily = Ui.Font("F.Mono");
            AutomationProperties.SetName(t, name);
            return t;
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
            c.Margin = new Thickness(0, 0, 0, 10);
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

        private FrameworkElement Build()
        {
            var grid = new Grid { Margin = new Thickness(22, 18, 22, 18) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 300 });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.08, GridUnitType.Star), MinWidth = 320 });

            // the form
            var left = new StackPanel();
            left.Children.Add(Caption("The hosting machine"));
            var pair1 = new Grid();
            pair1.ColumnDefinitions.Add(new ColumnDefinition()); pair1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) }); pair1.ColumnDefinitions.Add(new ColumnDefinition());
            var n = Labelled("Name", _name, "How it shows in the Deploy panel."); pair1.Children.Add(n);
            var a = Labelled("Address", _address, "Host name or IP address on your network."); Grid.SetColumn(a, 2); pair1.Children.Add(a);
            left.Children.Add(pair1);
            var pair2 = new Grid();
            pair2.ColumnDefinitions.Add(new ColumnDefinition()); pair2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) }); pair2.ColumnDefinitions.Add(new ColumnDefinition());
            var u = Labelled("User", _user, "Needs to run docker without a password."); pair2.Children.Add(u);
            var p = Labelled("SSH port", _port); Grid.SetColumn(p, 2); pair2.Children.Add(p);
            left.Children.Add(pair2);
            left.Children.Add(Labelled("Folder on the server", _folder, "Each site gets its own folder inside it; nothing else is touched."));

            var keyBox = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(14, 12, 14, 12), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 0, 4) };
            keyBox.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            keyBox.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            var keyStack = new StackPanel();
            keyStack.Children.Add(Text("Sign in with", 12, "B.TextSoft", FontWeights.Medium));
            _keyLine.SetResourceReference(TextBlock.ForegroundProperty, "B.Text");
            _keyLine.Margin = new Thickness(0, 4, 0, 8);
            T.SetLiteral(_keyLine, true);
            keyStack.Children.Add(_keyLine);
            var keyBtns = new WrapPanel();
            keyBtns.Children.Add(Ui.Button("Use another key file…", PickKey, "Btn.Ghost", Icons.File));
            keyBtns.Children.Add(Ui.Button("Use the SSH agent", () => { _h.KeyFile = ""; ShowKey(); }, "Btn.Ghost"));
            keyStack.Children.Add(keyBtns);
            keyBox.Child = keyStack;
            left.Children.Add(keyBox);

            var go = new WrapPanel { Margin = new Thickness(0, 14, 0, 0) };
            _checkBtn = Ui.Button("Check the connection", RunChecks, "Btn.Accent", Icons.Restart);
            go.Children.Add(_checkBtn);
            var ro = Text("Read-only checks. Nothing is copied or started yet.", 12.5, "B.TextSoft"); ro.VerticalAlignment = VerticalAlignment.Center; ro.Margin = new Thickness(4, 0, 0, 0);
            go.Children.Add(ro);
            left.Children.Add(go);
            T.SetLiteral(_status, true);
            left.Children.Add(_status);
            var savedCap = Caption("Saved hosting machines"); savedCap.Margin = new Thickness(0, 24, 0, 10);
            left.Children.Add(savedCap);
            left.Children.Add(_savedList);

            var ls = new ScrollViewer { Content = left, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false };
            grid.Children.Add(ls);

            // the checks
            var right = new StackPanel();
            right.Children.Add(Caption("Connection checks"));
            right.Children.Add(_checks);
            right.Children.Add(_panel);
            var rs = new ScrollViewer { Content = right, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false };
            Grid.SetColumn(rs, 2);
            grid.Children.Add(rs);
            return grid;
        }

        private void Load(HostMachine h)
        {
            _name.Text = h.Name; _address.Text = h.Address; _user.Text = h.User;
            _port.Text = h.Port.ToString(); _folder.Text = h.Folder;
            ShowKey();
        }

        private void ShowKey() =>
            _keyLine.Text = string.IsNullOrWhiteSpace(_h.KeyFile)
                ? T.T("Your SSH key and agent. No password is asked for or stored.")
                : string.Format(T.T("The key file {0} and no other. No password is asked for or stored."), _h.KeyFile);

        private void PickKey()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Title = T.T("Choose the private key to sign in with"), InitialDirectory = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".ssh"), CheckFileExists = true };
            if (dlg.ShowDialog(this) == true) { _h.KeyFile = dlg.FileName; ShowKey(); }
        }

        /// <summary>Copies the form into the machine; null when it is acceptable, otherwise what to fix.</summary>
        private string ReadForm()
        {
            _h.Name = _name.Text.Trim(); _h.Address = _address.Text.Trim(); _h.User = _user.Text.Trim(); _h.Folder = _folder.Text.Trim();
            if (!int.TryParse(_port.Text.Trim(), out var port)) return "The SSH port is a number from 1 to 65535.";
            _h.Port = port;
            return SiteHosts.Validate(_h);
        }

        private void Say(string text, string brush = "B.TextSoft")
        {
            _status.Text = string.IsNullOrEmpty(text) ? "" : T.T(text);
            _status.SetResourceReference(TextBlock.ForegroundProperty, brush);
        }

        // -------------------------------------------------------------- checks

        private async void RunChecks()
        {
            if (_cts != null) return;
            var bad = ReadForm();
            if (bad != null) { Say(bad, "B.Danger"); return; }
            Say("");
            for (int i = 0; i < 5; i++) { _state[i] = HostCheckState.Waiting; _note[i] = null; }
            RenderChecks(); RenderPanel(null);
            _cts = new CancellationTokenSource();
            _checkBtn.IsEnabled = false;
            HostCheckResult res;
            try
            {
                res = await SiteHosts.CheckAsync(_h, (i, state, note) => Dispatcher.BeginInvoke(new Action(() => { _state[i] = state; _note[i] = note; RenderChecks(); })), _cts.Token);
            }
            catch (OperationCanceledException) { res = new HostCheckResult { State = HostCheckState.Failed, Note = "Cancelled." }; }
            finally { _cts.Dispose(); _cts = null; _checkBtn.IsEnabled = true; }
            _h.Ready = res.State == HostCheckState.Passed;
            _h.CheckedAt = DateTime.Now;
            _h.CheckNote = res.Note;
            if (SiteHosts.Find(_h.Id) != null) { SiteHosts.Put(_h); RenderSaved(); _saved?.Invoke(_h); }
            await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background);
            RenderPanel(res);
        }

        private void RenderChecks()
        {
            _checks.Children.Clear();
            for (int i = 0; i < 5; i++)
            {
                var st = _state[i];
                var row = new Grid { Margin = new Thickness(0, 0, 0, 2), MinHeight = 46 };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                string brush = st == HostCheckState.Passed ? "B.Mint" : st == HostCheckState.Failed ? "B.Danger" : st == HostCheckState.NeedsApproval ? "B.Amber" : st == HostCheckState.Running ? "B.Violet" : "B.TextMute";
                var dot = new Border { Width = 24, Height = 24, CornerRadius = new CornerRadius(12), Margin = new Thickness(0, 2, 12, 0), BorderThickness = new Thickness(2), VerticalAlignment = VerticalAlignment.Top };
                dot.SetResourceReference(Border.BorderBrushProperty, brush);
                if (st == HostCheckState.Passed) dot.SetResourceReference(Border.BackgroundProperty, "B.Mint");
                var glyph = st == HostCheckState.Passed ? Icons.Check : st == HostCheckState.Failed ? Icons.Close : st == HostCheckState.NeedsApproval ? Icons.Key : st == HostCheckState.Running ? Icons.Restart : Icons.Chevron;
                dot.Child = new ContentControl { Content = Ui.Icon(glyph, st == HostCheckState.Passed ? Ui.Res("B.MintInk") : Ui.Res(brush), 12, 2.2), Focusable = false, IsTabStop = false, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                row.Children.Add(dot);
                var text = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
                var name = Text(CheckName(i), 13.5, st == HostCheckState.Waiting ? "B.TextSoft" : "B.Text");
                T.SetLiteral(name, true);
                text.Children.Add(name);
                var sub = Text(_note[i] != null && _note[i].Length > 0 ? T.T(_note[i]) : T.T(CheckHint(i)), 12, st == HostCheckState.Failed ? "B.Danger" : "B.TextSoft");
                T.SetLiteral(sub, true);
                text.Children.Add(sub);
                Grid.SetColumn(text, 1); row.Children.Add(text);
                AutomationProperties.SetName(row, CheckName(i) + ", " + StateWord(st));
                _checks.Children.Add(row);
            }
        }

        private string Addr => string.IsNullOrWhiteSpace(_h.Address) ? T.T("the server") : _h.Address;

        private string CheckName(int i) => i switch
        {
            0 => string.Format(T.T("Reach {0} on port {1}"), Addr, _h.Port),
            2 => string.Format(T.T("Sign in as {0}"), string.IsNullOrWhiteSpace(_h.User) ? "…" : _h.User),
            _ => T.T(SiteHosts.CheckNames[i]),
        };

        private static string CheckHint(int i) => i switch
        {
            0 => "A connection from this computer to the SSH port.",
            1 => "Compared with the key you approved.",
            2 => "With your key, in batch mode so it never prompts.",
            3 => "docker info and docker compose version on the server.",
            _ => "The folder is created if needed and must be writable.",
        };

        private static string StateWord(HostCheckState s) => T.T(s switch
        {
            HostCheckState.Passed => "passed", HostCheckState.Failed => "failed", HostCheckState.NeedsApproval => "needs your approval",
            HostCheckState.Running => "running", _ => "waiting",
        });

        // -------------------------------------------------------------- the panel under the checks

        private static Border Box(string tone)
        {
            var b = new Border { CornerRadius = new CornerRadius(18), Padding = new Thickness(18, 16, 18, 16), BorderThickness = new Thickness(1) };
            b.SetResourceReference(Border.BackgroundProperty, tone == "amber" ? "B.AmberWash" : tone == "danger" ? "B.DangerWash" : tone == "mint" ? "B.MintWash" : "B.Raised");
            b.SetResourceReference(Border.BorderBrushProperty, tone == "amber" ? "B.Amber" : tone == "danger" ? "B.Danger" : tone == "mint" ? "B.Mint" : "B.CardEdge");
            return b;
        }

        private static FrameworkElement Print(string label, HostKey key)
        {
            var sp = new StackPanel();
            var l = Text(label + " · " + key.Type + " · SHA256", 11.5, "B.TextSoft"); l.FontFamily = Ui.Font("F.Mono");
            T.SetLiteral(l, true);
            sp.Children.Add(l);
            var f = Text(SiteHosts.Grouped(key.Fingerprint), 14.5, "B.Text"); f.FontFamily = Ui.Font("F.Mono"); f.Margin = new Thickness(0, 3, 0, 0);
            T.SetLiteral(f, true);
            sp.Children.Add(f);
            var b = new Border { Child = sp, CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 10, 0, 0) };
            b.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            AutomationProperties.SetName(b, label + ", " + key.Fingerprint);
            return b;
        }

        private FrameworkElement Command(string command)
        {
            var g = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var t = Text(command, 12, "B.Text"); t.FontFamily = Ui.Font("F.Mono"); t.VerticalAlignment = VerticalAlignment.Center; t.Margin = new Thickness(12, 8, 8, 8);
            T.SetLiteral(t, true);
            g.Children.Add(t);
            var copy = Ui.Button("Copy", () => { try { Clipboard.SetText(command); Say("Copied."); } catch { } }, "Btn.Ghost", Icons.Clipboard);
            AutomationProperties.SetName(copy, T.T("Copy") + " " + command);
            Grid.SetColumn(copy, 1); g.Children.Add(copy);
            var b = new Border { Child = g, CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1) };
            b.SetResourceReference(Border.BackgroundProperty, "B.Sunken");
            b.SetResourceReference(Border.BorderBrushProperty, "B.CardEdge");
            return b;
        }

        private static TextBlock Title2(string text, string brush)
        {
            var t = Text(text, 16, brush, FontWeights.Medium);
            T.SetLiteral(t, true);
            return t;
        }

        private static TextBlock Para(string text, string brush = "B.Text")
        {
            var t = Text(T.T(text), 13, brush); t.Margin = new Thickness(0, 6, 0, 0);
            T.SetLiteral(t, true);
            return t;
        }

        private void RenderPanel(HostCheckResult res)
        {
            if (res == null)
            {
                var b = Box("plain");
                var sp = new StackPanel();
                sp.Children.Add(Title2(T.T("Fill in the address, then check the connection"), "B.Text"));
                sp.Children.Add(Para("Five read-only checks run in order. The host key is shown for approval before anything signs in.", "B.TextSoft"));
                b.Child = sp;
                _panel.Content = b;
                return;
            }
            if (res.State == HostCheckState.NeedsApproval && res.Sent != null)
            {
                var b = Box("amber"); var sp = new StackPanel();
                sp.Children.Add(Title2(string.Format(T.T("First contact with {0}: is this its key?"), _h.Address), "B.Amber"));
                sp.Children.Add(Para("The server sent this host key. Approve it only if it matches what the server itself shows. After approval the key is remembered, and any later change stops every deploy."));
                sp.Children.Add(Print(T.T("Sent now"), res.Sent));
                sp.Children.Add(Command("ssh-keygen -lf /etc/ssh/" + KeyFileFor(res.Sent.Type)));
                sp.Children.Add(Para("Run it on the server, or read it from the server's own screen, and compare every character.", "B.TextSoft"));
                var row = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
                var key = res.Sent;
                row.Children.Add(Ui.Button("It matches: approve and remember", () => { SiteHosts.Approve(_h, key); Say(string.Format(T.T("Approved {0}."), key.Fingerprint)); RunChecks(); }, "Btn.Accent", Icons.Check));
                row.Children.Add(Ui.Button("Cancel", () => { RenderPanel(null); Say("Not approved. Nothing signed in."); }, "Btn.Ghost"));
                sp.Children.Add(row);
                b.Child = sp; _panel.Content = b;
                return;
            }
            if (res.KeyChanged && res.Sent != null)
            {
                var approved = SiteHosts.Approved(_h);
                var b = Box("danger"); var sp = new StackPanel();
                sp.Children.Add(Title2(T.T("The host key changed since you approved it"), "B.Danger"));
                sp.Children.Add(Para("Nothing was sent and nothing ran. This happens after a reinstall, and also when something is pretending to be the server."));
                if (approved != null) sp.Children.Add(Print(_h.ApprovedAt.HasValue ? string.Format(T.T("Approved {0}"), _h.ApprovedAt.Value.ToString("d MMM")) : T.T("Approved"), approved));
                sp.Children.Add(Print(T.T("Sent now"), res.Sent));
                var row = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
                row.Children.Add(Ui.Button("Forget the old key…", ForgetKey, "Btn.Ghost", Icons.Trash));
                row.Children.Add(Ui.Button("Cancel", () => RenderPanel(null), "Btn.Ghost"));
                sp.Children.Add(row);
                sp.Children.Add(Para("Forgetting it asks for confirmation, then the new key has to be approved like a first contact.", "B.TextSoft"));
                b.Child = sp; _panel.Content = b;
                return;
            }
            if (res.State == HostCheckState.Passed)
            {
                var b = Box("mint"); var sp = new StackPanel();
                sp.Children.Add(Title2(string.Format(T.T("{0} is ready to host sites"), _h.Name), "B.Mint"));
                var p = Text(string.Format(T.T("Key approved, signed in as {0}, Docker {1} with Compose {2}, and {3} is writable."), _h.User, res.DockerVersion, res.ComposeVersion, _h.Folder), 13);
                p.Margin = new Thickness(0, 6, 0, 0); T.SetLiteral(p, true);
                sp.Children.Add(p);
                var row = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
                row.Children.Add(Ui.Button("Save hosting machine", SaveMachine, "Btn.Accent", Icons.Plus));
                row.Children.Add(Ui.Button("Check again", RunChecks, "Btn.Ghost", Icons.Restart));
                sp.Children.Add(row);
                b.Child = sp; _panel.Content = b;
                return;
            }
            {
                var docker = _state[3] == HostCheckState.Failed;
                var b = Box(docker ? "amber" : "danger"); var sp = new StackPanel();
                sp.Children.Add(Title2(docker ? string.Format(T.T("Docker is not ready on {0}"), _h.Name) : T.T("The check stopped"), docker ? "B.Amber" : "B.Danger"));
                var p = Text(T.T(res.Note ?? ""), 13); p.Margin = new Thickness(0, 6, 0, 0); T.SetLiteral(p, true);
                sp.Children.Add(p);
                if (docker)
                {
                    sp.Children.Add(Para("Install Docker Engine with the Compose plugin on the server and let this user run it, then check again."));
                    sp.Children.Add(Command("sudo usermod -aG docker " + _h.User));
                }
                var row = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
                row.Children.Add(Ui.Button("Check again", RunChecks, "Btn.Accent", Icons.Restart));
                row.Children.Add(Ui.Button("Save without checking", SaveMachine, "Btn.Ghost"));
                sp.Children.Add(row);
                b.Child = sp; _panel.Content = b;
            }
        }

        private static string KeyFileFor(string type) =>
            type == "ssh-ed25519" ? "ssh_host_ed25519_key.pub" : type != null && type.StartsWith("ecdsa") ? "ssh_host_ecdsa_key.pub" : "ssh_host_rsa_key.pub";

        private void ForgetKey()
        {
            var dlg = new ConfirmWindow(T.T("Forget the approved host key?"),
                string.Format(T.T("Deploys to {0} stop until a new key is compared and approved. Do this only if you know the server was reinstalled or its keys were replaced."), _h.Name),
                T.T("Forget the key"), danger: true) { Owner = this };
            dlg.Confirmed += _ =>
            {
                SiteHosts.Forget(_h);
                if (SiteHosts.Find(_h.Id) != null) { SiteHosts.Put(_h); RenderSaved(); _saved?.Invoke(_h); }
                Say("The old key is forgotten. Check the connection to compare the new one.");
                RenderPanel(null);
            };
            dlg.ShowDialog();
        }

        private void SaveMachine()
        {
            var bad = ReadForm();
            if (bad != null) { Say(bad, "B.Danger"); return; }
            SiteHosts.Put(_h);
            _saved?.Invoke(_h);
            RenderSaved();
            Say(string.Format(T.T("Saved {0}."), _h.Name), "B.Mint");
        }

        // -------------------------------------------------------------- saved machines

        private void RenderSaved()
        {
            _savedList.Children.Clear();
            if (SiteHosts.All.Count == 0) { _savedList.Children.Add(Text("None yet.", 12.5, "B.TextMute")); return; }
            foreach (var m in SiteHosts.All)
            {
                var mm = m;
                var g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var info = new StackPanel();
                var nm = Text(m.Name, 14, "B.Text", FontWeights.Medium); T.SetLiteral(nm, true); info.Children.Add(nm);
                var line = Text(m.Label + (m.ApprovedAt.HasValue ? " · " + m.KeyType + " " + T.T("approved") + " " + m.ApprovedAt.Value.ToString("d MMM") : ""), 12, "B.TextSoft");
                line.FontFamily = Ui.Font("F.Mono"); T.SetLiteral(line, true); info.Children.Add(line);
                g.Children.Add(info);
                var pill = DialogParts.Pill(T.T(m.Ready ? "Ready" : m.ApprovedAt == null ? "Key not approved" : "Not ready"), m.Ready ? "mint" : "amber");
                pill.VerticalAlignment = VerticalAlignment.Center; pill.Margin = new Thickness(10, 0, 0, 0);
                T.SetLiteral(pill, true);
                Grid.SetColumn(pill, 1); g.Children.Add(pill);
                var b = new Button { Style = Ui.Style("Btn.Row"), Content = g, Height = double.NaN, MinHeight = 58, Padding = new Thickness(14, 10, 14, 10), Margin = new Thickness(0, 0, 0, 8), HorizontalContentAlignment = HorizontalAlignment.Stretch };
                b.SetResourceReference(Control.BackgroundProperty, m.Id == _h.Id ? "B.SecondaryContainer" : "B.Raised");
                AutomationProperties.SetName(b, m.Name + ", " + m.Label + ", " + T.T(m.Ready ? "Ready" : "Not ready"));
                b.Click += (s, e) => { if (_cts != null) return; CopyInto(mm); };
                _savedList.Children.Add(b);
            }
        }

        private void CopyInto(HostMachine m)
        {
            _h.Id = m.Id; _h.Name = m.Name; _h.Address = m.Address; _h.User = m.User; _h.Port = m.Port; _h.Folder = m.Folder; _h.KeyFile = m.KeyFile;
            _h.KeyType = m.KeyType; _h.Fingerprint = m.Fingerprint; _h.ApprovedAt = m.ApprovedAt; _h.Ready = m.Ready; _h.CheckedAt = m.CheckedAt; _h.CheckNote = m.CheckNote;
            Title = T.T("Hosting machine") + " " + m.Name;
            Load(_h);
            for (int i = 0; i < 5; i++) { _state[i] = HostCheckState.Waiting; _note[i] = null; }
            RenderChecks(); RenderPanel(null); RenderSaved();
            Say(m.Ready ? "Passed all five checks last time. Check again before relying on it." : (m.CheckNote ?? ""));
        }
    }
}
