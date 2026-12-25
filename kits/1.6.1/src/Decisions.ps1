#requires -Version 7.0

# Inputs are normalized identities. Only null denotes absence. The caller must
# validate the release, including any explicit retirement, before using this.
function Get-PathDecision {
    param([bool] $ReservedLocal, $Base, $Current, $Target)

    if ($ReservedLocal -and ($null -ne $Target -or $null -ne $Base)) { return 'InvalidPackage' }
    if ($null -eq $Base) {
        if ($null -eq $Target) { return 'Preserve' }
        if ($null -ne $Current) { return 'Conflict' }
        return 'Add'
    }
    if ($null -eq $Current -or $Current -cne $Base) { return 'Conflict' }
    if ($null -eq $Target) { return 'Retire' }
    if ($Target -ceq $Base) { return 'Unchanged' }
    return 'Update'
}

function Get-ReviewRoute {
    param(
        [Parameter(Mandatory)][ValidateSet('Diagnostic','Implementation','Correction','Final')]
        [string] $Purpose,
        [System.Collections.IDictionary] $Conditions = @{}
    )

    foreach ($key in $Conditions.Keys) {
        if ($key -eq 'request') {
            if ($Conditions[$key] -cnotin 'Focused','Full') { throw 'Invalid review request' }
        } elseif ($key -notin 'generalRequest','stageRequiresFull','finalRequiresFull','unboundedImpact',
            'allTestsNeeded','uncertainTestSelection','touchesMultipleProjects','previousFullRejected','retainedEvidenceValidated' -or
            $Conditions[$key] -isnot [bool]) {
            throw "Unknown or invalid review condition '$key'"
        }
    }

    $required = @(
        if ($Conditions['stageRequiresFull']) { 'Stage policy requires Full' }
        if ($Purpose -eq 'Final' -and $Conditions['finalRequiresFull']) { 'Plan requires Full on the exact final revision' }
        if ($Conditions['unboundedImpact']) { 'Impact cannot be bounded to affected behaviour' }
    )
    $requested = $Conditions['request']
    $limited = $requested -eq 'Focused'
    $reasons = @(
        if ($limited) { 'Caller limits review to Focused' }
        elseif ($requested -eq 'Full') { 'Caller requested Full' }
        elseif ($Purpose -eq 'Diagnostic' -and $Conditions['generalRequest']) { 'General solution audit requested' }
        $required
    )
    $tests = @(
        if ($Conditions['allTestsNeeded']) { 'Change needs all suites' }
        if ($Conditions['uncertainTestSelection']) { 'Affected suites cannot be determined reliably' }
    )

    [pscustomobject]@{
        reviewScope = if (!$limited -and $reasons.Count) { 'Full' } else { 'Focused' }
        reason = if ($reasons.Count) { $reasons -join '. ' } else { 'Trace the bounded change and affected readers' }
        fullRequirementOutstanding = $limited -and $required.Count -gt 0
        testScope = if ($tests.Count) { 'Full' } else { 'Focused' }
        testReason = if ($tests.Count) { $tests -join '. ' } else { 'Run mandatory and affected suites' }
    }
}
