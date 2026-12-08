# quicktype Studio

A card on the Tools page opens quicktype Studio, the reference type generator and JSON editor from [Ding-Ding-Projects/quicktype](https://github.com/Ding-Ding-Projects/quicktype), in a window of its own. It is the same studio, not a copy of its look: the app carries its browser edition, built from a pinned commit.

## Using it

- Open it from **Tools → quicktype Studio**, the Home quick action **Open quicktype Studio**, or the command palette (`Ctrl+Shift+F`, then type *quicktype*).
- Paste or type JSON, JSON Schema or GraphQL on the left and pick one of 27 output languages. The typed models and serializers update as you type; copy or save them from the studio.
- The JSON editor shows the same document as a tree, as code, side by side or as a table. Drop a `.json` file on it to open the file.
- TypeScript as an *input* needs the TypeScript compiler, which a web page cannot run, so the studio explains that and turns that one source kind off. TypeScript as an *output* works like every other language.

## Offline by design

The studio's files are written once per build to `%LOCALAPPDATA%\MonitoringTools\quicktype-studio\<build>` (only when the folder is complete is it used) and served to the window from a private address, `studio.monitoring-tools.invalid`, that exists only inside the app. Every request for anything else is refused before it leaves the computer, so what you paste is never sent anywhere. The window has its own WebView2 profile, with developer tools, scripting bridges and messages to the app switched off. A web link the studio offers, such as its release notes, opens in your browser instead.

The studio runs in Microsoft's WebView2 runtime, which comes with Windows 11 and current Windows 10. When it is missing, the window says so and links to Microsoft's download instead of showing a blank page.

## In a browser

The project site has a [quicktype Studio page](https://ding-ding-projects.github.io/Monitoring-tools/quicktype/index.html) with the same build, running in your browser with nothing uploaded.

## How it is built

The build workflow checks out the reference repository at a pinned commit, builds the generator packages and the studio's browser edition, and checks that the page is the browser edition and loads nothing from the web. The Windows build embeds it, and the site serves it. Moving the pin is the only way the studio changes, and the result is cached by that commit. Local builds without that step leave the studio out; the card and the window then say so.

## Checks

The web studio lane of the self-test (`MT_ONLY=webstudio`) checks that the build carries the browser edition and its version stamp, that it is written completely to a folder of its own with no half-written copy left, that only the studio's own files and its data and blob addresses are allowed (other hosts, look-alike hosts, plain HTTP, files and sockets are refused), and that the window really loads the studio from inside the app with no request to anywhere else.

Design: `design/quicktype/`. One difference from the board: its **Open a JSON file…** button is left out, because dropping the file on the studio does the same without giving the page a way to read files.
