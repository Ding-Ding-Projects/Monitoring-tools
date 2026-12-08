'use strict';
// Monitoring Tools' bridge to the Installer Studio engine installed on this computer.
// Run by Installer Studio's own executable with ELECTRON_RUN_AS_NODE=1:
//   InstallerStudio.exe installer-bridge.js <app root> <operation> [arguments...]
// It loads the engine's own modules from <app root> and prints one JSON object per line:
//   {"type":"log"|"progress"|"build"|"result"|"error", ...}
// Nothing here builds, reads or writes a project by itself: every step is the engine's.
const path = require('path');

const [root, op, ...args] = process.argv.slice(2);
const core = (m) => require(path.join(root, 'src', 'core', m));
const out = (o) => process.stdout.write(JSON.stringify(o) + '\n');
const readStdin = () => new Promise((resolve) => {
  let s = '';
  process.stdin.setEncoding('utf8');
  process.stdin.on('data', (d) => { s += d; });
  process.stdin.on('end', () => resolve(s));
});

async function main() {
  switch (op) {
    case 'version':
      out({ type: 'result', version: require(path.join(root, 'package.json')).version });
      return;
    case 'languages':
      out({ type: 'result', languages: core('languages').LANGS.map((l) => ({ id: l.id, name: l.name })) });
      return;
    case 'tools':
      out({ type: 'result', catalog: core('tools').catalog() });
      return;
    case 'acquire': {
      const tools = core('tools');
      await tools.acquire(args.length ? args : undefined, (l) => out({ type: 'log', line: String(l) }),
        (p) => out({ type: 'progress', file: p.file, got: p.got, total: p.total || 0 }));
      out({ type: 'result', catalog: tools.catalog() });
      return;
    }
    case 'load': {
      const project = core('project');
      const p = project.load(args[0]);
      out({ type: 'result', project: p, errors: project.validate(p) });
      return;
    }
    case 'save': {
      const project = core('project');
      const p = project.save(args[0], JSON.parse(await readStdin()));
      out({ type: 'result', project: p, errors: project.validate(p) });
      return;
    }
    case 'new': {
      // A new project from the engine's own defaults, with the fields given on standard input.
      const project = core('project');
      const p = Object.assign(project.defaults(), JSON.parse(await readStdin()));
      out({ type: 'result', project: project.save(args[0], p) });
      return;
    }
    case 'guess':
      out({ type: 'result', mainExe: core('convert').guessMainExe(args[0], args[1] || '') });
      return;
    case 'expand': {
      const project = core('project');
      const p = project.load(args[0]);
      const files = project.expandPayload(path.dirname(path.resolve(args[0])), p.payload);
      out({ type: 'result', files: files.map((f) => ({ rel: f.rel, size: f.size })) });
      return;
    }
    case 'build': {
      const { buildProject } = core('build');
      const targets = args[1] ? args[1].split(',') : undefined;
      const r = await buildProject(args[0], {
        targets,
        onEvent: (e) => { const { type, ...rest } = e; out(Object.assign({ type: 'build', kind: type }, rest)); },
      });
      out({ type: 'result', results: r.results, outDir: r.outDir, files: r.files });
      return;
    }
    case 'test': {
      const { testProject } = core('install-test');
      const r = await testProject(args[0], { onEvent: (e) => out({ type: 'log', target: e.target || '', line: String(e.line || e.type || '') }) });
      out({ type: 'result', results: r });
      return;
    }
    case 'convert': {
      const { convert } = core('convert');
      const r = await convert(args[0], args[1], { capture: args[2] === 'capture', log: (l) => out({ type: 'log', line: String(l) }) });
      out({
        type: 'result', projectFile: r.projectFile,
        report: { read: r.report.read, notRead: r.report.notRead, files: r.report.files.length, method: r.report.method, formatLabel: r.report.formatLabel, sourceSha256: r.report.sourceSha256 },
      });
      return;
    }
    case 'scripts': {
      const { generateAll } = core('build');
      const g = await generateAll(args[0], core('project').load(args[0]));
      out({ type: 'result', scripts: Object.values(g.scripts).map((s) => s.path) });
      return;
    }
    default:
      throw new Error('Unknown operation: ' + op);
  }
}

main().catch((e) => { out({ type: 'error', error: e && e.message ? e.message : String(e) }); process.exitCode = 1; });
