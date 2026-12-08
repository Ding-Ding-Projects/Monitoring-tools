// The web studio on the project site: the same builder as the app's, running in this browser. It reads and writes the
// very project file the app opens, generates the same site with the same generator, and keeps projects in this browser.
// Nothing is uploaded. Deployments a web page cannot perform (Docker, SSH, the appliance image, AWS) say so and hand the
// project file to the app.
import { KINDS_LIST, kind } from './catalog.js';
import { BP_WIDTH, fromJson, slug, toJson, walk } from './model.js';
import { generate } from './generator.js';
import { zip } from './zip.js';
import { importHtml } from './importhtml.js';
import { createCanvas, previewDoc } from './canvas.js';
import { createInspector } from './inspector.js';
import { elementsPanel, layersPanel, pagesPanel, dataPanel, elementMenu, addPageDialog } from './panels.js';
import { tour } from './tour.js';
import { L, t } from './i18n.js';
import { h, icon, ibtn, btn, dialog, confirmBox, download, say } from './ui.js';
import * as st from './state.js';

const { S } = st;
const root = document.getElementById('studio');
const prefs = (() => { try { return JSON.parse(localStorage.getItem('mt-studio-ui') || '{}'); } catch (e) { return {}; } })();
const savePrefs = () => { try { localStorage.setItem('mt-studio-ui', JSON.stringify(prefs)); } catch (e) { /* storage refused */ } };

// ---------------------------------------------------------------- canvas

let dragClear = 0;
const canvas = createCanvas({
  select: (m) => st.select(m.id, 'canvas'),
  dragstart: (m) => { clearTimeout(dragClear); S.drag = { id: m.id }; },
  dragend: () => { dragClear = setTimeout(() => { S.drag = null; }, 250); },
  drop: (m) => {
    const d = S.drag; S.drag = null; if (!d) return;
    const at = st.resolveTarget(m.ref, m.where);
    if (d.type) { st.add(d.type, at); say(kind(d.type).label + ' added.'); } else if (d.id) st.move(d.id, at);
  },
  edit: (m) => { const r = findEl(m.id); if (r) st.change('Edited the text of ' + r.name, () => { r.props.text = m.text; }); },
  rerender: () => renderCanvas(),
  ctx: (m) => { st.select(m.id, 'canvas'); const r = canvas.frame.getBoundingClientRect(); elementMenu(r.left + m.x * scale, r.top + m.y * scale); },
  key: (m) => onKey({ key: m.key, ctrlKey: m.ctrl, metaKey: m.meta, shiftKey: m.shift, altKey: m.alt, target: canvas.frame, preventDefault() {}, fromFrame: true }),
});
const findEl = (id) => { for (const pg of S.project.pages) for (const e of walk(pg.root)) if (e.id === id) return e; return null; };
let scale = 1;
const renderCanvas = (scroll = false) => canvas.render(S.project, st.page(), S.selected, scroll);

// ---------------------------------------------------------------- layout

const left = h('aside', { class: 'stu-left', 'aria-label': t('Elements') + ', ' + t('Layers') + ', ' + t('Pages') + ', ' + t('Data') });
const leftTabs = h('div', { class: 'stu-ltabs', role: 'tablist', 'aria-label': t('Elements') });
const leftBody = h('div', { class: 'stu-left-body', role: 'tabpanel', id: 'stu-lpanel', tabindex: '-1' });
left.append(leftTabs, leftBody);
const stage = h('div', { class: 'stu-stage' });
const scaler = h('div', { class: 'stu-scaler' }, canvas.frame);
stage.appendChild(scaler);
const center = h('section', { class: 'stu-center', 'aria-label': t('Canvas') }, stage);
const right = h('aside', { class: 'stu-right', 'aria-label': t('Inspector'), id: 'stu-inspector' });
const split = (side) => {
  const s = h('div', { class: 'stu-split', role: 'separator', 'aria-orientation': 'vertical', tabindex: '0', 'aria-label': side === 'left' ? 'Resize the library' : 'Resize the inspector', 'aria-valuemin': '220', 'aria-valuemax': '460' });
  const set = (w) => { w = Math.max(220, Math.min(460, Math.round(w))); prefs[side] = w; root.style.setProperty('--' + side, w + 'px'); s.setAttribute('aria-valuenow', String(w)); savePrefs(); fit(); };
  s.addEventListener('pointerdown', (e) => {
    e.preventDefault(); s.setPointerCapture(e.pointerId); const x0 = e.clientX, w0 = prefs[side] || (side === 'left' ? 272 : 320);
    const mv = (ev) => set(side === 'left' ? w0 + ev.clientX - x0 : w0 - (ev.clientX - x0));
    const up = () => { s.removeEventListener('pointermove', mv); s.removeEventListener('pointerup', up); };
    s.addEventListener('pointermove', mv); s.addEventListener('pointerup', up);
  });
  s.addEventListener('keydown', (e) => {
    const w = prefs[side] || (side === 'left' ? 272 : 320), d = (e.shiftKey ? 48 : 16) * (side === 'left' ? 1 : -1);
    if (e.key === 'ArrowLeft') { e.preventDefault(); set(w - d); } else if (e.key === 'ArrowRight') { e.preventDefault(); set(w + d); }
    else if (e.key === 'Home') { e.preventDefault(); set(220); } else if (e.key === 'End') { e.preventDefault(); set(460); }
  });
  s.setAttribute('aria-valuenow', String(prefs[side] || (side === 'left' ? 272 : 320)));
  return s;
};
const body = h('div', { class: 'stu-body' }, left, split('left'), center, split('right'), right);
for (const side of ['left', 'right']) if (prefs[side]) root.style.setProperty('--' + side, prefs[side] + 'px');

