# Web studio: design handoff

Design boards for the web app builder: a docked studio for building web apps and sites by drag and drop, with settings
for every element and one-click deployment. The artboards (`*.dc.html`) are design references, not shipped code;
nothing here is built in the app yet.

The boards load `./support.js`, which the design tool supplies; it is not stored in the repository. Fonts are the
repository's Roboto and Roboto Mono, copied into `fonts/`. Icons are stroke icons drawn for these boards.

## Pages and boards

| Page | Board | What it shows | Tweaks |
| --- | --- | --- | --- |
| Web studio: the studio (`hb-studio`) | 1 · `Studio.dc.html` | The studio window: Elements, Layers and Pages on the left, the page being edited in the middle, the inspector on the right with nine kinds of setting (Content, Layout, Style, States, Responsive, Data, Actions, Accessibility, Advanced), undo and redo, breakpoints, Preview and Deploy. | accent, motion, theme, stage (idle, dragging, selected) |
| Web studio: one-click deploy (`hb-deploy`) | 2 · `Deploy.dc.html` | The Deploy panel: this computer, a hosting machine over SSH, the appliance image, AWS containers behind a load balancer, the AWS appliance image; the plan before anything is created; billed resources, internal by default and the required tick for AWS; stages with times; the live log; the verified link; the version history with roll back. | accent, motion, theme, target, stage (choose, deploying, live, failed) |
| Web studio: data, preview and narrow (`hb-more`) | 3 · `Preview.dc.html` | Collections and forms that elements bind to, theme tokens, preview at three widths, the generated project with its Dockerfile and Compose file, the studio at 720 and 390 px, and each motion with its reduced end state. | accent, motion, theme |
| Web studio: your own server over SSH (`hb-host`) | 4 · `Host.dc.html` | Adding a hosting machine: name, address, user, SSH port and folder; key sign-in through the system SSH client with no stored password; the host key fingerprint shown for approval on first contact with the command to compare it; a changed key refusing everything; five read-only checks (reach, host key, sign-in, Docker with Compose, writable folder); saved machines with their state. | accent, motion, theme, state (new, checking, approve, ready, changed, nodocker) |
| Web studio: the appliance image (`hb-appliance`) | 5 · `Appliance.dc.html` | The appliance target: raw, VHDX and QCOW2 formats, device name, sign-in page port and disk size; what is inside (minimal Alpine, Docker with Compose, the site, Tailscale with its own state, the sign-in page, a data partition); build stages with times; a test boot inside Docker that checks the site and the sign-in page; the files with SHA-256 sums and how to boot each. | accent, motion, theme, state (options, building, ready, failed) |
| Web studio: deploy to AWS (`hb-aws`) | 6 · `Aws.dc.html` | One guided wizard for both AWS targets: sign-in through the AWS command line's browser page with profiles and a waiting state, a real identity check showing account, identity and region, every billed resource and internal or internet-facing with the required tick, deploy stages, the link once it answers, and the list of only the resources it created with update and remove. | accent, motion, theme, step (signin, waiting, identity, cost, deploying, live, manage), target (fargate, image) |

Each board has a sticky note beside it on the canvas and a page title above it.

## Interactions on the boards

- Studio: the Elements, Layers and Pages tabs switch; Layers rows select an element; inspector tabs switch; the
  breakpoint buttons switch.
- Deploy: clicking a target switches the plan, the link and the history.

## Build notes

1. **Studio shell.** Top bar (project, saved version, undo and redo, breakpoints, zoom, Preview, Deploy), a left panel
   with Elements, Layers and Pages tabs, the canvas, the inspector and a status bar. Panels resize and dock; at 720 px
   they become tabs along the bottom, at 390 px sheets that slide up.
2. **Elements.** Every palette tile places a real working element. Categories: Layout, Basic, Navigation, Content,
   Forms, Data and embeds, Saved components. The palette search carries the app's regex builder.
3. **Drag and drop.** The dragged tile stays dashed in the palette; the page shows an insertion line with a label naming
   the parent and position, snapping guides and spacing. Esc cancels. The layers tree marks the drop target and moves
   in step with the canvas.
