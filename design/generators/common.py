"""Shared head, style and icon sprite for the web studio boards (web app builder)."""

FONT_ROBOTO_REPO = "./fonts/roboto-latin-1404ca34.woff2"
FONT_MONO_REPO = "./fonts/roboto-mono-latin-b81cd551.woff2"
FONT_ROBOTO_BLOB = "/_blob/a6b6358f352751dc8dbd607d1aa282a7"
FONT_MONO_BLOB = "/_blob/0c0ccb477856718b65a38593951270ac"

CSS = r"""
@font-face{font-family:'Roboto';src:url('__ROBOTO__') format('woff2');font-weight:100 900;font-style:normal}
@font-face{font-family:'Roboto Mono';src:url('__MONO__') format('woff2');font-weight:100 700;font-style:normal}
body{margin:0;background:#0A0F0D}
*{box-sizing:border-box}
.root{color-scheme:dark;--primary:var(--accent);--on-primary:color-mix(in srgb,var(--accent) 16%,#000);--primary-container:color-mix(in srgb,var(--accent) 30%,#0F1512);--on-primary-container:color-mix(in srgb,var(--accent) 52%,#fff);--secondary-container:#354B41;--on-secondary-container:#CFE9DB;--tertiary-container:#244C5D;--on-tertiary-container:#C2E8FD;--ground:#0A0F0D;--surface:#0F1512;--low:#171D1A;--container:#1B211E;--high:#262B28;--highest:#303633;--on-surface:#DEE4DF;--on-variant:#BFC9C2;--outline:#89938C;--outline-variant:#404943;--amber:#FFB95F;--amber-wash:#3B2A12;--on-amber-wash:#FFDDB8;--danger:#FFB4AB;--danger-wash:#93000A;--on-danger-wash:#FFDAD6;--sel:#8AB4FF;--guide:#FF8FB1;--shadow:0 18px 40px rgba(0,0,0,.5),0 2px 6px rgba(0,0,0,.35)}
.root.light{color-scheme:light;--primary:color-mix(in srgb,var(--accent) 46%,#000);--on-primary:#FFFFFF;--primary-container:color-mix(in srgb,var(--accent) 40%,#fff);--on-primary-container:color-mix(in srgb,var(--accent) 20%,#000);--secondary-container:#CFE9DB;--on-secondary-container:#09201A;--tertiary-container:#C2E8FD;--on-tertiary-container:#001F2A;--ground:#E9EFEA;--surface:#F5FBF6;--low:#EFF5F0;--container:#E9EFEA;--high:#FFFFFF;--highest:#DEE4DF;--on-surface:#171D1A;--on-variant:#404943;--outline:#5F6862;--outline-variant:#BFC9C2;--amber:#855300;--amber-wash:#FFDDB8;--on-amber-wash:#2A1800;--danger:#BA1A1A;--danger-wash:#FFDAD6;--on-danger-wash:#410002;--sel:#1F5FCC;--guide:#C2185B;--shadow:0 18px 40px rgba(0,0,0,.14),0 2px 6px rgba(0,0,0,.08)}
.root{background:var(--surface);color:var(--on-surface);font-family:'Roboto','Segoe UI Variable Text','Segoe UI',system-ui,sans-serif;font-size:14px;line-height:1.4;-webkit-font-smoothing:antialiased;min-width:100%}
button{font:inherit;color:inherit;border:0;background:none;padding:0;cursor:pointer}
input,select{font:inherit;color:inherit}
.i{flex:none;display:inline-block;vertical-align:middle;fill:none;stroke:currentColor;stroke-width:1.8;stroke-linecap:round;stroke-linejoin:round}
.mono{font-family:'Roboto Mono',Consolas,monospace}
.muted{color:var(--on-variant)}
.row{display:flex;align-items:center;gap:10px}
.sp{flex:1;min-width:0}
.board{padding:40px 48px 56px;max-width:1440px}
.bh{display:flex;align-items:flex-start;gap:16px;margin-bottom:28px;flex-wrap:wrap}
.bh .no{width:40px;height:40px;border-radius:20px;background:var(--secondary-container);color:var(--on-secondary-container);display:flex;align-items:center;justify-content:center;font-weight:500;font-size:16px;flex:none}
.bh h1{margin:0;font-size:28px;line-height:36px;font-weight:400}
.bh p{margin:4px 0 0;max-width:900px;color:var(--on-variant);font-size:14px;line-height:21px}
.btn{height:40px;padding:0 20px;border-radius:20px;display:inline-flex;align-items:center;justify-content:center;gap:8px;font-size:14px;font-weight:500;line-height:1;white-space:nowrap;background:var(--secondary-container);color:var(--on-secondary-container);transition:background-color .2s cubic-bezier(.2,0,0,1),box-shadow .2s,transform .35s cubic-bezier(.34,1.56,.64,1)}
.btn:hover{background:color-mix(in srgb,var(--on-secondary-container) 10%,var(--secondary-container))}
.btn:active{transform:scale(.96)}
.btn.p{background:var(--primary);color:var(--on-primary)}
.btn.g{background:transparent;color:var(--primary);padding:0 14px}
.btn.o{background:transparent;border:1px solid var(--outline-variant);color:var(--primary)}
.btn.d{background:var(--danger-wash);color:var(--on-danger-wash)}
.btn.sm{height:32px;padding:0 14px;font-size:13px}
.btn:focus-visible,.ibtn:focus-visible,.chip:focus-visible,.tile:focus-visible,.lrow:focus-visible,.tgt:focus-visible,.seg button:focus-visible,.itab:focus-visible{outline:none;box-shadow:0 0 0 2px var(--surface),0 0 0 4px var(--primary)}
.ibtn{width:40px;height:40px;border-radius:20px;display:inline-flex;align-items:center;justify-content:center;color:var(--on-variant);flex:none;transition:background-color .2s}
.ibtn:hover{background:color-mix(in srgb,var(--on-variant) 12%,transparent)}
.ibtn.sm{width:32px;height:32px;border-radius:16px}
.chip{height:32px;padding:0 12px;border-radius:8px;display:inline-flex;align-items:center;gap:6px;font-size:13px;font-weight:500;line-height:1;border:1px solid var(--outline-variant);color:var(--on-variant);white-space:nowrap;transition:background-color .22s cubic-bezier(.2,0,0,1),color .22s}
.chip.on{background:var(--secondary-container);color:var(--on-secondary-container);border-color:transparent}
.pill{display:inline-flex;align-items:center;gap:5px;height:24px;padding:0 10px;border-radius:12px;font-size:12px;font-weight:500;line-height:1;background:var(--secondary-container);color:var(--on-secondary-container);white-space:nowrap}
.pill.ok{background:var(--primary-container);color:var(--on-primary-container)}
.pill.warn{background:var(--amber-wash);color:var(--amber)}
.pill.bad{background:var(--danger-wash);color:var(--on-danger-wash)}
.pill.sel{background:color-mix(in srgb,var(--sel) 22%,transparent);color:var(--sel)}
.seg{display:inline-flex;border:1px solid var(--outline);border-radius:20px;overflow:hidden;flex:none}
.seg button{height:36px;padding:0 14px;display:inline-flex;align-items:center;gap:6px;font-size:13px;font-weight:500;color:var(--on-variant);border-right:1px solid var(--outline-variant);transition:background-color .22s}
.seg button:last-child{border-right:0}
.seg button.on{background:var(--secondary-container);color:var(--on-secondary-container)}
.field{display:flex;flex-direction:column;gap:6px;min-width:0}
.field label{font-size:12px;font-weight:500;color:var(--on-variant)}
.inp{height:40px;border-radius:12px;background:var(--low);border:1px solid var(--outline-variant);padding:0 12px;display:flex;align-items:center;gap:8px;font-size:13.5px;min-width:0}
.inp.focus{border:2px solid var(--primary);padding:0 11px}
.inp .ov{width:8px;height:8px;border-radius:4px;background:var(--sel);flex:none}
.card{background:var(--container);border:1px solid var(--outline-variant);border-radius:24px;padding:20px 22px;min-width:0}
.card .ct{font-size:18px;line-height:24px;font-weight:500;margin:0}
.card .cs{font-size:12.5px;line-height:18px;color:var(--on-variant);margin:2px 0 14px}
.sw{width:44px;height:26px;border-radius:13px;border:2px solid var(--outline);background:var(--highest);position:relative;flex:none;display:inline-block}
.sw::after{content:"";position:absolute;top:50%;left:4px;width:12px;height:12px;border-radius:6px;background:var(--outline);transform:translateY(-50%)}
.sw.on{background:var(--primary);border-color:var(--primary)}
.sw.on::after{left:21px;width:16px;height:16px;border-radius:8px;background:var(--on-primary)}
.ann{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:20px;margin-top:28px}
.ann .a{display:flex;gap:12px;align-items:flex-start}
.ann .k{width:26px;height:26px;border-radius:13px;background:var(--secondary-container);color:var(--on-secondary-container);font-size:12.5px;font-weight:500;display:flex;align-items:center;justify-content:center;flex:none}
.ann b{display:block;font-weight:500;font-size:14px;line-height:20px}
.ann span{display:block;color:var(--on-variant);font-size:12.5px;line-height:18px;margin-top:2px}
.win{border:1px solid var(--outline-variant);border-radius:20px;overflow:hidden;background:var(--surface);box-shadow:var(--shadow)}
.tbar{height:56px;display:flex;align-items:center;gap:10px;padding:0 12px 0 16px;background:var(--low);border-bottom:1px solid var(--outline-variant);flex-wrap:wrap;min-height:56px}
.logo{width:30px;height:30px;border-radius:9px;background:var(--primary);color:var(--on-primary);display:flex;align-items:center;justify-content:center;flex:none}
.tt{font-weight:500;font-size:15px}
.kbd{font-family:'Roboto Mono',monospace;font-size:11px;line-height:1;padding:3px 6px;border-radius:6px;border:1px solid var(--outline-variant);color:var(--on-variant);background:var(--low);white-space:nowrap}
.sbar{height:32px;display:flex;align-items:center;gap:16px;padding:0 16px;background:var(--low);border-top:1px solid var(--outline-variant);font-size:12px;color:var(--on-variant);white-space:nowrap;overflow:hidden}
.dot{width:8px;height:8px;border-radius:4px;background:var(--primary);flex:none}
.dot.live{animation:breathe 2.4s infinite}
@keyframes breathe{0%{box-shadow:0 0 0 0 color-mix(in srgb,var(--primary) 55%,transparent)}70%{box-shadow:0 0 0 5px transparent}100%{box-shadow:0 0 0 0 transparent}}
@keyframes rise{from{opacity:0;transform:translateY(14px)}to{opacity:1;transform:none}}
@keyframes pop{0%{transform:scale(.7);opacity:0}60%{transform:scale(1.08);opacity:1}100%{transform:scale(1)}}
@keyframes march{to{stroke-dashoffset:-16}}
@keyframes slidein{from{opacity:0;transform:translateX(18px)}to{opacity:1;transform:none}}
@keyframes grow{from{transform:scaleX(0)}to{transform:scaleX(1)}}
@keyframes float{0%,100%{transform:translate(0,0) rotate(-2deg)}50%{transform:translate(6px,-4px) rotate(1deg)}}
@keyframes blink{0%,100%{opacity:1}50%{opacity:.35}}
@keyframes shimmer{0%{background-position:-240px 0}100%{background-position:240px 0}}
.rise{animation:rise .42s cubic-bezier(.05,.7,.1,1) both}
.still *,.still *::before,.still *::after{animation:none!important;transition:none!important}
@media (prefers-reduced-motion:reduce){*,*::before,*::after{animation:none!important;transition:none!important}}
"""

