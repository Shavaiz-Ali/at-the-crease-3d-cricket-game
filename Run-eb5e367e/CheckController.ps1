$ErrorActionPreference='Stop'
Add-Type -Path (Get-ChildItem Assets/*.cs,Tests/*.cs).FullName
[MatchChecks]::Run()
[QuickPlay]::Simulate()
