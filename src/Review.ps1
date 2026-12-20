# In-memory pilot protocol. The callbacks are deterministic fixtures, with no
# independent authority. Keep a single session for all attempts on one plan.
function New-SimulatedSession {
    param(
        [Parameter(Mandatory)][string] $PlanId,
        [Parameter(Mandatory)][string[]] $FocusedSuites,
        [Parameter(Mandatory)][string[]] $FullSuites,
        [switch] $FinalRequiresFull
    )
    if (!$FocusedSuites.Count -or @($FocusedSuites.Where({ $_ -cnotin $FullSuites })).Count) {
        throw 'Full inventory must include the mandatory and affected suites'
    }
    $policy = [ordered]@{
        schemaVersion = 1
        frameworkVersion = 'pilot-1.1.0'
        planId = $PlanId
        finalRequiresFull = [bool]$FinalRequiresFull
        focused = $FocusedSuites
        full = $FullSuites
    }
    @{
        policy = $policy
        attempts = [Collections.Generic.List[object]]::new()
        rejected = @{}
        open = @{}
        resolved = [Collections.Generic.List[object]]::new()
    }
}

function Get-EvidenceId($Value) {
    $json = ConvertTo-Json -InputObject $Value -Depth 20 -Compress
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($json)))
}

# Neither fixture gets a live reference to the authoritative request or history.
function Copy-ReviewData($Value) {
    ConvertTo-Json -InputObject $Value -Depth 20 -Compress | ConvertFrom-Json -AsHashtable
}

function Assert-MatchingFields($Expected, $Observed, $Fields, $Source) {
    foreach ($field in $Fields) {
        # PowerShell compares using the left operand's type. Compare the
        # serialized values so true cannot match a non-empty proposal string.
        if ($Observed -isnot [Collections.IDictionary] -or !$Observed.Contains($field) -or
            (ConvertTo-Json -InputObject $Observed[$field] -Compress) -cne
            (ConvertTo-Json -InputObject $Expected[$field] -Compress)) {
            throw "$Source mismatched or missing $field"
        }
    }
}

function Assert-Dispositions($Session, $Verdict, $Request) {
    $seen = @{}
    foreach ($item in $Verdict.dispositions) {
        if (!$Session.open.ContainsKey($item.id) -or $seen.ContainsKey($item.id) -or
            $item.id -cne $Session.open[$item.id].id -or $item.suite -cnotin $Request.suites -or
            $item.evidence -isnot [string] -or [string]::IsNullOrWhiteSpace($item.evidence)) {
            throw "Invalid disposition or missing evidence for $($item.id)"
        }
        $seen[$item.id] = $true
    }
    foreach ($id in $Session.open.Keys) {
        if (!$seen.ContainsKey($id)) { throw "Unresolved blocker $id" }
    }
    if ($Request.reviewScope -eq 'Focused') {
        foreach ($previous in $Session.rejected.Values) {
            if ($previous.reviewScope -ne 'Full') { continue }
            $retained = @($Verdict.retained | Where-Object {
                $_.proposalId -is [string] -and $_.proposalId -ceq $previous.proposalId
            })
            if ($previous.policyId -cne $Request.policyId -or $retained.Count -ne 1 -or
                $retained[0].justification -isnot [string] -or [string]::IsNullOrWhiteSpace($retained[0].justification)) {
                throw "Missing justified retained coverage for $($previous.proposalId)"
            }
        }
    }
}

