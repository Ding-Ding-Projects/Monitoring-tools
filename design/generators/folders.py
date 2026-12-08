from common import page, sprite, icon as I

ICONS_USED = ["pages", "check", "warn", "sync", "history", "open", "close", "shield", "data", "rocket"]

CSS = r"""
.wrapc{display:grid;grid-template-columns:minmax(0,1.1fr) minmax(0,.9fr);gap:24px;align-items:start}
@media (max-width:1000px){.wrapc{grid-template-columns:minmax(0,1fr)}}
.lbl{font-size:12px;color:var(--on-variant);margin-top:10px}
.path{font-family:'Roboto Mono',monospace;font-size:12.5px;word-break:break-all;margin-top:2px}
.state{margin:12px 0;padding:10px 12px;border-radius:12px;display:flex;gap:10px;align-items:flex-start;font-size:13.5px;line-height:19px;animation:rise .4s cubic-bezier(.05,.7,.1,1) both}
.state.ok{background:color-mix(in srgb,var(--primary) 14%,transparent);color:var(--on-surface)}
.state.warn{background:var(--amber-wash);color:var(--on-amber-wash)}
.state.bad{background:var(--danger-wash);color:var(--on-danger-wash)}
.btns{display:flex;gap:8px;flex-wrap:wrap;margin-top:8px}
.bar{height:6px;border-radius:3px;background:var(--highest);overflow:hidden;margin:8px 0 4px}
.bar i{display:block;height:100%;border-radius:3px;background:linear-gradient(90deg,var(--primary),color-mix(in srgb,var(--primary) 50%,#fff),var(--primary));background-size:240px 100%;animation:shimmer 1.6s linear infinite}
.sub{font-size:15px;font-weight:500;margin:18px 0 2px}
.flow{display:flex;flex-direction:column;gap:10px}
.step{display:flex;gap:12px;align-items:flex-start;padding:12px 14px;border-radius:16px;background:var(--low);border:1px solid var(--outline-variant);font-size:13px;line-height:18px}
.step .n{width:24px;height:24px;border-radius:12px;background:var(--secondary-container);color:var(--on-secondary-container);font-size:12px;font-weight:600;display:flex;align-items:center;justify-content:center;flex:none}
.step b{display:block;font-weight:500;font-size:13.5px}
"""

def body():
    card = ('<div class="card">'
            '<p class="ct">Profile and save folders</p>'
            '<p class="cs">Where the app keeps its settings, history and scripts, and where it saves what it makes. The profile folder is kept in Git, so every change can be seen and restored.</p>'
            '<div class="lbl">Profile folder</div><div class="path">C:\\Users\\you\\AppData\\Local\\MonitoringTools</div>'
            '<div class="lbl">Default</div><div class="path">C:\\Users\\you\\AppData\\Local\\MonitoringTools</div>'
            '<sc-if value="{{ sIdle }}" hint-placeholder-val="{{ true }}"><div class="state ok">' + I("check", 18) + '<span>In use: the default folder.</span></div></sc-if>'
            '<sc-if value="{{ sChosen }}" hint-placeholder-val="{{ false }}"><div class="lbl">New folder</div><div class="path">D:\\Profiles\\MonitoringTools</div>'
            '<div class="btns"><button class="btn p sm">' + I("pages", 16) + 'Copy my profile there</button><button class="btn o sm">Start fresh there</button><button class="btn g sm">Cancel</button></div></sc-if>'
            '<sc-if value="{{ sCopying }}" hint-placeholder-val="{{ false }}"><div class="lbl">New folder</div><div class="path">D:\\Profiles\\MonitoringTools</div><div class="bar"><i style="width:62%"></i></div><div class="muted" style="font-size:12.5px">Copied and checked 812 of 1,304 files.</div><div class="btns"><button class="btn g sm">Cancel</button></div></sc-if>'
            '<sc-if value="{{ sReady }}" hint-placeholder-val="{{ false }}"><div class="lbl">Next start</div><div class="path">D:\\Profiles\\MonitoringTools</div><div class="state warn">' + I("sync", 18) + '<span>A new profile folder is ready. It is used from the next start; the current folder stays where it is.</span></div></sc-if>'
            '<sc-if value="{{ sRefused }}" hint-placeholder-val="{{ false }}"><div class="state bad">' + I("warn", 18) + '<span>That folder already holds other files. Choose an empty folder, or one that already holds a Monitoring Tools profile.</span></div></sc-if>'
            '<div class="btns"><button class="btn o sm">' + I("pages", 16) + 'Choose a profile folder…</button>'
            '<sc-if value="{{ sReady }}" hint-placeholder-val="{{ false }}"><button class="btn o sm">Use the default folder again</button><button class="btn p sm">' + I("sync", 16) + 'Restart now</button></sc-if>'
            '<button class="btn g sm">' + I("open", 16) + 'Open the profile folder</button></div>'
            '<div class="lbl" style="margin-top:14px">' + '' + 'Kept in Git: 48 saved versions. Caches, logs and downloads stay out.</div>'
            '<div class="btns"><button class="btn o sm">' + I("history", 16) + 'Save a version now</button></div>'
            '<div class="sub">Save folder</div><div class="lbl">Save folder</div><div class="path">C:\\Users\\you\\Pictures\\Monitoring Tools</div>'
            '<div class="btns"><button class="btn o sm">' + I("pages", 16) + 'Choose a save folder…</button><button class="btn g sm">Use the default save folder</button><button class="btn g sm">' + I("open", 16) + 'Open the save folder</button></div>'
            '</div>')
    flow = ('<div class="flow">'
            '<div class="step"><span class="n">1</span><div><b>A real folder picker</b>No typed path. The Windows picker opens and the choice is checked before anything happens.</div></div>'
            '<div class="step"><span class="n">2</span><div><b>Refused with the reason, nothing changed</b>The current folder, one inside or around it, a drive top, Windows or program folders, someone else\'s files, no write access or no room.</div></div>'
            '<div class="step"><span class="n">3</span><div><b>Copy, checked file by file</b>Every file is compared by size and SHA-256. Only then is the next start pointed at the new folder.</div></div>'
            '<div class="step"><span class="n">4</span><div><b>The old folder stays</b>Nothing is removed. Restart now, or keep working and switch at the next start.</div></div>'
            '<div class="step"><span class="n">5</span><div><b>Kept in Git</b>The profile is a Git repository with an ignore file for caches and logs; versions are saved in the background.</div></div>'
            '</div>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board"><div class="bh"><span class="no">1</span><div><h1>Profile and save folders</h1>'
            '<p>The Service page card for choosing where the app keeps its profile and where it saves files. Try the stage Tweak: idle, chosen, copying, ready to restart, refused.</p></div></div>'
            '<div class="wrapc">' + card + flow + '</div></div></div>')

SCRIPT = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, st = p.stage || "ready";
    return { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      sIdle: st === "idle", sChosen: st === "chosen", sCopying: st === "copying", sReady: st === "ready", sRefused: st === "refused" };
  }
}
"""

PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"stage":{"editor":"enum","options":["idle","chosen","copying","ready","refused"],"default":"ready"},"$preview":{"width":1440,"height":980}}'

def build(fonts):
    return page("Profile and save folders", body(), PROPS, SCRIPT, CSS, fonts)
