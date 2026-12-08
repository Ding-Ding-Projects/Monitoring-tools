"""Web studio, second wave: the bigger element library, the smart-feature widgets and the right-click editor."""
import common
from common import page, sprite, icon as I
from inst import CSS as ICSS, head, ANN
import tour  # registers the extra icons

ICONS_USED = ["search", "widgets", "layers", "pages", "section", "heading", "text", "button", "image", "card", "grid", "star", "chart", "form",
              "copy", "trash", "chevron", "eye", "lock", "undo", "play", "help", "web", "palette", "tune", "flag", "check", "warn", "layout", "code", "link"]

CSS = ICSS + r"""
.lib{display:grid;grid-template-columns:300px minmax(0,1fr) 340px;min-height:620px}
.lp{background:var(--low);border-right:1px solid var(--outline-variant);padding:14px 12px;display:flex;flex-direction:column;gap:8px;overflow:hidden}
.cat{font-size:11px;font-weight:600;letter-spacing:.6px;text-transform:uppercase;color:var(--on-variant);margin:8px 4px 2px}
.tiles{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:6px}
.tile{border-radius:14px;background:var(--container);padding:8px 4px;display:flex;flex-direction:column;align-items:center;gap:4px;font-size:11px;text-align:center;color:var(--on-surface);border:1px solid transparent}
.tile svg{color:var(--primary)}
.tile.smart{border-color:color-mix(in srgb,var(--primary) 45%,transparent);background:color-mix(in srgb,var(--primary) 10%,var(--container))}
.cv{background:var(--container);padding:16px;display:flex;justify-content:center;position:relative}
.pg2{width:100%;max-width:640px;background:#FBF8F3;color:#2B211A;border-radius:12px;box-shadow:var(--shadow);padding:18px 22px;display:flex;flex-direction:column;gap:12px;font-size:12.5px}
.pg2 .hero{display:grid;grid-template-columns:1.2fr 1fr;gap:14px;align-items:center}
.pg2 h3{margin:0;font-size:22px;line-height:1.15}
.pg2 .ey{font-size:11px;font-weight:600;color:#C2410C;text-transform:uppercase;letter-spacing:.6px}
.pg2 .art{height:110px;border-radius:12px;background:linear-gradient(135deg,#E9C9A1,#C27E4A)}
.pg2 .b{display:inline-flex;padding:6px 12px;border-radius:999px;background:#C2410C;color:#fff;font-weight:600;font-size:11.5px}
.pg2 .bl{display:inline-flex;padding:6px 12px;border-radius:999px;border:1px solid #C9B8A6;font-weight:600;font-size:11.5px}
.pg2 .stats{display:grid;grid-template-columns:repeat(3,1fr);gap:8px}
.pg2 .st2{border:1px solid #E3D8CB;border-radius:10px;padding:8px 10px}
.pg2 .st2 b{display:block;font-size:18px}
.pg2 .sel{outline:2px solid #0E7C66;outline-offset:2px;border-radius:12px}
.pg2 .bar2{height:8px;border-radius:4px;background:#E3D8CB;overflow:hidden}.pg2 .bar2 i{display:block;height:100%;width:64%;background:#C2410C}
.pg2 .smartrow{display:flex;gap:8px;flex-wrap:wrap;align-items:center}
.pg2 .sw2{display:inline-flex;border:1px solid #E3D8CB;border-radius:999px;overflow:hidden}.pg2 .sw2 span{padding:3px 9px}.pg2 .sw2 span.on{background:#C2410C;color:#fff}
.cm{position:absolute;z-index:5;width:270px;background:var(--high);border-radius:16px;box-shadow:var(--shadow);border:1px solid var(--outline-variant);padding:6px;font-size:12.5px}
.cm .it{display:flex;align-items:center;gap:8px;height:30px;padding:0 10px;border-radius:9px}
.cm .it.on{background:var(--secondary-container);color:var(--on-secondary-container)}
.cm .it .k{margin-left:auto;font-family:'Roboto Mono',monospace;font-size:10.5px;color:var(--on-variant)}
.cm .sep{height:1px;background:var(--outline-variant);margin:4px 6px}
.cm .flt{height:30px;border-radius:9px;background:var(--low);display:flex;align-items:center;gap:6px;padding:0 8px;color:var(--on-variant);margin-bottom:4px}
.rp{background:var(--low);border-left:1px solid var(--outline-variant);padding:14px;display:flex;flex-direction:column;gap:10px}
.blk{border:1px solid var(--outline-variant);border-radius:14px;padding:10px 12px;display:flex;flex-direction:column;gap:4px}
.blk b{font-size:13px}
"""

LIB = [
    ("Layout", [("section", "Section"), ("grid", "Grid"), ("layout", "Divider")]),
    ("Sections", [("star", "Hero"), ("flag", "Call to action"), ("form", "Newsletter"), ("image", "Media and text")]),
    ("Content", [("chart", "Stat"), ("tune", "Progress"), ("star", "Rating"), ("layers", "Timeline"), ("grid", "Feature grid"), ("card", "Team member")]),
    ("Interactive", [("widgets", "Pop-up"), ("undo", "Countdown"), ("copy", "Copy box"), ("chevron", "Show more")]),
    ("Smart features", [("search", "Pattern search"), ("web", "Language switch"), ("palette", "Theme switch"), ("search", "Command palette"), ("play", "Guided tour"), ("warn", "Toast button"), ("star", "Dim sum surprise"), ("eye", "Reduce motion")]),
]


