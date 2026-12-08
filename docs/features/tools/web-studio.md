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
| A hosting machine over SSH | Not available in this version yet; listed with its plan. |
| Appliance image | Not available in this version yet; listed with its plan. |
| AWS container service | Not available in this version yet; listed with its plan and the resources that would be billed (load balancer, Fargate task, registry storage, log group). Internal is the default. |
| AWS appliance image | Not available in this version yet; listed with its plan and what would be billed. |

Every deployment is recorded with its version, time, result and link. The project as it was at each deployment is
saved, so **Roll back** deploys any earlier version exactly as it was without changing the project you are editing.
A failed health check names the reason and leaves the earlier version's record untouched.

## Where projects live

In the app's data folder under `web-studio`, one folder per project: `site.project.json`, `versions/v<n>.json` for each
deployed version, and `build/` for the last deployment's files. "Open the projects folder" in the Projects menu opens it.

## Checked by the self-test

`MT_ONLY=webstudio --selftest` builds the sample and checks the pages, stylesheet, Dockerfile and Compose file; that
hover settings and phone and tablet overrides reach the CSS and clearing them removes them; that unsafe markup is
removed; undo and redo; a save and load round trip; that the preview serves pages on `127.0.0.1` and answers 404
otherwise; that every palette element builds; and that targets that cannot run here say why.

Not checked yet: a real deployment through Docker on the build machine, and drag and drop with a physical mouse.
