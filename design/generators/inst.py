"""Installer builder boards: Monitoring Tools as a full front end to the installed Installer Studio engine."""
from common import page, sprite, icon as I

ICONS_USED = ["package", "folder", "file", "check", "close", "warn", "open", "copy", "chevron", "search", "import",
              "tune", "shield", "key", "terminal", "restart", "plus", "trash", "bolt", "history", "eye", "lock", "disc", "wand", "layers", "server", "monitor", "down"]

CSS = r"""
.two{display:grid;grid-template-columns:minmax(0,360px) minmax(0,1fr);gap:28px;align-items:start}
@media (max-width:1150px){.two{grid-template-columns:minmax(0,1fr)}}
.tcard{background:var(--container);border:1px solid var(--outline-variant);border-radius:20px;padding:22px 24px}
.tcard h3{margin:0;font-size:18px;line-height:24px;font-weight:500}
.tcard p{margin:4px 0 14px;font-size:13px;line-height:19px;color:var(--on-variant)}
.chips{display:flex;flex-wrap:wrap;gap:6px;margin-bottom:14px}
.wbody{padding:18px 20px;display:flex;flex-direction:column;gap:14px}
.banner{display:flex;gap:14px;align-items:flex-start;border-radius:18px;padding:14px 16px;background:var(--primary-container);color:var(--on-primary-container);flex-wrap:wrap}
.banner.warn{background:var(--amber-wash);color:var(--on-amber-wash)}
.banner .bt{font-weight:500;font-size:15px;line-height:20px}
.banner .bs{font-size:12.5px;line-height:18px;opacity:.9;margin-top:2px}
.tbl{border:1px solid var(--outline-variant);border-radius:16px;overflow:hidden}
.tr{display:grid;grid-template-columns:minmax(0,1.3fr) minmax(0,.7fr) minmax(0,1.6fr) 96px;gap:12px;align-items:center;padding:10px 14px;border-top:1px solid var(--outline-variant);font-size:13px}
.tr:first-child{border-top:0}
.tr.h{background:var(--low);font-size:11.5px;font-weight:500;color:var(--on-variant);text-transform:uppercase;letter-spacing:.4px}
.tr .nm{font-weight:500}
.tr .sub{font-size:11.5px;color:var(--on-variant)}
.bar{height:6px;border-radius:3px;background:var(--highest);overflow:hidden;margin-top:6px}
.bar i{display:block;height:100%;background:var(--primary);border-radius:3px;transform-origin:left;animation:grow 1.6s cubic-bezier(.2,0,0,1) both}
.proj{display:grid;grid-template-columns:240px minmax(0,1fr);min-height:520px}
.plist{background:var(--low);border-right:1px solid var(--outline-variant);padding:14px 12px;display:flex;flex-direction:column;gap:6px}
.pi{border-radius:14px;padding:10px 12px;display:flex;flex-direction:column;gap:2px}
.pi.on{background:var(--secondary-container);color:var(--on-secondary-container)}
.pi .n{font-weight:500;font-size:13.5px}
.pi .m{font-size:11.5px;color:var(--on-variant)}
.pi.on .m{color:inherit;opacity:.8}
.cap{font-size:11.5px;font-weight:500;color:var(--on-variant);text-transform:uppercase;letter-spacing:.4px;margin:8px 4px 2px}
.tabs{display:flex;gap:6px;flex-wrap:wrap}
.fgrid{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:14px}
.tree{border:1px solid var(--outline-variant);border-radius:16px;padding:8px 6px;font-size:13px}
.tn{display:flex;align-items:center;gap:8px;padding:6px 8px;border-radius:10px}
.tn.main{background:color-mix(in srgb,var(--primary) 14%,transparent)}
.tn .sz{margin-left:auto;font-size:11.5px;color:var(--on-variant)}
.drop{border:2px dashed var(--outline-variant);border-radius:16px;padding:14px;text-align:center;color:var(--on-variant);font-size:12.5px}
.tg{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:12px}
.tgt{border:1px solid var(--outline-variant);border-radius:16px;padding:12px 14px;display:flex;flex-direction:column;gap:6px}
.tgt.off{opacity:.55}
.tgt .tn2{display:flex;align-items:center;gap:8px;font-weight:500}
.tgt .tf{font-size:11.5px;color:var(--on-variant);font-family:'Roboto Mono',monospace}
.lst{border:1px solid var(--outline-variant);border-radius:16px}
.li{display:flex;align-items:center;gap:10px;padding:10px 14px;border-top:1px solid var(--outline-variant);font-size:13px;flex-wrap:wrap}
.li:first-child{border-top:0}
.log{background:#0B0E0C;color:#C9D6CE;border-radius:14px;padding:12px 14px;font-family:'Roboto Mono',monospace;font-size:11.5px;line-height:18px;white-space:pre;overflow:hidden;max-height:200px}
.log .ok{color:#7EE2B8}.log .bad{color:#FFB4AB}.log .dim{color:#6B7A72}
.res{display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1fr);gap:14px}
@media (max-width:1100px){.res,.tg,.fgrid{grid-template-columns:minmax(0,1fr)}}
.sha{font-family:'Roboto Mono',monospace;font-size:11.5px;color:var(--on-variant)}
.note{font-size:12px;line-height:17px;color:var(--on-variant)}
"""