// toolbar
const projBtn = h('button', { type: 'button', class: 'stu-proj', id: 'stu-projects', onclick: () => projectsDialog() });
const undoBtn = ibtn('undo', 'Undo', () => { if (st.undo()) say(S.history.last); }, 'Ctrl+Z', { id: 'stu-undo' });
const redoBtn = ibtn('redo', 'Redo', () => { if (st.redo()) say(S.history.last); }, 'Ctrl+Shift+Z', { id: 'stu-redo' });
const bpSeg = h('div', { class: 'seg small stu-bp-seg', role: 'radiogroup', 'aria-label': t('Breakpoint'), id: 'stu-widths' });
for (const bp of ['desktop', 'tablet', 'phone']) {
  const b = h('button', { type: 'button', role: 'radio', 'data-bp': bp, title: t(bp[0].toUpperCase() + bp.slice(1)) + ' · ' + BP_WIDTH[bp] + ' px', onclick: () => st.setBp(bp) },
    icon(bp, 16), h('span', { label: bp[0].toUpperCase() + bp.slice(1) }));
  bpSeg.appendChild(b);
}
bpSeg.addEventListener('keydown', (e) => {
  const all = [...bpSeg.children], i = all.indexOf(document.activeElement); if (i < 0 || (e.key !== 'ArrowLeft' && e.key !== 'ArrowRight')) return;
  e.preventDefault(); const j = (i + (e.key === 'ArrowRight' ? 1 : all.length - 1)) % all.length; all[j].click(); all[j].focus();
});
const zoomBtn = h('button', { type: 'button', class: 'stu-btn ghost small', id: 'stu-zoom', onclick: () => { S.zoom = S.zoom === 'fit' ? '100' : 'fit'; fit(); updateBar(); } });
const bar = h('div', { class: 'stu-bar', role: 'toolbar', 'aria-label': t('Web studio') },
  projBtn, h('span', { class: 'stu-sep' }), undoBtn, redoBtn, h('span', { class: 'stu-sep' }), bpSeg, zoomBtn,
  h('span', { class: 'stu-grow' }),
  btn('Take a tour', () => startTour(), 'ghost small', 'play', { id: 'stu-tour-btn' }),
  btn('Preview', () => previewDialog(), 'ghost small', 'eye', { id: 'stu-preview', title: t('Preview') + ' (Ctrl+Enter)' }),
  btn('Import', () => importDialog(), 'ghost small', 'upload', { id: 'stu-import' }),
  btn('Export', () => exportProject(), 'ghost small', 'file', { id: 'stu-export', title: 'Export site.project.json (Ctrl+S saves here; this downloads the file)' }),
  btn('Download', () => downloadZip(), 'tonal small', 'download', { id: 'stu-download', title: 'Download the generated site as a zip' }),
  btn('Deploy', () => deployDialog(), 'filled small', 'rocket', { id: 'stu-deploy' }));
