from common import page, sprite, icon as I

ICONS_USED = ["web", "cloud", "key", "shield", "lock", "check", "close", "warn", "copy", "open", "sync", "chevron", "eye", "data", "server", "rocket", "history", "play", "docker", "disc", "plus", "layers"]

CSS = r"""
.aw{display:grid;grid-template-columns:220px minmax(0,1fr) 300px;gap:0;background:var(--surface);min-height:600px}
@media (max-width:1180px){.aw{grid-template-columns:200px minmax(0,1fr)}.aw .side{grid-column:1/-1;border-left:0;border-top:1px solid var(--outline-variant)}}
.steps{padding:20px 14px;border-right:1px solid var(--outline-variant);background:var(--low)}
.st{display:flex;gap:10px;align-items:center;padding:10px 10px;border-radius:14px;font-size:13.5px;color:var(--on-variant);margin-bottom:4px}
.st .n{width:26px;height:26px;border-radius:13px;display:flex;align-items:center;justify-content:center;font-size:12px;font-weight:500;background:var(--highest);flex:none}
.st.done .n{background:var(--primary);color:var(--on-primary)}
.st.on{background:var(--secondary-container);color:var(--on-secondary-container);font-weight:500}
.st.on .n{background:var(--on-secondary-container);color:var(--secondary-container)}
.main{padding:26px 28px;min-width:0}
.main h2{margin:0 0 4px;font-size:22px;line-height:28px;font-weight:400}
.main .lead{margin:0 0 18px;color:var(--on-variant);font-size:14px;line-height:20px;max-width:640px}
.side{padding:22px 20px;border-left:1px solid var(--outline-variant);background:var(--low)}
.colh{font-size:12px;font-weight:500;letter-spacing:.4px;text-transform:uppercase;color:var(--on-variant);margin:0 0 10px;display:flex;align-items:center;gap:8px}
.prof{display:grid;grid-template-columns:auto minmax(0,1fr) auto;gap:12px;align-items:center;padding:12px 14px;border-radius:16px;border:1px solid var(--outline-variant);background:var(--container);margin-bottom:8px;font-size:13px}
.prof.on{border:2px solid var(--primary);padding:11px 13px}
.prof b{font-weight:500;font-size:14px;display:block}
.prof small{color:var(--on-variant);font-family:'Roboto Mono',monospace;font-size:12px}
.radio{width:20px;height:20px;border-radius:10px;border:2px solid var(--outline);position:relative}
.prof.on .radio{border-color:var(--primary)}
.prof.on .radio::after{content:"";position:absolute;inset:3px;border-radius:6px;background:var(--primary)}
.okline{display:flex;gap:8px;align-items:center;font-size:13px;margin-bottom:14px;color:var(--on-surface)}
.okline .c{width:22px;height:22px;border-radius:11px;background:var(--primary);color:var(--on-primary);display:flex;align-items:center;justify-content:center}
.note{display:flex;gap:10px;align-items:flex-start;padding:12px 14px;border-radius:14px;background:var(--container);border:1px solid var(--outline-variant);font-size:12.5px;line-height:18px;color:var(--on-variant);margin-top:14px}
.wait{text-align:center;padding:40px 20px;border-radius:24px;background:var(--container);border:1px solid var(--outline-variant)}
.ring{width:64px;height:64px;border-radius:32px;border:4px solid var(--highest);border-top-color:var(--primary);margin:0 auto 16px;animation:spin 1s linear infinite}
@keyframes spin{to{transform:rotate(360deg)}}
.code{font-family:'Roboto Mono',monospace;font-size:26px;letter-spacing:4px;margin:10px 0;color:var(--primary)}
.kv{display:grid;grid-template-columns:140px minmax(0,1fr);gap:0;border-radius:18px;border:1px solid var(--outline-variant);overflow:hidden}
.kv div{padding:12px 14px;border-bottom:1px solid var(--outline-variant);font-size:13.5px;min-width:0;overflow-wrap:anywhere}
.kv div:nth-last-child(-n+2){border-bottom:0}
.kv .k{color:var(--on-variant);background:var(--container)}
.kv .v{font-family:'Roboto Mono',monospace;font-size:13px}
.bill{border-radius:16px;border:1px solid color-mix(in srgb,var(--amber) 45%,var(--outline-variant));background:color-mix(in srgb,var(--amber-wash) 55%,transparent);padding:14px 16px;font-size:13px;line-height:19px}
.bill b{display:block;font-size:14px;margin-bottom:6px}
.bill ul{margin:0;padding-left:18px}
.reach{display:grid;grid-template-columns:1fr 1fr;gap:10px;margin:16px 0}
.rc{padding:14px;border-radius:16px;border:1px solid var(--outline-variant);background:var(--container);font-size:12.5px;line-height:18px;color:var(--on-variant)}
.rc b{display:block;font-size:14px;font-weight:500;color:var(--on-surface);margin-bottom:2px}
.rc.on{border:2px solid var(--primary);padding:13px;background:color-mix(in srgb,var(--primary) 8%,var(--container))}
.rc.warn{border-color:var(--amber)}
.ck{display:flex;gap:10px;align-items:flex-start;font-size:13px;line-height:18px;margin-top:6px}
.ckb{width:20px;height:20px;border-radius:5px;border:2px solid var(--outline);flex:none;display:flex;align-items:center;justify-content:center}
.ckb.on{background:var(--primary);border-color:var(--primary);color:var(--on-primary)}
.stg{display:grid;grid-template-columns:28px minmax(0,1fr) auto;gap:10px;align-items:center;padding:8px 0;font-size:13.5px}
.stg .b{width:24px;height:24px;border-radius:12px;display:flex;align-items:center;justify-content:center;background:var(--highest);color:var(--on-variant);position:relative}
.stg.done .b{background:var(--primary);color:var(--on-primary)}
.stg.run .b{background:var(--tertiary-container);color:var(--on-tertiary-container)}
.stg.run .b::after{content:"";position:absolute;inset:-4px;border-radius:16px;border:2px solid var(--on-tertiary-container);border-right-color:transparent;animation:spin 1s linear infinite}
.stg .t{font-family:'Roboto Mono',monospace;font-size:12px;color:var(--on-variant)}
.live{border-radius:20px;padding:18px;background:color-mix(in srgb,var(--primary) 12%,var(--container));border:1px solid color-mix(in srgb,var(--primary) 40%,transparent)}
.live .url{font-family:'Roboto Mono',monospace;font-size:15px;color:var(--primary);word-break:break-all;margin:6px 0 12px}
.res{display:grid;grid-template-columns:minmax(0,1fr) auto;gap:2px 10px;padding:10px 0;border-bottom:1px solid color-mix(in srgb,var(--outline-variant) 70%,transparent);font-size:13px}
.res:last-child{border-bottom:0}
.res small{grid-column:1/-1;font-family:'Roboto Mono',monospace;font-size:11.5px;color:var(--on-variant);overflow-wrap:anywhere}
.sum li{margin-bottom:6px}
"""