def head(no, title, sub):
    return ('<div class="bh"><span class="no">%s</span><div><h1>%s</h1><p>%s</p></div></div>' % (no, title, sub))


def winbar(title, extra=''):
    return ('<div class="tbar"><span class="logo">' + I("package", 18) + '</span><span class="tt">' + title + '</span>' + extra +
            '<span class="sp"></span><span class="kbd">Ctrl+Shift+F</span><button class="ibtn" aria-label="Close">' + I("close", 20) + '</button></div>')


ANN = lambda items: '<div class="ann">' + ''.join('<div class="a"><span class="k">%d</span><div><b>%s</b><span>%s</span></div></div>' % (i + 1, b, s) for i, (b, s) in enumerate(items)) + '</div>'

TOOLS = [("Inno Setup", "7.1.1", "jrsoftware.org · innosetup-7.1.1.exe", "ready"), ("NSIS", "3.10", "sourceforge.net · nsis-3.10.zip", "ready"),
         ("WiX Toolset", "5.0.2", "api.nuget.org · wix.5.0.2.nupkg", "missing"), ("7-Zip and the LZMA SDK stub", "26.06", "7-zip.org · 7z2606-extra.7z", "ready"),
         ("Squirrel.Windows", "2.0", "registry.npmjs.org · electron-winstaller-5.4.4", "ready"), ("innoextract, for converting", "1.9", "constexpr.org · innoextract-1.9-windows.zip", "ready")]


