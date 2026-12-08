# Install takeover

Every installation that finishes or fails takes over the screen, so a result is never missed.

## What it does

- **Success** is a short celebration: a check badge that grows in, a confetti burst and the card rising in. It names
  what was installed, where, the exact command, the exit code and the time taken, and leaves by itself after a few
  seconds. A click outside the card or Esc closes it at once.
- **Failure** is an alarm: a cross badge with a pulsing ring, the card shaking once and a red border. It shows the exact
  command, the exit code and the last lines of real output, with Try again, Open log and Copy summary. It stays until it
  is dismissed with the button or Esc.
- Passwords, tokens, keys and credentials inside a URL are masked as `••••` before a command or output is shown.
- Values are real only: an automatic update shows no exit code, because none is known at that point.
- Reduced motion keeps every fact and drops the growth, confetti, shake and pulse.
- Keyboard focus moves to the first button, and returns to the window that had it when the takeover closes.

## Where it appears

- Installs started from a copied install command (winget or Chocolatey), alongside the existing toast.
- Installing FFmpeg from the Conversion page.
- Automatic updates: the success after an update, and a failure when the new version could not replace the installed
  copy (the previous version keeps running and shows the reason at its next start).

## Settings

**Install results take over the screen** on the Clipboard page, on by default. Off, in low stimulation, or while a game
runs, the ordinary notification is shown instead. Sound cues follow the Sound effects switch.

## Verification

- Self-test `MonitoringTools.exe --selftest DIR` with `MT_ONLY=installstage`: a failure stays for longer than a success
  would and only leaves when dismissed; a success leaves by itself; Esc dismisses; reduced motion keeps every fact; the
  switch and low stimulation fall back; secrets are masked. Making a failure leave by itself turned the first check red
  ("the failure left by itself"); restoring it turned it green.
- Captures: `docs/evidence/2026-12-08-install-stage-and-path/` in the repository.
- Design boards: `design/install-stage/`.
- Not tested yet: a real winget install and a real automatic update showing the takeover on a host.
