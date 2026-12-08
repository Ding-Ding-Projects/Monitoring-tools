using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        private static InstallOutcome Failure() => new InstallOutcome
        {
            Ok = false, What = "Gyan.FFmpeg", Where = "winget", Command = "winget install Gyan.FFmpeg --token ghp_abcdefghijklmnopqrstuvwxyz0123", ExitCode = -1978335212,
            Took = TimeSpan.FromSeconds(41), Source = "Install from the clipboard", OutputTail = "Found FFmpeg [Gyan.FFmpeg]\nNo applicable installer found; see logs for more details.",
        };

        private static string StageText(Window w) => string.Join(" | ", Descend<TextBlock>(w).Select(t => t.Text).Where(t => !string.IsNullOrEmpty(t)));

        /// <summary>Install takeover: a failure stays until dismissed, a success leaves by itself, secrets are masked, and the switch falls back.</summary>
        private static async Task InstallStageChecksAsync(string dir)
        {
            var s = Settings.Current;
            var (take, low, motion, stay) = (s.InstallTakeover, s.AdhdLowStimulation, s.MotionMode, InstallStage.SuccessStay);
            try
            {
                s.InstallTakeover = true; s.AdhdLowStimulation = false;
                await CheckAsync("install stage: a failure takes over and stays until it is dismissed, with every fact shown", async () =>
                {
                    if (!InstallStage.Show(Failure())) return "the takeover did not show";
                    var w = InstallStage.Current;
                    await Wave6Flows.Settle(w, 400);
                    await Task.Delay(TimeSpan.FromSeconds(9));   // longer than a success stays
                    if (InstallStage.Current != w || !w.IsVisible) return "the failure left by itself";
                    var text = StageText(w);
                    foreach (var need in new[] { "Installation failed", "Gyan.FFmpeg", "-1978335212", "41 s", "No applicable installer found" })
                        if (!text.Contains(need)) return "missing: " + need;
                    if (text.Contains("ghp_abcdefghijklmnopqrstuvwxyz0123")) return "the token in the command was shown";
                    var dismiss = Descend<Button>(w).FirstOrDefault(b => System.Windows.Automation.AutomationProperties.GetName(b) == "Dismiss the failure");
                    if (dismiss == null) return "no dismiss button";
                    dismiss.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                    await Task.Delay(600);
                    return InstallStage.Current == null ? null : "dismiss did not close it";
                });

                await CheckAsync("install stage: a success celebrates and leaves by itself; Escape closes either one at once", async () =>
                {
                    InstallStage.SuccessStay = TimeSpan.FromSeconds(1.5);
                    InstallStage.Show(new InstallOutcome { Ok = true, What = "Gyan.FFmpeg 7.1", Where = "winget", Command = "winget install Gyan.FFmpeg", ExitCode = 0, Took = TimeSpan.FromSeconds(12) });
                    var w = InstallStage.Current;
                    await Wave6Flows.Settle(w, 300);
                    if (!StageText(w).Contains("Installed")) return "no success heading";
                    await Task.Delay(2500);
                    if (InstallStage.Current != null) return "the success did not leave by itself";
                    InstallStage.Show(Failure());
                    w = InstallStage.Current; await Wave6Flows.Settle(w, 300);
                    var esc = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(w), 0, Key.Escape) { RoutedEvent = Keyboard.PreviewKeyDownEvent };
                    w.RaiseEvent(esc);
                    await Task.Delay(600);
                    return InstallStage.Current == null ? null : "Escape did not dismiss the failure";
                });

                await CheckAsync("install stage: with reduced motion every fact is still there; off or in low stimulation it falls back to a notification", async () =>
                {
                    s.MotionMode = "on";
                    InstallStage.Show(Failure());
                    var w = InstallStage.Current; await Wave6Flows.Settle(w, 300);
                    var text = StageText(w);
                    w.Close();
                    if (!text.Contains("-1978335212") || !text.Contains("Stays until you dismiss it")) return "reduced motion lost a fact: " + text;
                    s.InstallTakeover = false;
                    if (InstallStage.Show(Failure())) return "showed with the switch off";
                    s.InstallTakeover = true; s.AdhdLowStimulation = true;
                    if (InstallStage.Show(Failure())) return "showed in low stimulation";
                    return null;
                });

                Check("install stage: passwords, tokens and keys are masked in a shown command", () =>
                {
                    var m = InstallStage.Mask("choco install x --password \"hunter 2\" --api-key=abc123 https://me:pw@host/x token=zzz");
                    foreach (var leak in new[] { "hunter 2", "abc123", ":pw@", "zzz" }) if (m.Contains(leak)) return "still shown: " + leak + " in " + m;
                    if (!m.Contains("choco install x")) return "masked too much: " + m;
                    return null;
                });
            }
            finally
            {
                InstallStage.Current?.Close();
                s.InstallTakeover = take; s.AdhdLowStimulation = low; s.MotionMode = motion; InstallStage.SuccessStay = stay;
            }
        }
    }
}
