. "$root/src/Review.ps1"
. "$PSScriptRoot/ReviewerFixture.ps1"

function Assert-Pending($Result, $Issue) {
    Assert-Equal $Result.status 'Pending' $Result.detail
    Assert-Equal $Result.receipt $null 'no receipt'
    if ($Result.detail -notmatch $Issue) { throw "Expected $Issue, got $($Result.detail)" }
}

function Assert-ReviewSequence($Session, $Expected) {
    $calls = @($Session.attempts | Where-Object reviewStarted | ForEach-Object { $_.request.reviewScope })
    Assert-Equal $calls $Expected 'actual review sequence'
}

Test-Case 'Full rejection, Focused correction closes' {
    $s = New-Scenario
    $model = New-Submission -Broken
    $first = Invoke-Scenario $s Implementation @{request='Full'}
    Assert-Equal $first.status 'Rejected' $first.detail
    Assert-Equal $first.verification.suites.Count 2 'two individual stages passed'
    Assert-Equal $s.open.R1.proposalId $first.request.proposalId 'finding origin'
    $model = New-Submission
    $last = Invoke-Scenario $s Correction
    Assert-Equal $last.status 'Accepted' $last.detail
    Assert-Equal $last.receipt.simulated $true 'simulated only'
    Assert-Equal ($first.request.proposalId -cne $last.receipt.request.proposalId) $true 'new proposal'
    Assert-Equal $last.receipt.request.reviewScope 'Focused' 'receipt scope'
    Assert-Equal $last.receipt.retained[0].proposalId $first.request.proposalId 'retained coverage'
    Assert-Equal $last.receipt.dispositions[0].finding.id 'R1' 'closure'
    Assert-Equal $s.open.Count 0 'no open blockers'
    Assert-ReviewSequence $s @('Full','Focused')
}

Test-Case 'exact-final policy holds even with Full tests' {
    $s = New-Scenario -Strict
    $model = New-Submission -Broken
    $first = Invoke-Scenario $s Final
    Assert-Equal $first.status 'Rejected' $first.detail
    $model = New-Submission
    $check = Invoke-Scenario $s Correction @{allTestsNeeded=$true}
    Assert-Equal $check.status 'Verified' $check.detail
    Assert-Equal $check.finalPending $true 'closure pending'
    Assert-Equal $check.receipt $null 'no premature acceptance'
    Assert-Equal $check.verification.suites.Count 3 'all test suites observed'
    $last = Invoke-Scenario $s Final
    Assert-Equal $last.status 'Accepted' $last.detail
    Assert-Equal $last.receipt.request.proposalId $check.request.proposalId 'same corrected proposal'
    Assert-Equal $last.receipt.request.reviewScope 'Full' 'final scope'
    Assert-Equal $last.receipt.dispositions[0].finding.id 'R1' 'final disposition'
    Assert-ReviewSequence $s @('Full','Focused','Full')
}

Test-Case 'shared helper runs all tests independently' {
    $model = New-Submission
    $s = New-Scenario
    $run = Invoke-Scenario $s Implementation @{allTestsNeeded=$true}
    Assert-Equal $run.status 'Accepted' $run.detail
    Assert-Equal @($run.verification.suites.Keys | Sort-Object) @('Client','Ownership','Receipts') 'actual suites'
    Assert-ReviewSequence $s @('Focused')
}

Test-Case 'explicit limit leaves binding Full pending' {
    $model = New-Submission
    $s = New-Scenario -Strict
    $run = Invoke-Scenario $s Final @{request='Focused'}
    Assert-Equal $run.status 'Diagnostic' $run.detail
    Assert-Equal $run.finalPending $true 'outstanding'
    Assert-Equal $run.fullRequirementOutstanding $true 'unmet Full obligation'
    Assert-Equal $run.receipt $null 'no acceptance'
    Assert-ReviewSequence $s @('Focused')
}

Test-Case 'diagnosis never accepts' {
    $model = New-Submission
    $s = New-Scenario
    $run = Invoke-Scenario $s Diagnostic @{generalRequest=$true}
    Assert-Equal $run.status 'Diagnostic' $run.detail
    Assert-Equal $run.receipt $null 'diagnostic'
    Assert-ReviewSequence $s @('Full')
}

Test-Case 'unchanged rejection and incomplete dispositions' {
    $model = New-Submission -Broken
    $model.receiptFirst = $false
    $s = New-Scenario
    $null = Invoke-Scenario $s Implementation @{request='Full'}
    Assert-Equal $s.open.Count 2 'both findings recorded'
    Assert-Pending (Invoke-Scenario $s Correction) 'Unchanged rejected'
    Assert-ReviewSequence $s @('Full')
    $model = New-Submission
    $result = Invoke-Scenario $s Correction @{allTestsNeeded=$true} -Reviewer {
        $reply = Get-FixtureVerdict @args
        $reply.dispositions = @($reply.dispositions[0])
        $reply
    }
    Assert-Pending $result 'Unresolved blocker R2'
    Assert-Equal $s.open.Count 2 'both findings preserved'
    $result = Invoke-Scenario $s Correction @{allTestsNeeded=$true} -Reviewer {
        $reply = Get-FixtureVerdict @args
        $reply.dispositions[0].evidence = ' '
        $reply
    }
    Assert-Pending $result 'missing evidence'
    Assert-Equal $s.open.Count 2 'failed disposition is atomic'
    $result = Invoke-Scenario $s Final @{request='Full';allTestsNeeded=$true}
    Assert-Equal $result.status 'Accepted' $result.detail
    Assert-Equal $result.receipt.dispositions.Count 2 'two evidenced dispositions'
}

