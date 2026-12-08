// The inspector: every setting of the selected element in nine sections, or the page and the site when nothing is
// selected. Layout and Style edit the width shown on the canvas; on a tablet or a phone they write overrides, each with
// its own Reset.
import { ACCESSIBILITY, ACTIONS, ADVANCED, DATA, LAYOUT, STATES, STYLE, kind } from './catalog.js';
import { BP, parentOf, setStyle, slug, walk } from './model.js';
import { resolve } from './generator.js';
import { L, t } from './i18n.js';
import { h, icon, ibtn, btn, say } from './ui.js';
import * as st from './state.js';

const { S } = st;
const SECTIONS = [['content', 'Content'], ['layout', 'Layout'], ['style', 'Style'], ['states', 'States'], ['responsive', 'Responsive'], ['data', 'Data'], ['actions', 'Actions'], ['access', 'Access'], ['advanced', 'Advanced']];
const BP_LABEL = { desktop: 'Desktop', tablet: 'Tablet', phone: 'Phone' };

/** Runs an inspector change without redrawing the inspector under the person's cursor. */
function quiet(label, fn, commitNow) { S.from = 'inspector'; try { st.change(label, fn, commitNow); } finally { S.from = null; } }
function quietCommit(label) { S.from = 'inspector'; try { st.commit(label); } finally { S.from = null; } }

/**
 * One setting: label, control, help, and Reset when it is set. get() is the stored value, set(v) stores it, base is the
 * value inherited from the desktop when editing a narrower width.
 */
