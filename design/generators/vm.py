"""Test machine boards: Monitoring Tools as a full front end to the installed throwaway test machine tooling (dcc)."""
from common import page, sprite, icon as I
from inst import CSS as ICSS, head, ANN

ICONS_USED = ["monitor", "power", "stop", "restart", "camera", "terminal", "trash", "net", "check", "close", "warn", "open", "folder", "file",
              "plus", "shield", "key", "lock", "disc", "server", "package", "play", "eye", "history", "tune", "import", "down"]

CSS = ICSS + r"""
.mgrid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:14px}
@media (max-width:1150px){.mgrid{grid-template-columns:minmax(0,1fr)}}
.mc{border:1px solid var(--outline-variant);border-radius:20px;background:var(--container);overflow:hidden;display:flex;flex-direction:column}
.mc .shot{height:132px;background:linear-gradient(135deg,#0E3B5C,#1D6FA3 55%,#5FB0E8);position:relative;display:flex;align-items:flex-end;padding:10px 12px;color:#fff;font-size:11.5px}
.mc .shot.off{background:repeating-linear-gradient(135deg,var(--low),var(--low) 8px,var(--container) 8px,var(--container) 16px);color:var(--on-variant)}
.mc .shot .tb{position:absolute;left:0;right:0;bottom:0;height:22px;background:rgba(10,20,30,.72)}
.mc .shot span{position:relative;z-index:1}
.mc .mb{padding:12px 14px;display:flex;flex-direction:column;gap:8px}
.mc .mn{display:flex;align-items:center;gap:8px;font-weight:500;font-size:15px}
.kv{display:grid;grid-template-columns:auto minmax(0,1fr);gap:4px 12px;font-size:12.5px}
.kv dt{color:var(--on-variant)}
.kv dd{margin:0;font-family:'Roboto Mono',monospace;font-size:12px;overflow-wrap:anywhere}
.acts{display:flex;flex-wrap:wrap;gap:4px;border-top:1px solid var(--outline-variant);padding:8px 10px}
.steps{display:flex;flex-direction:column;gap:2px}
.st{display:flex;gap:12px;align-items:flex-start;padding:10px 12px;border-radius:14px}
.st.now{background:var(--secondary-container);color:var(--on-secondary-container)}
.st .n{width:26px;height:26px;border-radius:13px;background:var(--highest);display:flex;align-items:center;justify-content:center;font-size:12px;flex:none}
.st.done .n{background:var(--primary);color:var(--on-primary)}
.st .d{font-size:12px;color:var(--on-variant);margin-top:2px}
.st.now .d{color:inherit;opacity:.85}
.form3{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:14px}
@media (max-width:1100px){.form3{grid-template-columns:minmax(0,1fr)}}
"""


def winbar(title, extra=''):
    return ('<div class="tbar"><span class="logo">' + I("monitor", 18) + '</span><span class="tt">' + title + '</span>' + extra +
            '<span class="sp"></span><span class="kbd">Ctrl+Shift+F</span><button class="ibtn" aria-label="Close">' + I("close", 20) + '</button></div>')


def machine(name, power, ip, net, project, extra, on=True):
    acts = ((('<button class="btn sm g">' + I("stop", 16) + 'Stop</button>') if on else ('<button class="btn sm g">' + I("play", 16) + 'Start</button>')) +
            '<button class="btn sm g">' + I("restart", 16) + 'Reset</button>' + (('<button class="btn sm g">' + I("open", 16) + 'Connect</button><button class="ibtn sm" aria-label="Screenshot">' + I("camera", 16) + '</button>') if on else '') +
            '<button class="ibtn sm" aria-label="Network">' + I("net", 16) + '</button><span class="sp"></span><button class="ibtn sm" aria-label="Remove">' + I("trash", 16) + '</button>')
    return ('<div class="mc"><div class="shot%s"><div class="tb"></div><span>%s</span></div><div class="mb"><div class="mn">%s%s<span class="sp"></span><span class="pill %s">%s</span></div>'
            '<dl class="kv"><dt>Address</dt><dd>%s</dd><dt>Network</dt><dd>%s</dd><dt>Project</dt><dd>%s</dd><dt>Clean point</dt><dd>dcc-baseline</dd>%s</dl></div><div class="acts">%s</div></div>') % (
        '' if on else ' off', 'Windows 11 Enterprise evaluation · signed in' if on else 'Off', I("monitor", 18), name, 'ok' if on else '', power, ip, net, project, extra, acts)


