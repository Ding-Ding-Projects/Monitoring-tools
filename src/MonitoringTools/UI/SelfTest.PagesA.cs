using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Controls;
using MonitoringTools.Core;
using MonitoringTools.Clip;

namespace MonitoringTools.UI
{
    // Checks for the Clipboard, Files and media, and Network and system sub-pages: each opens, shows its section tabs,
    // and every control group the coverage list names is reachable in the section that holds it.
    public static partial class SelfTest
    {
        /// <summary>Sub-page key, the section tab ids the page shows, written by hand.</summary>
        private static readonly (string Key, string[] Tabs)[] PagesASubPages =
        {
            ("clipboard.history", new[] { "memory", "repo" }),
            ("clipboard.toasts", new[] { "toasts", "install" }),
            ("clipboard.sounds", new string[0]),
            ("files.convert", new[] { "try", "formats" }),
            ("files.draw", new string[0]),
            ("files.base64", new string[0]),
            ("network.internet", new[] { "connection", "ip" }),
            ("network.dns", new string[0]),
            ("network.health", new[] { "live", "warnings" }),
            ("network.drives", new[] { "drives", "clean", "folders" }),
        };

        /// <summary>Coverage id, sub-page, section ("" for a page without tabs) and a text fragment that proves the group is on the page.</summary>
        private static readonly (string Id, string Sub, string Section, string Text)[] PagesACoverage =
        {
            ("clipboard.toasts", "clipboard.toasts", "toasts", "Clipboard toasts"),
            ("clipboard.install", "clipboard.toasts", "install", "Install copied commands automatically"),
            ("clipboard.sound", "clipboard.sounds", "", "Sound effects"),
            ("clipboard.media", "clipboard.sounds", "", "Media folder"),
            ("network.publicip", "network.internet", "ip", "Public IP"),
            ("network.dns", "network.dns", "", "DNS profiles"),
            ("conversion.formats", "files.convert", "formats", "Formats"),
            ("tools.draw", "files.draw", "", "Drawing and annotation"),
            ("tools.base64", "files.base64", "", "Base64 beside the file"),
            ("vdisks.quickpack", "files.vdisks", "pack", "Quick pack"),
            ("vdisks.create", "files.vdisks", "new", "New virtual disk"),
            ("vdisks.routes", "files.vdisks", "setup", "Ways this computer can work with virtual disks"),
            ("health.live", "network.health", "live", "Live readings"),
            ("health.warnings", "network.health", "warnings", "Warnings"),
            ("health.windowstools", "network.health", "live", "More from Windows"),
        };

        private static System.Windows.DependencyObject PgA(ControlCentreWindow cc) { cc.UpdateLayout(); return cc.Page.Content as System.Windows.DependencyObject; }

