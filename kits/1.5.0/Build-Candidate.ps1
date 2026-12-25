#requires -Version 7.4
# Builds one fresh local directory. Does not install, execute a product adapter or publish.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/src/Bundle.ps1"

$rebuild = [IO.File]::Exists("$PSScriptRoot/manifest.json")
$snapshot = Get-PraxisSnapshot $PSScriptRoot -Built:$rebuild
& "$PSScriptRoot/tests/Compatibility.ps1"
# A rebuild runs beside its source bundle so the original inventory stays intact.
$artifacts = if ($rebuild) { Split-Path $PSScriptRoot } else { Join-Path $PSScriptRoot 'artifacts' }
$null = [IO.Directory]::CreateDirectory($artifacts)
Assert-PraxisPlainPath $artifacts
$output = Join-Path $artifacts ('candidate-' + [guid]::NewGuid().ToString('N'))
$null = New-Item -Path $output -ItemType Directory
foreach ($source in $snapshot.bytes.Keys) {
    $path = Join-Path $output $source
    $null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path))
    [IO.File]::WriteAllBytes($path,$snapshot.bytes[$source])
}
Test-PraxisBundle $output $snapshot.manifestId
