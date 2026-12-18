param(
 [Parameter(Mandatory)][string]$Archive,
 [string]$Editor='C:\Program Files\Unity\Hub\Editor\6000.0.38f1\Editor\Unity.exe',
 [switch]$Build
)
$ErrorActionPreference='Stop'
$zip=(Resolve-Path -LiteralPath $Archive).Path
$out=New-Item -ItemType Directory -Path (Join-Path $PSScriptRoot ("Review-"+[guid]::NewGuid().ToString('N')))
Write-Output "Extraction $out"
Get-FileHash -LiteralPath $zip -Algorithm SHA256 | Format-List | Out-File "$out/Archive.txt"
Expand-Archive -LiteralPath $zip -DestinationPath $out.FullName
$project=Join-Path $out.FullName Phase2
Push-Location $project
try{
 $log=New-Item -ItemType Directory -Path 'Evidence/Rerun'
 $pin=(Get-Content ProjectSettings/ProjectVersion.txt -First 1).Split(' ')[1]
 if($pin -ne '6000.0.38f1'){throw "Unexpected editor pin $pin"}
 Get-Content README.md,ProjectSettings/ProjectVersion.txt,Packages/manifest.json | Set-Content "$log/inventory.txt"
 if(Test-Path Packages/packages-lock.json){Copy-Item Packages/packages-lock.json $log}
 Get-ChildItem Assets -Recurse -Filter *.unity | Select-Object FullName | Out-File "$log/scenes.txt"
 Get-ChildItem Assets,Packages,ProjectSettings -Recurse -File | Sort-Object FullName | ForEach-Object {"$((Get-FileHash $_.FullName).Hash)  $([IO.Path]::GetRelativePath($pwd.Path,$_.FullName))"} | Set-Content "$log/source.sha256"
 function Invoke-VerificationStep([string]$Name,[string]$Tool,[string[]]$Options){
   & $Tool @Options *> "$log/$Name.txt"
   $status=$LASTEXITCODE
   Get-Content "$log/$Name.txt"
   "$Name exit $status" | Add-Content "$log/status.txt"
   if($status -ne 0){throw "$Name failed with exit $status"}
 }
 Invoke-VerificationStep rules pwsh @('-NoProfile','-File','Check.ps1')
 Copy-Item "$PSScriptRoot/Tests/*.cs" -Destination Tests
 Invoke-VerificationStep controller pwsh @('-NoProfile','-File',"$PSScriptRoot/CheckController.ps1")
 Invoke-VerificationStep headers node @('Tests/Hosting.cjs')
 if($Build){
   Invoke-VerificationStep build pwsh @('-NoProfile','-File','BuildUnity.ps1','-Editor',$Editor)
   foreach($pattern in '*.loader.js','*.data.gz','*.wasm.gz','*.framework.js.gz'){
     if(!(Get-ChildItem Builds/UnityWeb/Build -Filter $pattern)){throw "Missing $pattern"}
   }
   Get-ChildItem Builds/UnityWeb -File -Recurse | Select-Object FullName,Length | Export-Csv "$log/files.csv" -NoTypeInformation
   Write-Output "Serve with node ServeUnity.cjs from $project"
 }
}finally{Pop-Location}
