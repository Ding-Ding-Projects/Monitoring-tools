using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using MonitoringTools.Core;
using MonitoringTools.Core.Installers;
using MonitoringTools.UI.Installers;

namespace MonitoringTools.UI
{
    public static partial class SelfTest
    {
        /// <summary>
        /// The installer builder against a stand-in engine: a few small modules with the same names and shapes as Installer
        /// Studio's own, run by node through the real bridge. They prove the link between the app and the engine (finding it,
        /// the bridge, saving, building, the install test and converting) without the real engine, which is not on the build
        /// machine. Each would turn red if the app stopped saving through the engine, kept fields it does not edit from
        /// surviving, built a target whose toolchain is missing, hid a failed build, or claimed a signature.
        /// </summary>
        private static async Task InstallerBuilderChecksAsync(string dir)
        {
            var scratch = Path.Combine(dir, "installer-builder");
            Directory.CreateDirectory(scratch);

            Check("installer builder: the bridge ships inside the app and is written once per build", () =>
            {
                var a = InstallerEngine.BridgeFile();
                var b = InstallerEngine.BridgeFile();
                if (a != b || !File.Exists(a)) return "the bridge was not written, or written twice";
                var text = File.ReadAllText(a);
                foreach (var op in new[] { "'load'", "'save'", "'build'", "'test'", "'convert'", "'acquire'", "'tools'" }) if (!text.Contains(op)) return "the bridge lacks " + op;
                return null;
            });

            Check("installer builder: finds the engine behind Installer Studio's own install, and refuses anything else", () =>
            {
                var root = Path.Combine(scratch, "InstallerStudioApp");
                var app = Path.Combine(root, "app-1.4.2");
                Directory.CreateDirectory(Path.Combine(app, "resources"));
                File.WriteAllText(Path.Combine(app, "resources", "app.asar"), "");
                File.WriteAllText(Path.Combine(app, "InstallerStudio.exe"), "");
                File.WriteAllText(Path.Combine(root, "InstallerStudio.exe"), "");
                var viaStub = InstallerEngine.FromExe(Path.Combine(root, "InstallerStudio.exe"), "test");
                if (viaStub == null) return "the Squirrel stub was not followed to its app folder";
                if (viaStub.Version != "1.4.2") return "version " + viaStub.Version;
                if (!viaStub.AppRoot.EndsWith("app.asar", StringComparison.OrdinalIgnoreCase)) return "app root " + viaStub.AppRoot;
                var other = Path.Combine(scratch, "other"); Directory.CreateDirectory(other);
                File.WriteAllText(Path.Combine(other, "notepad.exe"), "");
                if (InstallerEngine.FromExe(Path.Combine(other, "notepad.exe"), "test") != null) return "accepted a program that is not Installer Studio";
                if (InstallerEngine.FromExe(Path.Combine(scratch, "missing.exe"), "test") != null) return "accepted a missing file";
                return null;
            });

            var node = FindOnPath("node.exe");
            if (node == null)
            {
                Check("installer builder: the stand-in engine runs", () => "node was not found on PATH, so the stand-in engine cannot run here");
                return;
            }
            var engineRoot = WriteStandInEngine(Path.Combine(scratch, "engine"));
            var fake = new InstallerEngineInfo(Path.Combine(scratch, "InstallerStudio.exe"), engineRoot, "9.9.9", "test");
            var realHost = InstallerEngine.HostOverride; var realFind = InstallerEngine.FindOverride;
            InstallerEngine.HostOverride = _ => node;
            InstallerEngine.FindOverride = () => fake;
            var realLast = Settings.Current.InstallerLastProject;
            try
            {
                var payload = Path.Combine(scratch, "app"); Directory.CreateDirectory(payload);
                File.WriteAllText(Path.Combine(payload, "Harbour.exe"), "x");
                string file = null;

                await CheckAsync("installer builder: a project made from a folder is the engine's, with the folder as its payload", async () =>
                {
                    file = await InstallerProjects.NewFromFolderAsync(fake, payload);
                    if (!File.Exists(file)) return "no project file";
                    var (p, errors) = await InstallerProjects.LoadAsync(fake, file);
                    if (InstallerProjects.Str(p, "mainExe") != "Harbour.exe") return "main program " + InstallerProjects.Str(p, "mainExe");
                    if ((p["payload"] as JsonArray)?.Count != 1) return "payload";
                    if (errors.Count != 0) return "errors: " + string.Join("; ", errors);
                    if (!InstallerProjects.Recent().Contains(Path.GetFullPath(file))) return "not remembered";
                    return null;
                });

                await CheckAsync("installer builder: saving keeps what this app does not edit and reports the engine's own errors", async () =>
                {
                    var (p, _) = await InstallerProjects.LoadAsync(fake, file);
                    p["customPages"] = new JsonArray(new JsonObject { ["title"] = "Licence key", ["controls"] = new JsonArray() });
                    p["version"] = "not a version";
                    var (saved, errors) = await InstallerProjects.SaveAsync(fake, file, p);
                    if (!errors.Any(e => e.Contains("Version"))) return "the engine's version error did not come back";
                    var (again, _) = await InstallerProjects.LoadAsync(fake, file);
                    if ((again["customPages"] as JsonArray)?.Count != 1) return "the custom page was dropped";
                    again["version"] = "2.4.0";
                    await InstallerProjects.SaveAsync(fake, file, again);
                    return null;
                });

                await CheckAsync("installer builder: the window builds only targets whose toolchain is ready, shows a failed build and marks outputs unsigned", async () =>
                {
                    var w = InstallerBuilderWindow.Open();
                    try
                    {
                        await Task.WhenAny(w.Ready.Task, Task.Delay(30000));
                        if (w.Engine == null) return "the window did not find the stand-in engine";
                        await w.OpenProject(file, "project");
                        var wix = InstallerProjects.Targets.First(t => t.Id == "wix");
                        if (w.Blocked(wix) == null) return "WiX, whose toolchain is missing, was not blocked";
                        var targets = (JsonObject)w.Project["targets"]; targets["wix"] = true; targets["nsis"] = true; targets["inno"] = true;
                        await w.SaveNow();
                        await w.BuildTargets(null);
                        if (w.Outputs.Any(o => o.Target == "wix")) return "WiX was built although its toolchain is missing";
                        var inno = w.Outputs.FirstOrDefault(o => o.Target == "inno");
                        var nsis = w.Outputs.FirstOrDefault(o => o.Target == "nsis");
                        if (inno == null || !inno.Ok || !File.Exists(inno.File) || inno.Sha256.Length != 64) return "the Inno Setup output is missing or has no SHA-256";
                        if (inno.Signed) return "an unsigned output claimed a signature";
                        if (nsis == null || nsis.Ok || !nsis.Error.Contains("line 212")) return "the failed NSIS build was not shown with the compiler's words";
                        return null;
                    }
                    finally { w.Close(); }
                });

                await CheckAsync("installer builder: a conversion names what it could not carry over, and asks before installing to capture", async () =>
                {
                    var msi = Path.Combine(scratch, "Legacy.msi"); File.WriteAllText(msi, "x");
                    var (pf, report) = await InstallerProjects.ConvertAsync(fake, msi, false, null);
                    if (!File.Exists(pf)) return "no project from the conversion";
                    if (report.GetProperty("notRead").GetArrayLength() == 0) return "nothing listed as not carried over";
                    var inno7 = Path.Combine(scratch, "Setup7.inno.exe"); File.WriteAllText(inno7, "x");
                    try { await InstallerProjects.ConvertAsync(fake, inno7, false, null); return "an installer that needs capturing was read without asking"; }
                    catch (InstallerEngineException ex) when (ex.Message.Contains("capture")) { }
                    return null;
                });

                await CheckAsync("installer builder: the install test reports each target with the engine's words", async () =>
                {
                    var r = await InstallerEngine.RunAsync(fake, "test", new[] { file });
                    var first = r.GetProperty("results")[0];
                    if (first.GetProperty("target").GetString() != "inno" || !first.GetProperty("ok").GetBoolean()) return "result " + first;
                    return null;
                });
            }
            finally
            {
                InstallerEngine.HostOverride = realHost; InstallerEngine.FindOverride = realFind;
                Settings.Current.InstallerLastProject = realLast;
            }

            await CheckAsync("installer builder: without the engine the window says so instead of showing anything else", async () =>
            {
                InstallerEngine.FindOverride = () => null;
                try
                {
                    var w = InstallerBuilderWindow.Open();
                    try
                    {
                        await Task.WhenAny(w.Ready.Task, Task.Delay(30000));
                        if (w.Engine != null) return "an engine was found where there is none";
                        var texts = Descend<System.Windows.Controls.TextBlock>(w).Select(t => t.Text ?? "").ToList();
                        if (!texts.Any(t => t.Contains("not installed") || t.Contains("未裝"))) return "the window did not say Installer Studio is not installed";
                        var offered = Descend<System.Windows.Controls.Button>(w).Where(b => b.IsEnabled).Select(ButtonText).Where(t => t.StartsWith("New from") || t.StartsWith("Convert") || t.StartsWith("Open a project")).ToList();
                        if (offered.Count > 0) return "project actions were offered without an engine: " + string.Join(", ", offered);
                        if (!Descend<System.Windows.Controls.Button>(w).Any(b => ButtonText(b).StartsWith("Choose InstallerStudio.exe"))) return "no way to point at a copy elsewhere";
                        return null;
                    }
                    finally { w.Close(); }
                }
                finally { InstallerEngine.FindOverride = realFind; }
            });
        }