def board():
    lib = ''.join('<div class="cat">%s</div><div class="tiles">%s</div>' % (c, ''.join('<div class="tile%s">%s%s</div>' % (' smart' if c == "Smart features" else '', I(ic, 16), n) for ic, n in ts)) for c, ts in LIB)
    canvas = ('<div class="pg2"><div class="hero sel"><div><div class="ey">New this season</div><h3>Fresh bread, right on the water.</h3><p style="margin:6px 0 10px">Open every day from seven.</p><span class="b">Book a table</span> <span class="bl">See the menu</span></div><div class="art"></div></div>'
              '<div class="stats"><div class="st2"><b>1,280</b>Happy guests</div><div class="st2"><b>12</b>Breads a day</div><div class="st2"><b>4.8 ★</b>Rating</div></div>'
              '<div>Funded <b>64%</b><div class="bar2"><i></i></div></div>'
              '<div class="smartrow"><span class="sw2"><span class="on">EN</span><span>粵</span><span>Both</span></span><span class="sw2"><span>Light</span><span class="on">Dark</span></span><span class="bl">Search this site <span class="mono" style="font-size:10px;margin-left:4px">Ctrl+Shift+F</span></span><span class="bl">▶ Take a tour</span></div></div>')
    menu = ('<div class="cm" style="left:58%;top:70px"><div class="flt">' + I("search", 14) + 'Filter actions</div>' +
            ''.join(('<div class="sep"></div>' if x is None else '<div class="it%s">%s<span class="k">%s</span></div>' % (' on' if x[0].startswith("Wrap") else '', x[0], x[1])) for x in [
                ("Edit the text", "Enter"), ("Rename", "F2"), ("Duplicate", "Ctrl+D"), None, ("Copy style", "Ctrl+Alt+C"), ("Paste style", "Ctrl+Alt+V"), ("Reset style", ""), None,
                ("Wrap in  ›", ""), ("Convert to  ›", ""), ("Unwrap", ""), ("Align  ›", ""), ("Spacing  ›", ""), None,
                ("Hide on phones", ""), ("Move to page…", ""), ("Select  ›", ""), ("Save as a block…", ""), ("Copy as HTML", ""), None, ("Delete", "Del")]) + '</div>'
            '<div class="cm" style="left:calc(58% + 262px);top:270px;width:190px">' + ''.join('<div class="it">%s</div>' % t for t in ["Section", "Container", "Stack", "Grid", "Columns", "Card", "Link"]) + '</div>')
    right = ('<div class="rp"><div class="row"><b style="font-size:15px">Blocks</b><span class="sp"></span><span class="pill">Saved here</span></div>'
             + ''.join('<div class="blk"><b>%s</b><span class="note">%s</span></div>' % (t, d) for t, d in [
                 ("Café hero", "Hero, two buttons, the terrace picture"), ("Opening hours", "Contact card and a countdown"), ("Menu cards", "Grid of cards repeating for Menu items")]) +
             '<div class="banner"><div class="sp"><div class="bt" style="font-size:13.5px">Find and replace</div><div class="bs">Every page, plain text or a pattern with the builder; shows each match before it changes.</div></div></div>'
             '<div class="banner warn"><div class="sp"><div class="bt" style="font-size:13.5px">New page from a template</div><div class="bs">Landing, About, Contact, Pricing and FAQ, made of the same elements.</div></div></div></div>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(8, "Web studio: the bigger library and the right-click editor",
                                         "Over ninety elements in ten groups, including ready sections and smart features from the shared requirements (pattern search with the builder, language, theme and motion switches, the command palette, a guided tour, toasts and the dim sum surprise). The right-click menu edits everything in place, with submenus and a filter. The same in the app and on the project site.") +
            '<div class="win"><div class="lib"><div class="lp"><div class="inp">' + I("search", 14) + 'Find an element</div>' + lib + '</div><div class="cv">' + canvas + menu + '</div>' + right + '</div></div>' +
            ANN([("Ready sections", "Hero, call to action, newsletter and media and text drop in whole, then every part stays editable in the inspector."),
                 ("Smart features", "The shared app features as widgets a visitor uses: search with patterns, three languages, light and dark, reduced motion, the palette and a tour."),
                 ("Edit from the right click", "Wrap, unwrap, convert, align, spacing, style copy and paste, per-width hiding, move to a page, save as a block, copy as HTML.")]) +
            '</div></div>')


SCRIPT = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props;
    return { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "" };
  }
}
"""
PROPS = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"$preview":{"width":1440,"height":1220}}'


def build(fonts):
    return page("Web studio: the bigger library and the right-click editor", board(), PROPS, SCRIPT, CSS, fonts)
