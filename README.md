# At the Crease | Phase 1
## Play now
Open WebPreview/index.html directly, or run node Serve.cjs in this folder and visit http://127.0.0.1:8173/. Use landscape. This is a separate Canvas simulation with perspective projection and embedded WAVs. Its JavaScript rules are independent of the Unity code. Rebuild it with node BuildPreview.cjs.

Choose a team and call the toss. Click or tap the bottom buttons or press Space to start a delivery. Press again when the white marker reaches green. Left/right change aim or line, L toggles loft, up/down change length, D cycles pace, slower and yorker, F switches between attacking and deep field. Runners start automatically. Use Audio for four volume sliders. In Unity the timing target is 100.

## Unity source
Open the extracted root in Unity Hub with Unity 6000.0.38f1 and Web Build Support. Package Manager needs access to URP 17.0.3. Use the legacy Input Manager or Both. The Editor initializer is designed to generate the URP assets and QuickPlay scene on first import. Open Assets/QuickPlay.unity or use Crease > Create ground. Use Crease > Check rules, then Play. Switch Build Profiles to Web and run Crease > Build Web. Serve Builds/Web over HTTP with a server supporting application/wasm, for example python -m http.server 8080 --directory Builds/Web. Open http://localhost:8080/. Gzip fallback is enabled.

## Verification
PowerShell 7 ./Check.ps1 compiled and passed the C# rules checks including strike, illegal balls, free hits, dismissals, boundaries, early wins, tie and duplicate callbacks. Node CheckPreview.cjs simulated 20 matches with mocked media and display. The served preview test at /test completed two scripted matches with forced batting orders in the Windows ChatGPT in-app browser. Manual menu and toss checked at 1280 by 720. These scripts advance simulation time directly. Preview gzip size about 504 KiB. Headless Chrome failed GPU startup. No physical phone, measured FPS, time to playable or audio listening test. No Unity installation available and download host could not resolve. Editor compilation, scene generation, Web export and Unity build size remain unverified.

## Credits and remaining work
Original primitive models, Canvas drawing, tones and noise. 13 placeholder voice clips generated locally with Windows System.Speech via GenerateCalls.ps1. Check voice redistribution rights before release. Replace placeholder tones with crowd recordings and chants. Review bat and catch alignment, runner resets, touch layout, audio priority and camera transitions on real devices. Separate AI, input and rendering from QuickPlay. Before enabling longer matches, test overs overrides 5 and 10, tune CPU risk, implement bowler rotation and profile multiple innings. Keep two overs in the menu.
