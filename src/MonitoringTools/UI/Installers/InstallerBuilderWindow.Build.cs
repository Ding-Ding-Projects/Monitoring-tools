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
using MonitoringTools.Core;
using MonitoringTools.Core.Installers;
using MonitoringTools.UI.Dialogs;
using L = MonitoringTools.Core.Language;
using P = MonitoringTools.Core.Installers.InstallerProjects;

namespace MonitoringTools.UI.Installers
{
    // Build, install test and convert: the engine's own compiler log, outputs with size, time and SHA-256, the install
    // test per target, and the conversion report with what was read and what was not carried over.
    public sealed partial class InstallerBuilderWindow
    {
        /// <summary>One built output, as the engine reported it.</summary>
        internal sealed record Output(string Target, string Label, bool Ok, string File, long Size, string Sha256, long Ms, string Error, bool Signed);

        private List<Output> _outputs = new List<Output>();
        private List<(string Target, bool Ok, string Detail)> _tests = new List<(string, bool, string)>();
        private string _outDir;
        private string _buildState = "";
        private string _buildNow = "";
        private JsonElement? _report;
        private string _reportProject;

        internal IReadOnlyList<Output> Outputs => _outputs;
        internal IReadOnlyList<(string Target, bool Ok, string Detail)> Tests => _tests;

        private FrameworkElement BuildView()
        {
            var sp = new StackPanel();
            sp.Children.Add(Own(_errorHost));
            var ready = InstallerProjects.Targets.Where(t => P.Bool(P.Obj(_p, "targets"), t.Id) && Blocked(t) == null).ToList();
            var busy = _cts != null;
            var buttons = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            var all = Ui.Button(string.Format(L.T("Build all {0}"), ready.Count), async () => await Guard(() => BuildTargets(null)), "Btn.Accent", Icons.Bolt);
            all.IsEnabled = !busy && ready.Count > 0 && _errors.Count == 0;
            all.Margin = new Thickness(0, 0, 8, 8);
            buttons.Children.Add(all);
            foreach (var t in ready)
            {
                var id = t.Id;
                var one = Ui.Button(t.Label, async () => await Guard(() => BuildTargets(new[] { id })), "Btn.Chip", Icons.Box);
                one.IsEnabled = !busy && _errors.Count == 0; one.Margin = new Thickness(0, 0, 6, 8);
                AutomationProperties.SetName(one, L.T("Build") + " " + t.Label);
                L.SetLiteral(one, true);
                buttons.Children.Add(one);
            }
            if (busy) { var c = Ui.Button("Cancel", () => _cts?.Cancel(), "Btn.Ghost"); c.Margin = new Thickness(0, 0, 6, 8); buttons.Children.Add(c); }
            sp.Children.Add(buttons);
            if (ready.Count == 0) sp.Children.Add(DialogParts.Banner(Icons.Warn, L.T("No target can build yet: switch one on in Targets, or get its toolchain on the Engine and toolchains page."), "amber"));
            if (_errors.Count > 0) sp.Children.Add(DialogParts.Hint(L.T("Fix the project first: the list is at the top of the Project page.")));

            if (_buildState.Length > 0)
            {
                var state = Text(_buildState, 15, "B.Text", FontWeights.Medium); L.SetLiteral(state, true);
                sp.Children.Add(state);
                if (_buildNow.Length > 0) { var n = Text(_buildNow, 12.5, "B.TextSoft"); L.SetLiteral(n, true); sp.Children.Add(n); }
            }
            _log.Margin = new Thickness(0, 10, 0, 12);
            sp.Children.Add(Stack(_log));

            if (_outputs.Count > 0)
            {
                sp.Children.Add(Caption("Outputs"));
                foreach (var o in _outputs) sp.Children.Add(OutputRow(o));
                var row = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
                if (_outDir != null) { var b = Ui.Button("Open the out folder", () => Launch(_outDir), "Btn.Ghost", Icons.Folder); b.Margin = new Thickness(0, 0, 8, 8); row.Children.Add(b); }
                var test = Ui.Button("Install test all", async () => await Guard(InstallTest), "Btn.Accent", Icons.Shield);
                test.IsEnabled = !busy; test.Margin = new Thickness(0, 0, 8, 8);
                row.Children.Add(test);
                var scripts = Ui.Button("Write the generated scripts", async () => await Guard(WriteScripts), "Btn.Ghost", Icons.Code);
                scripts.IsEnabled = !busy; scripts.Margin = new Thickness(0, 0, 8, 8);
                row.Children.Add(scripts);
                sp.Children.Add(row);
                sp.Children.Add(DialogParts.Hint(L.T("The install test really installs each installer for you only, checks files, PATH, registry and the Apps list, uninstalls it and checks again, and puts your PATH back exactly as it was.")));
            }
            if (_tests.Count > 0)
            {
                sp.Children.Add(Caption("Install test"));
                foreach (var t in _tests)
                {
                    var g = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    var pill = DialogParts.Pill(L.T(t.Ok ? "Passed" : "Failed"), t.Ok ? "mint" : "danger"); pill.Margin = new Thickness(0, 0, 10, 0); pill.VerticalAlignment = VerticalAlignment.Top;
                    g.Children.Add(pill);
                    var d = Text(Label(t.Target) + ": " + t.Detail, 13, "B.Text"); L.SetLiteral(d, true);
                    Grid.SetColumn(d, 1); g.Children.Add(d);
                    sp.Children.Add(g);
                }
            }
            return Scroll(sp);
        }

