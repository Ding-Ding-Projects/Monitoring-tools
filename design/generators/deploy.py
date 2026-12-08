from common import page, sprite, icon as I

ICONS_USED = ["web", "rocket", "docker", "server", "disc", "cloud", "check", "close", "warn", "open", "copy", "shield", "key", "history",
              "chevron", "down", "plus", "sync", "lock", "play", "bolt", "data", "eye", "search"]

CSS = r"""
.dp{display:grid;grid-template-columns:minmax(0,1.05fr) minmax(0,1fr) minmax(0,1.1fr);gap:20px;padding:20px;background:var(--surface)}
@media (max-width:1100px){.dp{grid-template-columns:minmax(0,1fr)}}
.colh{font-size:12px;font-weight:500;letter-spacing:.4px;text-transform:uppercase;color:var(--on-variant);margin:0 0 10px;display:flex;align-items:center;gap:8px}
.tgt{width:100%;display:flex;gap:12px;align-items:flex-start;padding:14px;border-radius:18px;border:1px solid var(--outline-variant);background:var(--container);text-align:left;margin-bottom:10px;transition:border-color .2s,background-color .2s,transform .3s cubic-bezier(.34,1.56,.64,1)}
.tgt:hover{transform:translateY(-1px)}
.tgt.on{border:2px solid var(--primary);padding:13px;background:color-mix(in srgb,var(--primary) 8%,var(--container))}
.tgt .ic{width:42px;height:42px;border-radius:12px;background:var(--secondary-container);color:var(--on-secondary-container);display:flex;align-items:center;justify-content:center;flex:none}
.tgt.on .ic{background:var(--primary);color:var(--on-primary)}
.tgt b{display:block;font-size:14.5px;font-weight:500;line-height:20px}
.tgt span.d{display:block;font-size:12.5px;line-height:18px;color:var(--on-variant);margin-top:2px}
.tgt .st{margin-top:8px;display:flex;gap:6px;flex-wrap:wrap}
.radio{width:20px;height:20px;border-radius:10px;border:2px solid var(--outline);flex:none;margin-top:2px;position:relative}
.tgt.on .radio{border-color:var(--primary)}
.tgt.on .radio::after{content:"";position:absolute;inset:3px;border-radius:6px;background:var(--primary);animation:pop .3s cubic-bezier(.34,1.56,.64,1)}
.plan{display:flex;flex-direction:column;gap:8px}
.pi{display:flex;gap:10px;align-items:flex-start;padding:10px 12px;border-radius:14px;background:var(--low);border:1px solid var(--outline-variant);font-size:13px;line-height:18px}
.pi .i{color:var(--primary);margin-top:1px}
.pi small{display:block;color:var(--on-variant);font-size:12px}
.bill{border-radius:16px;border:1px solid color-mix(in srgb,var(--amber) 45%,var(--outline-variant));background:color-mix(in srgb,var(--amber-wash) 55%,transparent);padding:12px 14px;font-size:12.5px;line-height:18px}
.bill b{display:block;font-size:13.5px;margin-bottom:6px;color:var(--on-surface)}
.bill ul{margin:0;padding-left:18px}
.ck{display:flex;gap:10px;align-items:flex-start;font-size:13px;line-height:18px}
.ckb{width:20px;height:20px;border-radius:5px;border:2px solid var(--outline);flex:none;display:flex;align-items:center;justify-content:center}
.ckb.on{background:var(--primary);border-color:var(--primary);color:var(--on-primary)}
.stages{display:flex;flex-direction:column;gap:0;margin-bottom:14px}
.stg{display:grid;grid-template-columns:28px minmax(0,1fr) auto;gap:10px;align-items:center;padding:9px 0;position:relative;font-size:13.5px}
.stg .b{width:24px;height:24px;border-radius:12px;display:flex;align-items:center;justify-content:center;background:var(--highest);color:var(--on-variant);position:relative;z-index:1}
.stg.done .b{background:var(--primary);color:var(--on-primary);animation:pop .35s cubic-bezier(.34,1.56,.64,1) both}
.stg.run .b{background:var(--tertiary-container);color:var(--on-tertiary-container)}
.stg.run .b::after{content:"";position:absolute;inset:-4px;border-radius:16px;border:2px solid var(--on-tertiary-container);border-right-color:transparent;animation:spin 1s linear infinite}
.stg.bad .b{background:var(--danger-wash);color:var(--on-danger-wash)}
.stg .t{font-family:'Roboto Mono',monospace;font-size:12px;color:var(--on-variant)}
.stg:not(:last-child)::before{content:"";position:absolute;left:11px;top:30px;bottom:-8px;width:2px;background:var(--outline-variant)}
.stg.done:not(:last-child)::before{background:var(--primary)}
@keyframes spin{to{transform:rotate(360deg)}}
.log{border-radius:14px;background:#0B100E;color:#C9D6CF;font-family:'Roboto Mono',monospace;font-size:11.5px;line-height:18px;padding:12px 14px;height:168px;overflow:hidden;border:1px solid var(--outline-variant)}
.root.light .log{background:#141A17}
.log .ok{color:#7EE2B8}.log .w{color:#FFCF8A}.log .e{color:#FF9D92}.log .m{color:#7F8C86}
.log .cur::after{content:"▍";animation:blink 1s infinite}
.live{border-radius:18px;padding:16px;background:color-mix(in srgb,var(--primary) 12%,var(--container));border:1px solid color-mix(in srgb,var(--primary) 40%,transparent);animation:rise .45s cubic-bezier(.05,.7,.1,1) both}
.live .url{font-family:'Roboto Mono',monospace;font-size:15px;color:var(--primary);word-break:break-all}
.fail{border-radius:18px;padding:16px;background:color-mix(in srgb,var(--danger-wash) 70%,transparent);border:1px solid var(--danger);color:var(--on-danger-wash);animation:rise .45s cubic-bezier(.05,.7,.1,1) both}
.fail code{font-family:'Roboto Mono',monospace;font-size:12px;display:block;margin:8px 0;padding:8px 10px;border-radius:10px;background:rgba(0,0,0,.25)}
.hrow{display:grid;grid-template-columns:auto minmax(0,1fr) auto;gap:10px;align-items:center;padding:10px 0;border-bottom:1px solid color-mix(in srgb,var(--outline-variant) 70%,transparent);font-size:13px}
.hrow:last-child{border-bottom:0}
.hrow .v{font-family:'Roboto Mono',monospace;font-size:12px;padding:3px 8px;border-radius:8px;background:var(--highest)}
.bar{height:6px;border-radius:3px;background:var(--highest);overflow:hidden;margin:6px 0 2px}
.bar i{display:block;height:100%;background:linear-gradient(90deg,var(--primary),color-mix(in srgb,var(--primary) 50%,#fff),var(--primary));background-size:240px 100%;animation:shimmer 1.6s linear infinite;border-radius:3px}
.pp{display:flex;gap:6px;flex-wrap:wrap}
"""

