// "Take a tour": a coach card anchored to the real control, with a ring around it, Step N of M, Back, Skip this step,
// Next and Close. Esc closes; the arrow keys step. Reduced motion turns the ring's movement off.
import { h, icon } from './ui.js';

export function tour(steps, { onDone } = {}) {
  document.querySelectorAll('.stu-tour, .stu-ring').forEach((n) => n.remove());
  const last = document.activeElement;
  const ring = h('div', { class: 'stu-ring', 'aria-hidden': 'true' });
  const title = h('h2', { id: 'stu-tour-t' }), text = h('p', { id: 'stu-tour-p' }), count = h('p', { class: 'stu-tour-n mono' });
  const back = h('button', { type: 'button', class: 'stu-btn ghost' }, 'Back');
  const skip = h('button', { type: 'button', class: 'stu-btn ghost' }, 'Skip this step');
  const next = h('button', { type: 'button', class: 'stu-btn filled' }, 'Next');
  const close = h('button', { type: 'button', class: 'stu-ibtn', 'aria-label': 'Close the tour', title: 'Close the tour (Esc)' }, icon('close'));
  const card = h('div', { class: 'stu-tour', role: 'dialog', 'aria-modal': 'false', 'aria-labelledby': 'stu-tour-t', 'aria-describedby': 'stu-tour-p' },
    h('div', { class: 'stu-tour-head' }, count, close), title, text, h('div', { class: 'stu-row end' }, back, skip, next));
  let i = 0;
  const live = steps.filter((s) => !s.when || s.when());
  function end() { ring.remove(); card.remove(); removeEventListener('resize', place); document.removeEventListener('keydown', key, true); if (onDone) onDone(); if (last && last.focus) last.focus(); }
  function target() { const s = live[i]; return typeof s.el === 'function' ? s.el() : document.querySelector(s.el); }
  function place() {
    const n = target(); if (!n) return;
    const r = n.getBoundingClientRect();
    Object.assign(ring.style, { left: r.left - 6 + 'px', top: r.top - 6 + 'px', width: r.width + 12 + 'px', height: r.height + 12 + 'px' });
    const cw = card.offsetWidth, ch = card.offsetHeight, gap = 14;
    let x = r.left, y = r.bottom + gap;
    if (y + ch > innerHeight - 8) y = r.top - ch - gap;
    if (y < 8) { y = Math.max(8, Math.min(innerHeight - ch - 8, r.top)); x = r.right + gap; if (x + cw > innerWidth - 8) x = r.left - cw - gap; }
    card.style.left = Math.max(8, Math.min(x, innerWidth - cw - 8)) + 'px'; card.style.top = Math.max(8, Math.min(y, innerHeight - ch - 8)) + 'px';
  }
  function show() {
    const s = live[i];
    if (s.before) s.before();
    const n = target();
    if (n && n.scrollIntoView) n.scrollIntoView({ block: 'nearest' });
    title.textContent = s.title; text.textContent = s.text; count.textContent = 'Step ' + (i + 1) + ' of ' + live.length;
    back.disabled = i === 0; skip.hidden = i === live.length - 1; next.textContent = i === live.length - 1 ? 'Finish' : 'Next';
    requestAnimationFrame(() => { place(); next.focus(); });
  }
  const go = (d) => { const j = i + d; if (j < 0) return; if (j >= live.length) { end(); return; } i = j; show(); };
  back.addEventListener('click', () => go(-1)); next.addEventListener('click', () => go(1)); skip.addEventListener('click', () => go(1)); close.addEventListener('click', end);
  function key(e) {
    if (e.key === 'Escape') { e.preventDefault(); e.stopPropagation(); end(); }
    else if (card.contains(document.activeElement) && e.key === 'ArrowRight') { e.preventDefault(); go(1); }
    else if (card.contains(document.activeElement) && e.key === 'ArrowLeft') { e.preventDefault(); go(-1); }
  }
  document.addEventListener('keydown', key, true);
  addEventListener('resize', place);
  document.body.append(ring, card);
  show();
}
