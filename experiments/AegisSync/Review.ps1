#requires -Version 7.4
param(
    [Parameter(Mandatory)][string]$Lab,
    [Parameter(Mandatory)][ValidatePattern('^[a-z0-9-]+$')][string]$Run,
    [Parameter(Mandatory)][ValidateSet('Initial','Correction','Strict')][string]$Stage,
    [string]$HistoricalReview
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/Lab.ps1"
. "$PSScriptRoot/../../src/Decisions.ps1"
. "$PSScriptRoot/../../src/ReviewHistory.ps1"
. "$PSScriptRoot/../../src/IndependentReview.ps1"

function Import-HistoricalFinding($Path,$State,$File,$Scope) {
    if (!$Path -or (Get-FileHash -LiteralPath $Path).Hash -cne '6237AAD6F381E28363B455B5FBE370C807350E2AF56716AF8DB531442FB71F59') {
        throw 'Supply the pinned historical rejection after blind review'
    }
    $prior = Read-ReviewDecision $Path $Scope "$checkout/tools/architecture/review.schema.json"
    if ($prior.verdict -cne 'block' -or $prior.blockers.Count -ne 1) { throw 'Unexpected historical record' }
    Save-ExternalFinding $File $State ([ordered]@{
        id='external-H7-H9'; source='Historical review e022a51a005949b78659bd0d696a6c21'
        proposalId=$Scope; text=$prior.blockers[0]; previous=$State.previous
    })
}

$lock = [IO.File]::Open("$Lab/review.lock",'OpenOrCreate','ReadWrite','None')
try {
    $history = "$Lab/history.jsonl"
    $state = Read-ReviewHistory $history
    Assert-LabHistory $Lab $state
    if (($Stage -eq 'Initial') -ne (!$state.attempts.Count)) { throw 'Unexpected experiment phase' }
    $runDir = "$Lab/$Run"
    $id = [guid]::NewGuid().ToString('N')
    $dir = "$Lab/$id"
    $inputTree = New-LabExport $dir
    $proofId = Assert-Verified $runDir $inputTree
    $baseline = '3e0938ffdfe4d5e6f408d3148392d5a6a91f0c86'
    if ($Stage -eq 'Initial' -and $inputTree.Tree -cne $baseline) { throw 'Wrong initial tree' }
    if ($Stage -ne 'Initial' -and !$state.sources.Count) {
        Import-HistoricalFinding $HistoricalReview $state $history "$baseCommit-$baseline"
    }
    if ($Stage -eq 'Strict') {
        $last = Get-Content -LiteralPath $history -Tail 1 | ConvertFrom-Json -AsHashtable
        if ($state.open.Count -or $last.request.purpose -cne 'Correction' -or
            !(Get-ClosureStatus $state $last.request $last.decision $inputTree.Scope $proofId).ordinary) {
            throw 'Focused correction acceptance still outstanding'
        }
    }
    $purpose = if ($Stage -eq 'Correction') { 'Correction' } else { 'Final' }
    $route = Get-ReviewRoute $purpose @{
        stageRequiresFull = $Stage -eq 'Initial'
        finalRequiresFull = $Stage -eq 'Strict'
        allTestsNeeded = $true
    }
    $schema = "$dir/result.schema.json"
    New-ResultSchema "$checkout/tools/architecture/review.schema.json" $schema
    $policy = [ordered]@{
        base = $baseCommit
        version = '002.1'
        initial = 'Full'
        correction = 'Focused with prior coverage'
        exactFinal = 'Full'
        verification = 'Full unattended'
    }
    $request = [ordered]@{
        runId = $id
        planId = '002'
        frameworkVersion = $policy.version
        policyId = Get-EvidenceId $policy
        proposalId = $inputTree.Scope
        evidenceId = $proofId
        reviewScope = $route.reviewScope
        purpose = $purpose
        reason = $route.reason
        testScope = $route.testScope
        testReason = $route.testReason
        prior = $state.open
        priorCoverage = $state.full
        previous = $state.previous
    }
    Assert-ReviewRequest $state $request
    New-ReviewRepository $dir "$checkout/.git/objects" $inputTree
    foreach ($file in 'signals.json','suites.json','selection.json','verified.json') {
        Copy-Item -LiteralPath "$runDir/$file" -Destination $dir
    }
    $focus = 'Final whole-solution review. Examine all layers including unchanged areas, cross-stage interactions, safety, architecture and tests. Verify the complete remediation ledger of 26 findings and both regressions against the implementation. Block remaining material defects, including unchanged ones within the remit.'
    if ($Stage -eq 'Correction') {
        $focus = 'Focused independent re-review. Trace corrections.diff from the original proposal, both sources of findings, affected callers, unchanged readers, restart and regression coverage. Address refusal identity, retry decisions, receipt precedence, row progress, lock and outage handling, and uncertain rename recovery. Explain specifically why each prior Full review still covers unaffected areas. Block if coverage cannot be retained. This is a controlled comparison on the same historical closure proposal. The experimental stage record belongs to the external runner. Treat original closure records as historical context.'
        Invoke-GateGit -C "$dir/repository.git" diff --no-ext-diff --no-textconv --no-renames "--output=$dir/corrections.diff" $baseline refs/review/proposal
        if ($state.attempts.Count -gt 1) {
            $last = Get-Content -LiteralPath $history -Tail 1 | ConvertFrom-Json -AsHashtable
            $priorId = $last.request.runId
            if ($priorId -cnotmatch '^[a-f0-9]{32}$' -or $priorId -cne $state.attempts[-1]) { throw 'Unexpected previous run' }
            $priorTree = $last.request.proposalId.Split('-')[1]
            $saved = $env:GIT_ALTERNATE_OBJECT_DIRECTORIES
            try {
                $env:GIT_ALTERNATE_OBJECT_DIRECTORIES = "$Lab/$priorId/objects"
                Invoke-GateGit -C "$dir/repository.git" diff --no-ext-diff --no-textconv --no-renames "--output=$dir/latest.diff" $priorTree refs/review/proposal
            } finally { [Environment]::SetEnvironmentVariable('GIT_ALTERNATE_OBJECT_DIRECTORIES',$saved) }
            $last.decision | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath "$dir/previous.json"
            $focus += ' Read ../latest.diff for the delta from the most recent correction and ../previous.json for its recorded dispositions. Address each currently open ID in request.json. Do not duplicate closed findings.'
        }
    }
    if ($Stage -eq 'Strict') {
        $focus += ' This Whole Solution check is a binding exact-final policy experiment. The historical ledger is unchanged context. Independently inspect the complete proposal including both corrections.'
    }
    $focus | Set-Content -LiteralPath "$dir/focus.txt"
    $request | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath "$dir/request.json"
    $controls = @(Get-ChildItem -LiteralPath $dir -File | Where-Object Extension -in '.json','.txt','.diff')
    $hashes = @(Get-FileHash -LiteralPath $controls.FullName | ForEach-Object Hash)
    Write-Host "Starting $($route.reviewScope) independent review $id"
    $seconds = Invoke-ReadOnlyReviewer $dir $schema (Get-ReviewPrompt)
    if ((Get-FileHash -LiteralPath $controls.FullName | ForEach-Object Hash) -join '/' -cne ($hashes -join '/')) {
        throw 'Review inputs changed'
    }
    $decision = Read-IndependentDecision "$dir/reviewer/review.json" $schema
    if ((Get-ExportFingerprint "$dir/work") -cne $inputTree.Fingerprint -or
        (Assert-Verified $runDir $inputTree) -cne $proofId) { throw 'Evidence changed during review' }
    Assert-LabIdentity $inputTree (New-LabExport "$dir/recheck")
    Save-ReviewDecision $history $state $request $decision
    Get-ClosureStatus $state $request $decision $inputTree.Scope $proofId |
        ConvertTo-Json -Depth 10 | Set-Content -LiteralPath "$dir/experiment.json"
    [ordered]@{seconds=$seconds;digest=$state.previous;verdict=$decision.verdict;open=$state.open} |
        ConvertTo-Json -Depth 8 | Tee-Object -FilePath "$dir/outcome.json"
    if ($decision.verdict -eq 'block') { exit 2 }
} finally { $lock.Dispose() }
