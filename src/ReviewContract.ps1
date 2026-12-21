#requires -Version 7.4
. "$PSScriptRoot/Decisions.ps1"
. "$PSScriptRoot/Modules.ps1"

# The historical scope identifies a Git pair. No verdict or breadth carries over.
function ConvertFrom-PraxisLegacyIdentity([Collections.IDictionary] $Record) {
    if ('scope' -cnotin $Record.Keys -or $Record.scope -isnot [string] -or
        $Record.scope -cnotmatch '\A([a-f0-9]{40}-[a-f0-9]{40}|[a-f0-9]{64}-[a-f0-9]{64})\z' -or
        'proposalId' -in $Record.Keys -or 'reviewScope' -in $Record.Keys) {
        throw 'Ambiguous or unsupported legacy identity'
    }
    [ordered]@{ proposalId = $Record.scope }
}

function Get-PraxisAssignment {
    param($Project, [string] $Purpose, [Collections.IDictionary] $Conditions = @{},
          [string] $StageRule, [string] $ImpactReason)
    $inputs = @{} + $Conditions
    if ($inputs.ContainsKey('request') -and $inputs.request -isnot [string]) { throw 'Invalid request' }
    # The plan may strengthen a project obligation. A false override cannot remove it.
    if ($inputs.ContainsKey('finalRequiresFull') -and $inputs.finalRequiresFull -isnot [bool]) {
        throw 'Invalid final policy'
    }
    $inputs.finalRequiresFull = $inputs['finalRequiresFull'] -or $Project.profile['finalRequiresFull']
    $route = Get-ReviewRoute $Purpose $inputs
    if ($inputs['stageRequiresFull'] -or
        ($Purpose -eq 'Final' -and $inputs.finalRequiresFull -and !$Project.profile['finalRequiresFull'])) {
        if ([string]::IsNullOrWhiteSpace($StageRule)) { throw 'Identify the binding rule' }
        $route.reason += ". $StageRule"
    }
    if ($Purpose -eq 'Final' -and $Project.profile['finalRequiresFull']) {
        $route.reason += '. Project framework.json finalRequiresFull'
    }
    if ($inputs['unboundedImpact']) {
        if ([string]::IsNullOrWhiteSpace($ImpactReason)) { throw 'Explain the unbounded impact on a guarantee' }
        $route.reason += ". $ImpactReason"
    }
    $route | Add-Member -NotePropertyMembers @{
        purpose = $Purpose
        needsFinalFull = [bool]$inputs.finalRequiresFull
    }
    $route
}

function Assert-PraxisFields($Expected, $Actual, [string[]] $Names) {
    foreach ($name in $Names) {
        # Compare JSON scalars so a round trip from Int32 to Int64 is harmless.
        if ((ConvertTo-Json -InputObject $Expected[$name] -Compress) -cne
            (ConvertTo-Json -InputObject $Actual[$name] -Compress)) { throw "Mismatched $name" }
    }
}

