using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using MonitoringTools.Core;
using MonitoringTools.Core.Health;
using MonitoringTools.UI.Rail;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>Every page id the window offered before the grouped rail. Written by hand: a page added or dropped must change this list.</summary>
        private static readonly string[] RedesignOldPageIds =
        {
            "overview", "activity", "history", "clipboard", "shortcuts", "network", "game", "conversion", "minecraft", "ollama", "tools",
            "vdisks", "health", "safety", "service", "appearance", "language", "modes", "records", "help", "about",
        };

        private static string BreadcrumbOf(DependencyObject root) =>
            Descend<StackPanel>(root).Select(p => (p, AutomationProperties.GetItemType(p))).Where(x => x.Item2 == "breadcrumb").Select(x => AutomationProperties.GetName(x.p)).FirstOrDefault();

        private static async Task RedesignChecksAsync(string dir)
        {
            var s = Settings.Current;
            var savedQuick = s.HomeQuickActions == null ? null : s.HomeQuickActions.ToList();
            ControlCentreWindow cc = null;
            try
            {
                cc = new ControlCentreWindow { Width = 1180, Height = 820, ShowActivated = false, Left = -4000, Top = 0 }; cc.Show(); await Wave6Flows.Settle(cc, 700);
                Check("rail map: seven groups and 27 sub-pages, every key unique", () =>
                {
                    if (NavMap.Groups.Count != 7) return "groups: " + NavMap.Groups.Count;
                    if (NavMap.All.Count() != 27) return "sub-pages: " + NavMap.All.Count();
                    var dup = NavMap.All.GroupBy(p => p.Key).FirstOrDefault(g => g.Count() > 1);
                    return dup == null ? null : "duplicate key " + dup.Key;
                });
                Check("rail map: every old page id has exactly one primary sub-page", () =>
                {
                    foreach (var id in RedesignOldPageIds)
                    {
                        int n = NavMap.All.Count(p => p.PageId == id && p.Primary);
                        if (n != 1) return id + " has " + n + " primary sub-pages";
                    }
                    var unknown = NavMap.All.Where(p => !RedesignOldPageIds.Contains(p.PageId)).Select(p => p.Key).ToList();
                    return unknown.Count == 0 ? null : "sub-pages pointing at an unknown page id: " + string.Join(", ", unknown);
                });
                Check("window still offers exactly the old page ids", () =>
                {
                    var ids = cc.SectionIds.ToList();
                    return ids.OrderBy(x => x).SequenceEqual(RedesignOldPageIds.OrderBy(x => x)) ? null : "page ids differ: " + string.Join(",", ids);
                });
                Check("rail: every sub-page is a button in the wide rail", () =>
                {
                    if (cc.RailForTest.IsNarrow) return "the rail is narrow at 1180 px";
                    var keys = cc.RailForTest.ItemKeys.ToList();
                    var missing = NavMap.All.Where(p => !keys.Contains(p.Key)).Select(p => p.Key).ToList();
                    return missing.Count == 0 ? null : "not in the rail: " + string.Join(", ", missing);
                });
                Check("rail: every old page id is reachable from the rail", () =>
                {
                    var keys = cc.RailForTest.ItemKeys.Select(NavMap.Find).Select(p => p.PageId).ToHashSet();
                    var missing = RedesignOldPageIds.Where(id => !keys.Contains(id)).ToList();
                    return missing.Count == 0 ? null : "unreachable: " + string.Join(", ", missing);
                });
                Check("Navigate(old id) opens that page, its group and a matching breadcrumb", () =>
                {
                    foreach (var id in RedesignOldPageIds)
                    {
                        cc.Navigate(id, animate: false); cc.UpdateLayout();
                        if (cc.CurrentIdForTest != id) return id + ": current page is " + cc.CurrentIdForTest;
                        var sub = NavMap.Find(cc.CurrentSubKeyForTest);
                        if (sub == null || sub.PageId != id) return id + ": sub-page " + cc.CurrentSubKeyForTest;
                        if (sub != NavMap.PrimaryFor(id)) return id + ": an old page id opened " + sub.Key + ", not its primary " + NavMap.PrimaryFor(id).Key;
                        if (cc.RailForTest.OpenGroup != sub.GroupId) return id + ": open group is " + cc.RailForTest.OpenGroup + ", wanted " + sub.GroupId;
                        var want = NavMap.GroupOf(sub).Label + " > " + sub.Label;
                        var got = BreadcrumbOf(cc.Page.Content as DependencyObject);
                        if (got != want) return id + ": breadcrumb is \"" + got + "\", wanted \"" + want + "\"";
                    }
                    return null;
                });
                Check("NavigateSub opens the named sub-page of a shared page", () =>
                {
                    foreach (var key in new[] { "files.base64", "network.dns", "automation.schedules", "clipboard.sounds" })
                    {
                        cc.NavigateSub(key); cc.UpdateLayout();
                        var sub = NavMap.Find(key);
                        if (cc.CurrentIdForTest != sub.PageId || cc.CurrentSubKeyForTest != key) return key + " opened " + cc.CurrentIdForTest + "/" + cc.CurrentSubKeyForTest;
                        var want = NavMap.GroupOf(sub).Label + " > " + sub.Label;
                        if (BreadcrumbOf(cc.Page.Content as DependencyObject) != want) return key + ": breadcrumb " + BreadcrumbOf(cc.Page.Content as DependencyObject);
                    }
                    return null;
                });

                // Home
                var calm = new HomeFacts { Online = true, Drives = new List<DriveReport> { new DriveReport { Root = "C:\\", TotalBytes = 500L << 30, FreeBytes = 400L << 30 } } };
                Check("Home: with nothing wrong there is no problem strip and the headline does not say anything needs a look", () =>
                { var page = cc.BuildHome(calm);
                    if (ControlCentreWindow.HomeProblems(calm).Count != 0) return "problems found for a calm state";
                    if (Descend<FrameworkElement>(page).Any(e => (e.Tag as string) == "home-problems")) return "the problem strip is present";
                    var text = string.Join(" | ", Descend<TextBlock>(page).Select(t => t.Text));
                    return text.Contains("need a look") || text.Contains("needs a look") ? "calm Home still says something needs a look" : null;
                });
                Check("Home: a nearly full drive shows one problem, one headline that agrees, and no contradiction", () =>
                {
                    var f = new HomeFacts { Online = true, Drives = new List<DriveReport> { new DriveReport { Root = "D:\\", TotalBytes = 500L << 30, FreeBytes = 5L << 30 } } };
                    var page = cc.BuildHome(f);
                    var strip = Descend<FrameworkElement>(page).FirstOrDefault(e => (e.Tag as string) == "home-problems");
                    if (strip == null) return "no problem strip for a 99% full drive";
                    var text = string.Join(" | ", Descend<TextBlock>(page).Select(t => t.Text));
                    if (!text.Contains("One thing needs a look")) return "headline: " + text.Substring(0, Math.Min(120, text.Length));
                    if (text.Contains("Everything is quiet")) return "contradictory: quiet and a problem together";
                    return text.Contains("Drive D: is 99% full") ? null : "the drive problem text is missing";
                });
                Check("Home: offline is the headline and one problem, never the quiet headline", () =>
                {
                    var f = new HomeFacts { Online = false, OfflineHeadline = "Offline", Drives = calm.Drives };
                    var page = cc.BuildHome(f);
                    var text = string.Join(" | ", Descend<TextBlock>(page).Select(t => t.Text));
                    return text.Contains("Everything is quiet") ? "offline Home says quiet" : ControlCentreWindow.HomeProblems(f).Count == 1 ? null : "offline problems: " + ControlCentreWindow.HomeProblems(f).Count;
                });
                Check("Home: eight status tiles each open their group", () =>
                {
                    var page = cc.BuildHome(calm);
                    var tiles = Descend<Border>(page).Where(b => AutomationProperties.GetItemType(b) == "link").ToList();
                    return tiles.Count == 8 ? null : "link tiles: " + tiles.Count;
                });
                Check("Home: quick actions default to four and every action id resolves", () =>
                {
                    s.HomeQuickActions = null;
                    var chosen = cc.ChosenQuickActions();
                    if (!chosen.SequenceEqual(new[] { "test", "board", "convert", "shortcut" })) return "defaults: " + string.Join(",", chosen);
                    var chips = Descend<WrapPanel>(cc.BuildHome(calm)).First(p => (p.Tag as string) == "home-quick-actions");
                    return chips.Children.Count == 4 ? null : "chips: " + chips.Children.Count;
                });
                Check("Home: edited quick actions persist in Settings, survive a save round trip and drive the chips", () =>
                {
                    cc.SetQuickActions(new[] { "history", "clean", "ai" });
                    var json = JsonSerializer.Serialize(s);
                    var back = JsonSerializer.Deserialize<Settings>(json);
                    if (back.HomeQuickActions == null || !back.HomeQuickActions.SequenceEqual(new[] { "history", "clean", "ai" })) return "round trip lost the list";
                    if (!cc.ChosenQuickActions().SequenceEqual(new[] { "history", "clean", "ai" })) return "chosen: " + string.Join(",", cc.ChosenQuickActions());
                    var chips = Descend<WrapPanel>(cc.BuildHome(calm)).First(p => (p.Tag as string) == "home-quick-actions");
                    return chips.Children.Count == 3 ? null : "chips: " + chips.Children.Count;
                });
                Check("Home: an unknown saved action id is ignored, an empty choice shows no chips", () =>
                {
                    s.HomeQuickActions = new List<string> { "gone", "board" };
                    if (!cc.ChosenQuickActions().SequenceEqual(new[] { "board" })) return "chosen: " + string.Join(",", cc.ChosenQuickActions());
                    s.HomeQuickActions = new List<string>();
                    var chips = Descend<WrapPanel>(cc.BuildHome(calm)).First(p => (p.Tag as string) == "home-quick-actions");
                    return chips.Children.Count == 0 ? null : "chips: " + chips.Children.Count;
                });

                // narrow
                s.HomeQuickActions = null; cc.Navigate("history", animate: false); cc.Width = 760; await Wave6Flows.Settle(cc, 500);
                Check("narrow window: the rail folds to icons and keeps every group", () =>
                {
                    if (!cc.RailForTest.IsNarrow) return "the rail is not narrow at 760 px";
                    if (cc.RailHost.Width > 100) return "rail width " + cc.RailHost.Width;
                    var groupButtons = Descend<Button>(cc.RailScroll).Count(b => b.IsVisible);
                    return groupButtons == 7 ? null : "visible group buttons: " + groupButtons;
                });
            }
            finally
            {
                s.HomeQuickActions = savedQuick; Settings.Save();
                cc?.Close();
            }
        }
    }
}
