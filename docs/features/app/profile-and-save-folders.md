# Profile and save folders

Settings, Service holds a **Profile and save folders** card. The profile folder is where the app keeps everything it
owns: settings, history, scripts, drawings, web studio projects and the rest. The save folder is where it saves the
pictures, sound and text you keep from the clipboard.

## Choosing the profile folder

1. Press **Choose a profile folder…** and pick a folder with the Windows folder picker. There is no typed path.
2. The choice is checked before anything happens. It is refused, with the reason and nothing changed, when it is the
   current folder, inside it, around it, the top of a drive, a Windows or program folder, a folder of other files, a
   folder that cannot be written to, or a drive without room for the profile.
3. Choose **Copy my profile there** or **Start fresh there** (which asks first). A folder that already holds a
   Monitoring Tools profile offers **Use the profile already there** instead.
4. A copy checks every file by size and SHA-256. Only when every file matches is the next start pointed at the new
   folder. The card then says the new folder is ready and offers **Restart now**.
5. The old folder is never changed or removed. Remove it yourself once you are happy with the new one.

**Use the default folder again** points the next start back at the default folder
(`%LOCALAPPDATA%\MonitoringTools`); files in the chosen folder stay where they are.

The choice is kept in a small file beside the default folder, `%LOCALAPPDATA%\MonitoringTools.location`, so it is read
before the profile itself.

## The profile folder is kept in Git

The profile folder is a Git repository, using the Git bundled with the app:

- A `.gitignore` keeps out logs, caches, locks, downloads and runtimes, Minecraft servers, the clipboard and public IP
  history repositories (which are Git repositories of their own) and web studio build output.
- Changes are saved as a version about 20 seconds after settings change, on a background thread that never blocks the
  app. **Save a version now** saves one at once.
- Nothing is pushed anywhere. Pushing the profile to a remote is not built yet.

## Choosing the save folder

**Choose a save folder…** picks the folder for saved clipboard media; **Use the default save folder** goes back to
the default; **Open the save folder** opens it. The Clipboard page's Media folder card edits the same setting.

## Checked by the self-test

`MT_ONLY=webstudio --selftest` also runs the folder checks in scratch folders with their own pointer file: refused
choices change nothing; a copy arrives intact, points the next start at the new folder, writes the ignore file and leaves
the old folder untouched; a refused switch keeps the pointer; using the default again removes it.

Not built or checked yet: pushing the profile to a private remote through the `gh` device flow, the local GitLab
recommendation when secrets are present, and a real move followed by a restart on a real computer.
