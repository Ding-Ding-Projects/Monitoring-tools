using System;
using System.Threading.Tasks;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    // Captures for the install takeover and the Service page's command line card.
    public static partial class ScreenshotRunner
    {
        private static async Task InstallStageScenes(ControlCentreWindow cc)
        {
            var s = Settings.Current;
            var (take, motion, stay, mode) = (s.InstallTakeover, s.MotionMode, InstallStage.SuccessStay, s.LanguageMode);
            try
            {
                s.InstallTakeover = true; InstallStage.SuccessStay = TimeSpan.FromMinutes(5);
                var ok = new InstallOutcome { Ok = true, What = "Gyan.FFmpeg 7.1", Where = "winget", Command = "winget install -e --id Gyan.FFmpeg", ExitCode = 0, Took = TimeSpan.FromSeconds(38), Source = "Install from the clipboard" };
                ok.Recovery.Add(("Open log", () => { })); ok.Recovery.Add(("Copy summary", () => { }));
                var bad = new InstallOutcome
                {
                    Ok = false, What = "Gyan.FFmpeg", Where = "winget", Command = "winget install -e --id Gyan.FFmpeg", ExitCode = -1978335212, Took = TimeSpan.FromSeconds(41),
                    Source = "Install from the clipboard", OutputTail = "Found FFmpeg [Gyan.FFmpeg] Version 7.1\nThis application is licensed to you by its owner.\nNo applicable installer found; see logs for more details.",
                };
                bad.Recovery.Add(("Try again", () => { })); bad.Recovery.Add(("Open log", () => { })); bad.Recovery.Add(("Copy summary", () => { }));

                s.MotionMode = "off";
                InstallStage.Show(ok);
                await Shot(InstallStage.Current, "install-stage-success", "Install takeover: a finished install celebrates with what, where, the command, exit code and time, then leaves by itself", 700);
                InstallStage.Current?.Close();
                InstallStage.Show(bad);
                await Shot(InstallStage.Current, "install-stage-failure", "Install takeover: a failed install raises an alarm with the exit code and last output lines, and stays until dismissed", 900);
                InstallStage.Current?.Close();
                s.MotionMode = "on";
                InstallStage.Show(bad);
                await Shot(InstallStage.Current, "install-stage-failure-still", "Install takeover with reduced motion: every fact, no movement", 300);
                InstallStage.Current?.Close();
                s.LanguageMode = LanguageMode.Cantonese; Language.Refresh();
                InstallStage.Show(bad);
                Language.Refresh(InstallStage.Current);
                await Shot(InstallStage.Current, "install-stage-cantonese", "Install takeover in Cantonese", 400);
                InstallStage.Current?.Close();
                s.LanguageMode = mode; Language.Refresh();

                cc.Navigate("service", animate: false); await Task.Delay(500); cc.Scroller.ScrollToTop();
                // The service line names the real program folder; a capture for the public record never shows it.
                foreach (var t in SelfTest.Descend<System.Windows.Controls.TextBlock>(cc))
                    if (t.Text != null && t.Text.StartsWith("running ", StringComparison.Ordinal)) t.Visibility = System.Windows.Visibility.Collapsed;
                cc.UpdateLayout();
                await Shot(cc, "service-command-line", "Service: the Command line card says whether monitoring-tools is on PATH and why", 400);
            }
            finally
            {
                InstallStage.Current?.Close();
                s.InstallTakeover = take; s.MotionMode = motion; InstallStage.SuccessStay = stay; s.LanguageMode = mode; Language.Refresh();
            }
        }
    }
}
