# At the Crease • Phase 2 verification supplement

**Release gate open. No Unity Web player was produced.** The last completed checks were the independent Windows tests and HTTP fixtures. No production game code or dependency was changed.

## Source trace

The saved source is AtTheCrease-Phase2.zip, Library ID libfile_524cc715dda08191816b3c834fc4c82f, version 0, 1,160,799 bytes. The separately saved README was read. The archive remained unchanged. The managed transfer could not reserve a workspace directory and no usable Python interpreter was available for the transfer helper. The archive checksum and a comparison against the exact ZIP are pending.

The accessible Windows project is an earlier, unversioned working tree. Tests ran in a fresh copy named Run-eb5e367e, with its own archived inputs under LocalSnapshot. The SHA-256 of Evidence/inputs.sha256 is 13504A75BAAB70AEAA4277BF8F921B9DA41027965CED5B3FF1F4907499644A61. This identifies the local tested source manifest only. Paths and hashes within it cover game scripts, audio, settings and tests. The game pins 6000.0.38f1 and URP 17.0.3. No package lockfile or saved scene was present. The initializer creates QuickPlay on first import. The older local editor script targets Builds/Web with fallback, whereas the recovered README specifies Builds/UnityWeb with native gzip. Do not use LocalSnapshot for a release build.

## Verification matrix

| Check | Runtime and revision | Status |
|---|---|---|
| Windows workspace and temporary copy | Windows NT 10.0.26300.0, local manifest above | Passed |
| Restore exact Phase 2 archive to this runner | Windows transfer | Failed |
| SHA-256 and tests against exact archive | Saved version 0 | Pending |
| 12, 30 and 60 legal balls per innings, notation, wides, no-balls, free hits, strike, all out, chasing, ties and duplicate callbacks | Local snapshot, PowerShell 7.7.0 Add-Type | Passed |
| Two batting orders per format, innings, rematch reset, pause, audio routing and winning-boundary priority | Local snapshot, C# controller with engine doubles | Passed |
| Extract-and-test script and gzip fixture responses | Local fixture ZIP, PowerShell 7.7.0 and Node 26.3.1 | Passed |
| Pinned Editor launch | Windows local copy, launcher exit 127, executable and WebGLSupport directory absent | Failed |
| License, package import, URP setup, Unity C# compilation and serialization | Unity process never started | Pending |
| Normal Editor toss, two innings, result and rematch | Unity 6000.0.38f1 | Pending |
| Export and serve genuine loader, data, Wasm, inspect headers and console | Unity Web | Pending |
| Desktop UI matches at 2, 5 and 10 overs, default 5, both batting orders, late overs, rematch | No Unity player loaded | Pending |
| Audible cues, chant, result priority, gesture startup and four volume controls | No listening test | Pending |
| Compressed bytes, cold time to playable, frame performance | No Unity export or desktop browser run | Pending |
| Real Android Chrome | No device available | Pending |
| Real iOS Safari | No device available | Pending |
| Emulator | No emulator run | Pending |

Evidence/Launch.txt contains the invocation, full exception and wrapper exit. There was no Unity exit code or Editor.log. No alternate authorized Unity runner was available. Evidence/rules.txt and controller.txt were generated this pass. The C# harness drives fixed inputs and forces the batting order. It reached 251/1 versus 200/3 over 120 deliveries. Audio checks record method calls only. Fixture.txt is a second run on a test ZIP assembled from the Windows snapshot and the previously recorded hosting script, with gzip samples. Earlier controller simulations, Linux hosting checks and Phase 1 Canvas browser matches are historical and excluded from Unity acceptance.

## Reproduce and build

Extract this supplement next to the original Phase 2 archive. From the supplement directory use PowerShell 7, Node 18+ and a licensed Unity 6000.0.38f1 with Web Build Support. The verifier extracts to a fresh Review folder, records the ZIP SHA-256 and source hashes, and adds test doubles outside Assets. The switch -Build calls the archive build script and checks for player files. Omit -Build to run only the independent checks.

~~~powershell
./VerifyArchive.ps1 -Archive ../AtTheCrease-Phase2.zip -Build
~~~

For a nonstandard installation pass -Editor with the full Unity.exe path. From the printed extraction folder enter Phase2. Open the project in Unity with Input Manager (Old) or Both. Run Crease > Open Quick Play and Crease > Check rules. Play a match manually and rematch. The component context menu smoke test is supplementary. Close Unity before batch building.

~~~powershell
./BuildUnity.ps1
node ServeUnity.cjs
~~~

The equivalent Editor arguments are -batchmode -quit -projectPath "<absolute Phase2 directory>" -buildTarget WebGL -executeMethod CreaseTools.Web -logFile "<absolute path to UnityBuild.log>". Open http://127.0.0.1:8180/ after export. Verify Content-Encoding gzip and application/javascript, application/wasm and application/octet-stream for compressed JS, Wasm and data. Do not substitute the Canvas server on 8173. Check each format through the UI, record the browser version and hardware, cold navigation to interactive setup, transferred bytes and gameplay frame times.

For local-only reproduction run pwsh -NoProfile -File Check.ps1 and pwsh -NoProfile -File CheckController.ps1 from LocalSnapshot. These checks run without Unity. The Launch.ps1 copy documents the failed command and should not be used to build the recovered project.

## Controls and credits

Use left/right for aim or line, up/down for length, L for loft, D for delivery and F for field. Space starts the ball and times swing or release. Landscape controls use buttons and sliders. Original placeholder geometry and effects, Windows System.Speech calls and synthetic team chants. The recovered source README credits CMU Flite RMS and FFmpeg for its replacement chants.
