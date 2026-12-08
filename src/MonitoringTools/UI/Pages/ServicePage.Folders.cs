using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public partial class ControlCentreWindow
    {
        private CancellationTokenSource _profileCts;

        /// <summary>
        /// Service page: choose the profile folder and the save folder with a real folder picker, see the current and default
        /// locations, copy the profile with every file checked or start fresh, and see the profile's Git history.
        /// </summary>
        private FrameworkElement FoldersCard()
        {
            var s = Settings.Current;
            var c = new StackPanel();
            c.Children.Add(CardTitle("Profile and save folders",
                "Where the app keeps its settings, history and scripts, and where it saves what it makes. The profile folder is kept in Git, so every change can be seen and restored."));

            // profile folder: current, default, and what the next start uses
            c.Children.Add(FolderLine("Profile folder", Settings.DataDir));
            c.Children.Add(FolderLine("Default", Settings.DataDirOverride ?? ProfileFolder.DefaultDir));
            var state = new TextBlock { Style = Ui.Style("T.Body"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 8) };
            AutomationProperties.SetLiveSetting(state, AutomationLiveSetting.Polite);
            if (ProfileFolder.RestartNeeded) { state.Text = Core.Language.T("A new profile folder is ready. It is used from the next start; the current folder stays where it is."); state.Foreground = Ui.Res("B.Amber"); }
            else { state.Text = Core.Language.T(ProfileFolder.IsDefault ? "In use: the default folder." : "In use: the folder you chose."); state.Foreground = Ui.Res("B.TextSoft"); }
            c.Children.Add(state);
            if (ProfileFolder.RestartNeeded) c.Children.Add(FolderLine("Next start", ProfileFolder.Pending));

            var choice = new StackPanel();
            var progress = new TextBlock { Style = Ui.Style("T.Body"), TextWrapping = TextWrapping.Wrap, Foreground = Ui.Res("B.TextSoft") };
            AutomationProperties.SetLiveSetting(progress, AutomationLiveSetting.Polite);

            var row = new WrapPanel();
            row.Children.Add(Ui.Button("Choose a profile folder…", () =>
            {
                var dlg = new Microsoft.Win32.OpenFolderDialog { Title = Core.Language.T("Choose a new profile folder") };
                if (dlg.ShowDialog(this) != true) return;
                var target = dlg.FolderName;
                choice.Children.Clear(); progress.Text = "";
                var why = ProfileFolder.Validate(target);
                if (why != null) { progress.Text = Core.Language.T(why); progress.Foreground = Ui.Res("B.Amber"); choice.Children.Add(progress); return; }
                choice.Children.Add(FolderLine("New folder", target));
                bool existing = File.Exists(Path.Combine(target, "settings.json"));
                var go = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
                async void Run(ProfileFolder.Mode mode)
                {
                    if (_profileCts != null) return;
                    _profileCts = new CancellationTokenSource();
                    progress.Foreground = Ui.Res("B.TextSoft");
                    progress.Text = Core.Language.T(mode == ProfileFolder.Mode.Copy ? "Copying and checking every file…" : "Starting a fresh profile…");
                    var report = new Progress<(int Done, int Total, string File)>(p => progress.Text = string.Format(Core.Language.T("Copied and checked {0} of {1} files."), p.Done, p.Total));
                    var err = await ProfileFolder.SwitchAsync(target, mode, report, _profileCts.Token);
                    _profileCts.Dispose(); _profileCts = null;
                    if (err != null) { progress.Text = Core.Language.T(err); progress.Foreground = Ui.Res("B.Danger"); return; }
                    Navigate("service", animate: false);
                }
                var copy = Ui.Button(existing ? "Use the profile already there" : "Copy my profile there", () => Run(ProfileFolder.Mode.Copy), "Btn.Accent", Icons.Folder);
                var fresh = Ui.Button("Start fresh there", () =>
                {
                    var dlg2 = new ConfirmWindow(Core.Language.T("Start a fresh profile there?"), Core.Language.T("The next start uses default settings in the new folder. Your current profile stays where it is and can be chosen again."), Core.Language.T("Start fresh"));
                    dlg2.Confirmed += _ => Run(ProfileFolder.Mode.Fresh);
                    dlg2.Show();
                }, "Btn.Ghost");
                var cancel = Ui.Button("Cancel", () => { _profileCts?.Cancel(); choice.Children.Clear(); }, "Btn.Ghost");
                go.Children.Add(copy);
                if (!existing) go.Children.Add(fresh);
                go.Children.Add(cancel);
                choice.Children.Add(go);
                choice.Children.Add(progress);
            }, "Btn.Ghost", Icons.Folder));
            if (!ProfileFolder.IsDefault || ProfileFolder.RestartNeeded)
                row.Children.Add(Ui.Button("Use the default folder again", () =>
                {
                    ProfileFolder.ResetPointer();
                    Navigate("service", animate: false);
                }, "Btn.Ghost", Icons.Restart));
            row.Children.Add(Ui.Button("Open the profile folder", () => Process.Start(new ProcessStartInfo(Settings.DataDir) { UseShellExecute = true }), "Btn.Ghost", Icons.Folder));
            if (ProfileFolder.RestartNeeded) row.Children.Add(Ui.Button("Restart now", ProfileFolder.Restart, "Btn.Accent", Icons.Restart));
            c.Children.Add(row);
            c.Children.Add(choice);

            // the profile's Git history
            var git = new TextBlock { Style = Ui.Style("T.Body"), TextWrapping = TextWrapping.Wrap, Foreground = Ui.Res("B.TextSoft"), Margin = new Thickness(0, 12, 0, 6) };
            int versions = ProfileRepo.Count();
            git.Text = versions > 0 ? string.Format(Core.Language.T("Kept in Git: {0} saved versions. Caches, logs and downloads stay out."), versions)
                                    : Core.Language.T("Not kept in Git yet. The first version is saved at the next settings change.");
            c.Children.Add(git);
            var gitRow = new WrapPanel();
            gitRow.Children.Add(Ui.Button("Save a version now", () =>
            {
                System.Threading.Tasks.Task.Run(() => { ProfileRepo.Ensure(Settings.DataDir); ProfileRepo.CommitNow("Saved from Settings"); })
                    .ContinueWith(_ => Dispatcher.BeginInvoke(new Action(() => Navigate("service", animate: false))));
            }, "Btn.Ghost", Icons.Git));
            c.Children.Add(gitRow);

            // save folder: where saved clipboard pictures, sound and text go
            var saveTitle = new TextBlock { Text = "Save folder", Style = Ui.Style("T.Title"), FontSize = 15, Margin = new Thickness(0, 16, 0, 4) };
            c.Children.Add(saveTitle);
            c.Children.Add(FolderLine("Save folder", s.ResolvedMediaFolder));
            var saveRow = new WrapPanel();
            saveRow.Children.Add(Ui.Button("Choose a save folder…", () =>
            {
                var dlg = new Microsoft.Win32.OpenFolderDialog { Title = Core.Language.T("Choose where the app saves files") };
                if (dlg.ShowDialog(this) != true) return;
                s.MediaSaveFolder = dlg.FolderName;
                Settings.Save();
                Navigate("service", animate: false);
            }, "Btn.Ghost", Icons.Folder));
            if (!string.IsNullOrWhiteSpace(s.MediaSaveFolder))
                saveRow.Children.Add(Ui.Button("Use the default save folder", () => { s.MediaSaveFolder = ""; Settings.Save(); Navigate("service", animate: false); }, "Btn.Ghost", Icons.Restart));
            saveRow.Children.Add(Ui.Button("Open the save folder", () => { Directory.CreateDirectory(s.ResolvedMediaFolder); Process.Start(new ProcessStartInfo(s.ResolvedMediaFolder) { UseShellExecute = true }); }, "Btn.Ghost", Icons.Folder));
            c.Children.Add(saveRow);
            return c;
        }

        /// <summary>A label above a folder path, the path in its own mono line so it wraps and is never mixed into a sentence.</summary>
        private static FrameworkElement FolderLine(string label, string path)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 4, 0, 2) };
            sp.Children.Add(new TextBlock { Text = label, Style = Ui.Style("T.Body"), FontSize = 12, Foreground = Ui.Res("B.TextMute"), TextWrapping = TextWrapping.Wrap });
            var p = Ui.Mono(path ?? "", Ui.Res("B.Text"), 12);
            p.TextWrapping = TextWrapping.Wrap;
            Core.Language.SetLiteral(p, true);   // a path is the same in every language
            sp.Children.Add(p);
            AutomationProperties.SetName(sp, Core.Language.T(label) + ": " + path);
            return sp;
        }
    }
}
