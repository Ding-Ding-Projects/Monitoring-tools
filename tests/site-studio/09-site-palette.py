from playwright.sync_api import sync_playwright
with sync_playwright() as pw:
    b = pw.chromium.launch(executable_path='/usr/bin/google-chrome', args=['--no-sandbox'])
    page = b.new_page(viewport={'width': 1440, 'height': 900}); page.set_default_timeout(5000)
    errs = []
    page.on('pageerror', lambda e: errs.append('uncaught: ' + str(e)))
    page.goto('http://127.0.0.1:8765/index.html'); page.wait_for_timeout(500)
    page.keyboard.press('Control+Shift+F'); page.keyboard.type('palette'); page.wait_for_timeout(200)
    print('home palette results:', page.locator('#pal-list li').count())
    page.keyboard.press('Escape')
    page.add_init_script("if (window.parent === window) localStorage.setItem('mt-studio-ui', JSON.stringify({toured:true}))")
    page.goto('http://127.0.0.1:8765/studio/index.html'); page.wait_for_selector('#studio:not([aria-busy])'); page.wait_for_timeout(500)
    page.locator('.stu-status').click()
    page.keyboard.press('Control+Shift+F'); page.keyboard.type('Studio: Add pricing'); page.wait_for_timeout(200)
    print('studio palette first:', page.locator('#pal-list li').first.inner_text().replace('\n', ' | '))
    page.keyboard.press('Enter'); page.wait_for_timeout(400)
    print('pricing:', page.frame_locator('iframe.stu-frame').locator('.pricing').count(), '| inspector:', page.locator('#stu-insp-name').input_value())
    print(errs)
    b.close()
