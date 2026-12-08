using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MonitoringTools.Core;
using MonitoringTools.Core.TestMachines;
using MonitoringTools.UI.Dialogs;
using L = MonitoringTools.Core.Language;

namespace MonitoringTools.UI.TestMachines
{
    // New machine, install test, fresh build and build runner. Each form runs one tooling command and shows its phases;
    // a typed password or registration token goes to the tooling once on standard input and is cleared at once.
    public sealed partial class TestMachinesWindow
    {
        private string _formResult, _formTone = "plain";

        private TextBox Input(string name, string value = "", bool mono = false)
        {
            var tb = new TextBox { Style = Ui.Style("Input"), Text = value };
            if (mono) tb.FontFamily = Ui.Font("F.Mono");
            AutomationProperties.SetName(tb, L.T(name));
            return tb;
        }

        private static Grid Three(params FrameworkElement[] items)
        {
            var g = new Grid();
            for (int i = 0; i < items.Length; i++)
            {
                if (i > 0) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 120 });
                Grid.SetColumn(items[i], i * 2); g.Children.Add(items[i]);
            }
            return g;
        }

        private Dropdown MachinePicker(Func<TestMachine, bool> usable = null)
        {
            var list = _machines.Where(m => usable == null || usable(m)).ToList();
            var dd = new Dropdown("Test machine", list.Select(m => new Choice(m.Name, m.Name + " · " + L.T(m.Running ? "Running" : "Off"))), list.FirstOrDefault()?.Name ?? "") { HorizontalAlignment = HorizontalAlignment.Left };
            return dd;
        }

        private FrameworkElement Result()
        {
            if (_formResult == null) return new StackPanel();
            var b = DialogParts.Banner(_formTone == "amber" ? Icons.Warn : Icons.Check, _formResult, _formTone);
            b.Margin = new Thickness(0, 10, 0, 0);
            return b;
        }

        private FrameworkElement FormShell(string title, string lead, UIElement body)
        {
            var sp = new StackPanel();
            if (_problem != null) sp.Children.Add(DialogParts.Banner(Icons.Warn, _problem, "amber"));
            sp.Children.Add(Text(title, 20));
            var l = Text(lead, 13, "B.TextSoft"); l.Margin = new Thickness(0, 4, 0, 14);
            sp.Children.Add(l);
            sp.Children.Add(body);
            sp.Children.Add(Result());
            _log.Margin = new Thickness(0, 12, 0, 0);
            sp.Children.Add(Caption("What the tooling said"));
            sp.Children.Add(Own(_log));
            return Scroll(sp);
        }

        private async Task RunForm(IEnumerable<string> args, string stdin, string done, Func<System.Text.Json.JsonElement?, string> describe = null)
        {
            _cts = new CancellationTokenSource();
            _problem = null; _formResult = L.T("Working… this window can stay open or be closed; the tooling keeps going."); _formTone = "plain"; Render();
            try
            {
                Log("dcc " + string.Join(" ", args));
                var r = await TestMachineTool.RunAsync(_tool, args, stdin, l => Dispatcher.Invoke(() => { Log(l); }), _cts.Token);
                _formResult = describe != null ? describe(r) : done; _formTone = "plain";
            }
            catch (TestMachineException ex) { _formResult = ex.Message; _formTone = "amber"; }
            finally { _cts?.Dispose(); _cts = null; }
            await Refresh();
        }

        // -------------------------------------------------------------- new machine

        private FrameworkElement NewMachineView()
        {
            var body = new StackPanel();
            var name = Input("Name", NextName());
            var project = Input("Project", "general");
            var mem = Input("Memory in MB", "8192"); var cpus = Input("Processors", "4"); var disk = Input("Disk in GB", "96");
            var user = Input("Guest user", "dccbuilder");
            body.Children.Add(Three(Labelled("Name", name, "Letters, digits, dots, dashes and underscores."), Labelled("Project", project), Labelled("Guest user", user)));
            body.Children.Add(Three(Labelled("Memory in MB", mem), Labelled("Processors", cpus), Labelled("Disk in GB", disk)));
            var net = new Segmented("Network", new[] { new Choice("nat", "NAT"), new Choice("bridged", "Bridged"), new Choice("hostonly", "Host only") }, "nat") { HorizontalAlignment = HorizontalAlignment.Left };
            body.Children.Add(Labelled("Network", net, "Bridged gets its own address on your network and falls back to NAT when none arrives."));
            var pwMode = new Segmented("Guest password", new[] { new Choice("default", "The default, 1234"), new Choice("random", "A random one"), new Choice("typed", "Type one") }, "default") { HorizontalAlignment = HorizontalAlignment.Left };
            var pw = new PasswordBox { Style = Ui.Style("Input"), Visibility = Visibility.Collapsed, Margin = new Thickness(0, 8, 0, 0) };
            AutomationProperties.SetName(pw, L.T("Guest password"));
            pwMode.Changed += id => pw.Visibility = id == "typed" ? Visibility.Visible : Visibility.Collapsed;
            var pwBox = new StackPanel(); pwBox.Children.Add(pwMode); pwBox.Children.Add(pw);
            body.Children.Add(Labelled("Guest password", pwBox, "A password you type goes to the tooling once, on standard input. Monitoring Tools never saves it; the tooling keeps it encrypted for this machine only."));
            var who = new Segmented("Set up for", new[] { new Choice("agent", "Bare, for first-install tests"), new Choice("you", "Set up for me") }, "agent") { HorizontalAlignment = HorizontalAlignment.Left };
            body.Children.Add(Labelled("Set up for", who, "Set up for me adds developer tools, opens their official sign-in pages at first logon for you to sign in yourself, and opens a shared folder here."));
            var tools = DialogParts.SwitchRow(L.T("Guest tools and a shared folder"), L.T("Copy and paste, screen size and a folder shared with this computer."), true, out var toolsRow);
            body.Children.Add(toolsRow);
            var go = Ui.Button("Create the test machine", async () =>
            {
                if (!TestMachineTool.SafeName(name.Text.Trim())) { _problem = L.T("Use a name of letters, digits, dots, dashes and underscores, up to 40 characters."); Render(); return; }
                if (_machines.Any(m => string.Equals(m.Name, name.Text.Trim(), StringComparison.OrdinalIgnoreCase))) { _problem = L.T("A test machine with that name already exists."); Render(); return; }
                if (!int.TryParse(mem.Text, out var memMb) || memMb < 2048 || !int.TryParse(cpus.Text, out var nCpu) || nCpu < 1 || !int.TryParse(disk.Text, out var gb) || gb < 64)
                { _problem = L.T("Memory needs at least 2048 MB, one processor and a 64 GB disk."); Render(); return; }
                var args = new List<string> { "new", name.Text.Trim(), "--project", project.Text.Trim().Length > 0 ? project.Text.Trim() : "general", "--mem", memMb.ToString(), "--cpus", nCpu.ToString(), "--disk", gb.ToString(),
                    "--net", net.SelectedId, "--user", user.Text.Trim().Length > 0 ? user.Text.Trim() : "dccbuilder", "--for", who.SelectedId, tools.IsChecked == true ? "--tools" : "--no-tools", tools.IsChecked == true ? "--share" : "--no-share", "--no-open" };
                string stdin = null;
                if (pwMode.SelectedId == "random") args.Add("--random-password");
                if (pwMode.SelectedId == "typed")
                {
                    if (pw.Password.Length == 0) { _problem = L.T("Type the guest password, or choose the default or a random one."); Render(); return; }
                    args.Add("--password-stdin"); stdin = pw.Password; pw.Clear();
                }
                var n = name.Text.Trim();
                await Guard(() => RunForm(args, stdin, string.Format(L.T("{0} is ready at its clean point."), n),
                    r => string.Format(L.T("{0} is ready at its clean point after {1} minutes, on {2}."), n, TestMachineTool.Text(r, "minutes"), TestMachineTool.Text(r, "hypervisor"))));
                stdin = null;
            }, "Btn.Accent", Icons.Plus);
            go.IsEnabled = _cts == null; go.HorizontalAlignment = HorizontalAlignment.Left; go.Margin = new Thickness(0, 12, 0, 0);
            body.Children.Add(go);
            if (_cts != null) { var c = Ui.Button("Cancel", () => _cts?.Cancel(), "Btn.Ghost"); c.HorizontalAlignment = HorizontalAlignment.Left; body.Children.Add(c); }
            body.Children.Add(DialogParts.Hint(L.T("The tooling checks Microsoft's evaluation media by SHA-256, writes an answer file with no password in it, installs Windows unattended, adds the guest tools and takes the clean point. About half an hour; nothing to click.")));
            return FormShell("New test machine", "A throwaway Windows 11 machine that installs itself and keeps a clean point to come back to.", body);
        }

        private string NextName()
        {
            for (int i = 1; ; i++) { var n = "proof-" + i; if (!_machines.Any(m => string.Equals(m.Name, n, StringComparison.OrdinalIgnoreCase))) return n; }
        }

        // -------------------------------------------------------------- install test

        private FrameworkElement InstallTestView()
        {
            var body = new StackPanel();
            var pick = MachinePicker(m => m.Ready && m.Os == "windows");
            body.Children.Add(Labelled("Test machine", pick, "It is reset to its clean point first, so the test is a first install on a fresh Windows."));
            var file = Input("Installer", "", true);
            var browse = Ui.Button("Browse…", () =>
            {
                var dlg = new Microsoft.Win32.OpenFileDialog { Title = L.T("Choose the installer"), Filter = "Installers (*.exe;*.msi)|*.exe;*.msi" };
                if (dlg.ShowDialog(this) == true) file.Text = dlg.FileName;
            }, "Btn.Ghost", Icons.Folder);
            AutomationProperties.SetName(browse, L.T("Browse for the installer"));
            var fileRow = new DockPanel(); DockPanel.SetDock(browse, Dock.Right); browse.Margin = new Thickness(8, 0, 0, 0); fileRow.Children.Add(browse); fileRow.Children.Add(file);
            body.Children.Add(Labelled("Installer", fileRow));
            var args = Input("Arguments", "", true); var wait = Input("Wait in seconds", "60");
            var evidence = Input("Evidence folder", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Test machines", "evidence"), true);
            body.Children.Add(Three(Labelled("Arguments", args, "For example /VERYSILENT for Inno Setup."), Labelled("Wait in seconds", wait), Labelled("Evidence folder", evidence)));
            var go = Ui.Button("Run the install test", async () =>
            {
                if (string.IsNullOrEmpty(pick.SelectedId)) { _problem = L.T("Create a test machine first."); Render(); return; }
                if (!File.Exists(file.Text)) { _problem = L.T("Choose an installer that exists."); Render(); return; }
                var a = new List<string> { "install", pick.SelectedId, "--file", file.Text, "--wait", int.TryParse(wait.Text, out var w) && w > 0 ? w.ToString() : "60", "--evidence", evidence.Text };
                if (args.Text.Trim().Length > 0) { a.Add("--args"); a.Add(args.Text.Trim()); }
                await Guard(() => RunForm(a, null, L.T("Installed."), r =>
                    string.Format(L.T("Install test on a fresh {0}: {1}. {2} new folders; the receipt and a screenshot of the guest are in the evidence folder."), pick.SelectedId, TestMachineTool.Text(r, "verdict"), TestMachineTool.Text(r, "newFolders"))));
            }, "Btn.Accent", Icons.Play);
            go.IsEnabled = _cts == null; go.HorizontalAlignment = HorizontalAlignment.Left;
            body.Children.Add(go);
            return FormShell("Install test", "Run an installer on a fresh copy of Windows and keep the receipt.", body);
        }

        // -------------------------------------------------------------- fresh build

        private FrameworkElement FreshBuildView()
        {
            var body = new StackPanel();
            var pick = MachinePicker(m => m.Ready && m.Os == "windows");
            body.Children.Add(Labelled("Test machine", pick));
            var repo = Input("Repository", "Ding-Ding-Projects/Monitoring-tools", true); var refBox = Input("Commit or branch", "", true);
            body.Children.Add(Three(Labelled("Repository", repo, "owner/name"), Labelled("Commit or branch", refBox, "Empty builds the default branch.")));
            var build = DialogParts.SwitchRow("build.bat", L.T("Run with /s, silent."), true, out var buildRow);
            var installer = DialogParts.SwitchRow("build-installer.bat", L.T("Run with /s, silent."), true, out var installerRow);
            body.Children.Add(buildRow); body.Children.Add(installerRow);
            var evidence = Input("Evidence folder", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Test machines", "receipts"), true);
            body.Children.Add(Labelled("Evidence folder", evidence));
            var go = Ui.Button("Build on a fresh machine", async () =>
            {
                if (string.IsNullOrEmpty(pick.SelectedId)) { _problem = L.T("Create a test machine first."); Render(); return; }
                if (!TestMachineTool.SafeRepo(repo.Text.Trim())) { _problem = L.T("Write the repository as owner/name."); Render(); return; }
                var entries = new List<string>(); if (build.IsChecked == true) entries.Add("build"); if (installer.IsChecked == true) entries.Add("build-installer");
                if (entries.Count == 0) { _problem = L.T("Choose at least one entry point."); Render(); return; }
                var a = new List<string> { "build", pick.SelectedId, "--repo", repo.Text.Trim(), "--entry", string.Join(",", entries), "--evidence", evidence.Text };
                if (refBox.Text.Trim().Length > 0) { a.Add("--ref"); a.Add(refBox.Text.Trim()); }
                await Guard(() => RunForm(a, null, L.T("Built."), r =>
                    string.Format(L.T("Fresh build of {0} at {1}: {2}, in {3} minutes. Receipts are in the evidence folder."), repo.Text.Trim(), TestMachineTool.Text(r, "commit"), TestMachineTool.Text(r, "verdict"), TestMachineTool.Text(r, "minutes"))));
            }, "Btn.Accent", Icons.Play);
            go.IsEnabled = _cts == null; go.HorizontalAlignment = HorizontalAlignment.Left;
            body.Children.Add(go);
            return FormShell("Fresh build", "Clone a repository on a machine reset to its clean point, with no tools preinstalled, and run its build entry points.", body);
        }

        // -------------------------------------------------------------- build runner

        private FrameworkElement RunnerView()
        {
            var body = new StackPanel();
            body.Children.Add(DialogParts.Banner(Icons.Key, L.T("Private repositories only. A build runner on a test machine serves private repositories, never a public one. The registration token is pasted once, handed to the tooling on standard input and never saved or shown again."), "amber"));
            var pick = MachinePicker(m => m.Ready && m.Os == "windows");
            body.Children.Add(Labelled("Test machine", pick));
            var repo = Input("Repository", "", true); var labels = Input("Labels", "", true);
            body.Children.Add(Three(Labelled("Repository", repo, "owner/name of a private repository"), Labelled("Labels", labels, "Comma separated; optional.")));
            var token = new PasswordBox { Style = Ui.Style("Input") };
            AutomationProperties.SetName(token, L.T("Registration token"));
            body.Children.Add(Labelled("Registration token", token, "From the repository's settings, under Actions and Runners."));
            var add = Ui.Button("Register the runner", async () =>
            {
                if (string.IsNullOrEmpty(pick.SelectedId)) { _problem = L.T("Create a test machine first."); Render(); return; }
                if (!TestMachineTool.SafeRepo(repo.Text.Trim())) { _problem = L.T("Write the repository as owner/name."); Render(); return; }
                if (token.Password.Length == 0) { _problem = L.T("Paste the registration token."); Render(); return; }
                var t = token.Password; token.Clear();
                var a = new List<string> { "runner", "add", pick.SelectedId, "--repo", repo.Text.Trim() };
                if (labels.Text.Trim().Length > 0) { a.Add("--labels"); a.Add(labels.Text.Trim()); }
                // An older copy of the tooling without the runner command answers "unknown"; that answer is shown as it is.
                await Guard(() => RunForm(a, t, string.Format(L.T("The runner on {0} serves {1}."), pick.SelectedId, repo.Text.Trim())));
                t = null;
            }, "Btn.Accent", Icons.Server);
            var rm = Ui.Button("Remove the runner", async () =>
            {
                if (string.IsNullOrEmpty(pick.SelectedId) || !TestMachineTool.SafeRepo(repo.Text.Trim())) { _problem = L.T("Choose the machine and write the repository as owner/name."); Render(); return; }
                await Guard(() => RunForm(new[] { "runner", "rm", pick.SelectedId, "--repo", repo.Text.Trim() }, null, string.Format(L.T("The runner on {0} was removed from {1}."), pick.SelectedId, repo.Text.Trim())));
            }, "Btn.Ghost", Icons.Trash);
            add.IsEnabled = rm.IsEnabled = _cts == null;
            body.Children.Add(Row(add, rm));
            return FormShell("Build runner", "Register a self-hosted build runner on a test machine for one private repository.", body);
        }
    }
}