TARGETS = [
    ("local", "docker", "This computer", "Builds the image and runs it with Docker Compose here. Reachable on your network at the address shown after the health check.", [("ok", "Docker ready"), ("", "Port 8080")]),
    ("host", "server", "A hosting machine over SSH", "Copies the image to your own server and starts it there. The host key is checked before anything runs.", [("ok", "nas-01 · key approved"), ("", "Port 8080")]),
    ("appliance", "disc", "Appliance image", "A small bootable system that starts straight into the app, with private network sign-in on its own port. Flash it or import it as a virtual machine.", [("", "x86_64 · 410 MB"), ("", "Sign-in page on port 8099")]),
    ("aws", "cloud", "AWS container service", "Pushes to a container registry, runs on Fargate behind a load balancer and hands back the link once it answers.", [("ok", "Signed in · profile default"), ("warn", "Billed to your account")]),
    ("awsimage", "cloud", "AWS appliance image", "Imports the appliance image as a machine image and starts an instance that opens only the app's port.", [("warn", "Needs sign-in"), ("warn", "Billed to your account")]),
]

def targets():
    out = ['<div><div class="colh">' + I("rocket", 14) + 'Where to deploy</div>']
    out.append('<sc-for list="{{ targets }}" as="t" hint-placeholder-count="5"><button class="{{ t.cls }}" onClick="{{ t.pick }}" aria-label="{{ t.name }}">'
               '<span class="radio"></span><span class="ic"><svg class="i" width="22" height="22" aria-hidden="true"><use href="#i-{{ t.icon }}"></use></svg></span>'
               '<span style="min-width:0"><b>{{ t.name }}</b><span class="d">{{ t.desc }}</span><span class="st"><sc-for list="{{ t.pills }}" as="p" hint-placeholder-count="2"><span class="{{ p.cls }}">{{ p.text }}</span></sc-for></span></span>'
               '</button></sc-for>')
    out.append('<button class="btn o sm" style="margin-top:4px">' + I("plus", 16) + 'Add a hosting machine</button></div>')
    return ''.join(out)