const panes = h('div', { class: 'seg small stu-panes', role: 'radiogroup', 'aria-label': 'Show' },
  [['left', 'Show the panels'], ['canvas', 'Show the canvas'], ['right', 'Show the inspector']].map(([k, label]) =>
    h('button', { type: 'button', role: 'radio', 'data-pane': k, onclick: () => { S.pane = k; root.dataset.pane = k; updateBar(); fit(); } }, h('span', { label }))));
const status = h('div', { class: 'stu-status' }, h('span', { class: 'stu-saved', role: 'status', 'aria-live': 'polite' }), h('span', { class: 'stu-last mono' }), h('span', { class: 'stu-grow' }), h('span', { class: 'stu-count' }), h('span', { class: 'stu-wide mono' }));
root.replaceChildren(bar, panes, body, status);
root.dataset.pane = S.pane;

const inspector = createInspector(right);
let layers = { draw() {} };
const LEFT = [['elements', 'Elements', 'grid'], ['layers', 'Layers', 'layers'], ['pages', 'Pages', 'page'], ['data', 'Data', 'db']];
function drawLeftTabs() {
  leftTabs.replaceChildren();
  for (const [k, label, ic] of LEFT) {
    const sel = S.leftTab === k;
    leftTabs.appendChild(h('button', { type: 'button', role: 'tab', id: 'stu-ltab-' + k, 'aria-selected': sel ? 'true' : 'false', 'aria-controls': 'stu-lpanel', tabindex: sel ? '0' : '-1', onclick: () => { S.leftTab = k; prefs.leftTab = k; savePrefs(); drawLeft(); } }, icon(ic, 16), h('span', { label })));
  }
  leftBody.setAttribute('aria-labelledby', 'stu-ltab-' + S.leftTab);
}
leftTabs.addEventListener('keydown', (e) => {
  const all = [...leftTabs.children], i = all.indexOf(document.activeElement); if (i < 0) return;
  let j = -1; if (e.key === 'ArrowRight') j = (i + 1) % all.length; else if (e.key === 'ArrowLeft') j = (i - 1 + all.length) % all.length; else if (e.key === 'Home') j = 0; else if (e.key === 'End') j = all.length - 1;
  if (j >= 0) { e.preventDefault(); all[j].click(); document.getElementById(all[j].id).focus(); }
});
function drawLeft() {
  drawLeftTabs();
  layers = { draw() {} };
  if (S.leftTab === 'elements') elementsPanel(leftBody, canvas);
  else if (S.leftTab === 'layers') layers = layersPanel(leftBody, canvas);
  else if (S.leftTab === 'pages') pagesPanel(leftBody);
  else dataPanel(leftBody);
}
const redrawLeftOnChange = () => { if (S.leftTab === 'layers') layers.draw(); else if (S.leftTab === 'pages') pagesPanel(leftBody); else if (S.leftTab === 'data' && S.from !== 'data') dataPanel(leftBody); };

function fit() {
  const w = BP_WIDTH[S.bp], aw = Math.max(200, stage.clientWidth - 32), ah = Math.max(240, stage.clientHeight - 32);
  scale = S.zoom === 'fit' ? Math.min(1, aw / w) : 1;
  canvas.frame.style.width = w + 'px'; canvas.frame.style.height = Math.round(ah / scale) + 'px';
  canvas.frame.style.transform = scale === 1 ? '' : 'scale(' + scale + ')';
  scaler.style.width = Math.round(w * scale) + 'px'; scaler.style.height = ah + 'px';
  canvas.frame.title = t('Canvas') + ': ' + st.page().name + ', ' + t(S.bp[0].toUpperCase() + S.bp.slice(1)) + ' ' + w + ' px';
  status.querySelector('.stu-wide').textContent = t(S.bp[0].toUpperCase() + S.bp.slice(1)) + ' ' + w + ' px · ' + Math.round(scale * 100) + '%';
}
new ResizeObserver(() => { fit(); root.classList.toggle('narrow', root.clientWidth < 980); }).observe(stage);
new ResizeObserver(() => { root.classList.toggle('narrow', root.clientWidth < 980); fit(); }).observe(root);

