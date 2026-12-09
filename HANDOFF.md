# Handoff

Factual state of the project for the next person or agent. Claims here are limited to what was
checked; anything unchecked is labelled.

## Current state

### Documentation and wiki delivery (2026-12-09)

- The site build renders the three maintained wiki pages, indexes them for search, and resolves their local images
  and links. The same build feeds the portable documentation app. The standalone wiki remote still returned
  `Repository not found`; the prepared pages remain the wiki source until it is initialized.
- The release path prints `MonitoringTools-Guide.pdf` from the same rendered documentation and wiki, and supplies
  that exact file to the site deployment. A local build produced 147 pages and 137 PDF article destinations.
  The PDF has uniform 306 × 544.08 pt pages, a linked contents page and no local-file links. Release and
  deployed-site verification remain pending.
- The test machine screenshot action checks that its requested output file exists and is nonempty before reporting
  success. It uses the selected output path directly. A real hypervisor screenshot remains to be verified.
- The Postman collection covers all seven appliance sign-in routes and generated-site health. The site and offline
  documentation build include the downloadable collection and a guide. The local site build resolved all 148 pages;
  eight sign-in handler tests passed using a Linux test binary on WSL.
- The site tour passed nine focused checks on the built documentation in an isolated Edge window on a hidden desktop.
  Three reviewed images are recorded in `docs/evidence/site-tour-20261209/`. The native control-centre tour, full
  viewport and display-scale matrix, and verification of the deployed site remain open.
- The current-host native run produced 279 PNGs before `TestMachinesWindow.NewMachineView()` applied a `TextBox`
  style to a `PasswordBox`. The run exited without its final index. Repair the style assignment before retrying
  the full native viewport and language sweep.
