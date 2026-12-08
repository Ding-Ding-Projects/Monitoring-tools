from common import page, sprite, icon as I

ICONS_USED = ["web", "disc", "docker", "server", "shield", "lock", "check", "close", "warn", "copy", "open", "sync", "chevron", "key", "data", "layers", "eye", "rocket", "history", "play"]

CSS = r"""
.ap{display:grid;grid-template-columns:minmax(0,.95fr) minmax(0,1fr) minmax(0,1.1fr);gap:22px;padding:22px;background:var(--surface)}
@media (max-width:1120px){.ap{grid-template-columns:minmax(0,1fr)}}
.colh{font-size:12px;font-weight:500;letter-spacing:.4px;text-transform:uppercase;color:var(--on-variant);margin:0 0 12px;display:flex;align-items:center;gap:8px}
.fmt{display:grid;grid-template-columns:auto minmax(0,1fr);gap:12px;align-items:start;padding:12px 14px;border-radius:16px;border:1px solid var(--outline-variant);background:var(--container);margin-bottom:8px}
.fmt b{display:block;font-weight:500;font-size:14px}
.fmt small{display:block;color:var(--on-variant);font-size:12px;line-height:17px}
.ck{width:20px;height:20px;border-radius:5px;border:2px solid var(--outline);display:flex;align-items:center;justify-content:center;margin-top:1px}
.ck.on{background:var(--primary);border-color:var(--primary);color:var(--on-primary)}
.fg{display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1fr);gap:12px 14px;margin-top:14px}
.help{font-size:12px;line-height:17px;color:var(--on-variant)}
.stack{display:flex;flex-direction:column;gap:8px}
.layer{border-radius:16px;padding:12px 14px;border:1px solid var(--outline-variant);background:var(--container);font-size:13px;line-height:18px}
.layer .row{gap:10px}
.layer .ic{width:34px;height:34px;border-radius:10px;display:flex;align-items:center;justify-content:center;flex:none;background:var(--secondary-container);color:var(--on-secondary-container)}
.layer small{display:block;color:var(--on-variant);font-size:12px}
.pods{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:8px;margin-top:10px}
.pod{border-radius:12px;padding:10px;background:var(--low);border:1px dashed var(--outline-variant);font-size:12px;line-height:16px;min-width:0}
.pod b{display:block;font-size:13px;font-weight:500;margin-bottom:2px}
.pod .port{font-family:'Roboto Mono',monospace;color:var(--primary)}
.stages{display:flex;flex-direction:column;margin-bottom:14px}
.stg{display:grid;grid-template-columns:28px minmax(0,1fr) auto;gap:10px;align-items:center;padding:8px 0;font-size:13.5px;position:relative}
.stg .b{width:24px;height:24px;border-radius:12px;display:flex;align-items:center;justify-content:center;background:var(--highest);color:var(--on-variant);position:relative;z-index:1}
.stg.done .b{background:var(--primary);color:var(--on-primary);animation:pop .35s cubic-bezier(.34,1.56,.64,1) both}
.stg.run .b{background:var(--tertiary-container);color:var(--on-tertiary-container)}
.stg.run .b::after{content:"";position:absolute;inset:-4px;border-radius:16px;border:2px solid var(--on-tertiary-container);border-right-color:transparent;animation:spin 1s linear infinite}
.stg.bad .b{background:var(--danger-wash);color:var(--on-danger-wash)}
.stg .t{font-family:'Roboto Mono',monospace;font-size:12px;color:var(--on-variant)}
.stg:not(:last-child)::before{content:"";position:absolute;left:11px;top:28px;bottom:-6px;width:2px;background:var(--outline-variant)}
.stg.done:not(:last-child)::before{background:var(--primary)}
@keyframes spin{to{transform:rotate(360deg)}}
.files{display:flex;flex-direction:column;gap:8px}
.file{display:grid;grid-template-columns:minmax(0,1fr) auto;gap:6px 12px;align-items:center;padding:10px 12px;border-radius:14px;background:var(--container);border:1px solid var(--outline-variant)}
.file b{font-family:'Roboto Mono',monospace;font-size:13px;font-weight:500}
.file small{grid-column:1/-1;font-family:'Roboto Mono',monospace;font-size:11.5px;color:var(--on-variant);word-break:break-all}
.ok{border-radius:18px;padding:14px 16px;background:color-mix(in srgb,var(--primary) 12%,var(--container));border:1px solid color-mix(in srgb,var(--primary) 40%,transparent);margin-bottom:12px;animation:rise .45s cubic-bezier(.05,.7,.1,1) both}
.bad{border-radius:18px;padding:14px 16px;background:color-mix(in srgb,var(--danger-wash) 70%,transparent);border:1px solid var(--danger);color:var(--on-danger-wash);margin-bottom:12px}
.bad code{display:block;font-family:'Roboto Mono',monospace;font-size:12px;margin:8px 0;padding:8px 10px;border-radius:10px;background:rgba(0,0,0,.25)}
.how{display:flex;gap:6px;flex-wrap:wrap;margin:14px 0 10px}
.howbody{font-size:13px;line-height:19px;color:var(--on-surface)}
.howbody ol{margin:6px 0 0;padding-left:20px}
.bar{height:6px;border-radius:3px;background:var(--highest);overflow:hidden;margin:6px 0 2px}
.bar i{display:block;height:100%;background:linear-gradient(90deg,var(--primary),color-mix(in srgb,var(--primary) 50%,#fff),var(--primary));background-size:240px 100%;animation:shimmer 1.6s linear infinite;border-radius:3px}
"""


