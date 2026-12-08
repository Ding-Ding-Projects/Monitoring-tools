# Rehearsal: redesign pages A

Each board was filmed in every section of every sub-page, reviewed frame by frame for clipping, overlap and anything that looked wrong, fixed in the generator, and filmed again. The render also checks for horizontal overflow inside clipped elements and for a page area taller than the window.

## Frames

50 frames at 2x (3072 px wide):

- Every section, dark theme: `clipboard-history-1..3`, `clipboard-toasts-1..2`, `clipboard-sounds`, `files-convert-1..2`, `files-draw`, `files-base64`, `files-vdisks-1..4`, `system-internet-1..2`, `system-dns`, `system-health-1..2`, `system-drives-1..3`.
- Empty and error for every sub-page: `*-empty.png`, `*-error.png`.
- Light theme per board: `clipboard-light`, `files-light`, `system-light`.
- Reduced motion per board: `*-reduced-motion.png` (animations off, everything in its final place).

## Found and fixed

1. **Icons missing on the second and third board.** The icon sprite was emptied after the first board, so every icon on Files and media and Network and system rendered blank. Fixed by giving every board the full icon set.
2. **Backslashes lost in the FFmpeg path.** `\f` was read as an escape and the path printed without separators. Fixed by escaping the path.
3. **FFmpeg location squeezed into a narrow column.** The label wrapped to five lines beside the long path. The path now sits under its label at full width, and the card description is shorter.
4. **Sounds and media cramped side by side.** Labels such as the volume row and "Hear a cue" wrapped to three lines. The two cards now stack, up to 1000 px wide.
5. **Virtual disks error state too tall.** With the error banner, the library section was 34 px taller than the window. The library now lists three disks; the count reads 3 disks.

## Checked and left as is

- The 360 px filter chip row is clipped on purpose, with a fade at the right edge, to show that it scrolls sideways.
- "Change folder…" on the repository card and "Clear snoozes" on the warnings card move to a second line at this width. Both remain fully visible and keep a 48 px target.
- Selected rows in Clean up and In memory sit next to each other with a shared tint; the checkboxes carry the state.

## Final run

No console errors, no unexpected overflow, no page taller than its window in any frame. Coverage: 29 of 29 inventory ids, each exactly once (see `COVERAGE-A.md`).