        private static string Label(string target) => InstallerProjects.Targets.FirstOrDefault(t => t.Id == target)?.Label ?? target;

        private FrameworkElement OutputRow(Output o)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var left = new StackPanel();
            var name = Text(o.Ok ? Path.GetFileName(o.File) : o.Label, 14, "B.Text", FontWeights.Medium); L.SetLiteral(name, true);
            left.Children.Add(name);
            if (o.Ok)
            {
                var meta = Text(o.Label + " · " + Ui.Bytes(o.Size) + " · " + (o.Ms / 1000.0).ToString("0.#") + " s · " + L.T(o.Signed ? "signed" : "unsigned"), 12.5, "B.TextSoft"); L.SetLiteral(meta, true);
                left.Children.Add(meta);
                var sha = Text("SHA-256 " + o.Sha256, 11.5, "B.TextMute"); sha.FontFamily = Ui.Font("F.Mono"); L.SetLiteral(sha, true);
                left.Children.Add(sha);
            }
            else { var err = Text(o.Error, 12.5, "B.Danger"); L.SetLiteral(err, true); left.Children.Add(err); }
            g.Children.Add(left);
            if (o.Ok && File.Exists(o.File))
            {
                var show = Ui.Button("Show", () => { try { Process.Start("explorer.exe", "/select,\"" + o.File + "\""); } catch { } }, "Btn.Ghost", Icons.Folder);
                show.VerticalAlignment = VerticalAlignment.Center;
                AutomationProperties.SetName(show, L.T("Show") + " " + Path.GetFileName(o.File));
                Grid.SetColumn(show, 1); g.Children.Add(show);
            }
            else if (!o.Ok) { var pill = DialogParts.Pill(L.T("Not built"), "danger"); pill.VerticalAlignment = VerticalAlignment.Center; Grid.SetColumn(pill, 1); g.Children.Add(pill); }
            return Card(g);
        }

        private void Log(string line)
        {
            _log.AppendText(line + Environment.NewLine);
            if (_log.LineCount > 4000) _log.Text = string.Join(Environment.NewLine, _log.Text.Split('\n').TakeLast(3000));
            _log.ScrollToEnd();
        }

