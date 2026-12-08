# Command on PATH

Installing Monitoring Tools puts its command, `monitoring-tools`, on the user PATH, so it runs from any new terminal
with no extra step and no administrator rights.

## What it does

- Writes a small launcher, `monitoring-tools.cmd`, into one stable folder next to the installed program
  (`%LOCALAPPDATA%\Programs\MonitoringTools\bin`) and adds only that folder to the user PATH.
- With no arguments the launcher opens the app and returns at once. With arguments (for example
  `monitoring-tools --regex "error|warn" app.log`) it waits and gives back the program's exit code.
- Updates rewrite the launcher and keep the same single PATH entry. Every start checks again, so a failed first try is
  repaired later.
- Uninstall removes only this entry and only a launcher this app wrote.
- A copy that runs in place (a development build) changes no PATH, because nothing is installed.

The Service page has a **Command line** card that says whether the command is on PATH, why not when it is not, and a
**Put it on PATH** button.

## How the PATH is edited

- The user PATH is read from `HKCU\Environment` without expanding variables, and written back with its own type
  (`REG_EXPAND_SZ` or `REG_SZ`). `setx` is never used, so a long PATH is never cut.
- Entries are never reordered, expanded or dropped. The folder is added once; an existing entry is recognised even
  written with a variable or a trailing backslash.
- A missing PATH is created. A PATH of an unexpected type is left alone and the reason is recorded.
- Running programs are told the environment changed (`WM_SETTINGCHANGE`), so new terminals see it.

## Failure modes

- A file this app did not write already sits where the launcher goes: it is kept, the PATH is not touched, and the
  card says why.
- Another program already has a `monitoring-tools` command elsewhere on PATH: both keep working, and the note says
  whichever folder comes first wins.
- Any error is logged and shown on the card; the install itself always finishes.

## Verification

- Self-test `MonitoringTools.exe --selftest DIR` with `MT_ONLY=pathcmd`: six checks against a scratch registry key
  and scratch folders, never the real PATH. They cover a long PATH kept exactly with variables and type, no duplicate
  after a second install, a plain-text PATH keeping its type, a missing PATH created, an unexpected type left untouched,
  exact restoration on uninstall, a launcher somebody else wrote kept, and arguments and the exit code passed through a
  folder with spaces and non-English letters. Disabling the duplicate check turned the first check red; restoring it
  turned it green.
- Captures: `service-command-line.png` in `docs/evidence/2026-12-08-install-stage-and-path/`. Design boards: `design/command-on-path/`.
- Not tested yet: a real built installer on a host, with a new terminal running the command after install and after an
  update, and the entry gone after uninstall.
