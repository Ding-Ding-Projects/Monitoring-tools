from common import page, sprite, icon as I

ICONS_USED = ["web", "undo", "redo", "desktop", "tablet", "phone", "play", "rocket", "search", "layers", "widgets", "pages", "section",
              "container", "stack", "grid", "columns", "heading", "text", "rich", "image", "video", "star", "button", "link", "nav", "menu",
              "footer", "card", "list", "table", "tabs", "accordion", "carousel", "gallery", "form", "input", "select", "checkbox", "switch",
              "chart", "map", "code", "price", "quote", "space", "drag", "eye", "lock", "chevron", "down", "plus", "close", "bolt", "data",
              "a11y", "palette", "layout", "states", "responsive", "advanced", "content", "history", "check", "link", "tune", "font", "shadow"]

CSS = r"""
.studio{display:flex;flex-wrap:wrap;min-height:860px;background:var(--surface)}
@media (min-width:1100px){.studio{height:880px;flex-wrap:nowrap}.studio .lp,.studio .rp,.studio .cv{min-height:0}}
.lp{flex:0 1 268px;min-width:240px;border-right:1px solid var(--outline-variant);background:var(--low);display:flex;flex-direction:column}
.cv{flex:999 1 520px;min-width:0;background:var(--ground);position:relative;display:flex;flex-direction:column}
.rp{flex:1 1 312px;max-width:360px;min-width:280px;border-left:1px solid var(--outline-variant);background:var(--low);display:flex;flex-direction:column}
.ptabs{display:flex;gap:4px;padding:8px 8px 0;border-bottom:1px solid var(--outline-variant)}
.ptab{flex:1;height:40px;display:inline-flex;align-items:center;justify-content:center;gap:6px;font-size:13px;font-weight:500;color:var(--on-variant);border-radius:12px 12px 0 0;position:relative}
.ptab.on{color:var(--primary)}
.ptab.on::after{content:"";position:absolute;left:14px;right:14px;bottom:0;height:3px;border-radius:3px 3px 0 0;background:var(--primary);animation:grow .3s cubic-bezier(.05,.7,.1,1)}
.psearch{margin:12px 12px 4px;height:40px;border-radius:20px;background:var(--high);display:flex;align-items:center;gap:8px;padding:0 6px 0 14px;font-size:13px;color:var(--on-variant)}
.psearch .rx{margin-left:auto;display:flex;gap:2px}
.psearch .rx span{height:28px;min-width:28px;padding:0 6px;border-radius:14px;display:inline-flex;align-items:center;justify-content:center;font-family:'Roboto Mono',monospace;font-size:11px}
.cat{padding:10px 12px 2px;font-size:11.5px;font-weight:500;letter-spacing:.4px;text-transform:uppercase;color:var(--on-variant);display:flex;align-items:center;gap:6px}
.tiles{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:6px;padding:4px 12px 6px}
.tile{height:64px;border-radius:12px;background:var(--container);border:1px solid var(--outline-variant);display:flex;flex-direction:column;align-items:center;justify-content:center;gap:5px;font-size:11.5px;color:var(--on-surface);text-align:center;line-height:1.15;padding:0 4px;cursor:grab;transition:transform .25s cubic-bezier(.34,1.56,.64,1),border-color .2s,background-color .2s}
.tile:hover{border-color:var(--primary);transform:translateY(-1px)}
.tile .i{color:var(--primary)}
.tile.lift{opacity:.35;border-style:dashed}
.tile.saved{background:color-mix(in srgb,var(--primary) 10%,var(--container))}
.scroll{overflow:auto;flex:1;min-height:0}
.lrow{height:32px;display:flex;align-items:center;gap:6px;padding:0 8px;margin:0 8px;border-radius:10px;font-size:13px;color:var(--on-surface);width:calc(100% - 16px);text-align:left}
.lrow:hover{background:color-mix(in srgb,var(--on-variant) 8%,transparent)}
.lrow.on{background:color-mix(in srgb,var(--sel) 20%,transparent);color:var(--on-surface);box-shadow:inset 0 0 0 1px var(--sel)}
.lrow .tg{color:var(--on-variant);font-size:11px;font-family:'Roboto Mono',monospace;margin-left:auto}
.lrow .act{display:flex;gap:2px;color:var(--on-variant);opacity:.7}
.lrow.drop{box-shadow:inset 0 -2px 0 var(--sel)}
.cvbar{height:44px;display:flex;align-items:center;gap:10px;padding:0 14px;border-bottom:1px solid var(--outline-variant);background:color-mix(in srgb,var(--low) 70%,transparent);font-size:12.5px;color:var(--on-variant);flex-wrap:wrap}
.bc{display:flex;align-items:center;gap:4px;font-size:12.5px}
.bc b{color:var(--on-surface);font-weight:500}
.stage{flex:1;overflow-y:auto;overflow-x:hidden;padding:28px 28px 40px;display:flex;justify-content:center;align-items:flex-start;position:relative}
.ruler{position:absolute;left:0;right:0;top:0;height:18px;background:repeating-linear-gradient(90deg,var(--outline-variant) 0 1px,transparent 1px 40px);opacity:.5}
.site{width:100%;max-width:780px;background:#FBF8F3;color:#2B211A;border-radius:6px;box-shadow:var(--shadow);font-family:'Roboto',sans-serif;position:relative;overflow:visible}
.snav{display:flex;align-items:center;gap:22px;padding:16px 28px;border-bottom:1px solid #EAE2D6;font-size:13px}
.snav .brand{font-weight:700;font-size:16px;letter-spacing:.2px;margin-right:auto;display:flex;align-items:center;gap:8px}
.snav .brand i{width:22px;height:22px;border-radius:7px;background:#C2410C;display:inline-block}
.hero{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:28px;padding:40px 28px 36px;align-items:center}
.hero h2{margin:0;font-size:34px;line-height:40px;font-weight:700;letter-spacing:-.4px}
.hero p{margin:12px 0 20px;font-size:14px;line-height:21px;color:#5C4B3D}
.hero .ph{height:200px;border-radius:14px;background:linear-gradient(135deg,#E9C9A1,#C27E4A 60%,#7A3E1D);position:relative;overflow:hidden}
.hero .ph::after{content:"";position:absolute;inset:auto 18px 18px auto;width:84px;height:84px;border-radius:42px;background:rgba(255,255,255,.25)}
.sbtns{display:flex;gap:10px;flex-wrap:wrap}
.sb{height:40px;padding:0 20px;border-radius:20px;display:inline-flex;align-items:center;font-weight:600;font-size:13.5px;position:relative}
.sb.pri{background:#C2410C;color:#fff}
.sb.sec{border:1px solid #C9B8A6;color:#2B211A}
.selbox{position:relative}
.selbox.on{outline:2px solid var(--sel);outline-offset:4px;border-radius:22px}
.selbox.on .hd{position:absolute;width:8px;height:8px;background:#fff;border:2px solid var(--sel);border-radius:2px}
.tag{position:absolute;left:-6px;top:calc(100% + 12px);height:22px;padding:0 8px;border-radius:6px;background:var(--sel);color:#0B1B33;font-size:11px;font-weight:600;display:inline-flex;align-items:center;gap:4px;white-space:nowrap;animation:pop .3s cubic-bezier(.34,1.56,.64,1)}
.meas{position:absolute;display:flex;align-items:center;justify-content:center;color:var(--guide);font-size:10.5px;font-weight:600;font-family:'Roboto Mono',monospace}
.meas.h{height:12px;border-left:1px solid var(--guide);border-right:1px solid var(--guide)}
.meas.h::before{content:"";position:absolute;left:0;right:0;top:50%;border-top:1px solid var(--guide)}
.meas.h span{position:relative;background:#FBF8F3;padding:0 3px}
.smenu{padding:8px 28px 32px}
.smenu h3{margin:0 0 14px;font-size:20px;font-weight:700}
.sgrid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:16px;position:relative}
.sc{border:1px solid #EAE2D6;border-radius:12px;padding:12px;background:#fff}
.sc .im{height:70px;border-radius:8px;background:linear-gradient(135deg,#F3DFC6,#D9A877)}
.sc b{display:block;margin-top:10px;font-size:13.5px}
.sc span{font-size:12px;color:#7A6A5B}
.ins{position:absolute;top:-10px;bottom:-10px;right:-10px;width:3px;border-radius:2px;background:var(--sel);box-shadow:0 0 0 4px color-mix(in srgb,var(--sel) 25%,transparent);animation:blink 1s infinite}
.inslabel{position:absolute;right:-12px;top:-40px;height:24px;padding:0 10px;border-radius:12px;background:var(--sel);color:#0B1B33;font-size:11.5px;font-weight:600;display:inline-flex;align-items:center;gap:6px;white-space:nowrap}
.ghost{position:absolute;right:96px;top:600px;width:168px;padding:12px;border-radius:14px;background:var(--high);border:1px solid var(--sel);box-shadow:0 24px 50px rgba(0,0,0,.45);display:flex;align-items:center;gap:10px;font-size:13px;font-weight:500;animation:float 2.4s ease-in-out infinite;z-index:3}
.ghost .i{color:var(--sel)}
.snapv{position:absolute;top:0;bottom:0;width:0;border-left:1px dashed var(--guide)}
.ifoot{border-top:1px solid #EAE2D6;padding:16px 28px;font-size:12px;color:#7A6A5B;display:flex;gap:18px}
.ihead{padding:14px 16px 10px;display:flex;align-items:center;gap:10px;border-bottom:1px solid var(--outline-variant)}
.ihead .ic{width:36px;height:36px;border-radius:10px;background:color-mix(in srgb,var(--sel) 22%,transparent);color:var(--sel);display:flex;align-items:center;justify-content:center}
.ihead b{display:block;font-size:15px;font-weight:500}
.ihead small{display:block;font-size:11.5px;color:var(--on-variant);font-family:'Roboto Mono',monospace}
.itabs{display:flex;gap:4px;padding:8px 10px;overflow-x:auto;border-bottom:1px solid var(--outline-variant);flex-wrap:wrap}
.itab{height:30px;padding:0 10px;border-radius:15px;display:inline-flex;align-items:center;gap:5px;font-size:12px;font-weight:500;color:var(--on-variant);border:1px solid var(--outline-variant);white-space:nowrap}
.itab.on{background:var(--secondary-container);color:var(--on-secondary-container);border-color:transparent}
.isec{padding:14px 16px;display:flex;flex-direction:column;gap:12px;animation:slidein .32s cubic-bezier(.05,.7,.1,1)}
.isec h4{margin:0;font-size:12px;font-weight:500;letter-spacing:.4px;text-transform:uppercase;color:var(--on-variant);display:flex;align-items:center;gap:6px}
.two{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:10px}
.sws{width:22px;height:22px;border-radius:6px;flex:none;border:1px solid rgba(0,0,0,.2)}
.slider{height:4px;border-radius:2px;background:var(--highest);position:relative;flex:1}
.slider i{position:absolute;left:0;top:0;bottom:0;border-radius:2px;background:var(--primary)}
.slider b{position:absolute;top:50%;width:16px;height:16px;border-radius:8px;background:var(--primary);transform:translate(-50%,-50%)}
.box4{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:6px}
.box4 .inp{height:34px;padding:0 8px;justify-content:center;font-family:'Roboto Mono',monospace;font-size:12px}
.reset{font-size:11.5px;color:var(--primary);font-weight:500;margin-left:auto}
.ovnote{display:flex;gap:8px;align-items:center;padding:10px 12px;border-radius:12px;background:color-mix(in srgb,var(--sel) 12%,transparent);font-size:12px;color:var(--on-surface)}
.act{display:flex;flex-direction:column;gap:8px}
.astep{display:flex;align-items:center;gap:10px;padding:10px 12px;border-radius:12px;background:var(--container);border:1px solid var(--outline-variant);font-size:12.5px}
.astep .n{width:22px;height:22px;border-radius:11px;background:var(--secondary-container);color:var(--on-secondary-container);font-size:11px;font-weight:600;display:flex;align-items:center;justify-content:center;flex:none}
.hist{display:flex;gap:6px;align-items:center}
.iempty{padding:40px 24px;text-align:center;display:flex;flex-direction:column;align-items:center;gap:8px;color:var(--on-variant);font-size:13px;line-height:19px}
.iempty .c{width:64px;height:64px;border-radius:32px;background:var(--secondary-container);color:var(--on-secondary-container);display:flex;align-items:center;justify-content:center;margin-bottom:6px}
.iempty b{color:var(--on-surface);font-size:15px;font-weight:500}
"""