        /// <summary>Builds the given targets, or every switched-on target whose toolchain is ready.</summary>
        internal async Task BuildTargets(string[] only)
        {
            await SaveNow();
            while (_saving) await Task.Delay(50);
            if (_errors.Count > 0) { _view = "project"; Render(); return; }
            var targets = only ?? InstallerProjects.Targets.Where(t => P.Bool(P.Obj(_p, "targets"), t.Id) && Blocked(t) == null).Select(t => t.Id).ToArray();
            if (targets.Length == 0) { _view = "build"; Render(); return; }
            _cts = new CancellationTokenSource();
            _outputs = new List<Output>(); _tests.Clear(); _log.Clear();
            _view = "build"; _buildState = string.Format(L.T("Building {0} of {1}"), 0, targets.Length); _buildNow = ""; Render();
            int done = 0; var started = DateTime.Now;
            try
            {
                var r = await InstallerEngine.RunAsync(_engine, "build", new[] { _file, string.Join(",", targets) }, onLine: l => Dispatcher.Invoke(() =>
                {
                    var kind = l.Text("kind");
                    var target = l.Text("target") ?? "";
                    if (l.Type == "build" && kind == "start") { _buildNow = Label(target); _buildState = string.Format(L.T("Building {0} of {1}: {2}"), done + 1, targets.Length, Label(target)); Log("== " + Label(target)); Render(); }
                    else if (l.Type == "build" && kind == "log") Log("  " + l.Text("line"));
                    else if (l.Type == "build" && (kind == "done" || kind == "fail"))
                    {
                        done++;
                        var o = ReadOutput(l.Json);
                        _outputs.Add(o);
                        Log(o.Ok ? "  built " + Path.GetFileName(o.File) + "  " + Ui.Bytes(o.Size) + "  " + o.Sha256.Substring(0, Math.Min(16, o.Sha256.Length)) : "  FAILED: " + o.Error);
                        Render();
                    }
                }), ct: _cts.Token);
                _outDir = r.TryGetProperty("outDir", out var od) ? od.GetString() : null;
                int ok = _outputs.Count(o => o.Ok), bad = _outputs.Count - ok;
                var took = DateTime.Now - started;
                _buildState = bad == 0
                    ? string.Format(L.T(ok == 1 ? "{0} installer built in {1}" : "{0} installers built in {1}"), ok, Took(took))
                    : string.Format(L.T("{0} built, {1} did not build"), ok, bad);
                _buildNow = bad == 0 ? "" : L.T("The compiler's last lines are under each one that did not build, and the whole log is above.");
            }
            catch (OperationCanceledException) { _buildState = L.T("Stopped. What was built is kept."); _buildNow = ""; }
            catch (InstallerEngineException ex) { _buildState = L.T("The build did not start"); _buildNow = ex.Message; }
            finally { _cts?.Dispose(); _cts = null; }
            Render();
        }

        private static string Took(TimeSpan t) => t.TotalMinutes >= 1 ? string.Format(L.T("{0} min {1} s"), (int)t.TotalMinutes, t.Seconds) : string.Format(L.T("{0} s"), Math.Max(1, (int)t.TotalSeconds));

        internal static Output ReadOutput(JsonElement j)
        {
            string S(string k) => j.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : "";
            long N(string k) => j.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt64() : 0;
            bool ok = j.TryGetProperty("ok", out var b) && b.ValueKind == JsonValueKind.True;
            bool signed = j.TryGetProperty("signed", out var sg) && sg.ValueKind == JsonValueKind.True;
            return new Output(S("target"), S("label"), ok, S("output"), N("size"), S("sha256"), N("ms"), S("error"), signed);
        }

        private async Task InstallTest()
        {
            var dlg = new ConfirmWindow(L.T("Install test these installers?"),
                L.T("Each installer is really installed for you only, checked (files, PATH, registry and the Apps list), uninstalled and checked again. Your PATH is put back exactly as it was. Nothing is installed for other users and Windows asks nothing."),
                L.T("Install test")) { Owner = this };
            var go = false;
            dlg.Confirmed += _ => go = true;
            dlg.ShowDialog();
            if (!go) return;
            _cts = new CancellationTokenSource();
            _tests.Clear(); _buildState = L.T("Install testing…"); _buildNow = ""; Render();
            try
            {
                var r = await InstallerEngine.RunAsync(_engine, "test", new[] { _file }, onLine: l => Dispatcher.Invoke(() => Log((l.Text("target") is string t && t.Length > 0 ? Label(t) + ": " : "") + l.Text("line"))), ct: _cts.Token);
                foreach (var x in r.GetProperty("results").EnumerateArray())
                    _tests.Add((x.GetProperty("target").GetString(), x.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.True, x.TryGetProperty("detail", out var d) ? d.GetString() : ""));
                int pass = _tests.Count(t => t.Ok);
                _buildState = pass == _tests.Count ? string.Format(L.T("Install test passed for all {0}"), pass) : string.Format(L.T("Install test: {0} passed, {1} failed"), pass, _tests.Count - pass);
            }
            catch (OperationCanceledException) { _buildState = L.T("Install test stopped."); }
            finally { _cts?.Dispose(); _cts = null; }
            Render();
        }

        private async Task WriteScripts()
        {
            var r = await InstallerEngine.RunAsync(_engine, "scripts", new[] { _file });
            var paths = r.GetProperty("scripts").EnumerateArray().Select(x => x.GetString()).ToList();
            foreach (var p in paths) Log("wrote " + p);
            Say(string.Format(L.T("Wrote {0} scripts."), paths.Count));
            if (paths.Count > 0) Launch(Path.GetDirectoryName(paths[0]));
        }

        // -------------------------------------------------------------- convert

