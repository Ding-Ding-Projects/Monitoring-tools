using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    // Captures for "Update coming soon" on the About page, driven by recorded release-workflow replies.
    public static partial class ScreenshotRunner
    {
        /// <summary>The About page lists real folder paths; captures for the public record never show them.</summary>
        private static void HidePaths(ControlCentreWindow cc)
        {
            cc.UpdateLayout();
            var title = SelfTest.Descend<TextBlock>(cc).FirstOrDefault(t => t.Text is "Where things live" or "檔案位置");
            for (DependencyObject d = title; d != null; d = System.Windows.Media.VisualTreeHelper.GetParent(d))
                if (d is Border b && b.Parent is Panel) { b.Visibility = Visibility.Collapsed; break; }
            cc.UpdateLayout();
        }

        private static async Task ComingSoonScenes(ControlCentreWindow cc)
        {
            var installed = new Version(1, 0, 76);
            var now = DateTimeOffset.Parse("2026-12-07T10:10:00Z");
            async Task Use(System.Collections.Generic.Dictionary<string, string> f, DateTimeOffset at)
            {
                BuildWatch.ResetForTest();
                BuildWatch.NowForTest = () => at;
                ControlCentreWindow.ComingNowForTest = () => at;
                BuildWatch.FetchForTest = path => Task.FromResult(f.FirstOrDefault(kv => path.StartsWith(kv.Key, StringComparison.Ordinal)).Value);
                await BuildWatch.RefreshAsync(installed);
                cc.Navigate("about", animate: false);
                await Task.Delay(500);
                HidePaths(cc);
                cc.Scroller.ScrollToTop();
            }
            try
            {
                cc._comingDetailOpen = false; cc._comingProblemsOpen = false;
                await Use(SelfTest.ComingSoonFixture("1.0.76", "in_progress", null, "in_progress", null), now);
                await Shot(cc, "coming-soon-building", "About: Update coming soon while version 1.0.77 builds, with six stages, an estimate and what it will contain", 600);

                cc._comingDetailOpen = true;
                cc.Navigate("about", animate: false); await Task.Delay(400); HidePaths(cc);
                await Shot(cc, "coming-soon-detail", "About: the run detail with every job and step, its runner, times and progress", 600);

                cc._comingDetailOpen = false; cc._comingProblemsOpen = true;
                await Use(SelfTest.ComingSoonFixture("1.0.76", "completed", "failure", "completed", "failure", annotation: true), now);
                await Shot(cc, "coming-soon-failed", "About: a failed build leads with its first problem and lists every recorded problem", 600);

                var wide = cc.Width;
                cc._comingProblemFilter = "failure"; cc.Width = 720;
                await Use(SelfTest.ComingSoonFixture("1.0.76", "completed", "failure", "completed", "failure", annotation: true), now);
                await Task.Delay(300);
                await Shot(cc, "coming-soon-narrow", "About: at the narrowest window the stage rows stack, and the problem list is filtered to errors", 600);
                cc.Width = wide; cc._comingProblemFilter = "all";

                cc._comingProblemsOpen = false;
                await Use(SelfTest.ComingSoonFixture("1.0.76", "in_progress", null, "in_progress", null), now.AddMinutes(30));
                await Shot(cc, "coming-soon-stalled", "About: a build with no stage change for 20 minutes says it is stalled", 600);

                await Use(SelfTest.ComingSoonFixture("1.0.77", "completed", "success", "completed", "success"), now);
                await Shot(cc, "coming-soon-published", "About: once published, the block becomes the ordinary update offer", 600);

                var s = Settings.Current; var mode = s.LanguageMode;
                s.LanguageMode = LanguageMode.Cantonese; Language.Refresh();
                await Use(SelfTest.ComingSoonFixture("1.0.76", "in_progress", null, "in_progress", null), now);
                Language.Refresh(); await Task.Delay(300);
                await Shot(cc, "coming-soon-cantonese", "About: Update coming soon in Cantonese", 600);
                s.LanguageMode = mode; Language.Refresh();
            }
            finally
            {
                BuildWatch.ResetForTest();
                ControlCentreWindow.ComingNowForTest = null;
                cc._comingDetailOpen = false; cc._comingProblemsOpen = false; cc._comingProblemFilter = "all";
            }
        }
    }
}
