"""Validate player startup only. This does not simulate any deliveries."""
from pathlib import Path
from time import monotonic
from playwright.sync_api import sync_playwright

out = Path("Diagnostics")
out.mkdir(exist_ok=True)
errors, seen = [], set()
expected = {".loader.js": "application/javascript", ".data.gz": "application/octet-stream",
            ".wasm.gz": "application/wasm", ".framework.js.gz": "application/javascript"}

def response(r):
    if r.status >= 400 and not r.url.endswith("/favicon.ico"):
        errors.append(f"{r.status} {r.url}")
    for ext, mime in expected.items():
        if r.url.split("?")[0].endswith(ext):
            seen.add(ext)
            headers = r.headers
            print(r.status, ext, headers.get("content-type"), headers.get("content-encoding"))
            if not headers.get("content-type", "").startswith(mime):
                errors.append(f"wrong MIME for {ext}")
            if ext.endswith(".gz") and headers.get("content-encoding") != "gzip":
                errors.append(f"missing gzip for {ext}")

with sync_playwright() as p:
    browser = p.chromium.launch(channel="chrome", args=["--enable-unsafe-swiftshader"])
    page = browser.new_page(viewport={"width":1280,"height":720})
    page.on("response", response)
    page.on("pageerror", lambda err: errors.append(str(err)))
    page.on("console", lambda m: print(m.type, m.text))
    print("Chrome", browser.version)
    start = monotonic()
    try:
        with page.expect_console_message(predicate=lambda m: "ATC_READY Quick Play default=5" in m.text,
                                         timeout=120000):
            page.goto("http://127.0.0.1:8180/", wait_until="domcontentloaded")
        print("Seconds until controller initialization", monotonic()-start)
        page.locator("canvas").first.wait_for(state="visible")
        page.evaluate("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(() => done(true))))")
        assert seen == set(expected), seen
        assert not errors, errors
    finally:
        page.screenshot(path=str(out/"startup.png"))
        browser.close()