        private async Task Convert()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = L.T("Choose an installer to convert"),
                Filter = "Installers (*.msi;*.exe;*.nupkg;*.zip;*.7z;*.msix)|*.msi;*.exe;*.nupkg;*.zip;*.7z;*.msix|All files (*.*)|*.*",
            };
            if (dlg.ShowDialog(this) != true) return;
            await ConvertFile(dlg.FileName, false);
        }

        internal async Task ConvertFile(string installer, bool capture)
        {
            _cts = new CancellationTokenSource();
            _log.Clear(); _report = null; _reportProject = null;
            _view = "convert"; _buildState = string.Format(L.T("Reading {0}…"), Path.GetFileName(installer)); Render();
            try
            {
                var (file, report) = await InstallerProjects.ConvertAsync(_engine, installer, capture, line => Dispatcher.Invoke(() => Log(line)), _cts.Token);
                _report = report; _reportProject = file;
                _buildState = string.Format(L.T("{0} is now a project"), Path.GetFileName(installer));
            }
            catch (InstallerEngineException ex) when (!capture && ex.Message.IndexOf("capture", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                _buildState = L.T("This installer can only be read by installing it");
                _buildNow = ex.Message;
                _cts?.Dispose(); _cts = null;
                var ask = new ConfirmWindow(L.T("Capture by installing?"),
                    L.T("The engine cannot read this installer's files directly. It can install it silently for you only into a throwaway folder, copy what it installed, and uninstall it again. Only do this with an installer you trust."),
                    L.T("Capture it")) { Owner = this };
                var go = false;
                ask.Confirmed += _ => go = true;
                ask.ShowDialog();
                if (go) { await ConvertFile(installer, true); return; }
            }
            finally { _cts?.Dispose(); _cts = null; }
            RenderLeft(); Render();
        }

        private FrameworkElement ConvertView()
        {
            var sp = new StackPanel();
            sp.Children.Add(Own(_errorHost));
            var head = Text(_buildState, 16, "B.Text", FontWeights.Medium); L.SetLiteral(head, true);
            sp.Children.Add(head);
            if (_buildNow.Length > 0) { var n = Text(_buildNow, 12.5, "B.TextSoft"); L.SetLiteral(n, true); sp.Children.Add(n); }
            if (_report is JsonElement r)
            {
                string S(string k) => r.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : "";
                var meta = Text(string.Format(L.T("{0} · {1} files, each checked by SHA-256 against the installer · read by {2}"), S("formatLabel"), r.TryGetProperty("files", out var f) ? f.GetInt32() : 0, S("method")), 12.5, "B.TextSoft");
                L.SetLiteral(meta, true); meta.Margin = new Thickness(0, 6, 0, 10);
                sp.Children.Add(meta);
                var read = new StackPanel();
                read.Children.Add(Text(L.T("Read"), 13.5, "B.Text", FontWeights.Medium));
                foreach (var x in r.GetProperty("read").EnumerateArray()) { var t = Text("•  " + x.GetString(), 12.5, "B.TextSoft"); L.SetLiteral(t, true); read.Children.Add(t); }
                var notRead = new StackPanel();
                notRead.Children.Add(Text(L.T("Not carried over"), 13.5, "B.Text", FontWeights.Medium));
                var nr = r.GetProperty("notRead").EnumerateArray().ToList();
                if (nr.Count == 0) notRead.Children.Add(Text(L.T("Nothing noted."), 12.5, "B.TextSoft"));
                foreach (var x in nr) { var t = Text("•  " + x.GetString(), 12.5, "B.Amber"); L.SetLiteral(t, true); notRead.Children.Add(t); }
                sp.Children.Add(new Panes(14, (Card(read), 240, 1), (Card(notRead), 240, 1)));
                sp.Children.Add(DialogParts.Hint(L.T("The full report, with every file and its SHA-256, is saved beside the project as conversion-report.md.")));
                var open = Ui.Button("Open the project", async () => await Guard(() => OpenProject(_reportProject, "project")), "Btn.Accent", Icons.Pencil);
                open.HorizontalAlignment = HorizontalAlignment.Left; open.Margin = new Thickness(0, 10, 0, 0);
                sp.Children.Add(open);
            }
            if (_cts != null) { var c = Ui.Button("Cancel", () => _cts?.Cancel(), "Btn.Ghost"); c.HorizontalAlignment = HorizontalAlignment.Left; sp.Children.Add(c); }
            _log.Margin = new Thickness(0, 12, 0, 0);
            sp.Children.Add(Stack(_log));
            return Scroll(sp);
        }
    }
}