def plan():
    return ('<div><div class="colh">' + I("eye", 14) + 'What happens, before anything is created</div>'
            '<div class="plan"><sc-for list="{{ planItems }}" as="s" hint-placeholder-count="5"><div class="pi"><svg class="i" width="16" height="16" aria-hidden="true"><use href="#i-check"></use></svg><div>{{ s.t }}<small>{{ s.d }}</small></div></div></sc-for></div>'
            '<sc-if value="{{ isAws }}" hint-placeholder-val="{{ false }}">'
            '<div class="bill" style="margin-top:12px"><b>Billed to your AWS account while it runs</b><ul>'
            '<li>Application Load Balancer, internal</li><li>1 Fargate task, 0.5 vCPU, 1 GB</li><li>Container registry storage, about 180 MB</li><li>Log group, 7 day retention</li></ul></div>'
            '<div class="field" style="margin-top:12px"><label>Who can reach it</label><div class="seg"><button class="on">Internal only</button><button>Internet-facing</button></div></div>'
            '<div class="ck" style="margin-top:12px"><span class="{{ ackCls }}">' + I("check", 14) + '</span><span>I understand these resources are created in my account and cost money until I remove them.</span></div>'
            '</sc-if>'
            '<div class="row" style="margin-top:14px;flex-wrap:wrap">'
            '<button class="btn p">' + I("rocket", 18) + '{{ cta }}</button><span class="muted" style="font-size:12.5px">Version 15 · built from the saved project</span></div>'
            '<div class="row muted" style="margin-top:10px;font-size:12px;gap:6px">' + I("lock", 14) + 'Secrets go to the target’s secret store, never into the image, the project or the log.</div>'
            '</div>')

def progress():
    return ('<div><div class="colh">' + I("sync", 14) + 'Deployment</div>'
            '<sc-if value="{{ showChoose }}" hint-placeholder-val="{{ false }}"><div class="card" style="text-align:center;padding:32px 22px">'
            '<div style="width:64px;height:64px;border-radius:32px;background:var(--secondary-container);color:var(--on-secondary-container);display:flex;align-items:center;justify-content:center;margin:0 auto 12px">' + I("rocket", 28) + '</div>'
            '<b style="display:block;font-size:16px">Nothing deployed yet</b><span class="muted" style="font-size:13px;display:block;margin:4px 0 14px">Pick a target and review the plan. One click builds, ships and checks it.</span>'
            '</div></sc-if>'
            '<sc-if value="{{ showRun }}" hint-placeholder-val="{{ true }}">'
            '<div class="stages"><sc-for list="{{ stages }}" as="s" hint-placeholder-count="6"><div class="{{ s.cls }}"><span class="b"><svg class="i" width="14" height="14" aria-hidden="true"><use href="#i-{{ s.icon }}"></use></svg></span><span>{{ s.name }}</span><span class="t">{{ s.time }}</span></div></sc-for></div>'
            '<sc-if value="{{ running }}" hint-placeholder-val="{{ true }}"><div class="muted" style="font-size:12.5px">Health check 2 of 3 answered · bounded at 90 s</div><div class="bar"><i style="width:68%"></i></div></sc-if>'
            '<div class="log" aria-label="Live log"><sc-for list="{{ log }}" as="l" hint-placeholder-count="8"><div class="{{ l.cls }}">{{ l.t }}</div></sc-for></div>'
            '</sc-if>'
            '<sc-if value="{{ isLive }}" hint-placeholder-val="{{ false }}"><div class="live" style="margin-top:14px"><div class="row" style="margin-bottom:6px"><span class="pill ok"><span class="dot live"></span>Live · checked 4 s ago</span><span class="sp"></span><span class="muted" style="font-size:12px">answered 200 in 84 ms</span></div>'
            '<div class="url">{{ url }}</div><div class="row" style="margin-top:12px;flex-wrap:wrap"><button class="btn p sm">' + I("open", 16) + 'Open</button><button class="btn o sm">' + I("copy", 16) + 'Copy link</button><button class="btn g sm">View logs</button></div></div></sc-if>'
            '<sc-if value="{{ isFailed }}" hint-placeholder-val="{{ false }}"><div class="fail" style="margin-top:14px"><div class="row">' + I("warn", 18) + '<b>The health check never answered</b></div>'
            '<code>GET http://10.0.12.4:8080/health  →  connection refused (3 of 3 tries, 90 s)</code>'
            '<div style="font-size:12.5px;line-height:18px">Version 14 is still live and untouched. The new task stopped with exit code 1: the app could not read DATABASE_URL.</div>'
            '<div class="row" style="margin-top:12px;flex-wrap:wrap"><button class="btn sm" style="background:var(--on-danger-wash);color:var(--danger-wash)">Show the full log</button><button class="btn sm o" style="color:var(--on-danger-wash);border-color:var(--on-danger-wash)">' + I("key", 16) + 'Add the missing secret</button><button class="btn sm g" style="color:var(--on-danger-wash)">Try again</button></div></div></sc-if>'
            '<div class="card" style="margin-top:14px;padding:14px 18px"><div class="row" style="margin-bottom:4px">' + I("history", 16) + '<b style="font-weight:500">Deployments</b><span class="sp"></span><span class="muted" style="font-size:12px">{{ targetName }}</span></div>'
            '<sc-for list="{{ history }}" as="h" hint-placeholder-count="3"><div class="hrow"><span class="v">{{ h.v }}</span><span>{{ h.when }}<span class="muted" style="font-size:12px;display:block">{{ h.note }}</span></span><span class="{{ h.cls }}">{{ h.btn }}</span></div></sc-for>'
            '</div></div>')

