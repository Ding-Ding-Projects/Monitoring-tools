// The web studio's project, the same as the app's (src/MonitoringTools/Core/WebStudio/SiteModel.cs and SiteStore.cs):
// pages of nested elements, theme tokens and collections, read and written as the very site.project.json the app opens.
import { kind } from './catalog.js';

export const SCHEMA = 1;
export const BP = { desktop: 'desktop', tablet: 'tablet', phone: 'phone' };
export const BP_WIDTH = { desktop: 1280, tablet: 768, phone: 390 };
export const bpMedia = (bp) => (bp === BP.phone ? '(max-width: 560px)' : '(max-width: 900px)');

const hex = () => {
  const a = new Uint8Array(4);
  globalThis.crypto.getRandomValues(a);
  return [...a].map((b) => b.toString(16).padStart(2, '0')).join('');
};
export const newId = () => 'e' + hex();

export function newElement(type) {
  const k = kind(type);
  return { id: newId(), type, name: k ? k.label : type, hidden: false, locked: false, props: { ...(k ? k.defaultProps : {}) }, style: { ...(k ? k.defaultStyle : {}) }, overrides: {}, children: [] };
}

function normalizeElement(e) {
  e.props = e.props && typeof e.props === 'object' ? e.props : {};
  e.style = e.style && typeof e.style === 'object' ? e.style : {};
  e.overrides = e.overrides && typeof e.overrides === 'object' ? e.overrides : {};
  e.children = Array.isArray(e.children) ? e.children : [];
  e.hidden = !!e.hidden; e.locked = !!e.locked;
  if (!e.id) e.id = newId();
  if (!e.name) e.name = (kind(e.type) || {}).label || e.type;
  for (const c of e.children) normalizeElement(c);
  return e;
}

export const blankPage = (name, route) => ({ name, route, root: newElement('page') });

/** A project from its JSON, filled in as the app fills it in (SiteProject.FromJson). */
export function fromJson(text) {
  const p = typeof text === 'string' ? JSON.parse(text) : text;
  const out = {
    schema: p.schema || SCHEMA, name: p.name || 'my-site', title: p.title || 'My site', version: p.version || 1, port: p.port || 8080,
    tokens: p.tokens && typeof p.tokens === 'object' ? p.tokens : {},
    pages: Array.isArray(p.pages) ? p.pages : [], collections: Array.isArray(p.collections) ? p.collections : [],
    deployments: Array.isArray(p.deployments) ? p.deployments : [],
  };
  // Settings only the app uses (the appliance image, AWS) ride along untouched.
  for (const k of Object.keys(p)) if (!(k in out)) out[k] = p[k];
  for (const page of out.pages) { page.name = page.name || 'Home'; page.route = page.route || '/'; page.root = normalizeElement(page.root || newElement('page')); }
  for (const c of out.collections) { c.name = c.name || 'Items'; c.fields = Array.isArray(c.fields) ? c.fields : []; c.rows = Array.isArray(c.rows) ? c.rows : []; }
  if (out.pages.length === 0) out.pages.push(blankPage('Home', '/'));
  return out;
}

/** The project as the app writes it: camelCase, indented, nothing null. */
export function toJson(p) {
  const el = (e) => ({ id: e.id, type: e.type, name: e.name, hidden: !!e.hidden, locked: !!e.locked, props: e.props, style: e.style, overrides: e.overrides, children: e.children.map(el) });
  const o = { schema: p.schema || SCHEMA, name: p.name, title: p.title, version: p.version, port: p.port, tokens: p.tokens,
    pages: p.pages.map((g) => ({ name: g.name, route: g.route, root: el(g.root) })), collections: p.collections, deployments: p.deployments };
  for (const k of Object.keys(p)) if (!(k in o)) o[k] = p[k];
  return JSON.stringify(o, (k, v) => (v === null ? undefined : v), 2);
}

export const clone = (p) => fromJson(toJson(p));

export function* walk(e) { yield e; for (const c of e.children) yield* walk(c); }
export function find(p, id) {
  for (const page of p.pages) for (const e of walk(page.root)) if (e.id === id) return { element: e, page };
  return { element: null, page: null };
}
export function parentOf(root, id) { for (const e of walk(root)) if (e.children.some((c) => c.id === id)) return e; return null; }
export function copyWithNewIds(e) {
  return { ...e, id: newId(), locked: false, props: { ...e.props }, style: { ...e.style }, overrides: Object.fromEntries(Object.entries(e.overrides).map(([k, v]) => [k, { ...v }])), children: e.children.map(copyWithNewIds) };
}
export const prop = (e, key, fallback = '') => (e.props && e.props[key] != null ? e.props[key] : fallback);
export function styleAt(e, key, bp) {
  if (bp && bp !== BP.desktop && e.overrides[bp] && key in e.overrides[bp]) return e.overrides[bp][key];
  return key in e.style ? e.style[key] : null;
}
export const isOverridden = (e, key, bp) => bp !== BP.desktop && !!(e.overrides[bp] && key in e.overrides[bp]);
export function setStyle(e, key, value, bp) {
  let target = e.style;
  if (bp && bp !== BP.desktop) target = e.overrides[bp] || (e.overrides[bp] = {});
  if (!value || !String(value).trim()) delete target[key]; else target[key] = String(value).trim();
  if (bp && bp !== BP.desktop && Object.keys(target).length === 0) delete e.overrides[bp];
}
export const token = (p, name, fallback) => (p.tokens[name] && String(p.tokens[name]).trim() ? p.tokens[name] : fallback);

