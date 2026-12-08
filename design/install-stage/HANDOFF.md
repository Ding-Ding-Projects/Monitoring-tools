# Install takeover: design handoff

Design canvas for the full-window takeover that Monitoring Tools (WPF, Material 3) shows for every installation
result. The takeover already exists in `src/MonitoringTools/UI/InstallStage.cs` (callers in
`src/MonitoringTools/UI/Actions/InstallToast.cs`, `src/MonitoringTools/UI/ControlCentreWindow.xaml.cs` and
`src/MonitoringTools/App.xaml.cs`). The artboards (`*.dc.html`) record it as built so later changes have a reference;
this pass does not change the app. Implement any change natively with the existing theme roles (`B.*` brushes in
`Theme.xaml`), Roboto and Roboto Mono.

Frames in `frames/` are renders of the boards in headless Microsoft Edge at 1440 px wide, scale 2 (2880 px images),
with the repository's Roboto and Roboto Mono copied into `fonts/`. Cantonese text uses Microsoft JhengHei UI. Icons
are Material Symbols (rounded), inlined from `@material-design-icons/svg`. Like the other design folders, the boards
load `./support.js`, which the design tool supplies; it is not stored in the repository.

The hosted design canvas was not published from this session; publishing is pending. These files are the record of
the design: open `canvas.json` in the design tool, or open any `*.dc.html` board directly in a browser.

## Behaviour the boards show

- A dark scrim over the whole work area (`#080C0A` at 69% for a success, 82% for a failure) and one centred card:
  28 px corners, 40/32/40/28 padding, at most 640 px wide, 24 px from the screen edge, scrolling when taller than the
  screen.
- Badge: 88 px circle in the tone's wash with a 44 px check or cross, inside a 112 px ring of 3 px at 60% opacity.
- Heading "Installed" (36 px, text colour) or "Installation failed" (36 px, red), an assertive live region. Then the
  item, then the facts grid: Where, Command (mono, secrets masked as ••••), Exit code (mono), Took, From. A row with
  no known value is left out; the automatic update success therefore shows only Where and From.
- A failure adds a mono box with the last output lines (at most 180 px, scrolls) and has a 2 px red border.
- Buttons: the caller's recovery actions, then Close (success) or Dismiss (failure) with the close icon. On a failure
  the first action is filled; on a success Close is filled only when there are no other actions. The first button gets
  keyboard focus when the takeover opens; focus returns to where it was when it closes.
- Footnote: "Leaves by itself in a few seconds. Esc closes it now." or "Stays until you dismiss it. Esc dismisses it."
- A success closes after 7 s, on a click on the scrim, on Esc or on a button. A failure closes only on Dismiss, Esc or
  an action that closes it.
- Off in Settings (Clipboard page, Toasts card, "Install results take over the screen", on by default), in low
  stimulation or while a game runs, the caller's ordinary notification is used instead.

| Source | Success | Failure actions |
| --- | --- | --- |
| Install from the clipboard | Open log, Copy summary, Close | Try again, Open log, Copy summary, Dismiss |
| Conversion (FFmpeg) | Close | Dismiss |
| Automatic update | Close; no command, exit code or time | Open log folder, Check for updates, Dismiss; the reason in the output box |

## Files

| File | Purpose |
| --- | --- |
| `canvas.json` | Canvas: two pages, three boards, one title note per page, one sticky note per board. |
| `InstallStage.dc.html` | Board 1, the takeover live with result chips, Replay, auto close, Esc and scrim click, and a timeline. |
| `InstallStageStates.dc.html` | Board 2, six results in English, three in Cantonese, the string table, the switch, the fallback notifications and the rule. |
| `InstallStageNarrow.dc.html` | Board 3, the takeover at 360 px and on a 720 x 460 screen, and six motion tiles. |
| `fonts/` | Roboto and Roboto Mono (latin subsets) used by the boards. |
| `frames/` | Rendered frames, listed below. |
| `REHEARSAL.md` | Review findings and fixes. |

## Pages and boards

| Page | Board | Artboard | Frames |
| --- | --- | --- | --- |
| Takeover and every result (`stage`, opens first) | 1 · Install takeover, live | `InstallStage.dc.html` | `install-stage-success-dark.png` (650 ms in, confetti flying), `install-stage-failure-dark.png`, `install-stage-failure-reduced-dark.png`, `install-stage-update-success-dark.png`, `install-stage-update-failed-dark.png` (each 2880x2460) |
| | 2 · Every result, English and Cantonese | `InstallStageStates.dc.html` | `install-stage-states-dark.png` (2880x8518) |
| Narrow screens and motion (`narrow`) | 3 · Narrow screens and motion | `InstallStageNarrow.dc.html` | `install-stage-narrow-dark.png`, `install-stage-narrow-reduced-dark.png` (each 2880x5548) |

## Tweaks and sticky notes

Every board has `accent` (Look; mint `#6FDBB4` by default, with blue `#8AB4FF`, amber `#FFB870` and lilac
`#CFBCFF`) and `motion` (on by default; off stills every animation and leaves the end state). The success mint and the
failure red are fixed app colours, not the accent; the accent colours filled buttons and the focus ring. Each board
has a sticky note just to its right on the same page saying what it shows, what to try and what is not built.

| Board | Board-specific Tweaks |
| --- | --- |
| 1 · Install takeover, live | `state` (ok, bad, bad-still, update-ok, update-bad; default ok) |
| 2 · Every result | `state` (ok, bad, upok, upbad, conv, secret; default bad), outlines one result in both languages |
| 3 · Narrow and motion | `state` (bad, ok, upbad; default bad) for the focus phone, the Cantonese phone and the small screen |

## Motion (as built)

| Motion | Kind | Timing | Reduced motion |
| --- | --- | --- | --- |
| Badge grows | Dramatic | 520 ms from 20%, back ease, amplitude 0.5 | Full size |
| Card rises in (success) | Normal | 260 ms fade, 480 ms rise of 40 px, cubic ease out | In place |
| Confetti (success) | Dramatic | 70 pieces, 180 to 540 px out plus 260 px of fall, 1.3 to 2.2 s, fading from 0.5 s | None |
| Card shakes once (failure) | Dramatic | 520 ms, offsets -14, 12, -9, 6, -3 px | No shake |
| Ring pulses (failure) | Normal | Opacity 0.9 to 0.15, 1.1 s each way, until dismissed | Rests at 60% |
| Closing | Normal | 180 ms fade | Closes at once |

## Accessibility notes

- The heading is an assertive live region and the window's accessible name is "Installed: item" or
  "Installation failed: item". The output box is named "Last lines of output".
- Every fact is in words; the badge colour and motion only repeat the result. Confetti never carries a fact.
- The first button has focus on open, Esc always closes, and focus returns to the previous control.
- Long paths and commands break inside their row rather than being cut off; on a short screen the card scrolls.

## Rules that did not apply

- Light frames: the app opens dark by default and these boards carry no theme Tweak.

## Not checked

- The boards were rendered with a local stand-in for the design tool's runtime, not the hosted design tool.
- The CSS confetti approximates the WPF easing (separate horizontal ease out and vertical ease in); timings match.
- Keyboard order and screen reader output were not tested with assistive technology. Contrast was judged by eye.
- The Cantonese labels Try again, Open log and Copy summary are proposals, not in the app's string table.
- The install folder, versions, exit code, output lines and the npm registry are examples.
