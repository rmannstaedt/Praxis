#requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory, Position=0)][ValidateSet('Install','Rollback','Recover')][string] $Command,
    [Parameter(Mandatory)][string] $Project,
    [ValidateSet('1.0.0','1.1.0')][string] $Version,
    [ValidateSet('database')][string[]] $Modules = @(),
    [switch] $Apply,
    [string] $PreviewId
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/src/Decisions.ps1"
. "$PSScriptRoot/src/Files.ps1"
. "$PSScriptRoot/src/Transaction.ps1"

if ($Command -eq 'Install' -and !$Version) { throw 'Install requires -Version' }
if ($Command -ne 'Install' -and ($Modules.Count -or $Version)) { throw 'Specify release options only for Install' }
if ($Apply -and !$PreviewId) { throw 'Apply requires -PreviewId from a preview' }
Invoke-PilotChange $Project $Command "$PSScriptRoot/fixtures" $Version $Modules $Apply $PreviewId
