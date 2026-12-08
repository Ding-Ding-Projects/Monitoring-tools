// Checks that the project site's web studio (site/src/studio) generates exactly the files the app's web studio does.
//   node scripts/studio-parity.mjs <folder>
// <folder> holds what the app's self-test wrote: one subfolder per project, each with project.json and files/ (the app's
// generated output). Every file except site.project.json (the same project, serialised by a different JSON writer) must
// match byte for byte.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const { generate } = await import(pathToFileURL(path.join(root, 'site/src/studio/generator.js')).href);
const { fromJson } = await import(pathToFileURL(path.join(root, 'site/src/studio/model.js')).href);

const dir = path.resolve(process.argv[2] || 'webstudio/parity');
if (!fs.existsSync(dir)) { console.error(`[parity] ${dir} does not exist: the app's self-test did not write its projects`); process.exit(1); }
let checked = 0; const problems = [];
const walk = (d, base = d) => fs.readdirSync(d, { withFileTypes: true }).flatMap((e) => e.isDirectory() ? walk(path.join(d, e.name), base) : [path.relative(base, path.join(d, e.name)).replace(/\\/g, '/')]);
for (const name of fs.readdirSync(dir).sort()) {
  const proj = path.join(dir, name, 'project.json');
  if (!fs.existsSync(proj)) continue;
  const files = generate(fromJson(fs.readFileSync(proj, 'utf8')));
  const appFiles = walk(path.join(dir, name, 'files'));
  for (const f of new Set([...Object.keys(files), ...appFiles])) {
    if (f === 'site.project.json') continue;
    const mine = files[f];
    const theirs = appFiles.includes(f) ? fs.readFileSync(path.join(dir, name, 'files', f), 'utf8') : undefined;
    checked++;
    if (mine === undefined) { problems.push(`${name}: the page does not write ${f}`); continue; }
    if (theirs === undefined) { problems.push(`${name}: the app does not write ${f}`); continue; }
    if (mine !== theirs) {
      let i = 0; while (i < mine.length && mine[i] === theirs[i]) i++;
      problems.push(`${name}: ${f} differs at character ${i}\n    app:  ${JSON.stringify(theirs.slice(Math.max(0, i - 60), i + 80))}\n    page: ${JSON.stringify(mine.slice(Math.max(0, i - 60), i + 80))}`);
    }
  }
}
if (checked === 0) { console.error('[parity] no projects were found'); process.exit(1); }
if (problems.length) { console.error(`[parity] ${problems.length} of ${checked} files differ:\n  ` + problems.join('\n  ')); process.exit(1); }
console.log(`[parity] the page and the app wrote the same ${checked} files`);
