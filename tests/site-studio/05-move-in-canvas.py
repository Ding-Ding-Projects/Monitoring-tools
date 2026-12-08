from playwright.sync_api import sync_playwright
with sync_playwright() as pw:
    b = pw.chromium.launch(executable_path='/usr/bin/google-chrome', args=['--no-sandbox'])
    page = b.new_page(viewport={'width': 1440, 'height': 900})
    logs = []
    page.on('console', lambda m: logs.append(m.type + ': ' + m.text))
    page.on('pageerror', lambda e: logs.append('uncaught: ' + str(e)))
    page.add_init_script("if (window.parent === window) localStorage.setItem('mt-studio-ui', JSON.stringify({toured:true}))")
    page.goto('http://127.0.0.1:8765/studio/index.html')
    page.wait_for_selector('#studio:not([aria-busy])')
    page.locator('#studio').scroll_into_view_if_needed()
    page.wait_for_timeout(600)
    fr = page.frame_locator('iframe.stu-frame')
    page.evaluate("window.addEventListener('message', e => console.log('msg', JSON.stringify(e.data).slice(0,90)))")
    # within-iframe move drag: drag footer above "This week" section
    f = page.locator('iframe.stu-frame'); box = f.bounding_box(); sc = box['width'] / f.evaluate('n => n.offsetWidth')
    def pt(sel, fx=.5, fy=.5):
        r = fr.locator(sel).first.evaluate('n => { const b = n.getBoundingClientRect(); return [b.left, b.top, b.width, b.height]; }')
        return box['x'] + (r[0] + r[2]*fx)*sc, box['y'] + (r[1] + r[3]*fy)*sc
    x0, y0 = pt('footer'); x1, y1 = pt('h1', .5, .1)
    page.mouse.move(x0, y0); page.mouse.down(); page.mouse.move(x0+10, y0-10, steps=4); page.mouse.move(x1, y1, steps=12); page.mouse.up(); page.wait_for_timeout(500)
    print('first top-level tag after move:', fr.locator('main > *').evaluate_all('ns => ns.map(n => n.tagName)'))
    # tile to a layers row
    page.locator('#stu-ltab-layers').click(); page.wait_for_timeout(200)
    row = page.locator('.stu-layer[data-id]').nth(2).bounding_box()
    t = page.locator('#stu-ltab-elements')
    page.locator('#stu-ltab-elements').click(); page.wait_for_timeout(200)
    tl = page.locator('.stu-tile[data-type="testimonial"]').bounding_box()
    page.locator('#stu-ltab-layers').click()
    print('logs', logs[-6:])
    b.close()