function Assert-PraxisHistory($Request, $History, $Result) {
    if ($Request.proposalId -cin $History.rejected) { throw 'Unchanged rejected proposal' }
    $reviewed = @($History.coverage | ForEach-Object { $_.proposalId })
    foreach ($rejection in $History.rejected) {
        if ($rejection -cnotin $reviewed) { throw "Missing prior coverage for $rejection" }
    }
    $pending = @($History.open)
    $new = @($Result.blockers | ForEach-Object { $_.id })
    foreach ($id in $new) {
        if ($id -cin $History.open -or @($new -ceq $id).Count -ne 1) { throw 'Duplicate blocker' }
    }
    $open = $new.Count
    foreach ($item in $Result.dispositions) {
        if ($item.id -cnotin $pending) { throw 'Unknown or duplicate disposition' }
        $pending = @($pending -cne $item.id)
        if ($item.status -ceq 'superseded') {
            if ($item['replacement'] -cnotin $new) { throw 'Missing replacement blocker' }
        } elseif ($item.Contains('replacement')) { throw 'Unexpected replacement' }
        if ($item.status -cin 'partially resolved','unresolved') { $open++ }
    }
    if ($pending.Count) { throw 'Missing prior disposition' }
    if (($Result.verdict -ceq 'pass') -ne ($open -eq 0)) { throw 'Verdict conflicts with open findings' }

    # Coverage belongs to a specific prior run AND guarantee, including its limitations.
    $current = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($check in $Result.coverage) {
        if (!$current.Add($check.guarantee)) { throw 'Repeated current guarantee' }
    }
    $remaining = [Collections.Generic.Dictionary[string,object]]::new([StringComparer]::Ordinal)
    $origins = [Collections.Generic.Dictionary[string,object]]::new([StringComparer]::Ordinal)
    foreach ($past in $History.coverage) {
        if ($past.runId -ceq $Request.runId) { throw 'Reused review run' }
        if ($past.planId -cne $Request.planId) { throw 'Coverage from another plan' }
        if ($origins.ContainsKey($past.runId)) {
            Assert-PraxisFields $origins[$past.runId] $past @(
                'proposalId','policyId','frameworkVersion','evidenceId','reviewScope','testScope')
        } else { $origins.Add($past.runId,$past) }
        $remaining.Add("$($past.runId)/$($past.guarantee)",$past)
    }
    foreach ($item in $Result.assessments) {
        $key = "$($item.runId)/$($item.guarantee)"
        if (!$remaining.ContainsKey($key)) { throw 'Unknown or duplicate coverage' }
        $past = $remaining[$key]
        if ($item.action -ceq 'rechecked' -and !$current.Contains($item.guarantee)) {
            throw "Missing current coverage for $key"
        }
        if ($item.action -ceq 'retained' -and ($Request.reviewScope -ceq 'Full' -or
            $past.impact -cne 'unchanged' -or $past.policyId -cne $Request.policyId -or
            $past.frameworkVersion -cne $Request.frameworkVersion)) { throw "Recheck $key" }
        $null = $remaining.Remove($key)
    }
    if ($remaining.Count) { throw 'Missing guarantee assessment' }
}

# The adapter supplies the authoritative request, current verification, suite selection
# and complete history. The reviewer supplies ONLY Result. No receipt is issued here.
function Test-PraxisExchange {
    param([string] $Framework, $Project, $Assignment, $Request, $Verification,
          [string[]] $RequiredSuites, $History, $Result)
    $exchange = [ordered]@{request=$Request;verification=$Verification;history=$History;result=$Result}
    $json = ConvertTo-Json -InputObject $exchange -Compress -Depth 24 -WarningAction Stop
    if (!(Test-Json -Json $json -SchemaFile "$Framework/review.schema.json" -ErrorAction SilentlyContinue)) {
        throw 'Incompatible review exchange'
    }
    if ($Project.frameworkVersion -cne $Request.frameworkVersion) { throw 'Incompatible framework version' }
    if ($Project.profile['finalRequiresFull'] -and !$Assignment.needsFinalFull) { throw 'Missing project obligation' }
    Assert-PraxisFields $Request $Result.context $Request.Keys
    Assert-PraxisFields $Request $Verification @('proposalId','policyId','evidenceId','testScope')
    foreach ($name in 'purpose','reviewScope','reason','testScope','testReason','fullRequirementOutstanding') {
        if (![object]::Equals($Assignment.$name, $Request[$name])) { throw "Mismatched assignment $name" }
    }
    $observed = @($Verification.suites | ForEach-Object { $_.id })
    if (!$RequiredSuites.Count -or $observed.Count -ne $RequiredSuites.Count) { throw 'Incomplete suite selection' }
    foreach ($suite in $Verification.suites) {
        if ($suite.status -cne 'passed' -or $suite.id -cnotin $RequiredSuites -or
            @($observed -ceq $suite.id).Count -ne 1) { throw "Missing or failed suite $($suite.id)" }
    }
    Assert-PraxisHistory $Request $History $Result
    [pscustomobject]@{
        verdict = $Result.verdict
        diagnostic = $Request.purpose -ceq 'Diagnostic'
        fullPending = $Request.fullRequirementOutstanding -or
            ($Assignment.needsFinalFull -and ($Request.purpose -cne 'Final' -or
                $Request.reviewScope -cne 'Full' -or $Result.verdict -cne 'pass'))
    }
}
