# Design board generators

Python that writes the design boards in `design/*/*.dc.html` and the hosted design canvas's copies. `common.py` holds
the shared style, icons and page wrapper; each other module builds one feature's boards; `build*.py` write them out
and update the canvas file. `look_template.py` renders boards in the hosted canvas viewer for review.

They were written in working folders (`/home/claude/gen`, `/home/claude/canvas`); run them from a copy with those
paths set to your own folders. The hosted canvas holds the boards' own titles and notes.
