from common import page, sprite, icon as I

ICONS_USED = ["web", "data", "table", "plus", "search", "palette", "font", "desktop", "tablet", "phone", "widgets", "layers", "pages", "tune",
              "rocket", "import", "code", "check", "sync", "play", "history", "chevron", "down", "image", "bolt", "form"]

CSS = r"""
.g2{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:20px;align-items:start}
@media (max-width:1000px){.g2{grid-template-columns:minmax(0,1fr)}}
.tbl{width:100%;border-collapse:separate;border-spacing:0;font-size:13px}
.tbl th{text-align:left;font-weight:500;font-size:12px;color:var(--on-variant);padding:8px 10px;border-bottom:1px solid var(--outline-variant)}
.tbl td{padding:9px 10px;border-bottom:1px solid color-mix(in srgb,var(--outline-variant) 60%,transparent)}
.tbl tr.sel td{background:color-mix(in srgb,var(--sel) 12%,transparent)}
.thumb{display:block;width:34px;height:26px;border-radius:6px;background:linear-gradient(135deg,#F3DFC6,#C27E4A)}
.tok{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:10px}
.tk{border-radius:14px;border:1px solid var(--outline-variant);overflow:hidden;background:var(--low)}
.tk i{display:block;height:46px}
.tk span{display:block;padding:6px 8px;font-size:11.5px}
.tk small{display:block;padding:0 8px 7px;font-family:'Roboto Mono',monospace;font-size:10.5px;color:var(--on-variant)}
.scale{display:flex;flex-direction:column;gap:6px;margin-top:14px}
.scale div{display:flex;align-items:baseline;gap:12px;border-bottom:1px dashed var(--outline-variant);padding-bottom:6px}
.scale small{width:76px;flex:none;font-family:'Roboto Mono',monospace;font-size:11px;color:var(--on-variant)}
.devs{display:flex;gap:18px;align-items:flex-end;justify-content:center;flex-wrap:wrap;padding:8px 0}
.dev{border-radius:14px;border:6px solid var(--highest);background:#FBF8F3;color:#2B211A;overflow:hidden;box-shadow:var(--shadow);animation:rise .5s cubic-bezier(.05,.7,.1,1) both}
.dev .n{height:22px;border-bottom:1px solid #EAE2D6;display:flex;align-items:center;gap:6px;padding:0 8px;font-size:8px;font-weight:700}
.dev .n i{width:10px;height:10px;border-radius:3px;background:#C2410C}
.dev h5{margin:10px 10px 6px;font-size:13px;line-height:15px}
.dev .ln{height:5px;border-radius:3px;background:#E3D8CB;margin:4px 10px}
.dev .cta{display:inline-block;margin:8px 10px;height:16px;width:62px;border-radius:8px;background:#C2410C}
.dev .ph{height:60px;margin:8px 10px;border-radius:8px;background:linear-gradient(135deg,#E9C9A1,#C27E4A 60%,#7A3E1D)}
.dev .cards{display:grid;gap:6px;margin:8px 10px 12px}
.dev .cards span{height:34px;border-radius:6px;background:#F1E7DA}
.cap2{text-align:center;font-size:11.5px;color:var(--on-variant);margin-top:8px}
.narrow{display:flex;gap:20px;flex-wrap:wrap;align-items:flex-start}
.nw{border:1px solid var(--outline-variant);border-radius:18px;overflow:hidden;background:var(--surface);box-shadow:var(--shadow);display:flex;flex-direction:column}
.nw .tb{height:48px;display:flex;align-items:center;gap:8px;padding:0 8px 0 12px;background:var(--low);border-bottom:1px solid var(--outline-variant);font-size:13px;font-weight:500}
.nw .cv2{flex:1;background:var(--ground);padding:14px;display:flex;justify-content:center}
.nw .mini{width:100%;background:#FBF8F3;border-radius:6px;min-height:150px;position:relative;padding:10px}
.nw .mini .sel{position:absolute;left:18px;top:62px;width:84px;height:24px;border-radius:12px;outline:2px solid var(--sel);outline-offset:3px;background:#C2410C}
.nw .bt{height:56px;display:flex;border-top:1px solid var(--outline-variant);background:var(--low)}
.nw .bt span{flex:1;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:2px;font-size:11px;color:var(--on-variant)}
.nw .bt span.on{color:var(--primary)}
.sheet{border-top:1px solid var(--outline-variant);background:var(--container);padding:10px 12px;border-radius:16px 16px 0 0;animation:rise .4s cubic-bezier(.05,.7,.1,1) both}
.sheet .grab{width:32px;height:4px;border-radius:2px;background:var(--outline);margin:0 auto 8px}
.mo{display:grid;grid-template-columns:minmax(0,1.3fr) 110px minmax(0,1fr);gap:10px;font-size:12.5px;padding:8px 0;border-bottom:1px solid color-mix(in srgb,var(--outline-variant) 60%,transparent);align-items:center}
.mo b{font-weight:500}
.mo .t{font-family:'Roboto Mono',monospace;font-size:11.5px;color:var(--on-variant)}
.src{display:flex;gap:8px;flex-wrap:wrap;margin-bottom:12px}
"""