function field(def, { get, set, base = '', label = def.label, what = 'element', idSuffix = '', required = false }) {
  const id = 'stu-f-' + String(def.key).replace(/[^a-z0-9-]/gi, '-') + idSuffix, helpId = def.help ? id + '-h' : null;
  const wrap = h('div', { class: 'stu-f' });
  const lab = h('label', { for: id, class: 'stu-f-label' }, h('span', { label }));
  const reset = h('button', { type: 'button', class: 'stu-reset', 'aria-label': t('Reset') + ' ' + t(label), title: t('Reset') }, h('span', { label: 'Reset' }));
  const value = () => (get() == null ? '' : String(get()));
  const sync = () => { reset.hidden = required || get() == null || get() === ''; wrap.classList.toggle('set', !required && !reset.hidden); };
  const change = (v, commitNow) => quiet((commitNow ? 'Set ' : 'Typed ') + label.toLowerCase() + ' of ' + what, () => set(v), commitNow);
  let ctl;
  const typed = (el) => {
    el.addEventListener('input', () => { change(el.value, false); sync(); });
    el.addEventListener('change', () => { quietCommit('Set ' + label.toLowerCase() + ' of ' + what); sync(); });
  };
  const k = def.kind;
  if (k === 'switch') {
    ctl = h('button', { type: 'button', role: 'switch', class: 'switch small', id, 'aria-checked': value() === 'true' ? 'true' : 'false' }, h('i'));
    ctl.addEventListener('click', () => { const on = ctl.getAttribute('aria-checked') !== 'true'; ctl.setAttribute('aria-checked', on ? 'true' : 'false'); change(on ? 'true' : '', true); sync(); });
    wrap.classList.add('switchrow');
  } else if (k === 'choice') {
    ctl = h('select', { id }, (def.choices || []).map((c) => h('option', { value: c, text: c === '' ? (base ? '(' + base + ')' : '—') : c })));
    ctl.value = value();
    ctl.addEventListener('change', () => { change(ctl.value, true); sync(); });
  } else if (k === 'multiline') {
    ctl = h('textarea', { id, rows: def.key === 'html' || def.key === 'css' || def.key === 'attrs' ? '5' : '4', spellcheck: def.key === 'html' || def.key === 'css' || def.key === 'attrs' ? 'false' : 'true', class: /html|css|attrs|items|rows|data/.test(def.key) ? 'mono' : '' });
    ctl.value = value(); typed(ctl);
  } else if (k === 'number' && def.key === 'opacity') {
    ctl = h('input', { id, type: 'number', min: '0', max: '1', step: '0.05', value: value(), placeholder: base }); typed(ctl);
  } else if (k === 'number') {
    ctl = h('input', { id, type: 'number', min: '1', max: '12', step: '1', value: value(), placeholder: base }); typed(ctl);
  } else {
    ctl = h('input', { id, type: 'text', value: value(), placeholder: base, spellcheck: k === 'text' && !/id|class|font|border|shadow|transition|transform|outline/.test(def.key) ? 'true' : 'false', class: k === 'length' || k === 'color' ? 'mono' : '' });
    typed(ctl);
    if (k === 'length') ctl.addEventListener('keydown', (e) => {
      if (e.key !== 'ArrowUp' && e.key !== 'ArrowDown') return;
      const m = /^(-?\d*\.?\d+)([a-z%]*)$/i.exec((ctl.value || base).trim()); if (!m) return;
      e.preventDefault(); const step = (e.shiftKey ? 10 : 1) * (e.key === 'ArrowUp' ? 1 : -1);
      ctl.value = String(Math.round((parseFloat(m[1]) + step) * 100) / 100) + (m[2] || 'px'); change(ctl.value, false); sync();
    });
    ctl.addEventListener('keyup', (e) => { if (e.key === 'ArrowUp' || e.key === 'ArrowDown') quietCommit('Set ' + label.toLowerCase() + ' of ' + what); });
  }
  if (helpId) ctl.setAttribute('aria-describedby', helpId);
  reset.addEventListener('click', () => {
    change('', true);
    if (ctl.tagName === 'BUTTON') ctl.setAttribute('aria-checked', 'false'); else ctl.value = '';
    sync(); ctl.focus(); say(t(label) + ' reset.');
  });
  wrap.append(h('div', { class: 'stu-f-head' }, lab, reset));
  if (k === 'color') {
    const hex = /^#[0-9a-f]{6}$/i;
    const sw = h('input', { type: 'color', class: 'stu-swatch', 'aria-label': t(label) + ' · picker', value: hex.test(value() || base) ? (value() || base) : '#ffffff' });
    const mark = () => sw.classList.toggle('empty', !hex.test(ctl.value || base));
    sw.addEventListener('input', () => { ctl.value = sw.value.toUpperCase(); change(ctl.value, false); sync(); mark(); });
    sw.addEventListener('change', () => quietCommit('Set ' + label.toLowerCase() + ' of ' + what));
    ctl.addEventListener('input', () => { if (hex.test(ctl.value)) sw.value = ctl.value; mark(); });
    reset.addEventListener('click', mark);
    mark();
    const chips = h('div', { class: 'stu-tokens', role: 'group', 'aria-label': t(label) + ' · theme' }, ['brand', 'ink', 'paper', 'line'].map((tk) =>
      h('button', { type: 'button', class: 'stu-token', title: 'var(--' + tk + ')', style: '--c:var(--tk-' + tk + ')', onclick: () => { ctl.value = 'var(--' + tk + ')'; change(ctl.value, true); sync(); } }, tk)));
    wrap.append(h('div', { class: 'stu-color' }, sw, ctl), chips);
  } else wrap.append(ctl);
  if (helpId) wrap.append(h('p', { class: 'stu-f-help', id: helpId, text: def.help }));
  sync();
  return wrap;
}

const propField = (e, def, extra = {}) => field(def, {
  get: () => (e.props[def.key] == null ? null : e.props[def.key]), what: e.name,
  set: (v) => { if (v === '' || v == null) delete e.props[def.key]; else e.props[def.key] = v; }, ...extra,
});
const styleField = (e, def, bp = S.bp) => field(def, {
  what: e.name, base: bp !== BP.desktop && e.style[def.key] != null ? String(e.style[def.key]) : '',
  label: def.label + (bp === BP.desktop ? '' : bp === BP.phone ? ' on phones' : ' on tablets'), idSuffix: '-' + bp,
  get: () => (bp === BP.desktop ? e.style[def.key] : (e.overrides[bp] || {})[def.key]) ?? null,
  set: (v) => setStyle(e, def.key, v, bp),
});
const stateField = (e, def) => field(def, { what: e.name, get: () => e.style[def.key] ?? null, set: (v) => setStyle(e, def.key, v, BP.desktop) });

