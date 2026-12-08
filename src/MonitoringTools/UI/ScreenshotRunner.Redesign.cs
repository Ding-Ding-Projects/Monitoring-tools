using System;
using System.Threading.Tasks;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    // Captures for the redesigned shell: the grouped rail, the breadcrumb header and Home.
    public static partial class ScreenshotRunner
    {
        private static async Task RedesignScenes(ControlCentreWindow cc)
        {
            var s = Settings.Current;
            var saved = (s.ThemeMode, cc.Width);
            async Task Pass(string theme)
            {
                s.ThemeMode = theme; Appearance.Apply(); await Task.Delay(500);
                foreach (var (key, name, caption) in new[]
                {
                    ("home.overview", "home", "Home: the grouped rail, the breadcrumb, status tiles, recent copies, quick actions and latest activity"),
                    ("network.dns", "dns", "Network and system > DNS: the rail opens its group and the breadcrumb names the sub-page"),
                    ("settings.appearance", "appearance", "Settings and help > Appearance in the grouped shell"),
                })
                {
                    cc.NavigateSub(key); await Task.Delay(900);
                    // captures for the public record never show a folder under the user profile
                    var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                    foreach (var t in SelfTest.Descend<System.Windows.Controls.TextBlock>(cc))
                        if (t.Text != null && t.Text.Contains(home, StringComparison.OrdinalIgnoreCase)) t.Text = t.Text.Replace(home, "%USERPROFILE%", StringComparison.OrdinalIgnoreCase);
                    await Shot(cc, "redesign-" + name + "-" + theme, caption + " (" + theme + " theme)", 300);
                }
            }
            try
            {
                await Pass("dark");
                await Pass("light");
                s.ThemeMode = "dark"; Appearance.Apply();
                cc.Width = 760; cc.NavigateSub("home.overview"); await Task.Delay(900);
                await Shot(cc, "redesign-narrow-dark", "Home at a narrow width: the rail folds to icons", 300);
            }
            finally { s.ThemeMode = saved.ThemeMode; cc.Width = saved.Width; Appearance.Apply(); }
        }
    }
}
