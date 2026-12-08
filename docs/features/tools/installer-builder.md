# Installer builder

A card on the Tools page opens the installer builder. It is a full front end to Installer Studio: it uses the Installer Studio installed on the same computer, so every installer it builds is exactly what Installer Studio builds. Monitoring Tools never downloads Installer Studio or carries a copy of it. When Installer Studio is not installed, the window says so and lets you point at a copy kept somewhere else.

## What it builds

From one project, with the real toolchains:

| Target | Output |
| --- | --- |
| Inno Setup | `Name-1.0.0-inno-setup.exe` |
| NSIS | `Name-1.0.0-nsis-setup.exe` |
| WiX MSI | `Name-1.0.0.msi` |
| 7-Zip self-extractor | `Name-1.0.0-portable.exe` |
| Portable zip | `Name-1.0.0-portable.zip` |
| Squirrel.Windows | `Setup.exe`, `RELEASES` and the full `.nupkg` |

## Using it

- **Engine and toolchains.** Shows which Installer Studio was found and each toolchain's state, with its pinned download (host, file and SHA-256). **Get** fetches a missing one, with live progress. Each download is checked against its pinned hash and installed for you only, with no administrator prompt.
- **New project.** Start from an app's folder (the folder becomes the payload and the main program is guessed) or from a single program. You can also open an existing `.isproj.json` project or convert an installer you already have.
- **The project's tabs.** Every edit is saved a moment later through Installer Studio's own project model, so the same project opens in Installer Studio unchanged, and the reverse. Anything the engine refuses is listed at the top until it is fixed.
  - **Product:** name, version, publisher, main program, install folder, per-user or all-users, icon, license and output name.
  - **Payload:** drop files and folders, or add them with the buttons. The list shows every file that will be installed, with the main program marked.
  - **Targets:** turn each format on or off. A format whose toolchain is missing stays visible and off, with the reason.
  - **System changes:** shortcuts, PATH, environment variables, registry values, file types, Windows services, custom actions, prerequisites and launch conditions.
  - **Setup pages:** which wizard pages show, the setup languages, the look, and the wizard pictures.
  - **Signing:** unsigned by default.
- **Unsigned or signed.** Unsigned is a full choice and the default. Every target builds, installs and passes the install test without a certificate, and each output says *unsigned*. To sign, pick a certificate from your store or a `.pfx` file. The `.pfx` password is read from an environment variable at build time and is never saved or shown.
- **Build.** Build every switched-on target, or one of them. The compiler's own log streams live, and each output shows its size, build time, SHA-256 and whether it is signed. A target that fails shows the compiler's last lines.
- **Install test.** Really installs each installer for you only and checks files, PATH, registry and the Apps list. It then uninstalls, checks again, and puts your PATH back exactly as it was.
- **Convert.** Turns an MSI, NSIS, Inno Setup, Squirrel, 7-Zip or zip installer into a project without running it. Every extracted file is checked by SHA-256 against the installer, and the report names everything that could not be carried over. Inno Setup 7 installers can only be read by installing them: the window asks first, then installs silently for you only into a throwaway folder and removes it again.

The settings page and custom page layouts are kept and built here. Placing their controls is done in Installer Studio, and the Setup pages tab says so. Adding files through a virtual disk opened in File Explorer is also done in Installer Studio, because Windows asks for each attach.

## How it works

Installer Studio is found under `%LOCALAPPDATA%\InstallerStudioApp` (its own installer), or wherever you pointed. The app starts its engine without its window, with Electron's `ELECTRON_RUN_AS_NODE`. A small bridge script of the app's own, `installer-bridge.js`, loads the engine's modules and prints one JSON line per event. Nothing of Installer Studio is copied into Monitoring Tools.

## Checks

The `webstudio` self-test lane runs eight checks against a stand-in engine: small modules with Installer Studio's module names and shapes, run by node through the real bridge. They check that the bridge ships inside the app, and that Installer Studio is found behind its own install while anything else is refused. They check that a new project is the engine's, and that saving keeps fields this app does not edit and returns the engine's errors. In a real window, only targets with a ready toolchain build, a failed target keeps the compiler's words, and an output is marked unsigned. A conversion lists what it could not carry over and asks before installing to capture. The install test reports each target, and without the engine the window says so and offers no project actions. The real engine itself is proven on a computer that has Installer Studio installed.

Design: `design/installer-builder/`.
