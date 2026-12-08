from playwright.sync_api import sync_playwright
out='/tmp/stutest/'
with sync_playwright() as pw:
    b = pw.chromium.launch(executable_path='/usr/bin/google-chrome', args=['--no-sandbox'])
    page = b.new_page(viewport={'width': 390, 'height': 844}, device_scale_factor=2)
    page.set_default_timeout(5000)
    logs = []
    page.on('pageerror', lambda e: logs.append('uncaught: ' + str(e)))
    page.goto('http://127.0.0.1:8765/studio/index.html')
    page.wait_for_selector('#studio:not([aria-busy])'); page.wait_for_timeout(700)
    page.locator('#studio').scroll_into_view_if_needed(); page.wait_for_timeout(300)
    page.screenshot(path=out+'m-narrow-canvas.png')
    page.locator('.stu-panes [data-pane="left"]').click(); page.wait_for_timeout(300)
    page.screenshot(path=out+'n-narrow-left.png')
    page.locator('.stu-tile[data-type="heading"]').click(); page.wait_for_timeout(300)
    page.locator('.stu-panes [data-pane="right"]').click(); page.wait_for_timeout(300)
    page.screenshot(path=out+'o-narrow-right.png')
    page.set_viewport_size({'width': 1440, 'height': 900})
    page.wait_for_timeout(400)
    page.locator('#stu-tour-btn').click(); page.wait_for_timeout(500)
    for i in range(4): page.keyboard.press('ArrowRight'); page.wait_for_timeout(250)
    page.screenshot(path=out+'p-tour5.png')
    print(page.locator('.stu-tour-n').inner_text())
    page.keyboard.press('Escape')
    # tablet scaled
    page.locator('#stu-widths [data-bp="tablet"]').click(); page.wait_for_timeout(400)
    page.screenshot(path=out+'q-tablet.png')
    print(logs)
    b.close()