def body():
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board"><div class="bh"><span class="no">2</span><div><h1>One-click deploy to every hosting form</h1>'
            '<p>The Deploy panel of the web studio. Five targets, a plain plan before anything is created, the cost and exposure choice for AWS, a live log with stage times, the verified link, and one-click roll back. Try the Tweaks: target and stage.</p></div></div>'
            '<div class="win"><div class="tbar"><span class="logo">' + I("web", 18) + '</span><span class="tt">Deploy harbour-cafe</span><span class="chip">Version 15</span><span class="sp"></span>'
            '<span class="pill">' + I("shield", 14) + 'Only resources it created</span><button class="ibtn" aria-label="Close">' + I("close", 20) + '</button></div>'
            '<div class="dp">' + targets() + plan() + progress() + '</div></div>'
            '<div class="ann">'
            '<div class="a"><span class="k">1</span><div><b>One project, five places</b><span>This computer, your own server over SSH, the bootable appliance image, AWS containers behind a load balancer and the AWS appliance image. A target that cannot run here stays visible with the reason.</span></div></div>'
            '<div class="a"><span class="k">2</span><div><b>Nothing hidden before the click</b><span>The plan lists every step; AWS lists every billed resource, internal by default, and needs the tick. Sign-in happens in the provider’s own browser page.</span></div></div>'
            '<div class="a"><span class="k">3</span><div><b>Live only after it answers</b><span>Stages with real times, a bounded health check, the link shown only after a real request answers, and every version kept for a one-click roll back.</span></div></div>'
            '</div></div></div>')