/** The file the generator writes for a page: index.html for "/", otherwise route/index.html. */
export function pageFile(page) {
  const r = String(page.route || '/').trim().replace(/^\/+|\/+$/g, '');
  if (!r) return 'index.html';
  return r.replace(/[^\p{L}\p{N}\-_/]/gu, '-') + '/index.html';
}

export function slug(s) {
  let t = String(s || 'site').toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-+|-+$/g, '');
  if (!t) return 'site';
  return t.length > 40 ? t.slice(0, 40).replace(/^-+|-+$/g, '') : t;
}

/** A blank project with one page and the default theme (SiteStore.Blank). */
export function blank(name) {
  return fromJson({ name: slug(name), title: name, tokens: { brand: '#C2410C', ink: '#2B211A', paper: '#FBF8F3', line: '#E3D8CB' }, pages: [blankPage('Home', '/')] });
}

/** The café sample (SiteStore.Sample): every kind of setting at work, not real business data. */
export function sample(name) {
  const p = blank(name);
  p.title = 'Harbour Café';
  const home = p.pages[0].root;
  const E = (t, f) => { const e = newElement(t); if (f) f(e); return e; };
  const nav = E('navbar', (e) => { e.props.brand = 'Harbour Café'; e.props.items = 'Menu|/menu\nAbout|/about\nVisit|#visit'; });
  home.children.push(nav);
  const hero = E('section', (e) => { e.name = 'Hero'; });
  const cols = E('columns', (e) => { e.style['align-items'] = 'center'; });
  const stack = E('stack');
  const h = E('heading', (e) => { e.props.level = '1'; e.props.text = 'Fresh bread, slow coffee, right on the water.'; e.style['font-size'] = '40px'; e.style['line-height'] = '1.15'; e.overrides.phone = { 'font-size': '30px' }; });
  const t = E('text', (e) => { e.props.text = 'Open every day from 7. Breakfast until noon, pastries until they run out.'; });
  const btns = E('stack', (e) => { e.name = 'Buttons'; e.props.direction = 'row'; e.props.wrap = 'true'; });
  const b1 = E('button', (e) => { e.name = 'Book a table'; e.props.text = 'Book a table'; e.props.href = '/reservations'; e.style['hover:background'] = '#9A3412'; e.overrides.phone = { width: '100%' }; });
  const b2 = E('button', (e) => { e.name = 'See the menu'; e.props.text = 'See the menu'; e.props.href = '/menu'; e.style.background = 'transparent'; e.style.color = 'var(--ink)'; e.style.border = '1px solid #C9B8A6'; });
  btns.children.push(b1, b2);
  stack.children.push(h, t, btns);
  const img = E('image', (e) => { e.props.alt = 'The café terrace by the water'; e.style['min-height'] = '260px'; });
  cols.children.push(stack, img);
  hero.children.push(cols); home.children.push(hero);
  const week = E('section', (e) => { e.name = 'This week'; e.props.anchor = 'menu'; });
  const wh = E('heading', (e) => { e.props.text = 'This week'; });
  const grid = E('grid');
  grid.children.push(E('card', (e) => { e.props.collection = 'Menu items'; }));
  week.children.push(wh, grid); home.children.push(week);
  home.children.push(E('footer', (e) => { e.props.text = '© Harbour Café'; e.props.items = 'Menu|/menu\nAbout|/about'; }));
  p.collections.push({ name: 'Menu items', fields: ['name', 'price'], rows: [{ name: 'Cardamom bun', price: '4.50' }, { name: 'Harbour breakfast', price: '14.00' }, { name: 'Iced oat latte', price: '5.25' }] });
  const menu = blankPage('Menu', '/menu');
  menu.root.children.push(copyWithNewIds(nav));
  const ms = E('section');
  ms.children.push(E('heading', (e) => { e.props.level = '1'; e.props.text = 'Menu'; }), copyWithNewIds(grid));
  menu.root.children.push(ms);
  p.pages.push(menu);
  return p;
}

/** Undo and redo as whole-project snapshots with a label for each change (SiteHistory). */
export class History {
  constructor() { this.past = []; this.future = []; this.last = ''; }
  push(p, label) {
    const json = toJson(p);
    if (this.past.length && this.past[this.past.length - 1].json === json) return;
    this.past.push({ json, label }); if (this.past.length > 200) this.past.shift();
    this.future = []; this.last = label;
  }
  get canUndo() { return this.past.length > 1; }
  get canRedo() { return this.future.length > 0; }
  undo() { if (!this.canUndo) return null; const top = this.past.pop(); this.future.push(top); this.last = 'Undid ' + top.label; return fromJson(this.past[this.past.length - 1].json); }
  redo() { if (!this.canRedo) return null; const top = this.future.pop(); this.past.push(top); this.last = 'Redid ' + top.label; return fromJson(top.json); }
}