4. **Inspector.** Nine sections; every value has a reset; values set only for a breakpoint carry a dot and the
   Responsive section can reset a breakpoint to desktop. Colours use the app's colour picker. Nothing selected shows the
   page and an empty state, not stale fields.
5. **Deploy.** The plan lists every step before anything is created. For AWS: the billed resources, internal or
   internet-facing chosen explicitly (internal by default), and the tick are required. The link is shown only after a
   real request answers. A failed health check keeps the previous version live and names the cause.
   A hosting machine over SSH is added first (board 4): the system SSH client signs in with the user's key or agent in
   batch mode, so it never prompts and nothing secret is stored; the host key is approved by fingerprint on first
   contact and kept in the app's own known-hosts file; a changed key stops the check and every deploy until the old key
   is forgotten on purpose; the machine is offered for deploys only after all five checks pass.
   The appliance image (board 5) holds a minimal Alpine system with Docker and Compose that starts three containers at
   boot: the site, Tailscale with its state in its own volume and public sharing off, and the private network sign-in
   page on its own port. No password, key or token goes into the image. Each image is booted in QEMU inside Docker and
   handed over only after the site and the sign-in page answer; a failed boot keeps the boot and container logs.
6. **Data and project.** Collections, forms and data sources; theme tokens that elements reference; the generated
   project is readable source with its own Dockerfile and Compose file, exportable at any time.

## Motion

| Motion | Timing | Reduced motion end state |
| --- | --- | --- |
| Drag lift (ghost tile) | 2.4 s float | tile shown in place, no float |
| Insertion line | 1 s pulse | solid line |
| Selection tag | 300 ms pop | tag shown in place |
| Inspector section | 320 ms slide | section shown in place |
| Tab indicator | 300 ms grow | indicator in place |
| Deploy stage tick | 350 ms pop | tick shown |
| Running stage | 1 s spinner ring | ring shown still |
| Live dot | 2.4 s breathe | still dot, the word "Live" stays |

The motion Tweak and the system reduced motion setting both stop every animation and transition.

## Frames

Renders of the boards in the design tool's viewer at 1440 px, in `frames/`:

| Frame | Board and state |
| --- | --- |
| `studio-selected-dark.png` | Studio, an element selected, Layers tab, Content section |
| `studio-dragging-dark.png` | Studio, dragging a Card into the grid, Elements tab |
| `deploy-live-dark.png` | Deploy, AWS container service, live |
| `preview-dark.png`, `preview-narrow-dark.png` | Data, theme, preview and code; narrow windows and motion |
| `host-approve-dark.png`, `host-changed-dark.png` | Your own server over SSH: first contact approval, and a changed host key |
| `appliance-ready-dark.png` | The appliance image, built and boot-tested |
| `aws-cost-dark.png`, `aws-manage-dark.png` | Deploy to AWS: cost and reach, and what it created |

## Not decided yet

- The product name in the app (the boards say "Web studio").
- Whether the studio opens as its own window or as a Control centre page.
- Which saved components ship built in.

## Review

See `REHEARSAL.md`.

## The project site

| Board | What it shows | Tweaks |
| --- | --- | --- |
| 7 · `SiteStudio.dc.html` | The same builder on the project site, running in the browser: palette, canvas at three widths with the selection and insertion line, layers, the inspector with every section; the deploy panel, where downloading the generated project works on the page and Docker, SSH, the appliance image and AWS open in the app and say so; and the one project file swapped with the app both ways. | accent, motion, theme, state (editing, phone, deploy, swap) |

## The bigger library and the right-click editor

| Board | What it shows | Tweaks |
| --- | --- | --- |
| 8 · `Library2.dc.html` | Over ninety elements in ten groups, with ready sections and smart features (pattern search with the builder, language, theme and motion switches, the command palette, a guided tour, toasts and the dim sum surprise); the right-click menu with a filter and submenus (wrap, convert, align, spacing, select); saved blocks, find and replace, and page templates. | accent, motion, theme |