STEPS = [("signin", "Sign in"), ("identity", "Confirm the account"), ("cost", "Cost and reach"), ("deploy", "Deploy"), ("manage", "Manage")]


def main():
    return ('<div class="main">'
            # sign in
            '<sc-if value="{{ isSignin }}" hint-placeholder-val="{{ false }}">'
            '<h2>Sign in with the AWS command line</h2><p class="lead">The AWS command line opens AWS’s own sign-in page in your browser. Your password and code are typed only there.</p>'
            '<div class="okline"><span class="c">' + I("check", 14) + '</span>AWS CLI 2.27 found on this computer</div>'
            '<div class="colh">' + I("key", 14) + 'Profiles</div>'
            '<div class="prof on"><span class="radio"></span><span><b>default</b><small>single sign-on · ca-central-1</small></span><span class="pill">Signed out</span></div>'
            '<div class="prof"><span class="radio"></span><span><b>sandbox</b><small>single sign-on · us-east-1</small></span><span class="pill ok">Signed in</span></div>'
            '<div class="row" style="margin-top:14px;flex-wrap:wrap"><button class="btn p">' + I("open", 18) + 'Sign in in the browser</button><button class="btn o">' + I("plus", 18) + 'Set up a profile</button></div>'
            '<div class="note">' + I("lock", 16) + '<span>The sign-in stays in the AWS command line’s own cache. This app never reads, copies or logs it, and Sign out clears it.</span></div>'
            '</sc-if>'
            '<sc-if value="{{ isWaiting }}" hint-placeholder-val="{{ false }}">'
            '<div class="wait"><div class="ring"></div><b style="font-size:17px;font-weight:500">Finish signing in on AWS’s page</b>'
            '<div class="muted" style="font-size:13px;margin-top:4px">If AWS asks for a code, it should match:</div><div class="code">WQRT-XKCD</div>'
            '<div class="row" style="justify-content:center;flex-wrap:wrap"><button class="btn o">' + I("open", 18) + 'Open the page again</button><button class="btn g">Cancel</button></div>'
            '<div class="muted" style="font-size:12.5px;margin-top:12px">This updates by itself when the sign-in finishes · waiting 0:42</div></div>'
            '</sc-if>'
            # identity
            '<sc-if value="{{ isIdentity }}" hint-placeholder-val="{{ false }}">'
            '<h2>Is this the right account?</h2><p class="lead">Checked just now with a real identity call. Nothing has been created.</p>'
            '<div class="kv"><div class="k">Account</div><div class="v">4821 5530 0193</div><div class="k">Signed in as</div><div class="v">AWSReservedSSO_Admin/the-user</div><div class="k">Profile</div><div class="v">default</div><div class="k">Region</div><div class="v">ca-central-1 (Canada, Central)</div></div>'
            '<div class="row" style="margin-top:16px;flex-wrap:wrap"><button class="btn p">' + I("check", 18) + 'Yes, use this account</button><button class="btn o">Change the region</button><button class="btn g">Sign out</button></div>'
            '</sc-if>'
            # cost and reach
            '<sc-if value="{{ isCost }}" hint-placeholder-val="{{ false }}">'
            '<h2>What it creates and who can reach it</h2><p class="lead">{{ costLead }}</p>'
            '<div class="bill"><b>Billed to account 4821 5530 0193 while it runs</b><ul><sc-for list="{{ billed }}" as="x" hint-placeholder-count="4"><li>{{ x.t }}</li></sc-for></ul></div>'
            '<div class="reach"><div class="rc on"><b>Internal only</b>Reachable inside your AWS network, through a VPN or Tailscale. The default.</div><div class="rc warn"><b>Internet-facing</b>Anyone on the internet can open it. Choose this only on purpose; the app’s own sign-in stays on.</div></div>'
            '<div class="ck"><span class="ckb on">' + I("check", 14) + '</span><span>I understand these resources are created in my account and cost money until I remove them.</span></div>'
            '<div class="row" style="margin-top:16px;flex-wrap:wrap"><button class="btn p">' + I("rocket", 18) + 'Create and deploy</button><button class="btn g">Back</button></div>'
            '</sc-if>'
            # deploying / live
            '<sc-if value="{{ isDeploy }}" hint-placeholder-val="{{ false }}">'
            '<h2>{{ deployTitle }}</h2><p class="lead">Every resource is tagged monitoring-tools:site = harbour-cafe and recorded, so it can be updated or removed later.</p>'
            '<sc-for list="{{ stages }}" as="s" hint-placeholder-count="6"><div class="{{ s.cls }}"><span class="b"><svg class="i" width="14" height="14" aria-hidden="true"><use href="#i-{{ s.icon }}"></use></svg></span><span>{{ s.name }}</span><span class="t">{{ s.time }}</span></div></sc-for>'
            '<sc-if value="{{ isLive }}" hint-placeholder-val="{{ false }}"><div class="live" style="margin-top:14px"><span class="pill ok"><span class="dot live"></span>{{ liveNote }}</span><div class="url">{{ url }}</div>'
            '<div class="row" style="flex-wrap:wrap"><button class="btn p sm">' + I("open", 16) + 'Open</button><button class="btn o sm">' + I("copy", 16) + 'Copy link</button><button class="btn o sm">' + I("sync", 16) + 'Add the build workflow to the repository</button></div></div></sc-if>'
            '</sc-if>'
            # manage
            '<sc-if value="{{ isManage }}" hint-placeholder-val="{{ false }}">'
            '<h2>Created by this app</h2><p class="lead">Only what this app created and tagged. Resources it did not create are never shown, changed or removed.</p>'
            '<div class="card" style="padding:6px 18px"><sc-for list="{{ resources }}" as="r" hint-placeholder-count="6"><div class="res"><span>{{ r.name }}</span><span class="pill">{{ r.kind }}</span><small>{{ r.id }}</small></div></sc-for></div>'
            '<div class="row" style="margin-top:16px;flex-wrap:wrap"><button class="btn p">' + I("sync", 18) + 'Update to version 16</button><button class="btn d">' + I("close", 18) + 'Remove all of these…</button></div>'
            '<div class="note">' + I("warn", 16) + '<span>Remove names every resource above, asks for the two-key confirmation, then deletes them in order and checks each is gone. The container image repository is kept unless you tick it.</span></div>'
            '</sc-if>'
            '</div>')


