# Control centre inventory

Every page of the current control centre and every card or control group on it, read from the source, one line
each with a stable id. The ids are used by the coverage table in `IA.md` and by the navigation board.

The current window has 21 top-level tabs in one rail, in this order: Overview, Activity, Clipboard history, Clipboard, Shortcuts and scripts, Network and DNS, Game mode, Conversion, Minecraft servers, Local AI models, Tools, Virtual disks, Storage and health, Safety and locks, Service, Appearance, Language and voice, Modes, Records and exports, Help and docs, About and updates.
The real current captures are `docs/screenshots/control-*.png`.

Total items: 122.

## Window chrome (not a tab) (`shell`)

Source: `ControlCentreWindow.xaml.cs` (drawer, `Tabs.TabStrip`, `_pageSearch`, `CommandPalette`)

- `shell.title`: App title and glyph at the top of the drawer
- `shell.search`: Page search with case (Aa), regex (.*) and the Builder button
- `shell.palette`: Command palette (Ctrl+Shift+F) and Search everywhere
- `shell.tabs`: Workspace tabs: pinned tabs, close on hover, reorder
- `shell.newtab`: New tab catalogue
- `shell.moretabs`: More tabs overflow list
- `shell.taboptions`: Tab options menu
- `shell.status`: Footer status: online, watching clipboard
- `shell.version`: Footer version and updated date with time zone
- `shell.collapse`: Collapse search bar button

## Overview (`overview`)

Source: `ControlCentreWindow.xaml.cs` `OverviewPage()`

- `overview.status`: Status tiles: Internet, gateway, DNS, clipboard today, quiet or game state
- `overview.live`: Response times chart (live probe graph)
- `overview.outages`: Outages, latest four
- `overview.activity`: Latest activity, five entries
- `overview.quickcommands`: Quick commands cheat sheet
- `overview.recent`: Recently copied

## Activity (`activity`)

Source: `ControlCentreWindow.xaml.cs` `ActivityPage()`, `Pages/ActivityPage.Outages.cs`

- `activity.filters`: Activity kind filter chips
- `activity.list`: Activity list with bulk select
- `activity.outages`: Outages list with bulk select
- `activity.logfolder`: Open log folder button

## Clipboard history (`history`)

Source: `ControlCentreWindow.xaml.cs` `HistoryPage()`, `ControlCentreWindow.HistoryManager.cs`

- `history.list`: In-memory history list (when the Git repository is off)
- `history.repo.status`: History repository status
- `history.repo.manager`: All copies: search, filters, bulk actions
- `history.repo.timeline`: Latest commits

## Clipboard (`clipboard`)

Source: `ControlCentreWindow.xaml.cs` `ClipboardPage()`, `ControlCentreWindow.InstallCard.cs`

- `clipboard.toasts`: Clipboard toasts switches: toasts, install takeover, keep open on hover, Markdown, skip password managers, quick commands, toast duration
- `clipboard.repo`: Keep every copy in a Git repository, history size
- `clipboard.install`: Install copied commands automatically
- `clipboard.sound`: Sound effects
- `clipboard.media`: Media folder for saved images, audio and text

## Shortcuts and scripts (`shortcuts`)

Source: `ControlCentreWindow.xaml.cs` `ShortcutsPage()`, `Editor()`

- `shortcuts.push`: :push message
- `shortcuts.list`: Your shortcuts
- `shortcuts.guide`: Guided new shortcut
- `shortcuts.editor`: Shortcut editor: runs with, flags, code, presets, snippets, test, local history, output

## Network and DNS (`network`)

Source: `ControlCentreWindow.xaml.cs` `NetworkPage()`, `PublicIpCard()`

- `network.publicip`: Public IP and its history
- `network.alerts`: Network alerts: check every, alert after, test now, release and renew IP
- `network.dns`: DNS profiles

## Game mode (`game`)

Source: `ControlCentreWindow.xaml.cs` `GamePage()`

- `game.suppress`: Suppress while gaming, fullscreen counts, notice when a game starts
- `game.watched`: Watched games

## Conversion (`conversion`)

Source: `ControlCentreWindow.xaml.cs` `ConversionPage()`, `ControlCentreWindow.Conversion.cs`

- `conversion.playground`: Try a command (preview before it runs)
- `conversion.ffmpeg`: FFmpeg status
- `conversion.formats`: Formats list

## Minecraft servers (`minecraft`)

Source: `Minecraft/ControlCentreWindow.Minecraft.cs`, `Minecraft/McManagerView*.cs`

- `minecraft.servers`: Server list
- `minecraft.create`: Create a server
- `minecraft.overview`: Server overview
- `minecraft.console`: Console
- `minecraft.commands`: Commands
- `minecraft.players`: Players and bulk player actions
- `minecraft.settings`: Server settings
- `minecraft.worlds`: Worlds and world generation
- `minecraft.plugins`: Plugins and content
- `minecraft.backups`: Backups
- `minecraft.schedules`: Schedules
- `minecraft.bedrock`: Bedrock edition

