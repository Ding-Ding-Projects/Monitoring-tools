# Quick add beside every Settings pointer: design handoff

Design canvas for quick add in Monitoring Tools (WPF, Material 3). Anything in the app that tells the person to add,
set or paste something in Settings carries the matching input and Save right beside the words, so they never leave
the task. The quick entry writes the same stored value as the Settings row, validates it, keeps a secret masked and
confirms in place without a dialog. The Settings page stays the full home of each value, and every quick add has a
small All settings link to it.

The artboards (`*.dc.html`) are design references, not shipped code; this pass does not change the app. Implement
the proposals natively with the existing theme roles (`B.*` brushes in `Theme.xaml`), Roboto and Roboto Mono.

Frames in `frames/` are renders of the boards in headless Microsoft Edge at 1440 px wide, scale 2 (2880 px images),
with the repository's Roboto and Roboto Mono copied into `fonts/`. Cantonese text uses Microsoft JhengHei UI. Icons
are Material Symbols (rounded), inlined from `@material-design-icons/svg`. Like the other design folders, the boards
load `./support.js`, which the design tool supplies; it is not stored in the repository.

The hosted design canvas was not published from this session; publishing is pending. These files are the record of
the design: open `canvas.json` in the design tool, or open any `*.dc.html` board directly in a browser.

## The strip

One reusable control, placed directly under the sentence that points to Settings:

- A label naming the value (for example "FFmpeg program"), with an optional "Quick add" tag.
- The input: mono text, a leading icon for the kind of value, the current or suggested value. Secret values are
  masked while typing and after Save, with a Show button that reveals them on that screen only.
- For paths: Browse (opens the file picker filtered to the expected file) and a drop target. Dropping the right file
  on the box or the target fills it; other files are refused with the reason.
- Save, the filled accent button. It is off when the box is empty and reads "Saved" with a check after saving.
- All settings, a text button that opens the Settings home of the value.
- One status line under the row, a polite live region: a hint, the red reason, or the mint "Saved" confirmation.

| State | Input | Save | Status line |
| --- | --- | --- | --- |
| Empty | placeholder | off | hint (what to paste, browse or drop) |
| Typing | accent outline, caret | on | hint |
| Invalid | red outline | on | red reason; the previous stored value is kept and says so |
| Saved | mint outline | "Saved" with check, off until the value changes | mint check and "Saved." with what changes now |

Save never opens a dialog and never moves focus.

## The four pointers

| Place | Today | Quick add writes | Checks | All settings opens |
| --- | --- | --- | --- | --- |
| Shortcuts, `:push message` card | amber "not set yet: the first :push will ask" and Edit (`ControlCentreWindow.ShortcutsPage`) | the commit template (`Settings.CommitTemplate`), prefilled with `GitPush.SuggestedTemplate` | not empty after trimming | the commit message editor (`CommitTemplateWindow`) |
| Tools, editor card | amber "Visual Studio Code was not found... choose its Code.exe as a custom editor below." (`ToolsPage`) | `Settings.CustomEditorPath`, and sets `PreferredEditor` to `custom` | file exists and is an .exe | the Preferred editor row on the same page |
| Trim video dialog, error view | "FFmpeg was not found." (`MediaProc`) | `Settings.FfmpegPath` | file exists and is named ffmpeg.exe | Conversion |
| FFmpeg missing toast | Fetch FFmpeg and Pick ffmpeg.exe (`ToastManager`) | `Settings.FfmpegPath` | same as the dialog | Conversion |

- In the dialog, Try again is a tonal, disabled button until Save succeeds, then the filled button. It runs nothing
  by itself.
- In the toast the strip is compact: the input takes the full width, Save and All settings wrap below, Browse is left
  out because Pick ffmpeg.exe already opens the picker (and now fills the box), and there is no separate drop target
  because the whole toast accepts a dropped ffmpeg.exe. After Save the job starts again, as Pick ffmpeg.exe does today.
- Setting the preferred editor to Custom program on Save is a proposal; confirm it before building.

