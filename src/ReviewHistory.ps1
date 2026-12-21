# Independent attempts only. Supersession transfers the obligation to a named new blocker.
. "$PSScriptRoot/Review.ps1"

function New-ReviewHistory {
    [ordered]@{ open = [ordered]@{}; rejected = @(); full = @(); attempts = @(); sources = @(); previous = '' }
}

# A separate source can add obligations after the blind review without changing its verdict.
function Add-ExternalFinding($State,$Finding) {
    if (!$State.full.Count -or $Finding.proposalId -cne $State.full[0].proposalId -or
        $Finding.previous -cne $State.previous -or $Finding.id -cin $State.sources -or
        $Finding.id -cnotmatch '^external-[a-zA-Z0-9-]+$' -or
        [string]::IsNullOrWhiteSpace($Finding.source) -or [string]::IsNullOrWhiteSpace($Finding.text)) {
        throw 'Invalid or duplicate external finding'
    }
    $State.open[$Finding.id] = "$($Finding.source) — $($Finding.text)"
    $State.sources += $Finding.id
    if ($Finding.proposalId -cnotin $State.rejected) { $State.rejected += $Finding.proposalId }
    $State.previous = Get-EvidenceId $Finding
}

function Save-ExternalFinding($File,$State,$Finding) {
    Add-ExternalFinding $State $Finding
    $entry = [ordered]@{finding=$Finding;digest=$State.previous}
    [IO.File]::AppendAllText($File, (ConvertTo-Json $entry -Depth 20 -Compress) + [Environment]::NewLine)
}

function Assert-ReviewRequest($State,$Request) {
    if ($Request.proposalId -cin $State.rejected) { throw 'Unchanged rejected proposal' }
    if ($Request.runId -cin $State.attempts) { throw 'Duplicate run identity' }
    if ($Request.previous -cne $State.previous -or (Get-EvidenceId $Request.prior) -cne (Get-EvidenceId $State.open) -or
        (Get-EvidenceId $Request.priorCoverage) -cne (Get-EvidenceId $State.full)) {
        throw 'Prior review history mismatch'
    }
    if ($Request.reviewScope -ceq 'Focused' -and !$State.full.Count) { throw 'Missing prior Full coverage for correction' }
    foreach ($item in $State.full) {
        Assert-MatchingFields $item $Request @('planId','policyId','frameworkVersion') 'Coverage'
    }
}

function Add-ReviewDecision($State,$Request,$Decision) {
    Assert-ReviewRequest $State $Request
    Assert-MatchingFields $Request $Decision @('runId','policyId','reviewScope','testScope','evidenceId','purpose') 'Reviewer'
    if ($Decision.scope -cne $Request.proposalId) { throw 'Proposal identity mismatch' }
    if ($Decision.verdict -cnotin 'pass','block' -or [string]::IsNullOrWhiteSpace($Decision.coverage) -or
        [string]::IsNullOrWhiteSpace($Decision.limitations)) { throw 'Missing coverage or invalid verdict' }
    $open = [ordered]@{}
    $seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($item in $Decision.dispositions) {
        if ($item.id -cnotin @($State.open.Keys) -or !$seen.Add($item.id) -or
            [string]::IsNullOrWhiteSpace($item.evidence)) { throw 'Unknown, repeated or unevidenced disposition' }
        switch -CaseSensitive ($item.status) {
            'resolved' { }
            'invalidated' { }
            'superseded' {
                if ($item.replacement -lt 1 -or $item.replacement -gt $Decision.blockers.Count) {
                    throw 'Superseded finding requires a new blocker'
                }
            }
            { $_ -cin 'partially resolved','unresolved' } { $open[$item.id] = $State.open[$item.id] }
            default { throw 'Unknown disposition' }
        }
    }
    if ($seen.Count -ne $State.open.Count) { throw 'Missing prior disposition' }
    if ($Request.reviewScope -ceq 'Focused') {
        $retained = @($Decision.retained)
        if ($retained.Count -ne $State.full.Count) { throw 'Missing retained coverage' }
        foreach ($past in $State.full) {
            $matching = @($retained | Where-Object { $_.runId -ceq $past.runId -and ![string]::IsNullOrWhiteSpace($_.evidence) })
            if ($matching.Count -ne 1) { throw 'Incorrect retained coverage' }
        }
    }
    $i = 0
    foreach ($blocker in $Decision.blockers) {
        if ([string]::IsNullOrWhiteSpace($blocker)) { throw 'Empty blocker' }
        $i++
        $open["$($Request.runId)-$i"] = $blocker
    }
    if (($Decision.verdict -ceq 'pass') -ne ($open.Count -eq 0)) { throw 'Verdict conflicts with open findings' }
    if ($Decision.verdict -ceq 'block') { $State.rejected += $Request.proposalId }
    if ($Request.reviewScope -ceq 'Full') {
        $State.full += [ordered]@{
            runId = $Request.runId
            proposalId = $Request.proposalId
            planId = $Request.planId
            policyId = $Request.policyId
            frameworkVersion = $Request.frameworkVersion
            testScope = $Request.testScope
            evidenceId = $Request.evidenceId
            coverage = $Decision.coverage
            limitations = $Decision.limitations
            findings = $Decision.blockers
        }
    }
    $State.open = $open
    $State.attempts += $Request.runId
    $State.previous = Get-EvidenceId @($Request,$Decision)
}

# The policy comparison is made on a newly verified result for this proposal.
function Get-ClosureStatus($State,$Request,$Decision,$ProposalId,$EvidenceId) {
    if ($Request.proposalId -cne $ProposalId -or $Request.evidenceId -cne $EvidenceId -or
        $State.previous -cne (Get-EvidenceId @($Request,$Decision))) { throw 'Stale receipt' }
    $clear = $Decision.verdict -ceq 'pass' -and !$State.open.Count
    [ordered]@{
        proposalId = $ProposalId
        evidenceId = $EvidenceId
        runId = $Request.runId
        policyId = $Request.policyId
        planId = $Request.planId
        frameworkVersion = $Request.frameworkVersion
        reviewScope = $Request.reviewScope
        testScope = $Request.testScope
        purpose = $Request.purpose
        reason = $Request.reason
        retained = $Decision.retained
        limitations = $Decision.limitations
        ordinary = $clear
        exactFinalFull = $clear -and $Request.reviewScope -ceq 'Full' -and $Request.purpose -ceq 'Final'
        digest = $State.previous
    }
}

function Read-ReviewHistory($File) {
    $state = New-ReviewHistory
    if (Test-Path -LiteralPath $File) {
        foreach ($line in [IO.File]::ReadAllLines($File)) {
            $entry = $line | ConvertFrom-Json -AsHashtable
            if ($entry.Contains('finding')) { Add-ExternalFinding $state $entry.finding }
            else { Add-ReviewDecision $state $entry.request $entry.decision }
            if ($entry.digest -cne $state.previous) { throw 'Review history digest mismatch' }
        }
    }
    return $state
}

function Save-ReviewDecision($File,$State,$Request,$Decision) {
    Add-ReviewDecision $State $Request $Decision
    $entry = [ordered]@{request=$Request;decision=$Decision;digest=$State.previous}
    [IO.File]::AppendAllText($File, (ConvertTo-Json $entry -Depth 20 -Compress) + [Environment]::NewLine)
}
