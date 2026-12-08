// The web studio's generator, the same as the app's (src/MonitoringTools/Core/WebStudio/SiteGenerator.cs): a project
// becomes a plain static site plus what it needs to run as a container. The build checks that this and the app write
// the same files for the same project, byte for byte.
import { BP, bpMedia, pageFile, prop, slug, toJson, token } from './model.js';

export const IMAGE = 'nginx:1.27-alpine';

// WebUtility.HtmlEncode: the five HTML characters, Latin-1 supplement as numeric references, and characters outside
// the basic plane as one numeric reference each.
export function H(s) {
  let out = '';
  for (const ch of String(s == null ? '' : s)) {
    const c = ch.codePointAt(0);
    if (ch === '<') out += '&lt;'; else if (ch === '>') out += '&gt;'; else if (ch === '&') out += '&amp;'; else if (ch === '"') out += '&quot;'; else if (ch === "'") out += '&#39;';
    else if ((c >= 160 && c <= 255) || c > 0xffff) out += '&#' + c + ';';
    else out += ch;
  }
  return out;
}

// WebUtility.UrlEncode: letters, digits and -_.!*() kept, space as +, everything else as %XX of its UTF-8 bytes.
function urlEncode(s) {
  let out = '';
  for (const b of new TextEncoder().encode(String(s || ''))) {
    const ch = String.fromCharCode(b);
    if (/[A-Za-z0-9\-_.!*()]/.test(ch)) out += ch; else if (b === 32) out += '+'; else out += '%' + b.toString(16).toUpperCase().padStart(2, '0');
  }
  return out;
}

export function dockerfile() {
  return 'FROM ' + IMAGE + '\n' + 'COPY public/ /usr/share/nginx/html/\n' +
    'HEALTHCHECK --interval=10s --timeout=3s --retries=3 CMD wget -qO- http://127.0.0.1/health || exit 1\n' + 'EXPOSE 80\n';
}

export function compose(p) {
  return 'services:\n' + '  site:\n' + '    build: .\n' + '    image: monitoring-tools-site-' + slug(p.name) + ':' + p.version + '\n' +
    '    ports:\n' + '      - "' + p.port + ':80"\n' + '    restart: unless-stopped\n';
}

function pageHtml(p, page, body, depth) {
  const up = '../'.repeat(depth);
  return '<!doctype html>\n<html lang="' + H(token(p, 'lang', 'en')) + '">\n<head>\n<meta charset="utf-8">\n' +
    '<meta name="viewport" content="width=device-width, initial-scale=1">\n' +
    '<title>' + H(page.name === 'Home' ? p.title : page.name + ' · ' + p.title) + '</title>\n' +
    '<link rel="stylesheet" href="' + up + 'site.css">\n</head>\n<body>\n' +
    '<a class="skip" href="#main">Skip to content</a>\n<main id="main">\n' + body + '</main>\n' +
    '<script src="' + up + 'site.js" defer></script>\n</body>\n</html>\n';
}