def options():
    return ('<div><div class="colh">' + I("disc", 14) + 'Appliance image</div>'
            '<div class="help" style="margin-bottom:10px">Image files to write. Each is checked by booting it before it is handed over.</div>'
            '<sc-for list="{{ formats }}" as="f" hint-placeholder-count="3"><div class="fmt"><span class="{{ f.ck }}">' + I("check", 14) + '</span>'
            '<span><b>{{ f.name }}</b><small>{{ f.what }}</small></span></div></sc-for>'
            '<div class="fg">'
            '<div class="field"><label>Device name</label><div class="inp"><span class="mono" style="font-size:13px">harbour-cafe</span></div><span class="help">On your network and in Tailscale.</span></div>'
            '<div class="field"><label>Sign-in page port</label><div class="inp"><span class="mono" style="font-size:13px">8099</span></div><span class="help">Never the site’s own port 8080.</span></div>'
            '<div class="field" style="grid-column:1/-1"><label>Disk size</label><div class="seg"><button>2 GB</button><button class="on">4 GB</button><button>8 GB</button></div><span class="help">Room for the system, the images and the site’s data; it can grow later.</span></div>'
            '</div></div>')


def inside():
    return ('<div><div class="colh">' + I("layers", 14) + 'What is inside</div>'
            '<div class="stack">'
            '<div class="layer"><div class="row"><span class="ic">' + I("server", 18) + '</span><span><b style="font-weight:500">Alpine Linux, minimal</b><small>Boots in seconds, gets its address by DHCP, keeps time, nothing else running</small></span></div></div>'
            '<div class="layer"><div class="row"><span class="ic">' + I("docker", 18) + '</span><span><b style="font-weight:500">Docker Engine with Compose</b><small>Starts at boot and brings the three containers up from the images inside</small></span></div>'
            '<div class="pods">'
            '<div class="pod"><b>The site</b><span class="port">:8080</span><br>harbour-cafe:15, health checked</div>'
            '<div class="pod"><b>Tailscale</b><span class="port">host network</span><br>its own state volume, sharing off</div>'
            '<div class="pod"><b>Sign-in page</b><span class="port">:8099</span><br>local network only, no keys</div>'
            '</div></div>'
            '<div class="layer"><div class="row"><span class="ic">' + I("data", 18) + '</span><span><b style="font-weight:500">Data partition</b><small>The site’s data and Tailscale’s state survive updates and restarts</small></span></div></div>'
            '</div>'
            '<div class="row muted" style="margin-top:12px;font-size:12px;gap:6px;align-items:flex-start">' + I("lock", 14) + '<span>No password, key or token is put in the image. Tailscale is joined later, from the sign-in page, in Tailscale’s own browser page.</span></div>'
            '<div class="row" style="margin-top:16px;flex-wrap:wrap"><button class="btn p">' + I("rocket", 18) + 'Build version 15</button><span class="muted" style="font-size:12.5px">About 4 minutes; needs Docker on this computer</span></div>'
            '</div>')


