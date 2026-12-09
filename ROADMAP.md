# Roadmap

What is built, what is in progress, and what the maintainer's shared app requirements still ask
for. This is a checklist: `- [x]` means shipped in a release, `- [ ]` means not finished. An item is
ticked only when it is implemented and in a release; nothing is deleted to make the list look
finished (a dropped item would be struck through or moved to the last section with its reason).

## Shipped

- [x] Archive-backed cleanup of the two historical merged remote branches (2026-11-19); only main remains, with release tags preserved
- [x] Clipboard toasts with tailored actions, rich file previews and drag-out
- [x] Quick commands (`:mp4`, `:gif`, `:push`, folder batch conversion, custom script shortcuts)
- [x] Internet watch with probe ladder, release and renew, DNS profiles
- [x] Public IP watch with a git-backed history (first and last seen)
- [x] Game mode, file tools (move, copy, Recycle Bin delete, Base64, AES-256-GCM encryption)
- [x] Control centre with live latency, outages, activity, command playground, update check
- [x] Bundled FFmpeg, FFprobe and portable Git, pinned and digest-verified
- [x] First-run setup wizard (real setup actions, Back/Next, save and resume, optional steps)
- [x] `Ctrl+Shift+F` command palette in the app and on the project site
- [x] Action sound effects (Windows sounds) with an off switch and volume, quiet during quiet time and games
- [x] Personal wording file: Settings upload and drop on any window, validated in full, with a celebration
- [x] Portable desktop companion of the project site and docs (`MonitoringTools-Site.exe`)
- [x] Portable desktop build tool: Build, Build and run, Build installer over the batch entrypoints (`MonitoringTools-BuildTool.exe`)
- [x] `build.bat`, `build-installer.bat`, `download-dependencies.bat`/`.sh`, CI screenshots and releases
- [x] Minecraft servers, first slice: Java edition from the official version catalogue (releases, snapshots, beta, alpha), SHA-1 verified server jars, a verified Temurin runtime, explicit EULA consent, four targets (this computer, Docker here, SSH host, Docker over SSH) with host-key approval, start, stop and restart, console, a typed command builder, server.properties controls, plugin and mod install

- [x] A search bar on every control-centre page, the palette, the tray menu and the Minecraft version picker, each with its own anchored regex builder (Build, Test, Replace, Code, Library) on the .NET engine
- [x] Running version and its build time (local time with seconds and time zone) on the control centre's front screen

- [x] Material 3 throughout: colour roles from five seeds, light, dark and system themes, Roboto, pill shapes, spring motion, reduce motion
- [x] Language modes (English, Cantonese, bilingual), two humour sliders, emoji switch and narrator
- [x] Modes: School mode, ADHD helpers, dim sum surprise, scheduled and file-driven settings
- [x] Records: notification centre, settings history with restore, exports in five formats, changelog viewer
- [x] Offline Help and docs page, right-click menus on every element, two-key destructive confirmation, bulk actions in history

- [x] Browser-style tabs, a per-element appearance editor and colour picker, info icons and a guided new-shortcut form
- [x] Element locks, an unlock ladder, Support Tickets and a TOTP authenticator
- [x] A local AI models (Ollama) manager, a Minecraft world generator, drawing, publishing to GitHub and editor hand-off
- [x] A Virtual disks page and Quick pack, proved on real disks by the build on every push
- [x] Copied Git repository folders open their remotes' web pages (GitHub, GitLab, Bitbucket, Azure DevOps, Codeberg, Gitea, self-hosted), with a Remote dropdown list box when there are several and no credential ever shown
- [x] Base64 beside the file, an append-only record of actions and discarded changes, a live response-time chart, folding search bars, filters and statistics, live controls in right-click menus and a filter in every dropdown, and one Markdown renderer with emoji and relative links

## In progress

- [ ] Documentation delivery: build the wiki into the public site and the offline documentation app, and publish a
  phone-size PDF with links to every entry. The local site build and PDF structure have been checked. Live deployment,
  portable app navigation, and release-asset verification remain open. The standalone wiki still awaits its first page.
