# at-the-crease-3d-cricket-game

## Unity 6 Quick Play

This repository uses the tested LocalSnapshot from Phase2-Verification.zip (SHA-256 7197c25aa0b34174525eb168ae0ef084075650c4a6240a811ae150ed044395ae). All 24 entries in the verification manifest matched master at 204e445 before the CI changes. The separate recovered Phase 2 archive differs. The Canvas preview and nested audit copies are historical. The Unity project is the repository root.

Open the root with Unity 6000.0.38f1, URP 17.0.3 and Web Build Support. Use Input Manager (Old) or Both. First import generates Assets/QuickPlay.unity. Select Crease > Check rules, then Play. Choose 2, 5 (default) or 10 overs. See PLAY.md for controls.

## Quick Play presentation

The Unity menus and live overlays adapt the At The Crease Stitch designs to the two fictional teams and Riverbank Oval. Pause switches camera angles. Scorecard shows both innings once the chase begins, with dismissals, runs, balls, strike rates and runs per over including extras. The browser smoke test checks menu and toss colours and opens the final scorecard before requesting a rematch.

The interface uses [Rajdhani Bold](https://github.com/google/fonts/tree/main/ofl/rajdhani) and [Inter SemiBold](https://github.com/rsms/inter/releases/tag/v4.1) under the SIL Open Font License. The Web archive includes both license notices.

## GitHub Actions

Push master or dispatch Unity Web. Configure Actions secrets UNITY_EMAIL and UNITY_PASSWORD for GameCI account activation. Add UNITY_SERIAL only for a serial seat. The hosted runner requests a Personal seat by default and ignores any stored UNITY_LICENSE file because a desktop license can be machine-bound. Keep credentials and license files out of Git.

PowerShell 7 runs the rules and controller doubles in separate processes. No NUnit Edit Mode assembly is present. Unity runs the rules again and validates imported audio before building. The Chrome test plays a two-over match through the canvas controls, samples rendered colors, checks a rematch and saves batting, bowling, delivery and result screenshots in Unity-diagnostics. Console phase messages provide synchronization only. Review the job console for Editor errors and Unity-diagnostics for available test evidence.

Download AtTheCrease-Unity-Web, extract the entire artifact, run node ServeUnity.cjs beside index.html and visit http://127.0.0.1:8180/. The server sends Content-Encoding gzip and correct JS, Wasm and data MIME types. The Unity player uses native gzip without JavaScript fallback.

## Reproduce locally

~~~sh
pwsh -NoProfile -File Check.ps1
pwsh -NoProfile -File CheckController.ps1
node Tests/Hosting.cjs
Unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod CreaseTools.CI -logFile UnityBuild.log
node Tests/validate-web.cjs
node ServeUnity.cjs
~~~

The export folder is Builds/UnityWeb. Windows controller simulations covered both roles at each length including 120 deliveries in a 10-over run, rematch, blur and audio priority. These used engine doubles. Verify both batting orders, three full matches, actual audio and real Android Chrome and iOS Safari separately in the genuine player.

## Broadcast presentation

1. CreaseTools calls BroadcastAssets on import and Web export. The generated URP profile uses a 1024 shadow atlas, two cascades, a 52 m shadow range and 2x MSAA. HDR, ACES and bloom require half-float render targets. The grass and clay maps are generated once in the Editor. The LED band uses one scrolling unlit texture. The geometry and designs are original.
2. BroadcastView frames deliveries from the bowler end. Tab opens the whole field. Long hits widen the lens. Wickets and boundaries trigger a cut. PlayerSkin builds an original skinned mesh with a generic cricket skeleton and a kit palette. CricketMotion blends upper-body motion clips while the procedural hand and bat targets stay synchronized to delivery time. These are stylized players with no third-party character assets or motion capture.
3. Assets/BattingController.cs maps direction and timing. Assets/Presentation/BroadcastHUD.cs draws the world-space ring, score, six legal balls, radar and touch controls. See PLAY.md for current keys. Match.cs owns the over tracker. PitchFlight.cs splits the physics step at first bounce. BallFeedback.cs drives a Rigidbody with script simulation and explicit ground and interception tests. This scene owns the physics clock while active. Review this assumption before adding unrelated physics actors.
4. The Chrome test drives the actual UI and checks for grass and magenta in the canvas. Inspect the images and browser.txt in Unity-diagnostics. ATC_PERF reports active-play FPS, 95th-percentile frame duration (rounded to milliseconds, capped at 200) and final render scale. The player targets 60 Hz and adjusts 3D render scale from 80% to 100%. Repeat on hardware-accelerated Chrome at the intended display size. A software-rendered CI run cannot establish desktop GPU performance.
5. Run Check.ps1 and CheckController.ps1 before export. The controller harness substitutes transforms and a velocity integrator for Unity. Its trajectory checks cover line, height, spin and bounce at four update rates. It cannot verify rendered animation, lighting, mixer output or PhysX.

## Historical Phase 1 notes

The following records the original prototype and its former build process. Use the commands above for the current Unity build.
## Play now
Open WebPreview/index.html directly, or run node Serve.cjs in this folder and visit http://127.0.0.1:8173/. Use landscape. This is a separate Canvas simulation with perspective projection and embedded WAVs. Its JavaScript rules are independent of the Unity code. Rebuild it with node BuildPreview.cjs.

Choose a team and call the toss. Click or tap the bottom buttons or press Space to start a delivery. Press again when the white marker reaches green. Left/right change aim or line, L toggles loft, up/down change length, D cycles pace, slower and yorker, F switches between attacking and deep field. Runners start automatically. Use Audio for four volume sliders. In Unity the timing target is 100.

## Unity source
Open the extracted root in Unity Hub with Unity 6000.0.38f1 and Web Build Support. Package Manager needs access to URP 17.0.3. Use the legacy Input Manager or Both. The Editor initializer is designed to generate the URP assets and QuickPlay scene on first import. Open Assets/QuickPlay.unity or use Crease > Create ground. Use Crease > Check rules, then Play. Switch Build Profiles to Web and run Crease > Build Web. Serve Builds/Web over HTTP with a server supporting application/wasm, for example python -m http.server 8080 --directory Builds/Web. Open http://localhost:8080/. Gzip fallback is enabled.

## Verification
PowerShell 7 ./Check.ps1 compiled and passed the C# rules checks including strike, illegal balls, free hits, dismissals, boundaries, early wins, tie and duplicate callbacks. Node CheckPreview.cjs simulated 20 matches with mocked media and display. The served preview test at /test completed two scripted matches with forced batting orders in the Windows ChatGPT in-app browser. Manual menu and toss checked at 1280 by 720. These scripts advance simulation time directly. Preview gzip size about 504 KiB. Headless Chrome failed GPU startup. No physical phone, measured FPS, time to playable or audio listening test. No Unity installation available and download host could not resolve. Editor compilation, scene generation, Web export and Unity build size remain unverified.

## Credits and remaining work
Original primitive models, Canvas drawing, tones and noise. 13 placeholder voice clips generated locally with Windows System.Speech via GenerateCalls.ps1. Check voice redistribution rights before release. Replace placeholder tones with crowd recordings and chants. Review bat and catch alignment, runner resets, touch layout, audio priority and camera transitions on real devices. Separate AI, input and rendering from QuickPlay. Before enabling longer matches, test overs overrides 5 and 10, tune CPU risk, implement bowler rotation and profile multiple innings. Keep two overs in the menu.
