# Installer builder in Monitoring Tools: design handoff

Monitoring Tools is a full front end to the Installer Studio engine installed on the same computer. It never bundles
or downloads Installer Studio: when the engine is missing, the window says so and how to fix it. Every project edit,
build, install test and conversion runs through the engine itself, started without its window, so a project made here
opens in Installer Studio unchanged and the reverse.

| Board | What it shows | Tweaks |
| --- | --- | --- |
| 1 · `Engine.dc.html` | The Tools card, and the window's engine page: the engine found (version and path) or missing (choose the program, check again), and the toolchains with their pinned downloads, ready or missing, with live progress while getting one. | accent, motion, theme, state (ready, getting, missing) |
| 2 · `Project.dc.html` | The project list (new from a folder, new from one program, convert an installer, open, recent) and the tabs: Product, Payload, Targets, System changes, Setup pages and Signing. A target whose toolchain is missing stays visible and off with its reason. Custom page layouts open in Installer Studio and the button says so. | accent, motion, theme, tab |
| 3 · `Build.dc.html` | Build all or one target with the compiler's own log, outputs with size, time and SHA-256, the install test per target, a failed build with the compiler's last lines, and a conversion report listing what was read and what was not carried over. | accent, motion, theme, state (done, building, failed, converted) |

## Build notes

- The engine is found under `%LOCALAPPDATA%\InstallerStudioApp` (its Squirrel install), or a program the person chooses.
  It is run with `ELECTRON_RUN_AS_NODE=1` against its own command line and project model; nothing of it is copied into this repository.
- A typed `.pfx` password is never asked for here: signing reads it from an environment variable at build time, as the engine does.
