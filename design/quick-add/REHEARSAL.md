# Rehearsal: quick add boards

Frames were rendered locally with Microsoft Edge (Playwright, headless) at 1440 px wide and scale 2, read, fixed and
rendered again. The files in `frames/` are the final renders. The review followed the Stageshow skill: restraint,
framing, every motion with a cause, and a frame-by-frame read for faults.

The boards were rendered with a local stand-in for the design tool's board runtime (it reads `data-props`, runs the
board logic and fills the template, and handles clicks only). It is not the hosted design tool, so small differences
in the hosted view are possible. State frames were rendered with query parameters that set the Tweaks, and the saved
frame of board 1 with one click on Save.

## Findings fixed

| Board | Finding | Fix |
| --- | --- | --- |
| The four pointers | "Shortcuts and scripts" ran to the edge of the selected navigation pill. | The navigation rail is wider. |
| The four pointers | The toast showed both Browse in the strip and Pick ffmpeg.exe below it, two buttons for one picker. | The compact strip leaves Browse out; Pick ffmpeg.exe fills the box. |
| Narrow and motion | At 360 px Browse sat alone on a full row and the drop target split Browse from Save. | Browse and Save share a row; the drop target and All settings follow on their own rows. |
| Narrow and motion | With reduced motion, the Save press tile showed "Save" and "Saved" on top of each other. | The press label rests hidden; the end state is "Saved" alone. |

## Checked and left as is

- The caret in the typing state is invisible in some stills because it blinks.
- No render errors and no unexpected overflow were reported by the render tool.
- `frames/quick-add-narrow-reduced-dark.png` is rendered with reduced motion: every tile rests on its end state.

## Not done in this rehearsal

- No light theme frames.
- Separate frames for the empty and invalid states of board 2; they appear through Tweaks > state and on board 1.
- Keyboard order and screen reader output were not checked with assistive technology.