## Local AI models (`ollama`)

Source: `Pages/OllamaPage*.cs`

- `ollama.hero`: Ollama status hero (installed, answering, port)
- `ollama.installed`: Installed models
- `ollama.pull`: Pull a model
- `ollama.catalogue`: Model catalogue
- `ollama.cart`: Pull cart
- `ollama.details`: Model details
- `ollama.loaded`: Loaded in memory
- `ollama.chat`: Chat
- `ollama.scope`: Not included yet
- `ollama.troubleshooter`: Troubleshooter

## Tools (`tools`)

Source: `Pages/ToolsPage.cs`, `Pages/ToolsPage.Base64.cs`

- `tools.draw`: Drawing and annotation, toolbar position, minimised start, PNG export size
- `tools.base64`: Base64 beside the file
- `tools.publish`: Publish a folder to GitHub
- `tools.clone`: Clone GitHub repositories, clone folder
- `tools.editor`: External editor

## Virtual disks (`vdisks`)

Source: `Pages/VirtualDisksPage*.cs`

- `vdisks.needswindows`: This needs Windows notice
- `vdisks.routes`: Routes row (copy commands, folders)
- `vdisks.quickpack`: Quick pack
- `vdisks.library`: Disk library
- `vdisks.detail`: Disk detail: detach, grow, shrink, compact, convert, merge, reconnect parent, new identifier
- `vdisks.create`: New virtual disk

## Storage and health (`health`)

Source: `Pages/HealthPage.cs`

- `health.live`: Live readings
- `health.warnings`: Warnings
- `health.windowstools`: More from Windows
- `health.drives`: Drives
- `health.clean`: Clean up a drive
- `health.folders`: Largest folders on a drive

## Safety and locks (`safety`)

Source: `Pages/SafetyPage.cs`

- `safety.locks`: Element locks
- `safety.authenticator`: Authenticator
- `safety.tickets`: Support tickets
- `safety.history`: Change history

## Service (`service`)

Source: `ControlCentreWindow.xaml.cs` `ServicePage()`, `Pages/ServicePage.CommandLine.cs`

- `service.background`: Background service: start with Windows, administrator rights
- `service.actions`: Restart service, open log folder, open settings file, quit until next sign-in
- `service.commandline`: Command line (on PATH)
- `service.wording`: Personal wording
- `service.uninstall`: Uninstall

## Appearance (`appearance`)

Source: `Pages/AppearancePage*.cs`

- `appearance.looks`: Look picker
- `appearance.preview`: Preview
- `appearance.makealook`: Make a look (guided)
- `appearance.theme`: Theme and colour
- `appearance.size`: Size, density and motion
- `appearance.tabdock`: Tab strip dock edge
- `appearance.name`: Name and logo tint
- `appearance.logo`: Logo glyph and image
- `appearance.reset`: Reset appearance

## Language and voice (`language`)

Source: `Pages/LanguagePage.cs`

- `language.language`: Language
- `language.humour`: Humour and dialog headlines
- `language.narrator`: Narrator

## Modes (`modes`)

Source: `Pages/ModesPage*.cs`

- `modes.school`: School mode
- `modes.adhd`: ADHD modes and Focus spotlight
- `modes.dimsum`: Dim sum surprise
- `modes.cleanmess`: Clean-up reminder
- `modes.schedule`: Scheduled settings
- `modes.settingsfile`: Settings file (follow a JSON file)

## Records and exports (`records`)

Source: `Pages/RecordsPage*.cs`

- `records.notifications`: Notification centre
- `records.settingshistory`: Settings history
- `records.localhistory`: Local history of scripts and templates
- `records.actions`: Actions and discarded changes
- `records.exports`: Exports
- `records.exportall`: Export everything
- `records.changelog`: Changelog

## Help and docs (`help`)

Source: `Pages/HelpPage.cs`

- `help.search`: Search the docs
- `help.tasks`: Task walkthroughs
- `help.topics`: Browse by topic
- `help.article`: Article reader with related next steps

## About and updates (`about`)

Source: `ControlCentreWindow.xaml.cs` `AboutPage()`, `Pages/AboutPage.ComingSoon.cs`

- `about.updates`: Updates, install by themselves, check now, release notes, project page
- `about.comingsoon`: Update coming soon progress
- `about.where`: Where things live
- `about.privacy`: Privacy

## Problems seen in the current captures

- 21 flat tabs in one rail; the last items sit below the fold and the rail clips at small heights.
- Overlapping names: "Clipboard history" and "Clipboard", "Storage and health" and "Virtual disks", "Records and exports" and "Activity".
- Long pages pile unrelated cards: Tools mixes drawing, Base64, GitHub publishing, cloning and the external editor; Local AI models stacks ten cards; Records stacks seven.
- The page header eyebrow does not match the tab name (for example the tab "Appearance" shows the eyebrow "Settings").
- Cards use one size of padding for very different content, and settings rows have no consistent pattern, so the eye cannot scan a page.
