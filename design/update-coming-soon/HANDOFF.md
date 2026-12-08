# Update coming soon: design handoff

Design canvas for the "Update coming soon" feature of Monitoring Tools (WPF, Material 3): a block in the Updates card
that shows a newer build while it is being made, before it is published. The artboards (`*.dc.html`) are design
references, not shipped code; this pass does not change the app. Implement them natively with the existing theme
roles (`B.*` brushes in `Theme.xaml`), Roboto and Roboto Mono, and the existing Updates card on the About page.

Frames in `frames/` are renders of the boards in headless Microsoft Edge at 1440 px wide, scale 2 (2880 px images),
with the repository's Roboto and Roboto Mono copied into `fonts/`. Cantonese text uses Microsoft JhengHei UI.
Icons are Material Symbols (rounded), inlined from `@material-design-icons/svg`.

The hosted design canvas was not published from this session; publishing is pending. These files are the record of
the design: open `canvas.json` in the design tool, or open any `*.dc.html` board directly in a browser.

## Behaviour the boards assume

- The block appears only while a newer build than the installed version is in flight. When no build is in flight the
  block is absent: the Updates card looks exactly as it does today.
- The block never downloads or installs anything. Its footer says so in every state. When the build is published,
  the block becomes the normal update offer.
- Header: "Update coming soon", the version being made, and a state pill.
- A segmented progress bar with one segment per stage: done (filled), running (partly filled, striped), failed
  (danger colour), skipped (hatched), waiting (empty).
- One row per stage: Source received, Waiting its turn, Building (one row per job, with its runner), Packaging,
  Publishing, Update feed moved. Each row has a state chip with icon and word: waiting, running, done, failed,
  skipped. Times are 24-hour (`14:02:08`); durations read `7 min 06 s`.
- Started time, elapsed time, and a time left labelled "estimate". The estimate is hidden when there is no basis.
- "What it will contain": the commits since the installed version, newest first.
- Show run detail opens live counts (jobs done, running, waiting; steps done) and every job's steps.
- Open on GitHub opens the run. The block reads run state only; it never starts, cancels or reruns anything.

Honest states (board 2):

| State | What the block shows |
| --- | --- |
| absent | Nothing. No build is in flight. |
| replaced | The build was cancelled when newer source arrived; it names the version being made instead. |
| offline | Run state cannot be reached. Last known stage and the time it was last seen. |
| unknown | GitHub answered, but the run did not say which stage it is in. No stage is guessed. |
| stalled | No stage change for 20 minutes. Warning banner; nothing is installed meanwhile. |
| failed | Failure banner first, then the first problem. The build will not be offered. |
| published | The block hands over to the normal update offer. |

Run detail and problem log (boards 4 and 5):

- Every job lists its runner, its steps, their states and times. A running step shows a determinate bar when the step
  reports a count and an indeterminate wave when it does not.
- The problem log lists problems newest first, each with job, step, line and time. Each expands to its log excerpt
  and has Open on GitHub at that line. A failed run puts its first problem at the top.

Live console (board 6):

- The selected job's log with ANSI colours, auto-follow with Pause and Resume, search with the `.*` regex builder
  button beside it, copy, and Jump to first problem.
- Honest states: sign-in needed (log hidden, stages still update), delayed (banner with the age of the last line),
  truncated (banner: only the last part of a long log is shown, with a link to the full log), unavailable (log
  cannot be fetched; stages still update). In the empty states the toolbar controls are hidden.

## Files

| File | Purpose |
| --- | --- |
| `canvas.json` | Canvas: four pages, eight boards, one title note per page, one sticky note per board. |
| `ComingSoon.dc.html` | Board 1, the block, interactive through every stage. |
| `ComingSoonStates.dc.html` | Board 2, every honest state and its line. |
| `ComingSoonCantonese.dc.html` | Board 3, English, Cantonese and bilingual, with the string table. |
| `RunDetail.dc.html` | Board 4, every job and step. |
| `ProblemLog.dc.html` | Board 5, the problem log. |
| `LiveConsole.dc.html` | Board 6, the live console and its states. |
| `Narrow.dc.html` | Board 7, the block, a failed run and the console at 360 px. |
| `Motion.dc.html` | Board 8, the six motions with timing, reason and reduced motion. |
| `fonts/` | Roboto and Roboto Mono (latin subsets) used by the boards. |
| `frames/` | Rendered frames, listed below. |
| `REHEARSAL.md` | Review findings and fixes. |

## Pages and boards

