"""Guided tour boards: the anchored coach card in the control centre and on the project site."""
import common
from common import page, sprite, icon as I
from inst import CSS as ICSS, head, ANN

common.ICONS.setdefault("help", '<circle cx="12" cy="12" r="9"/><path d="M9.5 9.5a2.5 2.5 0 1 1 3.5 2.3c-.6.3-1 .8-1 1.5v.7M12 17h.01"/>')
common.ICONS.setdefault("clip", '<rect x="6" y="4" width="12" height="17" rx="2"/><path d="M9 4.5h6v2H9z"/><path d="M9 11h6M9 15h4"/>')
common.ICONS.setdefault("home", '<path d="M3 11l9-8 9 8"/><path d="M5 10v10h14V10"/>')
common.ICONS.setdefault("flag", '<path d="M5 21V4M5 4h11l-2 4 2 4H5"/>')

ICONS_USED = ["help", "clip", "home", "flag", "net", "monitor", "search", "history", "tune", "play", "check", "close", "chevron", "warn", "eye",
              "palette", "web", "pages", "restart", "lock", "star", "layers", "widgets"]

CSS = ICSS + r"""
.app{display:grid;grid-template-columns:220px minmax(0,1fr);min-height:660px;position:relative}
.rail{background:var(--low);border-right:1px solid var(--outline-variant);padding:12px 10px;display:flex;flex-direction:column;gap:2px}
.ri{display:flex;align-items:center;gap:10px;height:40px;padding:0 12px;border-radius:20px;font-size:13.5px;color:var(--on-variant)}
.ri.on{background:var(--secondary-container);color:var(--on-secondary-container);font-weight:500}
.pg{padding:22px 26px;display:flex;flex-direction:column;gap:16px;position:relative}
.pg h2{margin:0;font-size:22px;font-weight:400}
.sbar{height:48px;border-radius:24px;background:var(--high);display:flex;align-items:center;gap:10px;padding:0 16px;color:var(--on-variant);font-size:13.5px}
.ring{position:relative;z-index:3;box-shadow:0 0 0 3px var(--surface),0 0 0 6px var(--amber),0 0 0 9999px color-mix(in srgb,#000 38%,transparent);border-radius:26px}
.ring.pulse{animation:ringpulse 1.8s cubic-bezier(.2,0,0,1) infinite}
@keyframes ringpulse{50%{box-shadow:0 0 0 3px var(--surface),0 0 0 9px var(--amber),0 0 0 9999px color-mix(in srgb,#000 38%,transparent)}}
.coach{position:absolute;z-index:4;width:340px;background:var(--high);border-radius:24px;box-shadow:var(--shadow);padding:16px 18px;display:flex;flex-direction:column;gap:8px;border:1px solid var(--outline-variant)}
.coach::before{content:"";position:absolute;width:14px;height:14px;background:var(--high);border-left:1px solid var(--outline-variant);border-top:1px solid var(--outline-variant);transform:rotate(45deg);top:-8px;left:40px}
.coach .n{font-family:'Roboto Mono',monospace;font-size:11.5px;color:var(--primary)}
.coach .t{font-size:17px;font-weight:500;line-height:22px}
.coach .d{font-size:13px;line-height:19px;color:var(--on-variant)}
.coach .bar{height:4px;border-radius:2px;background:var(--highest);overflow:hidden}
.coach .bar i{display:block;height:100%;background:var(--primary)}
.coach .acts{display:flex;gap:6px;justify-content:flex-end;flex-wrap:wrap;border:0;padding:4px 0 0}
.hist{border:1px solid var(--outline-variant);border-radius:16px}
.hi{display:flex;gap:10px;align-items:center;padding:10px 14px;border-top:1px solid var(--outline-variant);font-size:13px}
.hi:first-child{border-top:0}
.fold{border:1px dashed var(--outline);border-radius:16px;padding:12px 14px;display:flex;align-items:center;gap:10px;color:var(--on-variant);font-size:13px}
.tours{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:10px}
@media (max-width:1150px){.tours{grid-template-columns:minmax(0,1fr)}}
.tour{border:1px solid var(--outline-variant);border-radius:18px;padding:12px 14px;display:flex;flex-direction:column;gap:6px;background:var(--container)}
.tour .h{display:flex;align-items:center;gap:8px;font-weight:500}
.pal{position:absolute;z-index:4;left:50%;top:60px;transform:translateX(-50%);width:520px;background:var(--high);border-radius:24px;box-shadow:var(--shadow);border:1px solid var(--outline-variant);overflow:hidden}
.pal .pq{height:52px;display:flex;align-items:center;gap:10px;padding:0 16px;border-bottom:1px solid var(--outline-variant)}
.pal .pr{display:flex;align-items:center;gap:10px;padding:10px 16px;font-size:13.5px}
.pal .pr.on{background:var(--secondary-container);color:var(--on-secondary-container)}
.site{display:grid;grid-template-columns:200px minmax(0,1fr);min-height:440px;position:relative}
.stabs{background:var(--low);border-right:1px solid var(--outline-variant);padding:12px 10px;display:flex;flex-direction:column;gap:2px}
.art{padding:22px 28px;display:flex;flex-direction:column;gap:12px;position:relative}
.art h2{margin:0;font-size:24px;font-weight:500}
.art p{margin:0;color:var(--on-variant);font-size:13.5px;line-height:20px;max-width:620px}
"""