def tile(name, ic, extra=""):
    return '<button class="tile%s" aria-label="Add %s">%s<span>%s</span></button>' % (extra, name, I(ic, 20), name)

CATS = [
    ("Layout", [("Section", "section"), ("Container", "container"), ("Stack", "stack"), ("Grid", "grid"), ("Columns", "columns"), ("Spacer", "space")]),
    ("Basic", [("Heading", "heading"), ("Text", "text"), ("Rich text", "rich"), ("Image", "image"), ("Video", "video"), ("Icon", "star"), ("Button", "button"), ("Link", "link")]),
    ("Navigation", [("Nav bar", "nav"), ("Menu", "menu"), ("Footer", "footer")]),
    ("Content", [("Card", "card"), ("List", "list"), ("Table", "table"), ("Tabs", "tabs"), ("Accordion", "accordion"), ("Carousel", "carousel"), ("Gallery", "gallery"), ("Pricing", "price"), ("Testimonial", "quote")]),
    ("Forms", [("Form", "form"), ("Input", "input"), ("Select", "select"), ("Checkbox", "checkbox"), ("Switch", "switch"), ("Submit", "button")]),
    ("Data and embeds", [("Chart", "chart"), ("Map", "map"), ("Code embed", "code")]),
]

def elements_panel():
    out = ['<div class="psearch">', I("search", 16), '<span>Search elements</span><span class="rx"><span>Aa</span><span>.*</span></span></div>', '<div class="scroll">']
    for cat, items in CATS:
        out.append('<div class="cat">%s</div><div class="tiles">' % cat)
        for n, ic in items:
            if n == "Card":
                out.append('<sc-if value="{{ dragging }}" hint-placeholder-val="{{ false }}">%s</sc-if><sc-if value="{{ notDragging }}" hint-placeholder-val="{{ true }}">%s</sc-if>' % (tile(n, ic, " lift"), tile(n, ic)))
            else:
                out.append(tile(n, ic))
        out.append('</div>')
    out.append('<div class="cat">Saved components</div><div class="tiles">%s%s%s</div>' % (tile("Hero split", "layout", " saved"), tile("Menu card", "card", " saved"), tile("Booking form", "form", " saved")))
    out.append('</div>')
    return ''.join(out)

