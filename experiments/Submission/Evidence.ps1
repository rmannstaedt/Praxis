#requires -Version 7.4
# A private bare repository holds real trees. No commit, checkout or application repository is needed.
. "$PSScriptRoot/../../src/TrialGit.ps1"
. "$PSScriptRoot/../../src/Decisions.ps1"
. "$PSScriptRoot/../../src/ReviewHistory.ps1"
. "$PSScriptRoot/../../src/IndependentReview.ps1"

function Invoke-TreeGit($Repo, [string[]] $Arguments) {
    Assert-IsolatedTrialGit
    $result = & git --no-optional-locks --no-lazy-fetch "--git-dir=$Repo" @Arguments
    if ($LASTEXITCODE) { throw "Git failed: $($Arguments[0])" }
    $result
}

function New-ExampleTree($Repo, [string[]] $Layers) {
    $files = @{}
    foreach ($layer in $Layers) {
        foreach ($file in Get-ChildItem -LiteralPath "$PSScriptRoot/$layer" -File) {
            $files[$file.Name] = $file.FullName
        }
    }
    Invoke-TreeGit $Repo @('read-tree','--empty')
    foreach ($name in $files.Keys) {
        $blob = Invoke-TreeGit $Repo @('hash-object','--no-filters','-w','--',$files[$name])
        Invoke-TreeGit $Repo @('update-index','--add','--cacheinfo',"100644,$blob,$name")
    }
    Invoke-TreeGit $Repo @('write-tree')
}

function Get-ExampleId($Repo) {
    $refs = @(Invoke-TreeGit $Repo @('rev-parse','refs/review/parent','refs/review/proposal'))
    if ($refs.Count -ne 2 -or $refs[0] -ceq $refs[1]) { throw 'Expected two distinct trees' }
    $refs -join '-'
}

function New-ExampleRepository($Directory, [switch]$Corrected) {
    Assert-IsolatedTrialGit
    $repo = "$Directory/repository.git"
    $null = New-Item -ItemType Directory -Path "$Directory/empty"
    git init --quiet --bare --object-format=sha1 "--template=$Directory/empty" $repo
    if ($LASTEXITCODE) { throw 'Unable to create private repository' }
    $base = New-ExampleTree $repo @('Base')
    $candidate = New-ExampleTree $repo @('Base','Proposal')
    Invoke-TreeGit $repo @('update-ref','refs/review/parent',$base)
    if ($Corrected) {
        Invoke-TreeGit $repo @('update-ref','refs/review/previous',$candidate)
        $candidate = New-ExampleTree $repo @('Base','Proposal','Correction')
        Invoke-TreeGit $repo @('diff','--no-ext-diff','--no-textconv',"--output=$Directory/correction.diff",
            'refs/review/previous',$candidate)
    }
    Invoke-TreeGit $repo @('update-ref','refs/review/proposal',$candidate)
    Get-ExampleId $repo
}

function Get-ExampleFingerprint($Directory) {
    $items = @(Get-ChildItem -LiteralPath $Directory -Force | Sort-Object Name)
    $hashes = [ordered]@{}
    foreach ($file in $items) {
        if ($file.PSIsContainer -or $file.LinkType) { throw 'Unexpected example entry' }
        $hashes[$file.Name] = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
    }
    Get-EvidenceId $hashes
}

function Export-ExampleTree($Repo, $Destination) {
    $null = New-Item -ItemType Directory -Path $Destination
    foreach ($name in Invoke-TreeGit $Repo @('ls-tree','--name-only','refs/review/proposal')) {
        if ($name -cnotmatch '^[A-Za-z-]+\.(ps1|md)$') { throw "Unexpected example filename $name" }
        $target = Join-Path $Destination $name
        # PowerShell 7.4 preserves native stdout bytes on redirection.
        git "--git-dir=$Repo" cat-file blob "refs/review/proposal:$name" > $target
        if ($LASTEXITCODE) { throw 'Missing blob' }
    }
    Get-ExampleFingerprint $Destination
}

function Invoke-ExampleTests($Directory, [switch]$Integrated) {
    $inventory = [ordered]@{
        'Test-Capacity.ps1' = @('capacity/occupied','capacity/confirmed')
        'Test-Client.ps1' = @('client/NotWritten','client/Unknown','client/Submitted','client/Committed')
        'Test-Desk.ps1' = @('desk/accepted','desk/closed','desk/io')
        'Test-Receipts.ps1' = @('receipt/closed=False','receipt/closed=True')
    }
    if ($Integrated) {
        $inventory['Test-Workflow.ps1'] = @('workflow/occupied','workflow/receipt','workflow/closed',
            'workflow/accepted','workflow/interrupted','workflow/unexpected')
    }
    $names = @(Get-ChildItem -LiteralPath $Directory -Filter 'Test-*.ps1' -File -Name)
    if (Compare-Object @($inventory.Keys) $names -CaseSensitive) { throw 'Suite inventory mismatch' }
    $results = [ordered]@{}
    foreach ($name in $inventory.Keys) {
        $observed = @(& "$Directory/$name")
        if ((Get-EvidenceId $observed) -cne (Get-EvidenceId $inventory[$name])) {
            throw "Incorrect case inventory in $name"
        }
        $results[$name] = $observed
    }
    $results
}

