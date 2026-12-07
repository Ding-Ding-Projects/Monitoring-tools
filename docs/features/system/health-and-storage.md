# Health warnings and the storage manager

Monitoring Tools watches the processor, memory, temperature and every drive in the background. When one of them
stays in trouble it opens a warning dialog. The **Storage and health** page in the Control centre shows the live
readings, sets the limits, lists every drive and clears what can safely be cleared.

## The four warnings

| Warning | Opens when | Default |
| --- | --- | --- |
| Processor too hot | The hottest temperature sensor Windows publishes stays at or above the limit for 30 seconds | 90 °C |
| Processor overloaded | Processor load stays above the limit for the chosen time | 90%, 1 minute |
| Memory overloaded | Memory in use stays above the limit for the chosen time | 90%, 1 minute |
| Low disk space | A drive has less free space than **both** the share and the size limit | under 10% and under 20 GB |

Each warning is a dialog that stays on top of other windows but never takes the keyboard, so typing carries on. It
shows the reading live, the limit and how long it has been over it, short advice, and for processor and memory the
six programs using the most. Its buttons:

- **Open the manager** (or **Clean up C:** for low disk space), Ctrl+Enter: opens the Storage and health page, on
  that drive for low disk space.
- **Snooze 1 hour**: quiet for an hour even if the reading stays high.
- **Dismiss**, Esc: quiet until the reading falls 5 points under the limit, then it can warn again. This stops a
  reading that hovers at the limit from opening the dialog over and over.
- **Task Manager** (processor and memory warnings).

Game mode holds warnings back while a game runs and shows them when it ends, like the offline dialog. Every warning
is recorded in the notification centre under **Health warning**.

## How the readings are taken

Everything comes from Windows itself, with no extra package and no administrator rights:

- Processor load from the system idle, kernel and user times (`GetSystemTimes`), every five seconds.
- Memory from `GlobalMemoryStatusEx`.
- Temperature from the ACPI thermal zones in the Windows performance counters (`Thermal Zone Information`). Many
  desktops publish no thermal zone, or one fixed value. When none is published the page says
  **Not reported by this computer** and the hot warning cannot open; it never guesses a number.
- The busiest programs from the process list, sampled twice a moment apart for their processor share.
- Drives from `DriveInfo`, every minute: fixed and removable drives that are ready.

## The Storage and health page

- **Live readings**: three gauges with their limits and a line of the last six minutes. Three columns when there is
  room, two or one in a narrower window, so nothing is hidden.
- **Warnings**: a master switch, a switch and limit chips for each warning, how long a reading must stay high, and
  **Preview** buttons that open each dialog with sample readings. Snoozed warnings are listed with **Clear snoozes**.
- **Drives**: every drive with its label, format, a **Windows drive** badge, a **Low on space** badge, a usage bar and
  the free space. Choose a drive to work on it. Right-click to open it in File Explorer or to stop the low space
  warning for that drive.
- **Clean up**: the leftovers on the chosen drive that are safe to remove. **Scan** measures each one without
  removing anything; **Clean selected** removes the ticked ones after the two-key confirmation. Windows Update
  downloads and the Recycle Bin start unticked.

  | Item | Where | Notes |
  | --- | --- | --- |
  | Your temporary files | `%TEMP%` | Files changed in the last day are kept |
  | Windows temporary files | `%WINDIR%\Temp` | Some files need administrator rights and are skipped without them |
  | Crash dumps | `%LOCALAPPDATA%\CrashDumps`, `%WINDIR%\Minidump` | |
  | Windows error reports | `WER\ReportArchive` and `WER\ReportQueue` | Both the per-user and shared folders |
  | Thumbnail cache | `Explorer\thumbcache_*.db`, `iconcache_*.db` | Files Explorer has open are skipped |
  | Windows Update downloads | `%WINDIR%\SoftwareDistribution\Download` | Needs administrator rights; files from the last day are kept |
  | Recycle Bin | That drive's Recycle Bin | Emptied by Windows itself |

- **Largest folders**: measures each folder at the top of the drive in the background, with a Cancel button, and
  lists the fifteen largest with a size bar and an **Open in File Explorer** button. It changes nothing.
- **More from Windows**: Storage settings, Disk Cleanup and Task Manager.

## Safety

- Clean-up removes files permanently; nothing goes to the Recycle Bin. That is why it asks first in the two-key
  confirmation window, which names every item and the size it will remove.
- Only the listed folders are touched. A file in use, read-only beyond reach, or not allowed is skipped and counted,
  never forced. Links and junctions inside a folder are not followed.
- The folders themselves are kept; only empty sub-folders left behind are removed.
- No reading, process name or path leaves the computer.

## Failure modes

- No thermal zone: the temperature gauge says so and the hot warning stays off.
- A drive that disappears between readings is left out of the list until it is back.
- Running without administrator rights: the two Windows folders that need it clear what they can and report how many
  files stayed.

## Verification

- `MonitoringTools.exe --selftest DIR` runs six checks for this feature (set `MT_ONLY=health` to run only them): the
  sustain time, the quiet-until-it-drops margin and the snooze, the low drive rule, clean-up targets staying on their
  drive, a real clean-up of a scratch folder that keeps new files and the folder itself, and each warning dialog's
  value, on-top behaviour and Esc.
- `MonitoringTools.exe --screenshots DIR` captures the page and the four dialogs (set `MT_SHOTS_ONLY=health` for only
  these). The dialogs are opened with sample readings, and their captions say so.
- The design boards are in [`design/storage-and-health`](../../../design/storage-and-health/HANDOFF.md).