def layers_panel():
    return ('<div class="psearch">' + I("search", 16) + '<span>Search layers</span><span class="rx"><span>Aa</span><span>.*</span></span></div>'
            '<div class="scroll" style="padding:4px 0 12px">'
            '<sc-for list="{{ layers }}" as="l" hint-placeholder-count="14">'
            '<button class="{{ l.cls }}" style="padding-left: {{ l.padPx }}" onClick="{{ l.pick }}" aria-label="{{ l.aria }}">'
            '<svg class="i" width="14" height="14" aria-hidden="true" style="visibility: {{ l.vis }}"><use href="#i-down"></use></svg>'
            '<svg class="i" width="16" height="16" aria-hidden="true"><use href="#i-{{ l.icon }}"></use></svg>'
            '<span>{{ l.name }}</span><span class="tg">{{ l.tag }}</span></button>'
            '</sc-for></div>')

def pages_panel():
    rows = [("Home", "/", True), ("Menu", "/menu", False), ("Reservations", "/reservations", False), ("About", "/about", False), ("Sign in", "/sign-in", False), ("Not found", "/404", False)]
    out = ['<div style="padding:12px;display:flex;flex-direction:column;gap:6px">']
    for n, r, on in rows:
        out.append('<div class="lrow%s" style="height:44px">%s<span>%s</span><span class="tg">%s</span></div>' % (" on" if on else "", I("pages", 16), n, r))
    out.append('<button class="btn o sm" style="margin-top:8px;align-self:flex-start">%sNew page</button>' % I("plus", 16))
    out.append('<div class="cat" style="padding:14px 0 4px">Shared parts</div>')
    out.append('<div class="lrow" style="height:40px">%s<span>Header</span><span class="tg">6 pages</span></div>' % I("nav", 16))
    out.append('<div class="lrow" style="height:40px">%s<span>Footer</span><span class="tg">6 pages</span></div>' % I("footer", 16))
    out.append('</div>')
    return ''.join(out)

