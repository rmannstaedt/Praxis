#requires -Version 7.0
param([Parameter(Mandatory)][string] $Project)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/src/Files.ps1"
$workspace = Get-PilotWorkspace $Project
$resolved = (Resolve-Path -LiteralPath $workspace).ProviderPath
if ($resolved -ne $workspace -or [IO.Path]::GetDirectoryName($resolved) -ne
    [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath())) {
    throw 'Unexpected cleanup target'
}
Remove-Item -LiteralPath $resolved -Recurse -Force
