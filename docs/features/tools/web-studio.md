# Web studio

Build a web app or site by dragging elements onto a page, set every element's content, layout, style and behaviour,
preview the real pages in your browser and deploy the site to this computer in one click. Open it from Tools, or add
"Open the web studio" to the Quick actions on Home.

## The window

| Part | What it does |
| --- | --- |
| Top bar | Projects (new, the café sample, import, rename, recent), undo and redo, the breakpoint (desktop 1280, tablet 768, phone 390), Preview, Export and Deploy. |
| Elements | 36 kinds in six groups: Layout, Basic, Navigation, Content, Forms, Data and embeds. Drag a tile onto the page or into Layers, or press Enter on it to add it after the selection. The search filters the tiles. |
| Layers | The page as a tree. Click to select, drag to reorder or move into a container, collapse branches. Hidden and locked elements are marked. |
| Pages | Every page with its route. Add or remove pages; select the page itself (Esc) to rename it or change its route. |
| Canvas | The page drawn at the chosen width and scaled to fit. Click an element to select it, drag the selected element to move it. While dragging, the bar above the canvas names where it will land, for example "Drop Card into Grid · position 3". |
| Inspector | Every setting of the selected element, in nine sections (below). With the page selected it shows the page, the site, the theme tokens, the data collections and the deployments. |

## The inspector's nine sections

| Section | Settings |
| --- | --- |
| Content | What the element says and links to: text, heading level, link, picture address and alternative text, list items, table rows, tab and accordion items, form field names and kinds, chart values. |
| Layout | Display, width, max width, height, min height, padding, margin, gap, spread and alignment, text alignment. |
| Style | Fill, text colour, font, text size, weight, line height, border, corner radius, shadow, opacity. Colours accept a hex value, a token such as `var(--brand)` or a gradient. |
| States | Fill and text colour on hover, movement on hover, the focus ring and the transition. Visitors who ask for reduced motion get no transition. |
| Responsive | Values set for tablet or phone only. With Tablet or Phone chosen in the top bar, Layout and Style edits apply at that width only and carry a dot; this section lists them with Reset and "Reset to desktop". |
| Data | "Text from" binds the element to a collection field or a site setting; "Show only when" names a setting. The canvas shows the real value. |
| Actions | What a click does (navigate, open a link, scroll to an anchor, submit a form, show or hide the next element, copy text), its target, and an event name for the site's own log. |
| Access | Accessible name, role, tab order and language, and a contrast check of the text colour against the fill (at least 4.5 : 1 for body text). |
| Advanced | Element id, classes, extra attributes and custom CSS declarations. Event attributes such as `onclick` are removed. |

Every value has Reset. Every change can be undone (Ctrl+Z) and redone (Ctrl+Y); Ctrl+D duplicates the selection, Delete
removes it, Ctrl+S saves.

## Data, pages and the theme

- **Collections** are small tables written as text: the first line names the fields, each further line is a row,
  cells split by `|`. A Card whose "Repeat for each row of" names a collection repeats once per row.
- **Theme tokens** (brand, text, page and line colours, font, corner radius, language) are written as CSS variables
  that elements use as `var(--brand)` and so on.
- **Pages** each have a route; `/` is the home page.

## What is built

The generated site is plain, readable source:

| File | What it is |
| --- | --- |
| `public/index.html` and `public/<route>/index.html` | One page each, with a skip link, landmarks and the elements as real HTML. |
| `public/site.css` | The theme, each element's settings, hover and focus rules, and one media query per breakpoint override. |
| `public/site.js` | Tabs, copy buttons and show or hide; nothing is sent anywhere. |
| `Dockerfile` | `nginx:1.27-alpine` serving `public/`, with a health check on `/health`. |
| `compose.yaml` | The service, its image tag with the project version, and the port. |
| `site.project.json` | The project itself, so the export can be opened again. |

Scripts, event attributes and `javascript:` links typed into rich text, code embeds or attributes never reach the
built site.

## Preview and export

- **Preview** serves the generated pages from memory on `127.0.0.1` at a free port and opens them in your browser.
  Nothing is reachable from other computers. Refresh the browser to see the latest edit.
- **Export** writes the generated site into a folder you choose.

## Deploy

Deploy shows five targets. Each lists exactly what will happen before anything is created.