def body():
    data_card = ('<div class="card"><div class="row"><div><p class="ct">Data: collections, sources and forms</p><p class="cs">Elements bind to fields; the canvas and Preview show the real rows.</p></div></div>'
                 '<div class="src"><span class="chip on">' + I("table", 14) + 'Menu items · 24</span><span class="chip">' + I("form", 14) + 'Bookings · 312 submissions</span><span class="chip">' + I("data", 14) + 'Site settings</span><button class="chip">' + I("plus", 14) + 'Add a source</button></div>'
                 '<div class="row" style="margin-bottom:8px;flex-wrap:wrap"><span class="pill">JSON file</span><span class="pill">REST · GET /api/menu</span><span class="pill">Database container · Postgres</span><span class="sp"></span><span class="muted" style="font-size:12px">Edits save to version 15</span></div>'
                 '<table class="tbl"><thead><tr><th>Photo</th><th>Name</th><th>Price</th><th>Category</th><th>Available</th></tr></thead><tbody>'
                 '<tr><td><span class="thumb"></span></td><td>Cardamom bun</td><td class="mono">4.50</td><td>Pastry</td><td><span class="sw on"></span></td></tr>'
                 '<tr class="sel"><td><span class="thumb"></span></td><td>Harbour breakfast</td><td class="mono">14.00</td><td>Breakfast</td><td><span class="sw on"></span></td></tr>'
                 '<tr><td><span class="thumb"></span></td><td>Iced oat latte</td><td class="mono">5.25</td><td>Drinks</td><td><span class="sw on"></span></td></tr>'
                 '<tr><td><span class="thumb"></span></td><td>Rye sourdough</td><td class="mono">7.00</td><td>Bread</td><td><span class="sw"></span></td></tr>'
                 '</tbody></table>'
                 '<div class="row muted" style="margin-top:10px;font-size:12px;gap:6px">' + I("bolt", 14) + 'The “This week” grid repeats one Card per row where Available is on.</div></div>')
    theme_card = ('<div class="card"><p class="ct">Theme and design tokens</p><p class="cs">Every colour, size and radius in the inspector can point at a token. Change the token, every element follows.</p>'
                  '<div class="tok">'
                  '<div class="tk"><i style="background:#C2410C"></i><span>Brand</span><small>#C2410C</small></div>'
                  '<div class="tk"><i style="background:#2B211A"></i><span>Ink</span><small>#2B211A</small></div>'
                  '<div class="tk"><i style="background:#FBF8F3"></i><span>Paper</span><small>#FBF8F3</small></div>'
                  '<div class="tk"><i style="background:#E3D8CB"></i><span>Line</span><small>#E3D8CB</small></div></div>'
                  '<div class="scale"><div><small>Display 34</small><span style="font-size:26px;font-weight:700">Fresh bread</span></div>'
                  '<div><small>Title 20</small><span style="font-size:18px;font-weight:700">This week</span></div>'
                  '<div><small>Body 14</small><span style="font-size:14px">Open every day from 7.</span></div>'
                  '<div><small>Radius</small><span class="row"><span class="pill">8</span><span class="pill">12</span><span class="pill">20</span><span class="pill">full</span></span></div></div>'
                  '<div class="row" style="margin-top:12px;flex-wrap:wrap"><span class="chip on">' + I("palette", 14) + 'Material 3 default</span><span class="chip">Light</span><span class="chip">Dark</span><button class="chip">' + I("import", 14) + 'Import tokens</button></div></div>')
    def dev(w, h, cols, label, icn):
        cards = ''.join('<span></span>' for _ in range(cols * 2))
        return ('<div><div class="dev" style="width:%dpx;height:%dpx"><div class="n"><i></i>Harbour Café</div><div class="ph"></div><h5>Fresh bread, slow coffee.</h5><div class="ln"></div><div class="ln" style="width:60%%"></div><span class="cta"></span>'
                '<div class="cards" style="grid-template-columns:repeat(%d,minmax(0,1fr))">%s</div></div><div class="cap2">%s %s</div></div>') % (w, h, cols, cards, I(icn, 14), label)
    preview_card = ('<div class="card"><div class="row"><div><p class="ct">Preview at every width</p><p class="cs">Live, with real data, in light and dark. Full-window preview opens with the play button.</p></div><span class="sp"></span><button class="btn o sm">' + I("play", 16) + 'Full window</button></div>'
                    '<div class="devs">' + dev(256, 220, 3, "Desktop 1280", "desktop") + dev(150, 220, 2, "Tablet 768", "tablet") + dev(96, 220, 1, "Phone 390", "phone") + '</div></div>')
    code_card = ('<div class="card"><p class="ct">A clean project, not a locked runtime</p><p class="cs">The generated web app is readable source with its own Dockerfile and Compose file. Export it any time.</p>'
                 '<div class="log" style="height:auto;border-radius:14px;background:#0B100E;color:#C9D6CF;font-family:\'Roboto Mono\',monospace;font-size:11.5px;line-height:18px;padding:12px 14px;border:1px solid var(--outline-variant)">'
                 '<div>harbour-cafe/</div><div>├─ site.project.json   <span style="color:#7F8C86">versioned project</span></div><div>├─ src/pages/  home.html  menu.html  reservations.html</div>'
                 '<div>├─ src/components/  card.js  booking-form.js</div><div>├─ data/menu-items.json</div><div>├─ Dockerfile</div><div>└─ compose.yaml</div></div>'
                 '<div class="row" style="margin-top:12px;flex-wrap:wrap"><button class="btn o sm">' + I("code", 16) + 'Show source</button><button class="btn o sm">' + I("import", 16) + 'Export bundle</button><button class="btn g sm">' + I("history", 16) + 'Compare with version 14</button></div></div>')
    narrow = ('<div class="card"><p class="ct">Narrow windows: nothing removed, panels become sheets</p><p class="cs">At 720 px the side panels dock as tabs; at 390 px the canvas keeps the screen and Elements, Layers and Inspector slide up as sheets.</p>'
              '<div class="narrow">'
              '<div class="nw" style="width:340px;height:330px"><div class="tb"><span class="logo" style="width:26px;height:26px">' + I("web", 14) + '</span>720 px<span class="sp"></span><button class="ibtn sm" aria-label="Preview">' + I("play", 16) + '</button><button class="btn p sm" style="padding:0 12px">' + I("rocket", 14) + 'Deploy</button></div>'
              '<div class="cv2"><div class="mini"><div style="height:10px;width:60%;background:#E3D8CB;border-radius:5px"></div><div style="height:6px;width:80%;background:#EDE4D8;border-radius:3px;margin-top:8px"></div><span class="sel"></span></div></div>'
              '<div class="bt"><span>' + I("widgets", 18) + 'Elements</span><span>' + I("layers", 18) + 'Layers</span><span class="on">' + I("tune", 18) + 'Inspector</span><span>' + I("pages", 18) + 'Pages</span></div></div>'
              '<div class="nw" style="width:200px;height:400px"><div class="tb">' + I("web", 16) + '390 px</div>'
              '<div class="cv2" style="padding:10px"><div class="mini" style="min-height:120px"><span class="sel" style="left:12px;top:40px;width:64px"></span></div></div>'
              '<div class="sheet"><div class="grab"></div><div style="font-size:12px;font-weight:500;margin-bottom:6px">Button · Book a table</div><div class="inp" style="height:34px;font-size:12px">Book a table</div><div class="row" style="margin-top:8px;gap:4px;flex-wrap:wrap"><span class="chip on" style="height:26px;font-size:11px">Content</span><span class="chip" style="height:26px;font-size:11px">Style</span><span class="chip" style="height:26px;font-size:11px">More</span></div></div>'
              '<div class="bt" style="height:52px"><span>' + I("widgets", 16) + 'Add</span><span>' + I("layers", 16) + 'Layers</span><span class="on">' + I("tune", 16) + 'Edit</span></div></div>'
              '</div></div>')
    motion = ('<div class="card"><p class="ct">Motion and its reduced end state</p><p class="cs">The motion Tweak, the app’s Reduce motion setting and the Windows animation setting each stop all of it.</p>'
              '<div class="mo"><b>Drag lift</b><span class="t">180 ms spring</span><span class="muted">tile shown dashed, no float</span></div>'
              '<div class="mo"><b>Insertion line</b><span class="t">1 s pulse</span><span class="muted">solid line</span></div>'
              '<div class="mo"><b>Selection tag</b><span class="t">300 ms pop</span><span class="muted">tag shown in place</span></div>'
              '<div class="mo"><b>Inspector section</b><span class="t">320 ms slide</span><span class="muted">section shown in place</span></div>'
              '<div class="mo"><b>Deploy stage tick</b><span class="t">350 ms pop</span><span class="muted">tick shown</span></div>'
              '<div class="mo" style="border-bottom:0"><b>Live dot</b><span class="t">2.4 s breathe</span><span class="muted">still dot, word “Live” stays</span></div></div>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board"><div class="bh"><span class="no">3</span><div><h1>Data, theme, preview, code and narrow windows</h1>'
            '<p>The rest of the studio around the canvas: collections and forms that elements bind to, theme tokens, preview at three widths, the generated project, how the studio folds at 720 and 390 px, and every motion with its reduced end state.</p></div></div>'
            '<div class="g2">' + data_card + theme_card + preview_card + code_card + narrow + motion + '</div></div></div>')

SCRIPT = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props;
    return { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "" };
  }
}
"""

PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"$preview":{"width":1440,"height":1640}}'

def build(fonts):
    return page("Web studio · data, theme, preview and narrow", body(), PROPS, SCRIPT, CSS, fonts)
