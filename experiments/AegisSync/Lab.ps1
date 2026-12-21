$Lab = (Resolve-Path -LiteralPath $Lab).ProviderPath
$checkout = Join-Path $Lab 'AegisSync'
$baseCommit = '7aec12006298f1735bd97b9d8a1be8bf8b3f0fd1'
if (!(Test-Path -LiteralPath "$checkout/.git" -PathType Container) -or
    (Test-Path -LiteralPath "$checkout/.git/objects/info/alternates") -or
    (git -C $checkout rev-parse --absolute-git-dir).Replace('/','\') -ine "$checkout\.git" -or
    (git -C $checkout rev-parse HEAD) -cne $baseCommit -or
    (git -C $checkout branch --show-current) -cne 'praxis/historical-review' -or
    (git -C $checkout remote) -or (git -C $checkout config --get core.hooksPath)) {
    throw 'Expected isolated AegisSync lab with no remote or active hook configuration'
}
foreach ($file in 'Snapshot.ps1','Review.ps1','Verification.ps1','review.schema.json') {
    $path = "tools/architecture/$file"
    $pin = git -C $checkout rev-parse "$baseCommit`:$path"
    $actual = git -C $checkout hash-object "--path=$path" -- $path
    if (!$pin -or $pin -cne $actual) { throw "Untrusted adapter $file" }
    if ($file.EndsWith('.ps1')) { . "$checkout/$path" }
}

function New-LabExport($Path) {
    $dir = (New-Item -ItemType Directory -Path $Path).FullName
    Push-Location -LiteralPath $checkout
    try {
        $snapshot = Get-GateSnapshot $dir -Export
        if ($snapshot.Parent -cne $baseCommit) { throw 'Wrong parent' }
        $snapshot | Add-Member -NotePropertyName Fingerprint -NotePropertyValue (Get-ExportFingerprint "$dir/work")
        return $snapshot
    } finally { Pop-Location }
}

function Assert-LabIdentity($Expected,$Actual) {
    if ($Expected.Scope -cne $Actual.Scope -or $Expected.Fingerprint -cne $Actual.Fingerprint) {
        throw 'Proposal identity or materialized bytes changed'
    }
}

function Get-EvidenceHashes($Directory) {
    $hashes = [ordered]@{}
    $paths = @('input.json','discovered.txt','signals.json','suites.json','selection.json')
    foreach ($folder in 'tests','analyzers') {
        $paths += @(Get-ChildItem -LiteralPath "$Directory/$folder" -File | Sort-Object Name | ForEach-Object { "$folder/$($_.Name)" })
    }
    foreach ($path in $paths) { $hashes[$path] = (Get-FileHash -LiteralPath "$Directory/$path").Hash }
    return $hashes
}

function Assert-Verified($Directory,$Proposal) {
    $proof = Get-Content -Raw -LiteralPath "$Directory/verified.json" | ConvertFrom-Json -AsHashtable
    if ($proof.proposalId -cne $Proposal.Scope -or $proof.fingerprint -cne $Proposal.Fingerprint -or
        $proof.testScope -cne 'Full' -or (Get-EvidenceId $proof.files) -cne (Get-EvidenceId (Get-EvidenceHashes $Directory))) {
        throw 'Verification evidence is stale or incomplete'
    }
    return Get-EvidenceId $proof
}

# The journal links successive attempts. The individual run records also detect a missing tail.
function Assert-LabHistory($Directory,$State) {
    foreach ($run in Get-ChildItem -LiteralPath $Directory -Directory | Where-Object Name -CMatch '^[a-f0-9]{32}$') {
        if ((Test-Path -LiteralPath "$run/outcome.json") -and $run.Name -cnotin $State.attempts) {
            throw "Recorded review missing from history $($run.Name)"
        }
    }
    foreach ($id in $State.attempts) {
        if ($id -cnotmatch '^[a-f0-9]{32}$' -or !(Test-Path -LiteralPath "$Directory/$id/outcome.json")) {
            throw "Missing independent run $id"
        }
    }
}
