import sys, os, shutil, json
sys.path.insert(0, os.path.dirname(__file__))
import tour, studio2
from build import Check
cv = '/home/claude/canvas/project'
boards = [
    (tour.build_app, 'guided-tour', 'ControlCentre', 'tourApp', 'tour-app', 'Take a tour: the app', 1000,
     '1 · Take a tour in the app: the coach card on the real control, a tour per page, Help and the palette',
     'Offered once after onboarding, never forced. Every step rings the live control and moves focus to it; a hidden control says so and offers the way to show it. Resume, Back, Skip this step, Next and close everywhere.'),
    (studio2.build, 'web-studio', 'Library2', 'hbLibrary2', 'hb-library2', 'web app builder: the bigger library', 1220,
     '8 · web app builder: over ninety elements, smart-feature widgets and the right-click editor',
     'The user asked for tons of widgets, shared feature widgets and tons of right-click edit options. The same library, menu, blocks and find and replace in the app and on the project site.'),
    (tour.build_site, 'guided-tour', 'ProjectSite', 'tourSite', 'tour-site', 'Take a tour: the project site', 820,
     '2 · Take a tour on the project site: the site tour, a tour per page, Settings and the palette',
     'The web studio already carries its own tour; the rest of the project site gets the same coach card, kept in the browser.'),
]
canvas = json.load(open(cv + '/canvas.json'))
pages = {p['id'] for p in canvas['pages']}
for build, folder, name, cid, pid, pname, h, title, note in boards:
    repo = '../' + folder
    os.makedirs(repo + '/fonts', exist_ok=True)
    for fonts, path in [('repo', f'{repo}/{name}.dc.html'), ('blob', f'{cv}/{cid}.dc.html')]:
        html = build(fonts)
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
