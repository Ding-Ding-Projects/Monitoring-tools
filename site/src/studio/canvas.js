// The canvas: the generated page itself in a sandboxed frame, with a small editor script that draws the selection, the
// insertion line and the drop box, and reports clicks, drags, drops, inline edits and shortcuts back by message. The
// frame has no access to this page or its storage; scripts and event attributes are removed from the site before it runs.
import { SITE_JS, generate } from './generator.js';
import { kind, isContainer } from './catalog.js';
import { pageFile, prop, token, walk } from './model.js';

const EDITOR_CSS = `
html{scroll-behavior:auto}main{min-height:100vh}main:empty::after{content:"Drag elements here";display:grid;place-items:center;min-height:60vh;color:#8a7a6a;font:500 15px system-ui;border:2px dashed #d8c8b6;border-radius:16px;margin:24px}
main input,main select,main textarea,main video,main iframe{pointer-events:none}
main [class*="el-"]{cursor:default}main a{cursor:default}
#stu-ov{position:absolute;left:0;top:0;width:0;height:0;pointer-events:none;z-index:2147483646}
#stu-ov div{position:absolute;box-sizing:border-box;pointer-events:none}
.stu-hov{outline:1.5px dashed rgba(14,124,102,.7);outline-offset:-1px}
.stu-sel{outline:2px solid #0E7C66;outline-offset:-1px;box-shadow:0 0 0 4px rgba(14,124,102,.18)}
.stu-tag{background:#0E7C66;color:#fff;font:600 11px/1 system-ui;padding:4px 7px;border-radius:6px 6px 0 0;white-space:nowrap;transform:translateY(-100%)}
.stu-tag.below{border-radius:0 0 6px 6px;transform:none}
.stu-line{background:#E8590C;border-radius:3px;box-shadow:0 0 0 2px #fff}
.stu-drop{outline:2px dashed #E8590C;outline-offset:-2px;background:rgba(232,89,12,.06);border-radius:6px}
[contenteditable=true]{outline:2px solid #E8590C!important;outline-offset:2px;cursor:text!important}
`;

