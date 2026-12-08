using System;
using System.Collections.Generic;
using System.Linq;

namespace MonitoringTools.UI.Rail
{
    /// <summary>One destination in the navigation rail. Several sub-pages may still be served by one existing page id while
    /// the long pages are split; exactly one sub-page per page id is its primary home and is what an old page id opens.</summary>
    public sealed record SubPage(string Key, string GroupId, string Label, string PageId, bool Primary = true);

    public sealed record NavGroup(string Id, string Label, string Icon, IReadOnlyList<SubPage> Pages);

    /// <summary>The seven task groups and their 27 sub-pages (design/redesign/IA.md). Written by hand so a missing page id is caught.</summary>
    public static class NavMap
    {
        public static readonly IReadOnlyList<NavGroup> Groups = new[]
        {
            new NavGroup("home", "Home", Icons.Home, new[]
            {
                new SubPage("home.overview", "home", "Overview", "overview"),
                new SubPage("home.activity", "home", "Activity", "activity"),
            }),
            new NavGroup("clipboard", "Clipboard", Icons.Clipboard, new[]
            {
                new SubPage("clipboard.history", "clipboard", "History", "history"),
                new SubPage("clipboard.toasts", "clipboard", "Toasts and behaviour", "clipboard"),
                new SubPage("clipboard.sounds", "clipboard", "Sounds and media", "clipboard", false),
            }),
            new NavGroup("files", "Files and media", Icons.Folder, new[]
            {
                new SubPage("files.convert", "files", "Convert", "conversion"),
                new SubPage("files.draw", "files", "Draw", "tools"),
                new SubPage("files.base64", "files", "Base64", "tools", false),
                new SubPage("files.vdisks", "files", "Virtual disks", "vdisks"),
            }),
            new NavGroup("network", "Network and system", Icons.Wifi, new[]
            {
                new SubPage("network.internet", "network", "Internet", "network"),
                new SubPage("network.dns", "network", "DNS", "network", false),
                new SubPage("network.health", "network", "Health", "health"),
                new SubPage("network.drives", "network", "Drives", "health", false),
            }),
            new NavGroup("servers", "Servers and AI", Icons.Box, new[]
            {
                new SubPage("servers.minecraft", "servers", "Minecraft", "minecraft"),
                new SubPage("servers.ai", "servers", "Local AI", "ollama"),
            }),
            new NavGroup("automation", "Automation", Icons.Bolt, new[]
            {
                new SubPage("automation.shortcuts", "automation", "Shortcuts and scripts", "shortcuts"),
                new SubPage("automation.code", "automation", "Code and GitHub", "tools", false),
                new SubPage("automation.game", "automation", "Game mode", "game"),
                new SubPage("automation.schedules", "automation", "Schedules", "modes", false),
            }),
            new NavGroup("settings", "Settings and help", Icons.Gear, new[]
            {
                new SubPage("settings.appearance", "settings", "Appearance", "appearance"),
                new SubPage("settings.language", "settings", "Language and voice", "language"),
                new SubPage("settings.modes", "settings", "Modes", "modes"),
                new SubPage("settings.safety", "settings", "Safety and locks", "safety"),
                new SubPage("settings.records", "settings", "Records and exports", "records"),
                new SubPage("settings.service", "settings", "Service", "service"),
                new SubPage("settings.help", "settings", "Help", "help"),
                new SubPage("settings.about", "settings", "About and updates", "about"),
            }),
        };

        public static IEnumerable<SubPage> All => Groups.SelectMany(g => g.Pages);

        public static SubPage Find(string key) => All.FirstOrDefault(p => p.Key == key);

        public static NavGroup GroupOf(SubPage p) => Groups.First(g => g.Id == p.GroupId);

        /// <summary>The primary sub-page of an existing page id, or null when the id is unknown.</summary>
        public static SubPage PrimaryFor(string pageId) => All.FirstOrDefault(p => p.PageId == pageId && p.Primary);

        /// <summary>The sub-page to show for a page id: the wanted one when it is served by that page, else the page's primary.</summary>
        public static SubPage Resolve(string pageId, string wantedKey)
        {
            var want = wantedKey == null ? null : Find(wantedKey);
            return want != null && want.PageId == pageId ? want : PrimaryFor(pageId);
        }
    }
}