SCRIPT = r"""
const T = %s;
const PLAN = {
  local: [["Build the image from version 15", "docker build, tagged with the project version"], ["Start it with Compose on this computer", "port 8080, data in its own volume"], ["Check health", "GET /health, 3 tries within 90 s"], ["Show the address on your network", "only after it answers"]],
  host: [["Build the image from version 15", "tagged and hashed"], ["Copy it to nas-01 over SSH", "the host key was approved on first contact"], ["Start it with Compose on nas-01", "port 8080, keeps version 14 until the new one is healthy"], ["Check health and show the link", "only after it answers"]],
  appliance: [["Build the image from version 15", "tagged and hashed"], ["Assemble the appliance image", "minimal system, container runtime, the app and private network sign-in"], ["Write appliance.img and appliance.vhdx", "with their SHA-256 sums"], ["Boot it in a test machine and check health", "the sign-in page answers on port 8099"]],
  aws: [["Sign in with the AWS command line", "in its own browser page; nothing typed here"], ["Push the image to the container registry", "immutable tag bound to version 15"], ["Create or update the Fargate service", "behind an internal load balancer, traffic only from it"], ["Wait for health, then hand back the link", "after a real request to the load balancer answers"], ["Add the build workflow to the repository", "every commit then updates the running service"]],
  awsimage: [["Sign in with the AWS command line", "in its own browser page"], ["Upload and import the appliance image", "storage in your own account"], ["Launch an instance from it", "security group opens only port 8080"], ["Wait for boot and health, then hand back the link", "or a ready SSH session for shell apps"]]
};
const URLS = { local: "http://192.168.1.40:8080", host: "http://nas-01.local:8080", appliance: "http://192.168.1.77:8080", aws: "http://internal-harbour-cafe-1842.ca-central-1.elb.amazonaws.com", awsimage: "http://10.0.3.18:8080" };
const STAGE_NAMES = ["Build image", "Push", "Create service", "Start", "Health check", "Live"];
class Component extends DCLogic {
  constructor(p) { super(p); this.state = {}; }
  renderVals() {
    const p = this.props, st = this.state;
    const tg = st.t || p.target || "aws";
    const stage = p.stage || "live";
    const isAws = tg === "aws" || tg === "awsimage";
    const doneN = stage === "deploying" ? 4 : stage === "live" ? 6 : stage === "failed" ? 4 : 0;
    const times = ["00:41", "00:18", "00:52", "00:09", "00:31", "2 m 31 s"];
    const stages = STAGE_NAMES.map((n, i) => {
      let cls = "stg", icon = "check", time = "";
      if (i < doneN) { cls += " done"; time = times[i]; }
      else if (i === doneN && stage === "deploying") { cls += " run"; icon = "sync"; time = "running"; }
      else if (i === doneN && stage === "failed") { cls += " bad"; icon = "close"; time = "1 m 30 s"; }
      else { icon = "chevron"; }
      if (stage === "live" && i === 5) time = "total " + times[5];
      return { name: n, cls, icon, time };
    });
    const logLive = [["m", "11:42:07  build   step 9/9  COPY --from=build /app /srv"], ["ok", "11:42:48  build   image harbour-cafe:15  sha256:7c1e…a90b"], ["", "11:42:49  push    pushing 6 layers"], ["ok", "11:43:06  push    done  178 MB"], ["", "11:43:07  service updating harbour-cafe (desired 1)"], ["ok", "11:43:59  service task running  10.0.12.4"], ["", "11:44:08  health  GET /health  200  84 ms  (3/3)"], ["ok", "11:44:38  live    load balancer answered 200"]];
    const logRun = logLive.slice(0, 6).concat([["w", "11:44:08  health  GET /health  waiting (2/3)"], ["cur", "11:44:20  health  "]]);
    const logFail = logLive.slice(0, 5).concat([["e", "11:43:31  task    exited 1: DATABASE_URL is not set"], ["e", "11:44:37  health  connection refused  (3/3, gave up at 90 s)"], ["w", "11:44:37  service kept version 14 running"]]);
    const log = (stage === "failed" ? logFail : stage === "deploying" ? logRun : logLive).map(l => ({ cls: l[0], t: l[1] }));
    const history = [["v15", stage === "live" ? "Today 11:44" : "Today 11:42", stage === "live" ? "live · 2 m 31 s" : stage === "failed" ? "failed health check" : "deploying", stage === "live" ? "pill ok" : stage === "failed" ? "pill bad" : "pill", stage === "live" ? "Live" : stage === "failed" ? "Failed" : "Running"],
      ["v14", "Yesterday 18:02", stage === "live" ? "kept for roll back" : "live", "btn o sm", stage === "live" ? "Roll back" : "Live"],
      ["v13", "Mon 09:15", "kept for roll back", "btn o sm", "Roll back"]];
    return {
      accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      isAws, ackCls: "ckb on",
      targets: T.map(t => ({ name: t[2], desc: t[3], icon: t[1], cls: "tgt" + (t[0] === tg ? " on" : ""), pick: () => this.setState({ t: t[0] }),
        pills: t[4].map(x => ({ text: x[1], cls: "pill" + (x[0] ? " " + x[0] : "") })) })),
      planItems: PLAN[tg].map(x => ({ t: x[0], d: x[1] })),
      cta: isAws ? "Create and deploy" : "Deploy",
      showChoose: stage === "choose", showRun: stage !== "choose", running: stage === "deploying",
      isLive: stage === "live", isFailed: stage === "failed",
      stages, log, url: URLS[tg], targetName: T.find(t => t[0] === tg)[2],
      history: history.map(h => ({ v: h[0], when: h[1], note: h[2], cls: h[3], btn: h[4] }))
    };
  }
}
"""

PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"target":{"editor":"enum","options":["local","host","appliance","aws","awsimage"],"default":"aws"},"stage":{"editor":"enum","options":["choose","deploying","live","failed"],"default":"live"},"$preview":{"width":1440,"height":1180}}'

def build(fonts):
    import json
    script = SCRIPT % json.dumps([[t[0], t[1], t[2], t[3], [[a, b] for a, b in t[4]]] for t in TARGETS], ensure_ascii=False)
    return page("Web studio · one-click deploy", body(), PROPS, script, CSS, fonts)
