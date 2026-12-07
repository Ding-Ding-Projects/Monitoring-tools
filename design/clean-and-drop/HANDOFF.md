# Clean-up reminder and path drop helper: design handoff

Design canvas for two features of Monitoring Tools (WPF, Material 3): the "Did you clean the mess yet?" clean-up
reminder and the drag-and-drop helper beside every local folder and file path box. The artboards (`*.dc.html`) are
design references, not shipped code; this pass does not change the app. Implement them natively with the existing
theme roles (`B.*` brushes in `Theme.xaml`), Roboto, the existing toast window (`ToastWindow`) and the existing
helper control (`PathDropHelper`).

Frames in `frames/` are renders of the boards in headless Microsoft Edge at 1440 px wide, scale 2 (2880 px images),
with the repository's Roboto and Roboto Mono copied into `fonts/`. Cantonese text uses Microsoft JhengHei UI.
Icons are Material Symbols (rounded), inlined from `@material-design-icons/svg`.

The hosted design canvas was not published from this session; publishing is pending. These files are the record of
the design: open `canvas.json` in the design tool, or open any `*.dc.html` board directly in a browser.

## Behaviour the boards assume

These values come from the brief and from the app's current `CleanMess`, `ToastManager.CleanMess` and
`PathDropHelper` code. Change the boards if any of them change.

Clean-up reminder:

- At most one reminder every 3 hours (4, 6 or 12 hours can be chosen; never shorter). On by default.
- An ordinary toast in the bottom-right stack: it never takes focus, dims nothing, opens no dialog, and leaves by
  itself after 20 seconds. Resting the pointer on it holds it open.
- The body always shows the full sentence: "Your brother's expectations are sky high. Even an atom growing wrong will
  start a war!" It wraps; it is never truncated.
- Skipped during quiet hours (not saved up). Waits while a warning, a full-screen app or a game is showing.
- Buttons: Cleaned (primary), Remind me in 3 hours, Turn off. The snooze label follows the chosen interval.
- The header line reads "Next reminder no sooner than 15:42" (24-hour). The app currently says "Next one no sooner
  than"; rename the string and its Cantonese pattern, or change the boards.

Path drop helper:

- Sits right beside the path box and its Browse button. Browse and typing keep working; Browse is the keyboard and
  screen reader route.
- Accepts exactly one item of the right kind. Folder boxes: one folder. File boxes: one file, with an allowed
  extension when the box names one.
- States: idle (dashed, "Drop a folder" or "Drop a .json file"), dragging over ("Release to set the path", lifted,
  accent), accepted ("Set to <path>", box filled), refused (the reason, box keeps its old value). The label returns
  to idle after 6 seconds. Results are announced politely.
- While the pointer is over a helper, the window-wide personal wording file drop steps aside.
- Below 560 px of window width the helper leaves the box row and takes the full width of the line below.

## Files

| File | Purpose |
| --- | --- |
| `canvas.json` | Canvas: two pages (one per feature), eight boards, one title note per page, one sticky note per board. |
| `Reminder.dc.html`, `ReminderCantonese.dc.html`, `ReminderSettings.dc.html` | Boards 1 to 3, the clean-up reminder. |
| `DropHelper.dc.html`, `DropPlaces.dc.html`, `DropNarrow.dc.html` | Boards 5 to 7, the path drop helper. |
| `MotionReminder.dc.html` | Board 4, the reminder's motions (toast slide, rice grain, broom) with timing and reason. |
| `MotionDrop.dc.html` | Board 8, the drop helper's motions (lift, accepted pulse, refused shake) with timing and reason. |
| `fonts/` | Roboto and Roboto Mono (latin subsets) used by the boards. |
| `frames/` | Rendered frames, listed below. |
| `REHEARSAL.md` | Review findings and fixes. |

## Pages and boards

