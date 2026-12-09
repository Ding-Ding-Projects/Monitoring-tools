import { execFile } from 'node:child_process';
import fs from 'node:fs/promises';
import { existsSync } from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { promisify } from 'node:util';
import { esc } from './markdown.mjs';

const run = promisify(execFile);
const printStyle = new URL('./documentation-pdf.css', import.meta.url);

function browserExecutable() {
  const configured = process.env.SITE_PDF_BROWSER;
  if (configured) {
    if (!path.isAbsolute(configured) || !existsSync(configured)) throw new Error('SITE_PDF_BROWSER must point to an installed Chromium executable');
    return configured;
  }
  const windowsFolders = [process.env['ProgramFiles(x86)'], process.env.ProgramFiles, process.env.LOCALAPPDATA].filter(Boolean);
  const candidates = process.platform === 'win32'
    ? ['Google/Chrome/Application/chrome.exe', 'Microsoft/Edge/Application/msedge.exe'].flatMap((name) => windowsFolders.map((folder) => path.join(folder, name)))
    : ['/usr/bin/google-chrome', '/usr/bin/chromium', '/usr/bin/chromium-browser', '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome'];
  const found = candidates.find(existsSync);
  if (!found) throw new Error('Documentation printing needs Chrome, Chromium or Edge. Set SITE_PDF_BROWSER to its executable if installed elsewhere.');
  return found;
}

function rewriteArticle(doc, ids, siteDir, siteBase) {
  const id = ids.get(doc.page);
  const base = path.posix.dirname(doc.page);
  return doc.html.replace(/\b(id|href|src)="([^"]*)"/g, (attribute, name, value) => {
    if (name === 'id') return `id="${id}-${value}"`;
    if (name === 'href' && value.startsWith('#')) return `href="#${id}-${value.slice(1)}"`;
    if (/^[a-z][a-z\d+.-]*:|^\/\//i.test(value)) {
      if (name === 'src') throw new Error(`Cannot include a remote image in the offline PDF (${doc.repo})`);
      return attribute;
    }
    const [file, heading] = value.split('#');
    const target = path.posix.normalize(path.posix.join(base, file));
    if (name === 'src') {
      const image = path.resolve(siteDir, target);
      const relative = path.relative(siteDir, image);
      if (!relative || relative.startsWith(`..${path.sep}`) || path.isAbsolute(relative) || !existsSync(image)) {
        throw new Error(`Missing local documentation image (${doc.repo}): ${value}`);
      }
      return `src="${esc(pathToFileURL(image).href)}"`;
    }
    const section = ids.get(target);
    if (section) return `href="#${section}${heading ? `-${heading}` : ''}"`;
    return `href="${esc(new URL(target, siteBase).href)}"`;
  }).replace(/(<img\s[^>]*?) loading="lazy"/g, '$1');
}

function renderBook({ title, version, categories, docs, siteDir, siteBase, style }) {
  const order = new Map(docs.map((doc) => [doc.page, doc]));
  const sections = categories.map((category) => ({
    name: category.label,
    docs: [order.get(category.page), ...category.articles].filter(Boolean),
  }));
  const entries = sections.flatMap((section) => section.docs);
  const ids = new Map(entries.map((doc, index) => [doc.page, `article-${index + 1}`]));
  if (ids.size !== docs.length || entries.length !== docs.length) throw new Error('PDF content does not match the documentation and wiki inventory');
  const fontSheet = pathToFileURL(path.join(siteDir, 'fonts', 'fonts.css')).href;
  const contents = sections.map((section) => `<section class="toc-group"><h2>${esc(section.name)}</h2><ul>${section.docs.map((doc) =>
    `<li><a href="#${ids.get(doc.page)}">${esc(doc.title)}</a></li>`).join('')}</ul></section>`).join('\n');
  const articles = entries.map((doc) => `<article id="${ids.get(doc.page)}" class="chapter">
<header><p>${esc(doc.category.label)}</p><h2>${esc(doc.title)}</h2></header>
${rewriteArticle(doc, ids, siteDir, siteBase)}
<p class="return"><a href="#contents">Back to contents</a></p>
</article>`).join('\n');
  return `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><title>${esc(title)} guide</title>
<link rel="stylesheet" href="${esc(fontSheet)}"><style>${style}</style></head><body>
<header class="cover"><h1>${esc(title)}</h1><p>Documentation and wiki</p>${version ? `<p class="version">Version ${esc(version)}</p>` : ''}</header>
<nav aria-labelledby="contents"><h2 id="contents">Contents</h2>${contents}</nav>
<main>${articles}</main>
</body></html>`;
}

export async function writeDocumentationPdf({ file, siteDir, siteBase, categories, docs, title, version }) {
  const browser = browserExecutable();
  const temp = await fs.mkdtemp(path.join(await fs.realpath(os.tmpdir()), 'monitoring-tools-guide-'));
  try {
    const input = path.join(temp, 'guide.html');
    const output = path.join(temp, 'guide.pdf');
    const style = await fs.readFile(fileURLToPath(printStyle), 'utf8');
    await fs.writeFile(input, renderBook({ title, version, categories, docs, siteDir, siteBase, style }), 'utf8');
    const { stderr } = await run(browser, [
      '--headless', '--disable-gpu', '--no-first-run', '--no-default-browser-check', '--disable-background-networking',
      '--allow-file-access-from-files', '--no-pdf-header-footer', `--user-data-dir=${path.join(temp, 'profile')}`,
      `--print-to-pdf=${output}`, pathToFileURL(input).href,
    ], { windowsHide: true, timeout: 120_000, maxBuffer: 1024 * 1024 });
    if (!existsSync(output)) throw new Error(`The browser exited without a PDF${stderr ? `: ${stderr.trim().split(/\r?\n/).slice(-4).join('\n')}` : ''}`);
    const pdf = await fs.readFile(output);
    if (pdf.length < 1024 || pdf.toString('ascii', 0, 5) !== '%PDF-') throw new Error('The browser did not write a usable PDF');
    await fs.mkdir(path.dirname(file), { recursive: true });
    await fs.copyFile(output, file);
    console.log(`[site] printed ${docs.length} documentation and wiki entries to ${path.basename(file)}`);
  } finally {
    await fs.rm(temp, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 });
  }
}
