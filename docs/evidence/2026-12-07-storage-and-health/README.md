# Storage and health captures (2026-12-07)

| File | What it shows |
| --- | --- |
| `health-live.png` | The Storage and health page with this machine's real readings |
| `health-warnings.png` | The warnings card: switches, limits and preview buttons |
| `health-drives.png` | Drives (sample drives) and the clean-up list for the chosen drive |
| `health-warn-hot.png` | Processor too hot, sample readings |
| `health-warn-cpu.png` | Processor overloaded, sample readings and sample programs |
| `health-warn-ram.png` | Memory overloaded, sample readings and sample programs |
| `health-warn-disk.png` | Low disk space on a sample drive |

- Source: the commit that adds this folder, built in Debug with `dotnet build`.
- Route: `MonitoringTools.exe --screenshots DIR` with `MT_SHOTS_ONLY=health`, launched on a named hidden
  desktop. The application renders its own windows to PNG at 2x; nothing ran on the visible desktop.
- Privacy: the warnings use sample readings and sample program names and the drive list uses sample drives.
  The live readings card shows only percentages, memory size and a thermal zone name.
- Every image was opened and inspected. These captures do not prove that a warning opens on its own under real
  load; that logic is covered by the self-tests listed in the feature article.