## Narrow layout

At 360 px the input takes the full width at 48 px, Browse and Save share the next row, the drop target and All
settings each take their own row, all targets 48 px. Nothing is hidden.

## Tweaks and sticky notes

Every board has `accent` (Look; mint `#6FDBB4` by default, with blue `#8AB4FF`, amber `#FFB870` and lilac
`#CFBCFF`) and `motion` (on by default; off stills every animation and leaves the end state). The saved mint is the
fixed app colour, not the accent. Each board has a sticky note just to its right on the same page saying what it
shows, what to try and what is not built; the narrow page also has a reduced motion note.

| Board | Board-specific Tweaks |
| --- | --- |
| 1 · One strip, every state | `state` (empty, typing, invalid; default typing) for the strip at the top |
| 2 · The four pointers | `state` (empty, typing, invalid, saved; default typing) for all four strips |
| 3 · Narrow and motion | `state` (same options) for phone A |

## Motion

| Motion | Kind | Timing | Reduced motion |
| --- | --- | --- | --- |
| Saved confirms in place | Normal | strip border flashes mint over 900 ms and settles; check springs in over 420 ms (spring 0.56); "Saved" rises 4 px over 240 ms, emphasized decelerate | the strip turns mint and the check and text appear at once |
| Invalid shows the reason | Normal | outline turns red over 160 ms; reason rises 4 px over 240 ms; no shake | outline and reason change in place |
| Save press | Normal | 100 ms press to 0.96; spinner only if the check takes longer than 150 ms | no dip; the label swaps |

## Files

| File | Purpose |
| --- | --- |
| `canvas.json` | Canvas: three pages, three boards, one title note per page, one sticky note per board and a reduced motion note. |
| `QuickAddStates.dc.html` | Board 1, the strip: an interactive demo, the four states, three other value kinds, Cantonese. |
| `QuickAddSurfaces.dc.html` | Board 2, the four pointers with their quick add and what each writes. |
| `QuickAddNarrow.dc.html` | Board 3, the strip at 360 px and the three motions. |
| `fonts/` | Roboto and Roboto Mono (latin subsets) used by the boards. |
| `frames/` | Rendered frames, listed below. |
| `REHEARSAL.md` | Review findings and fixes. |

## Pages and boards

| Page | Board | Artboard | Frames |
| --- | --- | --- | --- |
| Strip and states (`qa-states`, opens first) | 1 · One strip, every state | `QuickAddStates.dc.html` | `quick-add-states-dark.png`, `quick-add-states-saved-dark.png` (after pressing Save; each 2880x3308) |
| The four pointers (`qa-surfaces`) | 2 · The four places that point to Settings | `QuickAddSurfaces.dc.html` | `quick-add-surfaces-dark.png`, `quick-add-surfaces-saved-dark.png` (state saved; each 2880x4508) |
| Narrow and motion (`qa-narrow`) | 3 · Narrow window and motion | `QuickAddNarrow.dc.html` | `quick-add-narrow-dark.png`, `quick-add-narrow-reduced-dark.png` (each 2880x3050) |

## Accessibility notes

- Every state is in words in the status line; colour, outline and icon only repeat it.
- The status line is a polite live region, so "Saved" and the reason are announced; focus stays where it was.
- The strip is a labelled group; the input takes the label as its accessible name.
- Narrow layout targets are 48 px; Save shows a 2 px accent focus ring with a surface gap.
- Long paths end with an ellipsis inside the box; the full value is the box's text and tooltip.
- Secrets stay masked; Show reveals on that screen only and never in logs.

## Rules that did not apply

- Light frames: the app opens dark by default and these boards carry no theme Tweak.

## Not checked

- Nothing here was built or run in the app. Paths, values and the access key are examples.
- The boards were rendered with a local stand-in for the design tool's runtime, not the hosted design tool.
- Keyboard order and screen reader output were not tested with assistive technology. Contrast was judged by eye.
- Cantonese strings were written for the design and need a native review.
