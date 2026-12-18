# At the Crease • Phase 2 source handoff

**Unity Web acceptance is pending.** The production project uses Unity 6000.0.38f1, URP 17.0.3 and Web Build Support. No package versions changed. No Unity binary or generated scene is included. The two-over Canvas reference in WebPreview is unchanged and independent.

## Run and build

1. Open the extracted project root in the pinned Editor with an active license, package registry access and Web Build Support. Use Input Manager (Old) or Both. On first import the Editor initializer creates the URP assets and Assets/QuickPlay.unity. Use **Crease → Open Quick Play** to reopen it.
2. Run **Crease → Check rules**, then Play. For the six scripted paths, use the Quick Play component context menu **Smoke test all Quick Play lengths** while at team selection. Keep the Game view focused. This diagnostic forces both batting orders after the toss and runs in real time. It does not test manual controls.
3. Close the Editor before a batch build. On Windows use PowerShell 7 from this directory. Supply an alternate editor path with the -Editor parameter if required.

~~~powershell
./Check.ps1
./BuildUnity.ps1
node ServeUnity.cjs
~~~

Equivalent batch command on a host with the Unity executable in PATH:

~~~sh
Unity -batchmode -quit -projectPath "$PWD" -buildTarget WebGL -executeMethod CreaseTools.Web -logFile "$PWD/Evidence/UnityBuild.log"
node ServeUnity.cjs
~~~

The build targets Builds/UnityWeb. Open http://127.0.0.1:8180/ after export. The server binds to loopback and requires a generated index page. Gzip fallback is disabled. Send Content-Encoding gzip for .gz files and the underlying MIME type application/wasm for .wasm.gz, application/javascript for .js.gz and application/octet-stream for .data.gz. Avoid double compression. Run node Tests/Hosting.cjs to verify the server with samples. The separate node Serve.cjs runs only the old Canvas game on port 8173.

## Controls

Choose 2, 5 (default) or 10 overs, select a side and call the toss. Use landscape buttons and sliders, or left/right for aim or line, up/down for length, L for loft, D for delivery and F for field. Space starts each delivery. Press Space again in green to release or swing. Running is automatic. Audio opens four volume controls and suspends play. Resume after focus loss. Rematch retains team and length and returns to the toss.

## Verification

The Windows workspace went offline before packaging. The project was reconstructed from the original ZIP and recorded edits. Evidence/Windows.txt contains selected historical output. New checks are recorded separately. The final controller, editor automation, marker and regenerated chants require Unity validation.

| Check | Runtime | Status |
|---|---|---|
| Phase 1 rules and extended real C# tests including extras, wickets, strike, duplicate guard, all lengths, chases, pressure and call priority | Windows PowerShell 7 before recovery | Passed |
| Six controller matches and rematches, simulated focus loss, audio event routing, 120-ball match | Windows C# with engine doubles before recovery | Passed |
| 20 Phase 1 Canvas simulations | Linux Node 24, mocked display and sound | Passed |
| Phase 1 browser matches | Earlier Windows ChatGPT browser session, two scripted paths reported, no standalone browser trace in archive | Pending independent replay |
| 13 original commentary files and two new chants contain non-silent PCM | Python wave, Evidence/Assets.log | Passed |
| JavaScript, WebAssembly and data response headers and decompression | Node 24 HTTP fixtures, Evidence/Hosting.log | Passed |
| Editor launch | Windows and Linux, executable missing | Failed |
| Restored source compilation, URP scene, Editor matches, Web export | Unity 6000.0.38f1 unavailable | Pending |
| Desktop Unity Web gameplay, real audio and winning-boundary priority | No Unity export | Pending |
| Physical Android Chrome | Device unavailable | Pending |
| Physical iOS Safari | Device unavailable | Pending |
| Compressed build bytes, cold time to playable and frame performance | No Unity export | Pending |

For desktop acceptance, play all lengths through the served export, opening with each role across runs. Reach at least over nine in a ten-over innings. Verify strike, early target closure, catches, field gaps, innings change, audio ducking and single winning call, blur and rematch. Measure bytes from the output folder, navigation to usable team selection with caches cleared, and frame times during deliveries and returns. Record hardware and browser version. Repeat the slider, timing and audio-panel isolation checks on each physical phone.

## Credits

Original procedural models, fictional teams, tones and noise. Phase 1 commentary uses Windows System.Speech. Replacement team chants use CMU Flite RMS through FFmpeg with chorus and echo. These are placeholder voices. Review voice licensing before public distribution. Assets are loaded locally. No third-party sports branding.
