# Update coming soon captures (2026-12-07)

| File | What it shows |
| --- | --- |
| `coming-soon-building.png` | About: version 1.0.77 building, with six stages, an estimate and what it will contain |
| `coming-soon-detail.png` | The run detail: the job, its runner, and every step with its time and progress |
| `coming-soon-failed.png` | A failed build leads with its first problem and lists every recorded problem |
| `coming-soon-stalled.png` | No stage change for 20 minutes: the build says it is stalled |
| `coming-soon-published.png` | Once published, the block becomes the ordinary update offer |
| `coming-soon-cantonese.png` | The building state in Cantonese |
| `coming-soon-live.png` | The real release record read live on 2026-12-07 while version 1.0.77 was building, with a second build queued behind it |

- Source: the commit that adds this folder, built in Debug with `dotnet build`.
- Route: `MonitoringTools.exe --screenshots DIR` with `MT_SHOTS_ONLY=comingsoon`, launched on a named hidden desktop.
  The application renders its own windows to PNG at 2x; nothing ran on the visible desktop.
- Data: `coming-soon-live.png` reads the real public record (`MT_SHOTS_ONLY=comingsoonlive`); the others use recorded release-workflow replies (the same ones the self-test uses), not a live build, so every state can be
  shown on demand. Times are shown in the capture machine's local time.
- Privacy: the About page's "Where things live" card lists real folder paths, so the capture run hides it. An earlier
  take showed it and was discarded.
- Every image was opened and inspected.