def board1():
    rows = ''.join('<div class="tr"><div><div class="nm">%s</div><div class="sub">%s</div></div><div>%s</div><div class="sha">%s</div><div>%s</div></div>' % (
        n, v, ('<span class="pill ok">' + I("check", 12) + 'Ready</span>') if st == "ready" else '<sc-if value="{{ isGetting }}" hint-placeholder-val="{{ false }}"><span class="pill">Getting… 61%</span></sc-if><sc-if value="{{ notGetting }}" hint-placeholder-val="{{ true }}"><span class="pill warn">Missing</span></sc-if>',
        src + ' · sha256 ' + ("a3f19c…" if st == "ready" else "7d02e8…"), '' if st == "ready" else '<button class="btn sm o">' + I("import", 16) + 'Get</button>') for n, v, src, st in TOOLS)
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(1, "Installer builder: the engine and its toolchains",
                                         "Monitoring Tools builds installers with the Installer Studio engine installed on this computer, so every output is exactly what Installer Studio builds. Nothing private is bundled: when the engine is not there, the window says so and how to fix it. Try the Tweaks: state.") +
            '<div class="two"><div class="tcard"><h3>Installer builder</h3><p>Build real installers from one project: Inno Setup, NSIS, WiX MSI, Squirrel.Windows, a 7-Zip self-extractor and a portable zip. Convert an installer you already have, and prove each one by installing it.</p>'
            '<div class="chips"><span class="pill">6 installer formats</span><span class="pill">Install test</span><span class="pill ok">' + I("shield", 12) + 'No administrator rights</span></div>'
            '<div class="row" style="flex-wrap:wrap"><button class="btn p">' + I("package", 18) + 'Open the installer builder</button><button class="btn o">' + I("open", 18) + 'Open Installer Studio</button></div>'
            '<p class="note" style="margin:12px 0 0">Uses the Installer Studio installed on this computer. Monitoring Tools never downloads it or carries a copy.</p></div>'
            '<div class="win">' + winbar("Installer builder", '<span class="chip">Engine</span>') + '<div class="wbody">'
            '<sc-if value="{{ isMissing }}" hint-placeholder-val="{{ false }}"><div class="banner warn">' + I("warn", 22) + '<div class="sp"><div class="bt">Installer Studio is not installed on this computer</div><div class="bs">The installer builder runs Installer Studio’s own engine. Install Installer Studio, then check again, or point to a copy you keep somewhere else. Everything else in this window waits until the engine is found.</div>'
            '<div class="row" style="margin-top:10px;flex-wrap:wrap"><button class="btn sm p">' + I("folder", 16) + 'Choose InstallerStudio.exe…</button><button class="btn sm o">' + I("restart", 16) + 'Check again</button></div></div></div></sc-if>'
            '<sc-if value="{{ notMissing }}" hint-placeholder-val="{{ true }}"><div class="banner">' + I("check", 22) + '<div class="sp"><div class="bt">Installer Studio 0.1.0 is ready</div><div class="bs mono">%LOCALAPPDATA%\\InstallerStudioApp\\app-0.1.0\\InstallerStudio.exe</div></div><button class="btn sm o">' + I("restart", 16) + 'Check again</button></div>'
            '<div class="row"><span class="tt" style="font-size:14px">Toolchains</span><span class="sp"></span><span class="note">Each download is checked against its pinned SHA-256 and installed for you only.</span></div>'
            '<div class="tbl"><div class="tr h"><div>Tool</div><div>State</div><div>Pinned download</div><div></div></div>' + rows + '</div>'
            '<div class="row" style="flex-wrap:wrap"><button class="btn p">' + I("import", 18) + 'Get the 1 missing tool</button><span class="note">WiX MSI stays switched off until WiX is ready, with that reason on its target.</span></div></sc-if>'
            '</div></div></div>' +
            ANN([("The engine, not a copy of it", "Projects, builds, install tests and conversions all run through Installer Studio’s own engine, started without its window."),
                 ("Missing means said, not hidden", "No engine, or a missing toolchain, shows the exact reason and the one action that fixes it."),
                 ("Pinned and per user", "Every toolchain download is checked by SHA-256 and installed under your own profile, with no administrator prompt.")]) +
            '</div></div>')


TABS = [("product", "Product", "tune"), ("payload", "Payload", "folder"), ("targets", "Targets", "package"), ("system", "System changes", "layers"),
        ("setup", "Setup pages", "monitor"), ("signing", "Signing", "key")]