| Target | State |
| --- | --- |
| This computer | Works when Docker is installed and running. Exports the version, builds the image, starts it with Docker Compose under its own project name, checks `GET /health` up to 10 times within 60 seconds, and shows the link only after it answers. "Stop the running site" removes only the containers the studio started. |
| A hosting machine over SSH | Works with a server of your own that runs Docker with Compose (see below). Exports and packs the version, checks the server, streams the site into its own release folder there, starts it with `docker compose up -d --build` under the project's own name, checks `GET /health` from this computer, and shows the link only after it answers. If the site answers on the server but not from here, the result says a firewall may block the port. |
| Appliance image | Works when Docker is installed and running (see below). Builds a small bootable system that starts the site, Tailscale and the private network sign-in page at boot, writes raw, VHDX and QCOW2 images with SHA-256 sums, boots one in a test machine inside Docker, and hands the files over only after the site and the sign-in page answered. |
| AWS container service | Built; not yet run against a real AWS account (see below). Needs Docker and the AWS command line. A guided wizard signs in through the AWS command line's browser page, confirms the account and region, lists what is billed and asks who can reach it, then pushes the image, runs it on Fargate behind a load balancer and shows the link only after it answers. |
| AWS appliance image | Built; not yet run against a real AWS account. Needs the AWS command line and a boot-tested appliance image. The same wizard uploads the image to temporary storage in your account (named before it is created, private, listed under Manage), imports it as a machine image with a role of the app's own, and launches an instance whose security group opens only the site's port. The link is shown only after it answers. |

Every deployment is recorded with its version, time, result and link. The project as it was at each deployment is
saved, so **Roll back** deploys any earlier version exactly as it was without changing the project you are editing.
A failed health check names the reason and leaves the earlier version's record untouched.

## Hosting machines

**Add a hosting machine** (in Deploy, with the SSH target chosen) asks for a name, the address, the user, the SSH port
and a folder on the server (`~/monitoring-tools-sites` by default). Sign-in uses the system SSH client with your
existing key or SSH agent, or one key file you choose, always in batch mode: nothing prompts and no password is asked
for or stored. Only the address, user, port, folder, key file path and approved host key are saved.

**Check the connection** runs five read-only checks in order and stops at the first that does not pass:

1. Reach the address on the SSH port from this computer.
2. Host key. On first contact the server's key is shown as a SHA-256 fingerprint, grouped for reading, with the
   `ssh-keygen -lf` command to run on the server and compare. Nothing signs in until you approve it. Approved keys are
   kept in the studio's own known-hosts file, never in your `~/.ssh/known_hosts`. If the key later differs from the
   approved one, the check and every deploy stop; **Forget the old key** asks for the two-key confirmation, and the new
   key then has to be approved like a first contact.
3. Sign in as the user with your key.
4. `docker info` and `docker compose version` answer for that user.
5. The folder exists or can be created, and is writable.

A machine is offered for deploys only after all five pass. Each deployed version lands in
`<folder>/<project>/v<n>` on the server and stays there, so **Roll back** on that machine starts an earlier version
again. **Stop the running site** runs `docker compose down` for the project's own name only.

Typed values are limited to characters that need no quoting (host names, IP addresses, user names, and folders of
letters, digits, dots, dashes, underscores and slashes), so nothing typed can become an SSH option or a shell command.

## Appliance image

Choose **Appliance image** in Deploy, then the formats (raw for a USB stick or a disk, VHDX for a Hyper-V Generation 2
virtual machine with Secure Boot off, QCOW2 for Proxmox and QEMU), the device name, the sign-in page's port (never the
site's own) and the disk size (2 to 16 GB).

The build runs in Docker on this computer, with the appliance kit that ships inside the app:

1. Build the site's image, the sign-in page's image and the kit's image, and download the Tailscale image.
2. Save the three images into one file.
3. Assemble a minimal Alpine system with Docker and Compose that loads the images once and starts the site, Tailscale
   and the sign-in page at every boot. One GPT disk boots with GRUB on UEFI and SYSLINUX on BIOS.
4. Write the chosen formats with their SHA-256 sums to `appliance/v<n>/out` in the project's folder.
5. Boot a throwaway copy in QEMU inside Docker and check `GET /health` of the site and of the sign-in page, and that the
   sign-in page serves its page. Without hardware virtualisation inside Docker this takes several minutes. If either
   does not answer in time, the image files are removed and only the boot log is kept: nothing is handed over that did
   not boot and answer.

What goes into the image, and what does not:

- No password, key or token. Root has no password and cannot sign in, and there is no SSH server.
- Tailscale runs `tailscaled` on its own, with its state in its own volume, so the device joins a Tailscale network only
  when someone signs in on the sign-in page, in Tailscale's own browser page. Public sharing (Funnel and Serve) is never
  used. The sign-in page answers only on the local network and the Tailscale network.
- The console shows the device's address with the site's and the sign-in page's links.

