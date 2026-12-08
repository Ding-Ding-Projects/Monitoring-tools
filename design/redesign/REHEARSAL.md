# Rehearsal: control centre redesign boards

Frames were rendered locally with Microsoft Edge (Playwright, headless) at scale 2, read, fixed and rendered
again. The files in `frames/` are the final renders. The review followed the Stageshow skill: restraint, framing,
every motion with a cause, and a frame-by-frame read for faults.

The boards were rendered with a local stand-in for the design tool's board runtime (it reads `data-props`, runs the
board logic and fills the template, and handles clicks only). It is not the hosted design tool, so small differences
in the hosted view are possible. Theme and Tweak frames were rendered with query parameters, and the Cantonese
frames with one click on the language button or the More sheet chip.

## Findings fixed

| Board | Finding | Fix |
| --- | --- | --- |
| Shell | The first page shown was Clipboard > History, which looked almost empty. | The shell opens on Servers and AI > Local AI, and generic pages show an "Also in" row of sibling pages. |
| Shell | Card descriptions repeated the card title. | Descriptions use the rest of the inventory line. |
| Shell | One card title was cut inside a bracket. | Short titles split at the colon, bracket or comma, with a length limit. |
| Shell | The current page had no active workspace tab when it was not one of the open tabs. | The current page is added as the active tab. |
| Home | The bottom row was clipped and offset by a stray card margin. | Margin removed, tiles tightened, lists cut to three items and quick actions to four; the annotation text matches. |
| Page template | Help buttons on settings rows were inconsistent and the selected segment had no check. | One help button style; the selected segment shows a check. |
| Narrow | The board was wider than its frame. | Board width 1520, frames rendered at 1616. |
| Narrow | The drawer scrim was too light to separate the drawer from the page. | Scrim darkened. |
| Narrow | Captions of different lengths pushed the devices to different heights. | Captions share a minimum height. |
| Navigation | The search card claimed matches on old tab names that the index does not hold. | Text corrected. |

## Checked and left as is

- No render errors and no unexpected overflow were reported by the render tool.
- `frames/narrow-reduced-dark.png` is rendered with reduced motion: every motion rests on its end state.
- The light theme was checked on Home and the page template.
- The workspace tabs keep a fixed width, so short names leave space beside them; this matches the current app.

## Not done in this rehearsal

- No light frames for Shell (the board shows light below dark), Navigation or Narrow.
- Keyboard order and screen reader output were not checked with assistive technology.
- The Cantonese strings were not reviewed by a native speaker.
- Publishing to the hosted design canvas is pending.