def board2():
    tabs = ''.join('<button class="chip {{ tab_%s }}">%s%s</button>' % (k, I(ic, 16), l) for k, l, ic in TABS)
    product = ('<div class="fgrid">' + ''.join('<div class="field"><label>%s</label><div class="inp%s">%s</div></div>' % (l, ' focus' if i == 0 else '', v) for i, (l, v) in enumerate([
        ("Name", "Harbour Notes"), ("Version", "2.4.0"), ("Publisher", "Harbour Software"), ("Main program", "HarbourNotes.exe"),
        ("Install folder", "{localappdata}\\Programs\\Harbour Notes"), ("Upgrade code", "3F2A9C1E-…-8B41 (kept between versions)")])) +
               '</div><div class="row" style="flex-wrap:wrap;gap:16px"><div class="seg"><button class="on">For me</button><button>For everyone</button></div><span class="note">For me needs no administrator rights. For everyone asks Windows once, while installing.</span></div>'
               '<div class="fgrid"><div class="field"><label>Icon</label><div class="inp">' + I("file", 16) + 'harbour.ico</div></div><div class="field"><label>License</label><div class="inp">' + I("file", 16) + 'LICENSE.txt</div></div></div>')
    payload = ('<div class="drop">' + I("import", 18) + ' Drop files or folders here, or <b>Add files…</b> · <b>Add a folder…</b> · <b>Add through a virtual disk…</b></div>'
               '<div class="tree">' + ''.join('<div class="tn%s" style="padding-left:%dpx">%s%s<span class="sz">%s</span></div>' % (' main' if m else '', 8 + d * 18, I(ic, 16), n, sz) for d, ic, n, sz, m in [
                   (0, "folder", "Harbour Notes", "48.2 MB", False), (1, "file", "HarbourNotes.exe  <span class=\"pill ok\">Main program</span>", "21.4 MB", True), (1, "file", "HarbourNotes.dll", "6.1 MB", False),
                   (1, "folder", "runtimes", "18.9 MB", False), (2, "file", "e_sqlite3.dll", "1.6 MB", False), (1, "folder", "lang", "1.8 MB", False), (1, "file", "README.txt", "4 KB", False)]) + '</div>'
               '<div class="note">Paths are kept relative to the project file, so the project and its payload move together. Two files with the same destination are refused with both names.</div>')
    targets = '<div class="tg">' + ''.join('<div class="tgt%s"><div class="tn2">%s%s<span class="sp"></span><span class="sw%s"></span></div><div class="tf">%s</div><div class="note">%s</div></div>' % (
        ' off' if off else '', I("package", 16), n, '' if off else ' on', f, r) for n, f, r, off in [
        ("Inno Setup", "Harbour Notes-2.4.0-inno-setup.exe", "Ready · Inno Setup 7.1.1", False), ("NSIS", "Harbour Notes-2.4.0-nsis-setup.exe", "Ready · NSIS 3.10", False),
        ("WiX MSI", "Harbour Notes-2.4.0.msi", "Off: WiX is not ready yet. Get it on the Engine page.", True), ("7-Zip self-extractor", "Harbour Notes-2.4.0-portable.exe", "Ready · 7-Zip 26.06", False),
        ("Portable zip", "Harbour Notes-2.4.0-portable.zip", "Ready · 7-Zip 26.06", False), ("Squirrel.Windows", "Setup.exe, RELEASES and the full .nupkg", "Ready · Squirrel 2.0", False)]) + '</div>'
    system = ('<div class="lst">' + ''.join('<div class="li">%s<b>%s</b><span class="muted">%s</span><span class="sp"></span><button class="ibtn sm" aria-label="Edit">' % (I(ic, 16), a, b) + I("tune", 16) + '</button><button class="ibtn sm" aria-label="Remove">' + I("trash", 16) + '</button></div>' for ic, a, b in [
        ("open", "Shortcut", "Start menu and desktop: Harbour Notes"), ("terminal", "PATH", "Add {app} to the end of the user PATH"), ("tune", "Environment", "HARBOUR_HOME = {app}"),
        ("file", "File type", ".hnote opens with Harbour Notes"), ("server", "Service", "Harbour Sync, starts with Windows"), ("key", "Registry", "HKCU\\Software\\Harbour Notes\\Channel = stable")]) +
              '</div><div class="row" style="flex-wrap:wrap"><button class="btn sm o">' + I("plus", 16) + 'Add a change</button><span class="note">Uninstall puts every change back, and clears a file type only if it still points at this app.</span></div>')
    setup = ('<div class="lst">' + ''.join('<div class="li"><span class="sw%s"></span><b>%s</b><span class="muted">%s</span><span class="sp"></span><button class="btn sm g">' % (' on' if on else '', a, b) + I("eye", 16) + 'Preview</button></div>' for a, b, on in [
        ("Welcome", "Name, version and publisher", True), ("License", "LICENSE.txt, must be accepted", True), ("Install folder", "Can be changed", True), ("Shortcuts", "Desktop shortcut, on by default", True), ("Finish", "Launch Harbour Notes", True)]) +
             '</div><div class="note">The preview is a drawing of the page, labelled as one, never the built installer. 24 setup languages and the colour theme are under Languages and look.</div>'
             '<div class="banner warn">' + I("warn", 20) + '<div class="sp"><div class="bt" style="font-size:13.5px">Custom page layouts are edited in Installer Studio</div><div class="bs">The settings page and up to four custom pages are kept in the project and built here; placing their controls opens the project in Installer Studio.</div></div><button class="btn sm o">' + I("open", 16) + 'Open in Installer Studio</button></div>')
    signing = ('<div class="field"><label>Signing</label><div class="seg"><button class="on">Unsigned</button><button>A certificate in my store</button><button>A .pfx file</button></div></div>'
               '<div class="banner">' + I("check", 20) + '<div class="sp"><div class="bt" style="font-size:13.5px">Built unsigned, the default</div><div class="bs">Every target builds, installs and passes the install test without a certificate. Each output is marked unsigned and nothing claims a signature. Windows SmartScreen may warn people who download an unsigned installer until it is known.</div></div></div>'
               '<div class="note">' + I("lock", 14) + ' When you choose a certificate, a .pfx password is read from an environment variable at build time and never saved in the project or shown in the log.</div>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(2, "Installer builder: the project",
                                         "One project file describes the installer. The list on the left starts new projects from a folder, from one program, or by converting an installer you already have. Each tab edits one part of the project and saves it through the engine’s own project model. Try the Tweaks: tab.") +
            '<div class="win">' + winbar("Installer builder", '<span class="chip">Harbour Notes · 2.4.0</span><span class="pill ok">' + I("check", 12) + 'Saved</span>') +
            '<div class="proj"><div class="plist"><button class="btn sm p" style="justify-content:flex-start">' + I("plus", 16) + 'New from a folder…</button><button class="btn sm o" style="justify-content:flex-start">' + I("file", 16) + 'New from one program…</button>'
            '<button class="btn sm o" style="justify-content:flex-start">' + I("wand", 16) + 'Convert an installer…</button><button class="btn sm g" style="justify-content:flex-start">' + I("folder", 16) + 'Open a project…</button>'
            '<div class="cap">Recent</div><div class="pi on"><span class="n">Harbour Notes</span><span class="m">2.4.0 · 5 targets</span></div><div class="pi"><span class="n">Tide Clock</span><span class="m">1.0.3 · 2 targets</span></div><div class="pi"><span class="n">Converted: SetupLegacy.msi</span><span class="m">from MSI · 3 settings not carried over</span></div></div>'
            '<div class="wbody"><div class="row" style="flex-wrap:wrap"><div class="tabs">' + tabs + '</div><span class="sp"></span><button class="btn sm o">' + I("search", 16) + 'Find a setting</button><button class="btn sm p">' + I("bolt", 16) + 'Build all</button></div>'
            '<sc-if value="{{ isProduct }}" hint-placeholder-val="{{ true }}">' + product + '</sc-if>'
            '<sc-if value="{{ isPayload }}" hint-placeholder-val="{{ false }}">' + payload + '</sc-if>'
            '<sc-if value="{{ isTargets }}" hint-placeholder-val="{{ false }}">' + targets + '</sc-if>'
            '<sc-if value="{{ isSystem }}" hint-placeholder-val="{{ false }}">' + system + '</sc-if>'
            '<sc-if value="{{ isSetup }}" hint-placeholder-val="{{ false }}">' + setup + '</sc-if>'
            '<sc-if value="{{ isSigning }}" hint-placeholder-val="{{ false }}">' + signing + '</sc-if>'
            '</div></div></div>' +
            ANN([("Saved through the engine", "Every edit is written by Installer Studio’s project model, so a project made here opens in Installer Studio unchanged, and the reverse."),
                 ("Off says why", "A target whose toolchain is missing stays visible and switched off, with the reason and where to fix it."),
                 ("What is not here says so", "Custom page layouts open in Installer Studio; the button says so instead of hiding the section.")]) +
            '</div></div>')


