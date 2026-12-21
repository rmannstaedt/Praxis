#requires -Version 7.4
# Each stage uses a fresh, read-only CLI session. This command consumes reviewer allowance.
param(
    [Parameter(Mandatory)][string]$Lab,
    [Parameter(Mandatory)][ValidateSet('Initial','Correction','Strict')][string]$Stage
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/Evidence.ps1"

# Process adapter for the submission experiment. Capture diagnostic output privately.
function Invoke-ReviewerProcess($Executable,$Arguments,$Prompt,$Log) {
    $info = [Diagnostics.ProcessStartInfo]::new($Executable)
    $info.WorkingDirectory = $PWD.ProviderPath
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardInput = $info.RedirectStandardOutput = $info.RedirectStandardError = $true
    foreach ($arg in $Arguments) { $info.ArgumentList.Add($arg) }
    $process = [Diagnostics.Process]::new()
    $process.StartInfo = $info
    $trace = [IO.File]::Open($Log,'CreateNew','Write','Read')
    $started = $false
    try {
        $started = $process.Start()
        if (!$started) { throw 'Reviewer did not start' }
        $errors = $process.StandardError.BaseStream.CopyToAsync($trace)
        $output = $process.StandardOutput.BaseStream.CopyToAsync([IO.Stream]::Null)
        $timeout = [TimeSpan]::FromMinutes(5)
        $clock = [Diagnostics.Stopwatch]::StartNew()
        $sent = $process.StandardInput.WriteAsync($Prompt)
        if ($sent.Wait($timeout)) {
            $process.StandardInput.Close()
            $done = [Threading.Tasks.Task]::WhenAll([Threading.Tasks.Task[]]@($errors,$output,$process.WaitForExitAsync()))
            if ($clock.Elapsed -lt $timeout -and $done.Wait($timeout - $clock.Elapsed)) {
                if ($process.ExitCode) { throw "Independent review failed. Inspect $Log" }
                return
            }
        }
        throw 'Reviewer timed out, no acceptance'
    } finally {
        try {
            if ($started -and !$process.HasExited) {
                $process.Kill($true)
                if (!$process.WaitForExit(5000)) { throw 'Reviewer may still be running' }
            }
        } finally {
            $trace.Dispose()
            $process.Dispose()
        }
    }
}

if ($Stage -eq 'Initial') { $null = New-Item -ItemType Directory -Path $Lab }
$Lab = (Resolve-Path -LiteralPath $Lab).ProviderPath
$lock = [IO.File]::Open("$Lab/review.lock",'OpenOrCreate','ReadWrite','None')
try {
    $history = "$Lab/history.jsonl"
    $state = Read-ReviewHistory $history
    Assert-RunInventory $Lab $state
    $index = @('Initial','Correction','Strict').IndexOf($Stage)
    if ($state.attempts.Count -ne $index) { throw 'Unexpected stage for this experiment' }
    $corrected = $Stage -ne 'Initial'
    $purpose = if (!$corrected) { 'Implementation' } elseif ($Stage -eq 'Correction') { 'Correction' } else { 'Final' }
    $route = Get-ReviewRoute $purpose @{
        stageRequiresFull = !$corrected
        finalRequiresFull = $Stage -eq 'Strict'
        allTestsNeeded = $true
    }
    $policy = [ordered]@{
        planId='003/1'; frameworkVersion='003.1'; initial='Full'; correction='Focused'
        comparison='Full on the exact final revision'; suites='Entire submission contract'
        schema=(Get-FileHash -LiteralPath "$PSScriptRoot/review.schema.json").Hash
    }
    $proofDir = if ($corrected) { "$Lab/second" } else { "$Lab/first" }
    if ($Stage -eq 'Strict') {
        $proof = Get-Content -Raw -LiteralPath "$proofDir/verified.json" | ConvertFrom-Json -AsHashtable
        $last = Get-Content -LiteralPath $history -Tail 1 | ConvertFrom-Json -AsHashtable
        if ($last.request.reviewScope -cne 'Focused' -or
            !(Get-ClosureStatus $state $last.request $last.decision $proof.proposalId (Get-EvidenceId $proof)).ordinary) {
            throw 'The correction requires a passing Focused decision first'
        }
    } else {
        if ($corrected -and !$state.open.Count) { throw 'No open finding for correction' }
        $null = New-Item -ItemType Directory -Path $proofDir
        $proof = New-ExampleVerification $proofDir -Corrected:$corrected
    }
    $proofId = Get-EvidenceId $proof
    Assert-ExampleProof $proofDir $proof.proposalId $proofId
    $id = [guid]::NewGuid().ToString('N')
    $dir = (New-Item -ItemType Directory -Path "$Lab/$id").FullName
    $tree = New-ExampleRepository $dir -Corrected:$corrected
    $repo = "$dir/repository.git"
    if ($proof.proposalId -cne $tree -or (Export-ExampleTree $repo "$dir/work") -cne $proof.fingerprint) {
        throw 'Test and review inputs differ'
    }
    if ($corrected) {
        $previous = Invoke-TreeGit $repo @('rev-parse','refs/review/previous')
        if ($state.full[0].proposalId -cne "$($tree.Split('-')[0])-$previous") { throw 'Unexpected previous tree' }
    }
    $request = [ordered]@{
        runId=$id; planId=$policy.planId; frameworkVersion=$policy.frameworkVersion
        proposalId=$tree; policyId=Get-EvidenceId $policy; evidenceId=$proofId
        reviewScope=$route.reviewScope; testScope=$route.testScope; purpose=$purpose
        reason=$route.reason; testReason=$route.testReason
        prior=$state.open; priorCoverage=$state.full; previous=$state.previous
    }
    Assert-ReviewRequest $state $request
    $focus = switch ($Stage) {
        'Initial' { 'Full review of the entire proposed module against its stated contract. Inspect all paths and tests.' }
        'Correction' { 'Focused correction review. Check ../correction.diff against refs/review/previous and refs/review/proposal. Trace the changed decision through its actual consumers, verify every prior finding and justify retained coverage of unaffected behaviour.' }
        'Strict' { 'Full review of the complete final revision under the exact-final policy. Independently check the entire contract, paths, interactions and tests. The earlier decisions do not determine this verdict.' }
    }
    $prompt = @"
Review the small PowerShell module in ../work. $focus
Use only ../work, ../repository.git, ../request.json, ../verified.json and ../correction.diff if present.
Do not traverse other directories, use a network, run proposed code, run tests, invoke another reviewer or edit files.
Read the complete contract. Compare the Git trees with git --git-dir=../repository.git rev-parse refs/review/parent refs/review/proposal
and inspect the actual diff and sources. Both refs name trees. Set scope to the parent tree ID, a hyphen, then the proposal tree ID.
Block material behavioural defects or missing required evidence. Cite the path, lines and concrete consequence. Put optional suggestions in advice.
A pass needs no open findings. Use empty arrays for absent findings or advice.

"@
    $schema = "$dir/result.schema.json"
    New-ResultSchema "$PSScriptRoot/review.schema.json" $schema
    $prompt | Set-Content -LiteralPath "$dir/assignment.txt"
    $request | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath "$dir/request.json"
    Copy-Item -LiteralPath "$proofDir/verified.json" -Destination $dir
    $controls = @(Get-ChildItem -LiteralPath $dir -File | Sort-Object Name | ForEach-Object FullName)
    $hashes = @(Get-FileHash -LiteralPath $controls | ForEach-Object Hash)
    Write-Host "Starting $($route.reviewScope) review $id on $tree with $($proof.passed) passing checks"
    try {
        $seconds = Invoke-ReadOnlyReviewer $dir $schema $prompt
    } catch {
        # Only an absent verdict can be retried. Never discard an independent block.
        $file = "$dir/reviewer/review.json"
        if (!(Test-Path -LiteralPath $file) -or (Get-Item -LiteralPath $file).Length -eq 0) {
            [ordered]@{runId=$id;stage=$Stage;reason=$_.Exception.Message;requestId=Get-EvidenceId $request} |
                ConvertTo-Json | Set-Content -LiteralPath "$dir/no-verdict.json"
        }
        throw
    }
    if ((Get-FileHash -LiteralPath $controls | ForEach-Object Hash) -join '/' -cne ($hashes -join '/')) {
        throw 'Changed reviewer inputs'
    }
    Assert-ExampleProof $proofDir $tree $proofId
    if ((Get-ExampleId $repo) -cne $tree -or (Get-ExampleFingerprint "$dir/work") -cne $proof.fingerprint -or
        (Export-ExampleTree $repo "$dir/recheck") -cne $proof.fingerprint) { throw 'Review export changed' }
    $decision = Read-IndependentDecision "$dir/reviewer/review.json" $schema
    Save-ReviewDecision $history $state $request $decision
    $receipt = Get-ClosureStatus $state $request $decision $tree $proofId
    $receipt | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath "$dir/receipt.json"
    [ordered]@{seconds=$seconds;verdict=$decision.verdict;open=$state.open
        ordinary=$receipt.ordinary;exactFinalFull=$receipt.exactFinalFull} |
        ConvertTo-Json -Depth 10 | Tee-Object -FilePath "$dir/outcome.json"
    if ($decision.verdict -eq 'block') { exit 2 }
} finally { $lock.Dispose() }