def board1():
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(1, "Test machines: throwaway Windows 11 virtual machines",
                                         "Monitoring Tools manages throwaway Windows 11 test machines through the test machine tooling installed on this computer. It shows each machine’s power, address, network and clean point, and starts, stops, resets, connects to, captures or removes it. The tooling installs each machine unattended from Microsoft’s evaluation media. Try the Tweaks: state.") +
            '<div class="win">' + winbar("Test machines", '<span class="chip">3 machines</span>') + '<div class="wbody">'
            '<sc-if value="{{ isMissing }}" hint-placeholder-val="{{ false }}"><div class="banner warn">' + I("warn", 22) + '<div class="sp"><div class="bt">The test machine tooling is not installed on this computer</div><div class="bs">Test machines are created and run by the dcc tooling with VMware Workstation or VirtualBox. Install the tooling and put dcc on your PATH with <span class="mono">dcc.bat install-cli</span>, or point to dcc.bat directly.</div>'
            '<div class="row" style="margin-top:10px;flex-wrap:wrap"><button class="btn sm p">' + I("folder", 16) + 'Choose dcc.bat…</button><button class="btn sm o">' + I("restart", 16) + 'Check again</button></div></div></div></sc-if>'
            '<sc-if value="{{ notMissing }}" hint-placeholder-val="{{ true }}">'
            '<div class="row" style="flex-wrap:wrap;gap:8px"><span class="pill ok">' + I("check", 12) + 'VMware Workstation 17.6 · first choice</span><span class="pill ok">' + I("disc", 12) + 'Windows 11 evaluation ISO · SHA-256 verified</span><span class="pill">' + I("shield", 12) + 'Your computer’s sign-in and power are never touched</span>'
            '<span class="sp"></span><button class="btn sm o">' + I("restart", 16) + 'Refresh</button><button class="btn sm p">' + I("plus", 16) + 'New test machine</button></div>' +
            (             '<div class="mgrid">' + machine("proof-1", "Running", "192.168.137.41", "NAT", "Monitoring-tools", "") + machine("tide-clock", "Off", "none while off", "Bridged, falls back to NAT", "tide-clock", "", on=False) +
             machine("runner-a", "Running", "10.0.0.58", "Bridged", "private build runner", "<dt>Runner</dt><dd>1 registered</dd>") + '</div>'
             '<sc-if value="{{ isShot }}" hint-placeholder-val="{{ false }}"><div class="banner">' + I("camera", 22) + '<div class="sp"><div class="bt">Screenshot of proof-1 saved</div><div class="bs mono">Pictures\\Test machines\\proof-1 2026-12-08 16.40.png</div></div><button class="btn sm o">' + I("folder", 16) + 'Show</button></div></sc-if>'
             '<sc-if value="{{ isRemove }}" hint-placeholder-val="{{ false }}"><div class="banner warn">' + I("trash", 22) + '<div class="sp"><div class="bt">Remove proof-1 and everything in it?</div><div class="bs">The virtual machine, its disks, its clean point and its saved guest password are deleted. A runner registered on it is removed from its repository first. This needs both keys and the full slide.</div></div><button class="btn sm d">' + I("trash", 16) + 'Remove…</button></div></sc-if>'
             '</sc-if></div></div>' +
             ANN([("The tooling does the work", "Every action runs the installed dcc tooling and shows its answer; Monitoring Tools never drives the hypervisor behind its back."),
                  ("Throwaway by design", "Each machine has a clean point; Reset goes back to it in one click, and Remove deletes everything only after the super confirmation."),
                  ("Your computer stays yours", "Creating or running a test machine never signs in, restarts or prompts on this computer, and no account of yours goes inside.")]) +
             '</div></div>'))


