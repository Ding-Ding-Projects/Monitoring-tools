# Command on PATH: design handoff

Design canvas for the "Command line" card on the Service page of Monitoring Tools (WPF, Material 3). The card says
whether the `monitoring-tools` command is on the user PATH, explains why when it is not, and offers Put it on PATH.
The artboards (`*.dc.html`) are design references, not shipped code; this pass does not change the app. The card
already exists in `src/MonitoringTools/UI/Pages/ServicePage.CommandLine.cs` (state from
`src/MonitoringTools/Core/CommandOnPath.cs`); implement the proposals below natively with the existing theme roles
(`B.*` brushes in `Theme.xaml`), Roboto and Roboto Mono.

Frames in `frames/` are renders of the boards in headless Microsoft Edge at 1440 px wide, scale 2 (2880 px images),
with the repository's Roboto and Roboto Mono copied into `fonts/`. Cantonese text uses Microsoft JhengHei UI.
Icons are Material Symbols (rounded), inlined from `@material-design-icons/svg`. Like the other design folders, the
boards load `./support.js`, which the design tool supplies; it is not stored in the repository.

The hosted design canvas was not published from this session; publishing is pending. These files are the record of
the design: open `canvas.json` in the design tool, or open any `*.dc.html` board directly in a browser.

## Behaviour the boards assume

- Title "Command line" and the existing subtitle, unchanged.
- One status line, chosen in this order (matching `CommandLineCard()`):

| State | Line | Colour | Button |
| --- | --- | --- | --- |
| Portable copy | This copy runs in place without installing, so it does not change PATH. | muted (`B.TextMute`) | none |
| On PATH | On PATH: monitoring-tools runs from `<install folder>\bin`. | mint (`B.Mint`) | none |
| Check found a problem | Not on PATH: followed by the reason (a file the app did not write, an unexpected PATH value type) | amber (`B.Amber`) | Put it on PATH |
| Last attempt failed | Not on PATH: followed by the last result | amber | Put it on PATH |
| Not on PATH yet | Not on PATH yet. It is added at the next start, or press Put it on PATH. | amber | Put it on PATH |

- The line is a polite live region, as today.
- Put it on PATH is the filled accent button with the bolt icon. The example line
  `monitoring-tools --regex "error|warn" app.log` stays in mono at the foot of the card.
- The install folder on the boards is the placeholder `%LOCALAPPDATA%\Programs\MonitoringTools\bin`.

## Proposals (not in the app)

- A leading icon on the status line (check, warning or info) and a light tint behind it in the line's colour. The
  words already carry the state; the icon repeats it.
- While Put it on PATH works, the button shows a spinner and "Putting it on PATH", then the card re-renders.
- When the line turns to On PATH, it rises in with a brighter tint that settles, and the check pops once with a ring.
- The terminal on board 1 is an illustration for the canvas only. It is not a proposal for the app.

## Files

| File | Purpose |
| --- | --- |
| `canvas.json` | Canvas: two pages, three boards, one title note per page, one sticky note per board. |
| `CommandLine.dc.html` | Board 1, the card on the Service page with a terminal illustration, interactive through every state. |
| `CommandLineStates.dc.html` | Board 2, all five states in English and Cantonese, the check order and the string table. |
| `CommandLineNarrow.dc.html` | Board 3, the card at 360 px (English, focus ring, Cantonese) and the three motions. |
| `fonts/` | Roboto and Roboto Mono (latin subsets) used by the boards. |
| `frames/` | Rendered frames, listed below. |
| `REHEARSAL.md` | Review findings and fixes. |

## Pages and boards

| Page | Board | Artboard | Frames |
| --- | --- | --- | --- |
| Card and states (`card`, opens first) | 1 · Command line card | `CommandLine.dc.html` | `command-line-dark.png` (2880x1562), `command-line-not-yet-dark.png` (2880x1626), `command-line-pressed-dark.png` (2880x1562, after pressing Put it on PATH) |
| | 2 · Every state, English and Cantonese | `CommandLineStates.dc.html` | `command-line-states-dark.png` (2880x3534) |
| Narrow and motion (`narrow`) | 3 · Narrow window and motion | `CommandLineNarrow.dc.html` | `command-line-narrow-dark.png`, `command-line-narrow-reduced-dark.png` (each 2880x2456) |

## Tweaks and sticky notes

Every board has `accent` (Look; mint `#6FDBB4` by default, with blue `#8AB4FF`, amber `#FFB870` and lilac
`#CFBCFF`) and `motion` (on by default; off stills every animation and leaves the end state). The status line's
mint is the fixed app colour, not the accent. Each board has a sticky note just to its right on the same page saying
what it shows, what to try and what is not built.

| Board | Board-specific Tweaks |
| --- | --- |
| 1 · Command line card | `state` (on, notyet, foreign, badtype, portable; default on) |
| 2 · Every state | `state` (same options; default foreign), outlines one state in both languages |
| 3 · Narrow and motion | `state` (notyet, foreign, badtype; default notyet) for the not on PATH phones |

## Motion

| Motion | Kind | Timing | Reduced motion |
| --- | --- | --- | --- |
| Status line changes | Normal | 240 ms rise of 6 px, emphasized decelerate `cubic-bezier(0.05, 0.7, 0.1, 1)`; tint settles over 900 ms | The new line replaces the old one in place |
| Check pops when the command lands | Dramatic | 420 ms pop (spring 0.56), 700 ms ring | The icon appears at full size |
| Button press and work | Normal | 100 ms press to 0.96; spinner while working | No dip; the label swaps to the working text and back |

## Accessibility notes

- Every state is in words; colour and icon only repeat it.
- The status line stays a polite live region, so the change after Put it on PATH is announced.
- Put it on PATH is a 48 px full-width target in the narrow layout, with a 2 px accent focus ring and a surface gap.
- Long paths break inside the line rather than being cut off.
- Reduced motion, or the motion Tweak off, stills every animation and leaves its end state.

## Rules that did not apply

- Light frames: the app opens dark by default and these boards carry no theme Tweak.

## Not checked

- Nothing here was built or run in the app. The install folder and the terminal output are examples.
- The boards were rendered with a local stand-in for the design tool's runtime, not the hosted design tool.
- Keyboard order and screen reader output were not tested with assistive technology. Contrast was judged by eye.
- Cantonese strings were written for the design and need a native review.
