$ErrorActionPreference='Stop'
# The controller doubles replace the venue and rig. Check the entire runtime
# assembly for conflicting partial class members before using a Unity seat.
$options = [Microsoft.CodeAnalysis.CSharp.CSharpParseOptions]::Default.WithLanguageVersion(
    [Microsoft.CodeAnalysis.CSharp.LanguageVersion]::CSharp9)
$trees = [Microsoft.CodeAnalysis.SyntaxTree[]]@(foreach ($file in Get-ChildItem Assets -Recurse -Filter *.cs) {
    [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText(
        [IO.File]::ReadAllText($file.FullName), $options, $file.Name)
})
$source = [Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('QuickPlaySource').AddSyntaxTrees($trees)
$errorsFound = @($source.GetParseDiagnostics() | Where-Object Severity -eq Error)
$errorsFound += @($source.GetDeclarationDiagnostics() | Where-Object Id -in 'CS0102','CS0111')
if ($errorsFound.Count) { throw ($errorsFound -join [Environment]::NewLine) }
Write-Host "PASS C# syntax and duplicate member checks across $($trees.Count) files"

Add-Type -Path (Get-ChildItem Assets/*.cs,Assets/Presentation/BroadcastHUD.cs,Assets/Presentation/QuickPlayMenus.cs,Tests/*.cs).FullName
[MatchChecks]::Run()
[QuickPlay]::Simulate()
