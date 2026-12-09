# The project site

The project site explains Monitoring Tools and links the real download. It is not the app: nothing on it runs on
your computer, and every demonstration on it is labelled as one. It is built by `scripts/build-site.mjs` and
published to GitHub Pages on every push to `main`.

## What it carries

- **Home.** The installer button for the release the site documents, the counts of areas and articles, the line
  count from that release, every feature area, the tasks you can start from and a labelled quick-command
  demonstration.
- **Docs.** Every article in full, grouped by area, with suggested next reading at the end of each one.
- **Wiki.** The full prepared wiki is available inside the site and the portable documentation app. The wiki home
  links to the quick-packing and Compose guides, and those guides work offline, including their screenshots.
- **PDF guide.** Download `MonitoringTools-Guide.pdf` from Documentation or the release. It uses the same articles
  and wiki as the site, uses phone-size pages, and has a linked table of contents and return links.
- **How it works.** An interactive diagram of what happens when you copy a file path with `:mp4`: it plays by
  itself, pauses, replays, lets you pick any step and shows what changes when you hover the toast or ignore it.
- **Gallery.** Every capture of the real app made by the release build, with filters.
- **Status.** What is done, partial or missing.
- **Settings.** Language, humour, colour, text size, motion, the tab strip, presets, toy locks, a toy authenticator
  and the notification centre.

## Moving around

- **Take a tour.** Open the page's tour from its footer, Documentation, Settings, or the command palette. Each step
  highlights a real control and explains how to use it. Back and Next move through the tour, Skip advances, and
  Escape closes it. Settings lists the saved progress so you can resume a tour later in the same browser.
- **Search.** The search bar on every page searches every article, section, setting and capture. `.*` switches to
  regular expressions and **Builder** opens the regex builder anchored to it, with tokens, flags, a test sample and
  a piece-by-piece explanation. Patterns run in your browser's JavaScript engine with a time limit; the app's own
  builder uses the .NET engine.
- **Command palette.** `Ctrl+Shift+F` opens a palette of pages, sections, settings, actions and the elements on
  the current page. Choosing an element scrolls to it, opens anything folded around it and rings it.
- **Tabs.** Each page you open becomes a tab in the strip under the bar. Tabs group by area and groups fold.
  Drag a tab to reorder it, middle-click or press × to close it, and pin it from its menu. **Tabs** finds a tab
  four ways: open tabs, recently closed, groups and every page. The strip can sit on top or on the left.
- **Right-click menus.** Right-click anything for a menu with its own filter. Every item shows a shortcut that
  works on its own: `Ctrl+Shift+F` palette, `/` search, `Alt+L` copy a link to here, `Alt+E` edit appearance,
  `Alt+K` lock this element, `Alt+P` pin the tab, `Alt+W` close the tab, `Alt+T` light or dark, `Alt+M` reduce
  motion, `Alt+R` regex mode and `Alt+B` the builder. Shift and right-click gives the browser's own menu; the
  Menu key and `Shift+F10` open the site's menu at the focused element.
- **Live settings in the menu.** The top of the menu changes the theme, text size and language and switches reduce
  motion at once, and the menu stays open. Left and Right step a choice.
- **The menu's own regex builder.** `.*` beside the menu's filter switches it to a regular expression (also `Alt+R`
  while typing), and **Builder** opens tokens, whether the pattern is valid and a piece-by-piece explanation. A
  pattern that is not valid filters nothing and says why. Each filter remembers its mode.
- **Folding filters.** The status filters on the delivery status page, and the task and picture filters, fold away
  under their own header. Each remembers whether it is open, and a closed one says which filter is on.
- **Panels.** On an article, drag the edge of the contents panel to resize it, or focus it and use the arrow keys.
  Double-click the edge to put it back. The width is kept. The search's regex builder and the site's dialogs have a
  corner grip: drag it, or press `Alt+Shift` with the arrow keys inside them; `Alt+Shift+Home` or a double-click on
  the grip puts them back. Their size is kept.

## Make it yours

- **Language.** English, Cantonese or both. The site's own labels change; articles stay in English.
- **Humour.** English and Cantonese each have their own slider from 0 to 5, shown in a sample line.
- **Colour.** Dark, light or your system's choice, five seed colours or any colour, with a translator that shows its
  hex, RGB and HSL values and whether it can be read on the current background.
- **Edit one element.** Right-click it and choose **Edit appearance…** for its text colour, background, size and
  corner radius. Reset one element from the same editor, or all of them in Settings.
