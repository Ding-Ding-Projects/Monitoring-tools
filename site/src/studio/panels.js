// The left side of the studio: the element library, the layers tree, the pages and the data collections.
import { CATEGORIES, KINDS_LIST, kind, isContainer } from './catalog.js';
import { blankPage, copyWithNewIds, find, parentOf, slug, walk } from './model.js';
import { L, t } from './i18n.js';
import { h, icon, ibtn, btn, menu, dialog, confirmBox, say } from './ui.js';
import * as st from './state.js';

const { S } = st;
const miniRx = (input, host, onChange, key) => (window.SITE && window.SITE.miniBuilder ? window.SITE.miniBuilder(input, host, onChange, key)
  : { test: (s) => s.toLowerCase().includes(input.value.trim().toLowerCase()), mark: (s) => s.replace(/[&<>]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;' }[c])) });

// ---------------------------------------------------------------- elements

export function elementsPanel(host, canvas) {
  host.replaceChildren();
  const field = h('div', { class: 'stu-filter' });
  const input = h('input', { type: 'search', id: 'stu-el-q', 'aria-label': t('Find an element'), placeholder: t('Find an element'), autocomplete: 'off', spellcheck: 'false' });
  field.appendChild(input);
  const list = h('div', { class: 'stu-lib' });
  host.append(field, list, h('p', { class: 'stu-hint', text: 'Drag onto the page or the layers. Enter or a click adds the element where the selection is.' }));
  const rx = miniRx(input, field, draw, 'studio-elements');
  function tile(k) {
    const b = h('button', { type: 'button', class: 'stu-tile', draggable: 'true', 'data-type': k.type, title: t(k.label) + ' · ' + t('Drag onto the page or press Enter to add') },
      icon(k.icon, 20), h('span', { label: k.label }));
    b.addEventListener('click', () => { st.add(k.type); say(k.label + ' added.'); });
    b.addEventListener('dragstart', (e) => { S.drag = { type: k.type }; e.dataTransfer.effectAllowed = 'copy'; e.dataTransfer.setData('text/plain', k.label); canvas.drag(null); b.classList.add('drag'); });
    b.addEventListener('dragend', () => { S.drag = null; canvas.dragEnd(); b.classList.remove('drag'); });
    b.addEventListener('contextmenu', (e) => {
      e.preventDefault(); e.stopPropagation(); const sel = st.selected();
      menu(e.clientX, e.clientY, [
        ['Add inside the selection', '', () => st.add(k.type, st.resolveTarget(sel.id, 'inside')), !sel || !isContainer(sel.type)],
        ['Add after the selection', 'Enter', () => st.add(k.type, st.resolveTarget(sel.id, 'after')), !sel],
        ['Add at the end of the page', '', () => st.add(k.type, st.resolveTarget('root'))],
      ]);
    });
    return b;
  }
  function draw() {
    list.replaceChildren();
    let shown = 0;
    for (const c of CATEGORIES) {
      const ks = KINDS_LIST.filter((k) => k.category === c && rx.test(k.label + ' ' + k.type + ' ' + c + ' ' + t(k.label)));
      if (!ks.length) continue;
      shown += ks.length;
      list.append(h('h3', { class: 'stu-cat', label: c }), h('div', { class: 'stu-tiles' }, ks.map(tile)));
    }
    if (!shown) list.append(h('p', { class: 'stu-hint', text: 'No element matches.' }));
  }
  draw();
}

// ---------------------------------------------------------------- layers

const collapsed = new Set();
const zone = (e, row, container) => {
  const r = row.getBoundingClientRect(), y = (e.clientY - r.top) / r.height;
  if (container) return y < 0.28 ? 'before' : y > 0.72 ? 'after' : 'inside';
  return y < 0.5 ? 'before' : 'after';
};
function dropAt(refId, where) {
  const at = st.resolveTarget(refId, where);
  if (S.drag && S.drag.type) st.add(S.drag.type, at);
  else if (S.drag && S.drag.id) st.move(S.drag.id, at);
  S.drag = null;
}

export function layersPanel(host, canvas) {
  host.replaceChildren();
  const field = h('div', { class: 'stu-filter' });
  const input = h('input', { type: 'search', id: 'stu-layer-q', 'aria-label': t('Filter layers'), placeholder: t('Filter layers'), autocomplete: 'off', spellcheck: 'false' });
  field.appendChild(input);
  const tree = h('div', { class: 'stu-tree', role: 'tree', 'aria-label': t('Layers'), 'aria-multiselectable': 'false' });
  host.append(field, tree, h('p', { class: 'stu-hint', text: 'Drag to reorder or nest. Alt+arrows move the selected layer; F2 renames it.' }));
  const rx = miniRx(input, field, draw, 'studio-layers');

  function row(e, level, hasKids) {
    const k = kind(e.type) || { label: e.type, icon: '' };
    const isSel = S.selected === e.id;
    const r = h('div', { class: 'stu-layer' + (isSel ? ' sel' : '') + (e.hidden ? ' off' : ''), role: 'treeitem', 'aria-level': String(level + 1), 'aria-selected': isSel ? 'true' : 'false',
      tabindex: isSel ? '0' : '-1', 'data-id': e.id, draggable: e.locked ? 'false' : 'true', 'aria-label': e.name + (e.name !== k.label ? ', ' + k.label : '') + (e.hidden ? ', ' + t('Hidden') : '') + (e.locked ? ', ' + t('Locked') : '') });
    if (hasKids) r.setAttribute('aria-expanded', collapsed.has(e.id) ? 'false' : 'true');
    r.style.setProperty('--lv', level);
    const tw = h('button', { type: 'button', class: 'stu-twist', tabindex: '-1', 'aria-hidden': 'true', onclick: (ev) => { ev.stopPropagation(); toggle(e.id); } }, hasKids ? icon('chevron', 14) : null);
    if (!hasKids) tw.style.visibility = 'hidden';
    const name = h('span', { class: 'stu-layer-name', text: e.name, title: e.name });
    const type = e.name !== k.label ? h('span', { class: 'stu-layer-type', text: t(k.label) }) : null;
    const eye = ibtn(e.hidden ? 'eyeOff' : 'eye', e.hidden ? 'Show' : 'Hide', (ev) => { ev.stopPropagation(); st.change((e.hidden ? 'Showed ' : 'Hid ') + e.name, () => { e.hidden = !e.hidden; }); }, null, { tabindex: '-1', 'aria-pressed': e.hidden ? 'true' : 'false' });
    const lock = ibtn(e.locked ? 'lock' : 'unlock', e.locked ? 'Unlock' : 'Lock', (ev) => { ev.stopPropagation(); st.change((e.locked ? 'Unlocked ' : 'Locked ') + e.name, () => { e.locked = !e.locked; }); }, null, { tabindex: '-1', 'aria-pressed': e.locked ? 'true' : 'false' });
    eye.classList.add('mini'); lock.classList.add('mini');
    if (e.locked) lock.classList.add('on'); if (e.hidden) eye.classList.add('on');
    r.append(...[tw, h('span', { class: 'stu-layer-icon' }, icon(k.icon, 16)), name, type, h('span', { class: 'stu-layer-acts' }, eye, lock)].filter(Boolean));
    r.addEventListener('click', () => { st.select(e.id, 'layers'); });
    r.addEventListener('dblclick', () => rename(r, e));
    r.addEventListener('contextmenu', (ev) => { ev.preventDefault(); ev.stopPropagation(); st.select(e.id, 'layers'); elementMenu(ev.clientX, ev.clientY); });
    r.addEventListener('dragstart', (ev) => { if (e.locked) { ev.preventDefault(); return; } S.drag = { id: e.id }; ev.dataTransfer.effectAllowed = 'move'; ev.dataTransfer.setData('text/plain', e.name); canvas.drag(e.id); });
    r.addEventListener('dragend', () => { S.drag = null; canvas.dragEnd(); clearMarks(); });
    r.addEventListener('dragover', (ev) => { if (!S.drag) return; ev.preventDefault(); clearMarks(); r.dataset.drop = zone(ev, r, isContainer(e.type)); });
    r.addEventListener('dragleave', () => { delete r.dataset.drop; });
    r.addEventListener('drop', (ev) => { if (!S.drag) return; ev.preventDefault(); const w = zone(ev, r, isContainer(e.type)); clearMarks(); dropAt(e.id, w); });
    return r;
  }
  function clearMarks() { tree.querySelectorAll('[data-drop]').forEach((n) => delete n.dataset.drop); }
  function rename(r, e) {
    const name = r.querySelector('.stu-layer-name');
    const inp = h('input', { class: 'stu-rename', value: e.name, 'aria-label': t('Rename') });
    name.replaceWith(inp); inp.focus(); inp.select();
    let done = false;
    const finish = (keep) => { if (done) return; done = true; const v = inp.value.trim(); if (keep && v && v !== e.name) st.change('Renamed ' + e.name + ' to ' + v, () => { e.name = v; }); else draw(); };
    inp.addEventListener('keydown', (ev) => { ev.stopPropagation(); if (ev.key === 'Enter') finish(true); else if (ev.key === 'Escape') finish(false); });
    inp.addEventListener('blur', () => finish(true));
  }
  function toggle(id) { if (collapsed.has(id)) collapsed.delete(id); else collapsed.add(id); draw(); }
  function draw() {
    const focused = document.activeElement && tree.contains(document.activeElement);
    tree.replaceChildren();
    const root = st.page().root;
    const pr = h('div', { class: 'stu-layer root' + (S.selected ? '' : ' sel'), role: 'treeitem', 'aria-level': '1', 'aria-selected': S.selected ? 'false' : 'true', tabindex: S.selected ? '-1' : '0', 'data-id': 'root', 'aria-label': t('Page') + ': ' + st.page().name });
    pr.append(h('span', { class: 'stu-layer-icon' }, icon('page', 16)), h('span', { class: 'stu-layer-name', text: st.page().name }), h('span', { class: 'stu-layer-type', text: st.page().route }));
    pr.addEventListener('click', () => st.select(null, 'layers'));
    pr.addEventListener('dragover', (ev) => { if (!S.drag) return; ev.preventDefault(); clearMarks(); pr.dataset.drop = 'inside'; });
    pr.addEventListener('drop', (ev) => { if (!S.drag) return; ev.preventDefault(); clearMarks(); dropAt('root', 'inside'); });
    tree.appendChild(pr);
    const filtering = input.value.trim().length > 0;
    const matches = (e) => rx.test(e.name + ' ' + e.type + ' ' + t((kind(e.type) || {}).label || ''));
    const visible = (e) => !filtering || [...walk(e)].some(matches);
    const walkRows = (e, level) => {
      for (const c of e.children) {
        if (!visible(c)) continue;
        const hasKids = c.children.length > 0;
        tree.appendChild(row(c, level, hasKids));
        if (hasKids && (filtering || !collapsed.has(c.id))) walkRows(c, level + 1);
      }
    };
    walkRows(root, 1);
    if (root.children.length === 0) tree.appendChild(h('p', { class: 'stu-hint', text: 'This page is empty. Drag an element from the library onto the canvas or here.' }));
    if (focused) { const s = tree.querySelector('[tabindex="0"]'); if (s) s.focus(); }
    const s = tree.querySelector('.sel'); if (s && s.scrollIntoView) s.scrollIntoView({ block: 'nearest' });
  }
  tree.addEventListener('keydown', (ev) => {
    const rows = [...tree.querySelectorAll('[role=treeitem]')], cur = document.activeElement, i = rows.indexOf(cur);
    if (i < 0) return;
    const id = cur.dataset.id, go = (n) => { if (!n) return; st.select(n.dataset.id === 'root' ? null : n.dataset.id, 'layers'); const f = tree.querySelector('[data-id="' + n.dataset.id + '"]'); if (f) f.focus(); };
    if (ev.altKey && id !== 'root') {
      const map = { ArrowUp: () => st.nudge(id, -1), ArrowDown: () => st.nudge(id, 1), ArrowRight: () => st.indent(id), ArrowLeft: () => st.outdent(id) };
      if (map[ev.key]) { ev.preventDefault(); ev.stopPropagation(); map[ev.key](); const f = tree.querySelector('[data-id="' + id + '"]'); if (f) f.focus(); }
      return;
    }
    if (ev.key === 'ArrowDown') { ev.preventDefault(); go(rows[i + 1]); }
    else if (ev.key === 'ArrowUp') { ev.preventDefault(); go(rows[i - 1]); }
    else if (ev.key === 'Home') { ev.preventDefault(); go(rows[0]); }
    else if (ev.key === 'End') { ev.preventDefault(); go(rows[rows.length - 1]); }
    else if (ev.key === 'ArrowRight' && cur.getAttribute('aria-expanded') === 'false') { ev.preventDefault(); toggle(id); tree.querySelector('[data-id="' + id + '"]').focus(); }
    else if (ev.key === 'ArrowRight' && cur.getAttribute('aria-expanded') === 'true') { ev.preventDefault(); go(rows[i + 1]); }
    else if (ev.key === 'ArrowLeft' && cur.getAttribute('aria-expanded') === 'true') { ev.preventDefault(); toggle(id); tree.querySelector('[data-id="' + id + '"]').focus(); }
    else if (ev.key === 'ArrowLeft' && id !== 'root') { ev.preventDefault(); const p = parentOf(st.page().root, id); go(tree.querySelector('[data-id="' + (p && p.type !== 'page' ? p.id : 'root') + '"]')); }
    else if (ev.key === 'F2' && id !== 'root') { ev.preventDefault(); rename(cur, find(S.project, id).element); }
    else if ((ev.key === 'Enter' || ev.key === ' ') && id !== 'root') { ev.preventDefault(); st.select(id, 'layers'); }
  });
  draw();
  return { draw };
}

/** The element's right-click menu, shared by the canvas and the layers. Every item names the key that does the same. */
export function elementMenu(x, y) {
  const e = st.selected();
  if (!e) {
    menu(x, y, [['Paste', 'Ctrl+V', () => st.paste(), !S.clipboard], ['Add a page', '', () => addPageDialog()]]);
    return;
  }
  menu(x, y, [
    ['Duplicate', 'Ctrl+D', () => st.duplicate(e.id)],
    ['Copy', 'Ctrl+C', () => { st.copy(e.id); say(e.name + ' copied.'); }],
    ['Cut', 'Ctrl+X', () => { st.copy(e.id); st.remove(e.id); }, e.locked],
    ['Paste', 'Ctrl+V', () => st.paste(), !S.clipboard],
    null,
    ['Move up', 'Alt+↑', () => st.nudge(e.id, -1), e.locked], ['Move down', 'Alt+↓', () => st.nudge(e.id, 1), e.locked],
    ['Indent', 'Alt+→', () => st.indent(e.id), e.locked], ['Outdent', 'Alt+←', () => st.outdent(e.id), e.locked],
    ['Wrap in a container', '', () => st.wrap(e.id), e.locked], ['Select the parent', 'Esc', () => { const p = parentOf(st.page().root, e.id); st.select(p && p.type !== 'page' ? p.id : null); }],
    null,
    [e.hidden ? 'Show' : 'Hide', '', () => st.change((e.hidden ? 'Showed ' : 'Hid ') + e.name, () => { e.hidden = !e.hidden; })],
    [e.locked ? 'Unlock' : 'Lock', '', () => st.change((e.locked ? 'Unlocked ' : 'Locked ') + e.name, () => { e.locked = !e.locked; })],
    ['Delete', 'Del', () => st.remove(e.id), e.locked],
  ]);
}

// ---------------------------------------------------------------- pages

function uniqueRoute(route, except) {
  let r = '/' + String(route || '').trim().replace(/^\/+|\/+$/g, '');
  if (r === '/') r = '/';
  const taken = (x) => S.project.pages.some((p) => p !== except && p.route === x);
  if (!taken(r)) return r;
  for (let i = 2; ; i++) if (!taken(r + '-' + i)) return r + '-' + i;
}
export function addPageDialog(after) {
  dialog('Add a page', (body, close) => {
    const name = h('input', { id: 'stu-np-name', value: 'New page', autofocus: true });
    const route = h('input', { id: 'stu-np-route', class: 'mono', value: '/new-page' });
    name.addEventListener('input', () => { route.value = '/' + slug(name.value); });
    const make = () => {
      const pg = blankPage(name.value.trim() || 'New page', uniqueRoute(route.value || slug(name.value)));
      const i = after == null ? S.project.pages.length : after + 1;
      st.change('Added the page ' + pg.name, () => S.project.pages.splice(i, 0, pg));
      st.setPage(i); close();
    };
    body.append(h('label', { class: 'stu-field', for: 'stu-np-name' }, h('span', { label: 'Name' })), name,
      h('label', { class: 'stu-field', for: 'stu-np-route' }, h('span', { label: 'Route' })), route,
      h('p', { class: 'stu-hint', text: 'The route is the address of the page on the site, such as /menu. It becomes menu/index.html in the download.' }),
      h('div', { class: 'stu-row end' }, btn('Cancel', close, 'ghost'), btn('Add a page', make, 'filled', 'plus')));
    body.addEventListener('keydown', (e) => { if (e.key === 'Enter' && e.target.tagName === 'INPUT') { e.preventDefault(); make(); } });
  });
}

export function pagesPanel(host) {
  host.replaceChildren();
  const list = h('ul', { class: 'stu-pages', 'aria-label': t('Pages') });
  S.project.pages.forEach((pg, i) => {
    const cur = i === S.pageIndex;
    const open = h('button', { type: 'button', class: 'stu-page-open', 'aria-current': cur ? 'page' : null, onclick: () => st.setPage(i) },
      icon(pg.route === '/' ? 'home' : 'page', 16), h('span', { class: 'stu-page-name', text: pg.name }), h('span', { class: 'stu-page-route mono', text: pg.route }));
    const more = ibtn('more', 'Page actions', (e) => {
      const r = e.currentTarget.getBoundingClientRect();
      menu(r.left, r.bottom + 4, [
        ['Rename', '', () => renamePage(pg)],
        ['Duplicate', '', () => { const c = { name: pg.name + ' copy', route: uniqueRoute(pg.route + '-copy'), root: copyWithNewIds(pg.root) }; st.change('Duplicated the page ' + pg.name, () => S.project.pages.splice(i + 1, 0, c)); st.setPage(i + 1); }],
        ['Move up', '', () => st.change('Moved the page ' + pg.name + ' up', () => { S.project.pages.splice(i, 1); S.project.pages.splice(i - 1, 0, pg); S.pageIndex = i - 1; }), i === 0],
        ['Move down', '', () => st.change('Moved the page ' + pg.name + ' down', () => { S.project.pages.splice(i, 1); S.project.pages.splice(i + 1, 0, pg); S.pageIndex = i + 1; }), i === S.project.pages.length - 1],
        ['Set as the home page', '', () => st.change(pg.name + ' is now the home page', () => { const home = S.project.pages.find((p) => p.route === '/'); if (home) home.route = uniqueRoute('/' + slug(home.name), home); pg.route = '/'; }), pg.route === '/'],
        null,
        ['Delete', '', async () => { if (await confirmBox('Delete this page?', `"${pg.name}" and everything on it leaves the project. Undo brings it back while this tab is open.`)) { st.change('Deleted the page ' + pg.name, () => S.project.pages.splice(i, 1)); st.setPage(Math.max(0, i - 1)); } }, S.project.pages.length === 1],
      ]);
    });
    list.appendChild(h('li', { class: cur ? 'cur' : '' }, open, more));
  });
  host.append(list, btn('Add a page', () => addPageDialog(S.pageIndex), 'tonal', 'plus'),
    h('p', { class: 'stu-hint', text: 'Every page shares the theme and the collections. Links such as /menu in a nav bar go to the page with that route.' }));
}
function renamePage(pg) {
  dialog('Rename', (body, close) => {
    const name = h('input', { id: 'stu-rp-name', value: pg.name, autofocus: true });
    const route = h('input', { id: 'stu-rp-route', class: 'mono', value: pg.route });
    const ok = () => { const n = name.value.trim() || pg.name, r = uniqueRoute(route.value, pg); st.change('Renamed the page ' + pg.name, () => { pg.name = n; pg.route = r; }); close(); };
    body.append(h('label', { class: 'stu-field', for: 'stu-rp-name' }, h('span', { label: 'Name' })), name,
      h('label', { class: 'stu-field', for: 'stu-rp-route' }, h('span', { label: 'Route' })), route,
      h('div', { class: 'stu-row end' }, btn('Cancel', close, 'ghost'), btn('Done', ok, 'filled')));
    body.addEventListener('keydown', (e) => { if (e.key === 'Enter' && e.target.tagName === 'INPUT') { e.preventDefault(); ok(); } });
  });
}

// ---------------------------------------------------------------- data

let openCollection = 0;
export function dataPanel(host) {
  host.replaceChildren();
  const cs = S.project.collections;
  if (openCollection >= cs.length) openCollection = Math.max(0, cs.length - 1);
  const tabs = h('div', { class: 'stu-chips', role: 'group', 'aria-label': t('Data') },
    cs.map((c, i) => h('button', { type: 'button', class: 'stu-chip', 'aria-pressed': i === openCollection ? 'true' : 'false', onclick: () => { openCollection = i; dataPanel(host); } }, icon('db', 14), c.name)),
    h('button', { type: 'button', class: 'stu-chip add', onclick: () => {
      let n = 'Items', k = 2; while (cs.some((c) => c.name === n)) n = 'Items ' + k++;
      st.change('Added the collection ' + n, () => cs.push({ name: n, fields: ['name'], rows: [] })); openCollection = cs.length - 1;
    } }, icon('plus', 14), h('span', { label: 'Add a collection' })));
  host.appendChild(tabs);
  if (!cs.length) { host.appendChild(h('p', { class: 'stu-hint', text: 'No collections yet. A collection is a small table, such as menu items or team members. A card set to repeat for a collection shows one card per row, and Text from can show a field.' })); return; }
  const c = cs[openCollection];
  const name = h('input', { id: 'stu-col-name', value: c.name, 'aria-label': t('Name') });
  name.addEventListener('change', () => { const v = name.value.trim(); if (v && v !== c.name) { const old = c.name; st.change('Renamed the collection ' + old + ' to ' + v, () => { c.name = v; for (const pg of S.project.pages) for (const e of walk(pg.root)) if ((e.props.collection || '').toLowerCase() === old.toLowerCase()) e.props.collection = v; }); } });
  const del = ibtn('trash', 'Delete', async () => { if (await confirmBox('Delete this collection?', `"${c.name}" and its ${c.rows.length} rows leave the project. Cards that repeat for it become single cards.`)) st.change('Deleted the collection ' + c.name, () => cs.splice(openCollection, 1)); });
  host.appendChild(h('div', { class: 'stu-row' }, h('label', { class: 'stu-field grow', for: 'stu-col-name' }, h('span', { label: 'Name' })), del));
  host.appendChild(name);
  // fields
  const fields = h('div', { class: 'stu-chips', role: 'group', 'aria-label': t('Fields') });
  c.fields.forEach((f, i) => fields.appendChild(h('span', { class: 'stu-chip field' }, f,
    h('button', { type: 'button', class: 'x', 'aria-label': 'Remove the field ' + f, onclick: () => st.change('Removed the field ' + f, () => { c.fields.splice(i, 1); for (const r of c.rows) delete r[f]; }) }, '×'))));
  const nf = h('input', { id: 'stu-col-nf', placeholder: t('Add a field'), 'aria-label': t('Add a field'), class: 'mono' });
  nf.addEventListener('keydown', (e) => { if (e.key !== 'Enter') return; e.preventDefault(); const v = nf.value.trim().replace(/[^\p{L}\p{N}_-]/gu, '_'); if (v && !c.fields.includes(v)) st.change('Added the field ' + v, () => c.fields.push(v)); });
  host.append(h('h3', { class: 'stu-cat', label: 'Fields' }), fields, nf);
  // rows
  host.appendChild(h('h3', { class: 'stu-cat', label: 'Rows' }));
  const tbl = h('table', { class: 'stu-rows' });
  tbl.appendChild(h('thead', null, h('tr', null, c.fields.map((f) => h('th', { scope: 'col', text: f })), h('th', null, h('span', { class: 'sr-only', text: 'Row actions' })))));
  const tb = h('tbody');
  c.rows.forEach((r, ri) => {
    tb.appendChild(h('tr', null, c.fields.map((f) => {
      const inp = h('input', { value: r[f] == null ? '' : r[f], 'aria-label': f + ', row ' + (ri + 1) });
      inp.addEventListener('input', () => { S.from = 'data'; try { st.change('Edited ' + c.name, () => { r[f] = inp.value; }, false); } finally { S.from = null; } });
      inp.addEventListener('change', () => { S.from = 'data'; try { st.commit('Edited ' + c.name + ' row ' + (ri + 1)); } finally { S.from = null; } });
      return h('td', null, inp);
    }), h('td', { class: 'acts' }, ibtn('trash', 'Delete row ' + (ri + 1), () => st.change('Deleted row ' + (ri + 1) + ' of ' + c.name, () => c.rows.splice(ri, 1))))));
  });
  tbl.appendChild(tb);
  host.append(h('div', { class: 'stu-rows-wrap' }, tbl),
    h('div', { class: 'stu-row' }, btn('Add a row', () => st.change('Added a row to ' + c.name, () => c.rows.push(Object.fromEntries(c.fields.map((f) => [f, ''])))), 'tonal', 'plus'),
      btn('Paste rows', () => pasteRows(c), 'ghost')),
    h('p', { class: 'stu-hint', text: 'Bind a text to a field as ' + c.name + '.' + (c.fields[0] || 'field') + '; the canvas shows the first row. A card set to repeat for ' + c.name + ' shows every row.' }));
}
function pasteRows(c) {
  dialog('Paste rows', (body, close) => {
    const ta = h('textarea', { id: 'stu-paste-rows', rows: '8', class: 'mono', autofocus: true, placeholder: c.fields.join('\t') + '\n…' });
    const head = h('button', { type: 'button', role: 'switch', class: 'switch small', 'aria-checked': 'true', id: 'stu-paste-head', onclick: () => head.setAttribute('aria-checked', head.getAttribute('aria-checked') === 'true' ? 'false' : 'true') }, h('i'));
    const ok = () => {
      const lines = ta.value.replace(/\r/g, '').split('\n').filter((l) => l.trim());
      if (!lines.length) { close(); return; }
      const split = (l) => (l.includes('\t') ? l.split('\t') : l.split(',')).map((x) => x.trim().replace(/^"(.*)"$/, '$1'));
      let fields = c.fields.slice(); let start = 0;
      if (head.getAttribute('aria-checked') === 'true') { fields = split(lines[0]).map((f) => f.replace(/[^\p{L}\p{N}_-]/gu, '_') || 'field'); start = 1; }
      st.change('Pasted ' + (lines.length - start) + ' rows into ' + c.name, () => {
        for (const f of fields) if (!c.fields.includes(f)) c.fields.push(f);
        for (const l of lines.slice(start)) { const v = split(l), r = {}; fields.forEach((f, i) => { r[f] = v[i] || ''; }); c.rows.push(r); }
      });
      close();
    };
    body.append(h('p', { text: 'Paste rows from a spreadsheet (tab-separated) or comma-separated text.' }), ta,
      h('div', { class: 'stu-row' }, head, h('label', { for: 'stu-paste-head', text: 'The first line names the fields' })),
      h('div', { class: 'stu-row end' }, btn('Cancel', close, 'ghost'), btn('Paste rows', ok, 'filled')));
  });
}