function widthBar() {
  const seg = h('div', { class: 'seg small', role: 'radiogroup', 'aria-label': t('Breakpoint') },
    ['desktop', 'tablet', 'phone'].map((bp) => h('button', { type: 'button', role: 'radio', 'aria-checked': S.bp === bp ? 'true' : 'false', onclick: () => st.setBp(bp) }, h('span', { label: BP_LABEL[bp] }))));
  const note = S.bp === BP.desktop ? 'Editing every width. Narrower widths inherit these values unless they override them.'
    : S.bp === BP.tablet ? 'Editing tablets and phones (900 pixels wide and narrower). Values you set here override the desktop.' : 'Editing phones (560 pixels wide and narrower). Values you set here override the desktop and tablets.';
  return h('div', { class: 'stu-width' }, seg, h('p', { class: 'stu-f-help', text: note }));
}

function bindings() {
  const out = Object.keys(S.project.tokens).map((k) => 'settings.' + k);
  for (const c of S.project.collections) for (const f of c.fields) out.push(c.name + '.' + f);
  return out;
}

/** Problems a screen reader user or a keyboard user would meet with this element. */
export function checks(e, pg) {
  const out = [], p = (k) => String(e.props[k] || '').trim();
  const named = p('aria-label').length > 0;
  if (e.type === 'image' && !p('alt') && !named && p('role') !== 'presentation') out.push('The picture has no alternative text. Describe it, or set Role to presentation if it is only decoration.');
  if (['button', 'link', 'submit'].includes(e.type) && !p('text') && !p('bind-text') && !named) out.push('The ' + e.type + ' has no text, so a screen reader cannot name it.');
  if (['input', 'select', 'checkbox', 'switch'].includes(e.type) && !p('label') && !named) out.push('The field has no label.');
  if (['input', 'select', 'checkbox', 'switch'].includes(e.type) && !p('name')) out.push('The field has no name, so its value is not sent with the form.');
  if (e.type === 'video' && p('controls') !== 'true') out.push('The video has no controls, so it cannot be paused.');
  if (e.type === 'heading') {
    let prev = 0; for (const x of walk(pg.root)) { if (x === e) break; if (x.type === 'heading' && !x.hidden) prev = Number(x.props.level || 2); }
    const lv = Number(p('level') || 2);
    if (prev && lv > prev + 1) out.push('This heading jumps from level ' + prev + ' to ' + lv + '. Screen reader users move by heading level.');
    if (!prev && lv > 2 && lv !== 1) out.push('The first heading on the page is level ' + lv + '. Start with level 1 or 2.');
  }
  const hex = (v) => (/^#[0-9a-f]{6}$/i.test(String(v || '').trim()) ? String(v).trim() : v === 'var(--brand)' ? S.project.tokens.brand : v === 'var(--ink)' ? S.project.tokens.ink : v === 'var(--paper)' ? S.project.tokens.paper : null);
  const fg = hex(e.style.color), bg = hex(e.style.background);
  if (fg && bg && /^#[0-9a-f]{6}$/i.test(fg) && /^#[0-9a-f]{6}$/i.test(bg)) {
    const lum = (c) => [1, 3, 5].map((i) => parseInt(c.substr(i, 2), 16) / 255).map((v) => (v <= 0.03928 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4)).reduce((a, v, i) => a + v * [0.2126, 0.7152, 0.0722][i], 0);
    const a = lum(fg), b = lum(bg), ratio = (Math.max(a, b) + 0.05) / (Math.min(a, b) + 0.05);
    if (ratio < 4.5) out.push('Text and fill contrast is ' + ratio.toFixed(2) + ':1; body text needs at least 4.5:1.');
  }
  if (p('tabindex') === '-1' && ['button', 'link'].includes(e.type)) out.push('Tab order -1 takes this out of keyboard reach.');
  return out;
}

export function createInspector(host) {
  function header(e) {
    const k = kind(e.type) || { label: e.type, icon: '' };
    const name = h('input', { class: 'stu-name', value: e.name, 'aria-label': t('Name') + ' · ' + t(k.label), id: 'stu-insp-name' });
    name.addEventListener('change', () => { const v = name.value.trim(); if (v && v !== e.name) st.change('Renamed ' + e.name + ' to ' + v, () => { e.name = v; }); });
    name.addEventListener('keydown', (ev) => { if (ev.key === 'Enter') name.blur(); });
    const idBtn = h('button', { type: 'button', class: 'stu-id mono', title: 'Copy the element id', onclick: () => { (navigator.clipboard ? navigator.clipboard.writeText(e.id) : Promise.reject()).then(() => say('Element id copied.', true), () => say(e.id)); } }, e.id);
    const acts = h('div', { class: 'stu-insp-acts' },
      ibtn(e.hidden ? 'eyeOff' : 'eye', e.hidden ? 'Show' : 'Hide', () => st.change((e.hidden ? 'Showed ' : 'Hid ') + e.name, () => { e.hidden = !e.hidden; }), null, { 'aria-pressed': e.hidden ? 'true' : 'false' }),
      ibtn(e.locked ? 'lock' : 'unlock', e.locked ? 'Unlock' : 'Lock', () => st.change((e.locked ? 'Unlocked ' : 'Locked ') + e.name, () => { e.locked = !e.locked; }), null, { 'aria-pressed': e.locked ? 'true' : 'false' }),
      ibtn('copy', 'Duplicate', () => st.duplicate(e.id), 'Ctrl+D'),
      ibtn('trash', 'Delete', () => st.remove(e.id), 'Del', { disabled: e.locked }));
    const pth = [];
    for (let p = parentOf(st.page().root, e.id); p && p.type !== 'page'; p = parentOf(st.page().root, p.id)) pth.unshift(p);
    const crumbs = h('nav', { class: 'stu-crumbs', 'aria-label': 'Where this element sits' },
      h('button', { type: 'button', onclick: () => st.select(null) }, st.page().name), pth.map((p) => [h('span', { 'aria-hidden': 'true', text: '›' }), h('button', { type: 'button', onclick: () => st.select(p.id) }, p.name)]));
    return h('div', { class: 'stu-insp-head' }, h('div', { class: 'stu-insp-title' }, h('span', { class: 'stu-insp-icon' }, icon(k.icon, 20)), name), h('div', { class: 'stu-insp-meta' }, h('span', { label: k.label }), idBtn, acts), crumbs);
  }

  function tabs(list, current, onPick) {
    const bar = h('div', { class: 'stu-itabs', role: 'tablist', 'aria-label': t('Inspector') });
    list.forEach(([key, label]) => {
      const sel = key === current;
      const b = h('button', { type: 'button', role: 'tab', id: 'stu-itab-' + key, 'aria-selected': sel ? 'true' : 'false', 'aria-controls': 'stu-ipanel', tabindex: sel ? '0' : '-1', onclick: () => onPick(key) }, h('span', { label }));
      bar.appendChild(b);
    });
    bar.addEventListener('keydown', (e) => {
      const all = [...bar.children], i = all.indexOf(document.activeElement); if (i < 0) return;
      let j = -1;
      if (e.key === 'ArrowRight' || e.key === 'ArrowDown') j = (i + 1) % all.length; else if (e.key === 'ArrowLeft' || e.key === 'ArrowUp') j = (i - 1 + all.length) % all.length;
      else if (e.key === 'Home') j = 0; else if (e.key === 'End') j = all.length - 1;
      if (j >= 0) { e.preventDefault(); all[j].click(); host.querySelector('#' + all[j].id).focus(); }
    });
    return bar;
  }

  function section(e, key) {
    const k = kind(e.type) || { content: [] }, out = [];
    if (e.locked) out.push(h('p', { class: 'stu-note warn' }, icon('lock', 16), 'Locked: it cannot be moved, deleted or dragged until you unlock it. Its settings stay editable.'));
    if (key === 'content') {
      if (!k.content.length) out.push(h('p', { class: 'stu-f-help', text: 'This element has no content of its own. Put elements inside it, and use Layout and Style to arrange them.' }));
      for (const def of k.content) {
        if (def.key === 'collection') {
          const d = { ...def, kind: 'choice', choices: ['', ...S.project.collections.map((c) => c.name)] };
          out.push(propField(e, d));
        } else out.push(propField(e, def));
      }
      if (e.props.collection) out.push(h('p', { class: 'stu-f-help', text: 'Shows one card per row of ' + e.props.collection + ', with each field as a line. Elements put inside this card are kept but not shown while it repeats.' }));
      if (prop(e, 'bind-text')) out.push(h('p', { class: 'stu-note', text: 'The text comes from ' + e.props['bind-text'] + ' (Data section), so the text typed here is only a fallback.' }));
    } else if (key === 'layout' || key === 'style') {
      out.push(widthBar());
      for (const def of key === 'layout' ? LAYOUT : STYLE) out.push(styleField(e, def));
    } else if (key === 'states') {
      out.push(h('p', { class: 'stu-f-help', text: 'Hover and focus apply at every width. Visitors who ask for reduced motion get no transition.' }));
      for (const def of STATES) out.push(stateField(e, def));
    } else if (key === 'responsive') {
      for (const bp of [BP.tablet, BP.phone]) {
        const ov = e.overrides[bp] || {};
        const hide = h('button', { type: 'button', role: 'switch', class: 'switch small', id: 'stu-hide-' + bp, 'aria-checked': ov.display === 'none' ? 'true' : 'false',
          onclick: () => { const on = ov.display !== 'none'; st.change((on ? 'Hid ' : 'Showed ') + e.name + (bp === BP.phone ? ' on phones' : ' on tablets'), () => setStyle(e, 'display', on ? 'none' : '', bp)); } }, h('i'));
        const rows = Object.entries(ov).map(([key2, v]) => h('li', null, h('span', { class: 'mono', text: key2 }), h('span', { class: 'mono v', text: v }),
          h('button', { type: 'button', class: 'stu-reset', onclick: () => st.change('Reset ' + key2 + (bp === BP.phone ? ' on phones' : ' on tablets') + ' of ' + e.name, () => setStyle(e, key2, '', bp)) }, h('span', { label: 'Reset' }))));
        out.push(h('div', { class: 'stu-bp' }, h('h4', { label: bp === BP.phone ? 'On phones' : 'On tablets' }),
          h('div', { class: 'stu-f switchrow' }, h('label', { for: 'stu-hide-' + bp }, h('span', { label: bp === BP.phone ? 'Hide on phones' : 'Hide on tablets' })), hide),
          rows.length ? h('ul', { class: 'stu-ov' }, rows) : h('p', { class: 'stu-f-help', label: 'No overrides yet.' }),
          btn(bp === BP.phone ? 'Edit at phone width' : 'Edit at tablet width', () => { S.inspTab = 'style'; st.setBp(bp); }, 'ghost', bp)));
      }
      out.push(h('p', { class: 'stu-f-help', text: 'Grids and columns become one column on phones by themselves. Tablets follow the desktop unless overridden here; phones follow tablets.' }));
    } else if (key === 'data') {
      for (const def of DATA) out.push(propField(e, def));
      const b = bindings();
      if (b.length) out.push(h('div', { class: 'stu-tokens', role: 'group', 'aria-label': 'Available values' }, b.map((x) =>
        h('button', { type: 'button', class: 'stu-token mono', onclick: () => st.change('Bound ' + e.name + ' to ' + x, () => { e.props['bind-text'] = x; }) }, x))));
      const bound = e.props['bind-text'];
      if (bound) { const v = resolve(S.project, bound); out.push(h('p', { class: v == null ? 'stu-note warn' : 'stu-note', text: v == null ? bound + ' does not name a value yet. Add the field in the Data panel or the setting in Site.' : 'Shows "' + v + '" from ' + bound + '.' })); }
    } else if (key === 'actions') {
      for (const def of ACTIONS) out.push(propField(e, def));
      out.push(h('p', { class: 'stu-f-help', text: 'Navigate, open a link and scroll set where a button or link goes. Copy text and show or hide the next element run in the visitor\'s browser with the site\'s small script.' }));
    } else if (key === 'access') {
      for (const def of ACCESSIBILITY) out.push(propField(e, def));
      const c = checks(e, st.page());
      out.push(h('h4', { label: 'Checks' }), c.length ? h('ul', { class: 'stu-checks' }, c.map((x) => h('li', null, icon('warn', 16), x))) : h('p', { class: 'stu-note ok' }, icon('check', 16), h('span', { label: 'Nothing to fix.' })));
    } else if (key === 'advanced') {
      for (const def of ADVANCED) out.push(propField(e, def));
      out.push(btn('Copy the element as JSON', () => { const j = JSON.stringify(e, null, 2); (navigator.clipboard ? navigator.clipboard.writeText(j) : Promise.reject()).then(() => say('Element copied as JSON.', true), () => say('The browser refused the clipboard.', true)); }, 'ghost', 'copy'));
    }
    return out;
  }

  function pageInspector() {
    const pg = st.page(), p = S.project, tab = S.inspTab === 'site' ? 'site' : 'page';
    const out = [h('div', { class: 'stu-insp-head' }, h('div', { class: 'stu-insp-title' }, h('span', { class: 'stu-insp-icon' }, icon('page', 20)), h('h2', { class: 'stu-insp-h', label: 'Page and site' })),
      h('p', { class: 'stu-f-help', text: 'Nothing is selected. Click an element on the canvas or in the layers to edit it.' }))];
    out.push(tabs([['page', 'Page'], ['site', 'Site']], tab, (k2) => { S.inspTab = k2; draw(); }));
    const panel = h('div', { class: 'stu-ipanel', id: 'stu-ipanel', role: 'tabpanel', 'aria-labelledby': 'stu-itab-' + tab });
    if (tab === 'page') {
      panel.append(field({ key: 'name', label: 'Name', kind: 'text' }, { what: 'the page', required: true, get: () => pg.name, set: (v) => { pg.name = v || 'Page'; } }));
      panel.append(field({ key: 'route', label: 'Route', kind: 'text', help: 'The address of the page, such as /menu. The home page is /.' }, { what: 'the page', required: true, get: () => pg.route, set: (v) => { const r = '/' + String(v || '').trim().replace(/^\/+|\/+$/g, ''); if (!p.pages.some((x) => x !== pg && x.route === r)) pg.route = r; } }));
      panel.append(h('h4', { label: 'Body style' }), widthBar());
      for (const def of [...STYLE.filter((d) => ['background', 'color', 'font-family', 'font-size', 'line-height'].includes(d.key)), ...LAYOUT.filter((d) => ['padding', 'max-width', 'margin'].includes(d.key))]) panel.append(styleField(pg.root, def));
      let issues = 0; for (const e of walk(pg.root)) if (e !== pg.root && !e.hidden) issues += checks(e, pg).length;
      panel.append(h('h4', { label: 'Checks' }), h('p', { class: issues ? 'stu-note warn' : 'stu-note ok' }, icon(issues ? 'warn' : 'check', 16), issues ? issues + ' accessibility findings on this page. Select an element and open Access to see its own.' : h('span', { label: 'Nothing to fix.' })));
    } else {
      const tk = (key, label, kindName, help) => field({ key, label, kind: kindName, help }, { what: 'the site', get: () => p.tokens[key] ?? null, set: (v) => { if (v) p.tokens[key] = v; else delete p.tokens[key]; } });
      panel.append(
        field({ key: 'title', label: 'Title', kind: 'text', help: 'The browser tab title of the home page, and after the page name on the others.' }, { what: 'the site', required: true, get: () => p.title, set: (v) => { p.title = v || 'My site'; } }),
        field({ key: 'name', label: 'Project name', kind: 'text', help: 'Lower case letters, digits and dashes. Names the container image and the download.' }, { what: 'the site', required: true, get: () => p.name, set: (v) => { p.name = slug(v); } }),
        field({ key: 'port', label: 'Port', kind: 'text', help: 'The port the container answers on when run with Docker Compose.' }, { what: 'the site', required: true, get: () => String(p.port), set: (v) => { const n = parseInt(v, 10); if (n > 0 && n < 65536) p.port = n; } }),
        field({ key: 'version', label: 'Version', kind: 'text', help: 'Goes up by one each time the app deploys the site.' }, { what: 'the site', required: true, get: () => String(p.version), set: (v) => { const n = parseInt(v, 10); if (n > 0) p.version = n; } }),
        h('h4', { label: 'Theme' }),
        tk('brand', 'Brand colour', 'color'), tk('ink', 'Ink', 'color'), tk('paper', 'Paper', 'color'), tk('line', 'Lines', 'color'),
        tk('radius', 'Corner radius of the site', 'length'), tk('font', 'Site font', 'text', 'A font stack such as Georgia, serif. Nothing is downloaded from a font service.'),
        tk('lang', 'Site language', 'text', 'A language tag such as en, en-GB or yue-HK.'));
      const custom = Object.keys(p.tokens).filter((k2) => !['brand', 'ink', 'paper', 'line', 'radius', 'font', 'lang'].includes(k2));
      panel.append(h('h4', { text: 'Settings for Text from' }), h('p', { class: 'stu-f-help', text: 'Values an element can show with Text from settings.name, such as an opening time used on several pages.' }));
      for (const k2 of custom) panel.append(tk(k2, k2, 'text'));
      const nk = h('input', { id: 'stu-new-setting', class: 'mono', placeholder: 'name, then Enter', 'aria-label': 'New setting name' });
      nk.addEventListener('keydown', (e) => { if (e.key !== 'Enter') return; e.preventDefault(); const k2 = nk.value.trim().replace(/[^\w-]/g, '_'); if (k2 && !(k2 in p.tokens)) st.change('Added the setting ' + k2, () => { p.tokens[k2] = ''; }); });
      panel.append(nk);
    }
    out.push(panel);
    return out;
  }

  function draw() {
    const keep = document.activeElement && host.contains(document.activeElement) && document.activeElement.id ? document.activeElement.id : null;
    const scroll = host.scrollTop;
    host.replaceChildren();
    const e = st.selected();
    if (!e) { host.append(...pageInspector()); }
    else {
      if (!SECTIONS.some(([k]) => k === S.inspTab)) S.inspTab = 'content';
      host.append(header(e), tabs(SECTIONS, S.inspTab, (k) => { S.inspTab = k; draw(); }));
      host.append(h('div', { class: 'stu-ipanel', id: 'stu-ipanel', role: 'tabpanel', 'aria-labelledby': 'stu-itab-' + S.inspTab }, section(e, S.inspTab)));
    }
    host.scrollTop = scroll;
    if (keep) { const n = host.querySelector('#' + CSS.escape(keep)); if (n) n.focus(); }
  }
  return { draw };
}

const prop = (e, k) => (e.props[k] == null ? '' : String(e.props[k]));
