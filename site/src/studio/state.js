// The studio's state and every change to the project: insert, move, remove, duplicate, wrap, copy and paste, each one
// a labelled step in the undo history. Projects are kept in this browser's storage, which may be refused.
import { kind, isContainer } from './catalog.js';
import { History, blank, copyWithNewIds, find, fromJson, newElement, parentOf, sample, toJson, walk } from './model.js';

export const S = {
  project: null, projectId: null, pageIndex: 0, selected: null, bp: 'desktop', zoom: 'fit', drag: null, clipboard: null,
  history: new History(), saved: 'idle', leftTab: 'elements', inspTab: 'content', pane: 'canvas',
};

const listeners = {};
export const on = (ev, fn) => (listeners[ev] = listeners[ev] || []).push(fn);
export const emit = (ev, data) => (listeners[ev] || []).forEach((fn) => fn(data));

export const page = () => S.project.pages[Math.min(S.pageIndex, S.project.pages.length - 1)];
export const selected = () => (S.selected ? find(S.project, S.selected).element : null);
export const nameOf = (e) => (e ? e.name || (kind(e.type) || {}).label || e.type : 'Page');

/** Runs a change. commit=false is for typing: the canvas follows at once and the history step lands on commit(). */
export function change(label, fn, commitNow = true) {
  fn(S.project);
  if (commitNow) S.history.push(S.project, label);
  emit('change', { label, commit: commitNow });
}
export function commit(label) { S.history.push(S.project, label); emit('change', { label, commit: true, quiet: true }); }

export function select(id, from) {
  if (id && !find(S.project, id).element) id = null;
  if (id) { const pg = find(S.project, id).page; const i = S.project.pages.indexOf(pg); if (i >= 0 && i !== S.pageIndex) { S.pageIndex = i; emit('page'); } }
  S.selected = id; emit('select', { from });
}
export function setPage(i) { S.pageIndex = Math.max(0, Math.min(i, S.project.pages.length - 1)); S.selected = null; emit('page'); emit('select', {}); }
export function setBp(bp) { S.bp = bp; emit('bp'); }

export function load(p, id, label = 'Opened the project') {
  S.project = p; S.projectId = id; S.pageIndex = 0; S.selected = null;
  S.history = new History(); S.history.push(p, label);
  emit('reset');
}
export function undo() { const p = S.history.undo(); if (p) restore(p); return !!p; }
export function redo() { const p = S.history.redo(); if (p) restore(p); return !!p; }
function restore(p) {
  S.project = p;
  if (S.pageIndex >= p.pages.length) S.pageIndex = p.pages.length - 1;
  if (S.selected && !find(p, S.selected).element) S.selected = null;
  emit('reset'); save();
}

// ---------------------------------------------------------------- tree edits

/** Where a drop lands: refId is an element id or 'root' (the page); where is before, after or inside. */
export function resolveTarget(refId, where) {
  const root = page().root;
  if (refId === 'root' || !refId) return { parent: root, index: root.children.length };
  const ref = find(S.project, refId).element;
  if (!ref) return { parent: root, index: root.children.length };
  if (where === 'inside' && isContainer(ref.type)) return { parent: ref, index: ref.children.length };
  const parent = parentOf(root, refId) || root;
  const i = parent.children.indexOf(ref);
  return { parent, index: where === 'before' ? i : i + 1 };
}
/** Where the keyboard adds a new element: inside the selection if it holds others, otherwise just after it. */
export function insertionPoint() {
  const e = selected();
  if (!e) return resolveTarget('root');
  return resolveTarget(e.id, isContainer(e.type) ? 'inside' : 'after');
}
const contains = (outer, id) => [...walk(outer)].some((x) => x.id === id);

export function insert(el, at, label) {
  change(label || 'Added ' + nameOf(el), () => { at.parent.children.splice(at.index, 0, el); });
  select(el.id);
  return el;
}
export const add = (type, at = insertionPoint()) => insert(newElement(type), at);