- [ ] Storage and health: processor too hot, processor overloaded, memory overloaded and low disk space warnings as dialogs, and a manager with live readings, limits, every drive, per-drive clean-up and the largest folders (built and checked locally on 2026-12-07: 6 self-tests passed, hidden-desktop captures inspected; not yet in a release)
- [ ] Clean-up reminder ("Did you clean the mess yet?") and a drop helper beside every folder and file path box (built and checked locally on 2026-12-07: 7 self-tests passed, a removed helper turned the box checks red, hidden-desktop captures inspected; not yet in a release)
- [x] Publish the design boards in `design/clean-and-drop` to the hosted design canvas (published 2026-12-07 as a private, owner-only canvas: one page per feature, eight boards)
- [ ] Installer builder: a full front end to the Installer Studio installed on the same computer, unsigned by default (built 2026-12-08, checked against a stand-in engine; still owed: a run against a real Installer Studio install)
- [ ] Test machines: a full front end to the test machine tooling installed on the same computer (built 2026-12-08, checked against a stand-in tooling; still owed: a run against the real tooling and a hypervisor)
- [ ] Remaining shared requirements not built yet: finishing profile folder push to a private remote; install animations and PATH on install need a real installed run (see [required features](docs/features/required-features.md))
- [x] quicktype Studio: the reference studio's browser edition, built from a pinned commit, offline in its own window from Tools, Home and the command palette, and on the project site (released in v1.0.80; the Windows lane loaded it in a real window with no outside request)
- [ ] Profile and save folders: pickers on Service, checked copy, untouched old folder, reset, the profile kept in Git (built 2026-12-08, self-tests in the `webstudio` lane; not yet in a release; push to a remote not built)
- [ ] Update coming soon: built on the About page with self-tests and captures; stage times, problem filter chips and the narrow layout are built and tested; still owed: streaming live console and log excerpts (need sign-in), and a real build watched from waiting to published
- [ ] Command on PATH: install puts `monitoring-tools` on the user PATH, uninstall removes only its own entry, and the Service page shows the state; six scratch-key self-tests pass; still owed: a real installed run on a host (new terminal after install, update and uninstall)
- [ ] Install takeover: every install result fills the screen (celebration that leaves, alarm that stays), with secrets masked, reduced motion and a Settings switch; four self-tests pass and captures are in; still owed: a real install and a real update on a host, and the boards in `design/install-stage/`
- [ ] Storage and health: publish the design boards in `design/storage-and-health` to the hosted design canvas (the hosted canvas tool was not reachable in the session that made them)
- [x] One-click ZIP/VHDX packing, immediate verified-success dismissal, lazy `vhd`/`vhd add`, transactional existing-disk additions, action icons, and detailed Compose startup with scoped repairs (v1.0.75; 23 packing and 5 dialog checks passed; wider verification limits recorded)

- [ ] Virtual disk manager: VHD Set checkpoints, attach at sign-in, physical disk copy, metadata, mirror, change tracking ranges, Dev Drive trust and filters, native boot (the library, every action on one disk, New virtual disk and Quick pack are built; see [Virtual disks](docs/features/files/virtual-disks.md))

- [ ] Minecraft servers: Bedrock edition, a world generator with seed preview, and a recorded acceptance check per target on real hardware
- [x] Register a TOTP account when a copied image holds an `otpauth://` QR code: "Register for codes" on the image toast adds it to the built-in authenticator (encrypted for this Windows account, codes on the Safety page); checked by the self-test
- [ ] SSH world import, reset and replace from the app, and Forge and NeoForge live runs (on branch `worktree-agent-aa24b41c13dfee312`, unfinished)

- [ ] Web studio, second wave: 55 more elements (ready sections, widgets, smart-feature widgets such as pattern search, language, theme and motion switches, the command palette, a guided tour, toasts and live status), a right-click menu with every edit and submenus, reusable blocks, find and replace, page templates and page descriptions, in the app and on the project site (catalogue and assets drafted in `site/wip/studio-wave2/`; design board 8 in `design/web-studio/`)
- [ ] Web studio projects as Git repositories: save points as commits, named versions, compare any two versions side by side in live previews with a change list, restore as a new commit, and a project manager with live previews; the same history and manager in the browser studio
- [ ] Take a tour: the project site has the page coach card, keyboard navigation, saved progress in Settings, and a palette entry. Nine focused checks passed on the local build. The native control-centre tour, complete layout coverage, and live verification remain open. The design is in `design/guided-tour/`.

## Still to build from the shared app requirements

- [ ] Web app builder studio: element palette, drag-and-drop canvas, layers, an inspector for every setting of every element, pages, themes, data, responsive preview, undo, and one-click deploy (built 2026-12-08: this computer, your own server over SSH with host key approval and five checks, each with a health check and roll back, and the boot-tested appliance image with Tailscale and its sign-in page; the AWS container service and the AWS appliance image are built with their guided wizard but not run against a real AWS account, because no AWS account or approved spend is available to the build; designed in `design/web-studio/`). The project site carries the same builder in the browser, with the same project file and a generator the build checks against the app's (built 2026-12-08)
- [ ] Regex builder parity: flavour comparison, a step debugger, benchmarks, file and folder search, test cases, editable code templates (see [the parity ledger](docs/features/search/regexbuddy-parity.md))
- [ ] Settings matches from other pages listed inline under a page search (today: Search every page opens the palette)
- [ ] Deeper Ollama, world generator and drawing features (see their docs), QR pairing, a passkey route
- [ ] A native-speaker review of the Cantonese copy
- [x] Resizable, draggable panels with persisted size and position (the regex builder and explanations, by mouse or keyboard)
- [ ] Right-click menus that show working keyboard shortcuts

## Release pipeline and repository records (written, first workflow run pending)

- [ ] Release notes with workflow start, end and duration measured by the workflow (`scripts/release-notes.mjs`)
- [ ] Line counts per category and language, with surviving-line authorship, counted by the workflow (`scripts/line-counts.mjs`)
- [ ] Dim sum code name per release from the public catalogue, with a linked public photo when it is confirmed published
- [ ] README figures and human-time estimate refreshed from the release that produced them
- [ ] README organised into collapsible sections with the site and download links first
- [ ] `ROADMAP.md` checklist, `HANDOFF.md`, `CLOSEOUT_PROMPT.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`
- [ ] A `LICENSE` file (needs the owner's choice of licence; not added by the pipeline work)

## Deliberately not doing

- Nothing has been dropped so far.
