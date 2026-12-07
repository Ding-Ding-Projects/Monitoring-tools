# Rehearsal: clean-up reminder and path drop helper boards

Frames were rendered locally with Microsoft Edge (Playwright, headless) at 1440 px wide and scale 2, read, fixed and
rendered again. The files in `frames/` are the final renders. The review followed the Stageshow skill (`SKILL.md`,
version 1.1.1): restraint, framing, every motion with a cause, and a frame-by-frame read for faults.

The boards were rendered with a local stand-in for the design tool's board runtime (it reads `data-props`, runs the
board logic and fills the template, and handles clicks only). It is not the hosted design tool, so small differences
in the hosted view are possible. State frames were rendered with query parameters that set the Tweaks, and the
Settings frame with one click on Show a reminder now.

## Findings fixed

| Board | Finding | Fix |
| --- | --- | --- |
| Drop helper, places, narrow | The floating label of every path box was cut off at its top edge ("Folder to publish" showed as half a line). | The box no longer clips its content; only the value text truncates with an ellipsis. |
| Reminder | A large empty band under the desktop scene while the right column ran on. | "What each button does" moved under the scene as three cards. |
| Reminder | The faded older toast in the stack overlapped the notes window. | Notes window made narrower and moved left. |
| Cantonese and bilingual | The three desktop scenes started at different heights because the captions wrapped differently, and two thirds of each scene was empty wallpaper. | Captions given one height; scenes shortened to fit the tallest toast. |
| Settings | Empty wallpaper above the preview toast. | Preview scene shortened. |
| Narrow | The helper shared a line with Browse, which did not match "stacks under the box, full width". | Box and Browse share the first line; the helper takes the full width of the line below. Copy updated. |
| Narrow | The info banner said Browse sits "beside the helper". | Now "beside the box". |
| Motion | The toast tile was cut at the top because a scale transform kept the full layout height. | Scaled with zoom so the layout shrinks too. |
| Motion | The drag ghost and cursor covered the words "set the" on the helper. | The ghost ends just past the label. |

## Checked and left as is

- The refused helper uses the dark danger wash with light text; it reads clearly at both sizes.
- In the Cantonese Settings frame the navigation rail and the preview hint stay English; noted on the sticky.
- No render errors and no unexpected overflow were reported by the render tool.
- `frames/motion-reduced-dark.png` is rendered with reduced motion: every tile rests on its end state.

## Not done in this rehearsal

- The Stageshow gold examples were not filmed beside these boards; `dark-hero` (dark surface, one accent) and
  `form-error` (an error on the field that caused it, cleared by fixing it) were used as reference only.
- No light theme frames. Reduced motion frames for the Motion board only.
- Keyboard order and screen reader output were not checked with assistive technology.