def board2():
    steps = [("Evaluation media", "Microsoft’s ISO, SHA-256 checked against the published value", "done"), ("Answer file", "Written for this machine; no password inside it", "done"),
             ("Windows installs unattended", "About 18 minutes so far; nothing to click", "now"), ("Guest tools", "VMware Tools, then a shared folder with this computer", ""), ("Clean point", "dcc-baseline, so Reset always comes back here", "")]
    st = ''.join('<div class="st %s"><span class="n">%s</span><div><b>%s</b><div class="d">%s</div></div></div>' % (c, I("check", 14) if c == "done" else str(i + 1), a, b) for i, (a, b, c) in enumerate(steps))
    create = ('<div class="form3">' + ''.join('<div class="field"><label>%s</label><div class="inp%s">%s</div></div>' % (l, ' focus' if i == 0 else '', v) for i, (l, v) in enumerate([
        ("Name", "proof-2"), ("Project", "Monitoring-tools"), ("Memory", "8 GB"), ("Processors", "4"), ("Disk", "96 GB"), ("Guest user", "dccbuilder")])) + '</div>'
              '<div class="row" style="flex-wrap:wrap;gap:16px"><div class="field"><label>Network</label><div class="seg"><button class="on">NAT</button><button>Bridged</button><button>Host only</button></div></div>'
              '<div class="field"><label>Guest password</label><div class="seg"><button class="on">The default, 1234</button><button>A random one</button><button>Type one</button></div></div></div>'
              '<div class="note">' + I("lock", 14) + ' A password you type goes to the tooling once, on standard input. Monitoring Tools never saves it, and the tooling keeps it encrypted for this machine only.</div>'
              '<div class="row" style="flex-wrap:wrap"><span class="sw on"></span><span>Guest tools and a shared folder</span><span class="sp"></span><button class="btn p">' + I("plus", 18) + 'Create the test machine</button></div>')
    prov = ('<div class="banner"><span class="dot live" style="margin-top:6px"></span><div class="sp"><div class="bt">Creating proof-2</div><div class="bs">You can close this window; the tooling keeps going and the machine shows up here when it is ready.</div></div><button class="btn sm o">Cancel</button></div><div class="steps">' + st + '</div>')
    itest = ('<div class="fgrid"><div class="field"><label>Installer</label><div class="inp">' + I("file", 16) + 'Harbour Notes-2.4.0-inno-setup.exe</div></div><div class="field"><label>Arguments</label><div class="inp mono">/VERYSILENT /SUPPRESSMSGBOXES</div></div></div>'
             '<div class="banner">' + I("check", 22) + '<div class="sp"><div class="bt">Installed on a fresh proof-1: passed</div><div class="bs">Reset to the clean point first. Exit code 0 after 41 s; 2 new folders; a screenshot of the guest and the receipt are saved with the evidence.</div></div><button class="btn sm o">' + I("folder", 16) + 'Open the evidence</button></div>'
             '<div class="note">Every installer test starts from the clean point, so what it proves is a first install on a computer that has never seen the app.</div>')
    build = ('<div class="fgrid"><div class="field"><label>Repository</label><div class="inp">Ding-Ding-Projects/Monitoring-tools</div></div><div class="field"><label>Commit or branch</label><div class="inp mono">main · 576fc04</div></div></div>'
             '<div class="row" style="flex-wrap:wrap;gap:8px"><span class="chip on">' + I("check", 14) + 'build.bat</span><span class="chip on">' + I("check", 14) + 'build-installer.bat</span><span class="sp"></span><button class="btn sm p">' + I("play", 16) + 'Build on a fresh machine</button></div>'
             '<div class="log"><span class="dim">== fresh clone at 576fc04 on proof-1 (reset to dcc-baseline)</span>\nbuild.bat /s\n[build] fetching pinned dependencies (dotnet 8.0.416, ffmpeg 8.0, MinGit 2.51)\n[build] publishing version 1.0.81\n<span class="ok">build.bat finished: exit 0 in 6 min 12 s</span>\nbuild-installer.bat /s\n<span class="ok">build-installer.bat finished: exit 0 in 1 min 48 s</span>\n<span class="ok">verdict: passed · receipts saved</span></div>')
    runner = ('<div class="banner warn">' + I("key", 22) + '<div class="sp"><div class="bt">Private repositories only</div><div class="bs">A build runner on a test machine serves private repositories, never a public one. The registration token is pasted once, handed to the tooling on standard input and never saved or shown again.</div></div></div>'
              '<div class="fgrid"><div class="field"><label>Repository</label><div class="inp">Ding-Ding-Projects/home-poke-guy-log</div></div><div class="field"><label>Registration token</label><div class="inp">' + I("lock", 16) + '••••••••••••••••</div></div></div>'
              '<div class="row"><span class="sp"></span><button class="btn sm p">' + I("server", 16) + 'Register the runner</button></div>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(2, "Test machines: create, install test and fresh build",
                                         "Create a machine with its size, network and guest sign-in, and watch it install itself. Test an installer on a fresh copy of Windows. Build a repository from a clean clone with no tools preinstalled. Or register a build runner for a private repository. Try the Tweaks: state.") +
            '<div class="win">' + winbar("Test machines", '<span class="chip">{{ stateLabel }}</span>') + '<div class="wbody">'
            '<div class="tabs"><button class="chip {{ t_create }}">' + I("plus", 16) + 'New machine</button><button class="chip {{ t_itest }}">' + I("package", 16) + 'Install test</button><button class="chip {{ t_build }}">' + I("terminal", 16) + 'Fresh build</button><button class="chip {{ t_runner }}">' + I("server", 16) + 'Build runner</button></div>'
            '<sc-if value="{{ isCreate }}" hint-placeholder-val="{{ true }}">' + create + '</sc-if>'
            '<sc-if value="{{ isProv }}" hint-placeholder-val="{{ false }}">' + prov + '</sc-if>'
            '<sc-if value="{{ isItest }}" hint-placeholder-val="{{ false }}">' + itest + '</sc-if>'
            '<sc-if value="{{ isBuild }}" hint-placeholder-val="{{ false }}">' + build + '</sc-if>'
            '<sc-if value="{{ isRunner }}" hint-placeholder-val="{{ false }}">' + runner + '</sc-if>'
            '</div></div>' +
            ANN([("Unattended from start to clean point", "Media check, answer file, Windows, guest tools and the clean point run on their own, each shown as it happens."),
                 ("Fresh means fresh", "Install tests and builds start from the clean point, so they prove what a first-time user sees."),
                 ("Secrets pass through, never stay", "A typed password or a runner token goes to the tooling once on standard input and is never saved or shown.")]) +
            '</div></div>')


