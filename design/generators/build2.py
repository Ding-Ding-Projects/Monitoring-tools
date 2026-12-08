import sys, os, shutil, json
sys.path.insert(0, os.path.dirname(__file__))
import inst, vm
from build import Check
cv = '/home/claude/canvas/project'
boards = [
    (inst.build_engine, 'installer-builder', 'Engine', 'ibEngine', 'ib-engine', 'Installer builder: the engine and toolchains', 900,
     '1 · Installer builder: Installer Studio’s own engine, found on this computer, and its pinned toolchains',
     'Monitoring Tools is a full front end to the Installer Studio installed here: nothing private goes into its public releases. Missing engine and missing toolchains each say exactly why and what fixes it.'),
    (inst.build_project, 'installer-builder', 'Project', 'ibProject', 'ib-project', 'Installer builder: the project', 900,
     '2 · Installer builder: one project, six tabs, saved through the engine’s project model',
     'Every edit is saved by Installer Studio’s project model, so the same project opens in Installer Studio unchanged. Custom page layouts open in Installer Studio and the button says so.'),
    (inst.build_build, 'installer-builder', 'Build', 'ibBuild', 'ib-build', 'Installer builder: build, install test and convert', 1000,
     '3 · Installer builder: live compiler log, outputs with SHA-256, the install test and conversion reports',
     'States: done, building, failed (the compiler’s last lines are always shown) and converted (what was read and what was not carried over).'),
    (vm.build_machines, 'test-machines', 'Machines', 'dcMachines', 'dc-machines', 'Test machine manager: the machines', 900,
     '1 · Test machine manager: every Test machine with power, address, network and clean point',
     'Runs the installed dcc tooling; VMware Workstation first, VirtualBox fallback. The user’s own Windows sign-in, administrator prompt and power are never touched. Remove takes the super confirmation.'),
    (vm.build_create, 'test-machines', 'Create', 'dcCreate', 'dc-create', 'Test machine manager: create, install test, fresh build and runner', 900,
     '2 · Test machine manager: create unattended, install test from the clean point, fresh build, private runner',
     'A typed guest password or a runner registration token goes to the tooling once on standard input and is never saved. runners serve private repositories only.'),
]
canvas = json.load(open(cv + '/canvas.json'))
pages = {p['id'] for p in canvas['pages']}
for build, folder, name, cid, pid, pname, h, title, note in boards:
    repo = '../' + folder
    os.makedirs(repo + '/fonts', exist_ok=True)
    for fonts, path in [('repo', f'{repo}/{name}.dc.html'), ('blob', f'{cv}/{cid}.dc.html')]:
        html = build(fonts)
        if fonts == 'blob':
            html = html.replace('Test machines: throwaway Windows 11 virtual machines', 'Test machine manager: throwaway Windows 11 machines', 1).replace('<h1>Test machines: create', '<h1>Test machine manager: create', 1)
        c = Check(); c.feed(html)
        if c.err or c.stack: print(name, 'ERR', c.err[:5], c.stack[:5])
        open(path, 'w', encoding='utf-8').write(html)
    if pid not in pages:
        canvas['pages'].append({'id': pid, 'name': pname}); pages.add(pid)
    canvas['boards'][cid + '.dc.html'] = {'x': 0, 'y': 0, 'w': 1440, 'h': h, 'title': title, 'page': pid, 'expand': 'fill', 'is_interactive': True}
    if cid + '.dc.html' not in canvas['order']: canvas['order'].append(cid + '.dc.html')
    canvas['notes']['t-' + pid] = {'x': 0, 'y': -300, 'text': title.split(' · ', 1)[1], 'kind': 'title1', 'maxW': 7680, 'page': pid}
    canvas['notes']['sticky-' + pid] = {'x': 1480, 'y': 0, 'w': 360, 'maxW': 360, 'page': pid, 'text': note}
    for f in os.listdir('../redesign/fonts'):
        shutil.copy('../redesign/fonts/' + f, repo + '/fonts/' + f)
    print(name, 'ok')
json.dump(canvas, open(cv + '/canvas.json', 'w'), indent=1, ensure_ascii=False)
