from playwright.sync_api import sync_playwright
with sync_playwright() as pw:
    b = pw.chromium.launch(executable_path='/usr/bin/google-chrome', args=['--no-sandbox'])
    page = b.new_page(viewport={'width': 1440, 'height': 900})
    logs = []
    page.on('console', lambda m: logs.append(m.type + ': ' + m.text))
    page.on('pageerror', lambda e: logs.append('uncaught: ' + str(e)))
    page.goto('http://127.0.0.1:8765/studio/index.html')
    page.wait_for_selector('#studio:not([aria-busy])')
    page.keyboard.press('Escape')
    page.locator('#studio').scroll_into_view_if_needed()
    page.wait_for_timeout(800)
    for x in page.frames: print('frame', repr(x.url), x.name)
    print(page.evaluate("document.querySelectorAll('iframe').length"))
    page.evaluate("window.addEventListener('message', e => console.log('msg', JSON.stringify(e.data).slice(0,80)))")
    # click by coordinates on the page where the h1 visually is
    page.mouse.click(420, 320)
    page.wait_for_timeout(500)
    print('\n'.join(logs))
    print(page.locator('#stu-insp-name').count())
    b.close()
