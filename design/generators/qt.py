from common import page, sprite, icon as I

ICONS_USED = ["code", "data", "lock", "shield", "check", "close", "warn", "open", "copy", "chevron", "search", "layers", "table", "list", "eye", "wand", "import", "tune", "web"]

CSS = r"""
.qa{display:grid;grid-template-columns:minmax(0,380px) minmax(0,1fr);gap:28px;align-items:start}
@media (max-width:1100px){.qa{grid-template-columns:minmax(0,1fr)}}
.tcard{background:var(--container);border:1px solid var(--outline-variant);border-radius:20px;padding:22px 24px}
.tcard h3{margin:0;font-size:18px;line-height:24px;font-weight:500}
.tcard p{margin:4px 0 14px;font-size:13px;line-height:19px;color:var(--on-variant)}
.chips{display:flex;flex-wrap:wrap;gap:6px;margin-bottom:14px}
.host{border:1px solid var(--outline-variant);border-radius:20px;overflow:hidden;background:#0D0F14;box-shadow:var(--shadow)}
.hbar{height:52px;display:flex;align-items:center;gap:10px;padding:0 12px 0 16px;background:var(--low);border-bottom:1px solid var(--outline-variant);flex-wrap:wrap}
.studio{display:grid;grid-template-columns:200px minmax(0,1fr) minmax(0,1fr);min-height:440px;color:#E6E8F0;font-size:13px}
.snav{background:#12151C;border-right:1px solid #262B36;padding:16px 10px}
.snav .it{display:flex;gap:10px;align-items:center;padding:9px 12px;border-radius:12px;color:#A8AEBF;margin-bottom:2px}
.snav .it.on{background:#2A2F45;color:#E6E8F0}
.pane{padding:14px 16px;border-right:1px solid #262B36;min-width:0}
.pane:last-child{border-right:0}
.ph{display:flex;align-items:center;gap:8px;margin-bottom:10px;font-size:12px;color:#A8AEBF;text-transform:uppercase;letter-spacing:.4px;flex-wrap:wrap}
.sel{display:inline-flex;align-items:center;gap:6px;padding:6px 10px;border-radius:10px;background:#1B1F2A;border:1px solid #2F3545;color:#E6E8F0;font-size:12.5px;text-transform:none;letter-spacing:0}
.code{font-family:'Roboto Mono',monospace;font-size:12px;line-height:19px;white-space:pre;overflow:hidden;color:#C9CEDD}
.code .k{color:#B39DFF}.code .s{color:#7EE2B8}.code .n{color:#FFCF8A}.code .t{color:#8AB4FF}.code .c{color:#6B7286}
.ln{color:#4A5063;display:inline-block;width:22px}
.state{border-radius:16px;padding:16px 18px;border:1px solid var(--outline-variant);background:var(--container);margin-top:14px;font-size:13px;line-height:19px}
.state b{display:block;font-size:14.5px;font-weight:500;margin-bottom:4px}
"""

SRC = [('<span class="c">// paste a sample</span>',), ('{',), ('  <span class="s">"id"</span>: <span class="n">42</span>,',), ('  <span class="s">"name"</span>: <span class="s">"Harbour Café"</span>,',), ('  <span class="s">"open"</span>: <span class="k">true</span>,',), ('  <span class="s">"tags"</span>: [<span class="s">"bakery"</span>, <span class="s">"coffee"</span>],',), ('  <span class="s">"opened"</span>: <span class="s">"2019-04-02"</span>',), ('}',)]
OUT = [('<span class="k">public partial class</span> <span class="t">Shop</span>',), ('{',), ('    [<span class="t">JsonProperty</span>(<span class="s">"id"</span>)]',), ('    <span class="k">public</span> <span class="t">long</span> Id { <span class="k">get</span>; <span class="k">set</span>; }',), ('    [<span class="t">JsonProperty</span>(<span class="s">"name"</span>)]',), ('    <span class="k">public</span> <span class="t">string</span> Name { <span class="k">get</span>; <span class="k">set</span>; }',), ('    [<span class="t">JsonProperty</span>(<span class="s">"open"</span>)]',), ('    <span class="k">public</span> <span class="t">bool</span> Open { <span class="k">get</span>; <span class="k">set</span>; }',), ('    [<span class="t">JsonProperty</span>(<span class="s">"tags"</span>)]',), ('    <span class="k">public</span> <span class="t">string</span>[] Tags { <span class="k">get</span>; <span class="k">set</span>; }',), ('    [<span class="t">JsonProperty</span>(<span class="s">"opened"</span>)]',), ('    <span class="k">public</span> <span class="t">DateTimeOffset</span> Opened { <span class="k">get</span>; <span class="k">set</span>; }',), ('}',)]