function updateBar() {
  projBtn.replaceChildren(icon('folder', 16), h('span', { class: 'stu-proj-name', text: S.project.title }), icon('down', 14));
  projBtn.setAttribute('aria-label', t('Projects') + ': ' + S.project.title);
  const past = S.history.past, fut = S.history.future;
  undoBtn.disabled = !S.history.canUndo; redoBtn.disabled = !S.history.canRedo;
  undoBtn.title = t('Undo') + (S.history.canUndo ? ': ' + past[past.length - 1].label : '') + ' (Ctrl+Z)';
  redoBtn.title = t('Redo') + (S.history.canRedo ? ': ' + fut[fut.length - 1].label : '') + ' (Ctrl+Shift+Z)';
  for (const b of bpSeg.children) { const on = b.dataset.bp === S.bp; b.setAttribute('aria-checked', on ? 'true' : 'false'); b.tabIndex = on ? 0 : -1; }
  for (const b of panes.children) b.setAttribute('aria-checked', b.dataset.pane === S.pane ? 'true' : 'false');
  zoomBtn.replaceChildren(icon('zoom', 16), h('span', { label: S.zoom === 'fit' ? 'Fit' : '100%' }));
  zoomBtn.setAttribute('aria-label', t('Zoom') + ': ' + (S.zoom === 'fit' ? t('Fit') : '100%'));
  let n = 0; for (const pg of S.project.pages) for (const e of walk(pg.root)) if (e !== pg.root) n++;
  status.querySelector('.stu-count').textContent = S.project.pages.length + (S.project.pages.length === 1 ? ' page · ' : ' pages · ') + n + ' elements';
  status.querySelector('.stu-last').textContent = S.history.last || '';
}
function updateSaved() {
  const s = status.querySelector('.stu-saved');
  s.replaceChildren(icon(S.saved === 'blocked' ? 'warn' : 'check', 14), h('span', { label: S.saved === 'blocked' ? 'Not saved: this browser blocks storage' : S.saved === 'saving' ? 'Saving…' : 'Saved in this browser' }), ' · ', h('span', { label: 'version' }), ' ' + S.project.version);
  s.classList.toggle('bad', S.saved === 'blocked');
}

const applyTokens = () => { for (const k of ['brand', 'ink', 'paper', 'line']) root.style.setProperty('--tk-' + k, S.project.tokens[k] || 'transparent'); };
st.on('change', (d) => { applyTokens(); renderCanvas(); st.save(); if (d.commit) { redrawLeftOnChange(); updateBar(); } if (S.from !== 'inspector' && !d.quiet) inspector.draw(); });
st.on('select', (d) => { canvas.select(S.selected, d.from !== 'canvas'); if (S.leftTab === 'layers') layers.draw(); inspector.draw(); });
st.on('page', () => { renderCanvas(); redrawLeftOnChange(); fit(); updateBar(); });
st.on('bp', () => { fit(); inspector.draw(); updateBar(); });
st.on('reset', () => { applyTokens(); renderCanvas(); drawLeft(); inspector.draw(); fit(); updateBar(); updateSaved(); });
st.on('saved', updateSaved);

// ---------------------------------------------------------------- keyboard

const typing = (n) => n && (n.isContentEditable || /^(INPUT|TEXTAREA|SELECT)$/.test(n.tagName));
function onKey(e) {
  if (!e.fromFrame && (typing(e.target) || !(root.contains(e.target) || (e.target.contains && e.target.contains(root))))) return;
  if (document.querySelector('.stu-overlay, .stu-menu')) return;
  const k = e.key, mod = e.ctrlKey || e.metaKey, sel = st.selected();
  const take = (fn) => { e.preventDefault(); fn(); };
  if (mod && !e.shiftKey && k.toLowerCase() === 'z') return take(() => { if (st.undo()) say(S.history.last); });
  if ((mod && e.shiftKey && k.toLowerCase() === 'z') || (mod && k.toLowerCase() === 'y')) return take(() => { if (st.redo()) say(S.history.last); });
  if (mod && k.toLowerCase() === 's') return take(() => { st.save(true); say(S.saved === 'blocked' ? 'This browser blocks storage, so nothing was saved. Export the project file instead.' : 'Saved in this browser.', true); });
  if (mod && k === 'Enter') return take(() => previewDialog());
  if (mod && k.toLowerCase() === 'v' && S.clipboard) return take(() => st.paste());
  if (!sel) { if (k === 'Escape') return; return; }
  if (mod && k.toLowerCase() === 'd') return take(() => st.duplicate(sel.id));
  if (mod && k.toLowerCase() === 'c' && (!getSelection() || getSelection().isCollapsed)) return take(() => { st.copy(sel.id); say(sel.name + ' copied.'); });
  if (mod && k.toLowerCase() === 'x') return take(() => { st.copy(sel.id); st.remove(sel.id); });
  if (k === 'Delete' || k === 'Backspace') return take(() => { if (sel.locked) say(sel.name + ' is locked. Unlock it to delete it.', true); else st.remove(sel.id); });
  if (k === 'Escape') return take(() => { const p = sel && findParent(sel.id); st.select(p ? p.id : null); });
  if (k === 'F2' || (e.fromFrame && k === 'Enter')) return take(() => { const n = document.getElementById('stu-insp-name'); if (n) { if (root.classList.contains('narrow')) { S.pane = 'right'; root.dataset.pane = 'right'; } n.focus(); n.select(); } });
  if (e.altKey && k === 'ArrowUp') return take(() => st.nudge(sel.id, -1));
  if (e.altKey && k === 'ArrowDown') return take(() => st.nudge(sel.id, 1));
  if (e.altKey && k === 'ArrowRight') return take(() => st.indent(sel.id));
  if (e.altKey && k === 'ArrowLeft') return take(() => st.outdent(sel.id));
  if (k === 'ContextMenu') return take(() => { const r = canvas.frame.getBoundingClientRect(); elementMenu(r.left + 40, r.top + 40); });
}
const findParent = (id) => { for (const e of walk(st.page().root)) if (e.children.some((c) => c.id === id)) return e.type === 'page' ? null : e; return null; };
document.addEventListener('keydown', onKey);

