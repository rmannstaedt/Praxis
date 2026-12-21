#requires -Version 7.4
# Replay local evidence without invoking a reviewer or building the proposal.
param([Parameter(Mandatory)][string]$Lab)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/Lab.ps1"
. "$PSScriptRoot/../../src/ReviewHistory.ps1"
. "$PSScriptRoot/../../src/IndependentReview.ps1"

$history = "$Lab/history.jsonl"
$state = Read-ReviewHistory $history
Assert-LabHistory $Lab $state
$proofs = @{}
foreach ($dir in Get-ChildItem -LiteralPath $Lab -Directory) {
    if (!(Test-Path -LiteralPath "$dir/verified.json") -or !(Test-Path -LiteralPath "$dir/input.json")) { continue }
    $proposal = Get-Content -Raw -LiteralPath "$dir/input.json" | ConvertFrom-Json
    $proof = Assert-Verified $dir.FullName $proposal
    $proofs[$proof] = $proposal
}
$replayed = New-ReviewHistory
foreach ($line in [IO.File]::ReadAllLines($history)) {
    $record = $line | ConvertFrom-Json -AsHashtable
    if ($record.Contains('finding')) {
        Add-ExternalFinding $replayed $record.finding
        continue
    }
    $request = $record.request
    if ($request.runId -cnotmatch '^[a-f0-9]{32}$') { throw 'Invalid run path' }
    $dir = "$Lab/$($request.runId)"
    $proposal = $proofs[$request.evidenceId]
    if (!$proposal -or $proposal.Scope -cne $request.proposalId) { throw 'Missing verified proposal' }
    $refs = Invoke-GateGit -C "$dir/repository.git" rev-parse refs/review/parent refs/review/proposal
    if (($refs -join '-') -cne $proposal.Scope) { throw 'Review refs changed' }
    foreach ($path in 'work','recheck/work') {
        if ((Get-ExportFingerprint "$dir/$path") -cne $proposal.Fingerprint) { throw "Stale export $dir/$path" }
    }
    $sent = Get-Content -Raw -LiteralPath "$dir/request.json" | ConvertFrom-Json -AsHashtable
    $received = Read-IndependentDecision "$dir/reviewer/review.json" "$dir/result.schema.json"
    if ((Get-EvidenceId @($sent,$received)) -cne $record.digest) { throw 'Run no longer matches journal' }
    Add-ReviewDecision $replayed $sent $received
    $receipt = Get-ClosureStatus $replayed $sent $received $proposal.Scope $request.evidenceId
    $saved = Get-Content -Raw -LiteralPath "$dir/experiment.json" | ConvertFrom-Json -AsHashtable
    if ((Get-EvidenceId $receipt) -cne (Get-EvidenceId $saved)) { throw 'Closure policy evidence mismatch' }
    $outcome = Get-Content -Raw -LiteralPath "$dir/outcome.json" | ConvertFrom-Json
    if ($outcome.digest -cne $record.digest -or $outcome.verdict -cne $received.verdict) { throw 'Outcome mismatch' }
    [pscustomobject]@{
        Run = $request.runId
        Review = $request.reviewScope
        Tests = $request.testScope
        Verdict = $received.verdict
        Seconds = $outcome.seconds
        Ordinary = $receipt.ordinary
        ExactFinalFull = $receipt.exactFinalFull
    }
}
if (!$state.attempts.Count) { throw 'No review evidence' }
Write-Host "Validated $($state.attempts.Count) independent attempts. Open findings $($state.open.Count)."
