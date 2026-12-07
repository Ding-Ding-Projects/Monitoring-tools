# Clean-up reminder

Monitoring Tools asks **"Did you clean the mess yet?"** (Cantonese: 「執咗啲嘢未？」) at most once every three hours, and
always says why, in full:

> Your brother's expectations are sky high. Even an atom growing wrong will start a war!
>
> 你兄弟要求高到上天，連一粒原子生錯咗都會開戰！

## What you see

A small notification in the usual toast corner, with a grain of rice that turns and a broom that sweeps (both stand
still with Reduce motion or Low stimulation). It never opens a dialog, never dims the screen and never takes the
keyboard: toasts open without activating, so whatever you are typing keeps the focus. It leaves by itself after
20 seconds.

| Button | What it does |
| --- | --- |
| Cleaned | Closes it. The next one comes no sooner than one interval from now. |
| Remind me in 3 hours | Closes it until the next interval (the label follows the interval you chose). |
| Turn off | Turns the reminder off. Turn it back on from Settings, Modes. |

Nothing you press is recorded about anyone and nothing is sent anywhere.

## When it comes

- The first one comes one interval after you first use the app with the reminder on.
- The time of the last one is saved with your settings, so a restart or a second window never brings one early.
- After sleep or a long absence there is at most one, never a pile.
- Quiet hours and do-not-disturb skip it (it is not saved up for later).
- It waits while a health warning, a game (with game mode), a presentation or a full-screen app is showing.

## Settings (Settings, Modes, Clean-up reminder)

| Control | Default | Notes |
| --- | --- | --- |
| Clean-up reminder | On | |
| How often | 3 hours | 3, 4, 6 or 12 hours. Three is the shortest; a saved value under three is treated as three. |
| Show a reminder now | | Shows one straight away to try it. |
| Reset | | Back to on, every 3 hours, counting from now. |

## Verification

`MonitoringTools.exe --selftest <folder>` (or `MT_ONLY=cleandrop`) checks, inside the built app with a test clock:
exactly one reminder in three hours across a restart, two windows and a 30 hour sleep; quiet hours skip it without
saving it up; a busy screen makes it wait; the switch and a longer interval survive a restart and an interval under
three hours is refused; and the real toast never activates, never takes keyboard focus from a focused text box, opens
no dialog, and shows the whole reason in English, Cantonese and bilingual mode.

Not tested: a real three hour wait on the wall clock (the test clock stands in for it), and real Windows quiet hours
(the check overrides the quiet-time answer).
