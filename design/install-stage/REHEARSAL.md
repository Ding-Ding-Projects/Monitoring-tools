# Rehearsal: install takeover boards

Frames were rendered locally with Microsoft Edge (Playwright, headless) at 1440 px wide and scale 2, read, fixed and
rendered again. The files in `frames/` are the final renders. The review followed the Stageshow skill: restraint,
framing, every motion with a cause, and a frame-by-frame read for faults.

The boards were rendered with a local stand-in for the design tool's board runtime (it reads `data-props`, runs the
board logic and fills the template, and handles clicks and Esc only). It is not the hosted design tool, so small
differences in the hosted view are possible. State frames were rendered with query parameters that set the Tweaks;
the success frame was taken 650 ms after load so the confetti is in flight.

## Findings fixed

| Board | Finding | Fix |
| --- | --- | --- |
| All | Backslashes in the install folder and the FFmpeg path were lost, and one became a control character. | Backslashes escaped in the board logic. |
| Live | The "8 s" tick on the timeline axis wrapped onto two lines. | Axis labels do not wrap. |
| Narrow and motion | The 360 px phones left a large empty area under the card. | Phone height reduced to fit the tallest card. |
| Narrow and motion | On the 720 x 460 screen the card was cut at the bottom with no sign that it scrolls. | A visible scroll bar on the takeover area. |

## Checked and left as is

- At 360 px the heading "Installation failed" wraps to two lines and the buttons stack, because the app keeps its
  40 px padding. This is the built behaviour and nothing is cut off.
- No render errors and no unexpected overflow were reported by the render tool.
- `frames/install-stage-failure-reduced-dark.png` and `frames/install-stage-narrow-reduced-dark.png` are rendered with
  reduced motion: no confetti, no shake, the ring at rest and every tile on its end state.

## Not done in this rehearsal

- No light theme frames.
- No frame of the closed state after 7 s; it is reachable live on board 1.
- Keyboard order and screen reader output were not checked with assistive technology.