def inspector():
    tabs = ('<div class="itabs" role="tablist" aria-label="Element settings">'
            '<sc-for list="{{ itabs }}" as="t" hint-placeholder-count="9">'
            '<button class="{{ t.cls }}" role="tab" onClick="{{ t.go }}"><svg class="i" width="14" height="14" aria-hidden="true"><use href="#i-{{ t.icon }}"></use></svg>{{ t.name }}</button>'
            '</sc-for></div>')
    content = ('<sc-if value="{{ tabContent }}" hint-placeholder-val="{{ true }}"><div class="isec">'
               '<h4>' + I("content", 14) + 'Content</h4>'
               '<div class="field"><label>Label</label><div class="inp focus">Book a table</div></div>'
               '<div class="two"><div class="field"><label>Icon</label><div class="inp">' + I("star", 14) + 'None' + I("down", 14, ' style="margin-left:auto"') + '</div></div>'
               '<div class="field"><label>Size</label><div class="inp">Large' + I("down", 14, ' style="margin-left:auto"') + '</div></div></div>'
               '<div class="field"><label>Link to</label><div class="inp">' + I("pages", 14) + 'Reservations <span class="muted mono" style="font-size:11.5px">/reservations</span></div></div>'
               '<div class="row" style="font-size:13px"><span class="sw on"></span>Open in the same tab</div>'
               '</div></sc-if>')
    layout = ('<sc-if value="{{ tabLayout }}" hint-placeholder-val="{{ false }}"><div class="isec">'
              '<h4>' + I("layout", 14) + 'Layout</h4>'
              '<div class="field"><label>Display</label><div class="seg"><button class="on">Inline</button><button>Block</button><button>Flex</button><button>Grid</button></div></div>'
              '<div class="field"><label>Padding <span class="reset">Reset</span></label><div class="box4"><div class="inp">12</div><div class="inp">24</div><div class="inp">12</div><div class="inp">24</div></div></div>'
              '<div class="field"><label>Margin</label><div class="box4"><div class="inp">0</div><div class="inp">0</div><div class="inp">0</div><div class="inp">0</div></div></div>'
              '<div class="two"><div class="field"><label>Width</label><div class="inp">Auto</div></div><div class="field"><label>Min width</label><div class="inp">160 px</div></div></div>'
              '</div></sc-if>')
    style = ('<sc-if value="{{ tabStyle }}" hint-placeholder-val="{{ false }}"><div class="isec">'
             '<h4>' + I("palette", 14) + 'Style</h4>'
             '<div class="field"><label>Fill <span class="reset">Reset</span></label><div class="inp"><span class="sws" style="background:#C2410C"></span><span class="mono">#C2410C</span><span class="muted" style="margin-left:auto;font-size:11.5px">Theme: Brand</span></div></div>'
             '<div class="field"><label>Text</label><div class="inp"><span class="sws" style="background:#FFFFFF"></span><span class="mono">#FFFFFF</span></div></div>'
             '<div class="field"><label>Font</label><div class="inp">' + I("font", 14) + 'Roboto · 600 · 13.5 px</div></div>'
             '<div class="field"><label>Corner radius · 20 px</label><div class="row"><div class="slider"><i style="width:62%"></i><b style="left:62%"></b></div></div></div>'
             '<div class="field"><label>Shadow</label><div class="inp">' + I("shadow", 14) + 'Soft, 2 layers</div></div>'
             '</div></sc-if>')
    states = ('<sc-if value="{{ tabStates }}" hint-placeholder-val="{{ false }}"><div class="isec">'
              '<h4>' + I("states", 14) + 'States</h4>'
              '<div class="seg"><button>Default</button><button class="on">Hover</button><button>Focus</button><button>Pressed</button><button>Off</button></div>'
              '<div class="field"><label>Fill on hover</label><div class="inp"><span class="ov"></span><span class="sws" style="background:#9A3412"></span><span class="mono">#9A3412</span></div></div>'
              '<div class="field"><label>Lift on hover</label><div class="inp">2 px, 180 ms, spring</div></div>'
              '<div class="ovnote">' + I("check", 16) + 'Focus ring stays on: keyboard users always see where they are.</div>'
              '</div></sc-if>')
    resp = ('<sc-if value="{{ tabResponsive }}" hint-placeholder-val="{{ false }}"><div class="isec">'
            '<h4>' + I("responsive", 14) + 'Responsive</h4>'
            '<div class="seg"><button>' + I("desktop", 14) + 'Desktop</button><button>' + I("tablet", 14) + 'Tablet</button><button class="on">' + I("phone", 14) + 'Phone</button></div>'
            '<div class="ovnote"><span class="pill sel">2 overrides</span>Values set only for phones are marked with a dot.</div>'
            '<div class="field"><label>Width</label><div class="inp"><span class="ov"></span>Full width</div></div>'
            '<div class="field"><label>Padding</label><div class="box4"><div class="inp">14</div><div class="inp">20</div><div class="inp">14</div><div class="inp">20</div></div></div>'
            '<button class="btn g sm" style="align-self:flex-start">Reset phone to desktop</button>'
            '</div></sc-if>')
    data = ('<sc-if value="{{ tabData }}" hint-placeholder-val="{{ false }}"><div class="isec">'
            '<h4>' + I("data", 14) + 'Data</h4>'
            '<div class="field"><label>Show when</label><div class="inp">' + I("bolt", 14) + 'Reservations open is <b>true</b></div></div>'
            '<div class="field"><label>Label from</label><div class="inp">' + I("data", 14) + 'Site settings › booking_label</div></div>'
            '<div class="ovnote">' + I("data", 16) + 'Bound values show live data in the canvas and in Preview.</div>'
            '</div></sc-if>')
    acts = ('<sc-if value="{{ tabActions }}" hint-placeholder-val="{{ false }}"><div class="isec">'
            '<h4>' + I("bolt", 14) + 'Actions</h4>'
            '<div class="field"><label>When</label><div class="inp">On click' + I("down", 14, ' style="margin-left:auto"') + '</div></div>'
            '<div class="act"><div class="astep"><span class="n">1</span>Track event “book_click”</div>'
            '<div class="astep"><span class="n">2</span>Navigate to /reservations</div>'
            '<button class="btn o sm" style="align-self:flex-start">' + I("plus", 14) + 'Add a step</button></div>'
            '</div></sc-if>')
    a11y = ('<sc-if value="{{ tabA11y }}" hint-placeholder-val="{{ false }}"><div class="isec">'
            '<h4>' + I("a11y", 14) + 'Accessibility</h4>'
            '<div class="field"><label>Accessible name</label><div class="inp">Book a table</div></div>'
            '<div class="two"><div class="field"><label>Role</label><div class="inp">Link</div></div><div class="field"><label>Tab order</label><div class="inp">Natural</div></div></div>'
            '<div class="ovnote">' + I("check", 16) + 'Contrast 5.9 : 1 on #C2410C. Passes AA.</div>'
            '</div></sc-if>')
    adv = ('<sc-if value="{{ tabAdvanced }}" hint-placeholder-val="{{ false }}"><div class="isec">'
           '<h4>' + I("advanced", 14) + 'Advanced</h4>'
           '<div class="field"><label>Element id</label><div class="inp mono">book-cta</div></div>'
           '<div class="field"><label>Classes</label><div class="inp mono">cta cta-primary</div></div>'
           '<div class="field"><label>Attributes</label><div class="inp mono">data-track="hero"</div></div>'
           '<div class="field"><label>Custom CSS</label><div class="inp mono" style="height:64px;align-items:flex-start;padding-top:10px">letter-spacing: .2px;</div></div>'
           '</div></sc-if>')
    return ('<div class="ihead"><span class="ic">' + I("button", 20) + '</span><div><b>{{ selName }}</b><small>{{ selPath }}</small></div><span class="sp"></span>'
            '<button class="ibtn sm" aria-label="Lock element">' + I("lock", 16) + '</button><button class="ibtn sm" aria-label="Hide element">' + I("eye", 16) + '</button></div>'
            + '<sc-if value="{{ selected }}" hint-placeholder-val="{{ true }}">' + tabs + '<div class="scroll">' + content + layout + style + states + resp + data + acts + a11y + adv + '</div></sc-if>'
            + '<sc-if value="{{ notSelected }}" hint-placeholder-val="{{ false }}"><div class="iempty"><span class="c">' + I("tune", 28) + '</span><b>Nothing selected</b><span>Click an element on the page or in Layers to see every setting it has.</span><span>While you drag, the drop target is named on the page.</span></div></sc-if>')