function baseCss(p) {
  return ':root{--brand:' + token(p, 'brand', '#C2410C') + ';--ink:' + token(p, 'ink', '#2B211A') + ';--paper:' + token(p, 'paper', '#FBF8F3') +
    ';--line:' + token(p, 'line', '#E3D8CB') + ';--radius:' + token(p, 'radius', '12px') + ';--font:' + token(p, 'font', "system-ui, 'Segoe UI', Roboto, sans-serif") + '}\n' +
    '*{box-sizing:border-box}body{margin:0;background:var(--paper);color:var(--ink);font-family:var(--font);line-height:1.5}\n' +
    'img,video{max-width:100%;display:block}a{color:var(--brand)}\n' +
    '.skip{position:absolute;left:-999px}.skip:focus{left:12px;top:12px;background:#fff;padding:8px 12px;z-index:10}\n' +
    ':focus-visible{outline:3px solid var(--brand);outline-offset:3px}\n' +
    '.nav{display:flex;align-items:center;gap:20px;flex-wrap:wrap;padding:16px 28px;border-bottom:1px solid var(--line)}.nav .brand{font-weight:700;margin-right:auto;text-decoration:none;color:inherit}\n' +
    '.nav a{text-decoration:none}.menu{display:flex;gap:16px;flex-wrap:wrap;list-style:none;margin:0;padding:0}\n' +
    '.footer{padding:20px 28px;border-top:1px solid var(--line);display:flex;gap:18px;flex-wrap:wrap;font-size:.9em}\n' +
    '.btn{display:inline-flex;align-items:center;justify-content:center;text-decoration:none;font-weight:600;border:0;cursor:pointer;font:inherit}\n' +
    '.grid{display:grid}.cols{display:grid}.stack{display:flex}\n' +
    '.tabs [role=tablist]{display:flex;gap:6px;flex-wrap:wrap}.tabs [role=tab]{padding:8px 14px;border-radius:999px;border:1px solid var(--line);background:none;font:inherit;cursor:pointer}\n' +
    '.tabs [role=tab][aria-selected=true]{background:var(--brand);color:#fff;border-color:transparent}.tabs [role=tabpanel]{padding:12px 2px}\n' +
    'details{border:1px solid var(--line);border-radius:var(--radius);padding:10px 14px;margin-bottom:8px}summary{cursor:pointer;font-weight:600}\n' +
    '.carousel{display:flex;gap:12px;overflow-x:auto;scroll-snap-type:x mandatory}.carousel>*{flex:0 0 80%;scroll-snap-align:start;border-radius:var(--radius);background:#fff;border:1px solid var(--line);padding:24px}\n' +
    '.gallery{display:grid;gap:10px}.pricing{border:1px solid var(--line);border-radius:16px;padding:20px;background:#fff}.pricing .price{font-size:2em;font-weight:800}\n' +
    'blockquote{margin:0;padding:16px 20px;border-radius:var(--radius);background:#fff;border:1px solid var(--line)}\n' +
    'label{display:flex;flex-direction:column;gap:4px;font-weight:500}input,select,textarea{font:inherit;padding:10px 12px;border-radius:10px;border:1px solid var(--line);background:#fff}\n' +
    'label.inline{flex-direction:row;align-items:center;gap:8px}table{border-collapse:collapse;width:100%}th,td{text-align:left;padding:8px 10px;border-bottom:1px solid var(--line)}\n' +
    '.chart{display:flex;align-items:flex-end;gap:8px;height:160px}.chart span{flex:1;background:var(--brand);border-radius:6px 6px 0 0;position:relative}.chart span b{position:absolute;bottom:-1.6em;left:0;right:0;text-align:center;font-weight:400;font-size:.8em}\n' +
    '@media (max-width:560px){.grid,.cols{grid-template-columns:1fr!important}.nav{padding:12px 16px}}\n' +
    '@media (prefers-reduced-motion:reduce){*{transition:none!important;animation:none!important;scroll-behavior:auto!important}}\n';
}

export const SITE_JS =
  "document.querySelectorAll('.tabs').forEach(function(t){var tabs=t.querySelectorAll('[role=tab]'),panels=t.querySelectorAll('[role=tabpanel]');" +
  "tabs.forEach(function(b,i){b.addEventListener('click',function(){tabs.forEach(function(x,j){x.setAttribute('aria-selected',j===i);panels[j].hidden=j!==i;});});});});\n" +
  "document.querySelectorAll('[data-copy]').forEach(function(b){b.addEventListener('click',function(){navigator.clipboard&&navigator.clipboard.writeText(b.getAttribute('data-copy'));});});\n" +
  "document.querySelectorAll('[data-toggle-next]').forEach(function(b){b.addEventListener('click',function(){var n=b.nextElementSibling;if(n)n.hidden=!n.hidden;});});\n";

const UNSAFE = /<\s*script[\s\S]*?<\s*\/\s*script\s*>|\son\w+\s*=\s*("[^"]*"|'[^']*'|[^\s>]+)|javascript:/gi;
/** Formatted text with scripts, event attributes and javascript: links removed. */
export const cleanHtml = (html) => String(html || '').replace(UNSAFE, '');

function lines(s, parts) {
  return String(s || '').replace(/\r/g, '').split('\n').filter((l) => l.trim().length > 0).map((l) => { const a = l.split('|'); return Array.from({ length: parts }, (_, i) => (i < a.length ? a[i].trim() : '')); });
}

