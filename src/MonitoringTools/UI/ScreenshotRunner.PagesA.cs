using System;
using System.Threading.Tasks;
using MonitoringTools.Core;

namespace MonitoringTools.UI
{
    // Captures for the Clipboard, Files and media, and Network and system sub-pages with their section tabs.
    public static partial class ScreenshotRunner
    {
        private static async Task PagesAScenes(ControlCentreWindow cc)
        {
            var s = Settings.Current;
            var saved = (s.ThemeMode, cc.Width);
            async Task Pass(string theme)
            {
                s.ThemeMode = theme; Appearance.Apply(); await Task.Delay(500);
                foreach (var (key, section, name, caption) in new[]
                {
                    ("clipboard.history", "", "history", "History: section tabs, the list and its search"),
                    ("clipboard.history", "repo", "history-repo", "History > Repository: status, switch and size"),
                    ("clipboard.toasts", "toasts", "toasts", "Toasts and behaviour > Toasts"),
                    ("clipboard.toasts", "install", "toasts-install", "Toasts and behaviour > Install commands"),
                    ("clipboard.sounds", "", "sounds", "Sounds and media with the Hear a cue buttons"),
                    ("files.convert", "try", "convert", "Convert > Try a command"),
                    ("files.convert", "formats", "convert-formats", "Convert > Formats"),
                    ("files.draw", "", "draw", "Draw"),
                    ("files.base64", "", "base64", "Base64 with its empty result state"),
                    ("files.vdisks", "library", "vdisks", "Virtual disks > Library"),
                    ("files.vdisks", "pack", "vdisks-pack", "Virtual disks > Quick pack"),
                    ("files.vdisks", "new", "vdisks-new", "Virtual disks > New disk"),
                    ("files.vdisks", "setup", "vdisks-setup", "Virtual disks > Setup"),
                    ("network.internet", "connection", "internet", "Internet > Connection"),
                    ("network.internet", "ip", "internet-ip", "Internet > Public IP"),
                    ("network.dns", "", "dns", "DNS profiles"),
                    ("network.health", "live", "health", "Health > Live readings"),
                    ("network.health", "warnings", "health-warnings", "Health > Warnings"),
                    ("network.drives", "drives", "drives", "Drives > Drives"),
                    ("network.drives", "clean", "drives-clean", "Drives > Clean up"),
                    ("network.drives", "folders", "drives-folders", "Drives > Largest folders"),
                })
                {
                    cc.NavigateSub(key);
                    if (section != "") cc.NavigateSection(key, section);
                    await Task.Delay(900);
                    var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                    foreach (var t in SelfTest.Descend<System.Windows.Controls.TextBlock>(cc))
                        if (t.Text != null && t.Text.Contains(home, StringComparison.OrdinalIgnoreCase)) t.Text = t.Text.Replace(home, "%USERPROFILE%", StringComparison.OrdinalIgnoreCase);
                    await Shot(cc, "pagesa-" + name + "-" + theme, caption + " (" + theme + " theme)", 300);
                }
            }
            try
            {
                await Pass("dark");
                await Pass("light");
                s.ThemeMode = "dark"; Appearance.Apply();
                cc.Width = 760;
                foreach (var (key, section, name) in new[] { ("clipboard.history", "", "history"), ("network.drives", "drives", "drives"), ("files.vdisks", "library", "vdisks") })
                {
                    cc.NavigateSub(key); if (section != "") cc.NavigateSection(key, section); await Task.Delay(900);
                    await Shot(cc, "pagesa-narrow-" + name, name + " at a narrow width: the section tabs scroll sideways", 300);
                }
            }
            finally { s.ThemeMode = saved.ThemeMode; cc.Width = saved.Width; Appearance.Apply(); }
        }
    }
}
