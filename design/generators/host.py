from common import page, sprite, icon as I

ICONS_USED = ["web", "server", "key", "shield", "check", "close", "warn", "copy", "sync", "lock", "chevron", "plus", "eye", "data", "docker", "history", "open"]

CSS = r"""
.hm{display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1.08fr);gap:24px;padding:24px;background:var(--surface)}
@media (max-width:1000px){.hm{grid-template-columns:minmax(0,1fr)}}
.colh{font-size:12px;font-weight:500;letter-spacing:.4px;text-transform:uppercase;color:var(--on-variant);margin:0 0 12px;display:flex;align-items:center;gap:8px}
.fg{display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1fr);gap:14px 16px}
.fg .wide{grid-column:1/-1}
.help{font-size:12px;line-height:17px;color:var(--on-variant)}
.keyrow{display:flex;align-items:center;gap:10px;flex-wrap:wrap;padding:12px 14px;border-radius:14px;background:var(--low);border:1px solid var(--outline-variant);font-size:13px;line-height:18px}
.keyrow .ic{width:36px;height:36px;border-radius:10px;background:var(--secondary-container);color:var(--on-secondary-container);display:flex;align-items:center;justify-content:center;flex:none}
.checks{display:flex;flex-direction:column;gap:0;margin-bottom:16px}
.chk{display:grid;grid-template-columns:28px minmax(0,1fr) auto;gap:10px;align-items:start;padding:10px 0;font-size:13.5px;line-height:19px;border-bottom:1px solid color-mix(in srgb,var(--outline-variant) 60%,transparent)}
.chk:last-child{border-bottom:0}
.chk .b{width:24px;height:24px;border-radius:12px;display:flex;align-items:center;justify-content:center;background:var(--highest);color:var(--on-variant);position:relative}
.chk.ok .b{background:var(--primary);color:var(--on-primary);animation:pop .35s cubic-bezier(.34,1.56,.64,1) both}
.chk.run .b{background:var(--tertiary-container);color:var(--on-tertiary-container)}
.chk.run .b::after{content:"";position:absolute;inset:-4px;border-radius:16px;border:2px solid var(--on-tertiary-container);border-right-color:transparent;animation:spin 1s linear infinite}
.chk.ask .b{background:var(--amber-wash);color:var(--amber)}
.chk.bad .b{background:var(--danger-wash);color:var(--on-danger-wash)}
.chk small{display:block;font-size:12px;line-height:17px;color:var(--on-variant);margin-top:1px}
.chk .t{font-family:'Roboto Mono',monospace;font-size:12px;color:var(--on-variant);padding-top:3px}
@keyframes spin{to{transform:rotate(360deg)}}
.fp{border-radius:18px;padding:16px 18px;animation:rise .45s cubic-bezier(.05,.7,.1,1) both}
.fp.ask{background:color-mix(in srgb,var(--amber-wash) 60%,transparent);border:1px solid color-mix(in srgb,var(--amber) 55%,var(--outline-variant))}
.fp.bad{background:color-mix(in srgb,var(--danger-wash) 70%,transparent);border:1px solid var(--danger);color:var(--on-danger-wash)}
.fp.ok{background:color-mix(in srgb,var(--primary) 12%,var(--container));border:1px solid color-mix(in srgb,var(--primary) 40%,transparent)}
.fp h3{margin:0;font-size:16px;line-height:22px;font-weight:500;display:flex;align-items:center;gap:8px}
.fp p{margin:6px 0 0;font-size:13px;line-height:19px}
.print{font-family:'Roboto Mono',monospace;font-size:14px;line-height:22px;letter-spacing:.3px;word-break:break-all;padding:10px 12px;border-radius:12px;background:rgba(0,0,0,.22);margin:10px 0 0}
.root.light .print{background:rgba(0,0,0,.06)}
.print small{display:block;font-size:11.5px;letter-spacing:0;opacity:.8;margin-bottom:2px}
.cmd{display:flex;align-items:center;gap:8px;margin-top:10px;font-family:'Roboto Mono',monospace;font-size:12px;padding:8px 8px 8px 12px;border-radius:12px;background:var(--low);border:1px solid var(--outline-variant);color:var(--on-surface);flex-wrap:wrap}
.cmd span{flex:1;min-width:0;word-break:break-all}
.saved{display:flex;flex-direction:column;gap:8px}
.mrow{display:grid;grid-template-columns:auto minmax(0,1fr) auto;gap:12px;align-items:center;padding:12px 14px;border-radius:16px;background:var(--container);border:1px solid var(--outline-variant);font-size:13px;line-height:18px}
.mrow .ic{width:38px;height:38px;border-radius:12px;background:var(--secondary-container);color:var(--on-secondary-container);display:flex;align-items:center;justify-content:center}
.mrow b{font-weight:500;font-size:14px}
.mrow small{display:block;color:var(--on-variant);font-size:12px;font-family:'Roboto Mono',monospace}
"""

