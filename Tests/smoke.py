"""Play two overs per side through Unity IMGUI. Console cues provide timing only."""
from PIL import Image
from io import BytesIO
import re
from pathlib import Path
from time import monotonic
from playwright.sync_api import sync_playwright

out = Path("Diagnostics")
out.mkdir(exist_ok=True)
errors, seen = [], set()
expected = {".loader.js": "application/javascript", ".data.gz": "application/octet-stream",
            ".wasm.gz": "application/wasm", ".framework.js.gz": "application/javascript"}

def check_overlay(image, name):
    # Downsampling blends the thin cyan rule and scorer labels into the navy
    # result card. Measure native pixels with the same area ratios as before.
    area = image.width * image.height
    colors = image.getcolors(maxcolors=area)
    cyan = sum(n for n, (r, g, b) in colors if r < 95 and g > 150 and b > 165)
    magenta = sum(n for n, (r, g, b) in colors if r > 190 and b > 180 and g < 75)
    print(name, "cyan", cyan, "magenta", magenta, "area", area)
    assert cyan / area > 10 / (240 * 140), name + " missing cyan UI"
    assert magenta / area < 0.025, name + " magenta"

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
    events = []
    perf = []
    def log(msg):
        line = msg.text.strip()
        if "ATC_" in line:
            line = line[line.index("ATC_"):]
            print(line)
            events.append(line)
            if line.startswith("ATC_PERF "):
                perf.append(line)
        elif re.search(r"Exception:|Shader error in|ERROR: Shader|not supported on this GPU", line):
            print(line[:300])
            if "Exception:" in line or "Shader error in" in line:
                errors.append(line[:300])
    page.on("console", log)
    canvas = page.locator("canvas").first

    def wait(pattern, timeout=90):
        until = monotonic()+timeout
        while monotonic()<until:
            while events:
                line=events.pop(0)
                if re.match(pattern,line):
                    return line
            if errors:
                raise AssertionError(errors)
            page.wait_for_timeout(35)
        raise TimeoutError(pattern)

    def tap(x,y):
        box=canvas.bounding_box()
        scale=min(box["width"]/930,box["height"]/540)
        page.mouse.click(box["x"]+x*scale,box["y"]+y*scale,delay=100)

    def capture(name, png=None):
        page.evaluate("() => new Promise(r => requestAnimationFrame(() => requestAnimationFrame(() => r(true))))")
        png=png or canvas.screenshot(path=str(out/(name+".png")))
        (out/(name+".png")).write_bytes(png)
        im=Image.open(BytesIO(png)).convert("RGB").resize((160,100))
        pixels=list(im.crop((60,18,160,95)).getdata())
        pink=sum(r>190 and b>180 and g<75 for r,g,b in pixels)/len(pixels)
        turf=sum(g>45 and g>r*1.12 and g>b*1.08 for r,g,b in pixels)/len(pixels)
        print(name,"magenta",round(pink,4),"grass",round(turf,4))
        assert pink<.025 and turf>.05, "Check field rendering in "+name
    print("Chrome", browser.version)
    start = monotonic()
    try:
        with page.expect_console_message(predicate=lambda m: "ATC_READY Quick Play default=5" in m.text,
                                         timeout=120000):
            page.goto("http://127.0.0.1:8180/", wait_until="domcontentloaded")
        print("Seconds until controller initialization", monotonic()-start)
        page.locator("canvas").first.wait_for(state="visible")
        page.evaluate("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(() => done(true))))")
        assert any("ATC_URP" in line for line in events), "Missing runtime shader validation"
        box=canvas.bounding_box()
        scale=min(box["width"]/930,box["height"]/540)
        cx,cy=box["width"]/scale/2,box["height"]/scale/2
        def overlay(name):
            image=Image.open(BytesIO(canvas.screenshot(path=str(out/(name+".png"))))).convert("RGB")
            check_overlay(image, name)
        overlay("menu")
        tap(cx-310,cy+85)
        tap(cx-272,cy-40)
        tap(cx+245,cy+85)
        wait("ATC_PHASE Toss .* 2 ")
        overlay("toss")
        tap(cx+70,cy+61)
        if wait("ATC_(CHOOSE|CPU)")=="ATC_CHOOSE":
            tap(cx+70,cy+61)
        roles=set()
        captured=False
        rect=canvas.bounding_box()
        # UI heights are fitted to the canvas, including the extra vertical space at 16:10.
        scale=min(rect["width"]/930,rect["height"]/540)
        play_x=rect["width"]/scale-164
        play_y=rect["height"]/scale-45
        count=0
        while count<65:
            state=wait("ATC_PHASE (Ready|End) ")
            if state.startswith("ATC_PHASE End"):
                break
            role=state.split()[2]
            if role not in roles:
                capture("batting" if role=="bat" else "bowling")
                roles.add(role)
            count+=1
            if count==1:
                tap(335,34)
                capture("field")
                tap(335,34)
            if role=="bat" and count%3==1:
                page.keyboard.press("a",delay=165)
            tap(play_x,play_y)
            wait("ATC_PHASE Runup ")
            if count==1:
                capture("runup")
            if role=="bowl":
                wait("ATC_TIMING ")
                page.keyboard.press("Space",delay=80)
            if wait("ATC_PHASE (Ball|Pause) ").startswith("ATC_PHASE Pause"):
                continue
            if not captured:
                # Avoid the locator's stability wait on a fast moving ball.
                frame=page.screenshot(clip=rect)
                if not any(s.startswith(("ATC_PHASE Pause","ATC_PHASE Hit")) for s in events):
                    capture("delivery", frame)
                    captured=True
            if role=="bat":
                wait("ATC_TIMING ")
                page.keyboard.press("Shift+Space" if count%3 else "Space",delay=80)
            wait("ATC_PHASE Pause ")
        else:
            raise AssertionError("No scorecard")
        assert perf, "Missing active-play frame telemetry"
        assert captured,"No mid-flight frame captured"
        assert roles=={"bat","bowl"},roles
        print("PASS",count,"deliveries",wait("ATC_RESULT "))
        overlay("result")
        tap(cx,cy+159)
        wait("ATC_SCORECARD final")
        overlay("scorecard")
        tap(cx+325,cy-181)
        tap(rect["width"]/scale/2-184,rect["height"]/scale/2+159)
        assert " 2 1 0/0 (0.0) 0/0 (0.0)" in wait("ATC_PHASE Toss ").replace("  "," ")
        assert seen == set(expected), seen
        assert not errors, errors
    finally:
        page.screenshot(path=str(out/"last-frame.png"))
        browser.close()