function attrs(e, cls) {
  let sb = '';
  const id = prop(e, 'html-id');
  sb += ' id="' + H(id.length > 0 ? id : e.id) + '"';
  sb += ' class="' + H((cls + ' el-' + e.id + ' ' + prop(e, 'class')).trim()) + '"';
  for (const key of ['aria-label', 'role', 'tabindex', 'lang']) { const v = prop(e, key); if (v.length > 0) sb += ' ' + key + '="' + H(v) + '"'; }
  for (const line of prop(e, 'attrs').replace(/\r/g, '').split('\n')) {
    const eq = line.indexOf('=');
    if (eq <= 0) continue;
    const name = line.slice(0, eq).trim().toLowerCase();
    if (!/^[a-z][a-z0-9:_-]*$/.test(name) || name.startsWith('on') || name === 'id' || name === 'class' || name === 'style') continue;
    sb += ' ' + name + '="' + H(line.slice(eq + 1).trim().replace(/^"+|"+$/g, '')) + '"';
  }
  const act = prop(e, 'on-click'), target = prop(e, 'on-click-target');
  if (act === 'copy-text' && target.length > 0) sb += ' data-copy="' + H(target) + '"';
  if (act === 'toggle-next') sb += ' data-toggle-next';
  return sb;
}

function href(e, key = 'href') {
  const act = prop(e, 'on-click');
  let h = (act === 'navigate' || act === 'open-link' || act === 'scroll-to') && prop(e, 'on-click-target').length > 0 ? prop(e, 'on-click-target') : prop(e, key, '#');
  if (h.trimStart().toLowerCase().startsWith('javascript:')) h = '#';
  return ' href="' + H(h) + '"' + (prop(e, 'newtab') === 'true' || act === 'open-link' ? ' target="_blank" rel="noopener"' : '');
}

/** The value a binding such as settings.title or Menu.name names, for the first row of a collection. */
export function resolve(p, bind) {
  const dot = bind.indexOf('.');
  if (dot <= 0) return null;
  const a = bind.slice(0, dot), b = bind.slice(dot + 1);
  if (a === 'settings') return b in p.tokens ? p.tokens[b] : null;
  const c = p.collections.find((x) => x.name.toLowerCase() === a.toLowerCase());
  const row = c && c.rows[0];
  return row && b in row ? row[b] : null;
}

function text(p, e, key) {
  const bind = prop(e, 'bind-text');
  if (bind.length > 0) { const v = resolve(p, bind); if (v != null) return H(v); }
  return H(prop(e, key));
}

// .NET's ToString("0.#"): at most one decimal, the midpoint away from zero, no trailing zero.
function oneDecimal(v) {
  const r = Math.sign(v) * Math.round(Math.abs(v) * 10 + 1e-9) / 10;
  return Number.isInteger(r) ? String(r) : r.toFixed(1);
}
const invariant = (v) => (Number.isInteger(v) ? String(v) : String(v));