def board3():
    outs = ''.join('<div class="tr"><div><div class="nm">%s</div><div class="sub">%s</div></div><div>%s</div><div class="sha">sha256 %s</div><div><button class="btn sm g">' % (f, t, sz, h) + I("folder", 16) + 'Show</button></div></div>' for f, t, sz, h in [
        ("Harbour Notes-2.4.0-inno-setup.exe", "Inno Setup · 41 s", "22.8 MB", "9c41e0d2a7f3…"), ("Harbour Notes-2.4.0-nsis-setup.exe", "NSIS · 33 s", "23.1 MB", "4be07a91c3d8…"),
        ("Harbour Notes-2.4.0-portable.exe", "7-Zip self-extractor · 18 s", "20.6 MB", "e17f2c08b5a4…"), ("Harbour Notes-2.4.0-portable.zip", "Portable zip · 9 s", "21.9 MB", "a0d93b6e14f7…"),
        ("Setup.exe, RELEASES, 2.4.0-full.nupkg", "Squirrel.Windows · 52 s", "24.4 MB", "61c8f2e7d09b…")])
    tests = ''.join('<div class="li"><span class="pill %s">%s</span><b>%s</b><span class="muted">%s</span></div>' % (c, r, t, d) for c, r, t, d in [
        ("ok", "Passed", "Inno Setup", "Files, shortcut, PATH, registry and the Apps list; uninstall left nothing; PATH restored exactly"),
        ("ok", "Passed", "NSIS", "Files, shortcut, PATH, registry and the Apps list; uninstall left nothing; PATH restored exactly"),
        ("ok", "Passed", "Squirrel.Windows", "Installed per user and removed cleanly"),
        ("warn", "Not run", "WiX MSI", "Not built: WiX is not ready"),
        ("", "Not installable", "Portable zip and self-extractor", "Checked by unpacking: every file present with its SHA-256")])
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(3, "Installer builder: build, install test and convert",
                                         "Build every switched-on target or one of them, with the compiler’s own log live. Each output shows its size, build time and SHA-256. The install test really installs each output for you, checks it, uninstalls it and checks again. A conversion lists what it read and what it could not. Try the Tweaks: state.") +
            '<div class="win">' + winbar("Installer builder", '<span class="chip">Harbour Notes · 2.4.0</span>') + '<div class="wbody">'
            '<sc-if value="{{ isBuilding }}" hint-placeholder-val="{{ false }}"><div class="banner"><span class="dot live" style="margin-top:6px"></span><div class="sp"><div class="bt">Building 3 of 5: 7-Zip self-extractor</div><div class="bs">Inno Setup and NSIS are done. Cancel stops the compiler and keeps what was built.</div><div class="bar"><i style="width:58%"></i></div></div><button class="btn sm o">Cancel</button></div>'
            '<div class="log"><span class="dim">== 7-Zip self-extractor</span>\n7-Zip 26.06 (x64) : Copyright (c) 1999-2026 Igor Pavlov\nScanning the drive:\n31 folders, 212 files, 50 538 112 bytes (49 MiB)\nCreating archive: payload.7z\nAdd new data to archive: 31 folders, 212 files\n<span class="ok">  58%</span></div></sc-if>'
            '<sc-if value="{{ isFailed }}" hint-placeholder-val="{{ false }}"><div class="banner warn">' + I("warn", 22) + '<div class="sp"><div class="bt">NSIS did not build</div><div class="bs">The compiler stopped at line 212 of the generated script. The last lines are below; the full log is saved beside the project.</div></div><button class="btn sm o">' + I("restart", 16) + 'Build NSIS again</button></div>'
            '<div class="log"><span class="dim">    | !insertmacro: MUI_PAGE_LICENSE</span>\n<span class="dim">    | File: "payload\\LICENSE.txt" -&gt; no files found.</span>\n<span class="bad">    | Error in macro MUI_PAGE_LICENSE on macroline 6</span>\n<span class="bad">    | Error in script "Harbour Notes.nsi" on line 212 -- aborting creation process</span></div>'
            '<div class="note">LICENSE.txt is set on the Product tab but is not in the payload folder. Choose it again, or remove the license page.</div></sc-if>'
            '<sc-if value="{{ isDone }}" hint-placeholder-val="{{ true }}"><div class="banner">' + I("check", 22) + '<div class="sp"><div class="bt">5 installers built in 2 min 33 s</div><div class="bs">WiX MSI was skipped because WiX is not ready. Outputs are in the project’s out folder.</div></div><button class="btn sm o">' + I("folder", 16) + 'Open the out folder</button><button class="btn sm p">' + I("shield", 16) + 'Install test all</button></div>'
            '<div class="tbl"><div class="tr h"><div>Output</div><div>Size</div><div>SHA-256</div><div></div></div>' + outs + '</div>'
            '<div class="row"><span class="tt" style="font-size:14px">Install test</span><span class="sp"></span><span class="note">Runs for you only; Windows asks nothing.</span></div><div class="lst">' + tests + '</div></sc-if>'
            '<sc-if value="{{ isConverted }}" hint-placeholder-val="{{ false }}"><div class="banner">' + I("wand", 22) + '<div class="sp"><div class="bt">SetupLegacy.msi is now a project</div><div class="bs">Read without running it. 212 files extracted and checked by SHA-256 against the installer. The UpgradeCode is kept, so a rebuilt MSI upgrades the original.</div></div><button class="btn sm p">' + I("tune", 16) + 'Open the project</button></div>'
            '<div class="res"><div class="lst">' + ''.join('<div class="li"><span class="pill ok">' + I("check", 12) + 'Read</span>%s</div>' % x for x in ["Name, version and publisher", "Product and upgrade codes", "Install folder and 2 shortcuts", "4 registry values", "212 files"]) + '</div>'
            '<div class="lst">' + ''.join('<div class="li"><span class="pill warn">Not carried over</span>%s</div>' % x for x in ["2 custom actions (CA_RegisterAddin, CA_Cleanup)", "1 custom dialog (LicenseKeyDlg)", "A launch condition on VersionNT64"]) + '</div></div>'
            '<div class="note">What could not be read back is listed by name and saved as a conversion report beside the project.</div></sc-if>'
            '</div></div>' +
            ANN([("The compiler’s own words", "The log streams the real compiler output; after a failure its last lines are always shown, so the real error is never hidden."),
                 ("Proved by installing", "Each installable output is installed for you, checked, uninstalled and checked again, with your PATH restored exactly."),
                 ("Nothing dropped quietly", "A conversion names every setting it could not carry over, and checks every extracted file against the installer.")]) +
            '</div></div>')


