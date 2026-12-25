#requires -Version 7.4
[CmdletBinding()]
param()
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$root=(Get-Item -LiteralPath "$PSScriptRoot/../..").FullName
. "$PSScriptRoot/SourceAnalysis.ps1"
$settings=Import-PowerShellDataFile "$PSScriptRoot/Quality.psd1"
$config=Get-Content -Raw -LiteralPath "$root/installer/CodeMetricsConfig.txt"
if ($config -cnotmatch '\ACA1502: ([1-9]\d*)\s*\z' -or $settings.PowerShellComplexity -lt 1) {
    throw 'Invalid complexity configuration'
}
$settings.CSharpComplexity=[int]$Matches[1]
$runId=[guid]::NewGuid().ToString('N')
$output=(New-Item -ItemType Directory -Path "$root/artifacts/quality/005/$runId").FullName
Write-Host "Quality evidence $output"
$pin=& "$PSScriptRoot/Verify-Praxis.ps1" -Suite Pin -PassThru
$inventory=@(Get-QualityInventory $root $pin.files)
if (!$inventory.Count) { throw 'No inputs for quality checks' }
Assert-HistoricalInputs $root $inventory
. "$PSScriptRoot/KitArchive.ps1"
$archive=Read-KitIndex "$root/kits"
if (!$archive.kits.Count) { throw 'Empty kit archive' }
Assert-QualitySet $archive.kits.version @(Get-ChildItem "$root/kits" -Directory -Force | ForEach-Object Name) 'Archived kits'
if ((Get-FileHash "$root/installer/Praxis.Engine/Default.manifest.json").Hash -cne
    ($archive.kits | Where-Object version -CEQ '1.5.0').manifestId) { throw 'Embedded manifest differs from the frozen release' }
$sources=@(($inventory | Where-Object role -eq maintained).path)
$report=[ordered]@{
    run=$runId; status='incomplete'; command='Verify-Praxis.ps1 -Suite Quality'
    powershell=$PSVersionTable.PSVersion.ToString(); sdk=(& dotnet --version)
    roslyn=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree].Assembly.GetName().Version.ToString()
    detector=1; rules=$settings; inventory=$inventory
}
$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath "$output/report.json"
# Always recompile into a new evidence directory. No previous SARIF can satisfy this run.
& dotnet build "$root/Praxis.slnx" -c Release -t:Rebuild "-p:PraxisQualityDir=$output" *> "$output/build.log"
if ($LASTEXITCODE) {
    Get-Content -LiteralPath "$output/build.log" -Tail 25 | Write-Host
    throw 'Quality build failed'
}
$symbols=@{}
foreach ($name in $settings.Projects.Keys) {
    $symbols[$name]=@(Get-Content -LiteralPath "$output/$name.defines")
    if ('NET10_0' -cnotin $symbols[$name]) { throw "Missing $name target symbols" }
}
$report.signals=Get-SourceSignals $root $sources $settings $symbols
$report.signals.csharp=@(Read-QualityBuild $root $output $sources $settings | Sort-Object path,line)
& "$root/tests/CodeQuality.ps1" -Output $output
$current=@(Get-QualityInventory $root $pin.files)
if (Compare-Object $inventory $current -Property path,role,sha256 -CaseSensitive) { throw 'Quality inputs changed during verification' }
$report.status='measured'
$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath "$output/report.json"
Write-Host "Measured $($sources.Count) sources and configuration files. Advisory thresholds C# $($settings.CSharpComplexity), PowerShell $($settings.PowerShellComplexity)."
foreach ($kind in $report.signals.Keys) { Write-Host "$kind $($report.signals[$kind].Count)" }
Write-Host 'Review advisories and decision ownership against the current source before acceptance.'
