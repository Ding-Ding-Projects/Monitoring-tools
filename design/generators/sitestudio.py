"""The web studio on the project site: the same builder, in the browser, swapping one project file with the app."""
from common import page, sprite, icon as I
from inst import head, ANN

ICONS_USED = ["web", "undo", "redo", "desktop", "tablet", "phone", "play", "rocket", "search", "layers", "widgets", "pages", "section", "heading",
              "text", "image", "button", "nav", "card", "grid", "form", "chart", "check", "close", "warn", "open", "import", "copy", "data", "palette",
              "layout", "states", "responsive", "a11y", "advanced", "content", "docker", "server", "disc", "cloud", "lock", "shield", "drag", "bolt", "eye", "sync"]

CSS = r"""
.sitebar{height:56px;display:flex;align-items:center;gap:12px;padding:0 18px;background:var(--low);border-bottom:1px solid var(--outline-variant);flex-wrap:wrap}
.sitebar .nm{font-weight:600}
.sitebar .lnk{color:var(--on-variant);font-size:13.5px}
.sitebar .lnk.on{color:var(--primary);font-weight:500}
.stu{display:grid;grid-template-columns:240px minmax(0,1fr) 300px;min-height:600px}
@media (max-width:1180px){.stu{grid-template-columns:200px minmax(0,1fr) 260px}}
.pal{background:var(--low);border-right:1px solid var(--outline-variant);padding:12px 10px;display:flex;flex-direction:column;gap:10px}
.ptabs{display:flex;gap:4px;flex-wrap:wrap}
.tiles{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:6px}
.tile{border:1px solid var(--outline-variant);border-radius:12px;padding:8px 6px;display:flex;flex-direction:column;align-items:center;gap:4px;font-size:11.5px;color:var(--on-variant);cursor:grab}
.tile.drag{border-color:var(--sel);color:var(--sel);box-shadow:0 0 0 2px color-mix(in srgb,var(--sel) 30%,transparent)}
.canvas{background:var(--ground);padding:16px;display:flex;flex-direction:column;gap:10px;min-width:0}
.ctool{display:flex;align-items:center;gap:8px;flex-wrap:wrap}
.frame{background:#FBF8F3;color:#2B211A;border-radius:14px;box-shadow:var(--shadow);overflow:hidden;align-self:center;width:100%;max-width:760px;font-family:system-ui,sans-serif}
.frame.ph{max-width:390px}
.fnav{display:flex;align-items:center;gap:14px;padding:12px 18px;border-bottom:1px solid #E3D8CB;font-size:13px}
.fnav b{margin-right:auto}
.hero{padding:30px 22px;position:relative}
.hero h2{margin:0 0 8px;font-size:28px;line-height:1.15}
.hero p{margin:0 0 14px;font-size:13.5px;color:#5b4a3d}
.fbtn{display:inline-block;background:#C2410C;color:#fff;border-radius:999px;padding:9px 18px;font-size:13px;font-weight:600}
.selbox{outline:2px solid var(--sel);outline-offset:3px;border-radius:4px;position:relative}
.selbox::after{content:"Heading";position:absolute;top:-22px;left:-2px;background:var(--sel);color:#04122E;font:500 11px Roboto,sans-serif;padding:2px 6px;border-radius:4px}
.ins{position:relative;height:3px;background:var(--guide);border-radius:2px;margin:4px 22px}
.cards{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:10px;padding:0 22px 24px}
.frame.ph .cards{grid-template-columns:1fr}
.fcard{border:1px solid #E3D8CB;border-radius:12px;padding:10px;background:#fff;font-size:12px}
.insp{border-left:1px solid var(--outline-variant);background:var(--low);padding:12px 14px;display:flex;flex-direction:column;gap:10px}
.ichips{display:flex;gap:4px;flex-wrap:wrap}
.ichip{height:28px;padding:0 9px;border-radius:8px;border:1px solid var(--outline-variant);display:inline-flex;align-items:center;gap:5px;font-size:12px;color:var(--on-variant)}
.ichip.on{background:var(--secondary-container);color:var(--on-secondary-container);border-color:transparent}
.frow{display:flex;flex-direction:column;gap:4px}
.frow label{font-size:11.5px;color:var(--on-variant);display:flex;align-items:center;gap:6px}
.frow .inp{height:34px;font-size:12.5px}
.reset{margin-left:auto;font-size:11px;color:var(--primary)}
.dep{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}
.dt{border:1px solid var(--outline-variant);border-radius:16px;padding:12px 14px;display:flex;flex-direction:column;gap:6px}
.dt .h{display:flex;align-items:center;gap:8px;font-weight:500}
.note{font-size:12px;line-height:17px;color:var(--on-variant)}
.swap{display:grid;grid-template-columns:minmax(0,1fr) auto minmax(0,1fr);gap:14px;align-items:center}
.swap .end{border:1px solid var(--outline-variant);border-radius:16px;padding:14px;display:flex;flex-direction:column;gap:6px}
.arrow{color:var(--primary)}
"""


