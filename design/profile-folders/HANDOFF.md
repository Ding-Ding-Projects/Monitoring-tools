# Profile and save folders: design handoff

One board, `Folders.dc.html`, for the Service page card that chooses the profile folder and the save folder. It is
built in the app (`UI/Pages/ServicePage.Folders.cs`, `Core/ProfileFolder.cs`); the board is the reference for its
look and its five stages.

| Stage (Tweak `stage`) | What the card shows |
| --- | --- |
| idle | Current and default folder, "In use: the default folder." |
| chosen | The new folder with Copy my profile there, Start fresh there and Cancel. |
| copying | A progress bar and "Copied and checked N of M files", with Cancel. |
| ready | "A new profile folder is ready…", Use the default folder again and Restart now. |
| refused | The reason the folder cannot be used; nothing changed. |

Tweaks: accent, motion, theme, stage. Paths on the board are examples. Motion: the state line rises in (0.4 s) and the
progress bar shimmers; both stop with the motion Tweak and reduced motion.

Not built: pushing the profile to a private remote, shown nowhere on the board on purpose.