- Native evidence from the current host and hosted build was retained as two separate partial sets of 279 and 286
  PNGs, respectively. The [public evidence gallery](https://ding-ding-projects.github.io/monitoring-tools-evidence/)
  publishes reviewed originals and is linked from the source README.

### Sweep fixes, web studio, page template and profile folders (2026-12-08)

- **Sweep fixes (`698d18a`, `faa5ce7`).** The every-surface sweep had failed with 10 cut-off texts since the redesign
  stage 1 commit. Fixed at the source: `Ui.Button` icon buttons wrap and grow (`Ui.LetGrow`), `Ui.UpTo` holds the Help
  search to the page width, `TimeField` is a wrap panel, `Segmented` wraps inside its outline, history and Ollama rows
  use `Ui.BesideOrBelow`, model names wrap, rail and top tabs show bilingual names on two lines. Run `48047082470`
  (`698d18a`) went from 10 gating findings and 400 trimmed to 1 and 116; the last one (Ollama catalogue) is fixed in
  `faa5ce7`, not yet seen green.
- **Web studio (`5594bb4`).** `Core/WebStudio/` (model, catalogue of 36 elements, generator, store and history, preview
  server, deploy) and `UI/WebStudio/` (window: palette, layers, pages, canvas, nine-section inspector; deploy window).
  Opened from Tools and a Home quick action. Compiled and built on Windows in runs `48052453385` and later. Deploy to
  this computer uses Docker Compose with a `/health` check and keeps versions for roll back; server, appliance and AWS
  targets are listed as not available yet. Self-tests in `UI/SelfTest.WebStudio.cs` (`MT_ONLY=webstudio`, a new
  workflow step). Article: `docs/features/tools/web-studio.md`. Boards: `design/web-studio/`.
- **Page template (`303e033`).** Page titles 28 px, supporting lines 14 px at most 720 wide, cards with 20 px corners,
  card titles 18 px, descriptions 13 px; sibling chips ("Also in <group>") under each sub-page title; the breadcrumb
  wraps.
- **Profile and save folders (`fb755cf`).** `Core/ProfileFolder.cs` (pointer file `%LOCALAPPDATA%\MonitoringTools.location`,
  validation, checked copy, `ProfileRepo` keeping the profile in Git) and `UI/Pages/ServicePage.Folders.cs`. Self-tests in
  `UI/SelfTest.Folders.cs`, run in the web studio lane. Article: `docs/features/app/profile-and-save-folders.md`. Board:
  `design/profile-folders/`. Not built: pushing the profile to a remote.
- **Sweep timeout found and fixed (`f05db40`).** The progress file (`15eb5a4`) named Instrument, English, 1180x820,
  Virtual disks. `Ui.BesideOrBelow` measured the side controls with whichever margin they had, so the beside and below
  tests disagreed by that margin; where the page's scroll bar came and went with the switch, the row flipped for ever
  and the dispatcher never reached idle. Both states now measure the same way, and moving back beside needs 24 px to
  spare. The sweep waits at most 20 s for a window to settle and records `never-settles` by name instead of hanging.
  Run `48077219579` finished the sweep in about 9 minutes with 5 clipped findings at 150% text, fixed in `92a6dee`.
- **Polish (`7f16f37`, `8229d43`).** Number steppers as tall as their box, Put it on PATH at its own size, labelled
  public IP history fields, the rail footer in the body font, drawing keys as keycaps (`Ui.KeyGuide`).
- **Web studio: your own server over SSH (`e6837ff`).** `Core/WebStudio/SiteHosts.cs` and `UI/WebStudio/HostMachineWindow.cs`:
  key sign-in only through the system SSH client in batch mode, host key approved by fingerprint into the studio's own
  `known_hosts`, a changed key refuses, five read-only checks; deploy packs the site, streams it into a release folder on
  the server, runs Compose and checks `/health` from this computer. Self-tests in `UI/SelfTest.WebHosts.cs`. Board 4 in
  `design/web-studio/`. Not checked: a real server.
- **Web studio: the appliance image (`449b91c`, `e98da46`, `62e3864`).** `appliance/kit` (assembler `Dockerfile`,
  `assemble.sh`, `boot-test.sh`, `compose.template.yaml`, the sign-in page in `tailscale-login/`) is embedded in the app
  and written next to each build by `Core/WebStudio/SiteAppliance.cs`; the Deploy panel has the formats, device name,
  sign-in port and disk size. The `Appliance image` workflow (`.github/workflows/appliance.yml`, Ubuntu with KVM)
  assembles a sample image in about a minute and boots it with UEFI and BIOS. First runs: assembly passed; the UEFI boot
  reached GRUB, which could not find the partition by label (fixed in `62e3864`, green since). Self-tests in
  `UI/SelfTest.WebAppliance.cs`. Board 5 in `design/web-studio/`. Not checked: the build on Windows with Docker Desktop.
- **Appliance boot proven (`62e3864`, `2472057`).** The `Appliance image` workflow assembles the sample in about 41 s and
  boots it with UEFI and with BIOS under KVM; the site and the sign-in page answer 28 s after power-on, and the sign-in
  page reads Tailscale's state over the shared socket, so the Tailscale container is proven to start too.
- **Web studio: AWS (`f21663a`, `931ebda`).** `Core/WebStudio/SiteAws.cs` (sign-in through `aws sso login`, identity
  through `sts get-caller-identity`, ECR immutable push by digest, security groups, ALB, target group, listener, log
  group, execution role, task definition, Fargate service, bounded health, link check, tagged and recorded resources,
  ordered removal) and `SiteAws.Image.cs` (private temporary S3 storage named first, `import-snapshot` with the app's own
  `mt-vmimport-<project>` role, `register-image` with `uefi-preferred`, `run-instances` with a security group for the
  site's port only). `UI/WebStudio/AwsWizardWindow.cs` follows board 6. Self-tests in `UI/SelfTest.WebAws.cs` use a
  stand-in AWS command line (`SiteAws.Cli`, `SiteAws.DockerCli`). Not run against a real AWS account: none is available
  to the build; ROADMAP keeps it unticked with that reason.
- **Not checked:** any of the above on a real desktop by hand; a real Docker deployment from the web studio; a real
  server over SSH; a real profile move and restart.

### Clean-up reminder and path drop helper (2026-12-07)

- New: `Core/CleanMess.cs`, `Core/Settings.CleanMess.cs`, `App.CleanMess.cs` (a one-minute check), `UI/ToastManager.CleanMess.cs`,
  `UI/Pages/ModesPage.CleanMess.cs` (Modes card), `UI/PathDropHelper.cs` (shared drop zone, placed beside the eight local
  path boxes), Cantonese in `Core/Strings.yue.CleanMess.cs` plus the `notice.cleanmess` headline (five levels in each
  language), self-tests in `UI/SelfTest.CleanDrop.cs`, captures in `UI/ScreenshotRunner.CleanDrop.cs`. The window-wide
  wording-file drop now steps aside over a drop helper. Articles: `docs/features/modes/clean-up-reminder.md`,
  `docs/features/files/path-drop-helper.md`.
- Checked here: Debug build succeeded; `MT_ONLY=cleandrop --selftest` passed 7 of 7 on a named hidden desktop.
  Removing the Modes helper made the live box check and the source scan fail (red), restoring it passed (green).
  `MT_SHOTS_ONLY=cleandrop --screenshots` captures were inspected; a first take on the Tools page showed signed-in
  account names and was replaced by captures on the Modes page.
- Found and fixed during review: toast titles go through the headline table, not the dictionary, so the Cantonese title
  stayed English until a headline was added; the mono meta line is never translated, so the next-reminder time moved
  into the body; the helper first sat between a box and its Browse button.
- Design boards: `design/clean-and-drop` (8 boards on 2 pages, one page per feature, with Tweaks, notes, motion, 16
  frames and a review). The motion board was split so each feature's page carries its own. Published to a private,
  owner-only hosted canvas on 2026-12-07. Boards show a narrow stacking rule below 560 px that the app does not apply as such
  (its rows wrap naturally).
- Not checked: a real three hour wait, real Windows quiet hours, a drag from File Explorer with a physical mouse, the
  Release build and installer, the every-surface sweep with the new controls.

### Storage and health warnings and manager (2026-12-07)

- New: `Core/Health` (native readings with `GetSystemTimes`, `GlobalMemoryStatusEx` and the thermal zone
  performance counters; the warning rules; the background watcher; drives, clean-up and largest folders),
  `UI/Dialogs/HealthAlertDialog.cs`, `UI/Pages/HealthPage.cs` (Control centre section `health`),
  `Core/Settings.Health.cs`, Cantonese in `Core/Strings.yue.Health.cs`, self-tests in `UI/SelfTest.Health.cs`
  and captures in `UI/ScreenshotRunner.Health.cs`. Article: `docs/features/system/health-and-storage.md`.
- Checked here: Debug build succeeded; `MT_ONLY=health --selftest` passed 6 of 6 on the built executable
  (SHA-256 `edd2cca2575b16f2cf6a5a711a34c1cd5fcca6483520c9473fa6bb5ccbbd6caa`, before the last README-only edits).
  `MT_SHOTS_ONLY=health --screenshots` was run on a named hidden desktop and every capture was inspected; the
  real readings on this machine were 25% processor, 50% memory and 28 °C from one ACPI thermal zone.
- Found and fixed during capture review: the warning's main button was clipped (now on its own row), drive rows
  were clipped by the row button's fixed height, clean-up sizes did not sit on the right, and captures showed this
  machine's program and drive names (captures now use sample data).
- Design boards: `design/storage-and-health` (9 boards on 3 pages, with Tweaks, notes, motion, frames and a
  review). The hosted design canvas was not reachable, so those files are the record; publishing them is open.
- Not checked: a real overheating, overload or full-drive event on hardware; the clean-up run against the real
  Windows folders (only a scratch folder in the self-test); administrator-only folders; the Release build and
  installer; the full every-surface sweep with the new page; Cantonese wording on screen.
- Fixed later the same day: the FFmpeg pin `autobuild-2026-11-02-12-51` had been deleted upstream (BtbN keeps about a month of builds), which failed the release workflow at `build-installer.bat`. It is now pinned to `autobuild-2026-12-07-13-42` with its SHA-256 recorded; expect to repin roughly monthly.
- Fresh inspection found one clean checkout on `main`, no linked working trees, no local side
  branches, no stashes and no nonignored untracked files. The fetched main matched
  `cf1043866c74bf96992a94fd530f80320b3531e2`; no merge or source recovery was necessary.
- Under the explicit cleanup request, removed remote branches `looks-and-sweep`
  (`0585e5c8a321662bc0df87494be9b19714d5ecfb`) and `virtual-disks-and-more`
  (`1cdb21f37d6505b11c0aeb430c2cfd5001c3452e`). Both tips were independently verified
  ancestors of pushed main, with zero unique commits. Neither had active pull requests,
  recent active workflows or branch-specific delivery wiring. Release tags remain intact.
- Before deletion, tested and listed a private archive of all 1,229 tracked/nonignored files
  plus the complete Git administration directory: 628,177,512 bytes, 1,446 entries, SHA-256
  `be521fb022cfb6a08b7ee076be9b41815bd6e6d0179057701444ba6689110423`.
  Excluded 17,323 ignored paths. Separately preserved and hash-verified all 3 announcement
  variants still present in the primary checkout; the previous 14-variant archive remains intact.
- Remote head readback after deletion listed only `main`. The installed application, releases,
  release tags, settings and ignored build outputs were not changed. No application build or
  runtime test was needed for this metadata/documentation-only pass. Historical runtime
  verification below retains its original date and scope.
- Tracking: issue #1 and General discussion #4. This record and `CLOSEOUT_PROMPT.md` are
  published with the cleanup result; the final chat supplies their exact commit and remote proof.

### One-click packing and Compose operations (2026-11-15)

- Delivered: normal release [v1.0.75](https://github.com/Ding-Ding-Projects/Monitoring-tools/releases/tag/v1.0.75).
  All expected asset sizes and remote SHA-256 digests matched the local builds; the setup executable
  was downloaded and hashed again. `release/v1.0.75-assets.json` records component revisions.
- The current portable documentation companion is source `8ba59c7`, SHA-256
  `9c326dd537cc5e1a226b4b8dad85aa2826c0fc179942e4374a9863677c4ac42e`. Its home, both updated
  articles, search, section navigation and embedded images were exercised with an explicit isolated
  profile. Owned processes and the hidden desktop were confirmed absent afterward.
- Live home and both articles returned HTTP 200, exposed the new guide and exact v1.0.75 installer;
  the About homepage readback matches the deployed home URL. Deployment run `43683785657` succeeded.
- A native matching-installation update was independently verified against the release hash and
  running background processes. Cancelling an observer wait briefly stopped that service; supported
  background startup restored it and repeated readback confirmed readiness. A verified previous
  release binary is retained privately for rollback, not misrepresented as an original data snapshot.
- Report-only release statistics run `43688274154` succeeded against the published tag. Archive-backed task-owned
  cleanup completed for both implementation branches and linked working trees after pushed-main ancestry proof.
  A tested source/admin archive and hash-verified copies of all 14 private announcement variants remain
  in owner-only storage. Pre-existing unrelated branches were retained. The wiki remains prepared but
  unpublished pending initialization.

- Final application candidate: `1d6541f0016b150a8cb9bde035cc42e9af5a91bd`, version 1.0.75,
  SHA-256 `7a0d558610b75dea94865b64e1d773c894f3b22edfd939b84296df4e8c49413a`.
  Packing/native creation/native append: **23 passed, 0 failed**. Compose dialog checks:
  **5 passed, 0 failed**. Focused controller checks passed. All requested icon controls were
  inspected in genuine source-bound captures. Live success dismisses immediately; reopening
  completed packing results remains supported.
- `vhd` creates a new pack from the immediately preceding selection; `vhd add` targets the latest
  successful pack in the current session; Choose VHDX selects another existing target. Additions
  use a staged disk, preserve old content, number collisions and retain a rollback backup.
- Current proof: `current-capture.json`, `packing-release-checks.json`, `compose-release-checks.json`
  and icon captures in the evidence folder. Earlier records below retain their original scope.
- The application candidate and both companions built through the root entrypoint. The
  documentation companion, normal release, deployment readback and matching installed update
  are verified above. Wiki publication is staged under `docs/wiki/pending/`
  because the supported wiki repository is not initialized.

- Direct **Pack to ZIP** and **Pack to VHDX** actions now start a shared job in a retained progress
  dialog without opening the control centre. Repeated activation of one action starts one job.
- Compose startup now has bounded live output, separate preflight/build/pull/start/health stages,
  discovered-service controls, evidence-based possible causes and previewed scoped repairs.
- Native checks on source `43c85fa8109b224a4d526a50b1e4cf405d704341`: packing 13 passed, 0 failed,
  including actual dynamic VHDX creation, both file hashes verified, originals unchanged and
  independent detached-state readback; real Compose startup 1 passed, 0 failed, with an isolated
  Alpine service observed healthy. Earlier built-dialog fixture checks: 4 passed, 0 failed.
- Final display-path and terminal-progress refinements are verified on source `0536b2489faac68410c11a04f960bb42d8dbced2`:
  packing 14 passed, 0 failed; real Compose startup 1 passed, 0 failed. Current screenshots and
  exact provenance are in `docs/evidence/2026-11-15-packing-compose/`.
- Local application packaging succeeded. A manual documentation deployment workflow and an optional
  `build-installer.bat VERSION --companions` route prepare the same update for one manual release.
  Release publication, deployed content and installed-update readback remain pending here.
- Source review fixed bounded-scan exception handling, duplicate activation, live language
  refresh and dark-theme controls. The full publication scan has existing literal-identifier
  and historical matches; the changed files had no matches after the encoding repair. This is
  not a claim that the full repository publication gate passed.
- Scope excludes broader roadmap leftovers. Full display-scale/minimum-layout coverage,
  automatic disk-growth under low-space conditions and all live Compose failure scenarios
  remain unverified unless added to the final evidence record.

- Windows tray app (.NET 8, WPF, single-file) with clipboard toasts, quick commands, internet watch,
  control centre, regex builder, Minecraft server manager and the other features listed in
  [README.md](README.md). The checklist of shipped and open items is [ROADMAP.md](ROADMAP.md).
- Every push to `main` builds through `build-installer.bat`, renders screenshots of the real app,
  publishes the next normal release and deploys the site (`.github/workflows/build.yml`).
- Latest release at the time of writing: v1.0.36 (see [CHANGELOG.md](CHANGELOG.md)).

## Repository folders, sweep cuts and the attached-disk list (2026-11-09)

- **Remote pages for a copied repository:** `Core/RemotePages.cs` reads a repository's remotes from its own
  configuration (`.git/config`, or the main repository's through a linked worktree's `commondir`) without starting Git,
  applies `url.<base>.insteadOf` rewrites from the repository and the global configuration, and turns each remote
  address into its web page with no user name, password, token, query or fragment. `ActionProvider.RemoteLinks` adds
  **Open on GitHub** (or GitLab, Bitbucket, the server's name) to a copied repository folder's toast; with several
  remotes the action carries `Choices`, and `ToastWindow` shows them in a **Remote** dropdown list box beside the button,
  origin first. Unit checks in `tests/SmartTests/RemotePageChecks.cs`; the self-test shows the real toast. See
  [Git repository folders](docs/features/files/repository-folders.md).
- **Desktop Material:** opening a repository with `--cli-open` now adds it to Desktop Material's list straight away
  (that change is in Desktop Material itself), so the toast's tip says so.
- **Sweep cuts:** the 49 clipped controls at 150 percent text and in both languages are gone (the sweep on `38ad4cf`
  reported 0 failing findings and 85 trimmed texts to review). `Ui.BesideOrBelow` moves a row's buttons under its title
  when the row is too narrow; the page search has no minimum width and its builder button keeps only its wand in a
  narrow bar; New virtual disk picks its type from a dropdown list box.
- **Attached-disk list:** `VirtDisk.Attached()` now calls the service with a buffer from the start and strips the
  `\\?\` prefix. On `38ad4cf` the real-disk check found the list empty while a disk was attached, and the disk then
  stayed attached for six more checks; the check now recognises the disk by its own folder, reports the Windows error
  code, and always detaches before the next check.

## Virtual disks, Quick pack and the smaller features beside them (2026-11-07)

- **Design:** [design/features](design/features/HANDOFF.md), five interactive boards made before the build: the page,
  New virtual disk, Quick pack, the live chart and the menus with live controls.
- **Virtual disks page:** `UI/Pages/VirtualDisksPage.cs` (routes row, library, one disk, action panels, New virtual
  disk) and `VirtualDisksPage.QuickPack.cs`. The page is a section of the control centre (`"vdisks"`), and a disk file
  dropped anywhere on the control centre joins the library (`Settings.DiskLibrary`).
- **Engine:** `Core/Disks/VirtDisk.cs` calls `virtdisk.dll` directly, writing each parameter block at byte offsets.
  It opens with the version 2 parameters and no access mask, and falls back to version 1 with an access mask when
  Windows answers 87, 5 or 50. `Core/Disks/DiskJobRules.cs` holds the checks before anything is written and the
  PowerShell and DiskPart scripts (window-free, unit-checked); `Core/Disks/DiskJob.cs` runs one job (`Execute`) and
  the elevated route (`RunElevatedAsync`, `--vdisk-job <request> <sha256>`, one job per run, exit 1223 means the
  prompt was declined).
- **Quick pack:** `Core/Disks/QuickPackPlan.cs` (name, clash numbering, sizing, growth sizes) and
  `Core/Disks/PackCopy.cs` (copy, streams, times, attributes, optional permissions, SHA-256 read back, the grow
  callback). The disk is made by the existing elevated helper (`VhdHelper`, `--vhd-create`), which now also takes
  `grow <MB>` (detach, grow, attach, extend, same letter) and `fit` (shrink the volume and the VHDX, then detach)
  while it stays running, so a pack asks for permission once. New NTFS and ReFS volumes are opened up for the
  account that asked.
- **Checks:** `UI/SelfTest.VirtualDisks.cs`, run with `MT_ONLY=vdisk` by the build step "Check virtual disks" on
  every push, makes and changes real disks in a scratch folder and reads every state of the page in Cantonese and
  in both languages through `LanguageAudit.Begin`/`End`. The page has test hooks (`VdTestShow`, `VdTestPackAsync`,
  `VdTestNew`) that the captures in `UI/ScreenshotRunner.VirtualDisks.cs` use too.
- **Cantonese:** `Core/Strings.yue.VirtualDisks.cs`. Its patterns are registered first, because some general
  patterns elsewhere would otherwise take whole disk messages; a pattern that joins two sentences translates each
  part with `Language.Yue`.
- **Not built yet:** listed at the end of [the article](docs/features/files/virtual-disks.md#not-built-yet).
- **Beside it on the same branch:** the dim sum switch that springs back (`ModesPage.DimSumSwitch`), Base64 beside
  the file (`Core/Base64Files.cs`, `UI/Pages/ToolsPage.Base64.cs`), the append-only record of actions and discarded
  changes (`Core/LocalHistory.cs`, `UI/Pages/RecordsPage.Actions.cs`), one Markdown renderer (`UI/Markdown.cs`,
  `Core/MarkdownText.cs`), live controls in the element menu and a filter in every dropdown (`UI/ElementMenu.cs`,
  `UI/Dialogs/DialogParts.cs`), the live response-time chart (`UI/LiveChart.cs`), folding panels
  (`UI/Collapsible.cs`) and resizable panels (`UI/PanelSizer.cs`). Their docs say what is checked and what is not.
- **Capture fix:** the guided Make a look flow starts with the look step since the four looks; its capture in
  `ScreenshotRunner.Wave6.cs` now steps past it. Before the fix the screenshot run stopped there, wrote no index, and
  the release then failed in the site build on pictures that were never made.

## Looks, every tab open and the every-surface sweep (2026-11-07)

- **Every tab open:** `Core/TabDefaults.cs` opens each page the strip has not offered before (`KnownTabs`), so a fresh
  install shows all nineteen and an update adds only new pages; a closed tab stays closed. Close buttons show only on
  the open tab and on hover (`UI/Tabs/StripTab.cs`). Checked by `tests/SmartTests/AppStartChecks.cs`.
- **Updates no longer show the welcome:** `Core/InstallNote.cs` decides what a hand-started copy leaves behind: the
  welcome on a genuine first install, the quiet "Updated from X to Y." toast on an upgrade by hand, and just the control
  centre when the same version is started again. Checked by unit checks in `AppStartChecks.cs`; not yet
  watched on a real install.
- **Cut or copied:** `Clip/Smart/CopyOrigin.cs`; files use Explorer's Preferred DropEffect, everything else the shortcut
  held at the moment of the change. Toast chip in `UI/ToastWindow.xaml(.cs)`, history line in `UI/HistoryPopup.cs`.
- **Looks:** designs in [design/looks](design/looks/HANDOFF.md). `Core/Looks.cs` (definitions), `Core/Appearance.cs`
  (`ApplyLook`: fonts, title weight, shadows, card outlines), `UI/LookShape.cs` (corner mapping on each border's first
  layout and a reshape of open windows on change), `UI/LookParts.cs` (page label, card outline, readout window, grid,
  picker previews), the picker in `UI/Pages/AppearancePage.Looks.cs`, a setup step, the Make a look guide and palette
  entries. WPF only delivers `Loaded` to elements with a Loaded handler of their own, so class handlers that must see
  every element hook `SizeChanged` (the first layout) instead; corner mapping and the compact density for buttons both
  do.
  Typefaces come from the npm registry, pinned with sha256 in `deps/manifest.json` (`download-dependencies.ps1` now
  reads npm tarballs); their OFL texts are embedded under `licenses/fonts/`.
- **Sweep:** `UI/SurfaceSweep.cs`, run with `MT_ONLY=sweep` through the screenshot entry point; the build step "Sweep
  every surface" fails the build on any finding except trimmed text, which `sweep.md` lists for review. The sweep fakes
  the screen through `Ui.WorkArea`, so every window sizes and places itself from `Ui.WorkArea`, never from
  `SystemParameters.WorkArea`. Dialogs built on `ToolDialogWindow` mark their scrolling part with `Flex(...)`, which
  shrinks on a short screen so the window and its buttons fit.
- **Layout building blocks:** `UI/CardGrid.cs` lays cards in equal columns with each row as tall as its tallest card,
  always at the full width it is offered (so it is arranged at the width it was measured at) and with fewer columns
  when `MinColumnWidth` would be broken; use it instead of `UniformGrid` for cards with wrapping text. `UI/FieldBox.cs`
  is a text box with a preferred width that narrows when there is no room; put it, and the buttons beside it, in a
  `WrapPanel`, not a horizontal `StackPanel`, which gives its children unlimited width and so never wraps or narrows.
  Code that changes a corner after a box appeared calls `LookShape.Set`.
- **How the sweep reads a cut:** WPF arranges an element that got less room than it asked for at its full size and
  clips it to its slot (a layout clip); the sweep reads `LayoutInformation.GetLayoutClip` for that, plus `ClipToBounds`
  and scroll viewports. It measures text again only to list trimmed text and text held to a set height, because a
  second measurement can disagree with the window by a pixel or two. Each element is checked against two boxes: what
  is visible, and what boxes that cannot scroll allow. A scroll viewer resets the second box on the axes it scrolls, so
  text scrolled out of view is still checked, and only a box that cannot scroll can cut it. An early version stopped at
  the first box that was empty and so skipped everything scrolled out of view; fixing that found ten more cuts.
- **Labels:** section and field labels are in sentence case everywhere; helpers no longer turn them into capitals.

## Smart clipboard (2026-11-06)

- **Design:** [design/clipboard-ideas](design/clipboard-ideas/HANDOFF.md), every idea picked, plus boards for each dialog,
  quick conversions, extensions and the one action bar rule.
- **Detectors:** `src/MonitoringTools/Clip/Smart/` holds pure code with no WPF: 30 kinds of copied text (`SmartDetect`
  orders them), quick conversions (`Units`), snippets, recipes and per-app rules (`Power`), and the extension host
  (`Extension`, `ExtensionHost`). `tests/SmartTests` checks them on any machine (`dotnet run --project tests/SmartTests`);
  the build workflow runs it before building.
- **App side:** `UI/Actions/SmartToast.cs` (tiles), `SmartActions.cs` (buttons), `SmartLookups.cs` (automatic lookups),
  `UI/ClipPower.cs` (shortcuts, plain paste, undo, collect, type it, snippets, rules), `HistoryPopup.cs`, `PasteQueue.cs`,
  `PinWindow.cs`, and the dialogs in `UI/Dialogs/` (conversions, extensions, clipboard settings, snippets, recipes, rules,
  picture text, ask). Settings live in `Core/Settings.Clipboard.cs`; Cantonese in `Core/Strings.yue.Smart.cs`.
- **Shortcuts:** history is `Win+Shift+V`; the rest are `Ctrl+Shift+Alt+letter` so no editor shortcut is taken. Global
  shortcuts and the keyboard hook start only in the normal run, never in captures or self-tests.
- **Extensions:** `extension.json` plus a program that reads one JSON line and writes one; samples in `samples/extensions`,
  guide in [docs/features/clipboard/extensions.md](docs/features/clipboard/extensions.md).
- **Checked:** detector and extension checks pass on Linux (152) and in CI; the Windows screenshot run renders the smart
  toasts, quick conversions and the extensions manager. Unchecked on a real desktop: global shortcuts, the keyboard hook
  (snippets, paste queue), pasting into another app, OCR, face blurring and automatic lookups against the live services.
- **Not built:** sync between your own PCs.

## Site redesign (2026-11-05, evening)

- **Design:** [design/site-redesign](design/site-redesign/HANDOFF.md), eleven boards in the "Night shift monitor"
  direction, with local renders and review notes.
- **Built:** `site/src/style.css`, `site/src/app.js` and the page templates in `scripts/build-site.mjs` were replaced.
  New pages: `diagram/` (interactive workflow) and `settings/` (language, humour, colour, text size, motion, tab
  dock, presets, export and import, toy locks, toy authenticator, notification centre). New across every page:
  browser-style tabs, right-click menus with working shortcuts, a command palette that jumps to elements, the
  regex builder with tokens and an explanation, notifications and the language switch.
- **Release facts:** the version, the installer URL (the immutable asset of that release) and the line counts are
  read from the README's release-figures block, which the release workflow writes.
- **Guard:** the build fails if a shared site feature is missing from the pages that must carry it (`SITE_FEATURES`).
- **Article:** [docs/features/app/project-site.md](docs/features/app/project-site.md) documents the site and what a
  static site cannot do.
- **Checked:** the build passes its guards; Chrome renders of every page in dark and light at 1440 px and at 360 px
  with no sideways scroll and no script errors; palette, right-click menu, toy lock with a wrong and a right code,
  Alt+T, settings language and accent, tab grouping and the diagram were driven in Chrome.
- **Not checked:** a screen reader, a real phone or touch screen, and the deployed site until the next Pages run.

## State on 2026-11-05 (afternoon)

- **main:** 1946faf, pushed. Releases v1.0.51, v1.0.52 and v1.0.53 published green as normal
  releases; the release for 1946faf had not been checked when this was written.
- **Merged and checked today:** document, archive and disk, data and security, and media dialogs
  (21 file tool windows); the accessibility, Material 3, QR and world generator audit; dialogs moved
  onto the type and shape scales; regex builder parity (13 of 13 families); 7z, xz, bz2 and AES zip
  extraction, an Ask rule for existing files, every face of a .ttc and tray Eject for mounted images;
  RAR4 and RAR5 through the full 7-Zip 26.05 (pinned by SHA-256, unRAR licence: decoding only);
  per-element locks with radio buttons, drop-down lists, tabs and menu items; Bedrock Download ZIP
  and folder import driven through the real dialogs; a Hold button on toasts.
- **Fixes found while checking:** the updater now retries soon after a failed or rate-limited check
  (was a whole interval); the Records page uses its own translated words for GitHub errors; the
  sound playback check clears schedule rules (it failed in daytime runs only); the regex help and
  editable-text checks no longer depend on timing.
- **Last full self-tests:** 365 of 365 on the archive merge; 365 of 367 after the locks merge (one
  language mode switch check and one Minecraft item editor check failed in the full order but pass
  on their own: 59 of 59 and 1 of 1; cause not yet found). A second full run of that build passed
  367 of 367, so both are intermittent; cause not found. The Hold button: toasts group 22 of 22 and the held capture inspected. RAR: document dialog
  group 30 of 30.
- **Installed copy:** still 1.0.40 on the maintainer's computer at the time of writing; it checks
  every 6 hours in that version, and its one check today was refused by GitHub's rate limit.
- **Open:** the intermittent full-run failures above; only ISO 9660 and Joliet images list
  without mounting; colour picker, context menu and drawing rows need a physical mouse or pen;
  Bedrock has no publisher checksum and its Docker image is a community image.
- **Virtual disk, later the same day:** the first real run (live check `MT_LIVE_ONLY=vhd`, consent
  prompt approved by the maintainer) found that diskpart rejected the helper's UTF-16 scripts
  (help text, exit 0x80070057), so no real disk could ever be made. Fixed by writing scripts in the
  console code page; the live check then created, formatted NTFS, mounted, filled from the
  unelevated app, verified, detached and deleted a 64 MB VHDX. Archive and disk checks 31 of 31.
- **Clean-up:** every merged task branch and worktree was removed after an archive of the
  repository was written and verified; only `main` remains locally and on GitHub.

## State on 2026-11-04 (evening)

- **Checked:** full self-test 180 of 180 on `main` at 823d9a8; releases v1.0.17 to v1.0.36 all green
  and published as normal releases; v1.0.36 installed on the maintainer's computer and running.
- **Background updates:** the installed copy checks 90 s after start and every 6 h, downloads,
  verifies the SHA-256 digest and the file's own version, and installs at a quiet moment. Seen working
  in the real app: v1.0.31 found, downloaded and verified v1.0.32 in 10 s. A game left open with no
  input for 10 minutes no longer blocks it (fixed in v1.0.36). **Seen:** the swap itself
  completing on its own (v1.0.36 to v1.0.37 at 23:23, then v1.0.40 at 23:25, back in seconds).
- **Game notices:** "Roblox detected" and "Roblox closed", checked by the self-test.
- **Minecraft:** bulk player actions on a searchable multi-select list; SSH players, plugins,
  backups and worlds; Bedrock on Docker and over SSH; item and NBT editors; live plugin commands;
  peak history. The pre-generation stall's cause is proven (an empty 1.21.2+ server pauses after
  60 s) and fixed with `pause-when-empty-seconds=0`.
- **Since then, done:** SSH world import, reset and replace from this app (self-test and a live
  OpenSSH run), and Forge and NeoForge live runs through the command builder (both passed).
  The history retention self-test check failed in 3 of about 9 full runs before history names were
  compared at millisecond precision, and in 0 of 4 full runs since (184 of 184 each); not proven fixed, and it lists every kept version if it fails again.
- **Done:** register a TOTP account when a copied image holds an `otpauth://` QR
  code (see ROADMAP.md).
- **Needs the maintainer:** native review of the Cantonese, a FIDO2 key, a real pen or touch screen,
  a real phone camera, a real Windows Hello prompt, and approval to download the `glab` and `tea`
  command-line tools for the forge checks.

## Motion and page redesign (2026-11-04)

- Design canvas and its handoff: [design/motion-and-pages](design/motion-and-pages/HANDOFF.md).
- Shared motion helpers in `UI/Ui.cs`; shared-axis page changes in `ControlCentreWindow.Navigate`.
- Redesigned Ollama, Minecraft servers and Conversion pages; Conversion is now a searchable list of 39 formats.
- **Checked:** compiles with `EnableWindowsTargeting` on Linux (0 errors). **Not checked:** running the app, and the
  new FFmpeg encoders against the bundled build. The first Windows build and its screenshots are the real test.

## Release pipeline additions (written, not yet run on the build machine)

- `scripts/line-counts.mjs` counts lines per category and language at a commit, with surviving-line
  authorship from `git blame`. Run locally: it printed 36,460 project lines at commit `e8933df`, and
  its blame total matched. Runtime on this machine: about 45 seconds.
- `scripts/release-notes.mjs` builds the release notes: dim sum code name with a linked public photo
  (only if a HEAD request confirms the photo is published), workflow start, end and duration, the
  checks that actually ran, the line-count table and the human-time estimate with its arithmetic.
  It also refreshes the README figures block. Run locally with sample timing: output looked correct.
- `scripts/dim-sum-code-names.json` lists 120 dishes (exact English and Traditional Chinese names)
  whose photos were published in the public catalogue when the list was written.
- `scripts/changelog.mjs` regenerates [CHANGELOG.md](CHANGELOG.md) from tags and commits.
- The workflow now publishes with these notes, edits the release once more with the final end time,
  then commits the README figures and changelog back to `main`.

**Not verified:** the workflow changes have been syntax-checked (YAML parse, PowerShell parse of every
step) but have not run on a GitHub runner. The first push to `main` is the real test. Watch the
"Publish release" and "Record release figures" steps.

## Remaining work

- Confirm the first workflow run publishes notes with timing, counts, code name and estimate, and
  that the README figures commit lands.
- Add a `LICENSE` file once the owner picks a licence (the repository has none).
- Items still open in [ROADMAP.md](ROADMAP.md).

## Blockers and external state

- GitHub Pages must be enabled once in repository settings (Source: GitHub Actions) for the `pages`
  job; that job is `continue-on-error`.
- No handoff section has been posted on a GitHub issue by this change; do that when the work is
  merged.
