$ErrorActionPreference="Stop"
$exe="C:\Program Files\Unity\Hub\Editor\6000.0.38f1\Editor\Unity.exe"
$log="$pwd\Evidence\Editor.log"
"Command: `"$exe`" -batchmode -quit -projectPath `"$pwd`" -buildTarget WebGL -executeMethod CreaseTools.Web -logFile `"$log`""
"Editor exists: $(Test-Path $exe)"
"Module exists: $(Test-Path (Join-Path (Split-Path $exe) 'Data/PlaybackEngines/WebGLSupport'))"
try {
 & $exe -batchmode -quit -projectPath "$pwd" -buildTarget WebGL -executeMethod CreaseTools.Web -logFile "$log"
 exit $LASTEXITCODE
} catch {
 $_ | Format-List * -Force | Out-String -Width 4096
 $_.Exception.ToString()
 exit 127
}
