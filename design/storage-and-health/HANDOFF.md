# Storage and health: design handoff

Design canvas for four health warning dialogs and the new Control centre page "Storage and health" of Monitoring
Tools (WPF, Material 3). The artboards (`*.dc.html`) are design references, not shipped code; the app is not changed
by this pass. Implement them natively with the existing theme roles (`B.*` brushes in `Theme.xaml`), Roboto, and the
existing danger confirm window (`ConfirmWindow`), which the clean up flow must pass through unchanged.

Frames in `frames/` are renders of the boards in headless Microsoft Edge at 1440 px wide, scale 2 (2880 px images),
with the repository's Roboto and Roboto Mono copied into `fonts/`. Icons are Material Symbols (rounded), inlined from
`@material-design-icons/svg`.

The hosted design canvas could not be published from this session. These files are the record of the design: open
`canvas.json` in the design tool, or open any `*.dc.html` board directly in a browser.

## Behaviour the boards assume

These values come from the app's current health and storage code and from the brief. Change the boards if any of them
change.

- Readings every 5 seconds. A warning opens only when the reading stays past its limit for the warning time (60 s by
  default; 30, 60 or 120 s). Processor too hot uses the shorter of 30 s and the warning time.
- After a warning opens, it cannot open again until the reading falls 5 points under the limit (the dashed line on
  the warning charts).
- Low disk space opens only when a drive has less than 10 percent free and less than 20 GB free (both limits are chips
  on the Live board).
- Game mode holds warnings back and shows them when it ends.
- Clean up has seven targets: your temporary files, Windows temporary files, crash dumps, Windows error reports,
  thumbnail cache, Windows Update downloads, Recycle Bin. Removal always goes through the confirm window: both keys,
  then a full slide.

## Files

| File | Purpose |
| --- | --- |
| `canvas.json` | Canvas: three pages, nine boards, one title note per page, one sticky note per board. |
| `WarnHot.dc.html` ... `WarnDisk.dc.html` | Boards 1 to 4, the warning dialogs. |
| `Live.dc.html`, `Drives.dc.html`, `Folders.dc.html`, `Narrow.dc.html` | Boards 5 to 8, the Storage and health page. |
| `Motion.dc.html` | Board 9, every animation with its timing and reason. |
| `fonts/` | Roboto and Roboto Mono (latin subsets) used by the boards. |
| `frames/` | Rendered frames, listed below. |
| `REHEARSAL.md` | Review findings and fixes. |

## Pages and boards

| Page | Board | Artboard | Frames |
| --- | --- | --- | --- |
| Health warnings (`warnings`, opens first) | 1 · Processor too hot | `WarnHot.dc.html` | `warn-hot-dark.png` (2880x1818), `warn-hot-held-dark.png` (2880x2118) |
| | 2 · Processor overloaded | `WarnCpu.dc.html` | `warn-cpu-dark.png` (2880x1818) |
| | 3 · Memory overloaded | `WarnRam.dc.html` | `warn-ram-dark.png` (2880x1818) |
| | 4 · Low disk space | `WarnDisk.dc.html` | `warn-disk-dark.png` (2880x1684), `warn-disk-preview-dark.png` (2880x1684) |
| Storage and health manager (`manager`) | 5 · Live readings and warning limits | `Live.dc.html` | `live-dark.png` (2880x2436), `live-light.png` (2880x2436) |
| | 6 · Drives and clean up | `Drives.dc.html` | `drives-dark.png` (2880x1748), `drives-cleaning-dark.png` (2880x1702), `drives-done-dark.png` (2880x1748) |
| | 7 · Largest folders and the confirm step | `Folders.dc.html` | `folders-dark.png` (2880x1828) |
| | 8 · Narrow window (360 px) | `Narrow.dc.html` | `narrow-dark.png` (2880x3382) |
| Motion (`motion`) | 9 · Warning and manager motion | `Motion.dc.html` | `motion-dark.png` (2880x2578), `motion-reduced-dark.png` (2880x2578) |

## Tweaks and sticky notes

Every board has `accent` (Look; mint `#6FDBB4` by default, with blue, amber and lilac) and `motion` (on by default;
off stills every animation and leaves the end state). Each board has a sticky note just to its right on the same page
saying what it shows, what to try and what is not built or not verified.

