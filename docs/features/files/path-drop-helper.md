# Path drop helper

Every box where you type a folder or file path has a drop zone right beside it. Drop one folder (or one file of the
right kind) on it and the box fills in. The box stays typeable and keeps its Browse button, which remains the keyboard
and screen reader route.

## States

| State | Looks like | Says |
| --- | --- | --- |
| Idle | Dashed outline | "Drop a folder", "Drop a file" or "Drop a .json file" |
| Dragging over | Lifts slightly, accent outline | "Release to set the path" |
| Accepted | Accent outline and check mark | "Set to D:\Projects\site" (announced politely) |
| Refused | Error colour, small shake | The exact reason, and "The box keeps its old value." |

Every state is written in words, never colour alone. The lift and shake follow Reduce motion. Accepted and refused
messages settle back to idle after six seconds.

A drop is refused when it holds more than one item, when the path does not exist, when a folder box gets a file or a
file box gets a folder, and when a file box with an expected extension gets another kind of file.

The personal wording file can be dropped anywhere on a window; it steps aside while the pointer is over a drop helper,
so a `.json` dropped on the Settings file helper fills that box instead of being read as a wording file.

## Where it is

| Box | Takes |
| --- | --- |
| Tools: Folder to publish | A folder (also fills the repository name when that is empty) |
| Tools: Custom editor program | An .exe, .cmd or .bat file |
| Modes: Settings file path | A .json file |
| World generator: Output location | A folder |
| Regex builder, Search files: Folder to search | A folder |
| Archive window: Save in | A folder |
| Virtual disk window: Save in | A folder |
| Virtual disk window: Empty NTFS folder to mount into | A folder |

Not given a helper: the server manager's "Folder on the host", because it is a path on another computer reached over
SSH, and a local drop cannot name it. Read-only boxes that only show a path need no helper.

## Verification

The self-test (`MT_ONLY=cleandrop`) checks that a folder box refuses a file, two items and a missing path with the box
unchanged and accepts a folder; that a `.json` box refuses a folder and a `.txt` file and accepts a `.json` file; that
the window-wide wording drop steps aside over a helper; that every path box on the Tools and Modes pages and in the
archive and disk windows carries its helper (by a hand-written list and by finding any box beside a Browse button);
and, when run from a checkout, that every text box the source fills from a folder or file dialog has a helper.

Not tested: a drag from File Explorer with a physical mouse. The checks call the helper's drop handling with real paths.