// ---------------------------------------------------------------- export, download, import

function exportProject() {
  download('site.project.json', toJson(S.project) + '\n', 'application/json');
  say('Exported site.project.json. The app\'s web studio opens it with Import a project file.', true);
}
function downloadZip() {
  const files = generate(S.project);
  download(slug(S.project.name) + '-site.zip', new Blob([zip(files)], { type: 'application/zip' }));
  say('Downloaded ' + Object.keys(files).length + ' files as ' + slug(S.project.name) + '-site.zip. Run it with docker compose up -d --build.', true);
}

function readProject(text) {
  const raw = JSON.parse(text);
  if (!raw || typeof raw !== 'object' || !Array.isArray(raw.pages)) throw new Error('This file has no pages, so it is not a web studio project file.');
  return fromJson(raw);
}
function importDialog() {
  dialog('Import', (b, close) => {
    const file = h('input', { type: 'file', id: 'stu-imp-file', accept: '.json,.html,.htm,application/json,text/html', class: 'sr-only' });
    const zoneEl = h('div', { class: 'stu-drop-zone', tabindex: '0', role: 'button', 'aria-describedby': 'stu-imp-help' }, icon('upload', 28), h('strong', { label: 'Drop a file here or choose one' }), h('span', { class: 'stu-f-help', text: 'site.project.json from the app or from here, or an HTML page' }));
    const paste = h('textarea', { id: 'stu-imp-html', rows: '5', class: 'mono', spellcheck: 'false', placeholder: '<section>…</section>' });
    const err = h('p', { class: 'stu-note warn', role: 'alert', hidden: true });
    const asPage = h('button', { type: 'button', role: 'switch', class: 'switch small', id: 'stu-imp-page', 'aria-checked': 'true', onclick: () => asPage.setAttribute('aria-checked', asPage.getAttribute('aria-checked') === 'true' ? 'false' : 'true') }, h('i'));
    const fail = (m) => { err.hidden = false; err.textContent = m; };
    const take = (name, text) => {
      err.hidden = true;
      try {
        if (/\.json$/i.test(name) || /^\s*\{/.test(text)) { const p = readProject(text); close(); st.newProject(null, p); say('Imported ' + p.title + ' as a new project in this browser.', true); return; }
        htmlImport(text, asPage.getAttribute('aria-checked') === 'true'); close();
      } catch (x) { fail('Could not import ' + (name || 'that') + ': ' + x.message); }
    };
    const readFile = (f) => { if (!f) return; if (f.size > 8 * 1024 * 1024) { fail('That file is larger than 8 MB.'); return; } f.text().then((x) => take(f.name, x), () => fail('The browser could not read that file.')); };
    file.addEventListener('change', () => readFile(file.files[0]));
    zoneEl.addEventListener('click', () => file.click());
    zoneEl.addEventListener('keydown', (e) => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); file.click(); } });
    zoneEl.addEventListener('dragover', (e) => { e.preventDefault(); zoneEl.classList.add('over'); });
    zoneEl.addEventListener('dragleave', () => zoneEl.classList.remove('over'));
    zoneEl.addEventListener('drop', (e) => { e.preventDefault(); zoneEl.classList.remove('over'); readFile(e.dataTransfer.files[0]); });
    b.append(zoneEl, file, h('p', { class: 'stu-f-help', id: 'stu-imp-help', text: 'A project file opens as a new project and never replaces one kept here. HTML becomes elements where it can; what it cannot read stays as a code embed and is listed by name.' }),
      h('div', { class: 'stu-f switchrow' }, h('label', { for: 'stu-imp-page' }, h('span', { label: 'Add as a new page' }), h('span', { class: 'stu-f-help', text: ' (off: start a new project)' })), asPage),
      h('label', { class: 'stu-field', for: 'stu-imp-html' }, h('span', { label: 'Or paste HTML' })), paste, err,
      h('div', { class: 'stu-row end' }, btn('Cancel', close, 'ghost'), btn('Import the pasted HTML', () => { if (paste.value.trim()) take('', paste.value); else fail('Paste some HTML first.'); }, 'filled')));
  });
}
function htmlImport(text, asPage) {
  const r = importHtml(text);
  if (!r.root.children.length) throw new Error('nothing in that HTML could be shown.');
  const name = (r.title || 'Imported page').slice(0, 60);
  if (asPage) {
    let route = '/' + slug(name), k = 2; while (S.project.pages.some((p) => p.route === route)) route = '/' + slug(name) + '-' + k++;
    st.change('Imported the page ' + name, () => S.project.pages.push({ name, route, root: r.root }));
    st.setPage(S.project.pages.length - 1);
  } else {
    const p = fromJson({ name: slug(name), title: name, tokens: { brand: '#C2410C', ink: '#2B211A', paper: '#FBF8F3', line: '#E3D8CB' }, pages: [{ name: 'Home', route: '/', root: r.root }] });
    st.newProject(null, p);
  }
  dialog('What could not be converted', (b2, close2) => {
    b2.append(r.notConverted.length ? h('ul', { class: 'stu-checks' }, r.notConverted.map((x) => h('li', null, icon('warn', 16), x))) : h('p', { class: 'stu-note ok' }, icon('check', 16), h('span', { label: 'Everything converted.' })),
      h('p', { class: 'stu-f-help', text: 'Pictures keep their addresses. A picture with a relative address shows once the file sits beside the site.' }),
      h('div', { class: 'stu-row end' }, btn('Done', close2, 'filled')));
  });
}

