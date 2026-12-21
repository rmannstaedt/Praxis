#requires -Version 7.4
# Exercise the maintained fixture and evidence guards without a reviewer or a prior lab.
param([string]$Directory = (Join-Path ([IO.Path]::GetTempPath()) "Praxis cases $([guid]::NewGuid().ToString('N'))"))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/Evidence.ps1"

$Directory = (New-Item -ItemType Directory -Path $Directory).FullName
Write-Host "Disposable verification directory: $Directory"
foreach ($case in 'first','second') {
    $dir = (New-Item -ItemType Directory -Path "$Directory/$case").FullName
    $proof = New-ExampleVerification $dir -Corrected:($case -eq 'second')
    $proofId = Get-EvidenceId $proof
    Assert-ExampleProof $dir $proof.proposalId $proofId
    if ((Export-ExampleTree "$dir/repository.git" "$dir/recheck") -cne $proof.fingerprint) {
        throw 'Verification and review copies differ'
    }
    Write-Host "$case $($proof.proposalId) passed $($proof.passed) checks"
}
$null = Test-OriginalFailures "$Directory/first/recheck"

# Damage only this run's disposable copies. Restore and validate the clean evidence afterwards.
foreach ($path in "$dir/verified.json","$dir/tests/Client.ps1") {
    $bytes = [IO.File]::ReadAllBytes($path)
    $refused = $false
    try {
        if ($path.EndsWith('.json')) {
            $copy = Copy-ReviewData $proof
            $copy.passed++
            $copy | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $path
        } else {
            Add-Content -LiteralPath $path -Value '# Changed after verification'
        }
        try { Assert-ExampleProof $dir $proof.proposalId $proofId }
        catch {
            if ($_.Exception.Message -cne 'Verification mismatch') { throw }
            $refused = $true
        }
    } finally { [IO.File]::WriteAllBytes($path,$bytes) }
    if (!$refused) { throw "Accepted changed $path" }
    Assert-ExampleProof $dir $proof.proposalId $proofId
    Write-Host "Refused changed $([IO.Path]::GetFileName($path))"
}
