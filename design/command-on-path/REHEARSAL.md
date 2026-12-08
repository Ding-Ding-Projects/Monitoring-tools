# Rehearsal: command on PATH boards

Frames were rendered locally with Microsoft Edge (Playwright, headless) at 1440 px wide and scale 2, read, fixed and
rendered again. The files in `frames/` are the final renders. The review followed the Stageshow skill: restraint,
framing, every motion with a cause, and a frame-by-frame read for faults.

The boards were rendered with a local stand-in for the design tool's board runtime (it reads `data-props`, runs the
board logic and fills the template, and handles clicks only). It is not the hosted design tool, so small differences
in the hosted view are possible. State frames were rendered with query parameters that set the Tweaks, and the
pressed frame with one click on Put it on PATH.

## Findings fixed

| Board | Finding | Fix |
| --- | --- | --- |
| All | Backslashes in the install folder and the prompt were lost, so the path read as one word with a control character. | Backslashes escaped in the board logic. |
| Narrow and motion | With reduced motion, the status line tile showed both lines on top of each other. | The amber line rests hidden; the end state is the mint line alone. |
| Narrow and motion | The pop tile was empty in a still taken mid-loop. | The loop holds the popped check for most of its length. |
| Narrow and motion | The middle phone sat lower than its neighbours because its caption wrapped. | Captions share a minimum height. |
| Every state | Colour names wrapped under their dots in the state table. | The colour column does not wrap. |

## Checked and left as is

- The terminal caret is invisible in some stills because it blinks.
- No render errors and no unexpected overflow were reported by the render tool.
- `frames/command-line-narrow-reduced-dark.png` is rendered with reduced motion: every tile rests on its end state.

## Not done in this rehearsal

- No light theme frames.
- Separate frames for the file in the way, unexpected PATH type and portable states on board 1; they appear on
  board 2 and through the state chips.
- Keyboard order and screen reader output were not checked with assistive technology.
