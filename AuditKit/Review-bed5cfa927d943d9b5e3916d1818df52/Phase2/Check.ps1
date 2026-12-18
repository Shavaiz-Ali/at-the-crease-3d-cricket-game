$ErrorActionPreference='Stop'
Add-Type -Path @("$PSScriptRoot/Assets/Match.cs","$PSScriptRoot/Assets/MatchChecks.cs")
[MatchChecks]::Run()
'Match checks passed'