STATE_NAMES = ["new", "checking", "approve", "ready", "changed", "nodocker"]


def form():
    def fld(label, value, help_=None, wide=False, mono=False, focus=False):
        cls = "field" + (" wide" if wide else "")
        inp = "inp" + (" focus" if focus else "")
        v = ('<span class="mono" style="font-size:13px">%s</span>' % value) if mono else value
        h = ('<span class="help">%s</span>' % help_) if help_ else ""
        return '<div class="%s"><label>%s</label><div class="%s">%s</div>%s</div>' % (cls, label, inp, v, h)
    return ('<div><div class="colh">' + I("server", 14) + 'The hosting machine</div>'
            '<div class="fg">'
            + fld("Name", "nas-01", "How it shows in the Deploy panel.")
            + fld("Address", "nas-01.local", "Host name or IP address on your network.", mono=True, focus=True)
            + fld("User", "deploy", "Needs to run docker without a password.", mono=True)
            + fld("SSH port", "22", None, mono=True)
            + fld("Folder on the server", "~/monitoring-tools-sites", "Each site gets its own folder inside it; nothing else is touched.", wide=True, mono=True)
            + '<div class="field wide"><label>Sign in with</label><div class="keyrow"><span class="ic">' + I("key", 18) + '</span>'
              '<span style="min-width:0;flex:1"><b style="font-weight:500">Your SSH key and agent</b><span class="help" style="display:block">~/.ssh/id_ed25519 · no password is asked for or stored</span></span>'
              '<button class="btn o sm">Use another key file</button></div></div>'
            '</div>'
            '<div class="row" style="margin-top:18px;flex-wrap:wrap">'
            '<button class="btn p">' + I("sync", 18) + 'Check the connection</button>'
            '<span class="muted" style="font-size:12.5px">Read-only checks. Nothing is copied or started yet.</span></div>'
            '<div class="colh" style="margin-top:28px">' + I("history", 14) + 'Saved hosting machines</div>'
            '<div class="saved">'
            '<div class="mrow"><span class="ic">' + I("server", 20) + '</span><span><b>media-box</b><small>pi@192.168.1.31:22 · ED25519 approved 3 Nov</small></span><span class="pill ok">Ready</span></div>'
            '<div class="mrow"><span class="ic">' + I("server", 20) + '</span><span><b>office-tower</b><small>admin@10.0.0.12:2222 · RSA approved 18 Oct</small></span><span class="pill warn">Docker missing</span></div>'
            '</div></div>')