SCRIPT1 = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, s = p.state || "ready";
    return { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      isMissing: s === "missing", notMissing: s !== "missing", isGetting: s === "getting", notGetting: s !== "getting" };
  }
}
"""
SCRIPT2 = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, t = p.tab || "product", v = { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "" };
    for (const k of ["product", "payload", "targets", "system", "setup", "signing"]) { v["tab_" + k] = t === k ? "on" : ""; v["is" + k[0].toUpperCase() + k.slice(1)] = t === k; }
    return v;
  }
}
"""
SCRIPT3 = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, s = p.state || "done";
    return { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      isBuilding: s === "building", isFailed: s === "failed", isDone: s === "done", isConverted: s === "converted" };
  }
}
"""
BASE = '"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"}'
PROPS1 = '{' + BASE + ',"state":{"editor":"enum","options":["ready","getting","missing"],"default":"ready"},"$preview":{"width":1440,"height":900}}'
PROPS2 = '{' + BASE + ',"tab":{"editor":"enum","options":["product","payload","targets","system","setup","signing"],"default":"product"},"$preview":{"width":1440,"height":900}}'
PROPS3 = '{' + BASE + ',"state":{"editor":"enum","options":["done","building","failed","converted"],"default":"done"},"$preview":{"width":1440,"height":1000}}'


def build_engine(fonts):
    return page("Installer builder: the engine and its toolchains", board1(), PROPS1, SCRIPT1, CSS, fonts)


def build_project(fonts):
    return page("Installer builder: the project", board2(), PROPS2, SCRIPT2, CSS, fonts)


def build_build(fonts):
    return page("Installer builder: build, install test and convert", board3(), PROPS3, SCRIPT3, CSS, fonts)
