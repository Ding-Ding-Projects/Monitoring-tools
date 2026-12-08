# Rehearsal, pages B

How the boards were checked. Each frame was filmed at 2x with Microsoft Edge through Playwright, looked at in full, fixed where needed, and filmed again. The render step also measures every element that overflows its box and prints it.

## Pass 1: first full film (39 frames)

Every sub-page and every section of the three desktop boards, one light-theme frame per group, one reduced-motion frame, and the three narrow boards.

| Frame | Finding | Fix |
| --- | --- | --- |
| `settings-about-0.png` | Where things live: the folder labels were cut to "Progr" and "Se" because the path and the Open button took the row. | Each row now has the label on top and the path as its supporting line in monospace, with only Open on the right. |
| `automation-schedules-0.png` | Settings file > File: the label and its help line were squeezed to one word per line beside the path field. | New `srow wrap` row: the label takes the full width and the path and Browse sit underneath. Applied to every path row on these boards (Publish folder, Clone folder, Arguments, Settings file, Language). |
| `servers-models-0.png` | Installed models: the search placeholder was cut to "Search inst...". | Placeholder shortened to "Search models". |
| `settings-records-0.png` | Notification centre: the search placeholder was cut to "Search notific...". | Placeholder shortened to "Search alerts". |
| `settings-language-0.png` | App language: the supporting line wrapped to three narrow lines beside the three-way choice. | The row wraps: the choice sits under the label. |
| `settings-service-0.png` | Command line > Command: the supporting line wrapped to three narrow lines. | The row wraps the command and Copy under the label. |
| `settings-narrow.png` | Phone C sat higher than phones A and B because its caption was one line shorter. | Captions have a fixed minimum height, so all three phones start on the same line. |
| `automation-narrow.png` | Phone B, Arguments: the field shrank to "-..." because the phone card rule outranked the wrap rule. | Added a matching narrow rule so wrapped rows on phones also put the control on its own line. |

## Pass 2: film again (39 frames)

All frames filmed again from the fixed source and looked at. No clipping, overlap or overflow is left except the section chip rows on the narrow boards, which the overflow check reports on purpose: they are a horizontal scroll with a fade at the edge, as on stage 1.

## Interaction check

`settings-records-click-changelog.png`: Records and exports opened on Notifications with motion off, then a real click on the Changelog section tab. The page switched to Changelog and its error banner, with no animation. This confirms the section tabs work and the motion Tweak stops the entry animation.

## Coverage check

The coverage script reads the IA.md rows for these three groups and counts every `data-inv` attribute in the three desktop boards. It was made to fail on purpose three ways, then restored:

| Change made by hand | Result |
| --- | --- |
| Removed the `service.commandline` id from the Settings board | FAIL, `service.commandline: drawn 0 times` |
| Added a second `ollama.pull` id to the Servers board | FAIL, `ollama.pull: drawn 2 times`, exit code 1 |
| Added `game.page` to a phone on the Automation narrow board | FAIL, `narrow boards carry ids: game.page`, exit code 1 |
| Regenerated the boards | PASS, 73 of 73, every id exactly once, exit code 0 |

## Not checked

- The boards have not been opened on the hosted design canvas yet.
- Cantonese and bilingual labels were not filmed; every frame is in English.
- Text sizes above 100 percent and display scales other than 2x were not filmed.
