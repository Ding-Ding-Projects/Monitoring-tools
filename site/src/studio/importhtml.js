// Turns an existing HTML page into studio elements where it can: headings, paragraphs, pictures, links, buttons, lists,
// tables, sections and navigation. Anything else stays as a code embed, and is named in the list of what was not converted.
import { newElement } from './model.js';

const text = (n) => (n.textContent || '').replace(/\s+/g, ' ').trim();

export function importHtml(html, doc = new DOMParser().parseFromString(html, 'text/html')) {
  const notConverted = [];
  const root = newElement('page');
  const title = text(doc.querySelector('title') || doc.createElement('title'));

  function convert(node, into) {
    for (const n of node.childNodes) {
      if (n.nodeType === 3) { const t = n.textContent.trim(); if (t) { const e = newElement('text'); e.props.text = t; into.children.push(e); } continue; }
      if (n.nodeType !== 1) continue;
      const tag = n.tagName.toLowerCase();
      if (['script', 'style', 'link', 'meta', 'noscript', 'template'].includes(tag)) { if (tag === 'script') notConverted.push('A script (removed: scripts are not carried into the studio)'); continue; }
      let e = null;
      if (/^h[1-6]$/.test(tag)) { e = newElement('heading'); e.props.text = text(n); e.props.level = String(Math.min(4, Number(tag[1]))); }
      else if (tag === 'p') {
        if (n.querySelector('img,table,ul,ol') || n.children.length > 3) { e = newElement('richtext'); e.props.html = n.outerHTML; }
        else { e = newElement('text'); e.props.text = text(n); }
      }
      else if (tag === 'img') { e = newElement('image'); e.props.src = n.getAttribute('src') || ''; e.props.alt = n.getAttribute('alt') || ''; }
      else if (tag === 'a') {
        const cls = (n.getAttribute('class') || '').toLowerCase();
        e = newElement(/btn|button/.test(cls) ? 'button' : 'link'); e.props.text = text(n); e.props.href = n.getAttribute('href') || '#';
        if (n.getAttribute('target') === '_blank') e.props.newtab = 'true';
      }
      else if (tag === 'button') { e = newElement('button'); e.props.text = text(n); }
      else if (tag === 'ul' || tag === 'ol') {
        const items = [...n.querySelectorAll(':scope > li')];
        if (items.every((li) => !li.querySelector('ul,ol,img'))) { e = newElement('list'); e.props.items = items.map(text).join('\n'); e.props.numbered = tag === 'ol' ? 'true' : ''; if (!e.props.numbered) delete e.props.numbered; }
      }
      else if (tag === 'table') {
        const rows = [...n.querySelectorAll('tr')].map((tr) => [...tr.children].map((c) => text(c).replace(/\|/g, '/')).join('|'));
        e = newElement('table'); e.props.rows = rows.join('\n');
      }
      else if (tag === 'nav') {
        const links = [...n.querySelectorAll('a')];
        e = newElement('navbar'); e.props.brand = links.length ? text(links[0]) : 'My site'; e.props.items = links.slice(1).map((a) => text(a) + '|' + (a.getAttribute('href') || '#')).join('\n');
      }
      else if (tag === 'footer') { e = newElement('footer'); e.props.text = text(n).slice(0, 200); }
      else if (tag === 'video') { e = newElement('video'); e.props.src = n.getAttribute('src') || (n.querySelector('source') || { getAttribute: () => '' }).getAttribute('src') || ''; }
      else if (tag === 'form') { e = newElement('form'); e.props.action = n.getAttribute('action') || '/api/submit'; convert(n, e); }
      else if (tag === 'label' || tag === 'input' || tag === 'textarea' || tag === 'select') {
        const field = tag === 'label' ? n.querySelector('input,textarea,select') : n;
        if (field) {
          const ft = field.tagName.toLowerCase(); const type = (field.getAttribute('type') || 'text').toLowerCase();
          if (ft === 'select') { e = newElement('select'); e.props.items = [...field.querySelectorAll('option')].map(text).join('\n'); }
          else if (type === 'checkbox') { e = newElement(field.getAttribute('role') === 'switch' ? 'switch' : 'checkbox'); }
          else if (type === 'submit') { e = newElement('submit'); e.props.text = field.getAttribute('value') || 'Send'; }
          else { e = newElement('input'); e.props.kind = ft === 'textarea' ? 'textarea' : ['email', 'tel', 'number', 'date', 'password'].includes(type) ? type : 'text'; if (field.hasAttribute('required')) e.props.required = 'true'; }
          e.props.name = field.getAttribute('name') || e.props.name; if ('label' in e.props) e.props.label = tag === 'label' ? text(n) : (field.getAttribute('aria-label') || e.props.label);
        }
      }
      else if (['section', 'main', 'article', 'header', 'div', 'aside'].includes(tag)) {
        if (n.children.length === 0 && text(n)) { e = newElement('text'); e.props.text = text(n); }
        else { e = newElement(tag === 'section' || tag === 'main' || tag === 'header' ? 'section' : tag === 'article' ? 'card' : 'container'); convert(n, e); if (e.children.length === 0) e = null; }
      }
      if (!e) {
        e = newElement('embed'); e.props.html = n.outerHTML;
        notConverted.push(`<${tag}>${n.id ? ' #' + n.id : ''}: kept as a code embed`);
      }
      into.children.push(e);
    }
  }
  convert(doc.body || doc.documentElement, root);
  return { title, root, notConverted };
}
