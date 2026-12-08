import re, sys
from playwright.sync_api import sync_playwright
src, out, vals = sys.argv[1], sys.argv[2], dict(kv.split('=', 1) for kv in sys.argv[3:])
html = open(src, encoding='utf-8').read()
html = html.replace('<script src="./support.js"></script>', '')
html = re.sub(r'<script type="text/x-dc".*?</script>', '', html, flags=re.S)
def sc(m):
    v = vals.get(m.group(1), 'false')
    return m.group(2) if v == 'true' else ''
html = re.sub(r'<sc-if value="\{\{ (\w+) \}\}"[^>]*>(.*?)</sc-if>', sc, html, flags=re.S)
html = re.sub(r'\{\{ (\w+) \}\}', lambda m: vals.get(m.group(1), ''), html)
tmp = src.rsplit('/', 1)[0] + '/_render.html'
open(tmp, 'w', encoding='utf-8').write(html)
with sync_playwright() as pw:
    b = pw.chromium.launch(executable_path='/usr/bin/google-chrome', args=['--no-sandbox'])
    p = b.new_page(viewport={'width': 1440, 'height': 900})
    p.goto('file://' + tmp); p.wait_for_timeout(600)
    p.screenshot(path=out, full_page=True)
    b.close()
import os; os.remove(tmp)
