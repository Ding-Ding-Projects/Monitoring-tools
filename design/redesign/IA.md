# Information architecture

The 21 flat tabs are regrouped by the task a person is doing into seven named groups. Each group holds a few
sub-pages with short, distinct names. Long pages are split into sub-pages, and very long sub-pages use in-page
section tabs. Nothing is removed: the coverage table below maps every inventory id in `INVENTORY.md` to exactly
one place.

## Groups

| Group | Answers | Sub-pages |
| --- | --- | --- |
| Home | What is happening now | Overview, Activity |
| Clipboard | Copies, toasts and sounds | History, Toasts and behaviour, Sounds and media |
| Files and media | Convert, draw, encode, disks | Convert, Draw, Base64, Virtual disks |
| Network and system | Internet, DNS, health, drives | Internet, DNS, Health, Drives |
| Servers and AI | Minecraft and local models | Minecraft, Local AI |
| Automation | Shortcuts, code, game, schedules | Shortcuts and scripts, Code and GitHub, Game mode, Schedules |
| Settings and help | Look, language, safety, records | Appearance, Language and voice, Modes, Safety and locks, Records and exports, Service, Help, About and updates |

## Naming rules

- A group name says what the person is working on; a sub-page name says the thing on the page.
- No two names share a leading word (the old "Clipboard history" and "Clipboard" become Clipboard > History and Clipboard > Toasts and behaviour).
- The page header shows a breadcrumb (group > sub-page) instead of an unrelated eyebrow.

## Splits of long pages

| Old page | Became |
| --- | --- |
| Tools | Files and media > Draw, Files and media > Base64, Automation > Code and GitHub (publish, clone, external editor) |
| Storage and health | Network and system > Health (live readings, warnings, more from Windows) and Network and system > Drives (drives, clean up, largest folders) |
| Network and DNS | Network and system > Internet and Network and system > DNS |
| Modes | Settings and help > Modes (school, ADHD, dim sum, clean-up reminder) and Automation > Schedules (scheduled settings, settings file) |
| Clipboard | Clipboard > Toasts and behaviour, Clipboard > Sounds and media; the Git repository switch and history size move to Clipboard > History |
| Service | Settings and help > Service; Personal wording moves to Settings and help > Language and voice |
| Local AI models | One sub-page with in-page section tabs: Models (status, installed, loaded, pull), Catalogue (catalogue, cart, details), Chat, Troubleshoot (troubleshooter, not included yet) |
| Records and exports | One sub-page with in-page section tabs: Notifications, History (settings history, local history, actions), Exports (exports, export everything), Changelog |
| Appearance | One sub-page with in-page section tabs: Look (look picker, make a look, preview), Theme and size (theme and colour, size density and motion, tab strip dock), Name and logo, Reset |
| Minecraft servers | Servers and AI > Minecraft, keeping its own server tabs (Overview, Console, Commands, Players, Settings, Worlds, Plugins, Backups, Schedules) |

## Shell features that stay visible

- Global search in the top bar, with case (Aa), regex (.*) and the Builder button. It searches every setting on every page and opens the result in place.
- Command palette, opened with Ctrl+Shift+F, shown as a hint inside the search field.
- Workspace tabs in a strip under the top bar: pinned tabs, close buttons with text on hover, New tab, More tabs and Tab options. The tab strip dock edge stays a setting under Appearance.
- The footer of the rail keeps the status line and the version with its updated date and time zone.
- Light and dark themes, English and Cantonese.

## Coverage

Every inventory id appears exactly once. Shell items stay in the window chrome.

