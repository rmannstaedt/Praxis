#requires -Version 7.0
param([ValidateSet('P1','P2','P3','History')][string[]] $Stage = @('P1','P2','P3','History'))

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path $PSScriptRoot
. "$root/src/Decisions.ps1"

function Assert-Equal($Actual, $Expected, [string] $Label) {
    $left = ConvertTo-Json -InputObject $Actual -Compress -Depth 20
    $right = ConvertTo-Json -InputObject $Expected -Compress -Depth 20
    if ($left -cne $right) { throw "$Label expected $right, got $left" }
}

function Assert-Throws([scriptblock] $Action, [string] $Pattern) {
    try { $null = & $Action }
    catch {
        if ($_.Exception.Message -match $Pattern) { return }
        throw
    }
    throw "Expected error matching '$Pattern'"
}

$passed = [Collections.Generic.List[string]]::new()
function Test-Case([string] $Name, [scriptblock] $Body) {
    try { & $Body }
    catch { Write-Host "FAIL $Name"; throw }
    $passed.Add($Name)
    Write-Host "PASS $Name"
}

foreach ($part in $Stage) {
    $before = $passed.Count
    & "$PSScriptRoot/$part.ps1"
    if ($part -eq 'P2') { Test-Case 'git/disposable trial isolation' { & "$PSScriptRoot/TrialGit.ps1" } }
    Write-Host "$part passed $($passed.Count - $before)"
}
Write-Host "Pilot passed $($passed.Count) tests"
