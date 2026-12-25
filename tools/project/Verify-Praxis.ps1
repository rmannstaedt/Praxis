#requires -Version 7.4
# Project-owned verification. Keep the approved pin independent of the kit under development.
[CmdletBinding()]
param([ValidateSet('Pin','Quality','Installer','Framework','Pilot','Submission','All')]
      [string] $Suite = 'All',
      [switch] $PassThru)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = (Get-Item -LiteralPath "$PSScriptRoot/../..").FullName

function Assert-PinnedFile([string] $Relative, [string] $Expected) {
    $path = $root
    foreach ($part in $Relative.Split('/')) {
        $path = Join-Path $path $part
        if ([IO.File]::GetAttributes($path).HasFlag([IO.FileAttributes]::ReparsePoint)) {
            throw "Linked development pin at $Relative"
        }
    }
    if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -cne $Expected) {
        throw "Development pin differs at $Relative"
    }
}

# Check the lock before using any paths from it, and every payload before loading tools.
$lock = '.agents/framework.lock.json'
Assert-PinnedFile $lock '5C920BC67787862E4F34A36E00C2FB8B457AE8F536878346398D28FF14C7DB11'
$pin = Get-Content -Raw -LiteralPath "$root/$lock" | ConvertFrom-Json -AsHashtable
# Manager locks wrap the managed package in checkout-specific adoption metadata.
# This branch is reachable only after the exact approved lock digest matched.
if ($pin.schemaVersion -eq 2) { $pin = $pin.package }
foreach ($entry in $pin.files.GetEnumerator()) {
    Assert-PinnedFile $entry.Key $entry.Value
}

. "$root/tools/engineering/Modules.ps1"
$declaration = Get-Content -Raw -LiteralPath "$root/.agents/framework.json"
$selection = Read-PraxisProject "$root/.agents/framework" $declaration
if (($selection.modules -join ',') -cne ($pin.modules -join ',') -or
    $selection.profile.verificationAdapter -cne 'tools/project/Verify-Praxis.ps1' -or
    $selection.profile.interactiveTests -cne 'explicit' -or
    $selection.profile.independentReview -cne 'requiredForImplementation' -or
    $selection.profile.finalRequiresFull -ne $false) {
    throw 'Project declaration differs from the approved development profile.'
}
$skills = @($pin.files.Keys -clike '.agents/skills/*/SKILL.md')
Write-Host "Verified Praxis $($pin.frameworkVersion), $($pin.files.Count) managed files and $($skills.Count) pinned skills."
if ($PassThru) { $pin }

function Invoke-ProjectCheck([string] $Script) {
    & pwsh -NoProfile -File "$root/$Script"
    if ($LASTEXITCODE -ne 0) { throw "$Script failed ($LASTEXITCODE)" }
}

if ($Suite -in 'Quality','All') {
    Invoke-ProjectCheck 'tools/project/Test-CodeQuality.ps1'
}
if ($Suite -in 'Installer','All') {
    & dotnet test "$root/Praxis.slnx" -c Release
    if ($LASTEXITCODE -ne 0) { throw "Installer tests failed ($LASTEXITCODE)" }
}
if ($Suite -in 'Framework','All') {
    Invoke-ProjectCheck 'tests/DevelopmentPin.ps1'
    Invoke-ProjectCheck 'tests/Compatibility.ps1'
    Invoke-ProjectCheck 'tests/Candidate.ps1'
}
if ($Suite -in 'Pilot','All') { Invoke-ProjectCheck 'tests/Run.ps1' }
if ($Suite -in 'Submission','All') { Invoke-ProjectCheck 'experiments/Submission/Test-Example.ps1' }