def coach(no, of, title, text, left, top, extra='', back=True, last=False):
    pct = int(no * 100 / of)
    return ('<div class="coach" role="dialog" aria-label="Tour step" style="left:%dpx;top:%dpx"><div class="row"><span class="n">Step %d of %d of this tour</span><span class="sp"></span>'
            '<button class="ibtn sm" aria-label="Close the tour">%s</button></div><div class="t">%s</div><div class="d">%s</div>%s<div class="bar"><i style="width:%d%%"></i></div>'
            '<div class="acts"><button class="btn sm o"%s>Back</button>%s<button class="btn sm p">%s</button></div></div>') % (
        left, top, no, of, I("close", 16), title, text, extra, pct, '' if back else ' disabled', '' if last else '<button class="btn sm g">Skip this step</button>', 'Finish' if last else 'Next')


def rail(on):
    items = [("home", "Overview"), ("clip", "Clipboard"), ("net", "Network"), ("monitor", "Health"), ("palette", "Appearance"), ("tune", "Settings"), ("help", "Help")]
    return '<div class="rail">' + ''.join('<div class="ri%s">%s%s</div>' % (' on' if n == on else '', I(ic, 18), n) for ic, n in items) + '</div>'


def board_app():
    hist = '<div class="hist">' + ''.join('<div class="hi">%s<span class="sp">%s</span><span class="muted mono" style="font-size:11.5px">%s</span></div>' % (I(ic, 16), t, w) for ic, t, w in [
        ("clip", "D:\\Videos\\launch-teaser.mov", "2 min ago"), ("web", "https://example.com/release-notes", "6 min ago"), ("clip", "Meeting moved to 3 pm", "12 min ago")]) + '</div>'
    step = ('<div class="app">' + rail("Clipboard") + '<div class="pg"><h2>Clipboard</h2>'
            '<div class="sbar ring {{ pulse }}">' + I("search", 18) + 'Search copied items<span class="sp"></span><span class="kbd">.*</span><span class="kbd">Builder</span></div>' + hist +
            '<div class="fold">' + I("chevron", 16) + 'Advanced: history size, ignored apps, secrets</div>' +
            coach(2, 5, "Search everything you copied", "Type a word, or switch on .* to search with a pattern. The Builder next to it explains each part of the pattern.", 30, 140) + '</div></div>')
    missing = ('<div class="app">' + rail("Clipboard") + '<div class="pg"><h2>Clipboard</h2><div class="sbar">' + I("search", 18) + 'Search copied items</div>' + hist +
               '<div class="fold ring">' + I("chevron", 16) + 'Advanced: history size, ignored apps, secrets</div>' +
               coach(4, 5, "Ignore apps you do not want kept", "This setting sits inside Advanced, which is closed. Open it to see the control this step explains, or skip this step.", 30, 300,
                     '<div class="banner warn" style="padding:10px 12px"><div class="sp"><div class="bs" style="margin:0">The control is hidden right now.</div></div><button class="btn sm o">Open Advanced</button></div>') + '</div></div>')
    pick = ('<div class="app">' + rail("Help") + '<div class="pg"><h2>Help</h2><div class="banner"><span>' + I("play", 22) + '</span><div class="sp"><div class="bt">Take a tour</div><div class="bs">The whole app in eight steps, or a short tour of one page. Each one points at the real control and moves focus to it. Esc closes; the arrow keys step.</div></div><button class="btn p">' + I("play", 16) + 'Take the whole tour</button></div>'
            '<div class="tours">' + ''.join('<div class="tour"><div class="h">%s%s<span class="sp"></span><span class="pill %s">%s</span></div><span class="note">%s</span><div class="row"><button class="btn sm %s">%s</button></div></div>' % (I(ic, 18), n, pc, p, d, bc, b) for ic, n, pc, p, d, bc, b in [
                ("home", "Overview", "ok", "Done", "Live status, quick actions and what needs you.", "o", "Take it again"),
                ("clip", "Clipboard", "warn", "Step 3 of 5", "Toasts, history, search and the copied-item actions.", "p", "Resume"),
                ("net", "Network", "", "Not started", "Probes, the offline dialog and what each reason means.", "o", "Start"),
                ("monitor", "Health", "", "Not started", "Temperatures, memory, disks and clean-up.", "o", "Start"),
                ("palette", "Appearance", "", "Not started", "Looks, colour, text size and the per-element editor.", "o", "Start"),
                ("tune", "Settings", "", "Not started", "Language, modes, service and the setup wizard.", "o", "Start")]) + '</div></div></div>')
    palette = ('<div class="app">' + rail("Overview") + '<div class="pg" style="min-height:520px"><h2>Overview</h2><div class="hist" style="opacity:.5"><div class="hi">Everything is fine</div></div>'
               '<div class="pal"><div class="pq">' + I("search", 18) + '<b>tour</b><span class="sp"></span><span class="kbd">Ctrl+Shift+F</span></div>' +
               ''.join('<div class="pr%s">%s%s<span class="sp"></span><span class="muted" style="font-size:12px">%s</span></div>' % (' on' if i == 0 else '', I("play", 16), t, k) for i, (t, k) in enumerate([
                   ("Take a tour", "Whole app"), ("Take a tour of this page: Overview", "Short"), ("Resume the Clipboard tour (step 3 of 5)", "Short"), ("Tour settings: show on first open", "Setting")])) + '</div></div></div>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(1, "Take a tour: the control centre",
                                         "A small coach card beside the real control, with a ring on it and the rest dimmed. Step N of M of this tour, a plain sentence, Back, Skip this step, Next and close. Offered once after setup; always in Help, Settings and the palette; resumes where it stopped. Try the Tweaks: state.") +
            '<div class="win">' +
            '<sc-if value="{{ isStep }}" hint-placeholder-val="{{ true }}">' + step + '</sc-if>'
            '<sc-if value="{{ isMissing }}" hint-placeholder-val="{{ false }}">' + missing + '</sc-if>'
            '<sc-if value="{{ isPick }}" hint-placeholder-val="{{ false }}">' + pick + '</sc-if>'
            '<sc-if value="{{ isPalette }}" hint-placeholder-val="{{ false }}">' + palette + '</sc-if></div>' +
            ANN([("The real control, in its real place", "Each step moves focus to the live element and rings it. A step whose control is hidden says so and offers the way to show it, never a pointer at nothing."),
                 ("A tour per page, and one for the whole app", "Every page has a short tour; Help lists them with Done, Step N of M or Not started, and Resume picks up where it stopped."),
                 ("Keyboard, screen reader, still motion", "Esc closes, the arrow keys and Enter step, each step is announced, the ring keeps contrast in every look, and reduced motion stops the pulse.")]) +
            '</div></div>')