function New-ExampleVerification($Directory, [switch]$Corrected) {
    $timer = [Diagnostics.Stopwatch]::StartNew()
    $proposal = New-ExampleRepository $Directory -Corrected:$Corrected
    $before = Export-ExampleTree "$Directory/repository.git" "$Directory/tests"
    $results = Invoke-ExampleTests "$Directory/tests" -Integrated:$Corrected
    if ($before -cne (Get-ExampleFingerprint "$Directory/tests")) { throw 'Test inputs changed' }
    $proof = [ordered]@{
        proposalId=$proposal; fingerprint=$before; testScope='Full'
        passed=($results.Values | ForEach-Object { $_ } | Measure-Object).Count
        suites=$results; seconds=[math]::Round($timer.Elapsed.TotalSeconds,3)
    }
    $proof | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath "$Directory/verified.json"
    $proof
}

# Count launch failures separately. A non-empty result or recorded receipt must be reconciled.
function Get-UndecidedRun($Lab) {
    foreach ($dir in Get-ChildItem -LiteralPath $Lab -Directory | Where-Object Name -CMatch '^[a-f0-9]{32}$') {
        $path = $dir.FullName
        if (!(Test-Path -LiteralPath "$path/no-verdict.json")) { continue }
        $failure = Get-Content -Raw -LiteralPath "$path/no-verdict.json" | ConvertFrom-Json -AsHashtable
        $sent = Get-Content -Raw -LiteralPath "$path/request.json" | ConvertFrom-Json -AsHashtable
        $result = "$path/reviewer/review.json"
        if ($failure.runId -cne $dir.Name -or $sent.runId -cne $dir.Name -or
            (Get-EvidenceId $sent) -cne $failure.requestId -or [string]::IsNullOrWhiteSpace($failure.reason) -or
            (Test-Path -LiteralPath "$path/receipt.json") -or (Test-Path -LiteralPath "$path/outcome.json") -or
            ((Test-Path -LiteralPath $result) -and (Get-Item -LiteralPath $result).Length -gt 0)) {
            throw 'An unavailable attempt conflicts with the saved evidence'
        }
        $dir.Name
    }
}

function Assert-RunInventory($Lab,$State) {
    $known = @(Get-ChildItem -LiteralPath $Lab -Directory | Where-Object Name -CMatch '^[a-f0-9]{32}$' | ForEach-Object Name)
    $unavailable = @(Get-UndecidedRun $Lab)
    foreach ($id in $unavailable) { Write-Host "No verdict or receipt for $id" }
    $expected = @($State.attempts) + $unavailable
    if ($expected.Count -ne $known.Count -or ($known.Count -and (Compare-Object $known $expected -CaseSensitive))) {
        throw 'Missing or unrecorded independent attempt'
    }
}

# Check the failure signatures before calling either regression a reproduction.
function Test-OriginalFailures($dir) {
    $expected = [ordered]@{
        'Test-Workflow.ps1' = 'occupied returned Unknown. Expected Retry and 0 writes, got Reconcile and 0.'
        'Test-Capacity.ps1' = 'Expected NotWritten, got Unknown'
    }
    foreach ($name in $expected.Keys) {
        Copy-Item -LiteralPath "$PSScriptRoot/Correction/$name" -Destination $dir
        $failure = $null
        try { $null = & "$dir/$name" } catch { $failure = $_.Exception.Message }
        if ($failure -cne $expected[$name]) { throw "Unexpected result for $name. $failure" }
        Write-Host "Reproduced $name — $failure"
    }
    $expected
}

function Assert-ExampleProof($Directory,$Proposal,$ProofId) {
    $proof = Get-Content -LiteralPath "$Directory/verified.json" -Raw | ConvertFrom-Json -AsHashtable
    if ($proof.proposalId -cne $Proposal -or (Get-EvidenceId $proof) -cne $ProofId -or
        $proof.testScope -cne 'Full' -or (Get-ExampleFingerprint "$Directory/tests") -cne $proof.fingerprint -or
        (Get-ExampleId "$Directory/repository.git") -cne $Proposal) { throw 'Verification mismatch' }
}
