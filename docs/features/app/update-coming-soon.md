# Update coming soon

While a newer version is being built but is not published yet, the Updates card on the About page says
**Update coming soon** instead of saying nothing.

## What it shows

- The coming version number (the latest release plus one, the same rule the release workflow uses).
- A bar with one segment per stage, and the six stages as rows: Source received, Waiting its turn, Building and
  checking, Packaging, Publishing, Update feed moved. Each stage is Waiting, Running, Done, Failed or Skipped, taken from the
  real state of the workflow's steps; nothing moves without a real change behind it.
- When the build started and how long it has run, in 24-hour time, and the time left, labelled as an estimate from
  recent successful builds.
- Job counts (done, running, waiting, failed, skipped).
- **Run detail** (folded by default): every job with the runner it runs on, and every step with its start time,
  duration, progress bar and state. A running step's bar pulses, because the record gives no percentage.
- **Problems**: every failure, warning and note the run recorded, failures first, with job, step and line, and a link
  to open it on GitHub. A failed build leads with its first problem.
- **Live log**: GitHub only gives a build's log to signed-in people and the app does not sign in, so the console says
  so plainly and points to the build on GitHub instead of inventing lines.
- **What it will contain**: the commit subjects between the installed version and the build.

## Honest states

| State | Wording |
| --- | --- |
| Building | The stages above |
| Stalled | "No stage has changed for N minutes." after 20 minutes without a change |
| Build failed | "Version N did not finish building. The next change starts a new build." |
| Replaced | "This build was replaced by a newer one." |
| Offline | Keeps the last known stages and says the build cannot be followed right now |
| Unknown | GitHub's request limit is used up, or the record could not be read |
| Published | The block becomes "Version N is published. It installs by itself at a quiet moment..." |
| Nothing in flight | The block is absent |

## Boundaries

- It only reads the public workflow record of this repository. It never downloads, installs or restarts anything and
  never changes the automatic update setting; installing stays with the existing updater.
- It polls only while the About page is open, at most every 90 seconds, with conditional requests, so an unchanged
  record does not use up GitHub's limit for requests that are not signed in. It sends no account data.
- Reduced motion stills the pulse on running stages and steps.

## Verification

- Self-test `MonitoringTools.exe --selftest DIR` with `MT_ONLY=comingsoon`: four checks drive building, failed,
  stalled, replaced, published, offline and nothing-in-flight from recorded replies, and check that the updater was
  never launched. Forcing the update feed stage to Done turned the first check red; restoring it turned it green.
- Captures: `docs/evidence/2026-12-07-update-coming-soon/` in the repository (`coming-soon-*.png`).
- Live: on 2026-12-07 the block read the real record mid-build (version 1.0.77 building, one build queued behind it);
  that run showed two fixes: follow the oldest unfinished run, and name the stage "Building and checking".
- Design: [boards](../../../design/update-coming-soon/HANDOFF.md) in `design/update-coming-soon/`.
- Each stage row carries the real times of its steps: when it started, and how long it took or has been running.
  Stages with no started step show no time.
- The problem list has filter chips (All, Errors, Warnings, Notes) with real counts.
- Below 520 px the block stacks its stage rows into one column and drops the step bars, so nothing is cut. The
  window's own minimum width is 720 px (capture `coming-soon-narrow`). Self-test checks cover stage times, the filter
  and the narrow stacking.
- Not built yet from the boards: log excerpts in the problem log, and the console's pause, search and copy. Both need
  log lines, which GitHub only serves to signed-in people.
- Not tested yet: one build followed all the way from waiting to published.