function render(p, e, o, css, indent) {
  if (e.hidden) return;
  elementCss(e, css, '.el-' + e.id);
  const pad = ' '.repeat(indent);
  const inner = () => { const sb = []; for (const c of e.children) render(p, c, sb, css, indent + 2); return sb.join(''); };
  const A = (...s) => o.push(s.join(''));
  switch (e.type) {
    case 'section': {
      const anchor = prop(e, 'anchor');
      A(pad, '<section', attrs(e, 'section'), anchor.length > 0 ? ' data-anchor="' + H(anchor) + '"' : '', '>\n', anchor.length > 0 ? pad + '  <a id="' + H(anchor) + '"></a>\n' : '', inner(), pad, '</section>\n');
      break;
    }
    case 'container': A(pad, '<div', attrs(e, 'container'), '>\n', inner(), pad, '</div>\n'); break;
    case 'stack': A(pad, '<div', attrs(e, 'stack'), '>\n', inner(), pad, '</div>\n'); break;
    case 'grid': A(pad, '<div', attrs(e, 'grid'), '>\n', inner(), pad, '</div>\n'); break;
    case 'columns': A(pad, '<div', attrs(e, 'cols'), '>\n', inner(), pad, '</div>\n'); break;
    case 'card': {
      const coll = p.collections.find((x) => x.name.toLowerCase() === prop(e, 'collection').toLowerCase());
      if (!coll) { A(pad, '<article', attrs(e, 'card'), '>\n', inner(), pad, '</article>\n'); break; }
      for (const row of coll.rows) {
        A(pad, '<article', attrs(e, 'card'), '>\n');
        for (const f of coll.fields) if (f in row && row[f] != null && String(row[f]).trim()) A(pad, '  <p data-field="', H(f), '">', H(row[f]), '</p>\n');
        A(pad, '</article>\n');
      }
      break;
    }
    case 'form': A(pad, '<form method="post" action="', H(prop(e, 'action', '/api/submit')), '"', attrs(e, 'form stack'), '>\n', inner(), pad, '</form>\n'); break;
    case 'spacer': A(pad, '<div aria-hidden="true"', attrs(e, 'spacer'), '></div>\n'); break;
    case 'heading': { let lv = prop(e, 'level', '2'); if (!'1234'.includes(lv) || lv.length !== 1) lv = '2'; A(pad, '<h', lv, attrs(e, ''), '>', text(p, e, 'text'), '</h', lv, '>\n'); break; }
    case 'text': A(pad, '<p', attrs(e, ''), '>', text(p, e, 'text').split('\n').join('<br>'), '</p>\n'); break;
    case 'richtext': A(pad, '<div', attrs(e, 'rich'), '>\n', pad, '  ', cleanHtml(prop(e, 'html')), '\n', pad, '</div>\n'); break;
    case 'image': {
      const src = prop(e, 'src');
      if (src.length === 0) A(pad, '<div role="img" aria-label="', H(prop(e, 'alt')), '"', attrs(e, 'placeholder'), '></div>\n');
      else A(pad, '<img src="', H(src), '" alt="', H(prop(e, 'alt')), '" loading="lazy"', attrs(e, ''), '>\n');
      break;
    }
    case 'video': A(pad, '<video src="', H(prop(e, 'src')), '"', prop(e, 'controls') === 'true' ? ' controls' : '', ' preload="metadata"', attrs(e, ''), '></video>\n'); break;
    case 'icon': { const label = prop(e, 'label'); A(pad, '<span', label.length > 0 ? ' role="img" aria-label="' + H(label) + '"' : ' aria-hidden="true"', attrs(e, 'icon'), '>', H(prop(e, 'symbol')), '</span>\n'); break; }
    case 'button':
      if (prop(e, 'on-click') === 'copy-text' || prop(e, 'on-click') === 'toggle-next') A(pad, '<button type="button"', attrs(e, 'btn'), '>', text(p, e, 'text'), '</button>\n');
      else A(pad, '<a', href(e), attrs(e, 'btn'), '>', text(p, e, 'text'), '</a>\n');
      break;
    case 'link': A(pad, '<a', href(e), attrs(e, ''), '>', text(p, e, 'text'), '</a>\n'); break;
    case 'navbar': {
      A(pad, '<nav', attrs(e, 'nav'), ' aria-label="Main"><a class="brand" href="/">', H(prop(e, 'brand')), '</a><ul class="menu">');
      for (const it of lines(prop(e, 'items'), 2)) A('<li><a href="', H(it[1].length > 0 ? it[1] : '#'), '">', H(it[0]), '</a></li>');
      A('</ul></nav>\n'); break;
    }
    case 'menu': {
      A(pad, '<ul', attrs(e, 'menu'), '>');
      for (const it of lines(prop(e, 'items'), 2)) A('<li><a href="', H(it[1].length > 0 ? it[1] : '#'), '">', H(it[0]), '</a></li>');
      A('</ul>\n'); break;
    }
    case 'footer': {
      A(pad, '<footer', attrs(e, 'footer'), '><span>', H(prop(e, 'text')), '</span>');
      for (const it of lines(prop(e, 'items'), 2)) A('<a href="', H(it[1].length > 0 ? it[1] : '#'), '">', H(it[0]), '</a>');
      A('</footer>\n'); break;
    }
    case 'list': {
      const tag = prop(e, 'numbered') === 'true' ? 'ol' : 'ul';
      A(pad, '<', tag, attrs(e, ''), '>'); for (const it of lines(prop(e, 'items'), 1)) A('<li>', H(it[0]), '</li>'); A('</', tag, '>\n'); break;
    }
    case 'table': {
      const rows = lines(prop(e, 'rows'), 32);
      const first = prop(e, 'rows').replace(/\r/g, '').split('\n').find((l) => l.trim().length > 0);
      const n = rows.length === 0 ? 0 : Math.min(32, first.split('|').length);
      A(pad, '<div style="overflow-x:auto"><table', attrs(e, ''), '>');
      for (let r = 0; r < rows.length; r++) {
        A(r === 0 ? '<thead><tr>' : (r === 1 ? '<tbody><tr>' : '<tr>'));
        for (let c = 0; c < n; c++) A(r === 0 ? '<th scope="col">' : '<td>', H(rows[r][c]), r === 0 ? '</th>' : '</td>');
        A(r === 0 ? '</tr></thead>' : '</tr>');
      }
      if (rows.length > 1) A('</tbody>');
      A('</table></div>\n'); break;
    }
    case 'tabs': {
      const items = lines(prop(e, 'items'), 2);
      A(pad, '<div', attrs(e, 'tabs'), '><div role="tablist">');
      items.forEach((it, i) => A('<button type="button" role="tab" aria-selected="', i === 0 ? 'true' : 'false', '">', H(it[0]), '</button>'));
      A('</div>');
      items.forEach((it, i) => A('<div role="tabpanel"', i === 0 ? '' : ' hidden', '>', H(it[1]), '</div>'));
      A('</div>\n'); break;
    }
    case 'accordion': {
      A(pad, '<div', attrs(e, 'accordion'), '>');
      for (const it of lines(prop(e, 'items'), 2)) A('<details><summary>', H(it[0]), '</summary><p>', H(it[1]), '</p></details>');
      A('</div>\n'); break;
    }
    case 'carousel': {
      A(pad, '<div', attrs(e, 'carousel'), ' tabindex="0" aria-label="Slides">');
      for (const it of lines(prop(e, 'items'), 1)) A(/^(https?:|\/|\.\/).+\.(png|jpe?g|gif|webp|svg)$/i.test(it[0]) ? '<img src="' + H(it[0]) + '" alt="">' : '<div>' + H(it[0]) + '</div>');
      A('</div>\n'); break;
    }
    case 'gallery': {
      const cc = parseInt(prop(e, 'columns', '3'), 10);
      const cols = Number.isNaN(cc) || !/^\s*[+-]?\d+\s*$/.test(prop(e, 'columns', '3')) ? 3 : Math.max(1, Math.min(6, cc));
      A(pad, '<div', attrs(e, 'gallery'), ' style="grid-template-columns:repeat(', String(cols), ',minmax(0,1fr))">');
      for (const it of lines(prop(e, 'items'), 1)) A('<img src="', H(it[0]), '" alt="" loading="lazy">');
      A('</div>\n'); break;
    }
    case 'pricing': {
      A(pad, '<div', attrs(e, 'pricing'), '><h3>', H(prop(e, 'plan')), '</h3><p class="price">', H(prop(e, 'price')), '</p><ul>');
      for (const it of lines(prop(e, 'items'), 1)) A('<li>', H(it[0]), '</li>');
      A('</ul><a class="btn" style="background:var(--brand);color:#fff;padding:10px 20px;border-radius:999px" href="#">', H(prop(e, 'cta')), '</a></div>\n'); break;
    }
    case 'testimonial': A(pad, '<figure', attrs(e, ''), '><blockquote>', H(prop(e, 'quote')), '</blockquote><figcaption>', H(prop(e, 'who')), '</figcaption></figure>\n'); break;
    case 'input': {
      const k = prop(e, 'kind', 'text'), req = prop(e, 'required') === 'true' ? ' required' : '', ph = prop(e, 'placeholder');
      const phA = ph.length > 0 ? ' placeholder="' + H(ph) + '"' : '';
      A(pad, '<label', attrs(e, ''), '>', H(prop(e, 'label')),
        k === 'textarea' ? '<textarea name="' + H(prop(e, 'name')) + '"' + req + phA + '></textarea>' : '<input type="' + H(k) + '" name="' + H(prop(e, 'name')) + '"' + req + phA + '>',
        '</label>\n'); break;
    }
    case 'select': {
      A(pad, '<label', attrs(e, ''), '>', H(prop(e, 'label')), '<select name="', H(prop(e, 'name')), '">');
      for (const it of lines(prop(e, 'items'), 1)) A('<option>', H(it[0]), '</option>');
      A('</select></label>\n'); break;
    }
    case 'checkbox': A(pad, '<label', attrs(e, 'inline'), '><input type="checkbox" name="', H(prop(e, 'name')), '">', H(prop(e, 'label')), '</label>\n'); break;
    case 'switch': A(pad, '<label', attrs(e, 'inline'), '><input type="checkbox" role="switch" name="', H(prop(e, 'name')), '">', H(prop(e, 'label')), '</label>\n'); break;
    case 'submit': A(pad, '<button type="submit"', attrs(e, 'btn'), '>', H(prop(e, 'text')), '</button>\n'); break;
    case 'chart': {
      const pts = lines(prop(e, 'data'), 2).map((x) => [x[0], /^\s*[+-]?(\d+\.?\d*|\.\d+)([eE][+-]?\d+)?\s*$/.test(x[1]) ? parseFloat(x[1]) : 0]);
      const max = pts.length === 0 ? 1 : Math.max(1e-9, ...pts.map((x) => x[1]));
      A(pad, '<div', attrs(e, 'chart'), ' role="img" aria-label="', H(pts.map((x) => x[0] + ' ' + invariant(x[1])).join(', ')), '">');
      for (const pt of pts) A('<span style="height:', oneDecimal(pt[1] / max * 100), '%"><b>', H(pt[0]), '</b></span>');
      A('</div>\n'); break;
    }
    case 'map': {
      const place = prop(e, 'place');
      A(pad, '<a', attrs(e, 'map'), ' href="https://www.openstreetmap.org/search?query=', urlEncode(place), '" target="_blank" rel="noopener">', H(place.length > 0 ? 'Open ' + place + ' on the map' : 'Open the map'), '</a>\n'); break;
    }
    case 'embed': A(pad, '<div', attrs(e, 'embed'), '>\n', pad, '  ', cleanHtml(prop(e, 'html')), '\n', pad, '</div>\n'); break;
    default: A(pad, '<div', attrs(e, ''), '>\n', inner(), pad, '</div>\n');
  }
}