// Runs inside the frame. Kept free of the closing script tag sequence, since it is written into the frame as text.
function editorMain() {
  var meta = {}, sel = null, hov = null, dragging = false, dragId = null, editing = null, before = '';
  var main = document.getElementById('main'), styleEl = document.getElementById('site'), ov = document.getElementById('stu-ov');
  function mk(cls) { var d = document.createElement('div'); d.className = cls; d.hidden = true; ov.appendChild(d); return d; }
  var hovBox = mk('stu-hov'), selBox = mk('stu-sel'), tag = mk('stu-tag'), line = mk('stu-line'), dropBox = mk('stu-drop');
  function post(m) { m.studio = 1; parent.postMessage(m, '*'); }
  function idOf(n) { if (!n || !n.classList) return null; for (var i = 0; i < n.classList.length; i++) { var c = n.classList[i]; if (c.indexOf('el-') === 0 && meta[c.slice(3)]) return c.slice(3); } return null; }
  function elOf(n) { while (n && n !== document.body && n !== document.documentElement) { if (n.nodeType === 1 && idOf(n)) return n; n = n.parentNode; } return null; }
  function nodes(id) { try { return Array.prototype.slice.call(document.querySelectorAll('.el-' + CSS.escape(id))); } catch (e) { return []; } }
  function rect(id) {
    var r = null; nodes(id).forEach(function (n) { var b = n.getBoundingClientRect(); if (!b.width && !b.height) return; r = r ? { left: Math.min(r.left, b.left), top: Math.min(r.top, b.top), right: Math.max(r.right, b.right), bottom: Math.max(r.bottom, b.bottom) } : { left: b.left, top: b.top, right: b.right, bottom: b.bottom }; });
    return r;
  }
  function place(box, r, pad) { if (!r) { box.hidden = true; return; } pad = pad || 0; box.hidden = false; box.style.left = (r.left + scrollX - pad) + 'px'; box.style.top = (r.top + scrollY - pad) + 'px'; box.style.width = (r.right - r.left + pad * 2) + 'px'; box.style.height = (r.bottom - r.top + pad * 2) + 'px'; }
  function draw() {
    place(hovBox, hov && hov !== sel ? rect(hov) : null);
    var r = sel ? rect(sel) : null; place(selBox, r);
    if (r && meta[sel]) {
      tag.hidden = false; tag.textContent = (meta[sel].locked ? '🔒 ' : '') + meta[sel].name;
      tag.className = 'stu-tag' + (r.top < 22 ? ' below' : ''); tag.style.left = (r.left + scrollX) + 'px'; tag.style.top = ((r.top < 22 ? r.bottom : r.top) + scrollY) + 'px';
      tag.style.width = 'auto'; tag.style.height = 'auto';
    } else tag.hidden = true;
  }
  function isRow(n) {
    if (!n || n === main) return false; var cs = getComputedStyle(n);
    if (cs.display.indexOf('flex') >= 0) return cs.flexDirection.indexOf('row') === 0;
    if (cs.display.indexOf('grid') >= 0) return cs.gridTemplateColumns.split(' ').filter(Boolean).length > 1;
    return false;
  }
  function kids(host) {
    var all = host.querySelectorAll('[class*="el-"]'), out = [];
    for (var i = 0; i < all.length; i++) if (idOf(all[i]) && elOf(all[i].parentNode) === (host === main ? null : host) && (host !== main || main.contains(all[i]))) out.push(all[i]);
    return out.filter(function (k) { return !(dragId && idOf(k) === dragId); });
  }
  function nearest(list, x, y) {
    var best = null, bd = Infinity;
    list.forEach(function (k) { var b = k.getBoundingClientRect(); var dx = Math.max(b.left - x, 0, x - b.right), dy = Math.max(b.top - y, 0, y - b.bottom), d = dx * dx + dy * dy; if (d < bd) { bd = d; best = k; } });
    return best;
  }
  function edgeTarget(k, host, x, y) {
    var b = k.getBoundingClientRect(), row = isRow(host), first = row ? x < b.left + b.width / 2 : y < b.top + b.height / 2;
    var where = first ? 'before' : 'after';
    var l = row ? { left: (first ? b.left : b.right) - 2, right: (first ? b.left : b.right) + 2, top: b.top, bottom: b.bottom } : { left: b.left, right: b.right, top: (first ? b.top : b.bottom) - 2, bottom: (first ? b.top : b.bottom) + 2 };
    return { ref: idOf(k), where: where, line: l };
  }
  function inside(host, id, x, y) {
    var ks = kids(host);
    if (!ks.length) { var b = host === main ? main.getBoundingClientRect() : rect(id); return { ref: id, where: 'inside', box: b }; }
    return edgeTarget(nearest(ks, x, y), host, x, y);
  }
  function target(x, y) {
    var host = elOf(document.elementFromPoint(x, y));
    if (dragId && host) { nodes(dragId).forEach(function (d) { if (d === host || d.contains(host)) host = elOf(d.parentNode); }); }
    if (!host) return inside(main, 'root', x, y);
    var id = idOf(host), m = meta[id], b = host.getBoundingClientRect();
    if (m.container) {
      var e = Math.min(12, b.height / 4), ex = Math.min(12, b.width / 4);
      if (y > b.top + e && y < b.bottom - e && x > b.left + ex && x < b.right - ex) return inside(host, id, x, y);
    }
    return edgeTarget(host, host.parentNode && elOf(host.parentNode) ? elOf(host.parentNode) : main, x, y);
  }
  function showDrop(t) {
    if (t.line) { place(line, t.line); dropBox.hidden = true; } else { line.hidden = true; place(dropBox, t.box); }
  }
  function clearDrop() { line.hidden = true; dropBox.hidden = true; }
  function scrollToSel() { var n = sel && nodes(sel)[0]; if (n) n.scrollIntoView({ block: 'nearest' }); setTimeout(draw, 60); }
  function prepare() { Array.prototype.forEach.call(main.querySelectorAll('[class*="el-"]'), function (n) { var id = idOf(n); if (id) n.setAttribute('draggable', meta[id].locked ? 'false' : 'true'); }); Array.prototype.forEach.call(main.querySelectorAll('a,button,input,select,textarea,summary,[tabindex]'), function (n) { n.setAttribute('tabindex', '-1'); }); }

  window.addEventListener('message', function (e) {
    if (e.source !== parent) return; var m = e.data; if (!m || !m.studio) return;
    if (m.type === 'render') { styleEl.textContent = m.css; main.innerHTML = m.html; meta = m.meta; sel = m.selected; editing = null; try { siteJs(); } catch (x) { /* the site's own script */ } prepare(); draw(); if (m.scroll) scrollToSel(); }
    else if (m.type === 'select') { sel = m.id; draw(); if (m.scroll) scrollToSel(); }
    else if (m.type === 'drag') { dragging = true; dragId = m.id || null; }
    else if (m.type === 'dragend') { dragging = false; dragId = null; clearDrop(); }
  });
  document.addEventListener('mousemove', function (e) { if (dragging) return; var n = elOf(e.target), id = n ? idOf(n) : null; if (id !== hov) { hov = id; draw(); } });
  document.addEventListener('mouseleave', function () { hov = null; draw(); });
  document.addEventListener('click', function (e) {
    if (editing && editing.contains(e.target)) return;
    e.preventDefault(); e.stopPropagation();
    var n = elOf(e.target); sel = n ? idOf(n) : null; draw(); post({ type: 'select', id: sel });
  }, true);
  document.addEventListener('submit', function (e) { e.preventDefault(); }, true);
  document.addEventListener('dblclick', function (e) {
    var n = elOf(e.target), id = n && idOf(n); if (!id || !meta[id].inline || meta[id].locked) return;
    e.preventDefault(); editing = n; before = n.innerText; n.setAttribute('contenteditable', 'true'); n.focus();
    var r = document.createRange(); r.selectNodeContents(n); var s = getSelection(); s.removeAllRanges(); s.addRange(r);
    function done(keep) { if (!editing) return; var text = n.innerText.replace(/ /g, ' ').replace(/\n+$/, ''); n.removeAttribute('contenteditable'); editing = null; n.removeEventListener('blur', blur); post(keep && text !== before ? { type: 'edit', id: id, text: meta[id].multiline ? text : text.replace(/\s*\n\s*/g, ' ') } : { type: 'rerender' }); }
    function blur() { done(true); }
    n.addEventListener('blur', blur);
    n.addEventListener('keydown', function key(k) {
      if (k.key === 'Escape') { k.preventDefault(); n.removeEventListener('keydown', key); done(false); }
      else if (k.key === 'Enter' && !(meta[id].multiline && k.shiftKey)) { k.preventDefault(); n.removeEventListener('keydown', key); done(true); }
    });
  });
  document.addEventListener('keydown', function (e) {
    if (editing) return;
    var k = e.key, mod = e.ctrlKey || e.metaKey;
    if (k === 'Delete' || k === 'Backspace' || k === 'Escape' || k === 'Enter' || k === 'F2' || (e.altKey && /^Arrow/.test(k)) || (mod && /^[zydcvxa]$/i.test(k)) || (mod && e.shiftKey && /^[f]$/i.test(k)) || k === 'ContextMenu') {
      e.preventDefault(); post({ type: 'key', key: k, ctrl: e.ctrlKey, meta: e.metaKey, shift: e.shiftKey, alt: e.altKey });
    }
  });
  document.addEventListener('contextmenu', function (e) { e.preventDefault(); var n = elOf(e.target); sel = n ? idOf(n) : null; draw(); post({ type: 'ctx', id: sel, x: e.clientX, y: e.clientY }); });
  document.addEventListener('dragstart', function (e) {
    var n = elOf(e.target), id = n && idOf(n);
    if (!id || meta[id].locked || editing) { e.preventDefault(); return; }
    e.dataTransfer.effectAllowed = 'move'; try { e.dataTransfer.setData('text/plain', meta[id].name); } catch (x) { /* some browsers refuse */ }
    dragging = true; dragId = id; hov = null; draw(); post({ type: 'dragstart', id: id });
  });
  document.addEventListener('dragover', function (e) {
    if (!dragging) return; e.preventDefault(); e.dataTransfer.dropEffect = dragId ? 'move' : 'copy';
    showDrop(target(e.clientX, e.clientY));
    if (e.clientY < 40) scrollBy(0, -14); else if (e.clientY > innerHeight - 40) scrollBy(0, 14);
  });
  document.addEventListener('dragleave', function (e) { if (!e.relatedTarget) clearDrop(); });
  document.addEventListener('drop', function (e) {
    if (!dragging) return; e.preventDefault(); var t = target(e.clientX, e.clientY); clearDrop();
    post({ type: 'drop', ref: t.ref, where: t.where });
  });
  document.addEventListener('dragend', function () { dragging = false; dragId = null; clearDrop(); post({ type: 'dragend' }); });
  addEventListener('resize', draw); addEventListener('load', draw, true);
  if (window.ResizeObserver) new ResizeObserver(function () { draw(); }).observe(main);
  post({ type: 'ready' });
}