def board():
    tiles = ''.join('<div class="tile%s">%s%s</div>' % (' drag' if n == 'Card' else '', I(ic, 18), n) for ic, n in [
        ("section", "Section"), ("grid", "Grid"), ("heading", "Heading"), ("text", "Text"), ("image", "Image"), ("button", "Button"),
        ("nav", "Nav bar"), ("card", "Card"), ("form", "Form"), ("chart", "Chart")])
    chips = ''.join('<span class="ichip%s">%s%s</span>' % (' on' if n == 'Style' else '', I(ic, 14), n) for ic, n in [
        ("content", "Content"), ("layout", "Layout"), ("palette", "Style"), ("states", "States"), ("responsive", "Responsive"), ("data", "Data"), ("bolt", "Actions"), ("a11y", "Access"), ("advanced", "Advanced")])
    fields = ''.join('<div class="frow"><label>%s%s<span class="reset">Reset</span></label><div class="inp">%s</div></div>' % (
        ('<span class="ov" style="width:7px;height:7px;border-radius:4px;background:var(--sel);display:inline-block"></span>' if ov else ''), l, v) for l, v, ov in [
        ("Text size", "40px", False), ("Text size on phones", "30px", True), ("Weight", "700", False), ("Text colour", "var(--ink)", False), ("Line height", "1.15", False)])
    editing = ('<div class="stu"><div class="pal"><div class="ptabs"><span class="ichip on">' + I("widgets", 14) + 'Elements</span><span class="ichip">' + I("layers", 14) + 'Layers</span><span class="ichip">' + I("pages", 14) + 'Pages</span></div>'
               '<div class="inp">' + I("search", 14) + 'Find an element</div><div class="tiles">' + tiles + '</div><div class="note">Drag onto the page or the layers; Enter adds the focused one where the selection is.</div></div>'
               '<div class="canvas"><div class="ctool"><div class="seg"><button class="{{ bpDesk }}">' + I("desktop", 16) + 'Desktop</button><button>' + I("tablet", 16) + 'Tablet</button><button class="{{ bpPhone }}">' + I("phone", 16) + 'Phone</button></div>'
               '<span class="sp"></span><button class="ibtn sm" aria-label="Undo">' + I("undo", 16) + '</button><button class="ibtn sm" aria-label="Redo">' + I("redo", 16) + '</button><button class="btn sm o">' + I("eye", 16) + 'Preview</button></div>'
               '<div class="frame {{ frameCls }}"><div class="fnav"><b>Harbour Café</b><span>Menu</span><span>Visit</span></div><div class="hero"><h2 class="selbox">Fresh bread, slow coffee, right on the water.</h2><p>Open every day from seven.</p><span class="fbtn">Book a table</span></div>'
               '<div class="ins"></div><div class="cards"><div class="fcard"><b>Cardamom bun</b><br>Baked at six</div><div class="fcard"><b>Iced oat latte</b><br>House blend</div><div class="fcard"><b>Rye loaf</b><br>Sourdough</div></div></div>'
               '<div class="note" style="align-self:center">Saved in this browser · version 7</div></div>'
               '<div class="insp"><div class="row"><span class="logo" style="width:26px;height:26px;border-radius:8px">' + I("heading", 15) + '</span><b>Heading</b><span class="sp"></span><span class="pill sel">e3b1ef19</span></div>'
               '<div class="ichips">' + chips + '</div>' + fields + '</div></div>')
    deploy = ('<div class="wbody" style="padding:18px 20px;display:flex;flex-direction:column;gap:14px"><div class="row"><span class="tt" style="font-size:16px">Deploy Harbour Café</span><span class="sp"></span><span class="pill">' + I("lock", 12) + 'Nothing is uploaded from this page</span></div>'
              '<div class="dep">' + ''.join('<div class="dt"><div class="h">%s%s<span class="sp"></span><span class="pill %s">%s</span></div><div class="note">%s</div><div class="row" style="flex-wrap:wrap">%s</div></div>' % (I(ic, 18), n, pc, p, d, b) for ic, n, pc, p, d, b in [
                  ("import", "Download the site", "ok", "Works here", "The generated project as a zip: pages, stylesheet, Dockerfile, Compose file and the project file. Run it anywhere with Docker.", '<button class="btn sm p">' + I("import", 16) + 'Download the zip</button>'),
                  ("docker", "This computer", "warn", "Needs the app", "A web page cannot run Docker. Monitoring Tools builds, starts and checks it, then gives the address.", '<button class="btn sm o">' + I("open", 16) + 'Open in Monitoring Tools</button>'),
                  ("server", "Your own server", "warn", "Needs the app", "Deploying over SSH with your key needs the app, which keeps the key on your computer.", '<button class="btn sm o">' + I("open", 16) + 'Open in Monitoring Tools</button>'),
                  ("disc", "Appliance image", "warn", "Needs the app", "Building and boot-testing the image needs Docker and the app.", '<button class="btn sm o">' + I("open", 16) + 'Open in Monitoring Tools</button>'),
                  ("cloud", "AWS", "warn", "Needs the app", "Signing in to AWS and creating billed resources is done in the app, with the cost shown first.", '<button class="btn sm o">' + I("open", 16) + 'Open in Monitoring Tools</button>')]) + '</div>'
              '<div class="note">Open in Monitoring Tools downloads the project file and opens the app’s web studio on it; if the app is not installed, the project file is still saved for later.</div></div>')
    swap = ('<div class="wbody" style="padding:18px 20px;display:flex;flex-direction:column;gap:14px"><div class="swap"><div class="end"><b>' + I("web", 16) + ' This page</b><span class="note">Projects kept in this browser. Export writes site.project.json.</span><button class="btn sm o">' + I("import", 16) + 'Export the project file</button></div>'
            '<span class="arrow">' + I("sync", 28) + '</span><div class="end"><b>' + I("desktop", 16) + ' Monitoring Tools</b><span class="note">The web studio opens the same file, with every element, setting, page, collection and token.</span><button class="btn sm o">' + I("open", 16) + 'Import a project file</button></div></div>'
            '<div class="banner">' + I("check", 20) + '<div class="sp"><div class="bt" style="font-size:13.5px">The same project file both ways</div><div class="bs">A site started here opens unchanged in the app, and a site from the app opens here. Import also takes an existing HTML page: what it can read becomes elements, the rest stays as a code embed, listed by name.</div></div></div></div>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(1, "The web studio on the project site",
                                         "The project site carries the real builder, running in this browser: the same element library, drag and drop, layers, inspector with every section, pages, preview and generated project. Projects swap one file with the app. Deployments a web page cannot run open in the app, and say so. Try the Tweaks: state.") +
            '<div class="win"><div class="sitebar"><span class="logo">' + I("web", 18) + '</span><span class="nm">Monitoring Tools</span><span class="lnk">Docs</span><span class="lnk on">Web studio</span><span class="lnk">quicktype</span><span class="lnk">Base64</span><span class="sp"></span>'
            '<button class="btn sm o">' + I("import", 16) + 'Import</button><button class="btn sm o">' + I("copy", 16) + 'Export</button><button class="btn sm p">' + I("rocket", 16) + 'Deploy</button></div>'
            '<sc-if value="{{ isEdit }}" hint-placeholder-val="{{ true }}">' + editing + '</sc-if>'
            '<sc-if value="{{ isDeploy }}" hint-placeholder-val="{{ false }}">' + deploy + '</sc-if>'
            '<sc-if value="{{ isSwap }}" hint-placeholder-val="{{ false }}">' + swap + '</sc-if></div>' +
            ANN([("The builder itself, not a tour of it", "Every element is placed, nested, restyled per element and per width, bound to data and given an action, here in the page."),
                 ("One project file", "Export and import the very file the app opens, so work moves between the page and the app without loss."),
                 ("Honest about deploying", "Download works here; Docker, SSH, the appliance image and AWS need the app, and each says so with the way there.")]) +
            '</div></div>')


SCRIPT = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, s = p.state || "editing";
    return { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      isEdit: s === "editing" || s === "phone", isDeploy: s === "deploy", isSwap: s === "swap",
      bpDesk: s === "phone" ? "" : "on", bpPhone: s === "phone" ? "on" : "", frameCls: s === "phone" ? "ph" : "" };
  }
}
"""
PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"state":{"editor":"enum","options":["editing","phone","deploy","swap"],"default":"editing"},"$preview":{"width":1440,"height":960}}'


def build(fonts):
    return page("The web studio on the project site", board(), PROPS, SCRIPT, CSS, fonts)
