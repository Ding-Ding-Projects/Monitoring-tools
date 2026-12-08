import json, sys, time
from playwright.sync_api import sync_playwright
out = '/tmp/stutest/'
with sync_playwright() as pw:
    b = pw.chromium.launch(executable_path='/usr/bin/google-chrome', args=['--no-sandbox'])
    ctx = b.new_context(viewport={'width': 1440, 'height': 900}, accept_downloads=True)
    page = ctx.new_page()
    errs = []
    page.on('console', lambda m: m.type in ('error', 'warning') and errs.append(m.type + ': ' + m.text))
    page.on('pageerror', lambda e: errs.append('uncaught: ' + str(e)))
    page.goto('http://127.0.0.1:8765/studio/index.html')
    page.wait_for_selector('#studio:not([aria-busy])', timeout=10000)
    page.wait_for_timeout(1500)
    page.screenshot(path=out + 'a-tour.png')
    page.keyboard.press('Escape')
    page.wait_for_timeout(300)
    page.locator('#studio').scroll_into_view_if_needed()
    page.screenshot(path=out + 'b-studio.png')
    fr = page.frame_locator('iframe.stu-frame')
    print('h1 in canvas:', fr.locator('h1').first.inner_text())
    print('errors:', errs)
    b.close()
