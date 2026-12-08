// The stylesheet and script the second wave of elements needs in the generated site. The app carries the very same text
// (src/MonitoringTools/Core/WebStudio/SiteGenerator.WidgetAssets.cs, written from this file by
// scripts/gen-widget-assets.mjs), and the build checks both write the same site.

export const WIDGETS_CSS = String.raw`.btn-fill{background:var(--brand);color:#fff;padding:10px 20px;border-radius:999px}.btn-line{background:transparent;color:inherit;padding:9px 18px;border-radius:999px;border:1px solid var(--line)}
.sr{position:absolute;width:1px;height:1px;overflow:hidden;clip:rect(0 0 0 0);white-space:nowrap}
.divider{border:0;border-top:1px solid var(--line);margin:24px 0}.divider.labeled{display:flex;align-items:center;gap:12px;border:0;color:#7A6A5C;font-size:.85em}.divider.labeled::before,.divider.labeled::after{content:"";flex:1;border-top:1px solid var(--line)}
.badge{display:inline-block;padding:2px 10px;border-radius:999px;font-size:.8em;font-weight:600;background:#FCE8DD;color:var(--brand)}.badge-neutral{background:#EFE7DE;color:var(--ink)}.badge-success{background:#DCF2E3;color:#1E6B3A}.badge-warning{background:#FBECCC;color:#8A5300}.badge-danger{background:#FBDCD8;color:#A3241B}
.keys kbd{font:600 .85em ui-monospace,monospace;padding:2px 7px;border-radius:6px;border:1px solid var(--line);border-bottom-width:2px;background:#fff;margin:0 2px}
.code{margin:0;border-radius:var(--radius);background:#1F1A16;color:#F3EBE3;overflow:hidden;position:relative}.code figcaption{font-size:.75em;padding:6px 14px;color:#C9B8A6;border-bottom:1px solid #3A312A}.code pre{margin:0;padding:14px;overflow-x:auto}.code .copy{position:absolute;top:6px;right:8px;font:inherit;font-size:.75em;padding:3px 10px;border-radius:999px;border:1px solid #574A3F;background:#2B241E;color:inherit;cursor:pointer}
.callout{border-radius:var(--radius);padding:14px 16px;border-left:4px solid var(--brand);background:#FDF0E8}.callout p{margin:4px 0 0}.callout-neutral{border-color:#9A8A7C;background:#F4EEE8}.callout-success{border-color:#2F855A;background:#E6F4EC}.callout-warning{border-color:#B7791F;background:#FBF1DC}.callout-danger{border-color:#C53030;background:#FBE5E3}
.avatar{display:inline-grid;place-items:center;width:48px;height:48px;border-radius:50%;background:#FCE8DD;color:var(--brand);font-weight:700;text-transform:uppercase;overflow:hidden;object-fit:cover}.avatar abbr{text-decoration:none}
.pull{margin:0;padding:8px 0 8px 20px;border:0;border-left:4px solid var(--brand);border-radius:0;background:none;font-size:1.25em;font-style:italic}.pull p{margin:0}.pull cite{display:block;margin-top:6px;font-size:.7em;font-style:normal;opacity:.75}
.crumbs ol{display:flex;flex-wrap:wrap;gap:6px;list-style:none;margin:0;padding:0;font-size:.9em}.crumbs li+li::before{content:"/";margin-right:6px;opacity:.5}
.pager ul{display:flex;flex-wrap:wrap;gap:6px;list-style:none;margin:0;padding:0}.pager a{display:inline-grid;place-items:center;min-width:36px;height:36px;border-radius:999px;border:1px solid var(--line);text-decoration:none}.pager a[aria-current=page]{background:var(--brand);color:#fff;border-color:transparent}
.social{display:flex;flex-wrap:wrap;gap:12px;list-style:none;margin:0;padding:0}
.toc{border:1px solid var(--line);border-radius:var(--radius);padding:12px 16px}.toc p{margin:0 0 6px;font-weight:600}.toc ul{margin:0;padding-left:18px}.toc .sub{margin-left:14px}
.announce{display:flex;flex-wrap:wrap;align-items:center;justify-content:center;gap:12px;padding:10px 16px;background:var(--ink);color:var(--paper);font-size:.92em}.announce a{color:inherit;font-weight:600}.announce .x{border:0;background:none;color:inherit;font-size:1.2em;cursor:pointer;line-height:1}
.stat{display:flex;flex-direction:column;gap:2px}.stat-v{font-size:2.2em;font-weight:800;line-height:1.1}.stat-l{font-weight:600}.stat-n{font-size:.85em;opacity:.75}
.progress{display:flex;flex-direction:column;gap:6px}.progress .bar{height:10px;border-radius:999px;background:var(--line);overflow:hidden}.progress .bar i{display:block;height:100%;background:var(--brand);border-radius:999px}
.rating{color:#D69E2E;font-size:1.2em;letter-spacing:2px}.rating span{color:var(--ink);font-size:.75em;letter-spacing:0;margin-left:6px}
.timeline{list-style:none;margin:0;padding:0 0 0 18px;border-left:2px solid var(--line)}.timeline li{position:relative;padding:0 0 18px 14px}.timeline li::before{content:"";position:absolute;left:-25px;top:6px;width:12px;height:12px;border-radius:50%;background:var(--brand)}.timeline time{display:block;font-size:.85em;opacity:.75}.timeline p{margin:2px 0 0}
.steps{list-style:none;counter-reset:s;margin:0;padding:0;display:grid;gap:12px}.steps li{counter-increment:s;display:grid;grid-template-columns:36px 1fr;column-gap:12px}.steps li::before{content:counter(s);grid-row:span 2;display:grid;place-items:center;width:36px;height:36px;border-radius:50%;background:var(--brand);color:#fff;font-weight:700}.steps p{margin:0}
.features{display:grid;gap:16px}.feature .fi{font-size:1.6em}.feature h3{margin:6px 0 4px}.feature p{margin:0;opacity:.85}
.person{margin:0;display:flex;gap:14px;align-items:center}.person img,.person .ph{width:72px;height:72px;border-radius:50%;object-fit:cover;background:linear-gradient(135deg,#E9C9A1,#C27E4A);flex:none}.person figcaption{display:flex;flex-direction:column}.person span{opacity:.75}.person p{margin:6px 0 0}
.logos{display:flex;flex-wrap:wrap;gap:28px;align-items:center;justify-content:center;list-style:none;margin:0;padding:0;font-weight:700;opacity:.7}.logos img{max-height:40px}
.contact{font-style:normal;display:grid;gap:4px}.contact p{margin:0}
.hero{display:grid;grid-template-columns:minmax(0,1.2fr) minmax(0,1fr);gap:32px;align-items:center}.hero h1{font-size:2.6em;line-height:1.1;margin:.2em 0}.hero .eyebrow{margin:0;font-weight:700;font-size:.8em;letter-spacing:.08em;text-transform:uppercase;color:var(--brand)}.hero-cta{display:flex;flex-wrap:wrap;gap:10px}.hero img,.hero-art{width:100%;min-height:240px;border-radius:var(--radius);object-fit:cover;background:linear-gradient(135deg,#E9C9A1,#C27E4A)}
.ctaband{text-align:center;border-radius:var(--radius);background:#FDF0E8}.ctaband h2{margin:0 0 6px}
.newsletter{display:flex;flex-direction:column;gap:10px;align-items:flex-start;border:1px solid var(--line);border-radius:var(--radius);background:#fff}.newsletter h2,.newsletter p{margin:0}.newsletter .nl-row{display:flex;flex-wrap:wrap;gap:8px;width:100%}.newsletter input{flex:1;min-width:200px}
.split{display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1fr);gap:32px;align-items:center}.split-right>:first-child{order:2}.split img,.split-art{width:100%;min-height:220px;border-radius:var(--radius);object-fit:cover;background:linear-gradient(135deg,#E9C9A1,#C27E4A)}
.figure{margin:0}.figure img,.figure .placeholder{border-radius:var(--radius)}.figure .placeholder{min-height:180px;background:linear-gradient(135deg,#E9C9A1,#C27E4A)}.figure figcaption{font-size:.85em;opacity:.75;margin-top:6px}
.videolink{display:inline-flex;align-items:center;gap:10px;padding:12px 16px;border-radius:var(--radius);border:1px solid var(--line);text-decoration:none;font-weight:600;background:#fff}.videolink .play{display:grid;place-items:center;width:32px;height:32px;border-radius:50%;background:var(--brand);color:#fff;font-size:.8em}
.radios{border:1px solid var(--line);border-radius:var(--radius);padding:10px 14px;display:flex;flex-direction:column;gap:6px}.radios legend{font-weight:600;padding:0 4px}
.modal{border:0;border-radius:var(--radius);padding:24px;max-width:min(520px,90vw);box-shadow:0 20px 60px rgba(0,0,0,.3)}.modal::backdrop{background:rgba(0,0,0,.45)}.modal h2{margin-top:0}
.countdown b,.clock b,.livestatus b{font-variant-numeric:tabular-nums}.livestatus b.up{color:#2F855A}.livestatus b.down{color:#C53030}
.copybox{display:inline-flex;align-items:center;gap:10px;padding:6px 6px 6px 14px;border:1px dashed var(--brand);border-radius:999px}.copybox code{font-weight:700;letter-spacing:.06em}
.reveal p{margin:8px 0 0}
.rxsearch{display:flex;flex-wrap:wrap;gap:6px;align-items:center}.rxsearch .rx-field{flex:1;min-width:200px}.rxsearch input{width:100%}.rxsearch button{font:inherit;padding:8px 12px;border-radius:999px;border:1px solid var(--line);background:#fff;cursor:pointer;color:inherit}.rxsearch [aria-pressed=true],.rxsearch [aria-expanded=true]{background:var(--brand);color:#fff;border-color:transparent}.rx-panel{flex-basis:100%;border:1px solid var(--line);border-radius:var(--radius);padding:10px 12px;background:#fff}.rx-tokens{display:flex;flex-wrap:wrap;gap:6px;margin:0}.rx-tokens button{font-family:ui-monospace,monospace;font-size:.85em}.rx-explain{margin:8px 0 0;padding-left:20px;font:.85em ui-monospace,monospace}.rx-status{flex-basis:100%;margin:0;font-size:.85em;opacity:.8}.rx-hide{display:none!important}
.langswitch,.themeswitch{display:inline-flex;border:1px solid var(--line);border-radius:999px;overflow:hidden}.langswitch button,.themeswitch button{font:inherit;border:0;background:none;padding:6px 12px;cursor:pointer;color:inherit}.langswitch [aria-checked=true],.themeswitch [aria-checked=true]{background:var(--brand);color:#fff}
.motionswitch{font:inherit;display:inline-flex;align-items:center;gap:10px;border:0;background:none;cursor:pointer;color:inherit;padding:0}.motionswitch::before{content:"";width:40px;height:24px;border-radius:999px;background:var(--line);box-shadow:inset -16px 0 0 2px #fff}.motionswitch[aria-checked=true]::before{background:var(--brand);box-shadow:inset 16px 0 0 2px #fff}
.palbtn{font:inherit;display:inline-flex;align-items:center;gap:10px;padding:8px 14px;border-radius:999px;border:1px solid var(--line);background:#fff;cursor:pointer;color:inherit}.palbtn kbd{font:.8em ui-monospace,monospace;opacity:.7}
.mt-pal{position:fixed;inset:0;z-index:50;background:rgba(0,0,0,.4);display:flex;justify-content:center;align-items:flex-start;padding-top:12vh}.mt-pal>div{width:min(560px,92vw);background:var(--paper);border-radius:16px;box-shadow:0 20px 60px rgba(0,0,0,.35);overflow:hidden}.mt-pal input{width:100%;border:0;border-bottom:1px solid var(--line);border-radius:0;padding:14px 16px}.mt-pal ul{list-style:none;margin:0;padding:6px;max-height:50vh;overflow:auto}.mt-pal li{padding:8px 12px;border-radius:10px;cursor:pointer}.mt-pal li[aria-selected=true]{background:var(--brand);color:#fff}
.tour-ring{position:fixed;z-index:60;border-radius:12px;box-shadow:0 0 0 3px var(--brand),0 0 0 9999px rgba(0,0,0,.4);pointer-events:none}.tour-card{position:fixed;z-index:61;width:min(340px,92vw);background:var(--paper);border-radius:16px;padding:14px 16px;box-shadow:0 20px 50px rgba(0,0,0,.35);display:flex;flex-direction:column;gap:6px}.tour-card .n{font:.75em ui-monospace,monospace;color:var(--brand)}.tour-card p{margin:0}.tour-card .acts{display:flex;gap:6px;justify-content:flex-end;flex-wrap:wrap}.tour-card button{font:inherit;padding:6px 12px;border-radius:999px;border:1px solid var(--line);background:none;cursor:pointer;color:inherit}.tour-card .go{background:var(--brand);color:#fff;border-color:transparent}
.mt-toasts{position:fixed;right:16px;bottom:16px;z-index:70;display:flex;flex-direction:column;gap:8px}.mt-toast{display:flex;gap:10px;align-items:center;padding:10px 14px;border-radius:12px;background:var(--ink);color:var(--paper);box-shadow:0 10px 30px rgba(0,0,0,.25)}.mt-toast button{border:0;background:none;color:inherit;cursor:pointer;font-size:1.1em}
.dimsum{display:inline-block;padding:6px 12px;border-radius:999px;background:#FBF1DC}
.banner{position:relative;display:grid;align-items:end;border-radius:var(--radius);overflow:hidden;background:linear-gradient(135deg,#E9C9A1,#C27E4A)}.banner-img{position:absolute;inset:0;width:100%;height:100%;object-fit:cover}.banner-copy{position:relative;padding:24px;color:#fff;background:linear-gradient(transparent,rgba(0,0,0,.55))}.banner-copy h2{margin:0}
.faq h2{margin-top:0}
.plans{display:grid;grid-template-columns:repeat(auto-fit,minmax(200px,1fr));gap:16px}.plan{border:1px solid var(--line);border-radius:16px;padding:20px;background:#fff;display:flex;flex-direction:column;gap:8px}.plan h3,.plan p{margin:0}.plan .price{font-size:1.8em;font-weight:800}.plan ul{margin:0;padding-left:18px;flex:1}
.quotes{display:grid;grid-template-columns:repeat(auto-fit,minmax(240px,1fr));gap:16px}.quotes figure{margin:0}.quotes figcaption{margin-top:6px;font-size:.9em;opacity:.8}
.checklist{list-style:none;margin:0;padding:0;display:grid;gap:6px}.checklist li::before{content:"\2713";color:var(--brand);font-weight:800;margin-right:8px}
.glossary dt{font-weight:700}.glossary dd{margin:0 0 10px}
.btngroup{display:flex;flex-wrap:wrap;gap:8px}
.linkcards{display:grid;grid-template-columns:repeat(auto-fit,minmax(200px,1fr));gap:12px}.linkcard{display:flex;flex-direction:column;gap:4px;padding:16px;border-radius:var(--radius);border:1px solid var(--line);background:#fff;text-decoration:none;color:inherit}.linkcard b{color:var(--brand)}
.pagelist{margin:0;padding-left:18px}
.pie{margin:0;display:flex;flex-wrap:wrap;gap:20px;align-items:center}.pie-disc{width:160px;height:160px;border-radius:50%}.pie ul{list-style:none;margin:0;padding:0;display:grid;gap:4px}.pie li i{display:inline-block;width:10px;height:10px;border-radius:2px;margin-right:6px}
html[data-lang=en] main [lang^=yue],html[data-lang=yue] main [lang=en]{display:none!important}
html[data-theme=dark]{--paper:#17130F;--ink:#F2E9DF;--line:#3B3129}html[data-theme=dark] :where(.carousel>*,.pricing,blockquote,input,select,textarea,.plan,.linkcard,.newsletter,.videolink,.rx-panel,.palbtn,.rxsearch button,.keys kbd,.card){background:#221C17;color:inherit}
@media (prefers-color-scheme:dark){html[data-theme=system]{--paper:#17130F;--ink:#F2E9DF;--line:#3B3129}html[data-theme=system] :where(.carousel>*,.pricing,blockquote,input,select,textarea,.plan,.linkcard,.newsletter,.videolink,.rx-panel,.palbtn,.rxsearch button,.keys kbd,.card){background:#221C17;color:inherit}}
html[data-motion=reduce] *{transition:none!important;animation:none!important;scroll-behavior:auto!important}
@media (max-width:560px){.hero,.split{grid-template-columns:1fr}.split-right>:first-child{order:0}.hero h1{font-size:2em}}
`;