SCRIPT1 = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, s = p.state || "machines";
    return { accent: p.accent || "#8AB4FF", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      isMissing: s === "missing", notMissing: s !== "missing", isShot: s === "screenshot", isRemove: s === "remove" };
  }
}
"""
SCRIPT2 = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, s = p.state || "create";
    const tab = s === "provisioning" ? "create" : s;
    const labels = { create: "New machine", provisioning: "Creating proof-2", itest: "Install test", build: "Fresh build", runner: "Build runner" };
    return { accent: p.accent || "#8AB4FF", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "", stateLabel: labels[s],
      t_create: tab === "create" ? "on" : "", t_itest: tab === "itest" ? "on" : "", t_build: tab === "build" ? "on" : "", t_runner: tab === "runner" ? "on" : "",
      isCreate: s === "create", isProv: s === "provisioning", isItest: s === "itest", isBuild: s === "build", isRunner: s === "runner" };
  }
}
"""
BASE = '"accent":{"editor":"color","default":"#8AB4FF","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"}'
PROPS1 = '{' + BASE + ',"state":{"editor":"enum","options":["machines","screenshot","remove","missing"],"default":"machines"},"$preview":{"width":1440,"height":900}}'
PROPS2 = '{' + BASE + ',"state":{"editor":"enum","options":["create","provisioning","itest","build","runner"],"default":"create"},"$preview":{"width":1440,"height":900}}'


def build_machines(fonts):
    return page("Test machines", board1(), PROPS1, SCRIPT1, CSS, fonts)


def build_create(fonts):
    return page("Test machines: create, install test and fresh build", board2(), PROPS2, SCRIPT2, CSS, fonts)
