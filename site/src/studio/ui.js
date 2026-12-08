// Small DOM helpers for the studio: elements, icons, dialogs and menus. Dialogs trap focus and give it back; menus
// move with the arrow keys and close on Escape.
import { L, t } from './i18n.js';

export function h(tag, attrs, ...kids) {
  const e = document.createElement(tag);
  if (attrs) for (const [k, v] of Object.entries(attrs)) {
    if (v == null || v === false) continue;
    if (k.startsWith('on') && typeof v === 'function') e.addEventListener(k.slice(2), v);
    else if (k === 'class') e.className = v;
    else if (k === 'text') e.textContent = v;
    else if (k === 'label') e.appendChild(L(v));
    else e.setAttribute(k, v === true ? '' : v);
  }
  for (const c of kids.flat(Infinity)) if (c != null && c !== false) e.appendChild(typeof c === 'string' ? document.createTextNode(c) : c);
  return e;
}

export const ICONS = {
  undo: 'M9 14L4 9l5-5M4 9h10a6 6 0 0 1 0 12h-3', redo: 'M15 14l5-5-5-5M20 9H10a6 6 0 0 0 0 12h3', eye: 'M2 12s4-7 10-7 10 7 10 7-4 7-10 7S2 12 2 12zM12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6z',
  eyeOff: 'M3 3l18 18M10.6 6.1A10 10 0 0 1 12 6c6 0 10 6 10 6a17 17 0 0 1-3.2 3.9M6.6 6.6C3.8 8.3 2 12 2 12s4 7 10 7a9.7 9.7 0 0 0 5.4-1.6',
  lock: 'M6 11h12v9H6zM8 11V8a4 4 0 0 1 8 0v3', unlock: 'M6 11h12v9H6zM8 11V8a4 4 0 0 1 7.5-2', copy: 'M9 9h11v11H9zM5 15H4V4h11v1',
  trash: 'M4 7h16M10 11v6M14 11v6M6 7l1 13h10l1-13M9 7V4h6v3', plus: 'M12 5v14M5 12h14', play: 'M7 4l13 8-13 8z', up: 'M12 19V5M6 11l6-6 6 6', down: 'M12 5v14M6 13l6 6 6-6',
  download: 'M12 4v11M7 10l5 5 5-5M5 20h14', upload: 'M12 20V9M7 14l5-5 5 5M5 4h14', file: 'M7 3h7l5 5v13H7zM14 3v5h5', folder: 'M3 6h6l2 2h10v11H3z',
  rocket: 'M5 15c-1.5 1.5-2 5-2 5s3.5-.5 5-2M14 4c3 0 6 3 6 6l-7 7-6-6zM15 9a1 1 0 1 0 0 .01', close: 'M6 6l12 12M18 6L6 18', chevron: 'M9 6l6 6-6 6',
  desktop: 'M3 4h18v12H3zM8 20h8M12 16v4', tablet: 'M6 3h12v18H6zM11 18h2', phone: 'M8 2h8v20H8zM11 19h2', check: 'M5 12l5 5 9-10', warn: 'M12 3l10 18H2zM12 10v5M12 18h.01',
  more: 'M5 12h.01M12 12h.01M19 12h.01', grip: 'M9 6h.01M15 6h.01M9 12h.01M15 12h.01M9 18h.01M15 18h.01', home: 'M3 11l9-8 9 8M5 10v10h14V10',
  pencil: 'M4 20h4L19 9l-4-4L4 16zM14 6l4 4', db: 'M4 6c0-1.7 3.6-3 8-3s8 1.3 8 3-3.6 3-8 3-8-1.3-8-3zM4 6v12c0 1.7 3.6 3 8 3s8-1.3 8-3V6M4 12c0 1.7 3.6 3 8 3s8-1.3 8-3',
  layers: 'M12 3l9 5-9 5-9-5zM3 13l9 5 9-5', grid: 'M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM13 13h7v7h-7z', page: 'M7 3h7l5 5v13H7zM14 3v5h5', zoom: 'M11 4a7 7 0 1 0 0 14 7 7 0 0 0 0-14zM20 20l-4-4M8 11h6M11 8v6',
};

export function icon(d, size = 18) {
  const s = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
  s.setAttribute('width', size); s.setAttribute('height', size); s.setAttribute('viewBox', '0 0 24 24'); s.setAttribute('fill', 'none');
  s.setAttribute('stroke', 'currentColor'); s.setAttribute('stroke-width', '2'); s.setAttribute('stroke-linecap', 'round'); s.setAttribute('stroke-linejoin', 'round');
  s.setAttribute('aria-hidden', 'true'); s.setAttribute('focusable', 'false');
  const p = document.createElementNS('http://www.w3.org/2000/svg', 'path'); p.setAttribute('d', ICONS[d] || d); s.appendChild(p);
  return s;
}

/** An icon button with an accessible name and a tooltip that names its shortcut. */
export function ibtn(ic, name, onclick, key, extra = {}) {
  const tip = t(name) + (key ? ' (' + key + ')' : '');
  return h('button', { type: 'button', class: 'stu-ibtn', 'aria-label': t(name), title: tip, onclick, ...extra }, icon(ic));
}
/** A text button; kind is filled, tonal or ghost. */
export function btn(label, onclick, kind = 'tonal', ic = null, extra = {}) {
  return h('button', { type: 'button', class: 'stu-btn ' + kind, onclick, ...extra }, ic ? icon(ic, 16) : null, h('span', { label }));
}

