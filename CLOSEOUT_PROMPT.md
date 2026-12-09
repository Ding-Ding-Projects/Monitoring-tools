# Monitoring Tools continuation handoff

## Current objective

Implement and verify the applicable requirements across the desktop product, documentation, and release surfaces. Preserve incremental work on main. Include genuine screenshots that can be tied to the source and build. The current pass has stopped new implementation at the owner's request.

## Preserved and checked

- Pulled main from 7466012 to c2cd687c3312b73a431ca374e9eec03e124d591b.
- 35913ba77ab4e569b7c9119400d48191bf2219e5 adds the bundled wiki and phone-size PDF release path. It also removes private display wording from the current public source and verifies the requested test machine screenshot output file.
- f5f0812c1e9d382af015f24ddbb8f868c5d5f178 fixes SHA-256 bootstrap in Windows PowerShell. The maintainer lock passed and build.bat produced MonitoringTools.exe with SHA-256 5AC899C4C17E4CA7208D538E3285BA1C0EF807018B707F06B1D44FD707E4A2AF.
- b544afd6449566ab3dfe5f397710ab50fb92acd7 adds the appliance and generated-site Postman collection and article. Eight Linux sign-in handler tests passed on WSL. The static build produced 148 pages. The built PDF contains 138 article destinations and a linked contents page.
- 5589fd5f5658c9a062d23c5988ce4a56983b59de adds shared page tours and saved progress. Nine focused checks passed on the built documentation. Three genuine screenshots and hashes are in docs/evidence/site-tour-20261209/.
- The source README links to the verified public evidence gallery at https://ding-ding-projects.github.io/monitoring-tools-evidence/.
- Discussion: https://github.com/Ding-Ding-Projects/Monitoring-tools/discussions/6

## Open work

- A native screenshot run from f5f0812 produced 279 PNGs before TestMachinesWindow.NewMachineView() assigned a TextBox style to a PasswordBox. The run did not write its final index. The raw captures and error are retained locally.
- Hosted run 48424228050 was dispatched for f5f0812 and supplied a partial screenshot artifact with 286 PNGs and no final index. Run 48425329372 for b544afd was cancelled after a newer main push. Follow the newest main build and read back its exact source, actual assets and deployment before calling the PDF or site published.
- The standalone wiki remote returned Repository not found. Its three prepared pages are included in the current documentation build.
- The current focused screenshots cover the documentation tour. Its complete visual matrix, the live site, the portable companion, and the native guided tour remain open.
- The installer still needs genuine Squirrel.Windows delivery. Continue the outstanding feature work from the roadmap and the evidence-backed delivery inventory.
