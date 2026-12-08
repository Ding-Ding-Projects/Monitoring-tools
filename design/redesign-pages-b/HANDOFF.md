# Control centre redesign, pages B: design handoff

Stage 2 page boards for three groups of the new navigation: **Servers and AI**, **Automation**, and **Settings and help**. They use the stage 1 shell, page template, tokens and motion from `design/redesign/` without changes. Read `design/redesign/HANDOFF.md` first for the shell measurements, type scale, colour tokens and accessibility rules. This file covers what is new on these pages.

Nothing here is built yet. Every board is a design target, and the data on it is sample data.

## What the boards show

| Board | Page | What it is |
| --- | --- | --- |
| `ServersPages.dc.html` | servers | 6 · Minecraft (5 sections) and Local AI (4 sections) |
| `ServersNarrow.dc.html` | servers | 7 · Three Servers and AI pages at 360 px |
| `AutomationPages.dc.html` | automation | 8 · Shortcuts and scripts, Code and GitHub, Game mode, Schedules |
| `AutomationNarrow.dc.html` | automation | 9 · Three Automation pages at 360 px |
| `SettingsPages.dc.html` | settings | 10 · Eight Settings and help pages |
| `SettingsNarrow.dc.html` | settings | 11 · Three Settings and help pages at 360 px |

The desktop boards are interactive: the rail sub-pages, the section tabs and the "Also in" chips all switch the page. The window grows to show the whole page; in the app the page area scrolls inside a fixed window.

## Decisions carried in

- **Game mode lives under Automation**, as decided. It is its own sub-page, not a section of Shortcuts.
- **Quick add sits beside each "not set yet" pointer** (from `design/quick-add/`). On these pages that is the `:push` message on Shortcuts and the missing VS Code on Code and GitHub > Editor.
- **The Command line card is on Service** (from `design/command-on-path/`), drawn in its amber "Not on PATH yet" state with Put it on PATH.
- **Update coming soon is inside the Updates card on About** (from `design/update-coming-soon/`), with every stage, 24-hour times, a labelled estimate and what the build will contain.
- **The install takeover switch stays on Clipboard > Toasts and behaviour**, where IA.md puts it. Appearance > Theme and size carries a pointer card that names its home and links to it, so it can be found from either place.

## Shared patterns on these pages

- **Section tabs** sit under the page title on long sub-pages (Minecraft, Local AI, Shortcuts, Code and GitHub, Appearance, Safety and locks, Records and exports). One section shows at a time. Short sub-pages are one page with no tabs.
- **Settings rows** are the stage 1 `srow`: label and supporting line on the left, a help button, then one control on the right. Rows whose control is a path or a long field wrap the control under the label (`srow wrap`) instead of squeezing the label. Use this for every folder, file and argument row.
- **Pointers to another page** use the tertiary banner with the page name as a button ("Lives in Clipboard > Toasts and behaviour").
- **Lists** stagger in when a section opens. List rows lift on hover. Selection shows a bulk bar with the count and the actions for the selection.
- **Empty states** are centred: icon in a circle, one line saying what is missing, one line saying how it fills, one action.
- **Error states** use the error container banner with what failed, why, and what to do, followed by the recovery actions.
- **The server bar** on Minecraft sections Running, Players, World and Care shows which server the section is about, its state and its main actions, so a section never loses its subject.

## Build notes per sub-page

### Servers and AI > Minecraft

Sections: Servers, Running, Players, World, Care.

- **Servers**: Server list, Create a server, and Bedrock edition as its own card because it has its own install path.
- **Running**: Live status tiles (players, ticks per second, memory, uptime, port), a 7-day peak players chart, the "no backup yet" warning with Back up now, the console with log filters and a command line, and the command builder (Tasks or Every command, favourites).
- **Players**: one card with filter chips (Everyone, Online, Operators, Banned), an add-by-name field, a bulk bar (Whitelist, Make operator, Kick, Ban) and the player list with role pills.
- **World**: Worlds (three dimensions with Download ZIP, the generator, import, reset), Plugins and mods with switches and update badges, and Server settings with its own filter chips (Gameplay, Game rules, Management, Other keys). Each settings row says when a change applies ("applies now" or "needs restart"), and the footer shows Unsaved changes with Discard, Save apply at next start, and Save and restart.
- **Care**: Backups (the folder row wraps) and Schedules for that server.

### Servers and AI > Local AI

Sections: Models, Catalogue, Chat, Troubleshoot. The internal sub id is `models`.

- **Models**: the Ollama hero (state, version, port, Refresh, Stop server) with the port row, Installed models with search and Delete selected, Pull a model with live progress and Cancel, and Loaded in memory in its **empty state**.
- **Catalogue**: Model catalogue, Pull cart and Model details.
- **Chat**: model and profile picker, parameters behind Tune, the conversation, and the message box.
- **Troubleshoot**: the checks list with Passed and Failed badges and the **error state** (port in use) with Show log, Find a free port and Run checks. "Not included yet" lists the honest limits.

### Automation > Shortcuts and scripts

Sections: Shortcuts, Editor.

- **Shortcuts**: the `:push` message card with the amber "Not set yet" line and the quick add box ("Update {repo} on {date} at {time}" pre-filled, Save, All settings), Your shortcuts with search and a bulk bar (Export as JSON, Duplicate, Delete), and the four-step guided new shortcut.
- **Editor**: the Shortcut editor for the selected shortcut, with a test input.

### Automation > Code and GitHub

Sections: Publish, Clone, Editor.