The kit is in the repository's `appliance/kit` folder; the `Appliance image` workflow builds a sample image with it and
boots it with UEFI and with BIOS on every change.

## Deploy to AWS

See the [HTTP interfaces guide](appliance-http.md) for checking the generated site's health and the appliance's
sign-in state with the supplied Postman collection.

Choose **AWS container service** in Deploy and press **Start the AWS wizard**. It needs Docker and the AWS command line
(`winget install Amazon.AWSCLI`).

1. **Sign in.** Pick a profile and press **Sign in in the browser**: the AWS command line opens AWS's own page, where
   the password, any code and consent are typed. If AWS shows a code, the wizard shows the same code to compare.
   **Set up a profile** opens `aws configure sso` in a terminal. The sign-in stays in the AWS command line's own cache;
   the app never reads, copies or logs it, and **Sign out** clears it.
2. **Confirm the account.** A real `sts get-caller-identity` call shows the account, the identity and the region, which
   can be changed. Nothing is created before **Yes, use this account**, and the identity is checked again just before
   anything is created.
3. **Cost and reach.** Every billed resource is listed. **Internal only** is the default: the load balancer accepts
   traffic only from the network's own range. **Internet-facing** has to be chosen on purpose. The tick is required.
4. **Deploy.** The image is pushed to an immutable registry repository and run by its digest. The load balancer's
   security group follows the reach; the tasks' security group accepts traffic only from the load balancer. The
   registry password goes from the AWS command line straight to `docker login` and is never shown or logged. The
   wizard waits up to 10 minutes for a healthy target, then shows the link only after `GET /health` answered from this
   computer. An internal load balancer is healthy but not reachable from outside its network; the wizard says so and
   offers **Check the link again** once you are connected through a VPN or Tailscale. **Save the build workflow** writes
   a workflow that rebuilds and updates the service on every commit by assuming a role (`AWS_ROLE_ARN`), with no key
   stored anywhere.
5. **Manage.** Every resource is tagged `monitoring-tools:site` and recorded with the project. **Remove all of these**
   names each one, asks for the two-key confirmation and deletes them in order (service, listener, load balancer,
   target group, security groups, log group, cluster and role if it created them), and keeps the image repository
   unless you tick it. Resources it did not create are never shown, changed or removed.

**AWS appliance image** uses the same wizard. It needs a raw appliance image built and boot-tested first. The image is
uploaded to private temporary storage named `mt-import-<project>-<account>` (shown before it is created), imported as a
snapshot through AWS's image import with the app's own role `mt-vmimport-<project>` (the account's own `vmimport`
role is never changed), registered as a machine image that boots with UEFI or BIOS, and launched as a `t3.small`
instance. Its security group opens only the site's port, to the network's own range unless internet-facing was chosen.
Removing terminates the instance first, then deregisters the image, deletes the snapshot, the security group, the role
and the temporary storage.

Not run yet against a real AWS account: there is none for the build. The self-test runs the whole wizard's logic
against a stand-in AWS command line instead.

## On the project site

The project site carries the same builder at `studio/index.html`, running in the browser. It is not a tour: every
element is placed, nested, restyled per element and per width, bound to data and given an action in the page.

- **The same project file both ways.** Export writes `site.project.json`, the very file this window opens with
  **Import a project file…**, and Import takes the app's file back with every element, setting, page, collection and
  theme value. A project file always opens as a new project in the browser and never replaces one kept there.
- **The same generator.** The site's generator is a JavaScript port of this one. The build runs both on the café
  sample and on a project with every element, setting and encoded character, and fails if one file differs.
- **Canvas.** The generated page itself in a sandboxed frame with no access to the site or its storage. Click to
  select, drag to move, double-click a heading, text, button or link to edit its words, and right-click for the
  element menu. Drops show an insertion line or a drop box.
- **Library, layers, pages, data.** The same 37 elements with a filter and the regex builder; layers with drag to nest,
  `Alt` and the arrow keys to move and indent, `F2` to rename, hide and lock; pages with routes, home page, duplicate
  and order; collections with fields, rows and pasted spreadsheet rows.
- **Inspector.** The same nine sections. Layout and Style edit the width on the canvas and write tablet or phone
  overrides there, each with Reset; Responsive lists them and hides an element per width; Access lists what a screen
  reader user would meet. With nothing selected it edits the page and the site's theme and settings.
- **Undo and keys.** Every change is a named step; `Ctrl+Z`, `Ctrl+Shift+Z`, `Ctrl+D`, `Ctrl+C`, `Ctrl+V`,
  `Delete`, `Esc` and `Ctrl+Enter` (preview) work on the canvas and in the panels, and the site's `Ctrl+Shift+F`
  palette runs the studio's actions.