function Invoke-SimulatedReview {
    param(
        [Parameter(Mandatory)][hashtable] $Session,
        [Parameter(Mandatory)][scriptblock] $ReadProposalId,
        [Parameter(Mandatory)][string] $Purpose,
        [Collections.IDictionary] $Conditions = @{},
        [string] $ImpactReason,
        [Parameter(Mandatory)][scriptblock] $Verify,
        [scriptblock] $Reviewer
    )

    $policy = $Session.policy
    $inputs = @{} + $Conditions
    $inputs.finalRequiresFull = $policy.finalRequiresFull
    $route = Get-ReviewRoute $Purpose $inputs
    $suites = if ($route.testScope -eq 'Full') { ,$policy.full } else { ,$policy.focused }
    $reason = $route.reason
    if ($inputs['unboundedImpact'] -and $ImpactReason) { $reason += ". $ImpactReason" }
    if ($inputs['stageRequiresFull'] -or ($Purpose -eq 'Final' -and $policy.finalRequiresFull)) {
        $reason += " ($($policy.planId))"
    }
    $request = [ordered]@{
        schemaVersion = $policy.schemaVersion
        frameworkVersion = $policy.frameworkVersion
        planId = $policy.planId
        policyId = Get-EvidenceId $policy
        runId = [guid]::NewGuid().ToString('N')
        proposalId = & $ReadProposalId
        purpose = $Purpose
        reviewScope = $route.reviewScope
        reason = $reason
        testScope = $route.testScope
        testReason = $route.testReason
        suites = $suites
    }
    $attempt = [ordered]@{
        simulated = $true
        request = $request
        reviewStarted = $false
        status = 'Pending'
        detail = ''
        receipt = $null
        finalPending = $true
        fullRequirementOutstanding = $route.fullRequirementOutstanding
    }
    $Session.attempts.Add($attempt)
    try {
        if ($request.proposalId -isnot [string] -or [string]::IsNullOrWhiteSpace($request.proposalId)) {
            throw 'Missing proposal identity'
        }
        if ($inputs['unboundedImpact'] -and $route.reviewScope -eq 'Full' -and [string]::IsNullOrWhiteSpace($ImpactReason)) {
            throw 'Name the affected guarantee and explain the unbounded impact'
        }
        if ($Session.rejected.ContainsKey($request.proposalId) -and $Purpose -ne 'Diagnostic') {
            throw 'Unchanged rejected proposal'
        }

        $checks = & $Verify (Copy-ReviewData $request)
        Assert-MatchingFields $request $checks @('runId','proposalId','policyId','testScope') 'Verification'
        if ($checks.suites -isnot [Collections.IDictionary]) { throw 'Missing verification suites' }
        foreach ($name in $suites) {
            if ($checks.suites[$name] -isnot [string] -or $checks.suites[$name] -cne 'pass') {
                throw "Missing or failed suite $name"
            }
        }
        $request.evidenceId = Get-EvidenceId $checks
        $attempt.verification = Copy-ReviewData $checks
        if (!$Reviewer) { throw 'Reviewer unavailable' }
        if (!$request.proposalId.Equals((& $ReadProposalId))) { throw 'Proposal changed before review' }

        $history = Copy-ReviewData @{ open = $Session.open; rejected = $Session.rejected }
        $attempt.reviewStarted = $true
        $response = & $Reviewer (Copy-ReviewData $request) (Copy-ReviewData $checks) $history
        if (!$response) { throw 'Reviewer interrupted without a verdict' }
        Assert-MatchingFields $request $response.context $request.Keys 'Review'
        if ($response.verdict -isnot [string] -or $response.verdict -cnotin 'pass','reject' -or $response.blockers -isnot [array] -or
            $response.dispositions -isnot [array] -or $response.retained -isnot [array] -or
            (($response.verdict -ceq 'pass') -ne ($response.blockers.Count -eq 0))) {
            throw 'Invalid verdict or inconsistent blockers'
        }
        $attempt.verdict = Copy-ReviewData $response
        if ($Purpose -eq 'Diagnostic' -or ($route.fullRequirementOutstanding -and $response.verdict -ceq 'pass')) {
            $attempt.status = 'Diagnostic'
            $attempt.detail = if ($route.fullRequirementOutstanding) { 'Full obligation outstanding' } else { 'Diagnostic only' }
            return $attempt
        }
        if ($response.verdict -ceq 'reject') {
            $findings = @{}
            foreach ($finding in $response.blockers) {
                if ($finding.id -isnot [string] -or $finding.detail -isnot [string] -or
                    [string]::IsNullOrWhiteSpace($finding.id) -or [string]::IsNullOrWhiteSpace($finding.detail) -or
                    $findings.ContainsKey($finding.id)) { throw 'Invalid blocker' }
                $findings[$finding.id] = @{ id = $finding.id; detail = $finding.detail; proposalId = $request.proposalId }
            }
            foreach ($id in $findings.Keys) {
                if (!$Session.open.ContainsKey($id)) { $Session.open[$id] = $findings[$id] }
            }
            $Session.rejected[$request.proposalId] = Copy-ReviewData $request
            $attempt.status = 'Rejected'
            $attempt.detail = "Open blockers $(@($Session.open.Keys | Sort-Object) -join ', ')"
            return $attempt
        }
        Assert-Dispositions $Session $response $request
        if (!$request.proposalId.Equals((& $ReadProposalId))) { throw 'Proposal changed during review' }
        if ((Get-EvidenceId $Session.policy) -cne $request.policyId) { throw 'Policy changed during review' }

        if ($Purpose -ne 'Final' -and $policy.finalRequiresFull) {
            # Keep findings open until a matching final review confirms the
            # dispositions. A subsequent final proposal may differ again.
            $attempt.status = 'Verified'
            $attempt.detail = 'Full verdict still required on the exact final proposal'
            return $attempt
        }
        foreach ($item in $response.dispositions) {
            $Session.resolved.Add(@{
                finding = $Session.open[$item.id]
                disposition = Copy-ReviewData $item
                proposalId = $request.proposalId
                runId = $request.runId
            })
        }
        $Session.open.Clear()
        $attempt.finalPending = $false
        $attempt.status = 'Accepted'
        $attempt.detail = 'Simulated acceptance only'
        $attempt.receipt = Copy-ReviewData @{
            simulated = $true
            request = $request
            verification = $checks
            dispositions = $Session.resolved.ToArray()
            retained = $response.retained
        }
    } catch {
        $attempt.detail = $_.Exception.Message
    }
    return $attempt
}