def body():
    site = ('<div class="site" aria-label="The page being edited">'
            '<div class="snav"><span class="brand"><i></i>Harbour Café</span><span>Menu</span><span>About</span><span>Visit</span>'
            '<span class="sb sec" style="height:32px;padding:0 14px;font-size:12.5px">Sign in</span></div>'
            '<div class="hero"><div><h2>Fresh bread, slow coffee, right on the water.</h2>'
            '<p>Open every day from 7. Breakfast until noon, pastries until they run out.</p>'
            '<div class="sbtns"><span class="{{ selBoxCls }}">'
            '<span class="sb pri">Book a table</span>'
            '<sc-if value="{{ selected }}" hint-placeholder-val="{{ true }}">'
            '<span class="hd" style="left:-8px;top:-8px"></span><span class="hd" style="right:-8px;top:-8px"></span><span class="hd" style="left:-8px;bottom:-8px"></span><span class="hd" style="right:-8px;bottom:-8px"></span>'
            '<span class="tag">' + I("button", 12) + 'Button · Book a table</span>'
            '</sc-if></span>'
            '<span class="sb sec">See the menu</span></div></div>'
            '<div class="ph" role="img" aria-label="Photo placeholder: the café terrace"></div></div>'
            '<div class="smenu"><h3>This week</h3><div class="sgrid">'
            '<div class="sc"><div class="im"></div><b>Cardamom bun</b><span>4.50</span></div>'
            '<div class="sc"><div class="im"></div><b>Harbour breakfast</b><span>14.00</span></div>'
            '<sc-if value="{{ dragging }}" hint-placeholder-val="{{ false }}"><div class="sc" style="position:relative"><div class="im"></div><b>Iced oat latte</b><span>5.25</span><span class="ins"></span><span class="inslabel">' + I("grid", 12) + 'Drop into Grid · after item 3</span></div></sc-if>'
            '<sc-if value="{{ notDragging }}" hint-placeholder-val="{{ true }}"><div class="sc"><div class="im"></div><b>Iced oat latte</b><span>5.25</span></div></sc-if>'
            '</div></div>'
            '<div class="ifoot"><span>© Harbour Café</span><span>12 Pier Road</span><span>Open 7 to 18</span></div>'
            '</div>')
    ghost = ('<sc-if value="{{ dragging }}" hint-placeholder-val="{{ false }}"><div class="ghost">' + I("card", 20) + 'Card<span class="kbd" style="margin-left:auto">Esc</span></div>'
             '<span class="snapv" style="right:calc(50% - 390px)"></span></sc-if>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">'
            '<div class="bh"><span class="no">1</span><div><h1>Web studio: drag, drop and configure every element</h1>'
            '<p>The web app builder as a docked studio. Elements on the left, the page in the middle, every setting of the selected element on the right. Try the Tweaks: stage switches between idle, dragging and selected; click layers and inspector tabs.</p></div></div>'
            '<div class="win">'
            '<div class="tbar"><span class="logo">' + I("web", 18) + '</span><span class="tt">Web studio</span>'
            '<span class="chip">' + I("pages", 14) + 'harbour-cafe</span><span class="pill ok"><span class="dot"></span>Saved · version 14</span>'
            '<span class="sp"></span>'
            '<button class="ibtn" aria-label="Undo (Ctrl+Z)">' + I("undo", 20) + '</button><button class="ibtn" aria-label="Redo (Ctrl+Y)">' + I("redo", 20) + '</button>'
            '<div class="seg" role="group" aria-label="Breakpoint"><sc-for list="{{ bps }}" as="b" hint-placeholder-count="3"><button class="{{ b.cls }}" onClick="{{ b.go }}"><svg class="i" width="16" height="16" aria-hidden="true"><use href="#i-{{ b.icon }}"></use></svg>{{ b.name }}</button></sc-for></div>'
            '<span class="chip">100%' + I("down", 14) + '</span>'
            '<button class="btn o sm">' + I("play", 16) + 'Preview</button>'
            '<button class="btn p sm">' + I("rocket", 16) + 'Deploy</button></div>'
            '<div class="studio">'
            '<div class="lp"><div class="ptabs" role="tablist" aria-label="Left panel"><sc-for list="{{ ltabs }}" as="t" hint-placeholder-count="3"><button class="{{ t.cls }}" role="tab" onClick="{{ t.go }}"><svg class="i" width="16" height="16" aria-hidden="true"><use href="#i-{{ t.icon }}"></use></svg>{{ t.name }}</button></sc-for></div>'
            '<sc-if value="{{ showElements }}" hint-placeholder-val="{{ true }}">' + elements_panel() + '</sc-if>'
            '<sc-if value="{{ showLayers }}" hint-placeholder-val="{{ false }}">' + layers_panel() + '</sc-if>'
            '<sc-if value="{{ showPages }}" hint-placeholder-val="{{ false }}">' + pages_panel() + '</sc-if>'
            '</div>'
            '<div class="cv"><div class="cvbar"><div class="bc">Home ' + I("chevron", 12) + ' Hero ' + I("chevron", 12) + ' Stack ' + I("chevron", 12) + ' <b>{{ crumb }}</b></div><span class="sp"></span><span>{{ bpLabel }}</span><span class="kbd">Space</span><span>drag to pan</span></div>'
            '<div class="stage"><span class="ruler"></span>' + site + ghost + '</div></div>'
            '<div class="rp">' + inspector() + '</div>'
            '</div>'
            '<div class="sbar"><span class="row" style="gap:6px"><span class="dot live"></span>Live preview in sync</span><span>12 elements on this page</span>'
            '<span class="hist">' + I("history", 14) + '{{ lastAction }}</span><span class="sp"></span><span class="kbd">Ctrl+D</span>duplicate<span class="kbd">Ctrl+G</span>group<span class="kbd">Del</span>remove</div>'
            '</div>'
            '<div class="ann">'
            '<div class="a"><span class="k">1</span><div><b>Every element is real</b><span>Palette tiles drop working elements: sections, grids, forms, tables, tabs, carousels and saved components with variants. Nothing on the page is a picture.</span></div></div>'
            '<div class="a"><span class="k">2</span><div><b>Drag shows where it lands</b><span>Insertion line, a label naming the parent and position, snapping guides and spacing in pixels. Esc cancels; the layers tree moves in step.</span></div></div>'
            '<div class="a"><span class="k">3</span><div><b>Nine kinds of setting</b><span>Content, layout, style, states, responsive overrides, data, actions, accessibility and advanced. Each value can be reset; overrides are marked.</span></div></div>'
            '</div></div></div>')