def code(lines):
    return '<div class="code">' + "".join('<div><span class="ln">%d</span>%s</div>' % (i + 1, l[0]) for i, l in enumerate(lines)) + '</div>'


def body():
    return ('<div class="root {{ themeClass }} {{ motionCls }}" style="--accent: {{ accent }}">' + sprite(ICONS_USED) +
            '<div class="board"><div class="bh"><span class="no">1</span><div><h1>quicktype Studio inside Monitoring Tools</h1>'
            '<p>The complete quicktype Studio, the reference app’s own interface, built from a pinned version and hosted in its own window. It is served only from inside the app and every network request is blocked, so pasted data never leaves this computer. Try the Tweaks: state.</p></div></div>'
            '<div class="qa"><div>'
            '<div class="tcard"><h3>Types from JSON, and a JSON editor</h3><p>quicktype Studio turns JSON, JSON Schema and GraphQL into typed models with serializers in 27 languages, live as you type, and edits JSON in tree, code, split and table views.</p>'
            '<div class="chips"><span class="pill">27 languages</span><span class="pill">JSON editor</span><span class="pill ok">' + I("lock", 12) + 'Nothing is sent</span></div>'
            '<div class="row" style="flex-wrap:wrap"><button class="btn p">' + I("code", 18) + 'Open quicktype Studio</button><button class="btn o">' + I("import", 18) + 'Open a JSON file…</button></div></div>'
            '<sc-if value="{{ isMissing }}" hint-placeholder-val="{{ false }}"><div class="state"><b>' + I("warn", 16) + ' WebView2 is not installed</b>The studio runs in Microsoft’s WebView2, which comes with Windows 11 and most Windows 10 updates. Install the WebView2 Runtime from Microsoft, then open it again.<div class="row" style="margin-top:10px"><button class="btn o sm">' + I("open", 16) + 'Get WebView2</button></div></div></sc-if>'
            '<sc-if value="{{ isNoBundle }}" hint-placeholder-val="{{ false }}"><div class="state"><b>' + I("warn", 16) + ' This build has no studio inside</b>Builds made on a computer without the studio step leave it out. Release builds always include it.</div></sc-if>'
            '</div>'
            '<div class="host"><div class="hbar"><span class="logo">' + I("code", 18) + '</span><span class="tt">quicktype Studio</span><span class="chip">24.0.0 · 7c9fb26</span><span class="sp"></span>'
            '<span class="pill ok">' + I("shield", 14) + 'Offline · nothing leaves this computer</span><button class="ibtn" aria-label="Close">' + I("close", 20) + '</button></div>'
            '<div class="studio"><div class="snav">'
            '<div class="it on">' + I("wand", 16) + 'Generate</div><div class="it">' + I("data", 16) + 'JSON editor</div><div class="it">' + I("tune", 16) + 'Settings</div><div class="it">' + I("list", 16) + 'Docs</div></div>'
            '<div class="pane"><div class="ph">Source <span class="sel">JSON</span><span class="sel">Shop</span></div>' + code(SRC) + '</div>'
            '<div class="pane"><div class="ph">Output <span class="sel">C#</span><span class="sel">Newtonsoft</span><span class="sp"></span><span class="sel">' + I("copy", 14) + 'Copy</span></div>' + code(OUT) + '</div>'
            '</div></div></div>'
            '<div class="ann">'
            '<div class="a"><span class="k">1</span><div><b>The reference app, not a copy of it</b><span>Built from quicktype Studio at a pinned commit, so the generator, the JSON editor and every option are the reference’s own.</span></div></div>'
            '<div class="a"><span class="k">2</span><div><b>Local only</b><span>Files are served from inside the app; any other request is blocked and links open in your browser instead.</span></div></div>'
            '<div class="a"><span class="k">3</span><div><b>Says why when it cannot run</b><span>No WebView2, or a build without the studio, shows the exact reason; TypeScript input says it needs the compiler.</span></div></div>'
            '</div></div></div>')


SCRIPT = r"""
class Component extends DCLogic {
  renderVals() {
    const p = this.props, s = p.state || "open";
    return { accent: p.accent || "#8AB4FF", motionCls: p.motion === false ? "still" : "", themeClass: p.theme === "light" ? "light" : "", isMissing: s === "nowebview", isNoBundle: s === "nobundle" };
  }
}
"""

PROPS = '{"accent":{"editor":"color","default":"#8AB4FF","options":["#6FDBB4","#8AB4FF","#FFB870","#CFBCFF"]},"motion":{"editor":"boolean","default":true},"theme":{"editor":"enum","options":["dark","light"],"default":"dark"},"state":{"editor":"enum","options":["open","nowebview","nobundle"],"default":"open"},"$preview":{"width":1440,"height":860}}'


def build(fonts):
    return page("quicktype Studio inside Monitoring Tools", body(), PROPS, SCRIPT, CSS, fonts)