def progress():
    return ('<div><div class="colh">' + I("sync", 14) + 'Build</div>'
            '<div class="stages"><sc-for list="{{ stages }}" as="s" hint-placeholder-count="6"><div class="{{ s.cls }}"><span class="b"><svg class="i" width="14" height="14" aria-hidden="true"><use href="#i-{{ s.icon }}"></use></svg></span><span>{{ s.name }}</span><span class="t">{{ s.time }}</span></div></sc-for></div>'
            '<sc-if value="{{ isBuilding }}" hint-placeholder-val="{{ false }}"><div class="muted" style="font-size:12.5px">Booting the image in a test machine inside Docker · 31 s</div><div class="bar"><i></i></div></sc-if>'
            '<sc-if value="{{ isReady }}" hint-placeholder-val="{{ true }}">'
            '<div class="ok"><div class="row" style="flex-wrap:wrap"><span class="pill ok"><span class="dot live"></span>Booted and answered</span><span class="muted" style="font-size:12px">booted in 38 s · site 200 in 61 ms · sign-in page 200</span></div></div>'
            '<div class="files">'
            '<div class="file"><b>harbour-cafe-15.img</b><span class="muted" style="font-size:12px">4.0 GB raw</span><small>SHA-256 4f1c9a0e…b27d</small></div>'
            '<div class="file"><b>harbour-cafe-15.vhdx</b><span class="muted" style="font-size:12px">612 MB</span><small>SHA-256 a93e7710…0c4f</small></div>'
            '<div class="file"><b>harbour-cafe-15.qcow2</b><span class="muted" style="font-size:12px">598 MB</span><small>SHA-256 2d6b81fe…91aa</small></div>'
            '</div>'
            '<div class="row" style="margin-top:12px;flex-wrap:wrap"><button class="btn p sm">' + I("open", 16) + 'Open the folder</button><button class="btn o sm">' + I("copy", 16) + 'Copy the checksums</button></div>'
            '<div class="how"><sc-for list="{{ hows }}" as="h" hint-placeholder-count="3"><button class="{{ h.cls }}" onClick="{{ h.pick }}">{{ h.name }}</button></sc-for></div>'
            '<div class="howbody"><b style="font-weight:500">{{ howTitle }}</b><ol><sc-for list="{{ howSteps }}" as="x" hint-placeholder-count="3"><li>{{ x.t }}</li></sc-for></ol></div>'
            '</sc-if>'
            '<sc-if value="{{ isFailed }}" hint-placeholder-val="{{ false }}"><div class="bad"><div class="row">' + I("warn", 18) + '<b>The test boot did not answer</b></div>'
            '<code>GET http://127.0.0.1:18080/health → no answer after 180 s (system booted, the site container exited 1)</code>'
            '<div style="font-size:12.5px;line-height:18px">Nothing was handed over: an image is kept only after it boots and answers. The boot log and the container log are saved beside the build.</div>'
            '<div class="row" style="margin-top:10px;flex-wrap:wrap"><button class="btn sm" style="background:var(--on-danger-wash);color:var(--danger-wash)">Show the boot log</button><button class="btn sm o" style="color:var(--on-danger-wash);border-color:var(--on-danger-wash)">Try again</button></div></div></sc-if>'
            '</div>')


