# Clean-up reminder and path drop helper captures (2026-12-07)

| File | What it shows |
| --- | --- |
| `cleanmess-settings.png` | Modes: the clean-up reminder card with the full reason, the interval and the preview button |
| `cleanmess-toast.png` | The clean-up reminder toast in English |
| `cleanmess-toast-cantonese.png` | The same toast in Cantonese |
| `drop-helper-idle.png` | Modes: the settings file box with its drop helper beside Browse |
| `drop-helper-over.png` | The helper while something is dragged over it |
| `drop-helper-refused.png` | A folder dropped on the settings file box is refused with the reason; the box keeps its value |
| `drop-helper-accepted.png` | A .json file dropped on the helper fills the box |

- Source: the commit that adds this folder, built in Debug with `dotnet build`.
- Route: `MonitoringTools.exe --screenshots DIR` with `MT_SHOTS_ONLY=cleandrop`, launched on a named hidden desktop.
  The application renders its own windows to PNG at 2x; nothing ran on the visible desktop.
- The dragging-over state is shown by the helper's capture hook (a capture cannot hold a drag); the refused and
  accepted states come from the helper's real drop handling with real paths in a temporary folder.
- Privacy: captured on the Modes page, which shows no account names or personal paths. An earlier take on the Tools
  page showed signed-in account names and was discarded.
- Every image was opened and inspected.
