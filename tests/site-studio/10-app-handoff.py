from playwright.sync_api import sync_playwright
with sync_playwright() as pw:
    b = pw.chromium.launch(executable_path='/usr/bin/google-chrome', args=['--no-sandbox'])
    ctx = b.new_context(viewport={'width': 1440, 'height': 900}, accept_downloads=True)
    page = ctx.new_page(); page.set_default_timeout(5000)
    logs = []
    page.on('console', lambda m: m.type in ('error','warning') and logs.append(m.type + ': ' + m.text))
    page.on('pageerror', lambda e: logs.append('uncaught: ' + str(e)))
    page.add_init_script("if (window.parent === window) localStorage.setItem('mt-studio-ui', JSON.stringify({toured:true}))")
    page.goto('http://127.0.0.1:8765/studio/index.html'); page.wait_for_selector('#studio:not([aria-busy])'); page.wait_for_timeout(400)
    page.locator('#stu-deploy').click(); page.wait_for_timeout(200)
    with page.expect_download() as d:
        page.get_by_role('button', name='Open in Monitoring Tools').first.click()
    print('download:', d.value.suggested_filename, '| iframe:', page.evaluate("[...document.querySelectorAll('iframe[src^=\"monitoring-tools\"]')].length"), '| url still:', page.url)
    page.wait_for_timeout(800)
    print('logs:', logs)
    b.close()