def side():
    return ('<div class="side"><div class="colh">' + I("eye", 14) + 'The plan</div>'
            '<ol class="sum" style="margin:0;padding-left:18px;font-size:13px;line-height:19px"><sc-for list="{{ plan }}" as="p" hint-placeholder-count="5"><li>{{ p.t }}</li></sc-for></ol>'
            '<div class="colh" style="margin-top:20px">' + I("shield", 14) + 'Always</div>'
            '<ul style="margin:0;padding-left:18px;font-size:12.5px;line-height:18px;color:var(--on-variant)"><li>No key or password typed here, logged or saved</li><li>Internal unless you choose internet-facing</li><li>The link is shown only after it answers</li><li>Only resources it created, tagged and recorded</li></ul></div>')


def body():
    steps = ''.join('<div class="{{ st_%s }}"><span class="n">%d</span>%s</div>' % (k, i + 1, n) for i, (k, n) in enumerate(STEPS))
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board"><div class="bh"><span class="no">6</span><div><h1>Deploy to AWS</h1>'
            '<p>One guided wizard for both AWS targets: the site’s container behind a load balancer, and the appliance image as a machine image. Sign-in through the AWS command line’s own browser page, a real identity check to confirm, every billed resource and the reach chosen before anything is created, the link shown only after it answers, and a list of exactly what it created, with remove. Try the Tweaks: step and target.</p></div></div>'
            '<div class="win"><div class="tbar"><span class="logo">' + I("cloud", 18) + '</span><span class="tt">{{ winTitle }}</span><span class="chip">Version 15</span><span class="sp"></span>'
            '<span class="pill">' + I("shield", 14) + 'Only what it created</span><button class="ibtn" aria-label="Close">' + I("close", 20) + '</button></div>'
            '<div class="aw"><div class="steps">' + steps + '</div>' + main() + side() + '</div></div>'
            '<div class="ann">'
            '<div class="a"><span class="k">1</span><div><b>Signed in by AWS, never by this app</b><span>The command line opens AWS’s page; a real identity call shows the account, identity and region to confirm before anything happens.</span></div></div>'
            '<div class="a"><span class="k">2</span><div><b>Cost and reach are your call</b><span>Every billed resource is listed, internal is the default, internet-facing must be chosen, and the tick is required.</span></div></div>'
            '<div class="a"><span class="k">3</span><div><b>Proven, then manageable</b><span>The link appears only after a real request answers; everything created is tagged and listed for update and remove.</span></div></div>'
            '</div></div></div>')