def board_site():
    step = ('<div class="site"><div class="stabs">' + ''.join('<div class="ri%s">%s%s</div>' % (' on' if n == "Docs" else '', I(ic, 18), n) for ic, n in [("home", "Home"), ("pages", "Docs"), ("widgets", "Web studio"), ("star", "Gallery"), ("tune", "Settings")]) + '</div>'
            '<div class="art"><div class="sbar ring {{ pulse }}" style="max-width:560px">' + I("search", 18) + 'Search features, tasks and screenshots<span class="sp"></span><span class="kbd">.*</span><span class="kbd">Builder</span></div>'
            '<h2>Clipboard toasts</h2><p>Every copy gets a small toast that says what was copied, from where, and what you can do with it next.</p><p>Toasts stack, pause under the pointer and follow the reduce motion setting.</p>' +
            coach(1, 6, "Search the whole site", "Every page, section, task and screenshot. Switch on .* for a pattern; the Builder explains it. Press / from anywhere.", 30, 92, back=False) + '</div></div>')
    pick = ('<div class="site"><div class="stabs">' + ''.join('<div class="ri%s">%s%s</div>' % (' on' if n == "Settings" else '', I(ic, 18), n) for ic, n in [("home", "Home"), ("pages", "Docs"), ("widgets", "Web studio"), ("star", "Gallery"), ("tune", "Settings")]) + '</div>'
            '<div class="art"><h2>Take a tour</h2><p>The site in six steps, or a short tour of one page. Progress is kept in this browser.</p><div class="tours">' +
            ''.join('<div class="tour"><div class="h">%s%s<span class="sp"></span><span class="pill %s">%s</span></div><span class="note">%s</span><div class="row"><button class="btn sm %s">%s</button></div></div>' % (I(ic, 18), n, pc, p, d, bc, b) for ic, n, pc, p, d, bc, b in [
                ("home", "Home", "ok", "Done", "Download, what the app does and the dim sum surprise.", "o", "Take it again"),
                ("pages", "Docs", "warn", "Step 2 of 4", "Categories, articles, contents and the status table.", "p", "Resume"),
                ("widgets", "Web studio", "", "Not started", "Library, canvas, widths, layers, inspector, undo, export and deploy.", "o", "Start"),
                ("star", "Gallery", "", "Not started", "Every screenshot of the real app, filtered by area.", "o", "Start"),
                ("tune", "Settings", "", "Not started", "Language, humour, theme, accent, text size and locks.", "o", "Start")]) + '</div></div></div>')
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board">' + head(2, "Take a tour: the project site",
                                         "The same coach card on the project site: the site tour from the header, a short tour on each page, all from the Ctrl+Shift+F palette and Settings, with progress kept in the browser. The web studio's own tour is one of them. Try the Tweaks: state.") +
            '<div class="win"><sc-if value="{{ isSiteStep }}" hint-placeholder-val="{{ true }}">' + step + '</sc-if>'
            '<sc-if value="{{ isSitePick }}" hint-placeholder-val="{{ false }}">' + pick + '</sc-if></div>' +
            ANN([("Offered, never forced", "The first visit offers the tour in a toast; closing it never blocks the page, and it is always one palette search away."),
                 ("Every page", "Home, docs, the web studio, gallery, settings, Base64 and quicktype each have their own short tour; the site tour links them."),
                 ("Same words, three modes", "Every step follows the site's English, Cantonese and both modes, and the ring keeps contrast in light and dark.")]) +
            '</div></div>')


SCRIPT = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, s = p.state || "step";
    return { accent: p.accent || "#6FDBB4", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "",
      pulse: p.motion === false ? "" : "pulse",
      isStep: s === "step", isMissing: s === "missing step", isPick: s === "tours in Help", isPalette: s === "palette",
      isSiteStep: s !== "tours in Settings", isSitePick: s === "tours in Settings" };
  }
}
"""
PROPS1 = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"state":{"editor":"enum","options":["step","missing step","tours in Help","palette"],"default":"step"},"$preview":{"width":1440,"height":1000}}'
PROPS2 = '{"accent":{"editor":"color","default":"#6FDBB4","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"state":{"editor":"enum","options":["step","tours in Settings"],"default":"step"},"$preview":{"width":1440,"height":820}}'


def build_app(fonts):
    return page("Take a tour: the control centre", board_app(), PROPS1, SCRIPT, CSS, fonts)


def build_site(fonts):
    return page("Take a tour: the project site", board_site(), PROPS2, SCRIPT, CSS, fonts)
