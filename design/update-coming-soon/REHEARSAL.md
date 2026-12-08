# Rehearsal: update coming soon boards

Frames were rendered locally with Microsoft Edge (Playwright, headless) at 1440 px wide and scale 2, read, fixed and
rendered again. The files in `frames/` are the final renders. The review followed the Stageshow skill: restraint,
framing, every motion with a cause, and a frame-by-frame read for faults.

The boards were rendered with a local stand-in for the design tool's board runtime (it reads `data-props`, runs the
board logic and fills the template, and handles clicks only). It is not the hosted design tool, so small differences
in the hosted view are possible. State frames were rendered with query parameters that set the Tweaks, and the
detail frame with one click on Show run detail.

## Findings fixed

| Board | Finding | Fix |
| --- | --- | --- |
| Run detail | The board never finished rendering: a text node holding two expressions ("start · duration") was misread by the runtime. | Each expression sits in its own span. |
| Run detail | Waiting jobs ended with a stray separator dot. | The separator shows only when a duration exists. |
| Run detail | Job icons kept one colour whatever the state. | Icon colour follows the job state. |
| Run detail | The failed job's duration did not match the problem time. | Duration corrected to 7 min 06 s. |
| Honest states | A large empty band beside the short states. | States set in two columns: absent, replaced, offline and unknown on the left; published and stalled on the right. |
| Cantonese and bilingual | Bilingual lines were cramped in three columns. | Columns use the narrow block layout. Column letters corrected to A, B, C. |
| Update coming soon | Failed and stalled blocks kept the building subtitle and icon colour. | Subtitles say the build did not build or has not moved; the icon takes the danger or warning colour. |
| Problem log | Open on GitHub fell back to the mono font. | Uses the label font. |
| Live console | Search count read "1 matches". | Reads "1 match". |
| Live console | Search, pause and copy stayed visible when there was no log. | Toolbar controls are hidden in the sign-in and unavailable states. |
| Motion | Loops restarted before their end state could be read; the reduced motion chip showed "running". | Loop timings hold the end state; reduced motion rests on "done". |
| Motion | Console lines wrapped inside their tile. | Lines shortened. |
| All | One step label used a private shorthand for build files and for a push to main. | Plain wording: "files" and "a push to main". |

## Checked and left as is

- The running wave is invisible in some stills because it is mid-loop; it is motion and reads in the live board.
- No render errors and no unexpected overflow were reported by the render tool.
- `frames/motion-reduced-dark.png` is rendered with reduced motion: every tile rests on its end state.

## Not done in this rehearsal

- No light theme frames. Reduced motion frames for the Motion board only.
- Frames for the delayed, truncated and unavailable console states, and the replaced, offline and unknown block
  states on their own, were not rendered; they appear on boards 2 and 6 through Tweaks.
- Keyboard order and screen reader output were not checked with assistive technology.