export function download(name, data, type) {
  const blob = data instanceof Blob ? data : new Blob([data], { type });
  const a = h('a', { href: URL.createObjectURL(blob), download: name });
  document.body.appendChild(a); a.click(); a.remove();
  setTimeout(() => URL.revokeObjectURL(a.href), 4000);
}

const focusable = (root) => [...root.querySelectorAll('button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])')].filter((n) => !n.disabled && n.offsetParent !== null);

/** A modal dialog. build(body, close) fills it; returns close(). */
export function dialog(title, build, { wide = false, onClose } = {}) {
  const last = document.activeElement;
  const id = 'stu-dlg-' + Math.random().toString(36).slice(2, 8);
  const box = h('div', { class: 'stu-dialog' + (wide ? ' wide' : ''), role: 'dialog', 'aria-modal': 'true', 'aria-labelledby': id });
  const back = h('div', { class: 'stu-overlay' }, box);
  let closed = false;
  const close = () => {
    if (closed) return; closed = true; back.remove(); document.removeEventListener('keydown', key, true);
    if (onClose) onClose(); if (last && last.focus) last.focus();
  };
  const head = h('div', { class: 'stu-dialog-head' }, h('h2', { id, label: title }), ibtn('close', 'Close', close, 'Esc'));
  const body = h('div', { class: 'stu-dialog-body' });
  box.append(head, body);
  build(body, close);
  function key(e) {
    if (e.key === 'Escape') { e.preventDefault(); e.stopPropagation(); close(); return; }
    if (e.key !== 'Tab') return;
    const f = focusable(box); if (!f.length) return;
    if (e.shiftKey && document.activeElement === f[0]) { e.preventDefault(); f[f.length - 1].focus(); }
    else if (!e.shiftKey && document.activeElement === f[f.length - 1]) { e.preventDefault(); f[0].focus(); }
  }
  document.addEventListener('keydown', key, true);
  back.addEventListener('mousedown', (e) => { if (e.target === back) close(); });
  document.body.appendChild(back);
  const first = box.querySelector('[autofocus]') || focusable(body)[0] || focusable(box)[0];
  if (first) first.focus();
  return close;
}

/** Asks before something that cannot be undone from the studio's own history. Resolves true or false. */
export function confirmBox(title, text, okLabel = 'Delete') {
  return new Promise((resolve) => {
    let answer = false;
    dialog(title, (body, close) => {
      body.append(h('p', { text }), h('div', { class: 'stu-row end' },
        btn('Cancel', () => close(), 'ghost'),
        btn(okLabel, () => { answer = true; close(); }, 'danger', null, { autofocus: true })));
    }, { onClose: () => resolve(answer) });
  });
}

/** A context menu at x, y with [label, shortcut, run, disabled] items; null makes a separator. */
export function menu(x, y, items) {
  document.querySelectorAll('.stu-menu').forEach((m) => m.remove());
  const last = document.activeElement;
  const m = h('div', { class: 'stu-menu', role: 'menu', 'aria-label': t('Actions') });
  const close = (refocus = true) => { m.remove(); document.removeEventListener('mousedown', outside, true); if (refocus && last && last.focus) last.focus(); };
  for (const it of items) {
    if (!it) { m.appendChild(h('div', { class: 'stu-menu-sep', role: 'separator' })); continue; }
    const [label, key, run, disabled] = it;
    m.appendChild(h('button', { type: 'button', role: 'menuitem', class: 'stu-menu-item', disabled: !!disabled, tabindex: '-1',
      onclick: () => { close(false); run(); } }, h('span', { label }), key ? h('span', { class: 'kbd', text: key }) : null));
  }
  const outside = (e) => { if (!m.contains(e.target)) close(false); };
  m.addEventListener('keydown', (e) => {
    const all = [...m.querySelectorAll('[role=menuitem]:not([disabled])')], i = all.indexOf(document.activeElement);
    if (e.key === 'ArrowDown') { e.preventDefault(); all[(i + 1) % all.length].focus(); }
    else if (e.key === 'ArrowUp') { e.preventDefault(); all[(i - 1 + all.length) % all.length].focus(); }
    else if (e.key === 'Home') { e.preventDefault(); all[0].focus(); }
    else if (e.key === 'End') { e.preventDefault(); all[all.length - 1].focus(); }
    else if (e.key === 'Escape' || e.key === 'Tab') { e.preventDefault(); e.stopPropagation(); close(); }
  });
  document.body.appendChild(m);
  const w = m.offsetWidth, hh = m.offsetHeight;
  m.style.left = Math.max(8, Math.min(x, innerWidth - w - 8)) + 'px';
  m.style.top = Math.max(8, Math.min(y, innerHeight - hh - 8)) + 'px';
  setTimeout(() => document.addEventListener('mousedown', outside, true));
  const first = m.querySelector('[role=menuitem]:not([disabled])'); if (first) first.focus();
}

/** Tells assistive technology what just happened, and shows it as a toast through the site. */
let live;
export function say(msg, toast = false) {
  if (!live) { live = h('div', { class: 'sr-only', role: 'status', 'aria-live': 'polite' }); document.body.appendChild(live); }
  live.textContent = ''; setTimeout(() => { live.textContent = msg; }, 30);
  if (toast && window.SITE && window.SITE.notify) window.SITE.notify(msg);
}