- **Presets.** Three built in, save your own, export them to a file and import them again.

## Locks, codes and the dim sum

- **Toy locks.** Right-click an element and choose **Lock this element…**. Locked elements are covered until the
  code is entered. Forgot it? The unlock ladder has the app's rungs: dim sum, ten easy sums, whack-a-mole, then the
  clock, which rests the ladder for 10 minutes.
- **Toy authenticator.** Add a Base32 secret and see six-digit codes that change every 30 seconds.
- **Dim sum surprise.** A dish from the release code-name list turns up on one home page visit in ten, drawn fresh
  each time. Settings shows its switch, which slides off and springs back on with a different line each time,
  because it cannot be turned off (at once, with no slide, under reduce motion). An "off" kept by an older version
  of the site is dropped.

## Base64 in the browser

The **Base64** page (in the footer and the palette) turns a file into its Base64 text and back, like the app's
[Base64 beside the file](../tools/base64-beside-the-file.md). A web page cannot write next to your file, so every
result is a download you save where you like. Each result counts only when a SHA-256 round trip matches; decoding
accepts the standard and URL-safe alphabets, line breaks, missing padding and a `data:` prefix, and stops at the
exact byte that is not Base64. Files up to 64 MB each, because the browser holds the whole file in memory.

## Web studio in the browser

The **Web studio** page (in the footer and the palette) is the app's [web studio](../tools/web-studio.md) running in
the page: the element library, a canvas at desktop, tablet and phone widths, layers, pages, data collections and the
inspector with all nine sections. It reads and writes the same `site.project.json` as the app and generates the same
site with the same generator, which the build checks byte for byte. Projects are kept in this browser; downloading the
generated site works here, and Docker, SSH, the appliance image and AWS hand the project file to the app.

## Articles

Articles are rendered at build time from the same Markdown as the app's Help page. `:shortcode:` emoji show as
emoji with the app's list, relative links go to the right article or to the source on GitHub, and an article with
nothing under its title says so instead of showing a blank page.

These are toys. The site has no account and no server, so a lock protects nothing and a secret is kept unencrypted.
Do not put a real account's secret in the authenticator.

## Where your settings live

Everything you change is kept in this browser's local storage under keys starting `mt-site-`. Nothing is sent
anywhere. Settings lists what is kept and its size. To start over press **Reset all** in Settings, or clear the
site's data in your browser. A private window starts empty and forgets when it closes.

## Motion

Pages rise into view, the hero's heartbeat line draws itself, toasts slide in, cards lift and buttons change shape
when pressed. **Reduce motion** in Settings, or your system's reduce-motion setting, stops every animation and shows
each element in its final state.

## What a static site cannot do

These shared app requirements have no site equivalent, and are left out on purpose:

- **Operating-system credential vault, Windows Hello and FIDO2 keys.** The site uses local storage and says so.
- **QR pairing.** Pairing needs a second device talking to the app; the site has no app to pair with.
- **Encrypted storage of codes.** There is no account or key to encrypt with, so the authenticator is a labelled toy.
- **Running anything on your computer.** Downloads link to the release; nothing is executed.

## How it is checked

The build fails when a font is missing or altered, when an article, category or anchor is missing, when a page
loads a remote asset or lacks its social tags, and when a shared feature from its hand-written list is missing
from the pages that must carry it. The dim sum switch, the menu's live settings and builder, Base64, the folding
filters and the resizable builder were also driven in a headless browser before release: the switch springs back
and keeps nothing, an old "off" is dropped, live settings change the page and keep the menu open, a regex filter
keeps only matching actions and an invalid one filters nothing, a file and its Base64 text make the same bytes both
ways, a stray character and text after the padding are refused at their byte, a fold remembers being closed, and
the builder's size is kept and put back. That run is not part of the build.

The web studio's generator is checked in the build: the app's self-test writes two projects and the files it
generates for them, and the site's generator must write exactly the same files. The studio itself was driven in a
headless browser before release (select, restyle, undo and redo, add, drop, move, inline edit, the right-click menu,
layer keys, a phone override, preview with links between pages, the zip and the project file, an HTML import, both
themes and all three language modes, and the narrow layout). Drops were sent as synthetic drag events, because the
headless browser does not drag into a frame; a drag with a physical mouse is not checked. That run is not part of the
build either.

## Related

- [Command palette](command-palette.md)
- [Element menu](element-menu.md)
- [Regex builder](../search/regex-builder.md)
