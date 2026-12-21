#requires -Version 7.4
# Apply only the new tests in a separate directory. A setup error must never count as a reproduction.
param([Parameter(Mandatory)][string]$Lab)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/Evidence.ps1"
$Lab = (Resolve-Path -LiteralPath $Lab).ProviderPath
$first = Get-Content -LiteralPath "$Lab/history.jsonl" -First 1 | ConvertFrom-Json -AsHashtable
Assert-ExampleProof "$Lab/first" $first.request.proposalId $first.request.evidenceId
$dir = "$Lab/regression-$([guid]::NewGuid().ToString('N'))"
$before = Export-ExampleTree "$Lab/first/repository.git" $dir
if ($before -cne (Get-ExampleFingerprint "$Lab/first/tests")) { throw 'Wrong regression base' }
$expected = Test-OriginalFailures $dir
$expected | ConvertTo-Json | Set-Content -LiteralPath "$dir.json"
Write-Host "Original tree with tests only: $dir"
