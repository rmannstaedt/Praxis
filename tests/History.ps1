. "$root/src/ReviewHistory.ps1"

function New-Trial($State, $Run = 'a', $Proposal = 'tree1', $Scope = 'Full') {
    $request = [ordered]@{
        runId=$Run; policyId='policy'; planId='plan'; frameworkVersion='1'; proposalId=$Proposal
        evidenceId='evidence'; reviewScope=$Scope; testScope='Full'; purpose='Correction'
        prior=$State.open; previous=$State.previous; priorCoverage=$State.full; reason='bounded'
    }
    $decision = [ordered]@{
        runId=$Run; policyId='policy'; scope=$Proposal; evidenceId='evidence'; reviewScope=$Scope
        testScope='Full'; purpose='Correction'; coverage='callers'; limitations='none'
        verdict='block'; blockers=@('wrong result'); dispositions=@(); retained=@()
    }
    if ($Scope -eq 'Focused') {
        $decision.verdict = 'pass'
        $decision.blockers = @()
        $decision.dispositions = @(@{id='a-1';status='resolved';evidence='test';replacement=0})
        $decision.retained = @(@{runId='a';evidence='delta leaves consumers unchanged'})
    }
    return @{request=$request;decision=$decision}
}

function New-BlockedTrial {
    $state = New-ReviewHistory
    $first = New-Trial $state
    Add-ReviewDecision $state $first.request $first.decision
    $state
}

Test-Case 'Restart recovers the open finding and chains the correction' {
    $file = [IO.Path]::GetTempFileName()
    try {
        $state = New-ReviewHistory
        $first = New-Trial $state
        Save-ReviewDecision $file $state $first.request $first.decision
        $state = Read-ReviewHistory $file
        Assert-Equal $state.open['a-1'] 'wrong result' 'original obligation'
        $next = New-Trial $state 'b' 'tree2' 'Focused'
        Save-ReviewDecision $file $state $next.request $next.decision
        $restored = Read-ReviewHistory $file
        Assert-Equal $restored.open.Count 0 'cleared'
        Assert-Equal $restored.previous $state.previous 'digest'
        $lines = [IO.File]::ReadAllLines($file)
        [IO.File]::WriteAllText($file, $lines[1])
        Assert-Throws { Read-ReviewHistory $file } 'history mismatch'
        [IO.File]::WriteAllText($file, $lines[0].Replace('wrong result','replacement'))
        Assert-Throws { Read-ReviewHistory $file } 'digest mismatch'
    } finally { [IO.File]::Delete($file) }
}
foreach ($field in 'runId','scope','policyId','reviewScope','purpose','testScope','evidenceId') {
    Test-Case "Reject stale reviewer $field" {
        $state = New-ReviewHistory
        $trial = New-Trial $state
        $trial.decision[$field] = 'stale'
        Assert-Throws { Add-ReviewDecision $state $trial.request $trial.decision } 'mismatch'
    }
}
foreach ($status in 'unresolved','partially resolved','superseded','other') {
    Test-Case "Refuse pass with $status finding" {
        $state = New-BlockedTrial
        $trial = New-Trial $state 'b' 'tree2' 'Focused'
        $trial.decision.dispositions[0].status = $status
        Assert-Throws { Add-ReviewDecision $state $trial.request $trial.decision } 'open findings|new blocker|Unknown disposition'
        Assert-Equal $state.open.Count 1 'still blocked'
    }
}
Test-Case 'Supersession transfers the obligation and invalidation requires evidence' {
    $state = New-BlockedTrial
    $trial = New-Trial $state 'b' 'tree2' 'Focused'
    $trial.decision.dispositions[0].status = 'superseded'
    $trial.decision.dispositions[0].replacement = 1
    $trial.decision.verdict = 'block'
    $trial.decision.blockers = @('root cause')
    Add-ReviewDecision $state $trial.request $trial.decision
    Assert-Equal @($state.open.Keys) @('b-1') 'replacement'
    $last = New-Trial $state 'c' 'tree3' 'Focused'
    $last.decision.dispositions[0] = @{id='b-1';status='invalidated';evidence='';replacement=0}
    Assert-Throws { Add-ReviewDecision $state $last.request $last.decision } 'unevidenced'
    $last.decision.dispositions[0].evidence = 'contradicted by test'
    Add-ReviewDecision $state $last.request $last.decision
    Assert-Equal $state.open.Count 0 'invalidation'
}
Test-Case 'Reject repeated proposal, incomplete disposition and unsupported retention' {
    $state = New-BlockedTrial
    $trial = New-Trial $state 'b' 'tree1' 'Focused'
    Assert-Throws { Assert-ReviewRequest $state $trial.request } 'Unchanged'
    $trial = New-Trial $state 'b' 'tree2' 'Focused'
    $trial.decision.retained = @()
    Assert-Throws { Add-ReviewDecision $state $trial.request $trial.decision } 'retained coverage'
    $trial.decision.dispositions = @()
    Assert-Throws { Add-ReviewDecision $state $trial.request $trial.decision } 'Missing prior'
}