export function move(id, at, label) {
  const e = find(S.project, id).element; if (!e || e.locked) return false;
  if (contains(e, at.parent.id)) return false;
  const root = find(S.project, id).page.root;
  const from = parentOf(root, id); if (!from) return false;
  const i = from.children.indexOf(e);
  let index = at.index;
  if (from === at.parent && i < index) index--;
  if (from === at.parent && i === index) return false;
  change(label || 'Moved ' + nameOf(e), () => { from.children.splice(i, 1); at.parent.children.splice(index, 0, e); });
  select(id);
  return true;
}
export function remove(id) {
  const r = find(S.project, id); if (!r.element || r.element.locked) return false;
  const parent = parentOf(r.page.root, id);
  const i = parent.children.indexOf(r.element);
  change('Deleted ' + nameOf(r.element), () => parent.children.splice(i, 1));
  const next = parent.children[i] || parent.children[i - 1];
  select(next ? next.id : parent.type === 'page' ? null : parent.id);
  return true;
}
export function duplicate(id) {
  const r = find(S.project, id); if (!r.element) return;
  const parent = parentOf(r.page.root, id);
  insert(copyWithNewIds(r.element), { parent, index: parent.children.indexOf(r.element) + 1 }, 'Duplicated ' + nameOf(r.element));
}
export function wrap(id, type = 'container') {
  const r = find(S.project, id); if (!r.element || r.element.locked) return;
  const parent = parentOf(r.page.root, id), i = parent.children.indexOf(r.element);
  const box = newElement(type);
  change('Wrapped ' + nameOf(r.element) + ' in a ' + kind(type).label.toLowerCase(), () => { parent.children.splice(i, 1, box); box.children.push(r.element); });
  select(box.id);
}
/** One step up or down among its siblings; at either end it leaves its parent. */
export function nudge(id, dir) {
  const r = find(S.project, id); if (!r.element) return;
  const parent = parentOf(r.page.root, id), i = parent.children.indexOf(r.element);
  const j = i + dir;
  if (j >= 0 && j < parent.children.length) return move(id, { parent, index: dir > 0 ? j + 1 : j }, dir > 0 ? 'Moved ' + nameOf(r.element) + ' down' : 'Moved ' + nameOf(r.element) + ' up');
  if (parent.type === 'page') return;
  const gp = parentOf(r.page.root, parent.id), k = gp.children.indexOf(parent);
  move(id, { parent: gp, index: dir > 0 ? k + 1 : k });
}
export function indent(id) {
  const r = find(S.project, id); if (!r.element) return;
  const parent = parentOf(r.page.root, id), i = parent.children.indexOf(r.element);
  const prev = parent.children[i - 1];
  if (prev && isContainer(prev.type)) move(id, { parent: prev, index: prev.children.length }, 'Moved ' + nameOf(r.element) + ' into ' + nameOf(prev));
}
export function outdent(id) {
  const r = find(S.project, id); if (!r.element) return;
  const parent = parentOf(r.page.root, id); if (!parent || parent.type === 'page') return;
  const gp = parentOf(r.page.root, parent.id);
  move(id, { parent: gp, index: gp.children.indexOf(parent) + 1 }, 'Moved ' + nameOf(r.element) + ' out of ' + nameOf(parent));
}
export function copy(id) { const e = find(S.project, id).element; if (e) S.clipboard = JSON.parse(JSON.stringify(e)); return !!e; }
export function paste() { if (!S.clipboard) return false; insert(copyWithNewIds(S.clipboard), insertionPoint(), 'Pasted ' + nameOf(S.clipboard)); return true; }

// ---------------------------------------------------------------- storage

const INDEX = 'mt-studio-projects', KEY = (id) => 'mt-studio-project:' + id, LAST = 'mt-studio-last';
const read = (k, f) => { try { const v = localStorage.getItem(k); return v ? JSON.parse(v) : f; } catch (e) { return f; } };
const write = (k, v) => { try { localStorage.setItem(k, typeof v === 'string' ? v : JSON.stringify(v)); return true; } catch (e) { return false; } };
const drop = (k) => { try { localStorage.removeItem(k); } catch (e) { /* storage refused */ } };

export const projects = () => read(INDEX, []).sort((a, b) => (a.at < b.at ? 1 : -1));
export function openStored(id) {
  try { const text = localStorage.getItem(KEY(id)); if (text) { load(fromJson(text), id); write(LAST, id); return true; } } catch (e) { /* unreadable */ }
  return false;
}
export function newProject(kindName = 'sample', p = null) {
  const id = Date.now().toString(36) + Math.random().toString(36).slice(2, 6);
  load(p || (kindName === 'sample' ? sample('harbour-cafe') : blank('My site')), id, 'Started the project');
  save(true);
  return id;
}
let timer = 0;
export function save(now = false) {
  clearTimeout(timer);
  S.saved = 'saving'; emit('saved');
  const run = () => {
    const ok = write(KEY(S.projectId), toJson(S.project));
    if (ok) {
      const list = read(INDEX, []).filter((x) => x.id !== S.projectId);
      list.push({ id: S.projectId, title: S.project.title, pages: S.project.pages.length, at: new Date().toISOString() });
      write(INDEX, list); write(LAST, S.projectId);
    }
    S.saved = ok ? 'saved' : 'blocked'; emit('saved');
  };
  if (now) run(); else timer = setTimeout(run, 400);
}
export function forget(id) {
  drop(KEY(id)); write(INDEX, read(INDEX, []).filter((x) => x.id !== id));
  if (read(LAST, null) === id) drop(LAST);
}
export function copyStored(id) {
  try { const text = localStorage.getItem(KEY(id)); if (!text) return; const p = fromJson(text); p.title += ' (copy)'; newProject(null, p); } catch (e) { /* unreadable */ }
}
export function start() {
  const last = read(LAST, null);
  if (last && openStored(last)) return;
  const list = projects();
  if (list.length && openStored(list[0].id)) return;
  newProject('sample');
}
export { toJson, fromJson };