// ---------------------------------------------------------------- projects

function projectsDialog() {
  dialog('Projects', (b, close) => {
    const list = h('ul', { class: 'stu-projects' });
    const draw = () => {
      list.replaceChildren();
      for (const p of st.projects()) {
        const cur = p.id === S.projectId;
        list.appendChild(h('li', { class: cur ? 'cur' : '' },
          h('div', { class: 'stu-proj-info' }, h('strong', { text: p.title }), h('span', { class: 'stu-f-help', text: p.pages + (p.pages === 1 ? ' page · ' : ' pages · ') + new Date(p.at).toLocaleString() })),
          cur ? h('span', { class: 'stu-pill', text: 'Open' }) : btn('Open', () => { st.openStored(p.id); close(); }, 'tonal small'),
          ibtn('copy', 'Duplicate', () => { st.copyStored(p.id); close(); }),
          ibtn('trash', 'Delete', async () => { if (await confirmBox('Delete this project?', `"${p.title}" is removed from this browser. Export it first if you may want it again.`)) { st.forget(p.id); if (cur) st.start(); draw(); } })));
      }
      if (!list.children.length) list.appendChild(h('li', null, h('span', { class: 'stu-f-help', text: S.saved === 'blocked' ? 'This browser blocks storage, so projects are not kept here. Export the project file to keep your work.' : 'No projects yet.' })));
    };
    draw();
    b.append(h('p', { class: 'stu-f-help', label: 'Kept in this browser' }), list,
      h('div', { class: 'stu-row' }, btn('New blank project', () => { st.newProject('blank'); close(); }, 'tonal', 'plus'), btn('New from the café sample', () => { st.newProject('sample'); close(); }, 'ghost', 'plus'),
        btn('Import', () => { close(); importDialog(); }, 'ghost', 'upload')));
  }, { wide: true });
}

// ---------------------------------------------------------------- preview