def checks():
    return ('<div><div class="colh">' + I("shield", 14) + 'Connection checks</div>'
            '<div class="checks"><sc-for list="{{ checks }}" as="c" hint-placeholder-count="5"><div class="{{ c.cls }}">'
            '<span class="b"><svg class="i" width="14" height="14" aria-hidden="true"><use href="#i-{{ c.icon }}"></use></svg></span>'
            '<span>{{ c.name }}<small>{{ c.note }}</small></span><span class="t">{{ c.time }}</span></div></sc-for></div>'
            # first contact: approve the key
            '<sc-if value="{{ isApprove }}" hint-placeholder-val="{{ false }}"><div class="fp ask">'
            '<h3 style="color:var(--amber)">' + I("key", 20) + 'First contact with nas-01.local: is this its key?</h3>'
            '<p>The server sent this host key. Approve it only if it matches what the server itself shows. After approval the key is remembered, and any later change stops every deploy.</p>'
            '<div class="print"><small>ED25519 · SHA256</small>9Ny2 xB4k Qp7R uV0m Lc3s Fh8T aZ1w Ke6d Yo5j Gi2n Ws4b</div>'
            '<div class="cmd"><span>ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub</span><button class="btn g sm">' + I("copy", 16) + 'Copy</button></div>'
            '<div class="help" style="margin-top:6px">Run it on the server, or read it from the server’s own screen, and compare every character.</div>'
            '<div class="row" style="margin-top:14px;flex-wrap:wrap"><button class="btn p">' + I("check", 18) + 'It matches: approve and remember</button><button class="btn o">Cancel</button></div>'
            '</div></sc-if>'
            # the key changed: refuse
            '<sc-if value="{{ isChanged }}" hint-placeholder-val="{{ false }}"><div class="fp bad">'
            '<h3>' + I("warn", 20) + 'The host key changed since you approved it</h3>'
            '<p>Nothing was sent and nothing ran. This happens after a reinstall, and also when something is pretending to be the server.</p>'
            '<div class="print"><small>Approved 3 Nov · ED25519 · SHA256</small>9Ny2 xB4k Qp7R uV0m Lc3s Fh8T aZ1w Ke6d Yo5j Gi2n Ws4b</div>'
            '<div class="print"><small>Sent now · ED25519 · SHA256</small>Hr7c Mn2v Tq9e Ab4x Pz6k Lw1s Ju8f Dy3g Co5h Vi0b Ek7t</div>'
            '<div class="row" style="margin-top:14px;flex-wrap:wrap"><button class="btn sm" style="background:var(--on-danger-wash);color:var(--danger-wash)">Forget the old key…</button><button class="btn sm o" style="color:var(--on-danger-wash);border-color:var(--on-danger-wash)">Cancel</button></div>'
            '<div style="font-size:12px;line-height:17px;margin-top:8px">Forgetting it asks for confirmation, then the new key has to be approved like a first contact.</div>'
            '</div></sc-if>'
            # docker missing
            '<sc-if value="{{ isNoDocker }}" hint-placeholder-val="{{ false }}"><div class="fp ask">'
            '<h3 style="color:var(--amber)">' + I("docker", 20) + 'Docker is not ready on nas-01</h3>'
            '<p>The user deploy signed in, but <span class="mono">docker compose version</span> did not answer. Install Docker Engine with the Compose plugin on the server and let deploy use it, then check again.</p>'
            '<div class="cmd"><span>sudo usermod -aG docker deploy</span><button class="btn g sm">' + I("copy", 16) + 'Copy</button></div>'
            '<div class="row" style="margin-top:14px;flex-wrap:wrap"><button class="btn p">' + I("sync", 18) + 'Check again</button><button class="btn o">' + I("open", 16) + 'Install guide</button></div>'
            '</div></sc-if>'
            # ready
            '<sc-if value="{{ isReady }}" hint-placeholder-val="{{ false }}"><div class="fp ok">'
            '<h3 style="color:var(--primary)">' + I("check", 20) + 'nas-01 is ready to host sites</h3>'
            '<p>Key approved, signed in as deploy, Docker 27.3 with Compose v2.29, the folder is writable and port 8080 is free.</p>'
            '<div class="row" style="margin-top:14px;flex-wrap:wrap"><button class="btn p">' + I("plus", 18) + 'Save hosting machine</button><button class="btn o">Check again</button></div>'
            '</div></sc-if>'
            '<sc-if value="{{ isNew }}" hint-placeholder-val="{{ false }}"><div class="card" style="text-align:center;padding:30px 22px">'
            '<div style="width:60px;height:60px;border-radius:30px;background:var(--secondary-container);color:var(--on-secondary-container);display:flex;align-items:center;justify-content:center;margin:0 auto 12px">' + I("server", 26) + '</div>'
            '<b style="display:block;font-size:16px;font-weight:500">Fill in the address, then check the connection</b>'
            '<span class="muted" style="font-size:13px;display:block;margin-top:4px">Five read-only checks run in order. The host key is shown for approval before anything signs in.</span></div></sc-if>'
            '</div>')