| Id | Item | New place |
| --- | --- | --- |
| `shell.title` | App title and glyph at the top of the drawer | Window chrome |
| `shell.search` | Page search with case (Aa), regex (.*) and the Builder button | Window chrome |
| `shell.palette` | Command palette (Ctrl+Shift+F) and Search everywhere | Window chrome |
| `shell.tabs` | Workspace tabs: pinned tabs, close on hover, reorder | Window chrome |
| `shell.newtab` | New tab catalogue | Window chrome |
| `shell.moretabs` | More tabs overflow list | Window chrome |
| `shell.taboptions` | Tab options menu | Window chrome |
| `shell.status` | Footer status: online, watching clipboard | Window chrome |
| `shell.version` | Footer version and updated date with time zone | Window chrome |
| `shell.collapse` | Collapse search bar button | Window chrome |
| `overview.status` | Status tiles: Internet, gateway, DNS, clipboard today, quiet or game state | Home > Overview |
| `overview.live` | Response times chart (live probe graph) | Home > Overview |
| `overview.outages` | Outages, latest four | Home > Overview |
| `overview.activity` | Latest activity, five entries | Home > Overview |
| `overview.quickcommands` | Quick commands cheat sheet | Home > Overview |
| `overview.recent` | Recently copied | Home > Overview |
| `activity.filters` | Activity kind filter chips | Home > Activity |
| `activity.list` | Activity list with bulk select | Home > Activity |
| `activity.outages` | Outages list with bulk select | Home > Activity |
| `activity.logfolder` | Open log folder button | Home > Activity |
| `history.list` | In-memory history list (when the Git repository is off) | Clipboard > History |
| `history.repo.status` | History repository status | Clipboard > History |
| `history.repo.manager` | All copies: search, filters, bulk actions | Clipboard > History |
| `history.repo.timeline` | Latest commits | Clipboard > History |
| `clipboard.toasts` | Clipboard toasts switches: toasts, install takeover, keep open on hover, Markdown, skip password managers, quick commands, toast duration | Clipboard > Toasts and behaviour |
| `clipboard.repo` | Keep every copy in a Git repository, history size | Clipboard > History |
| `clipboard.install` | Install copied commands automatically | Clipboard > Toasts and behaviour |
| `clipboard.sound` | Sound effects | Clipboard > Sounds and media |
| `clipboard.media` | Media folder for saved images, audio and text | Clipboard > Sounds and media |
| `shortcuts.push` | :push message | Automation > Shortcuts and scripts |
| `shortcuts.list` | Your shortcuts | Automation > Shortcuts and scripts |
| `shortcuts.guide` | Guided new shortcut | Automation > Shortcuts and scripts |
| `shortcuts.editor` | Shortcut editor: runs with, flags, code, presets, snippets, test, local history, output | Automation > Shortcuts and scripts |
| `network.publicip` | Public IP and its history | Network and system > Internet |
| `network.alerts` | Network alerts: check every, alert after, test now, release and renew IP | Network and system > Internet |
| `network.dns` | DNS profiles | Network and system > DNS |
| `game.suppress` | Suppress while gaming, fullscreen counts, notice when a game starts | Automation > Game mode |
| `game.watched` | Watched games | Automation > Game mode |
| `conversion.playground` | Try a command (preview before it runs) | Files and media > Convert |
| `conversion.ffmpeg` | FFmpeg status | Files and media > Convert |
| `conversion.formats` | Formats list | Files and media > Convert |
| `minecraft.servers` | Server list | Servers and AI > Minecraft |
| `minecraft.create` | Create a server | Servers and AI > Minecraft |
| `minecraft.overview` | Server overview | Servers and AI > Minecraft |
| `minecraft.console` | Console | Servers and AI > Minecraft |
| `minecraft.commands` | Commands | Servers and AI > Minecraft |
| `minecraft.players` | Players and bulk player actions | Servers and AI > Minecraft |
| `minecraft.settings` | Server settings | Servers and AI > Minecraft |
| `minecraft.worlds` | Worlds and world generation | Servers and AI > Minecraft |
| `minecraft.plugins` | Plugins and content | Servers and AI > Minecraft |
| `minecraft.backups` | Backups | Servers and AI > Minecraft |
| `minecraft.schedules` | Schedules | Servers and AI > Minecraft |
| `minecraft.bedrock` | Bedrock edition | Servers and AI > Minecraft |
| `ollama.hero` | Ollama status hero (installed, answering, port) | Servers and AI > Local AI |
| `ollama.installed` | Installed models | Servers and AI > Local AI |
| `ollama.pull` | Pull a model | Servers and AI > Local AI |
| `ollama.catalogue` | Model catalogue | Servers and AI > Local AI |
| `ollama.cart` | Pull cart | Servers and AI > Local AI |
| `ollama.details` | Model details | Servers and AI > Local AI |
| `ollama.loaded` | Loaded in memory | Servers and AI > Local AI |
| `ollama.chat` | Chat | Servers and AI > Local AI |
| `ollama.scope` | Not included yet | Servers and AI > Local AI |
| `ollama.troubleshooter` | Troubleshooter | Servers and AI > Local AI |
| `tools.draw` | Drawing and annotation, toolbar position, minimised start, PNG export size | Files and media > Draw |
| `tools.base64` | Base64 beside the file | Files and media > Base64 |
| `tools.publish` | Publish a folder to GitHub | Automation > Code and GitHub |
| `tools.clone` | Clone GitHub repositories, clone folder | Automation > Code and GitHub |
| `tools.editor` | External editor | Automation > Code and GitHub |
| `vdisks.needswindows` | This needs Windows notice | Files and media > Virtual disks |
| `vdisks.routes` | Routes row (copy commands, folders) | Files and media > Virtual disks |
| `vdisks.quickpack` | Quick pack | Files and media > Virtual disks |
| `vdisks.library` | Disk library | Files and media > Virtual disks |
| `vdisks.detail` | Disk detail: detach, grow, shrink, compact, convert, merge, reconnect parent, new identifier | Files and media > Virtual disks |
| `vdisks.create` | New virtual disk | Files and media > Virtual disks |
| `health.live` | Live readings | Network and system > Health |
| `health.warnings` | Warnings | Network and system > Health |
| `health.windowstools` | More from Windows | Network and system > Health |
| `health.drives` | Drives | Network and system > Drives |
| `health.clean` | Clean up a drive | Network and system > Drives |
| `health.folders` | Largest folders on a drive | Network and system > Drives |
| `safety.locks` | Element locks | Settings and help > Safety and locks |
| `safety.authenticator` | Authenticator | Settings and help > Safety and locks |
| `safety.tickets` | Support tickets | Settings and help > Safety and locks |
| `safety.history` | Change history | Settings and help > Safety and locks |
| `service.background` | Background service: start with Windows, administrator rights | Settings and help > Service |
| `service.actions` | Restart service, open log folder, open settings file, quit until next sign-in | Settings and help > Service |
| `service.commandline` | Command line (on PATH) | Settings and help > Service |
| `service.wording` | Personal wording | Settings and help > Language and voice |
| `service.uninstall` | Uninstall | Settings and help > Service |
| `appearance.looks` | Look picker | Settings and help > Appearance |
| `appearance.preview` | Preview | Settings and help > Appearance |
| `appearance.makealook` | Make a look (guided) | Settings and help > Appearance |
| `appearance.theme` | Theme and colour | Settings and help > Appearance |
| `appearance.size` | Size, density and motion | Settings and help > Appearance |
| `appearance.tabdock` | Tab strip dock edge | Settings and help > Appearance |
| `appearance.name` | Name and logo tint | Settings and help > Appearance |
| `appearance.logo` | Logo glyph and image | Settings and help > Appearance |
| `appearance.reset` | Reset appearance | Settings and help > Appearance |
| `language.language` | Language | Settings and help > Language and voice |
| `language.humour` | Humour and dialog headlines | Settings and help > Language and voice |
| `language.narrator` | Narrator | Settings and help > Language and voice |
| `modes.school` | School mode | Settings and help > Modes |
| `modes.adhd` | ADHD modes and Focus spotlight | Settings and help > Modes |
| `modes.dimsum` | Dim sum surprise | Settings and help > Modes |
| `modes.cleanmess` | Clean-up reminder | Settings and help > Modes |
| `modes.schedule` | Scheduled settings | Automation > Schedules |
| `modes.settingsfile` | Settings file (follow a JSON file) | Automation > Schedules |
| `records.notifications` | Notification centre | Settings and help > Records and exports |
| `records.settingshistory` | Settings history | Settings and help > Records and exports |
| `records.localhistory` | Local history of scripts and templates | Settings and help > Records and exports |
| `records.actions` | Actions and discarded changes | Settings and help > Records and exports |
| `records.exports` | Exports | Settings and help > Records and exports |
| `records.exportall` | Export everything | Settings and help > Records and exports |
| `records.changelog` | Changelog | Settings and help > Records and exports |
| `help.search` | Search the docs | Settings and help > Help |
| `help.tasks` | Task walkthroughs | Settings and help > Help |
| `help.topics` | Browse by topic | Settings and help > Help |
| `help.article` | Article reader with related next steps | Settings and help > Help |
| `about.updates` | Updates, install by themselves, check now, release notes, project page | Settings and help > About and updates |
| `about.comingsoon` | Update coming soon progress | Settings and help > About and updates |
| `about.where` | Where things live | Settings and help > About and updates |
| `about.privacy` | Privacy | Settings and help > About and updates |
