# quicktype Studio in Monitoring Tools: design handoff

One board, `Studio.dc.html` (page `qt-studio`), for the Tools card and the window that hosts quicktype Studio.

| Board | What it shows | Tweaks |
| --- | --- | --- |
| 1 · `Studio.dc.html` | The Tools card (what it does, 27 languages, nothing is sent, Open quicktype Studio, Open a JSON file) and the host window: a thin bar with the name, the pinned version and the offline promise, and the studio inside it. The studio itself is the reference app's interface and follows its own design. | accent, motion, theme, state (open, nowebview, nobundle) |

## Build notes

- The studio is the reference quicktype Studio (`Ding-Ding-Projects/quicktype`, `studio/`) built as its browser edition
  from a pinned commit by the build workflow, and embedded in the app. It is not rebuilt or restyled here.
- The window serves the studio's files from inside the app under its own address, blocks every other request, and
  opens outside links in the default browser.
- No WebView2 runtime, or a local build without the studio step, shows the exact reason in the card and in the window.
- TypeScript input stays visible with the studio's own reason (it needs the TypeScript compiler).

## Frames

| Frame | Board and state |
| --- | --- |
| `frames/studio-open-dark.png` | The Tools card and the studio open |

## Built differently from the board

- **Open a JSON file** on the Tools card is left out. Dropping a `.json` file on the studio's JSON editor opens it, without giving the page a way to read files on this computer.