Test-Case 'A historical finding survives restart without changing the blind decision' {
    $file = [IO.Path]::GetTempFileName()
    try {
        $state = New-ReviewHistory
        $first = New-Trial $state
        Save-ReviewDecision $file $state $first.request $first.decision
        $before = [IO.File]::ReadAllLines($file)[0]
        $finding = [ordered]@{id='external-old';source='earlier report';text='missed';proposalId='tree1';previous=$state.previous}
        Save-ExternalFinding $file $state $finding
        $restored = Read-ReviewHistory $file
        Assert-Equal $restored.open.Count 2 'two independent findings'
        Assert-Equal ([IO.File]::ReadAllLines($file)[0]) $before 'original retained'
        Assert-Throws { Add-ExternalFinding $restored $finding } 'Invalid or duplicate'
        $next = New-Trial $restored 'b' 'tree2' 'Focused'
        Assert-Throws { Add-ReviewDecision $restored $next.request $next.decision } 'Missing prior'
    } finally { [IO.File]::Delete($file) }
}

Test-Case 'Only a fresh Full decision on the final proposal satisfies strict closure' {
    $state = New-BlockedTrial
    $next = New-Trial $state 'b' 'tree2' 'Focused'
    Add-ReviewDecision $state $next.request $next.decision
    $ordinary = Get-ClosureStatus $state $next.request $next.decision 'tree2' 'evidence'
    Assert-Equal $ordinary.ordinary $true 'ordinary accepted'
    Assert-Equal $ordinary.exactFinalFull $false 'strict pending'
    Assert-Throws { Get-ClosureStatus $state $next.request $next.decision 'other' 'evidence' } 'Stale'
    Assert-Throws { Get-ClosureStatus $state $next.request $next.decision 'tree2' 'other' } 'Stale'
    $final = New-Trial $state 'c' 'tree2'
    $final.request.purpose = $final.decision.purpose = 'Final'
    $final.decision.verdict = 'pass'
    $final.decision.blockers = @()
    Add-ReviewDecision $state $final.request $final.decision
    $strict = Get-ClosureStatus $state $final.request $final.decision 'tree2' 'evidence'
    Assert-Equal $strict.exactFinalFull $true 'exact final revision'
    Assert-Throws { Get-ClosureStatus $state $next.request $next.decision 'tree2' 'evidence' } 'Stale'
}

Test-Case 'A later Full block reopens ordinary acceptance and both reviews need coverage' {
    $state = New-BlockedTrial
    $pass = New-Trial $state 'b' 'tree2' 'Focused'
    Add-ReviewDecision $state $pass.request $pass.decision
    Assert-Equal (Get-ClosureStatus $state $pass.request $pass.decision 'tree2' 'evidence').ordinary $true 'first pass'

    $strict = New-Trial $state 'c' 'tree2'
    $strict.request.purpose = $strict.decision.purpose = 'Final'
    $strict.request.reason = 'Plan requires Full on the exact final revision'
    $strict.decision.blockers = @('stop delayed','healthy rows stalled')
    Add-ReviewDecision $state $strict.request $strict.decision
    $closed = Get-ClosureStatus $state $strict.request $strict.decision 'tree2' 'evidence'
    Assert-Equal @($closed.ordinary,$closed.exactFinalFull) @($false,$false) 'both pending'
    Assert-Throws { Get-ClosureStatus $state $pass.request $pass.decision 'tree2' 'evidence' } 'Stale receipt'
    Assert-Throws { Assert-ReviewRequest $state (New-Trial $state 'd' 'tree2' 'Focused').request } 'Unchanged rejected'

    $retry = New-Trial $state 'd' 'tree3' 'Focused'
    $retry.decision.dispositions = @(
        @{id='c-1';status='resolved';evidence='stop acknowledged while offline';replacement=0}
        @{id='c-2';status='resolved';evidence='other rows finished before restart';replacement=0}
    )
    Assert-Throws { Add-ReviewDecision $state $retry.request $retry.decision } 'Missing retained coverage'
    Assert-Equal @($state.open.Keys) @('c-1','c-2') 'both obligations preserved'
    $retry.decision.retained += @{runId='c';evidence='only scheduling changed, unchanged admission remains covered'}
    Add-ReviewDecision $state $retry.request $retry.decision
    $corrected = Get-ClosureStatus $state $retry.request $retry.decision 'tree3' 'evidence'
    Assert-Equal @($corrected.ordinary,$corrected.exactFinalFull) @($true,$false) 'fresh ordinary pass only'
}

Test-Case 'A partial correction with no new defect remains blocked on the same ID' {
    $state = New-BlockedTrial
    $next = New-Trial $state 'b' 'tree2' 'Focused'
    $next.decision.verdict = 'block'
    $next.decision.dispositions[0].status = 'partially resolved'
    Add-ReviewDecision $state $next.request $next.decision
    Assert-Equal @($state.open.Keys) @('a-1') 'same obligation'
    Assert-Equal $state.rejected @('tree1','tree2') 'rejection history'
    $retry = New-Trial $state 'c' 'tree3' 'Focused'
    $retry.request.priorCoverage = @()
    Assert-Throws { Add-ReviewDecision $state $retry.request $retry.decision } 'history mismatch'
}