def body():
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board"><div class="bh"><span class="no">4</span><div><h1>Your own server over SSH</h1>'
            '<p>Adding a hosting machine for one-click deploys. Sign-in uses the SSH key and agent already on this computer, the host key is approved by fingerprint on first contact and a changed key stops everything, and five read-only checks prove the server can host before anything is copied. Try the Tweaks: state.</p></div></div>'
            '<div class="win" style="max-width:1180px"><div class="tbar"><span class="logo">' + I("server", 18) + '</span><span class="tt">Add a hosting machine</span><span class="sp"></span>'
            '<span class="pill">' + I("lock", 14) + 'Key sign-in only</span><button class="ibtn" aria-label="Close">' + I("close", 20) + '</button></div>'
            '<div class="hm">' + form() + checks() + '</div></div>'
            '<div class="ann">'
            '<div class="a"><span class="k">1</span><div><b>No passwords, no stored secrets</b><span>The system SSH client signs in with your existing key or agent. The studio stores only the address, user, port, folder and the approved key.</span></div></div>'
            '<div class="a"><span class="k">2</span><div><b>The key is approved, never assumed</b><span>First contact shows the fingerprint with the command to compare it. A changed key refuses the connection and needs a deliberate, confirmed forget before a new approval.</span></div></div>'
            '<div class="a"><span class="k">3</span><div><b>Proven before it is offered</b><span>Reach, host key, sign-in, Docker with Compose, and a writable folder are each checked for real; the machine shows Ready in the Deploy panel only after all five pass.</span></div></div>'
            '</div></div></div>')


SCRIPT = r"""
const ROWS = [
  ["Reach nas-01.local on port 22", "TCP connection from this computer"],
  ["Host key", "ED25519, compared with the approved key"],
  ["Sign in as deploy", "with your key, BatchMode so it never prompts"],
  ["Docker with Compose", "docker compose version on the server"],
  ["Folder is writable", "~/monitoring-tools-sites"]
];
// per state: how many passed, then the state of the next one
const PLAN = { new: [0, ""], checking: [2, "run"], approve: [1, "ask"], ready: [5, ""], changed: [1, "bad"], nodocker: [3, "bad"] };
const NOTES = { approve: "first contact: approve the fingerprint below", changed: "does not match the key approved on 3 Nov", nodocker: "not found for user deploy", checking: "signing in…" };
const TIMES = ["12 ms", "31 ms", "0.4 s", "0.9 s", "0.2 s"];
class Component extends DCLogic {
  renderVals() {
    const p = this.props, s = p.state || "approve";
    const [n, next] = PLAN[s];
    const checks = ROWS.map((r, i) => {
      let cls = "chk", icon = "chevron", note = r[1], time = "";
      if (i < n) { cls += " ok"; icon = "check"; time = TIMES[i]; }
      else if (i === n && next) { cls += " " + next; icon = next === "run" ? "sync" : next === "ask" ? "key" : "close"; note = NOTES[s] || note; time = next === "run" ? "running" : ""; }
      return { cls, icon, name: r[0], note, time };
    });
    return {
      accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      checks, isNew: s === "new", isApprove: s === "approve", isChanged: s === "changed", isNoDocker: s === "nodocker", isReady: s === "ready"
    };
  }
}
"""

PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"state":{"editor":"enum","options":["new","checking","approve","ready","changed","nodocker"],"default":"approve"},"$preview":{"width":1440,"height":1100}}'


def build(fonts):
    return page("Web studio · your own server over SSH", body(), PROPS, SCRIPT, CSS, fonts)