- **Publish**: the publish-a-folder card, including a failed publish in its **error state**.
- **Clone**: clone folder (wrapping path row), Offer Clone on GitHub links, Open after cloning.
- **Editor**: the "Visual Studio Code was not found" pointer with the quick add box for the custom editor program (drop target, Browse, Save, All settings), the editor choice, and the arguments row.

### Automation > Game mode

One page: Suppress popups while gaming (status line, three switches) and Watched games (add box, list with built-in and added rows, Restore defaults, Remove selected).

### Automation > Schedules

One page: Scheduled settings (rule list with switches and bulk bar, the new-rule form with setting, value, 24-hour from and to, days) and Settings file (status, file row that wraps, Follow this file).

### Settings and help > Appearance

Sections: Look, Theme and size, Name and logo, Reset.

- **Look**: the four looks as preview cards, Make a look (seven steps), and Preview.
- **Theme and size**: theme and seed colour, high-contrast outlines, the tab strip dock edge, size, density and reduce motion, and the install takeover pointer.
- **Name and logo**: Name and logo, Logo glyph and image. **Reset**: one card.

### Settings and help > Language and voice

One page: Language (App language row wraps), Humour and dialog headlines with a live preview, Narrator, and Personal wording with its drop zone, Apply a copied wording file, and Clear and restore original wording.

### Settings and help > Modes

One page: School mode (status, name, PIN or password, Turn on), ADHD modes and Focus spotlight (six switches with what each changes), Dim sum surprise, and the Clean-up reminder with its every-3-hours limit and a preview of the exact reminder text.

### Settings and help > Safety and locks

Sections: Locks (Element locks), Authenticator, Tickets and history (Support tickets in its **empty state**, Change history).

### Settings and help > Records and exports

Sections: Notifications (Notification centre with filters and a bulk bar), History (Settings history, Local history of scripts and templates, Actions and discarded changes), Exports (Exports, Export everything), Changelog in its **error state** (release notes failed to load, saved copy shown).

### Settings and help > Service

One page: Background service, Service actions, Command line, Uninstall.

### Settings and help > Help

One page: Search the docs (with the regex builder), Task walkthroughs, Browse by topic, Article reader with related next steps.

### Settings and help > About and updates

One page: Updates (with Update coming soon inside), Where things live (label above the path, Open on the right), Privacy.

## Tweaks

Every board has **accent**, **motion** and **theme** (light or dark), with the stage 1 names and defaults. The three desktop boards also have **sub** (which sub-page) and **sec** (which section, 0 to 4). The same values work as URL query parameters, for example `?sub=records&sec=3&theme=light`.

## Motion

- **Section tab switch**: the new section's cards enter again with the stagger below, so a switch reads as movement, not a jump.
- **List entry stagger**: cards and list rows enter one after another with a small per-item delay.
- **Hover lift**: cards and rows rise slightly with a stronger shadow.
- The **motion Tweak** set to off and **prefers-reduced-motion** both stop all three (the `.still` class and the reduced-motion media query). `frames/settings-reduced.png` is filmed with reduced motion.

## Narrow (360 px)

Each group has one narrow board with three phones. Section tabs become a scrolling chip row, rows wrap their control under the label, choices of three or more become menus, and every target is at least 48 px. Nothing from the desktop page is removed. The narrow boards carry no inventory ids because they repeat cards already counted on the desktop boards.

## Files

| File | What it is |
| --- | --- |
| `canvas.json` | Canvas v3: pages servers, automation, settings; one title note per page; a sticky beside every board |
| `*.dc.html` | The six boards |
| `fonts/` | The same fonts as stage 1 |
| `COVERAGE-B.md` | Every inventory id for these groups and where it is drawn |
| `REHEARSAL.md` | What the frame review found and what was fixed |
| `frames/` | Rendered frames (2x) |

## Frames

| Frame | Shows |
| --- | --- |
| `servers-minecraft-0..4.png` | Minecraft, each section |
| `servers-models-0..3.png` | Local AI, each section |
| `servers-light.png` | Local AI Models in light theme |
| `servers-narrow.png` | Servers and AI at 360 px |
| `automation-shortcuts-0..1.png` | Shortcuts and scripts, each section |
| `automation-code-0..2.png` | Code and GitHub, each section |
| `automation-game-0.png` | Game mode |
| `automation-schedules-0.png` | Schedules |
| `automation-light.png` | Shortcuts in light theme |
| `automation-narrow.png` | Automation at 360 px |
| `settings-appearance-0..3.png` | Appearance, each section |
| `settings-language-0.png`, `settings-modes-0.png` | Language and voice, Modes |
| `settings-safety-0..2.png` | Safety and locks, each section |
| `settings-records-0..3.png` | Records and exports, each section |
| `settings-service-0.png`, `settings-help-0.png`, `settings-about-0.png` | Service, Help, About and updates |
| `settings-light.png` | Service in light theme |
| `settings-reduced.png` | About and updates with reduced motion |
| `settings-records-click-changelog.png` | A real click on the Changelog section tab with motion off |
| `settings-narrow.png` | Settings and help at 360 px |

## Not decided yet

- Whether the install takeover switch should move to Appearance instead of being pointed to from there.
- The final wording of the School mode and ADHD mode help lines; the Low stimulation description is a proposal.
- The Minecraft section split keeps the stage 1 grouping (five sections) rather than the server's own tab list in IA.md.
- Cantonese labels have not been reviewed on these boards.
- The narrow boards have no sub-page Tweak; they show three fixed pages each.
