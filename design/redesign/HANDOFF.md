# Control centre redesign: design handoff

First stage of a full redesign of the Monitoring Tools control centre (WPF, Material 3). Today the window has 21
flat tabs with overlapping names, long mixed pages and a rail that clips. This canvas proposes seven task groups
with 27 short sub-pages, one page template for every page, a new Home, and narrow layouts. The artboards
(`*.dc.html`) are design references, not shipped code; this pass does not change the app.

Read `INVENTORY.md` (every current page and card with a stable id) and `IA.md` (the groups, naming rules, splits and
the coverage table that maps every id exactly once) before building.

Frames in `frames/` are renders of the boards in headless Microsoft Edge at scale 2, with the repository's Roboto
and Roboto Mono copied into `fonts/`. Cantonese text uses Microsoft JhengHei UI. Icons are Material Symbols
(rounded), inlined from `@material-design-icons/svg`. Like the other design folders, the boards load `./support.js`,
which the design tool supplies; it is not stored in the repository.

The hosted design canvas was not published from this session; publishing is pending. These files are the record of
the design: open `canvas.json` in the design tool, or open any `*.dc.html` board directly in a browser.

## Build order

1. **Shell and rail.** Replace the flat tab list with the grouped rail: seven group headers that expand to their
   sub-pages, one open group at a time by default, counts beside each group, and the status, version and updated
   line in the rail footer. Keep the top bar search with Aa, `.*` and Builder, the Ctrl+Shift+F command palette,
   the language button and the theme button. Keep workspace tabs (pinned, New tab, More tabs, Tab options).
   Map the current `_sections` keys to the new destinations so saved tabs and deep links keep working.
2. **Page template.** Add one page host that draws breadcrumb, title, supporting line and optional section tabs,
   then section cards and settings rows, with shared empty and error states. Move `PageRoot` and `CardTitle`
   callers onto it.
3. **Home.** Build the problems strip, status tiles, Recently copied, Quick actions and Latest activity from the
   data the Overview and Activity pages already read.
4. **Group migrations.** Move pages group by group in this order: Settings and help (largest, most mixed), Files
   and media plus Automation (the Tools split), Clipboard, Network and system, Servers and AI. Each move must keep
   every inventory id reachable and searchable.
5. **Narrow layouts.** 720 px icon rail with flyouts, then 360 px bottom bar, drawer and More sheet.

## Information architecture

| Group | Icon | Sub-pages |
| --- | --- | --- |
| Home | `home` | Overview, Activity |
| Clipboard | `content_paste` | History, Toasts and behaviour, Sounds and media |
| Files and media | `folder` | Convert, Draw, Base64, Virtual disks |
| Network and system | `lan` | Internet, DNS, Health, Drives |
| Servers and AI | `dns` | Minecraft, Local AI |
| Automation | `smart_toy` | Shortcuts and scripts, Code and GitHub, Game mode, Schedules |
| Settings and help | `tune` | Appearance, Language and voice, Modes, Safety and locks, Records and exports, Service, Help, About and updates |

## Shell measurements (px)

| Part | Value |
| --- | --- |
| Top bar | height 64, padding 0 8 0 20, gap 16, background surface container low, bottom border outline variant |
| Search field | height 44, radius 22, max width 720, background surface container high |
| Rail | width 272, background surface container low, right border outline variant |
| Group header | height 48, radius 24, padding 0 12 0 16, icon gap 14, label 14/20 medium |
| Sub-page item | height 40, radius 20, indent 30, padding 0 16 0 20, label 14/20; selected uses secondary container with a 3 px accent bar |
| Rail footer | padding 12 20 16, 11.5/17 mono version and updated line, top border outline variant |
| Workspace tab strip | height 48, tab height 40, radius 12 12 0 0, max width 220, 13 medium |
| Group expand | grid rows 0fr to 1fr, 0.3 s, standard easing |

## Page template spec (px)

| Part | Value |
| --- | --- |
| Page padding | 28 top, 40 sides, 32 bottom |
| Breadcrumb | 12/16 medium, primary colour, letter spacing 0.2, chevron separator, gap 4 |
| Title | 28/36 regular, 6 below the breadcrumb |
| Supporting line | 14/20, on surface variant, max width 720, 4 below the title |
| Section tabs | 20 below the supporting line, height 44, padding 0 16, 14 medium, active indicator 3 px primary inset 12 |
| Sibling chips | "Also in <group>" row, chips 32 high, radius 8 |
| Tabs to first card | 24 |
| Card gap | 16 |
| Section card | radius 20, padding 20 24 8, title 18/24 medium, description 13/19 max width 640 |
| Settings row | min height 56, padding 10 0, gap 16, label 14/20 medium, help 12.5/18, divider outline variant at 70% |
| Empty state | icon in a 64 tonal circle, one line title, one line why, one primary action |
| Error state | danger wash banner with icon, the exact error text, Retry and a link to the log |

## Type scale

| Role | Size / line height | Weight |
| --- | --- | --- |
| Page title | 28/36 | 400 |
| Card title | 18/24 | 500 |
| Tile value | 22/28 | 400 |
| Body, labels | 14/20 | 400 or 500 |
| Supporting text | 12.5/18 to 13/19 | 400 |
| Breadcrumb | 12/16 | 500 |
| Mono (paths, version, shortcuts) | 11.5 to 12.5 | Roboto Mono 400 |

