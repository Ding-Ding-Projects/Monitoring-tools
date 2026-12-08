# Browser checks for the project site's web studio

Headless Chrome checks driven with Playwright for Python, run by hand before release (not part of the build).

1. Build the site: `node scripts/build-site.mjs --out /tmp/site`
2. Serve it: `cd /tmp/site && python3 -m http.server 8765`
3. Run a check: `python3 tests/site-studio/02-select-style-undo-download.py`

They expect Chrome at `/usr/bin/google-chrome` and write screenshots to `/tmp/stutest/`. A headless browser does not
drag into the canvas frame, so `06-synthetic-drops.py` sends the drag events itself. `renderboard.py` renders a design
board's state outside the hosted canvas for a quick look.
