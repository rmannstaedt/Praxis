# Stage one prevents an ownership conflict from writing. Stage two consumes
# a status to decide if retry is safe. A regression test joins them on repair.
function New-Submission([switch] $Broken) {
    [ordered]@{
        refusal = if ($Broken) { 'Unknown' } else { 'NotWritten' }
        regression = !$Broken
        receiptFirst = $true
    }
}

function Get-SubmissionResult($Model, [bool] $Busy, [bool] $Receipt) {
    if ($Receipt -and $Model.receiptFirst) { return 'Committed' }
    if ($Busy) { return $Model.refusal }
    return 'Submitted'
}

function Get-ClientAction($Result) {
    switch ($Result) {
        'NotWritten' { 'Retry' }
        'Unknown' { 'Reconcile' }
        default { 'Continue' }
    }
}

function Test-SubmissionSuites($Request) {
    $observed = @{}
    foreach ($suite in $Request.suites) {
        switch ($suite) {
            'Ownership' {
                Assert-Equal ((Get-SubmissionResult $model $true $false) -ne 'Submitted') $true 'no write when busy'
                Assert-Equal (Get-SubmissionResult $model $false $false) 'Submitted' 'normal write'
            }
            'Client' {
                Assert-Equal (Get-ClientAction 'NotWritten') 'Retry' 'known refusal'
                Assert-Equal (Get-ClientAction 'Unknown') 'Reconcile' 'unknown write'
                if ($model.regression) {
                    Assert-Equal (Get-ClientAction (Get-SubmissionResult $model $true $false)) 'Retry' 'actual refusal reaches caller'
                }
            }
            'Receipts' { Assert-Equal (Get-SubmissionResult $model $true $true) 'Committed' 'receipt wins' }
            default { throw "Unknown simulated suite $suite" }
        }
        $observed[$suite] = 'pass'
    }
    @{
        runId = $Request.runId
        proposalId = $Request.proposalId
        policyId = $Request.policyId
        testScope = $Request.testScope
        suites = $observed
    }
}

function Get-FixtureVerdict($Context, $Evidence, $History) {
    if ((Get-EvidenceId $Evidence) -cne $Context.evidenceId) { throw 'Reviewer received different verification' }
    if ($Context.reviewScope -eq 'Full' -and !$Context.reason) { throw 'No Full reason before review' }
    $defects = @(
        if ((Get-ClientAction (Get-SubmissionResult $model $true $false)) -ne 'Retry') {
            @{ id = 'R1'; detail = 'Refusal is indistinguishable from an uncertain write at the retry decision' }
        }
        if (!$model.receiptFirst) { @{ id = 'R2'; detail = 'Committed receipt lost on busy route' } }
    )
    $dispositions = @(
        if (!$defects.Count -and $History.open.Contains('R1')) {
            @{ id = 'R1'; suite = 'Client'; evidence = 'Busy refusal now returns NotWritten. Client regression verifies Retry.' }
        }
        if (!$defects.Count -and $History.open.Contains('R2')) {
            @{ id = 'R2'; suite = 'Receipts'; evidence = 'Existing receipt checked before ownership.' }
        }
    )
    $retained = @(
        if ($Context.reviewScope -eq 'Focused') {
            foreach ($earlier in $History.rejected.Values) {
                if ($earlier.reviewScope -eq 'Full' -and $model.receiptFirst -and !$History.open.Contains('R2')) {
                    @{
                        proposalId = $earlier.proposalId
                        justification = 'Receipt lookup and ownership rules unchanged. Rechecked refusal and its client. No live storage coverage.'
                    }
                }
            }
        }
    )
    @{
        context = $Context
        verdict = if ($defects.Count) { 'reject' } else { 'pass' }
        blockers = $defects
        dispositions = $dispositions
        retained = $retained
    }
}

function New-Scenario([switch] $Strict) {
    New-SimulatedSession 'pilot/submission' @('Ownership','Client') @('Ownership','Client','Receipts') -FinalRequiresFull:$Strict
}

function Invoke-Scenario {
    param(
        $Session, $Purpose, $Conditions = @{},
        [scriptblock] $Reviewer = { Get-FixtureVerdict @args },
        [scriptblock] $Verify = { Test-SubmissionSuites @args },
        [string] $ImpactReason
    )
    $outcome = Invoke-SimulatedReview -Session $Session -Purpose $Purpose -Conditions $Conditions `
        -ReadProposalId { "parent-01-$(Get-EvidenceId $model)" } -Reviewer $Reviewer -Verify $Verify -ImpactReason $ImpactReason
    $r = $outcome.request
    $count = @($Session.attempts | Where-Object reviewStarted).Count
    Write-Host "SIMULATED $($r.proposalId) $Purpose | reviews=$count | $($r.reviewScope) ($($r.reason)) | tests $($r.testScope) ($($r.testReason)) | $($outcome.status) $($outcome.detail)"
    if ($outcome.receipt) {
        foreach ($record in $outcome.receipt.dispositions) {
            Write-Host "  $($record.finding.id) $($record.disposition.evidence)"
        }
    }
    return $outcome
}
