# Test machines

A card on the Tools page opens the test machine manager. It manages throwaway Windows 11 virtual machines through the test machine tooling (`dcc`) installed on the same computer. Each machine installs itself unattended from Microsoft's evaluation media and keeps a clean point to come back to. Use them to test an installer on a fresh Windows, build a repository from a clean clone, or host a build runner for a private repository.

Monitoring Tools never downloads the tooling or carries a copy, and never drives VMware Workstation or VirtualBox itself. Every action runs the tooling and shows its answer. When the tooling is not installed, the window says so and lets you point at `dcc.bat`.

## Using it

- **Machines.** Each machine shows its power state, address, network, project, clean point and operating system. **Start** or **Stop**, **Reset** (back to the clean point), **Connect** (Remote Desktop, already signed in to the guest), **Screenshot** (saved under Pictures and shown in the window), **Shared folder**, and **Remove**. Network mode (NAT, bridged or host only) is changed while the machine is off.
- **Remove** deletes the machine, its disks, its clean point and its saved guest password, after the full confirmation. A build runner registered on it is removed from its repository first. The folder shared with this computer is kept.
- **New machine.** Choose the name, project, memory, processors, disk, guest user, network and guest password: the default, a random one, or one you type. Then choose bare (for first-install tests) or set up for you (developer tools, with their official sign-in pages opened at first logon for you to sign in yourself). The tooling checks the media by SHA-256, writes an answer file with no password in it, installs Windows, adds the guest tools and takes the clean point. It takes about half an hour, with nothing to click.
- **Install test.** Resets a machine to its clean point, runs an installer (`.exe` or `.msi`, with its arguments) and saves a receipt and a screenshot of the guest in an evidence folder.
- **Fresh build.** Resets a machine, clones a repository at a commit or branch with no tools preinstalled, runs `build.bat` and `build-installer.bat` with `/s`, and saves the receipts.
- **Build runner.** Registers a self-hosted build runner for one private repository, never a public one. The registration token is pasted once and passed to the tooling on standard input.

## What stays safe

- Nothing here signs in to, restarts or prompts on this computer, and none of your accounts goes inside a machine.
- A guest password or runner token you type goes to the tooling once, on standard input. It is never put on a command line, saved or shown again. The tooling keeps a guest password encrypted for that machine only.
- Machine and repository names are checked before they reach the tooling.

## How it works

The tooling is found through the `dcc` command that `dcc.bat install-cli` puts on PATH, or the `dcc.bat` you chose. The app runs its `src\dcc.ps1` in Windows PowerShell with `--json`. The lines it prints while working are shown as they arrive, and its JSON answer is read at the end. VMware Workstation is used first and VirtualBox as the fallback, as the tooling decides and reports.

## Checks

The `webstudio` self-test lane runs six checks against a stand-in for the tooling: a small `dcc.ps1` that answers like the real one, run by Windows PowerShell exactly as the real one is. The checks cover:

- the tooling is found behind its `dcc.bat`, anything else is refused, and only plain names are accepted
- no machines, one machine and several machines are all read, although PowerShell prints them in different shapes
- a typed password arrives on standard input and never on the command line
- a refusal comes back in the tooling's own words
- the window lists each machine with its actions
- without the tooling, the window says so and offers nothing else

The real tooling and a hypervisor are proven on a computer that has them.

Design: `design/test-machines/`.