SCRIPT = r"""
const LAYERS = [
  ["Home", "pages", 0, "page"], ["Header", "nav", 1, "shared"], ["Hero", "section", 1, "section"], ["Stack", "stack", 2, "flex"],
  ["Heading", "heading", 3, "h2"], ["Text", "text", 3, "p"], ["Buttons", "stack", 3, "flex"], ["Book a table", "button", 4, "button"],
  ["See the menu", "button", 4, "button"], ["Photo", "image", 2, "img"], ["This week", "section", 1, "section"], ["Grid", "grid", 2, "3 col"],
  ["Card", "card", 3, "card"], ["Footer", "footer", 1, "shared"]
];
const ITABS = [["content", "Content", "content"], ["layout", "Layout", "layout"], ["style", "Style", "palette"], ["states", "States", "states"],
  ["responsive", "Responsive", "responsive"], ["data", "Data", "data"], ["actions", "Actions", "bolt"], ["a11y", "Access", "a11y"], ["advanced", "Advanced", "advanced"]];
class Component extends DCLogic {
  constructor(p) { super(p); this.state = {}; }
  renderVals() {
    const p = this.props, st = this.state;
    const stage = p.stage || "selected";
    const dragging = stage === "dragging";
    const selected = stage === "selected";
    const lt = st.lt || (dragging ? "elements" : "layers");
    const it = st.it || "content";
    const sel = st.sel === undefined ? 7 : st.sel;
    const bp = st.bp || "desktop";
    const layers = LAYERS.map((l, i) => ({
      name: l[0], tag: l[3], icon: l[1], aria: "Select " + l[0],
      padPx: (8 + l[2] * 14) + "px",
      vis: (i + 1 < LAYERS.length && LAYERS[i + 1][2] > l[2]) ? "visible" : "hidden",
      cls: "lrow" + (selected && i === sel ? " on" : "") + (dragging && i === 12 ? " drop" : ""),
      pick: () => this.setState({ sel: i })
    }));
    const T = (k) => it === k;
    return {
      accent: p.accent || "#6FDBB4",
      motionCls: p.motion === false ? "still" : "",
      themeClass: p.theme === "light" ? "light" : "",
      dragging, notDragging: !dragging, selected, notSelected: !selected,
      selBoxCls: "selbox" + (selected && sel === 7 ? " on" : ""),
      selName: selected ? LAYERS[sel][0] : "Home",
      selPath: selected ? "Home › … › " + LAYERS[sel][3] : "page · /",
      crumb: dragging ? "Grid" : LAYERS[sel][0],
      lastAction: dragging ? "Dragging Card from Elements" : "Changed Fill on Book a table",
      showElements: lt === "elements", showLayers: lt === "layers", showPages: lt === "pages",
      ltabs: [["elements", "Elements", "widgets"], ["layers", "Layers", "layers"], ["pages", "Pages", "pages"]].map(t => ({ name: t[1], icon: t[2], cls: "ptab" + (lt === t[0] ? " on" : ""), go: () => this.setState({ lt: t[0] }) })),
      itabs: ITABS.map(t => ({ name: t[1], icon: t[2], cls: "itab" + (it === t[0] ? " on" : ""), go: () => this.setState({ it: t[0] }) })),
      tabContent: T("content"), tabLayout: T("layout"), tabStyle: T("style"), tabStates: T("states"), tabResponsive: T("responsive"),
      tabData: T("data"), tabActions: T("actions"), tabA11y: T("a11y"), tabAdvanced: T("advanced"),
      bps: [["desktop", "1280", "desktop"], ["tablet", "768", "tablet"], ["phone", "390", "phone"]].map(b => ({ name: b[1], icon: b[2], cls: bp === b[0] ? "on" : "", go: () => this.setState({ bp: b[0] }) })),
      bpLabel: bp === "desktop" ? "Desktop · 1280 px" : bp === "tablet" ? "Tablet · 768 px" : "Phone · 390 px",
      layers
    };
  }
}
"""

PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"stage":{"editor":"enum","options":["idle","dragging","selected"],"default":"selected"},"$preview":{"width":1440,"height":1240}}'

def build(fonts):
    return page("Web studio · drag, drop and configure", body(), PROPS, SCRIPT, CSS, fonts)