# Stroke icons, 24 px grid, drawn for these boards.
ICONS = {
    "web": '<rect x="3" y="4" width="18" height="16" rx="3"/><path d="M3 9h18"/><circle cx="6.5" cy="6.5" r=".6"/><circle cx="9" cy="6.5" r=".6"/>',
    "undo": '<path d="M9 14 4 9l5-5"/><path d="M4 9h11a5 5 0 0 1 0 10h-3"/>',
    "redo": '<path d="m15 14 5-5-5-5"/><path d="M20 9H9a5 5 0 0 0 0 10h3"/>',
    "desktop": '<rect x="3" y="4" width="18" height="12" rx="2"/><path d="M8 20h8M12 16v4"/>',
    "tablet": '<rect x="5" y="3" width="14" height="18" rx="2"/><path d="M11 18h2"/>',
    "phone": '<rect x="7" y="3" width="10" height="18" rx="2"/><path d="M11 18h2"/>',
    "play": '<path d="M7 5v14l11-7z"/>',
    "rocket": '<path d="M5 15c-1 1-1.5 4-1.5 4s3-.5 4-1.5"/><path d="M14 4c3-1 6-1 6-1s0 3-1 6l-6 6-5-5z"/><path d="M9 10 6 9l-2 2 4 1M14 15l1 3-2 2-1-4"/><circle cx="15.5" cy="8.5" r="1.3"/>',
    "search": '<circle cx="11" cy="11" r="6"/><path d="m20 20-4.3-4.3"/>',
    "layers": '<path d="m12 3 9 5-9 5-9-5z"/><path d="m3 13 9 5 9-5"/>',
    "widgets": '<rect x="4" y="4" width="7" height="7" rx="1.5"/><rect x="13" y="4" width="7" height="7" rx="1.5"/><rect x="4" y="13" width="7" height="7" rx="1.5"/><path d="M16.5 13v7M13 16.5h7"/>',
    "pages": '<path d="M7 3h7l5 5v13H7z"/><path d="M14 3v5h5"/>',
    "section": '<rect x="3" y="5" width="18" height="14" rx="2"/><path d="M3 10h18"/>',
    "container": '<rect x="4" y="4" width="16" height="16" rx="2" stroke-dasharray="3 2"/>',
    "stack": '<rect x="5" y="4" width="14" height="4" rx="1"/><rect x="5" y="10" width="14" height="4" rx="1"/><rect x="5" y="16" width="14" height="4" rx="1"/>',
    "grid": '<rect x="4" y="4" width="7" height="7" rx="1"/><rect x="13" y="4" width="7" height="7" rx="1"/><rect x="4" y="13" width="7" height="7" rx="1"/><rect x="13" y="13" width="7" height="7" rx="1"/>',
    "columns": '<rect x="3" y="5" width="5" height="14" rx="1"/><rect x="9.5" y="5" width="5" height="14" rx="1"/><rect x="16" y="5" width="5" height="14" rx="1"/>',
    "heading": '<path d="M6 5v14M18 5v14M6 12h12"/>',
    "text": '<path d="M5 6h14M5 10h14M5 14h10M5 18h7"/>',
    "rich": '<path d="M5 6h14M5 10h9M5 14h14M5 18h6"/><path d="m17 16 2 2 3-4"/>',
    "image": '<rect x="3" y="5" width="18" height="14" rx="2"/><circle cx="9" cy="10" r="1.6"/><path d="m21 16-5-5-8 8"/>',
    "video": '<rect x="3" y="6" width="13" height="12" rx="2"/><path d="m16 10 5-3v10l-5-3"/>',
    "star": '<path d="m12 4 2.4 5 5.6.6-4.2 3.8 1.2 5.6L12 16.3 7 19l1.2-5.6L4 9.6 9.6 9z"/>',
    "button": '<rect x="3" y="8" width="18" height="8" rx="4"/><path d="M8 12h8"/>',
    "link": '<path d="M10 14a4 4 0 0 0 5.7 0l3-3a4 4 0 0 0-5.7-5.7l-1 1"/><path d="M14 10a4 4 0 0 0-5.7 0l-3 3a4 4 0 0 0 5.7 5.7l1-1"/>',
    "nav": '<rect x="3" y="5" width="18" height="5" rx="1.5"/><path d="M6 7.5h3M13 7.5h2M17 7.5h1"/><path d="M3 14h18M3 18h12" stroke-dasharray="2 2"/>',
    "menu": '<path d="M4 7h16M4 12h16M4 17h16"/>',
    "footer": '<path d="M3 5h18M3 9h18" stroke-dasharray="2 2"/><rect x="3" y="14" width="18" height="5" rx="1.5"/>',
    "card": '<rect x="4" y="4" width="16" height="16" rx="3"/><path d="M4 11h16M7 14h7M7 17h4"/>',
    "list": '<path d="M9 6h11M9 12h11M9 18h11"/><circle cx="5" cy="6" r="1"/><circle cx="5" cy="12" r="1"/><circle cx="5" cy="18" r="1"/>',
    "table": '<rect x="3" y="5" width="18" height="14" rx="2"/><path d="M3 10h18M3 15h18M9 5v14"/>',
    "tabs": '<path d="M3 19V8h6V5h6v3h6v11z"/><path d="M9 8h6"/>',
    "accordion": '<rect x="3" y="4" width="18" height="5" rx="1.5"/><rect x="3" y="11" width="18" height="9" rx="1.5"/><path d="m15 6 1.5 1L18 6"/>',
    "carousel": '<rect x="6" y="5" width="12" height="14" rx="2"/><path d="M3 8v8M21 8v8"/>',
    "gallery": '<rect x="3" y="3" width="8" height="8" rx="1.5"/><rect x="13" y="3" width="8" height="8" rx="1.5"/><rect x="3" y="13" width="8" height="8" rx="1.5"/><rect x="13" y="13" width="8" height="8" rx="1.5"/>',
    "form": '<rect x="4" y="3" width="16" height="18" rx="2"/><path d="M8 8h8M8 12h8M8 16h4"/>',
    "input": '<rect x="3" y="7" width="18" height="10" rx="2"/><path d="M7 10v4"/>',
    "select": '<rect x="3" y="7" width="18" height="10" rx="2"/><path d="m14 11 2 2 2-2"/>',
    "check": '<path d="m5 12 5 5 9-10"/>',
    "checkbox": '<rect x="4" y="4" width="16" height="16" rx="3"/><path d="m8 12 3 3 5-6"/>',
    "switch": '<rect x="3" y="7" width="18" height="10" rx="5"/><circle cx="16" cy="12" r="3"/>',
    "chart": '<path d="M4 20V4M4 20h16"/><path d="m7 15 4-4 3 3 5-6"/>',
    "map": '<path d="m3 6 6-2 6 2 6-2v14l-6 2-6-2-6 2z"/><path d="M9 4v14M15 6v14"/>',
    "code": '<path d="m8 8-4 4 4 4M16 8l4 4-4 4M13 6l-2 12"/>',
    "price": '<path d="M12 3v18"/><path d="M16 7H10a2.5 2.5 0 0 0 0 5h4a2.5 2.5 0 0 1 0 5H8"/>',
    "quote": '<path d="M7 11h4v6H5v-4a6 6 0 0 1 4-6M17 11h4v6h-6v-4a6 6 0 0 1 4-6"/>',
    "space": '<path d="M12 4v16M8 8l4-4 4 4M8 16l4 4 4-4"/>',
    "drag": '<circle cx="9" cy="6" r="1"/><circle cx="15" cy="6" r="1"/><circle cx="9" cy="12" r="1"/><circle cx="15" cy="12" r="1"/><circle cx="9" cy="18" r="1"/><circle cx="15" cy="18" r="1"/>',
    "eye": '<path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12z"/><circle cx="12" cy="12" r="3"/>',
    "lock": '<rect x="5" y="11" width="14" height="10" rx="2"/><path d="M8 11V8a4 4 0 0 1 8 0v3"/>',
    "chevron": '<path d="m9 6 6 6-6 6"/>',
    "down": '<path d="m6 9 6 6 6-6"/>',
    "plus": '<path d="M12 5v14M5 12h14"/>',
    "close": '<path d="M6 6l12 12M18 6 6 18"/>',
    "bolt": '<path d="M13 3 5 14h6l-1 7 8-11h-6z"/>',
    "data": '<ellipse cx="12" cy="6" rx="7" ry="3"/><path d="M5 6v12c0 1.7 3.1 3 7 3s7-1.3 7-3V6M5 12c0 1.7 3.1 3 7 3s7-1.3 7-3"/>',
    "a11y": '<circle cx="12" cy="4.5" r="1.6"/><path d="M5 8l7 1.5L19 8M12 9.5V14l-3 6M12 14l3 6"/>',
    "palette": '<path d="M12 3a9 9 0 0 0 0 18c1.1 0 1.6-.9 1.2-1.8-.5-1.1.2-2.2 1.4-2.2H17a4 4 0 0 0 4-4c0-5.5-4-10-9-10z"/><circle cx="7.5" cy="11" r="1"/><circle cx="10" cy="7" r="1"/><circle cx="14.5" cy="7" r="1"/>',
    "layout": '<rect x="3" y="3" width="18" height="18" rx="2"/><path d="M3 9h18M9 9v12"/>',
    "states": '<circle cx="12" cy="12" r="8"/><path d="M12 4v16" /><path d="M12 4a8 8 0 0 1 0 16z" fill="currentColor" stroke="none" opacity=".35"/>',
    "responsive": '<rect x="2" y="5" width="13" height="10" rx="1.5"/><rect x="16" y="8" width="6" height="11" rx="1.5"/><path d="M6 19h6"/>',
    "advanced": '<path d="M12 8a4 4 0 1 0 0 8 4 4 0 0 0 0-8z"/><path d="M12 2v3M12 19v3M4.2 4.2l2.1 2.1M17.7 17.7l2.1 2.1M2 12h3M19 12h3M4.2 19.8l2.1-2.1M17.7 6.3l2.1-2.1"/>',
    "content": '<path d="M5 4h14v16H5z"/><path d="M8 8h8M8 12h8M8 16h5"/>',
    "docker": '<path d="M3 12h16c1 0 2-.5 2.5-1.5-.8-.6-2-.5-2.5 0-.3-1.2-1.2-2-2-2.3l-.5 1.8H3c0 4.5 3 8 8.5 8 4.5 0 7-2.3 8-4"/><path d="M6 9h2v3M9 9h2v3M12 9h2v3M9 6h2v3M12 6h2v3"/>',
    "server": '<rect x="3" y="4" width="18" height="7" rx="2"/><rect x="3" y="13" width="18" height="7" rx="2"/><circle cx="7" cy="7.5" r=".8"/><circle cx="7" cy="16.5" r=".8"/>',
    "chip": '<rect x="6" y="6" width="12" height="12" rx="2"/><path d="M9 2v4M15 2v4M9 18v4M15 18v4M2 9h4M2 15h4M18 9h4M18 15h4"/>',
    "cloud": '<path d="M7 18a4.5 4.5 0 0 1-.5-9A6 6 0 0 1 18 8.5a4.5 4.5 0 0 1-.5 9.5z"/>',
    "disc": '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="2.5"/>',
    "history": '<path d="M3 12a9 9 0 1 0 3-6.7L3 8"/><path d="M3 3v5h5M12 7v5l3 2"/>',
    "warn": '<path d="M12 3 2 20h20z"/><path d="M12 10v4M12 17v.5"/>',
    "open": '<path d="M14 4h6v6M20 4l-9 9"/><path d="M18 14v5a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V7a1 1 0 0 1 1-1h5"/>',
    "copy": '<rect x="8" y="8" width="12" height="12" rx="2"/><path d="M16 8V5a1 1 0 0 0-1-1H5a1 1 0 0 0-1 1v10a1 1 0 0 0 1 1h3"/>',
    "shield": '<path d="M12 3 5 6v5c0 4.5 3 8.5 7 10 4-1.5 7-5.5 7-10V6z"/><path d="m9 12 2 2 4-4"/>',
    "key": '<circle cx="8" cy="15" r="4"/><path d="m11 12 9-9M17 6l3 3M14 9l2 2"/>',
    "tune": '<path d="M4 7h10M18 7h2M4 17h4M12 17h8"/><circle cx="16" cy="7" r="2"/><circle cx="10" cy="17" r="2"/>',
    "wand": '<path d="m4 20 11-11M14 4l1 2 2 1-2 1-1 2-1-2-2-1 2-1zM19 11l.7 1.3L21 13l-1.3.7L19 15l-.7-1.3L17 13l1.3-.7z"/>',
    "import": '<path d="M12 3v12M7 10l5 5 5-5"/><path d="M4 17v3h16v-3"/>',
    "sync": '<path d="M20 12a8 8 0 0 1-14.3 5M4 12a8 8 0 0 1 14.3-5"/><path d="M18 3v4h-4M6 21v-4h4"/>',
    "dock": '<rect x="3" y="4" width="18" height="16" rx="2"/><path d="M9 4v16M3 14h6"/>',
    "font": '<path d="M4 20 10 4h1l6 16M6.5 14h8"/>',
    "border": '<rect x="4" y="4" width="16" height="16" rx="4" stroke-dasharray="4 2"/>',
    "shadow": '<rect x="4" y="4" width="13" height="13" rx="2"/><path d="M8 20h10a2 2 0 0 0 2-2V8" opacity=".6"/>',
    "type": '<path d="M5 6V4h14v2M12 4v16M9 20h6"/>',
    "scale": '<path d="M4 20h16M6 20V10M10 20V6M14 20v-8M18 20v-4"/>',
    "package": '<path d="m12 3 8 4.5v9L12 21l-8-4.5v-9z"/><path d="m4 7.5 8 4.5 8-4.5M12 12v9"/>',
    "folder": '<path d="M3 7a2 2 0 0 1 2-2h4l2 2h8a2 2 0 0 1 2 2v8a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"/>',
    "file": '<path d="M7 3h7l5 5v13H7z"/><path d="M14 3v5h5"/>',
    "power": '<path d="M12 3v8"/><path d="M6.3 7.3a8 8 0 1 0 11.4 0"/>',
    "camera": '<rect x="3" y="7" width="18" height="13" rx="2"/><path d="M8 7l2-3h4l2 3"/><circle cx="12" cy="13.5" r="3.5"/>',
    "terminal": '<rect x="3" y="4" width="18" height="16" rx="2"/><path d="m7 9 3 3-3 3M13 15h4"/>',
    "trash": '<path d="M4 7h16M10 11v6M14 11v6M6 7l1 13h10l1-13M9 7V4h6v3"/>',
    "stop": '<rect x="6" y="6" width="12" height="12" rx="2"/>',
    "restart": '<path d="M4 12a8 8 0 1 0 2.3-5.7L4 8.5"/><path d="M4 4v4.5h4.5"/>',
    "net": '<circle cx="12" cy="5" r="2"/><circle cx="5" cy="19" r="2"/><circle cx="19" cy="19" r="2"/><path d="M12 7v5M12 12l-6 5M12 12l6 5"/>',
    "monitor": '<rect x="3" y="4" width="18" height="12" rx="2"/><path d="M8 20h8M12 16v4"/><path d="m9 10 2 2 4-4"/>',
}