- **Preview** shows the whole page at each width with links between pages working; forms say what they would send.
- **Download** writes the generated project as a zip (pages, stylesheet, script, Dockerfile, Compose file, README and
  the project file) that runs with `docker compose up -d --build`.
- **Deploy** says what a web page cannot do. Downloading works there; this computer, your own server, the appliance
  image and AWS stay in the app, because Docker, SSH keys and AWS sign-in stay on your computer. Their **Open in
  Monitoring Tools** saves `site.project.json` in Downloads and opens a `monitoring-tools://web-studio/import` link.
  The installed app registers that link for your Windows account only (and removes it on uninstall). The link names
  only what to open, never a file or a setting: the app takes the newest `site.project.json` (or a browser's renamed
  copy such as `site.project (1).json`) saved in Downloads in the last 15 minutes, shows its path and age, and asks
  before importing it as a new project. Any other `monitoring-tools:` link is ignored. Nothing is uploaded from the
  page.
- **Where it keeps projects.** In the browser's own storage, several projects at once, with Projects to open,
  duplicate and delete them. A browser that refuses storage says so on the status line; export the file instead.
- **Take a tour** walks through the library, canvas, widths, layers, inspector, undo, export and deploy, with Back,
  Skip this step, Next and Close; it opens once on the first visit and again from the toolbar or the palette.

Its labels follow the site's English, Cantonese and both modes; longer help text is English only for now. Not there:
pictures uploaded into the project (use a picture address). Not checked yet: the link opened from a real browser with
the app installed (the self-test checks the link's rules, the Downloads search and the registration under a scratch
key).

## Where projects live

In the app's data folder under `web-studio`, one folder per project: `site.project.json`, `versions/v<n>.json` for each
deployed version, and `build/` for the last deployment's files. "Open the projects folder" in the Projects menu opens it.

## Checked by the self-test

`MT_ONLY=webstudio --selftest` builds the sample and checks the pages, stylesheet, Dockerfile and Compose file; that
hover settings and phone and tablet overrides reach the CSS and clearing them removes them; that unsafe markup is
removed; undo and redo; a save and load round trip; that the preview serves pages on `127.0.0.1` and answers 404
otherwise; that every palette element builds; and that targets that cannot run here say why.

For hosting machines it checks, without a server: that fingerprints match OpenSSH's for a published key; that key
lines are read from `ssh-keyscan` and known-hosts forms; that unsafe addresses, users, folders and ports are refused;
that `ssh` gets batch mode, strict host key checking and the studio's own known-hosts file, and a chosen key file is
the only one used; that approving and forgetting a key touch only that machine's line; that the packed site has
forward-slash names tar reads; that the target waits for a ready machine and plans against it; that an unreachable
machine stops at the first check; and that saved machines hold no secret.

For the appliance image it checks, without Docker: that the kit is inside the app; that the Compose file it boots is
filled in, holds no key or token and never starts a Tailscale sign-in by itself; that unsafe or impossible settings are
refused; that the kit is written with Linux line endings; that image sums are read back; and that the target needs
Docker and plans the chosen formats and the test boot.

For AWS it checks, with a stand-in AWS command line and docker: names fit AWS's limits and only plain profile and
region names reach the command line; the task runs the image by digest on Fargate with no environment or secret; an
internal load balancer stays internal; the build workflow assumes a role and stores no key; nothing is created
without a confirmed identity or when the signed-in account changed; a refused call stops the deploy, names the reason,
keeps what was created for removal, and the registry password never reaches the log; removal deletes only what was
recorded, in order, keeping the registry unless asked; the appliance image's temporary storage and import role are
named before they exist and the role reads only that storage; and nothing is created without a boot-tested image,
the storage is private, the account's own `vmimport` role is never touched, and the instance opens only the site's
port inside the network.

For the project site's link it checks that only the exact `monitoring-tools://web-studio/import` link is taken (a
query, a fragment, an encoded character, a path beyond the action or another action is ignored), that only the newest
`site.project.json` from the last 15 minutes in Downloads is found, that a waiting link is taken once and dropped
after two minutes, and that registering points the link at this program and removing takes it away.

On the project site, `scripts/studio-parity.mjs` checks that the browser studio generates the same files as this
window for the two projects the self-test writes.

Not checked yet: a real deployment to AWS, a real deployment through Docker on the build machine or to a real server over SSH, the appliance
build on Windows with Docker Desktop (the same kit is built and boot-tested on Linux by the `Appliance image`
workflow), and drag and drop with a physical mouse.
