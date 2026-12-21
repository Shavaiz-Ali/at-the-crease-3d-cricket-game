$ErrorActionPreference='Stop'
Add-Type -Path (Get-ChildItem Assets/*.cs,Assets/Presentation/BroadcastHUD.cs,Assets/Presentation/QuickPlayMenus.cs,Tests/*.cs).FullName
[MatchChecks]::Run()
[QuickPlay]::Simulate()