/* eslint-disable */
function widgets() {
  var d = document, q = function (s, c) { return Array.prototype.slice.call((c || d).querySelectorAll(s)); };
  var st = { get: function (k) { try { return localStorage.getItem(k); } catch (e) { return null; } }, set: function (k, v) { try { localStorage.setItem(k, v); } catch (e) { } } };
  var editing = !!window.MT_EDITOR, served = location.protocol === 'http:' || location.protocol === 'https:';
  function el(t, c, txt) { var x = d.createElement(t); if (c) x.className = c; if (txt != null) x.textContent = txt; return x; }
  q('[data-toc]').forEach(function (n) {
    var ul = n.querySelector('ul'); if (!ul) return; ul.textContent = '';
    q('main h2[id], main h3[id]').forEach(function (h) { if (n.contains(h)) return; var li = el('li', h.tagName === 'H3' ? 'sub' : ''), a = el('a', '', h.textContent); a.href = '#' + h.id; li.appendChild(a); ul.appendChild(li); });
  });
  function setLang(v) { d.documentElement.setAttribute('data-lang', v); q('[data-set-lang]').forEach(function (b) { b.setAttribute('aria-checked', b.getAttribute('data-set-lang') === v ? 'true' : 'false'); }); }
  function setTheme(v) { d.documentElement.setAttribute('data-theme', v); q('[data-set-theme]').forEach(function (b) { b.setAttribute('aria-checked', b.getAttribute('data-set-theme') === v ? 'true' : 'false'); }); }
  if (editing) {
    q('[data-set-lang]').forEach(function (b, i) { b.setAttribute('aria-checked', i === 0 ? 'true' : 'false'); });
    q('[data-set-theme]').forEach(function (b, i) { b.setAttribute('aria-checked', i === 0 ? 'true' : 'false'); });
    q('[data-chance]').forEach(function (n) { var items = (n.getAttribute('data-items') || '').split('|').filter(Boolean); if (items.length) { n.querySelector('span').textContent = items[0]; n.hidden = false; } });
    return;
  }
  q('[data-copy-code]').forEach(function (b) { b.addEventListener('click', function () { var c = b.parentNode.querySelector('code'); if (c && navigator.clipboard) navigator.clipboard.writeText(c.textContent).then(function () { var t = b.textContent; b.textContent = 'Copied'; setTimeout(function () { b.textContent = t; }, 1500); }); }); });
  q('[data-toggle-next][aria-expanded]').forEach(function (b) { b.addEventListener('click', function () { b.setAttribute('aria-expanded', b.getAttribute('aria-expanded') === 'true' ? 'false' : 'true'); }); });
  q('[data-dismiss]').forEach(function (b) { var box = b.parentNode, key = 'mt-dismiss-' + (box.id || ''); if (st.get(key) === '1') box.hidden = true; b.addEventListener('click', function () { box.hidden = true; st.set(key, '1'); }); });
  q('[data-open-dialog]').forEach(function (b) { var dl = b.nextElementSibling; b.addEventListener('click', function () { if (dl && dl.showModal) dl.showModal(); }); });
  function two(n) { return (n < 10 ? '0' : '') + n; }
  q('[data-countdown]').forEach(function (n) {
    var t = Date.parse(n.getAttribute('data-countdown')), b = n.querySelector('b'); if (isNaN(t) || !b) return;
    (function tick() { var s = Math.max(0, Math.floor((t - Date.now()) / 1000)); if (s === 0) { b.textContent = n.getAttribute('data-done'); return; } var dd = Math.floor(s / 86400); b.textContent = (dd ? dd + ' d ' : '') + two(Math.floor(s % 86400 / 3600)) + ':' + two(Math.floor(s % 3600 / 60)) + ':' + two(s % 60); setTimeout(tick, 1000); })();
  });
  q('[data-clock]').forEach(function (n) {
    var tz = n.getAttribute('data-clock'), b = n.querySelector('b'), o = { hour: '2-digit', minute: '2-digit' };
    function tick() { try { b.textContent = new Date().toLocaleTimeString([], tz ? { timeZone: tz, hour: '2-digit', minute: '2-digit' } : o); } catch (e) { b.textContent = new Date().toLocaleTimeString([], o); } }
    tick(); setInterval(tick, 15000);
  });
  q('[data-health]').forEach(function (n) {
    var b = n.querySelector('b');
    if (!served || !window.fetch) { b.textContent = 'Checked when the site runs'; return; }
    function check() { fetch(n.getAttribute('data-health'), { cache: 'no-store' }).then(function (r) { b.textContent = r.ok ? 'Online' : 'Not answering'; b.className = r.ok ? 'up' : 'down'; }, function () { b.textContent = 'Not answering'; b.className = 'down'; }); }
    check(); setInterval(check, 30000);
  });
  function toast(msg) {
    var box = d.querySelector('.mt-toasts');
    if (!box) { box = el('div', 'mt-toasts'); box.setAttribute('role', 'status'); box.setAttribute('aria-live', 'polite'); d.body.appendChild(box); }
    var t = el('div', 'mt-toast', msg), x = el('button', '', '×'); x.type = 'button'; x.setAttribute('aria-label', 'Dismiss'); x.addEventListener('click', function () { t.remove(); }); t.appendChild(x); box.appendChild(t);
    var hold = false, left = 4000; t.addEventListener('mouseenter', function () { hold = true; }); t.addEventListener('mouseleave', function () { hold = false; });
    var iv = setInterval(function () { if (!hold) left -= 250; if (left <= 0) { clearInterval(iv); t.remove(); } }, 250);
  }
  q('[data-toast]').forEach(function (b) { b.addEventListener('click', function () { toast(b.getAttribute('data-toast')); }); });
  q('[data-copy]').forEach(function (b) { b.addEventListener('click', function () { toast('Copied.'); }); });
  if (q('[data-set-lang]').length) { setLang(st.get('mt-lang') || 'en'); q('[data-set-lang]').forEach(function (b) { b.addEventListener('click', function () { var v = b.getAttribute('data-set-lang'); setLang(v); st.set('mt-lang', v); }); }); }
  if (q('[data-set-theme]').length) { setTheme(st.get('mt-theme') || 'light'); q('[data-set-theme]').forEach(function (b) { b.addEventListener('click', function () { var v = b.getAttribute('data-set-theme'); setTheme(v); st.set('mt-theme', v); }); }); }
  q('.langswitch,.themeswitch').forEach(function (g) { g.addEventListener('keydown', function (e) { if (e.key !== 'ArrowLeft' && e.key !== 'ArrowRight') return; var b = q('button', g), i = b.indexOf(d.activeElement); if (i < 0) return; e.preventDefault(); var j = (i + (e.key === 'ArrowRight' ? 1 : b.length - 1)) % b.length; b[j].click(); b[j].focus(); }); });
  q('[data-motion-switch]').forEach(function (b) {
    function set(on) { b.setAttribute('aria-checked', on ? 'true' : 'false'); if (on) d.documentElement.setAttribute('data-motion', 'reduce'); else d.documentElement.removeAttribute('data-motion'); }
    set(st.get('mt-motion') === '1'); b.addEventListener('click', function () { var on = b.getAttribute('aria-checked') !== 'true'; set(on); st.set('mt-motion', on ? '1' : '0'); });
  });
  q('[data-chance]').forEach(function (n) { var c = parseInt(n.getAttribute('data-chance'), 10) || 10, items = (n.getAttribute('data-items') || '').split('|').filter(Boolean); if (items.length && Math.random() * c < 1) { n.querySelector('span').textContent = items[Math.floor(Math.random() * items.length)]; n.hidden = false; } });
  var EXPLAIN = [[/^\^/, 'the start of the text'], [/^\$/, 'the end of the text'], [/^\\b/, 'a word edge'], [/^\\d[+*]?/, 'digits'], [/^\\w[+*]?/, 'letters, digits or _'], [/^\\s[+*]?/, 'spaces'], [/^\.\*/, 'anything, any length'], [/^\./, 'any one character'],
    [/^\[[^\]]*\]/, 'one of these characters'], [/^\(/, 'a group starts'], [/^\)/, 'the group ends'], [/^\|/, 'or'], [/^[*+?]/, 'repeat the part before'], [/^\{\d+(,\d*)?\}/, 'repeat the part before that many times']];
  q('.rxsearch').forEach(function (w) {
    var inp = w.querySelector('input'), mode = w.querySelector('.rx-mode'), open = w.querySelector('.rx-open'), panel = w.querySelector('.rx-panel'), ex = w.querySelector('.rx-explain'), status = w.querySelector('.rx-status'), sel = w.getAttribute('data-rx-target') || 'main li';
    function explain() {
      ex.textContent = ''; var s = inp.value, i = 0;
      while (i < s.length && i < 400) {
        var rest = s.slice(i), hit = null;
        for (var k = 0; k < EXPLAIN.length; k++) { var m = EXPLAIN[k][0].exec(rest); if (m) { hit = [m[0], m[0] + '  ' + EXPLAIN[k][1]]; break; } }
        if (!hit) { var m2 = /^[^\\^$.*+?()[\]{}|]+/.exec(rest); hit = m2 ? [m2[0], '"' + m2[0] + '"  this text'] : [rest.slice(0, 2), rest.slice(0, 2) + '  this character']; }
        ex.appendChild(el('li', '', hit[1])); i += hit[0].length;
      }
    }
    function run() {
      var v = inp.value.trim(), on = mode.getAttribute('aria-pressed') === 'true', rx = null, bad = '';
      if (on && v) { try { rx = new RegExp(v, 'i'); } catch (e) { bad = e.message; } }
      var words = v.toLowerCase().split(/\s+/).filter(Boolean), n = 0, all = q(sel).filter(function (x) { return !w.contains(x); });
      all.forEach(function (x) { var t = x.textContent, ok = !v || bad ? true : rx ? rx.test(t) : words.every(function (wd) { return t.toLowerCase().indexOf(wd) >= 0; }); x.classList.toggle('rx-hide', !ok); if (ok) n++; });
      status.textContent = bad ? 'The pattern is not valid, so nothing is hidden: ' + bad : v ? n + ' of ' + all.length + ' shown.' : '';
      if (!panel.hidden) explain();
    }
    mode.addEventListener('click', function () { mode.setAttribute('aria-pressed', mode.getAttribute('aria-pressed') === 'true' ? 'false' : 'true'); run(); });
    open.addEventListener('click', function () { panel.hidden = !panel.hidden; open.setAttribute('aria-expanded', panel.hidden ? 'false' : 'true'); explain(); });
    q('[data-tok]', w).forEach(function (b) { b.addEventListener('click', function () { var p = inp.selectionStart == null ? inp.value.length : inp.selectionStart; inp.value = inp.value.slice(0, p) + b.getAttribute('data-tok') + inp.value.slice(p); mode.setAttribute('aria-pressed', 'true'); inp.focus(); run(); }); });
    inp.addEventListener('input', run);
    inp.addEventListener('keydown', function (e) { if (e.altKey && (e.key || '').toLowerCase() === 'r') { e.preventDefault(); mode.click(); } });
  });
  var palBtns = q('[data-palette]');
  if (palBtns.length) {
    var box = null, back = null;
    var items = function () {
      var out = [], seen = {};
      q('main h1[id], main h2[id], main h3[id], main section[id]').forEach(function (n) { var t = (n.getAttribute('aria-label') || n.textContent || '').trim().replace(/\s+/g, ' '); if (t && t.length < 90) out.push({ t: t, c: 'On this page', go: function () { if (!n.hasAttribute('tabindex')) n.setAttribute('tabindex', '-1'); n.scrollIntoView({ block: 'start' }); n.focus(); } }); });
      q('nav a[href], footer a[href]').forEach(function (a) { var t = a.textContent.trim(); if (t) out.push({ t: t, c: 'Link', go: function () { location.href = a.href; } }); });
      return out.filter(function (o) { var k = o.c + o.t; if (seen[k]) return false; seen[k] = 1; return true; });
    };
    var close = function () { if (box) { box.remove(); box = null; if (back && back.focus) back.focus(); } };
    var openPal = function () {
      if (box) return; back = d.activeElement; box = el('div', 'mt-pal');
      var dlg = el('div'), inp = el('input'), ul = el('ul'), all = items(), cur = 0, list = [];
      dlg.setAttribute('role', 'dialog'); dlg.setAttribute('aria-modal', 'true'); dlg.setAttribute('aria-label', 'Search this site'); inp.type = 'search'; inp.placeholder = 'Go to a section or a page'; inp.setAttribute('aria-label', 'Go to a section or a page'); ul.setAttribute('role', 'listbox');
      dlg.appendChild(inp); dlg.appendChild(ul); box.appendChild(dlg); d.body.appendChild(box);
      function draw() {
        var v = inp.value.toLowerCase(); list = all.filter(function (o) { return (o.t + ' ' + o.c).toLowerCase().indexOf(v) >= 0; }).slice(0, 30); cur = Math.min(cur, Math.max(0, list.length - 1)); ul.textContent = '';
        list.forEach(function (o, i) { var li = el('li', '', o.t + '  ·  ' + o.c); li.setAttribute('role', 'option'); li.setAttribute('aria-selected', i === cur ? 'true' : 'false'); li.addEventListener('click', function () { close(); o.go(); }); ul.appendChild(li); });
        if (!list.length) ul.appendChild(el('li', '', 'Nothing matches.'));
      }
      inp.addEventListener('input', function () { cur = 0; draw(); });
      inp.addEventListener('keydown', function (e) { if (e.key === 'ArrowDown') { e.preventDefault(); cur = Math.min(cur + 1, list.length - 1); draw(); } else if (e.key === 'ArrowUp') { e.preventDefault(); cur = Math.max(cur - 1, 0); draw(); } else if (e.key === 'Enter' && list[cur]) { e.preventDefault(); var o = list[cur]; close(); o.go(); } else if (e.key === 'Escape') { e.preventDefault(); close(); } });
      box.addEventListener('mousedown', function (e) { if (e.target === box) close(); });
      draw(); inp.focus();
    };
    palBtns.forEach(function (b) { b.addEventListener('click', openPal); });
    d.addEventListener('keydown', function (e) { if ((e.ctrlKey || e.metaKey) && e.shiftKey && (e.key || '').toLowerCase() === 'f') { e.preventDefault(); openPal(); } });
  }
  q('[data-tour-start]').forEach(function (btn) {
    var steps = q('.tour-steps li', btn.parentNode).map(function (li) { var b = li.querySelector('b'), s = li.querySelector('span'); return { target: li.getAttribute('data-target'), title: b ? b.textContent : '', text: s ? s.textContent : '' }; });
    var key = 'mt-tour-' + (btn.parentNode.id || '');
    btn.addEventListener('click', function () { if (steps.length) start(Math.min(steps.length - 1, parseInt(st.get(key) || '0', 10) || 0)); });
    function start(i) {
      var ring = el('div', 'tour-ring'), card = el('div', 'tour-card'), last = d.activeElement;
      card.setAttribute('role', 'dialog'); card.setAttribute('aria-modal', 'false'); card.setAttribute('aria-live', 'polite'); card.setAttribute('aria-label', 'Tour');
      d.body.appendChild(ring); d.body.appendChild(card);
      function end(done) { ring.remove(); card.remove(); d.removeEventListener('keydown', keys, true); removeEventListener('resize', show); st.set(key, done ? '0' : String(i)); if (last && last.focus) last.focus(); }
      function find(s) { try { return s ? d.querySelector(s) : null; } catch (e) { return null; } }
      function show() {
        if (i >= steps.length) { end(true); return; }
        var s = steps[i], n = find(s.target), r = n && n.getBoundingClientRect(), there = !!(r && (r.width || r.height));
        card.textContent = '';
        card.appendChild(el('p', 'n', 'Step ' + (i + 1) + ' of ' + steps.length + ' of this tour'));
        card.appendChild(el('strong', '', s.title));
        card.appendChild(el('p', '', there ? s.text : s.text + ' This part is not on the page right now, so this step can be skipped.'));
        var acts = el('div', 'acts'), bk = el('button', '', 'Back'), sk = el('button', '', 'Skip this step'), nx = el('button', 'go', i === steps.length - 1 ? 'Finish' : 'Next'), x = el('button', '', 'Close');
        [bk, sk, nx, x].forEach(function (b) { b.type = 'button'; }); bk.disabled = i === 0;
        bk.addEventListener('click', function () { i--; show(); }); sk.addEventListener('click', function () { i++; show(); }); nx.addEventListener('click', function () { i++; show(); }); x.addEventListener('click', function () { end(false); });
        acts.appendChild(bk); if (i < steps.length - 1) acts.appendChild(sk); acts.appendChild(nx); acts.appendChild(x); card.appendChild(acts);
        if (there) {
          n.scrollIntoView({ block: 'nearest' }); r = n.getBoundingClientRect(); ring.style.display = '';
          ring.style.left = (r.left - 6) + 'px'; ring.style.top = (r.top - 6) + 'px'; ring.style.width = (r.width + 12) + 'px'; ring.style.height = (r.height + 12) + 'px';
          var y = r.bottom + 12; if (y + card.offsetHeight > innerHeight - 8) y = Math.max(8, r.top - card.offsetHeight - 12);
          card.style.transform = ''; card.style.left = Math.max(8, Math.min(r.left, innerWidth - card.offsetWidth - 8)) + 'px'; card.style.top = y + 'px';
        } else { ring.style.display = 'none'; card.style.left = '50%'; card.style.top = '20%'; card.style.transform = 'translateX(-50%)'; }
        nx.focus(); st.set(key, String(i));
      }
      function keys(e) {
        if (e.key === 'Escape') { e.preventDefault(); end(false); }
        else if (card.contains(d.activeElement) && e.key === 'ArrowRight') { e.preventDefault(); i++; show(); }
        else if (card.contains(d.activeElement) && e.key === 'ArrowLeft' && i > 0) { e.preventDefault(); i--; show(); }
      }
      d.addEventListener('keydown', keys, true); addEventListener('resize', show); show();
    }
  });
}

export const WIDGETS_JS = '(' + widgets.toString() + ')();\n';