function previewDialog() {
  let bp = S.bp, pi = S.pageIndex, onMsg = null;
  dialog('Preview', (b, close) => {
    const frame = h('iframe', { class: 'stu-preview-frame', sandbox: 'allow-scripts allow-popups allow-popups-to-escape-sandbox', title: t('Preview') });
    const pages = h('select', { 'aria-label': t('Page'), id: 'stu-prev-page' }, S.project.pages.map((p, i) => h('option', { value: String(i), text: p.name + '  ' + p.route })));
    const seg = h('div', { class: 'seg small', role: 'radiogroup', 'aria-label': t('Breakpoint') });
    const note = h('p', { class: 'stu-f-help', role: 'status' });
    const draw = () => {
      pages.value = String(pi);
      seg.replaceChildren(...['desktop', 'tablet', 'phone'].map((x) => h('button', { type: 'button', role: 'radio', 'aria-checked': x === bp ? 'true' : 'false', onclick: () => { bp = x; draw(); } }, icon(x, 16), h('span', { label: x[0].toUpperCase() + x.slice(1) }))));
      frame.style.width = Math.min(BP_WIDTH[bp], b.clientWidth - 8) + 'px';
      frame.srcdoc = previewDoc(S.project, S.project.pages[pi]);
    };
    pages.addEventListener('change', () => { pi = Number(pages.value); draw(); });
    onMsg = (e) => {
      if (e.source !== frame.contentWindow || !e.data || e.data.studio !== 1) return;
      if (e.data.type === 'nav') { const href = String(e.data.href).split('#')[0].replace(/\/+$/, '') || '/'; const i = S.project.pages.findIndex((p) => p.route === href || p.route === '/' + href.replace(/^\.?\//, '')); if (i >= 0) { pi = i; draw(); note.textContent = 'Opened ' + S.project.pages[i].name + '.'; } else note.textContent = href + ' is not a page of this project.'; }
      if (e.data.type === 'escape') close();
      if (e.data.type === 'form') note.textContent = 'On the deployed site this form posts to its Send to address. The preview does not send anything.';
    };
    window.addEventListener('message', onMsg);
    b.append(h('div', { class: 'stu-row' }, pages, seg, note), h('div', { class: 'stu-preview-stage' }, frame));
    requestAnimationFrame(draw);
  }, { wide: true, onClose: () => window.removeEventListener('message', onMsg) });
}

// ---------------------------------------------------------------- deploy

function deployDialog() {
  dialog('Deploy ' + S.project.title, (b, close) => {
    const handoff = (what) => {
      exportProject();
      openApp();
      say('Saved site.project.json and asked the browser to open Monitoring Tools, which offers to import it. Then ' + what + '. If the app does not open, choose Import a project file in its web studio.', true);
    };
    const card = (title, ok, text, action) => h('li', { class: 'stu-dcard' + (ok ? ' ok' : '') },
      h('div', { class: 'stu-row' }, h('h3', { label: title }), h('span', { class: 'stu-pill ' + (ok ? 'ok' : 'warn') }, h('span', { label: ok ? 'Works here' : 'Needs the app' }))),
      h('p', { text }), action);
    b.append(h('p', { class: 'stu-pill' }, icon('lock', 14), h('span', { label: 'Nothing is uploaded from this page' })),
      h('ul', { class: 'stu-dcards' },
        card('Download the site', true, 'The generated project as a zip: pages, stylesheet, Dockerfile, Compose file and the project file. Run it anywhere with docker compose up -d --build.', btn('Download the zip', () => { downloadZip(); }, 'filled', 'download')),
        card('This computer', false, 'A web page cannot run Docker. Monitoring Tools builds the image, starts it, waits for the health check and gives the address.', btn('Open in Monitoring Tools', () => handoff('choose Deploy, This computer'), 'tonal', 'file')),
        card('Your own server', false, 'Deploying over SSH needs the app, which keeps your key on your computer and checks the server first.', btn('Open in Monitoring Tools', () => handoff('choose Deploy, Your own server'), 'tonal', 'file')),
        card('Appliance image', false, 'Building and boot-testing a bootable image needs Docker and the app.', btn('Open in Monitoring Tools', () => handoff('choose Deploy, Appliance image'), 'tonal', 'file')),
        card('AWS', false, 'Signing in to AWS and creating billed resources is done in the app, which shows the cost first and never stores your keys in the project.', btn('Open in Monitoring Tools', () => handoff('choose Deploy, AWS'), 'tonal', 'file'))),
      h('p', { class: 'stu-f-help', text: 'Open in Monitoring Tools saves site.project.json in your Downloads folder and asks the browser to open the app, which finds the file and asks before importing it as a new project; every element, setting, page, collection and theme value comes across. The link carries no file name or setting. If the app is not installed or the browser does not open it, the file is still in Downloads: in the app, open the web studio and choose Import a project file.' }),
      h('div', { class: 'stu-row end' }, btn('Close', close, 'ghost')));
  }, { wide: true });
}

/** Asks the browser to open the app through its monitoring-tools: link. The link only says what to open; a hidden frame
 * keeps this page where it is when no app answers. */
function openApp() {
  const f = h('iframe', { src: 'monitoring-tools://web-studio/import', hidden: true, title: 'Open Monitoring Tools', 'aria-hidden': 'true' });
  document.body.appendChild(f);
  setTimeout(() => f.remove(), 3000);
}

// ---------------------------------------------------------------- tour and help

function startTour() {
  const narrow = () => root.classList.contains('narrow');
  const showPane = (p) => () => { if (narrow()) { S.pane = p; root.dataset.pane = p; updateBar(); fit(); } };
  tour([
    { el: '#stu-ltab-elements', title: 'The element library', text: 'Thirty-seven elements in six groups. Drag one onto the canvas or the layers, or press Enter to add it where the selection is.', before: () => { showPane('left')(); S.leftTab = 'elements'; drawLeft(); } },
    { el: '.stu-center', title: 'The canvas is the real page', text: 'This is the generated site itself. Click to select, drag to move, double-click a heading, text or button to edit its words.', before: showPane('canvas') },
    { el: '#stu-widths', title: 'Three widths', text: 'Desktop, tablet and phone. On a tablet or a phone, Layout and Style changes become overrides for that width only.', before: showPane('canvas') },
    { el: '#stu-ltab-layers', title: 'Layers', text: 'The page as a tree. Drag to nest, Alt and the arrow keys to move, F2 to rename, and hide or lock any element.', before: () => { showPane('left')(); S.leftTab = 'layers'; drawLeft(); } },
    { el: '#stu-inspector', title: 'The inspector', text: 'Every setting in nine sections: content, layout, style, states, responsive, data, actions, access and advanced, each with Reset.', before: showPane('right') },
    { el: '#stu-undo', title: 'Undo everything', text: 'Every change is a named step. Ctrl+Z and Ctrl+Shift+Z work on the canvas and in the panels.' },
    { el: '#stu-export', title: 'One file with the app', text: 'Export writes site.project.json, the very file the app\'s web studio opens. Import takes it back, or an HTML page.' },
    { el: '#stu-deploy', title: 'Honest deploys', text: 'Download works here. Docker, SSH, the appliance image and AWS need the app, and each says how to get there.' },
  ], { onDone: () => { prefs.toured = true; savePrefs(); } });
}

// The site's command palette (Ctrl+Shift+F) runs the studio's actions too.
if (window.SITE && Array.isArray(window.SITE.actions)) {
  const A = (label, key, run) => window.SITE.actions.push({ t: 'Studio: ' + label, key, run });
  A('Undo', 'Ctrl+Z', () => st.undo()); A('Redo', 'Ctrl+Shift+Z', () => st.redo());
  A('Preview', 'Ctrl+Enter', previewDialog); A('Download the site as a zip', '', downloadZip); A('Export the project file', '', exportProject);
  A('Import a project file or HTML', '', importDialog); A('Deploy', '', deployDialog); A('Projects', '', projectsDialog); A('Add a page', '', () => addPageDialog(S.pageIndex));
  A('Take a tour', '', startTour); A('Desktop width', '', () => st.setBp('desktop')); A('Tablet width', '', () => st.setBp('tablet')); A('Phone width', '', () => st.setBp('phone'));
  for (const k of KINDS_LIST) A('Add ' + k.label.toLowerCase(), '', () => st.add(k.type));
}

// Language switches redraw the words that live in attributes.
new MutationObserver(() => { drawLeft(); inspector.draw(); updateBar(); updateSaved(); fit(); }).observe(document.documentElement, { attributes: true, attributeFilter: ['data-lang'] });

S.leftTab = ['elements', 'layers', 'pages', 'data'].includes(prefs.leftTab) ? prefs.leftTab : 'elements';
st.start();
root.removeAttribute('aria-busy');
if (!prefs.toured && !matchMedia('(max-width: 700px)').matches) setTimeout(() => { if (!document.querySelector('.stu-overlay')) startTour(); }, 900);