| Page | Board | Artboard | Frames |
| --- | --- | --- | --- |
| Clean-up reminder (`reminder`, opens first) | 1 · Did you clean the mess yet? | `Reminder.dc.html` | `reminder-dark.png`, `reminder-bilingual-dark.png`, `reminder-cleaned-dark.png`, `reminder-waiting-dark.png` (each 2880x2092) |
| | 2 · Cantonese and bilingual | `ReminderCantonese.dc.html` | `reminder-cantonese-dark.png` (2880x1898) |
| | 3 · Settings card | `ReminderSettings.dc.html` | `reminder-settings-dark.png` (2880x1848, preview shown), `reminder-settings-off-dark.png` (2880x1752, off, Cantonese) |
| Path drop helper (`drop`) | 5 · Drop helper states | `DropHelper.dc.html` | `drop-helper-dark.png`, `drop-helper-dragging-dark.png`, `drop-helper-refused-dark.png` (each 2880x2764) |
| | 6 · Where the helper goes | `DropPlaces.dc.html` | `drop-places-dark.png` (2880x1800) |
| | 7 · Narrow window | `DropNarrow.dc.html` | `drop-narrow-dark.png` (2880x1600) |
| Clean-up reminder (`reminder`) | 4 · Motion | `MotionReminder.dc.html` | `motion-reminder-dark.png`, `motion-reminder-reduced-dark.png` (each 2880x1322) |
| Path drop helper (`drop`) | 8 · Motion | `MotionDrop.dc.html` | `motion-drop-dark.png`, `motion-drop-reduced-dark.png` (each 2880x1358) |

## Tweaks and sticky notes

Every board has `accent` (Look; mint `#6FDBB4` by default, with blue, amber and lilac) and `motion` (on by default;
off stills every animation and leaves the end state). Each board has a sticky note just to its right on the same page
saying what it shows, what to try and what is not built or not verified.

| Board | Board-specific Tweaks |
| --- | --- |
| 1 · Did you clean the mess yet? | `language` (english, cantonese, bilingual), `stage` (showing, waiting, quiet) |
| 2 · Cantonese and bilingual | `language` (outlines the matching version) |
| 3 · Settings card | `language`, `enabled` (on), `interval` (3, 4, 6, 12 hours) |
| 5 · Drop helper states | `state` (idle, dragging, accepted, refused) |
| 6 · Where the helper goes | none beyond accent and motion |
| 7 · Narrow window | `state` (refused by default) |
| 4 · Motion, 8 · Motion | none beyond accent and motion |

## The eight path boxes

| Where | Box | Kind |
| --- | --- | --- |
| Tools page | Folder to publish | Folder |
| Tools page | Custom editor program | File: .exe, .cmd, .bat |
| Modes page | Settings file path | File: .json |
| World generator | Output location | Folder |
| Regex builder, search files | Folder to search | Folder |
| Archive dialog | Save in | Folder |
| Disk dialog | Save in | Folder |
| Disk dialog | Empty NTFS folder to mount into | Folder |

Excluded: the server manager's remote "Folder on the host", because it is a path on another computer.

## Motion

| Motion | Kind | Timing | Reduced motion |
| --- | --- | --- | --- |
| Toast slides in | Normal | 280 ms, decelerate, from 28 px right; leaves in 200 ms, accelerate | Appears in place |
| Rice grain turns | Dramatic | 1.2 s per half turn, ease in out, 3 times, then rests | Rests at its start angle |
| Broom sweeps | Dramatic | 800 ms each way, 9 degrees from the handle top, 4 sweeps, dust drifts | Rests upright, no dust |
| Helper lifts on drag-over | Normal | 180 ms spring (back ease 0.4), scale 1.04 | Colour and outline only |
| Accepted pulse | Normal | 600 ms, one ring | No ring |
| Refused shake | Normal | 240 ms, 5, 5, 3 px | No shake |

## Accessibility notes

- The reminder body is the toast's accessible text, read in full. Buttons have names; the close button has a name.
- Every drop helper state is in words; colour and icon never carry it alone. The helper's name is "Drop a folder for
  <box name>". Results are a polite live region.
- Dragging needs a pointer; Browse does the same job by keyboard at every width.
- Bilingual buttons wrap to two lines instead of truncating.

## Rules that did not apply

- Light frames: the app opens dark by default and these boards carry no theme Tweak.
- Phone boards beyond 360 px: the narrowest surface is the Control centre window at 360 px, shown on board 6.

## Not checked

- Nothing here was built or run in the app. Paths, times and the desktop scene are examples.
- The boards were rendered with a local stand-in for the design tool's runtime, not the hosted design tool. The
  stand-in only handles clicks, so real drags are acted out by buttons.
- Keyboard order and screen reader output were not tested with assistive technology. Contrast was judged by eye.
