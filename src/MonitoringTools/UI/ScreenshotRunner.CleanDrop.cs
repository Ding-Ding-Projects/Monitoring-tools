using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    // Captures for the clean-up reminder (its toast and its Modes card) and the path drop helper in each state.
    public static partial class ScreenshotRunner
    {
        private static async Task CleanDropScenes(ControlCentreWindow cc)
        {
            void ScrollTo(string text)
            {
                cc.UpdateLayout();
                var target = SelfTest.Descend<TextBlock>(cc).FirstOrDefault(t => (t.Text ?? "").StartsWith(text));
                if (target == null) { cc.Scroller.ScrollToTop(); return; }
                var top = target.TranslatePoint(new Point(0, 0), cc.Scroller);
                cc.Scroller.ScrollToVerticalOffset(Math.Max(0, cc.Scroller.VerticalOffset + top.Y - 24));
            }

            cc.Navigate("modes");
            await Task.Delay(700);
            ScrollTo("Clean-up reminder");
            await Shot(cc, "cleanmess-settings", "Modes: the clean-up reminder card, with the full reason, the interval and the preview button", 600);

            var s = Settings.Current; var mode = s.LanguageMode;
            foreach (var (m, name, caption) in new[]
            {
                (LanguageMode.English, "cleanmess-toast", "The clean-up reminder toast: it never takes the keyboard and always gives the reason"),
                (LanguageMode.Cantonese, "cleanmess-toast-cantonese", "The clean-up reminder toast in Cantonese"),
            })
            {
                s.LanguageMode = m; Language.Refresh();
                var w = App.Toasts.ShowCleanMess();
                await Task.Delay(400); Language.Refresh();
                await Shot(w, name, caption, 1600);
                w.Close();
            }
            s.LanguageMode = mode; Language.Refresh();

            // The drop helper: idle on the Modes page settings file box, then each state on the Tools page publish folder box.
            ScrollTo("Settings file");
            await Shot(cc, "drop-helper-idle", "Modes: the settings file box with its drop helper beside the Browse button (idle)", 600);
            var box = SelfTest.Descend<TextBox>(cc).FirstOrDefault(b => AutomationProperties.GetName(b) == "Settings file path");
            var helper = box == null ? null : PathDropHelper.GetHelper(box);
            if (helper == null) return;
            var work = Path.Combine(Path.GetTempPath(), "mt-capture-drop", "settings"); Directory.CreateDirectory(work);
            var file = Path.Combine(work, "rules.json"); File.WriteAllText(file, "{}");
            box.Text = "";
            helper.ShowOverForCapture();
            await Shot(cc, "drop-helper-over", "Modes: a file dragged over the drop helper beside the settings file box", 500);
            helper.Take(new[] { work });
            await Shot(cc, "drop-helper-refused", "Modes: a folder dropped on the settings file box is refused with the reason, and the box keeps its value", 500);
            helper.Take(new[] { file });
            await Shot(cc, "drop-helper-accepted", "Modes: a .json file dropped on the helper fills the settings file box", 500);
        }
    }
}
