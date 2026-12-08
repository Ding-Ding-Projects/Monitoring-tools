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
    page.wait_for_timeout(600)
    fr = page.frame_locator('iframe.stu-frame')
    frame = [x for x in page.frames if x != page.main_frame][0]
    def drop_in_frame(sel, fy):
        frame.evaluate("""([sel, fy]) => { const n = document.querySelector(sel); const b = n.getBoundingClientRect(); const x = b.left + b.width / 2, y = b.top + b.height * fy;
          const dt = new DataTransfer(); for (const t of ['dragenter','dragover','drop']) document.elementFromPoint(x, y).dispatchEvent(new DragEvent(t, { bubbles: true, cancelable: true, clientX: x, clientY: y, dataTransfer: dt })); }""", [sel, fy])
    # palette tile -> before the footer
    page.locator('.stu-tile[data-type="testimonial"]').dispatch_event('dragstart', {'dataTransfer': page.evaluate_handle('new DataTransfer()')})
    page.wait_for_timeout(100)
    drop_in_frame('footer', 0.1)
    page.locator('.stu-tile[data-type="testimonial"]').dispatch_event('dragend')
    page.wait_for_timeout(400)
    print('after tile drop:', fr.locator('main > *').evaluate_all('ns => ns.map(n => n.tagName)'))
    # drop a tile inside the empty-ish grid: into the "This week" section between heading and grid
    page.locator('.stu-tile[data-type="button"]').dispatch_event('dragstart', {'dataTransfer': page.evaluate_handle('new DataTransfer()')})
    page.wait_for_timeout(100)
    drop_in_frame('section:nth-of-type(2) h2', 0.9)
    page.wait_for_timeout(400)
    print('second section children:', fr.locator('main > section:nth-of-type(2) > *').evaluate_all('ns => ns.map(n => n.tagName + "." + n.className.split(" ")[0])'))
    # move inside frame: footer before hero via synthetic dragstart in frame
    frame.evaluate("""() => { const f = document.querySelector('footer'); f.dispatchEvent(new DragEvent('dragstart', { bubbles: true, cancelable: true, dataTransfer: new DataTransfer() })); }""")
    page.wait_for_timeout(100)
    drop_in_frame('nav', 0.2)
    frame.evaluate("() => document.querySelector('footer').dispatchEvent(new DragEvent('dragend', { bubbles: true }))")
    page.wait_for_timeout(400)
    print('after move:', fr.locator('main > *').evaluate_all('ns => ns.map(n => n.tagName)'))
    print([l for l in logs if 'localStorage' not in l])
    b.close()
