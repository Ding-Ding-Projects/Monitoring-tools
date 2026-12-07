# Rehearsal: storage and health boards

Frames were rendered locally with Microsoft Edge (Playwright, headless) at 1440 px wide and scale 2, read, fixed
and rendered again. The files in `frames/` are the final renders. The review followed the Stageshow skill's
`references/review.md`, `references/craft.md`, `references/motion.md` and `references/rehearse.md` (Stageshow commit
`299140fafd08df55a9c234e610c3f64af3f45531`).

The boards were rendered with a local stand-in for the design tool's board runtime (it reads `data-props`, runs the
board logic and fills the template). It is not the hosted design tool, so small differences in the hosted view are
possible.

## Findings fixed

| Board | Finding | Fix |
| --- | --- | --- |
| Warning boards | The "opens at" label sat on top of the chart line. | Label moved above the limit line, clear of the plotted readings. |
| Warning boards | The limit label and the reopen label collided when the two lines were close (90 and 85). | Labels placed on opposite sides of their lines. |
| Warning boards | The main button wrapped onto two lines. | Button kept on one line; helper buttons sit to its left. |
| Warning boards | Empty space inside the blocks under the chart. | Blocks tightened to their content. |
| Low disk warning | Board failed to render: three values used by the template were missing from the board logic. | Added the drive share, free space and verdict values. |
| Drives | The drive names and the second drive example did not match across boards. | One drive set (C: Windows, D: Data, E: Games) used on every board. |
| Drives | Empty space in the drive card. | Card tightened to its rows. |
| Drives, Motion | Wording "on C:." read as a typo. | "on drive C." in sentences, and "on C:" where it ends a short label. |
| Drives | The done sweep left a thin bright sliver at the right edge after it finished. | Sweep runs once and ends fully outside the banner. |
| Live | The six minute lines drew as a flat stroke. | Fixed the path so it draws from left to right. |
| Folders | The right column was empty under the confirm window. | Added the three step strip (turn both keys, slide all the way, clean up wakes). |
| Narrow | The cleanup checklist was cramped with sizes at the right edge. | Sizes moved under each name and the administrator tag wraps. |
| Motion | The snooze and dismiss demo ended on an empty panel. | The demo loops so both directions are seen, and rests on the snoozed pill. |
| Motion | The ghost dialog behind "Warning arrives" was not dimmed because the animation's fill overrode its opacity. | Opacity moved onto a wrapper the animation does not touch. |

## Checked and left as is

- The render tool reports one element wider than its box on Drives (done stage) and Motion: the done sweep banner.
  That is the sweep highlight travelling past the edge inside a clipped wrapper, which is intended.
- The only network errors during rendering were the missing favicon.
- `frames/motion-reduced-dark.png` is rendered with reduced motion: every demo rests on its end state.

## Not done in this rehearsal

- The Stageshow gold examples were not filmed beside these boards. The closest examples are `dark-hero` (dark product
  surface with one strong accent) and `payout-flow` (step by step choreography), used as reference only.
- The light theme exists on the Live board only; the other boards were not rendered light.
- Reduced motion frames were rendered for the Motion board only.
- Keyboard order and screen reader output were not checked with assistive technology.
