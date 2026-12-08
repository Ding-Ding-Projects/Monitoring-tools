# Test machines in Monitoring Tools: design handoff

Monitoring Tools manages throwaway Windows 11 test virtual machines through the test machine tooling (`dcc`) installed
on the same computer. Every action runs the tooling and shows its answer; the app never drives VMware Workstation or
VirtualBox behind its back, and never signs in, restarts or prompts on the host.

| Board | What it shows | Tweaks |
| --- | --- | --- |
| 1 · `Machines.dc.html` | The hypervisor and media state, and each machine as a card with power, address, network, project and clean point, with Start or Stop, Reset, Connect (Remote Desktop), Screenshot, Network and Remove. Remove takes the super confirmation. | accent, motion, theme, state (machines, screenshot, remove, missing) |
| 2 · `Create.dc.html` | New machine (name, project, memory, processors, disk, guest user, network, guest password), the unattended provisioning steps, the install test from the clean point, a fresh build from a clean clone, and a build runner for a private repository. | accent, motion, theme, state (create, provisioning, itest, build, runner) |

## Build notes

- The tooling is found on PATH as `dcc` (its `install-cli` shim) or as a `dcc.bat` the person chooses, and is always run with `--json`.
- A typed guest password and a runner registration token go to the tooling once on standard input. They are never saved, logged or shown again.