Test-Case 'no silent reuse of earlier coverage' {
    $model = New-Submission -Broken
    $s = New-Scenario
    $null = Invoke-Scenario $s Implementation @{request='Full'}
    $model = New-Submission
    $result = Invoke-Scenario $s Correction -Reviewer {
        $reply = Get-FixtureVerdict @args
        $reply.retained = @()
        $reply
    }
    Assert-Pending $result 'retained coverage'
    Assert-Equal $s.open.Count 1 'R1 remains open'
}

Test-Case 'stale receipt on identical proposal' {
    $model = New-Submission
    $s = New-Scenario
    $prior = Invoke-Scenario $s Final
    Assert-Equal $prior.status 'Accepted' $prior.detail
    $result = Invoke-Scenario $s Final -Reviewer {
        $reply = Get-FixtureVerdict @args
        $reply.context = $prior.receipt.request
        $reply
    }
    Assert-Pending $result 'runId'
}

foreach ($field in 'proposalId','policyId','planId','schemaVersion','frameworkVersion','purpose','reviewScope','testScope','evidenceId') {
    Test-Case "mismatched reviewer $field" {
        $model = New-Submission
        $result = Invoke-Scenario (New-Scenario) Final -Reviewer {
            $reply = Get-FixtureVerdict @args
            $reply.context[$field] = 'wrong'
            $reply
        }
        Assert-Pending $result $field
    }
}

Test-Case 'missing suite prevents review' {
    $model = New-Submission
    $s = New-Scenario
    $result = Invoke-Scenario $s Final @{uncertainTestSelection=$true} -Verify {
        $checks = Test-SubmissionSuites @args
        $checks.suites.Remove('Receipts')
        $checks
    }
    Assert-Pending $result 'Missing or failed suite Receipts'
    Assert-ReviewSequence $s @()
}

Test-Case 'stale verification stops before reviewer' {
    $model = New-Submission
    $s = New-Scenario
    $result = Invoke-Scenario $s Implementation -Verify {
        $checks = Test-SubmissionSuites @args
        $checks.proposalId = 'different'
        $checks
    }
    Assert-Pending $result 'Verification.*proposalId'
    Assert-ReviewSequence $s @()
}

Test-Case 'reviewer unavailable' {
    $model = New-Submission
    $s = New-Scenario
    Assert-Pending (Invoke-Scenario $s Final -Reviewer $null) 'Reviewer unavailable'
    Assert-ReviewSequence $s @()
}

Test-Case 'malformed proposal identity cannot pass through type coercion' {
    $model = New-Submission
    $result = Invoke-Scenario (New-Scenario) Final -Reviewer {
        $reply = Get-FixtureVerdict @args
        $reply.context.proposalId = $true
        $reply
    }
    Assert-Pending $result 'proposalId'
}

Test-Case 'skipped or malformed suite cannot count as passed' {
    $model = New-Submission
    $s = New-Scenario
    foreach ($value in 'skipped','failed',$true) {
        $result = Invoke-Scenario $s Implementation -Verify {
            $checks = Test-SubmissionSuites @args
            $checks.suites.Client = $value
            $checks
        }
        Assert-Pending $result 'Missing or failed suite Client'
    }
    Assert-ReviewSequence $s @()
}

Test-Case 'inconsistent verdict cannot clear a finding' {
    $model = New-Submission -Broken
    $s = New-Scenario
    $null = Invoke-Scenario $s Implementation
    $model = New-Submission
    $result = Invoke-Scenario $s Correction -Reviewer {
        $reply = Get-FixtureVerdict @args
        $reply.blockers = @(@{id='R1';detail='unresolved'})
        $reply
    }
    Assert-Pending $result 'inconsistent blockers'
    Assert-Equal $s.open.Count 1 'finding still open'
}

Test-Case 'interrupted reviewer' {
    $model = New-Submission
    Assert-Pending (Invoke-Scenario (New-Scenario) Final -Reviewer {}) 'interrupted'
}

Test-Case 'changed proposal during review' {
    $model = New-Submission
    $result = Invoke-Scenario (New-Scenario) Final -Reviewer {
        $reply = Get-FixtureVerdict @args
        $model.receiptFirst = $false
        $reply
    }
    Assert-Pending $result 'Proposal changed during review'
}

Test-Case 'changed policy during review' {
    $model = New-Submission
    $s = New-Scenario
    $result = Invoke-Scenario $s Final -Reviewer {
        $reply = Get-FixtureVerdict @args
        $s.policy.finalRequiresFull = $true
        $reply
    }
    Assert-Pending $result 'Policy changed'
}

Test-Case 'automatic Full needs a specific reason in advance' {
    $model = New-Submission
    $s = New-Scenario
    $conditions = @{unboundedImpact=$true}
    Assert-Pending (Invoke-Scenario $s Final $conditions) 'affected guarantee'
    Assert-ReviewSequence $s @()
    $reason = 'A new owner of all transactions affects every write and recovery path'
    $result = Invoke-Scenario $s Final $conditions -ImpactReason $reason
    Assert-Equal $result.status 'Accepted' $result.detail
    Assert-Equal ($result.request.reason.Contains($reason)) $true 'impact explanation'
    Assert-ReviewSequence $s @('Full')
}
