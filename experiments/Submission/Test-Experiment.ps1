#requires -Version 7.4
# Replay the stored evidence in a new process. No CLI invocation and no execution of code in the archive.
param([Parameter(Mandatory)][string]$Lab)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/Evidence.ps1"

function Assert-Refused([string]$Name,[scriptblock]$Operation,[string]$Expected) {
    $message = $null
    try { $null = & $Operation } catch { $message = $_.Exception.Message }
    if ($message -cne $Expected) { throw "Expected $Expected for $Name. Actual error: $message" }
    Write-Host "Refused $Name"
}

$Lab = (Resolve-Path -LiteralPath $Lab).ProviderPath
$file = "$Lab/history.jsonl"
$stored = Read-ReviewHistory $file
$records = @(Get-Content -LiteralPath $file | ConvertFrom-Json -AsHashtable)
$state = New-ReviewHistory
if (!$stored.attempts.Count) { throw 'No independent decisions to replay' }
Assert-RunInventory $Lab $stored
$checks = @()
foreach ($record in $records) {
    if ($record.Contains('finding')) {
        Add-ExternalFinding $state $record.finding
        continue
    }
    $n = $state.attempts.Count
    $id = $record.request.runId
    if ($id -cnotmatch '^[a-f0-9]{32}$' -or $n -gt 2) { throw 'Unexpected run' }
    $dir = "$Lab/$id"
    $request = Get-Content -Raw -LiteralPath "$dir/request.json" | ConvertFrom-Json -AsHashtable
    $decision = Read-IndependentDecision "$dir/reviewer/review.json" "$dir/result.schema.json"
    if ((Get-EvidenceId @($request,$decision)) -cne $record.digest) { throw 'Saved review differs from history' }
    $purpose = @('Implementation','Correction','Final')[$n]
    $route = Get-ReviewRoute $purpose @{
        stageRequiresFull = $n -eq 0
        finalRequiresFull = $n -eq 2
        allTestsNeeded = $true
    }
    if ($request.planId -cne '003/1' -or $request.purpose -cne $purpose -or
        $request.reviewScope -cne $route.reviewScope -or $request.reason -cne $route.reason -or
        $request.testScope -cne $route.testScope -or $request.testReason -cne $route.testReason) {
        throw 'Unexpected review or test policy'
    }
    $proofDir = if ($n -eq 0) { "$Lab/first" } else { "$Lab/second" }
    Assert-ExampleProof $proofDir $request.proposalId $request.evidenceId
    $proof = Get-Content -Raw -LiteralPath "$dir/verified.json" | ConvertFrom-Json -AsHashtable
    if ((Get-EvidenceId $proof) -cne $request.evidenceId -or
        (Get-ExampleId "$dir/repository.git") -cne $request.proposalId -or
        (Get-ExampleFingerprint "$dir/work") -cne $proof.fingerprint -or
        (Get-ExampleFingerprint "$dir/recheck") -cne $proof.fingerprint) { throw 'Review copy mismatch' }
    if ($n -gt 0) {
        $prev = Invoke-TreeGit "$dir/repository.git" @('rev-parse','refs/review/previous')
        if ("$($request.proposalId.Split('-')[0])-$prev" -cne $state.full[0].proposalId -or
            (Get-FileHash "$dir/correction.diff").Hash -cne (Get-FileHash "$proofDir/correction.diff").Hash) {
            throw 'Unexpected correction base or delta'
        }
    }
    if ($n -eq 1) {
        $bad = Copy-ReviewData $decision
        $bad.scope = $state.full[0].proposalId
        Assert-Refused 'decision for earlier tree' { Add-ReviewDecision $state $request $bad } 'Proposal identity mismatch'
        foreach ($field in 'policyId','reviewScope','runId','testScope','evidenceId') {
            $bad = Copy-ReviewData $decision
            $bad[$field] = 'changed'
            Assert-Refused "changed $field" { Add-ReviewDecision $state $request $bad } "Reviewer mismatched or missing $field"
        }
        $bad = Copy-ReviewData $decision
        $bad.retained = @()
        Assert-Refused 'missing coverage' { Add-ReviewDecision $state $request $bad } 'Missing retained coverage'
        $bad = Copy-ReviewData $decision
        $bad.dispositions = @()
        Assert-Refused 'missing dispositions' { Add-ReviewDecision $state $request $bad } 'Missing prior disposition'
        Assert-Refused 'old verification on correction' {
            Assert-ExampleProof "$Lab/first" $request.proposalId $request.evidenceId
        } 'Verification mismatch'
    }
    if ($n -eq 2) {
        if (!$checks[1].Ordinary -or $checks[1].ExactFinalFull -or
            $request.proposalId -cne $prior.request.proposalId -or $request.evidenceId -cne $prior.request.evidenceId) {
            throw 'Final review must follow a Focused pass on identical evidence'
        }
    }
    Add-ReviewDecision $state $request $decision
    $receipt = Get-ClosureStatus $state $request $decision $request.proposalId $request.evidenceId
    $saved = Get-Content -Raw -LiteralPath "$dir/receipt.json" | ConvertFrom-Json -AsHashtable
    $result = Get-Content -Raw -LiteralPath "$dir/outcome.json" | ConvertFrom-Json -AsHashtable
    if ((Get-EvidenceId $saved) -cne (Get-EvidenceId $receipt) -or $result.verdict -cne $decision.verdict -or
        (Get-EvidenceId $result.open) -cne (Get-EvidenceId $state.open) -or
        $result.ordinary -ne $receipt.ordinary -or $result.exactFinalFull -ne $receipt.exactFinalFull) {
        throw 'Receipt or outcome mismatch'
    }
    if ($decision.verdict -ceq 'block') {
        Assert-Refused 'unchanged rejected proposal' { Assert-ReviewRequest $state $request } 'Unchanged rejected proposal'
    }
    if ($n -eq 2) {
        Assert-Refused 'superseded Focused receipt on the same tree' {
            Get-ClosureStatus $state $prior.request $prior.decision $request.proposalId $request.evidenceId
        } 'Stale receipt'
    }
    $tokens = @((Get-Content -LiteralPath "$dir/review.log" -Tail 6) -match '^[0-9,]+$')
    $checks += [pscustomobject]@{
        Run=$id; Review=$request.reviewScope; Tests=$proof.passed; Verdict=$decision.verdict
        Open=$state.open.Count; Ordinary=$receipt.ordinary; ExactFinalFull=$receipt.exactFinalFull
        Seconds=$result.seconds; Tokens=$tokens -join ' '
    }
    $prior = $record
}
if ($state.previous -cne $stored.previous) { throw 'Restored history mismatch' }
Write-Host "Validated $($checks.Count) independent attempts. Open findings $($state.open.Count)."
$checks
