# Handoff: redesign pages A

Page boards for three groups of the new control centre, drawn in the stage 1 shell and page template from `design/redesign/`:

| Board | Canvas page | Sub-pages |
| --- | --- | --- |
| `Clipboard.dc.html` | Clipboard | History, Toasts and behaviour, Sounds and media |
| `FilesMedia.dc.html` | Files and media | Convert, Draw, Base64, Virtual disks |
| `NetworkSystem.dc.html` | Network and system | Internet, DNS, Health, Drives |

Each board is one interactive app window (1440 x 1024) followed by a 360 px view, the Normal, Empty and Error state chips, and the list of inventory ids each sub-page draws. `COVERAGE-A.md` maps all 29 ids to their sub-page and section. `frames/` holds every section of every sub-page in the dark theme, each sub-page's empty and error state, one light frame and one reduced-motion frame per board, all at 2x.

## Shared rules for every sub-page

- **Template.** Breadcrumb (group > sub-page), title 28/36, one supporting line, then section tabs when the sub-page has more than one section. Section content starts 24 px under the tabs. Cards are the stage 1 `card2` (radius 20, padding 20 24 8) with a 40 px tonal icon, title 18/24 and a description line.
- **Settings rows.** Label 14/20 medium with the default in brackets, supporting line 12.5/18, help button, then the control. Rows are at least 56 px with a divider. Two to four choices use a segmented button; more become a menu. Numbers use the stepper with the unit inside.
- **Lists.** 56 px rows: 36 px icon chip, title, metadata pills, row actions on the right. A selected row takes a primary tint. Rows enter with a 40 ms stagger.
- **Search.** Every searchable list has its own search field with Aa, .* and the regex Builder beside it, plus a result count. These are separate from the top bar search.
- **States.** Empty replaces the section content with one centred card: a 64 px icon, one sentence saying why it is empty, and one primary action. Error keeps the content and puts a danger banner above it that says what happened, what did not change, and the fixing action.
- **Inventory tag.** The dashed id tag in each card header is a design aid for review. It does not ship.
- **Motion.** Sub-page change: page rises 12 px and fades (360 ms, decelerate). Section change: content slides 18 px from the right (320 ms). Lists stagger by 40 ms; cards lift 2 px on hover. Lines draw in once. All of it stops with the motion setting or reduced motion.
- **Narrow.** At 360 px the bottom bar holds Home, Clipboard, Files, System and More. Section tabs scroll sideways, row actions fold into one 48 px menu button, multi-column cards stack. Nothing is removed.

## Clipboard

### History (`history.repo.manager`, `history.list`, `history.repo.status`, `clipboard.repo`, `history.repo.timeline`)

- **All copies.** Search over the whole history with Aa, .* and Builder and the total count; kind chips with counts (All, Text, Links, Code and JSON, Colours, Files, Images and sound); time chips (Today, 7 days, 30 days, All time), Pinned only, Newest first; Select enters bulk mode. Each row: kind icon, text (mono for code), time, length and state pills (pinned, edited once), and Copy again, Pin or Unpin, More. Pages of 200 with "Show 200 more (n left)".
- **In memory.** The last 50 copies kept only in memory. Shown as its own tab only when "Keep every copy in a Git repository" is off; the pill in the card header says so. The selection bar shows the count, Done selecting, Select all shown, Copy, Save as text and Remove from history (danger).
- **Repository.** Status card (recording dot, folder path, counts, size, last commit; Pause recording, Open folder, Copy path, Change folder; Keep secrets too; Forget removed copies for good, danger). Beside it, Keep every copy and History size, then the latest five commits with short hash, time and message.
- Empty: "Nothing copied yet". Error: repository locked by another program; copies wait in memory.

### Toasts and behaviour (`clipboard.toasts`, `clipboard.install`)

- **Toasts.** Seven rows: Clipboard toasts, Install results take over the screen, Keep open on hover, Render Markdown, Skip password managers, Quick commands, Toast duration. A live preview beside them shows a toast in a desktop corner with its duration bar draining.
- **Install commands.** Off by default. Install without asking first, an amber warning, wait time and package limit on the left; on the right the exact rules for when a command installs by itself and the refused flags as mono pills.
- Empty: toasts off. Error: settings file read-only.

### Sounds and media (`clipboard.sound`, `clipboard.media`)

- One view, two stacked cards at most 1000 px wide. Sound effects switch and volume slider with the value; the media folder path with Open, Choose and Save, and the count of saved images, audio and text.
- The "Hear a cue" buttons (Done, Failed, Offline, Back online) are a proposal: today a sample cue plays only when the volume changes.
- Empty: sound effects off. Error: media folder drive not connected.