| Board | Board-specific Tweaks | Sticky note covers |
| --- | --- | --- |
| 1 · Processor too hot | `stage` (live, snoozed preview, held in game mode), `value` (96) | Chart lines, busy programs, the sensor caveat. |
| 2 · Processor overloaded | `stage`, `value` (97) | Busy programs list and Task Manager button. |
| 3 · Memory overloaded | `stage`, `value` (93) | Free memory and the largest memory users. |
| 4 · Low disk space | `stage`, `value` (8.4 GB free) | The two limits and the Clean up C: action. |
| 5 · Live readings | `theme` (dark, light), `sensor` (reported, not reported) | Gauges, limit chips, Preview, snoozed list. |
| 6 · Drives and clean up | `stage` (idle, scanning, ready, cleaning, done, error; ready by default), `drives` (1 to 5) | Drive rows and the seven targets; nothing is deleted. |
| 7 · Largest folders | `stage` (idle, scanning, done) | Folder sizes, "at least" sizes, the confirm window. |
| 8 · Narrow window | none beyond accent and motion | Where every wide control goes at 360 px. |
| 9 · Motion | none beyond accent and motion | The nine motions and reduced motion. |

On the warning boards the dialog buttons work: Snooze 1 hour, Dismiss and the main action each show a result card
with a way to open the warning again.

## Motion

Dramatic motion is kept for moments that matter; everything else uses short normal motion. Reduce motion (the app's
Appearance setting, a mode, or the system setting) and the `motion` Tweak turn every animation off and leave the end
state.

| Board | Dramatic | Normal |
| --- | --- | --- |
| 1 · Processor too hot | Warning arrives (rise 40 px and fade, 380 ms, emphasized decelerate); heat glow behind the reading (2.4 s loop, only while over the limit) | Chart draws in; busy programs rise in (480 ms, 45 ms stagger) |
| 2 · Processor overloaded | Warning arrives | Chart draws in; busy programs rise in |
| 3 · Memory overloaded | Warning arrives | Chart draws in; busy programs rise in |
| 4 · Low disk space | Warning arrives | Low disk bar fills to its level (900 ms) |
| 5 · Live readings | None | Live values glide (500 ms each reading); chips and switches (220 ms, switch thumb 300 ms spring) |
| 6 · Drives and clean up | Cleaning flows (moving stripes); done sweep (900 ms, plays once) | Drive bars fill with a 60 ms stagger; rows rise in |
| 7 · Largest folders | None | Folder rows rise in after the scan; slider and keys answer the press |
| 8 · Narrow window | None | Same normal motion as the wide page |
| 9 · Motion | All of the above, side by side, with timings, curves and reasons | Snooze and dismiss leave (220 ms, emphasized accelerate) |

## Accessibility notes

- Warning dialogs: the reading and the verdict are text, never colour alone; the heat glow is decoration only.
- Live values update in a polite live region; numbers swap in place.
- Icon-only buttons (Open in File Explorer, close) carry names.
- Keyboard: Ctrl+Enter presses the main action, Esc dismisses. The confirm window keeps its own keyboard rules.
- The narrow layout hides no control (board 8 lists where each one goes).

## Stageshow review

The review used the Stageshow skill at commit `299140fafd08df55a9c234e610c3f64af3f45531`: `references/review.md`,
`references/craft.md`, `references/motion.md` and `references/rehearse.md`. Gold examples used as reference:
`dark-hero` (dark product surface with one accent) and `payout-flow` (step by step choreography). They were not filmed
beside these boards. Findings and fixes are in `REHEARSAL.md`.

## Rules that did not apply

- Phone boards beyond the 360 px window: the app is a Windows desktop tray app; the narrowest surface is the Control
  centre window at 360 px, shown on board 8.
- Light frames for every board: only the Live board carries a theme Tweak; the app follows its existing theme roles.
- A separate tour or onboarding board: the page reuses the Control centre's existing onboarding.

## Not checked

- Nothing here was built or run in the app. Every sensor value, drive, folder and program name is an example.
- The boards were rendered with a local stand-in for the design tool's runtime, not the hosted design tool.
- Light theme on boards other than Live, and reduced motion on boards other than Motion, were not rendered.
- Keyboard order and screen reader output were not tested with assistive technology.
- Contrast was judged by eye on the frames, not measured.