## Colour tokens

The accent Tweak sets primary (default mint `#6FDBB4`); light theme derives a darker primary from it.

| Token | Dark | Light |
| --- | --- | --- |
| surface | `#0F1512` | `#F5FBF6` |
| surface container low | `#171D1A` | `#EFF5F0` |
| surface container | `#1B211E` | `#E9EFEA` |
| surface container high | `#262B28` | `#FFFFFF` |
| surface container highest | `#303633` | `#DEE4DF` |
| on surface | `#DEE4DF` | `#171D1A` |
| on surface variant | `#BFC9C2` | `#404943` |
| outline | `#89938C` | `#5F6862` |
| outline variant | `#404943` | `#BFC9C2` |
| secondary container / on | `#354B41` / `#CFE9DB` | `#CFE9DB` / `#09201A` |
| tertiary container / on | `#244C5D` / `#C2E8FD` | `#C2E8FD` / `#001F2A` |
| amber / wash | `#FFB95F` / `#3B2A12` | `#855300` / `#FFDDB8` |
| danger / wash | `#FFB4AB` / `#93000A` | `#BA1A1A` / `#FFDAD6` |
| mint | `#6FDBB4` | `#00694D` |

Map these to the existing `B.*` brushes in `Theme.xaml` rather than adding new ones where a brush already exists.

## Motion

| Motion | Timing | Reduced motion end state |
| --- | --- | --- |
| Page enter | rise 16 px and fade, 0.36 to 0.42 s, decelerate `cubic-bezier(.05,.7,.1,1)` | page shown in place |
| Cards | rise in a 40 ms stagger | all cards shown |
| Group expand | rows 0fr to 1fr, 0.3 s standard `cubic-bezier(.2,0,0,1)` | group open |
| Tab and section indicator | slide in 0.3 s decelerate | indicator in place |
| Tile value and sparkline | line draws over 1.4 s, value pops once | final line and value |
| Live dot | breathe ring every 2.4 s | still dot |
| Flyout, drawer, More sheet | slide and fade 0.3 to 0.34 s | open at rest |

The motion Tweak and the system reduced motion setting both stop every animation and transition.

## Tweaks on every board

| Tweak | Values | Effect |
| --- | --- | --- |
| accent | `#6FDBB4`, `#8AB4FF`, `#FFB870`, `#CFBCFF` | primary colour |
| motion | on, off | off rests every animation on its end state |
| theme | dark, light | colour scheme |
| page (Navigation only) | each old tab | highlights its destinations |
| lang (Narrow only) | en, yue | labels in English or Cantonese |

## Accessibility

- Every group header is a button with expanded state; sub-pages are a list with the current page marked.
- Targets are at least 40 px on desktop and 48 px at 360 px.
- The breadcrumb is a navigation landmark; the page title is the first heading.
- Status uses words as well as colour (problems strip, tiles, version line).
- Cantonese strings on the boards are drafts and need a native review before they ship.

## Files

| File | Purpose |
| --- | --- |
| `INVENTORY.md` | Every current page and card, one line each, with a stable id. |
| `IA.md` | Groups, naming rules, splits and the coverage table. |
| `canvas.json` | Canvas: five pages, five boards, one title note per page, one sticky note per board. |
| `Shell.dc.html` | Board 1, the window shell in dark and light. |
| `Home.dc.html` | Board 2, Home. |
| `PageTemplate.dc.html` | Board 3, the page template on Code and GitHub with spec cards. |
| `Navigation.dc.html` | Board 4, old tabs to new groups and the search demo. |
| `Narrow.dc.html` | Board 5, 720 px and 360 px. |
| `fonts/` | Roboto and Roboto Mono (latin subsets). |
| `frames/` | Rendered frames, listed below. |
| `REHEARSAL.md` | Review findings and fixes. |

## Pages and frames

| Page | Board | Frames |
| --- | --- | --- |
| Shell and rail (`shell`, opens first) | 1 · Window shell, dark and light | `shell-dark.png` (3072x4478), `shell-yue-dark.png` (3072x4478, Cantonese) |
| Home (`home`) | 2 · Home | `home-dark.png` (3072x2460), `home-light.png` (3072x2460) |
| Page template (`template`) | 3 · Page template on Code and GitHub | `template-dark.png` (3072x4680), `template-light.png` (3072x4680) |
| Navigation map (`navigation`) | 4 · Old tabs to new groups, and search | `navigation-dark.png` (3072x3142), `navigation-modes-dark.png` (3072x3142, page Tweak on Modes) |
| Narrow widths (`narrow`) | 5 · 720 px and 360 px | `narrow-dark.png` (3232x2352), `narrow-more-yue-dark.png` (3232x2352, More sheet in Cantonese), `narrow-reduced-dark.png` (3232x2352, reduced motion) |

## Not decided yet

- Final group names, and whether Game mode sits under Automation or Network and system.
- Whether Service belongs under Settings and help.
- Whether Home quick actions are fixed or chosen by the person.