## Files and media

### Convert (`conversion.playground`, `conversion.ffmpeg`, `conversion.formats`)

- **Try a command.** A field holding what you would copy, Run it, and a plain sentence of what will happen before anything runs. Example chips fill the field. The FFmpeg card shows Found, the location and Pick ffmpeg.exe.
- **Formats.** The 46 formats (15 video, 15 audio, 16 image) with search, kind chips, a row per format with its extension, use, accepted inputs, the `:id` pill and Convert files.
- Empty: no format matches the search. Error: FFmpeg not found, with Install with winget and Pick ffmpeg.exe.

### Draw (`tools.draw`)

- One view: New blank board, Open an image, Annotate the newest copied image; toolbar position, start minimised, PNG export size. On the right a preview of the board with its toolbar and the full key list.
- The preview is an illustration of the board, not the real drawing window.
- Empty: no picture in clipboard history yet. Error: unreadable picture format.

### Base64 (`tools.base64`)

- One view: a drop zone that also opens a file picker by keyboard, a progress row with Cancel, and results with Show and Undo. A failed file says what stopped it and that nothing was written.
- Empty: nothing converted yet. Error: file open in another program.

### Virtual disks (`vdisks.library`, `vdisks.detail`, `vdisks.quickpack`, `vdisks.create`, `vdisks.needswindows`, `vdisks.routes`)

- **Library.** Disk library (Add files, Scan a folder, search, format chips, rows with format badge, path, size pills and state) beside the detail of the chosen disk (facts grid, the six actions, Merge and Reconnect parent disabled for a disk with no parent, and the open action panel, here Grow).
- **Quick pack.** Its own tab, split out of the library: drop zone, the items ready to pack, type, file system, the two switches and how the size was worked out.
- **New disk.** Presets, then format, type (a menu), size, partition style, file system, Dev Drive, leave attached, save as; The same steps as a script and Create and prepare.
- **Setup.** "This needs Windows" (shown instead of the whole page when the service is missing) and the routes check with Check again and Copy the check as a script.
- Empty: no virtual disks yet. Error: disk in use by another process.

## Network and system

### Internet (`network.alerts`, `network.publicip`)

- **Connection.** Network alerts switch, check interval and alert threshold, Test now and Release and renew IP. The live status card beside it (online dot, response time with its line, last outage) is a proposal.
- **Public IP.** The current address large in violet with network and place, the history table (IP, first seen, last seen, times, network), Watch the public IP and its interval, the history repository path, the optional remote, Save remote, Push now and Open folder.
- Empty: not checked yet. Error: offline while the gateway answers.

### DNS (`network.dns`)

- One view: the profiles list (Automatic, Cloudflare in use, Google, Quad9) with Use and Remove, Add a profile, and the add-profile guide open at step 2. The test result line in the guide is a proposal.
- Empty: no saved profiles. Error: administrator prompt cancelled, nothing changed.

### Health (`health.live`, `health.windowstools`, `health.warnings`)

- **Live readings.** Three tiles (processor, memory, temperature) with a six-minute line, then More from Windows (Storage settings, Disk Cleanup, Task Manager).
- **Warnings.** The master switch, then four warning boxes with their own switch and limit, How long before it warns, sample previews and snoozes.
- Empty: temperature not reported on this computer. Error: readings stopped.

### Drives (`health.drives`, `health.clean`, `health.folders`)

- **Drives.** Every drive with a usage bar (amber when below the warning limits), free space and kind. Clean up and Largest folders for the chosen drive.
- **Clean up.** Seven targets with checkboxes, size, and a Needs administrator pill where it applies, then Clean selected with the total and the count.
- **Largest folders.** Top-level folders with size, a relative bar and an open button.
- Empty: not scanned yet. Error: clean-up skipped files in use.

## Deviations from stage 1, for review

- The app window is 1024 px high instead of 900 so the longest sections fit without scrolling. At 900 the page area scrolls; nothing else changes.
- History has three sections (All copies, In memory, Repository) instead of the two in stage 1, so the in-memory list is not hidden inside All copies.
- Virtual disks has four sections; Quick pack moved out of Library into its own tab.
- Page content stays in English; the EN and Cantonese switch still changes the rail and chrome, as in stage 1.

## Files

- `*.dc.html`: the boards. They load `./support.js` from the design tool, which is not stored in the repository.
- `canvas.json`: canvas pages Clipboard, Files and media, Network and system, one board each, a title note and a sticky note beside each board.
- `fonts/`: Roboto and Roboto Mono, as in stage 1.
- `frames/`: the filmed frames listed in `REHEARSAL.md`.
- `COVERAGE-A.md`: the id coverage table.