        private static async Task PagesAChecksAsync(string dir)
        {
            var s = Settings.Current;
            var savedRepo = (s.ClipRepoEnabled, s.ClipRepoPaused, s.ClipRepoKeepSecrets, s.ClipRepoPath, s.HistorySize);
            ControlCentreWindow cc = null;
            try
            {
                cc = new ControlCentreWindow { Width = 1180, Height = 820, ShowActivated = false, Left = -4000, Top = 0 }; cc.Show(); await Wave6Flows.Settle(cc, 700);
                foreach (var (key, tabs) in PagesASubPages)
                {
                    var k = key; var t = tabs;
                    Check("pagesa: " + k + " opens and shows its section tabs", () =>
                    {
                        cc.NavigateSub(k);
                        if (cc.CurrentSubKeyForTest != k) return "sub-page is " + cc.CurrentSubKeyForTest;
                        if (BreadcrumbOf(PgA(cc)) == null) return "no breadcrumb";
                        cc.UpdateLayout(); var ids = cc.SectionTabIdsForTest().ToList();
                        // the virtual disk page replaces its tabs with a notice on a computer without the disk service
                        if (k == "files.vdisks" && ids.Count == 0) return null;
                        return ids.SequenceEqual(t) ? null : "tabs: [" + string.Join(",", ids) + "] expected [" + string.Join(",", t) + "]";
                    });
                }
                Check("pagesa: virtual disks opens with its four section tabs", () =>
                {
                    cc.NavigateSub("files.vdisks");
                    cc.UpdateLayout(); var ids = cc.SectionTabIdsForTest().ToList();
                    if (ids.Count == 0) return TextOf(PgA(cc)).Contains("This needs Windows") ? null : "neither tabs nor the notice: " + TextOf(PgA(cc)).Substring(0, Math.Min(200, TextOf(PgA(cc)).Length));
                    return ids.SequenceEqual(new[] { "library", "pack", "new", "setup" }) ? null : string.Join(",", ids);
                });
                foreach (var (id, sub, section, text) in PagesACoverage)
                {
                    var i = id; var sb = sub; var sc = section; var tx = text;
                    Check("pagesa coverage: " + i + " is reachable", () =>
                    {
                        cc.NavigateSub(sb);
                        if (sc != "") cc.NavigateSection(sb, sc);
                        if (sb == "files.vdisks" && TextOf(PgA(cc)).Contains("This needs Windows")) return null;
                        return TextOf(PgA(cc)).Contains(tx) ? null : "text '" + tx + "' not found";
                    });
                }
                Check("pagesa coverage: history.list is reachable in memory mode", () =>
                {
                    s.ClipRepoEnabled = false; ClipRepo.ForceForTest = false;
                    App.History.Add(ClipItem.FromText("pagesa history entry"));
                    cc.NavigateSub("clipboard.history"); cc.NavigateSection("clipboard.history", "memory");
                    return TextOf(PgA(cc)).Contains("pagesa history entry") ? null : "the copy is not listed";
                });
                Check("pagesa: the Sounds page has real Hear a cue buttons", () =>
                {
                    cc.NavigateSub("clipboard.sounds");
                    var n = Descend<WrapPanel>(PgA(cc)).Where(w => (w.Tag as string) == "hear-a-cue").SelectMany(w => w.Children.OfType<Button>()).Count();
                    return n == 4 ? null : n + " cue buttons";
                });
                Check("pagesa: Clipboard repository ids (status, manager, timeline) are reachable", () =>
                {
                    s.ClipRepoEnabled = true; s.ClipRepoPaused = false; s.ClipRepoKeepSecrets = false; s.HistorySize = 50;
                    s.ClipRepoPath = Path.Combine(dir, "clipboard-history");
                    ClipRepo.ForceForTest = true; ClipRepo.Reload();
                    App.History.Add(ClipItem.FromText("pagesa repository copy"));
                    ClipRepo.Drain();
                    cc.NavigateSub("clipboard.history"); cc.NavigateSection("clipboard.history", "copies");
                    cc.UpdateLayout(); var tabs = cc.SectionTabIdsForTest().ToList();
                    if (!tabs.SequenceEqual(new[] { "copies", "repo" })) return "tabs: " + string.Join(",", tabs);
                    cc.NavigateSection("clipboard.history", "copies");
                    if (!TextOf(PgA(cc)).Contains("All copies")) return "manager (All copies) missing";
                    cc.NavigateSection("clipboard.history", "repo");
                    var txt = TextOf(PgA(cc));
                    if (!txt.Contains("Recording every copy")) return "status missing";
                    if (!txt.Contains("Latest commits")) return "timeline missing";
                    if (!txt.Contains("Keep every copy in a Git repository")) return "repository switch missing";
                    return null;
                });
            }
            finally
            {
                (s.ClipRepoEnabled, s.ClipRepoPaused, s.ClipRepoKeepSecrets, s.ClipRepoPath, s.HistorySize) = savedRepo;
                ClipRepo.ForceForTest = false;
                try { cc?.Close(); } catch { }
            }
        }
    }
}