const INLINE = new Set(['heading', 'text', 'button', 'link', 'submit']);

/** What the editor script needs to know about each element on the page. */
function metaOf(page) {
  const meta = { root: { name: 'Page', container: true } };
  for (const e of walk(page.root)) {
    if (e === page.root) continue;
    meta[e.id] = { name: e.name || (kind(e.type) || {}).label || e.type, container: isContainer(e.type), locked: !!e.locked,
      inline: INLINE.has(e.type) && !prop(e, 'bind-text'), multiline: e.type === 'text' };
  }
  return meta;
}

/** The page's generated body and the whole site stylesheet, from the same generator the download uses. */
export function renderParts(project, page) {
  const files = generate({ ...project, pages: [page] });
  const file = files['public/' + pageFile(page)];
  const a = file.indexOf('<main id="main">\n') + '<main id="main">\n'.length, b = file.lastIndexOf('</main>');
  return { html: file.slice(a, b), css: files['public/site.css'], meta: metaOf(page) };
}

/** A whole page, standalone, for the preview: styles and the site script inlined, links between pages reported. */
export function previewDoc(project, page) {
  const files = generate(project);
  let doc = files['public/' + pageFile(page)];
  doc = doc.replace(/<link rel="stylesheet" href="[^"]*site\.css">/, () => '<style>' + files['public/site.css'].replace(/<\//g, '<\\/') + '</style>');
  const nav = 'document.addEventListener("click",function(e){var a=e.target.closest("a[href]");if(!a)return;var h=a.getAttribute("href");if(/^(https?:)?\\/\\//.test(h)||a.target==="_blank")return;if(h.charAt(0)==="#"){return;}e.preventDefault();parent.postMessage({studio:1,type:"nav",href:h},"*");},true);' +
    'document.addEventListener("submit",function(e){e.preventDefault();parent.postMessage({studio:1,type:"form"},"*");},true);' +
    'document.addEventListener("keydown",function(e){if(e.key==="Escape")parent.postMessage({studio:1,type:"escape"},"*");});';
  doc = doc.replace(/<script src="[^"]*site\.js" defer><\/script>/, () => '<script>' + SITE_JS + nav + '</script>');
  return doc;
}