SCRIPT = r"""
const ORDER = ["signin", "identity", "cost", "deploy", "manage"];
const STAGES = {
  fargate: ["Push the image to the container registry", "Create the security groups", "Create the load balancer and target group", "Create the Fargate service", "Wait for healthy targets", "The link answered"],
  image: ["Upload the appliance image to temporary storage", "Import it as a machine image", "Create the security group (port 8080 only)", "Launch the instance", "Wait for boot and health", "The link answered"]
};
const BILLED = {
  fargate: ["Application Load Balancer, internal", "1 Fargate task, 0.25 vCPU, 0.5 GB", "Container registry storage, about 60 MB", "Log group, 7 day retention"],
  image: ["EC2 instance t3.small", "EBS volume, 4 GB", "Machine image snapshot, about 700 MB", "Temporary storage mt-import-harbour-cafe-15, removed afterwards with your confirmation"]
};
const PLAN = {
  fargate: ["Sign in and confirm the account", "Push harbour-cafe:15 to the container registry, immutable", "Load balancer, target group with /health, listener", "Fargate service; tasks accept traffic only from the load balancer", "Show the link after it answers; add the build workflow"],
  image: ["Sign in and confirm the account", "Upload the appliance image to temporary storage you own", "Import it as a machine image", "Launch an instance; the security group opens only port 8080", "Show the link after it answers"]
};
const RES = [["harbour-cafe", "registry", "482155300193.dkr.ecr.ca-central-1.amazonaws.com/mt-site-harbour-cafe"], ["mt-harbour-cafe", "load balancer", "internal-mt-harbour-cafe-1842.ca-central-1.elb.amazonaws.com"], ["mt-harbour-cafe", "target group", "arn:aws:elasticloadbalancing:…:targetgroup/mt-harbour-cafe/7c1e"], ["mt-harbour-cafe-lb, mt-harbour-cafe-task", "security groups", "sg-0a91…, sg-0b27…"], ["mt-sites / harbour-cafe", "Fargate service", "arn:aws:ecs:ca-central-1:…:service/mt-sites/harbour-cafe"], ["/mt/harbour-cafe", "log group", "7 day retention"]];
class Component extends DCLogic {
  renderVals() {
    const p = this.props, step = p.step || "identity", target = p.target || "fargate";
    const phase = step === "waiting" ? "signin" : (step === "deploying" || step === "live") ? "deploy" : step;
    const idx = ORDER.indexOf(phase);
    const v = { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "" };
    ORDER.forEach((k, i) => v["st_" + k] = "st" + (i < idx ? " done" : i === idx ? " on" : ""));
    const doneN = step === "live" || step === "manage" ? 6 : 3;
    return Object.assign(v, {
      winTitle: target === "fargate" ? "Deploy harbour-cafe · AWS container service" : "Deploy harbour-cafe · AWS appliance image",
      isSignin: step === "signin", isWaiting: step === "waiting", isIdentity: step === "identity", isCost: step === "cost",
      isDeploy: step === "deploying" || step === "live", isLive: step === "live", isManage: step === "manage",
      costLead: target === "fargate" ? "The site’s container runs on Fargate behind an Application Load Balancer in the default network of ca-central-1." : "The appliance image becomes a machine image and an instance starts from it in ca-central-1.",
      billed: BILLED[target].map(t => ({ t })), plan: PLAN[target].map(t => ({ t })),
      deployTitle: step === "live" ? "Live and answering" : "Deploying",
      stages: STAGES[target].map((n, i) => ({ name: n, cls: "stg" + (i < doneN ? " done" : i === doneN ? " run" : ""), icon: i < doneN ? "check" : i === doneN ? "sync" : "chevron", time: i < doneN ? ["0:38", "0:04", "2:41", "0:12", "1:56", "0:01"][i] : i === doneN ? "running" : "" })),
      liveNote: target === "fargate" ? "Answered 200 through the load balancer" : "Booted · answered 200 on port 8080",
      url: target === "fargate" ? "http://internal-mt-harbour-cafe-1842.ca-central-1.elb.amazonaws.com" : "http://10.0.3.18:8080",
      resources: RES.map(r => ({ name: r[0], kind: r[1], id: r[2] }))
    });
  }
}
"""

PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"step":{"editor":"enum","options":["signin","waiting","identity","cost","deploying","live","manage"],"default":"cost"},"target":{"editor":"enum","options":["fargate","image"],"default":"fargate"},"$preview":{"width":1440,"height":1100}}'


def build(fonts):
    return page("Web studio · deploy to AWS", body(), PROPS, SCRIPT, CSS, fonts)