def sprite(names):
    out = ['<svg width="0" height="0" style="position:absolute" aria-hidden="true">']
    for n in names:
        out.append('<symbol id="i-%s" viewBox="0 0 24 24">%s</symbol>' % (n, ICONS[n]))
    out.append('</svg>')
    return ''.join(out)


def icon(name, size=18, extra=''):
    return '<svg class="i" width="%d" height="%d" aria-hidden="true"%s><use href="#i-%s"></use></svg>' % (size, size, extra, name)


def page(title, body, props, script, css_extra, fonts='repo', w=1440, h=1200):
    css = CSS + css_extra
    if fonts == 'repo':
        css = css.replace('__ROBOTO__', FONT_ROBOTO_REPO).replace('__MONO__', FONT_MONO_REPO)
    else:
        css = css.replace('__ROBOTO__', FONT_ROBOTO_BLOB).replace('__MONO__', FONT_MONO_BLOB)
    return ('<!doctype html>\n<html lang="en">\n<head>\n<meta charset="utf-8">\n<title>%s</title>\n<script src="./support.js"></script>\n</head>\n<body>\n<x-dc>\n<helmet>\n<style>%s</style>\n</helmet>\n%s\n</x-dc>\n'
            "<script type=\"text/x-dc\" data-dc-script data-props='%s'>\n%s\n</script>\n</body>\n</html>\n") % (title, css, body, props, script)