const CSS_VALUE = /^[^{}<>;]*$/;

function elementCss(e, css, sel) {
  const decls = (kv, prefix) => {
    let sb = '';
    for (const [key, value] of Object.entries(kv)) {
      const has = key.includes(':');
      if (prefix == null ? has : !key.startsWith(prefix + ':')) continue;
      const name = prefix == null ? key : key.slice(prefix.length + 1);
      if (!/^[a-z-]+$/.test(name) || value == null || !String(value).trim() || !CSS_VALUE.test(value)) continue;
      sb += name + ':' + String(value).trim() + ';';
    }
    return sb;
  };
  let base = decls(e.style, null);
  if (e.type === 'stack') base = 'flex-direction:' + (prop(e, 'direction') === 'row' ? 'row' : 'column') + ';' + (prop(e, 'wrap') === 'true' ? 'flex-wrap:wrap;' : '') + base;
  if (e.type === 'grid' || e.type === 'columns') {
    const raw = prop(e, 'columns', e.type === 'grid' ? '3' : '2');
    const c = parseInt(raw, 10);
    const n = /^\s*[+-]?\d+\s*$/.test(raw) && !Number.isNaN(c) ? Math.max(1, Math.min(12, c)) : 2;
    base = 'grid-template-columns:repeat(' + n + ',minmax(0,1fr));' + base;
  }
  if (e.type === 'form') base = 'flex-direction:column;' + base;
  if (e.type === 'image' && prop(e, 'src').length === 0) base = 'min-height:160px;background:linear-gradient(135deg,#E9C9A1,#C27E4A);' + base;
  const custom = prop(e, 'css');
  if (custom.length > 0 && !custom.includes('{') && !custom.includes('}') && !custom.includes('<')) base += custom.trim().replace(/;+$/, '') + ';';
  if (base.length > 0) css.push(sel + '{' + base + '}\n');
  const hover = decls(e.style, 'hover'); if (hover.length > 0) css.push(sel + ':hover{' + hover + '}\n');
  const focus = decls(e.style, 'focus'); if (focus.length > 0) css.push(sel + ':focus-visible{' + focus + '}\n');
  for (const bp of [BP.tablet, BP.phone]) {
    if (e.overrides[bp]) { const d = decls(e.overrides[bp], null); if (d.length > 0) css.push('@media ' + bpMedia(bp) + '{' + sel + '{' + d + '}}\n'); }
  }
}

/** Every file of the generated project, by path. */
export function generate(p) {
  const files = {};
  const css = [baseCss(p)];
  for (const page of p.pages) {
    const body = [];
    for (const e of page.root.children) render(p, e, body, css, 2);
    const file = pageFile(page);
    files['public/' + file] = pageHtml(p, page, body.join(''), (file.match(/\//g) || []).length);
    elementCss(page.root, css, 'body');
  }
  files['public/site.css'] = css.join('');
  files['public/site.js'] = SITE_JS;
  files['public/health'] = 'ok\n';
  files.Dockerfile = dockerfile();
  files['compose.yaml'] = compose(p);
  files['site.project.json'] = toJson(p);
  files['README.md'] = '# ' + p.title + '\n\nBuilt with the Monitoring Tools web studio, version ' + p.version + '.\n\n' +
    'Run it with `docker compose up -d --build`, then open http://localhost:' + p.port + '/.\n';
  return files;
}