def body():
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board"><div class="bh"><span class="no">5</span><div><h1>The appliance image</h1>'
            '<p>The Deploy panel’s appliance target. A small bootable system that starts straight into the site, with Tailscale and its sign-in page beside it, written as raw, VHDX and QCOW2 images. Every image is booted in a test machine inside Docker and handed over only after the site and the sign-in page answer. Try the Tweaks: state.</p></div></div>'
            '<div class="win"><div class="tbar"><span class="logo">' + I("disc", 18) + '</span><span class="tt">Deploy harbour-cafe · Appliance image</span><span class="chip">Version 15</span><span class="sp"></span>'
            '<span class="pill">' + I("shield", 14) + 'No secrets in the image</span><button class="ibtn" aria-label="Close">' + I("close", 20) + '</button></div>'
            '<div class="ap">' + options() + inside() + progress() + '</div></div>'
            '<div class="ann">'
            '<div class="a"><span class="k">1</span><div><b>One image, three ways to boot it</b><span>Raw for a USB stick or a small PC, VHDX for Hyper-V, QCOW2 for Proxmox and QEMU. Each with its SHA-256 sum and how to boot it.</span></div></div>'
            '<div class="a"><span class="k">2</span><div><b>Private network built in, no secrets baked in</b><span>Tailscale runs as its own container with its own state; it joins only when someone signs in on the sign-in page, which answers only on the local network.</span></div></div>'
            '<div class="a"><span class="k">3</span><div><b>Proven by booting it</b><span>The build boots each image in a test machine inside Docker and checks the site and the sign-in page for real; an image that does not answer is never handed over.</span></div></div>'
            '</div></div></div>')


SCRIPT = r"""
const FORMATS = [["Raw disk image (.img)", "Write to a USB stick or a disk for a small PC; boots on UEFI and BIOS"], ["Hyper-V (.vhdx)", "A Generation 2 virtual machine on Windows, Secure Boot off"], ["Proxmox and QEMU (.qcow2)", "Import as a virtual disk"]];
const STAGES = ["Build the site image", "Save the three images", "Assemble the system", "Write raw, VHDX and QCOW2", "Test boot and check health", "Ready"];
const TIMES = ["00:42", "00:09", "01:12", "00:31", "00:44", "3 m 18 s"];
const HOW = {
  usb: ["Write it to a USB stick", ["Open the .img in balenaEtcher or Rufus and write it to the stick.", "Boot the small PC from the stick; it gets an address by DHCP.", "Open http://<its address>:8099 to join Tailscale, and :8080 for the site."]],
  hyperv: ["Run it in Hyper-V", ["New virtual machine, Generation 2, use the .vhdx as its disk.", "Turn Secure Boot off and connect it to an external switch.", "Start it; its address shows on the console."]],
  proxmox: ["Import it into Proxmox", ["qm importdisk <vmid> harbour-cafe-15.qcow2 local-lvm", "Attach the disk, set it as the boot disk, OVMF or SeaBIOS both work.", "Start it; its address shows on the console."]]
};
class Component extends DCLogic {
  constructor(p) { super(p); this.state = {}; }
  renderVals() {
    const p = this.props, st = this.state, s = p.state || "ready";
    const how = st.how || "usb";
    const doneN = s === "ready" ? 6 : s === "building" ? 4 : s === "failed" ? 4 : 0;
    const stages = STAGES.map((n, i) => {
      let cls = "stg", icon = "chevron", time = "";
      if (i < doneN) { cls += " done"; icon = "check"; time = TIMES[i]; }
      else if (i === doneN && s === "building") { cls += " run"; icon = "sync"; time = "running"; }
      else if (i === doneN && s === "failed") { cls += " bad"; icon = "close"; time = "3 m 00 s"; }
      if (s === "ready" && i === 5) time = "total " + TIMES[5];
      return { name: n, cls, icon, time };
    });
    return {
      accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      formats: FORMATS.map(f => ({ name: f[0], what: f[1], ck: "ck on" })),
      stages, isBuilding: s === "building", isReady: s === "ready", isFailed: s === "failed",
      hows: [["usb", "USB stick"], ["hyperv", "Hyper-V"], ["proxmox", "Proxmox"]].map(h => ({ name: h[1], cls: "chip" + (h[0] === how ? " on" : ""), pick: () => this.setState({ how: h[0] }) })),
      howTitle: HOW[how][0], howSteps: HOW[how][1].map(t => ({ t }))
    };
  }
}
"""

PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"state":{"editor":"enum","options":["options","building","ready","failed"],"default":"ready"},"$preview":{"width":1440,"height":1260}}'


def build(fonts):
    return page("Web studio · the appliance image", body(), PROPS, SCRIPT, CSS, fonts)