| Page | Board | Artboard | Frames |
| --- | --- | --- | --- |
| Coming soon block (`block`, opens first) | 1 · Update coming soon | `ComingSoon.dc.html` | `coming-soon-dark.png` (2880x2640), `coming-soon-failed-dark.png` (2880x2722), `coming-soon-published-dark.png` (2880x1902), `coming-soon-detail-open-dark.png` (2880x2836) |
| | 2 · Honest states | `ComingSoonStates.dc.html` | `coming-soon-states-dark.png` (2880x3696) |
| | 3 · Cantonese and bilingual | `ComingSoonCantonese.dc.html` | `coming-soon-cantonese-dark.png` (2880x3768) |
| Run detail (`detail`) | 4 · Run detail: jobs and steps | `RunDetail.dc.html` | `run-detail-dark.png` (2880x2318), `run-detail-failed-dark.png` (2880x2296) |
| | 5 · Problem log | `ProblemLog.dc.html` | `problem-log-dark.png` (2880x2306), `problem-log-warnings-dark.png` (2880x1488) |
| Live console (`console`) | 6 · Live console | `LiveConsole.dc.html` | `live-console-dark.png`, `live-console-paused-dark.png`, `live-console-signin-dark.png` (each 2880x1548) |
| Narrow and motion (`narrow`) | 7 · Narrow window, 360 px | `Narrow.dc.html` | `narrow-dark.png` (2880x3432), `narrow-stalled-signin-dark.png` (2880x3560) |
| | 8 · Motion | `Motion.dc.html` | `motion-dark.png`, `motion-reduced-dark.png` (each 2880x2312) |

## Tweaks and sticky notes

Every board has `accent` (Look; mint `#6FDBB4` by default, with blue `#8AB4FF`, amber `#FFB870` and lilac
`#CFBCFF`) and `motion` (on by default; off stills every animation and leaves the end state). Each board has a
sticky note just to its right on the same page saying what it shows, what to try and what is not built.

| Board | Board-specific Tweaks |
| --- | --- |
| 1 · Update coming soon | `stage` (received, waiting, building, packaging, publishing, feed, published, failed, stalled; default building) |
| 2 · Honest states | `state` (absent, published, replaced, stalled, offline, unknown; default stalled) |
| 3 · Cantonese and bilingual | `language` (english, cantonese, bilingual; default cantonese) |
| 4 · Run detail | `run` (building, failed) |
| 5 · Problem log | `run` (failed, warnings only) |
| 6 · Live console | `consoleState` (streaming, paused, delayed, truncated, signin, unavailable) |
| 7 · Narrow window | `state` (received to publishing, stalled), `console` (streaming, signin) |
| 8 · Motion | none beyond accent and motion |

## Motion

| Motion | Kind | Timing | Reduced motion |
| --- | --- | --- | --- |
| Segment fills on stage progress | Normal | 400 ms, emphasized decelerate `cubic-bezier(0.05, 0.7, 0.1, 1)` | The segment jumps to its new width; no stripes |
| Chip morphs, then the check pops | Dramatic | 250 ms chip, 350 ms pop (spring 0.56), 600 ms ring | Chip and icon swap in place; no pop, no ring |
| Rows reveal in order | Normal | 300 ms, emphasized decelerate, 30 ms stagger | Rows appear at once |
| Indeterminate wave and determinate fill | Normal | 1.6 s loop, standard; fill 400 ms | Still 38% band labelled "In progress"; fills jump |
| New console lines slide up | Normal | 160 ms, emphasized decelerate, 6 px | Lines appear in place; paused, the view never moves |
| Failure arrives | Normal | 300 ms, emphasized decelerate, no shake | Banner and colours change in place |

## Accessibility notes

- Every state is in words: chips carry an icon and a word, segments are backed by the stage rows, and colour never
  carries a state alone.
- Stage changes, failure and stall are announced politely; the time ticking is not announced.
- The console is a log region; following can be paused, and pausing never moves the view.
- Every button and chip is a 48 px target in the narrow layout. Keyboard focus shows a 2 px accent ring with a
  surface gap (shown on board 7).
- Reduced motion, or the motion Tweak off, stills every animation and leaves its end state.

## Rules that did not apply

- Light frames: the app opens dark by default and these boards carry no theme Tweak.
- Phone boards beyond 360 px: the narrowest surface is the Control centre window at 360 px, shown on board 7.

## Not checked

- Nothing here was built or run in the app. Versions, stage names, runners, times, commits, problems and log lines
  are examples.
- The boards were rendered with a local stand-in for the design tool's runtime, not the hosted design tool.
- Keyboard order and screen reader output were not tested with assistive technology. Contrast was judged by eye.
- The data source (the GitHub run, jobs and logs APIs) and its sign-in are not designed here beyond their states.