        private static string ButtonText(System.Windows.Controls.Button b) =>
            b.Content as string ?? Descend<System.Windows.Controls.TextBlock>(b).Select(t => t.Text).FirstOrDefault(t => !string.IsNullOrEmpty(t)) ?? "";

        internal static string FindOnPath(string exe)
        {
            foreach (var d in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
            {
                try { var p = Path.Combine(d.Trim('"'), exe); if (File.Exists(p)) return p; } catch (ArgumentException) { }
            }
            return null;
        }

        /// <summary>Writes the stand-in engine: modules with Installer Studio's names and shapes, and nothing else.</summary>
        internal static string WriteStandInEngine(string root)
        {
            var core = Path.Combine(root, "src", "core");
            Directory.CreateDirectory(core);
            File.WriteAllText(Path.Combine(root, "package.json"), "{\"name\":\"installer-studio\",\"version\":\"9.9.9\"}");
            File.WriteAllText(Path.Combine(core, "project.js"), @"'use strict';
const fs = require('fs'), path = require('path');
const TARGETS = ['inno', 'nsis', 'wix', 'sfx', 'zip', 'squirrel'];
function defaults() { return { schema: 1, name: 'My App', version: '1.0.0', publisher: 'P', appId: '11111111-2222-4333-8444-555555555555', mainExe: '', scope: 'user', payload: [], targets: { inno: true, nsis: false, wix: false, sfx: false, zip: false, squirrel: false }, sign: { enabled: false, mode: 'store' }, customPages: [], output: 'out' }; }
function normalize(p) { return Object.assign(defaults(), p); }
function validate(p) { const e = []; if (!/^\d+(\.\d+){0,3}$/.test(p.version)) e.push('Version must look like 1.2.3'); if (!p.payload.length) e.push('Add at least one file or folder to the payload'); return e; }
function load(f) { return normalize(JSON.parse(fs.readFileSync(f, 'utf8'))); }
function save(f, p) { const n = normalize(p); fs.mkdirSync(path.dirname(path.resolve(f)), { recursive: true }); fs.writeFileSync(f, JSON.stringify(n, null, 2)); return n; }
function expandPayload(dir, payload) { return payload.map((e) => ({ abs: e.source, rel: path.basename(e.source) + (fs.statSync(path.resolve(dir, e.source)).isDirectory() ? '\\Harbour.exe' : ''), size: 1 })); }
module.exports = { TARGETS, defaults, normalize, validate, load, save, expandPayload };
");
            File.WriteAllText(Path.Combine(core, "tools.js"), @"'use strict';
const row = (id, name, ready) => ({ id, group: 'build', name, purpose: 'Stand-in', step: id, ready, path: null, version: '1.0', sources: [{ file: id + '.zip', host: 'example.invalid', url: '', sha256: 'a'.repeat(64), downloaded: 0 }] });
function catalog() { return [row('inno', 'Inno Setup', true), row('nsis', 'NSIS', true), row('wix', 'WiX Toolset', false), row('sevenzip', '7-Zip', true), row('squirrel', 'Squirrel.Windows', false)]; }
async function acquire(which, log, progress) { progress({ file: 'wix.zip', got: 50, total: 100 }); log('Installing WiX for this user'); }
module.exports = { catalog, acquire };
");
            File.WriteAllText(Path.Combine(core, "languages.js"), "module.exports = { LANGS: [{ id: 'en', name: 'English' }, { id: 'fr', name: 'French' }] };\n");
            File.WriteAllText(Path.Combine(core, "build.js"), @"'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const project = require('./project');
const LABELS = { inno: 'Inno Setup', nsis: 'NSIS', wix: 'WiX MSI', sfx: '7-Zip self-extractor', zip: 'Portable zip', squirrel: 'Squirrel.Windows' };
async function buildProject(file, opts) {
  const p = project.load(file), out = path.join(path.dirname(file), 'out'); fs.mkdirSync(out, { recursive: true });
  const results = [];
  for (const t of (opts.targets || project.TARGETS)) {
    if (!p.targets[t]) continue;
    opts.onEvent({ type: 'start', target: t, label: LABELS[t] });
    opts.onEvent({ type: 'log', target: t, line: 'compiling ' + t });
    if (t === 'nsis') { const r = { target: t, label: LABELS[t], ok: false, error: 'Error in script on line 212 -- aborting creation process', ms: 3 }; results.push(r); opts.onEvent(Object.assign({ type: 'fail' }, r)); continue; }
    const output = path.join(out, p.name.replace(/[^A-Za-z0-9]/g, '') + '-' + p.version + '-' + t + '.exe');
    fs.writeFileSync(output, 'built ' + t);
    const r = { target: t, label: LABELS[t], ok: true, output, size: fs.statSync(output).size, sha256: crypto.createHash('sha256').update(fs.readFileSync(output)).digest('hex'), signed: false, ms: 5 };
    results.push(r); opts.onEvent(Object.assign({ type: 'done' }, r));
  }
  return { results, outDir: out, files: 1 };
}
async function generateAll(file) { const s = path.join(path.dirname(file), 'out', 'App.iss'); fs.mkdirSync(path.dirname(s), { recursive: true }); fs.writeFileSync(s, '; stand-in'); return { scripts: { inno: { path: s } } }; }
module.exports = { buildProject, generateAll, LABELS };
");
            File.WriteAllText(Path.Combine(core, "install-test.js"), @"'use strict';
async function testProject(file, opts) { opts.onEvent({ target: 'inno', line: 'installing for this user' }); return [{ target: 'inno', ok: true, detail: 'Files, PATH, registry and the Apps list; uninstall left nothing' }]; }
module.exports = { testProject };
");
            File.WriteAllText(Path.Combine(core, "convert.js"), @"'use strict';
const fs = require('fs'), path = require('path');
const project = require('./project');
function guessMainExe(dir) { const f = fs.readdirSync(dir).find((x) => /\.exe$/i.test(x)); return f || ''; }
async function convert(file, outRoot, opts) {
  if (!opts.capture && /\.inno\.exe$/i.test(file)) throw new Error('Inno Setup 7 is newer than innoextract reads: use the capture route');
  opts.log('Detected: Windows Installer (MSI)');
  const out = path.join(outRoot, 'Legacy'); fs.mkdirSync(path.join(out, 'payload'), { recursive: true });
  fs.writeFileSync(path.join(out, 'payload', 'Legacy.exe'), 'x');
  const projectFile = path.join(out, 'Legacy.isproj.json');
  project.save(projectFile, { name: 'Legacy', version: '3.1.0', payload: [{ source: 'payload', dest: '' }], mainExe: 'Legacy.exe' });
  return { projectFile, report: { read: ['Name, version and publisher'], notRead: ['2 custom actions'], files: [{}], method: 'stand-in', formatLabel: 'MSI', sourceSha256: 'b'.repeat(64) } };
}
module.exports = { guessMainExe, convert };
");
            return root;
        }
    }
}