export function createCanvas(handlers) {
  const frame = document.createElement('iframe');
  frame.className = 'stu-frame';
  frame.setAttribute('sandbox', 'allow-scripts');
  let ready = false, pending = null, lang = '';
  const send = (m) => { m.studio = 1; frame.contentWindow && frame.contentWindow.postMessage(m, '*'); };
  window.addEventListener('message', (e) => {
    if (e.source !== frame.contentWindow) return;
    const m = e.data; if (!m || m.studio !== 1) return;
    if (m.type === 'ready') { ready = true; if (pending) { send(pending); pending = null; } return; }
    const fn = handlers[m.type]; if (fn) fn(m);
  });
  function boot(project) {
    lang = token(project, 'lang', 'en'); ready = false;
    frame.srcdoc = '<!doctype html><html lang="' + lang.replace(/[^a-zA-Z-]/g, '') + '"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">' +
      '<style id="site"></style><style>' + EDITOR_CSS + '</style></head><body><a class="skip" href="#main">Skip to content</a><main id="main"></main><div id="stu-ov"></div>' +
      '<script>function siteJs(){' + SITE_JS + '}(' + editorMain.toString() + ')();</script></body></html>';
  }
  return {
    frame,
    render(project, page, selected, scroll = false) {
      if (!frame.srcdoc || token(project, 'lang', 'en') !== lang) boot(project);
      const m = { type: 'render', ...renderParts(project, page), selected, scroll };
      if (ready) send(m); else pending = m;
    },
    select(id, scroll = true) { if (ready) send({ type: 'select', id, scroll }); },
    drag(id) { if (ready) send({ type: 'drag', id }); },
    dragEnd() { if (ready) send({ type: 'dragend' }); },
  };
}
