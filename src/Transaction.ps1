# One writer per disposable workspace. Staging and backups live on the same
# volume outside the Git worktree. Moves never replace an occupied target.
function Read-Journal($Workspace, $Name) {
    $file = Get-SafePath $Workspace $Name
    if (![IO.File]::Exists($file)) { throw "No transaction at $Name" }
    $journal = [IO.File]::ReadAllText($file) | ConvertFrom-Json
    if ($journal.id -isnot [string] -or $journal.id -cnotmatch '^[a-f0-9]{32}$' -or $journal.steps -isnot [array] -or
        $journal.steps[-1].path -cne $lockPath) { throw 'Invalid transaction' }
    $seen = @{}
    foreach ($step in $journal.steps) {
        if ($step.path -isnot [string] -or $step.action -isnot [string] -or
            $step.action -cnotin 'Add','Update','Retire','Unchanged') { throw 'Invalid transaction step' }
        foreach ($digest in $step.before,$step.after) {
            if ($null -ne $digest -and ($digest -isnot [string] -or $digest -cnotmatch '^[0-9A-F]{64}$')) {
                throw 'Invalid transaction digest'
            }
        }
        if ($step.path -cne $lockPath) { $null = Get-ManagedModule $step.path }
        if ($seen.ContainsKey($step.path)) { throw "Duplicate journal path $($step.path)" }
        $seen[$step.path] = $true
    }
    return $journal
}

function Assert-FileDigest($Path, $Expected) {
    if ((Get-Digest (Read-OptionalBytes $Path)) -cne $Expected) { throw "Conflict - changed file $Path" }
}

function Get-ReversalPlan($Project, $Workspace, $Journal, [switch] $Interrupted) {
    $payload = @{}
    $steps = @(
        for ($i = 0; $i -lt $Journal.steps.Count; $i++) {
            $step = $Journal.steps[$i]
            $path = $step.path
            $current = Read-OptionalBytes (Get-SafePath $Project $path)
            $backup = Get-SafePath $Workspace "$($Journal.id)-old-$i"
            $expected = $step.after
            if ($Interrupted -and $step.action -ne 'Unchanged') {
                # Preview what still needs restoring, including the gap between
                # parking an original and publishing its replacement.
                $stage = Get-SafePath $Workspace "$($Journal.id)-new-$i"
                if ($null -ne $step.before -and ![IO.File]::Exists($backup)) { $expected = $step.before }
                elseif ([IO.File]::Exists($stage)) { $expected = $null }
            }
            $action = if ((Get-Digest $current) -cne $expected) { 'Conflict' }
                elseif ($expected -ceq $step.before) { 'Unchanged' }
                elseif ($null -eq $step.before) { 'Retire' }
                elseif ($null -eq $expected) { 'Add' }
                else { 'Update' }
            if ($expected -ceq $step.before) { $payload[$path] = $current }
            elseif ($null -ne $step.before) {
                $bytes = Read-OptionalBytes $backup
                if ((Get-Digest $bytes) -cne $step.before) { throw "Missing or damaged backup for $path" }
                $payload[$path] = $bytes
            }
            New-FileStep $path $action $current $payload[$path]
        }
    )
    [pscustomobject]@{ Steps = $steps; Payload = $payload }
}

function Restore-Interrupted($Project, $Workspace) {
    $journal = Read-Journal $Workspace 'pending.json'
    $issues = @()
    # The presence of the parked original and absence of the staged replacement
    # tell us which moves finished, even when the process stopped between moves.
    for ($i = 0; $i -lt $journal.steps.Count; $i++) {
        $step = $journal.steps[$i]
        if ($step.action -eq 'Unchanged') { continue }
        try {
            $path = Get-SafePath $Project $step.path
            $backup = Get-SafePath $Workspace "$($journal.id)-old-$i"
            $stage = Get-SafePath $Workspace "$($journal.id)-new-$i"
            if ($null -ne $step.before -and ![IO.File]::Exists($backup)) {
                Assert-FileDigest $path $step.before
                continue
            }
            if ($null -ne $step.before) { Assert-FileDigest $backup $step.before }
            if ($null -ne $step.after -and ![IO.File]::Exists($stage)) {
                Assert-FileDigest $path $step.after
                [IO.File]::Move($path, $stage)
                if ((Get-Digest (Read-OptionalBytes $stage)) -cne $step.after) {
                    [IO.File]::Move($stage, $path)
                    throw "Conflict restoring $path"
                }
            }
            if ($null -ne $step.before) {
                [IO.File]::Move($backup, $path)
            }
        } catch { $issues += $_.Exception.Message }
    }
    if ($issues.Count) { throw "Recovery pending. $($issues -join ' | ')" }
    [IO.File]::Move((Get-SafePath $Workspace 'pending.json'), (Get-SafePath $Workspace "$($journal.id)-recovered.json"))
}

function Write-Transaction($Project, $Workspace, $Plan, [scriptblock] $Probe) {
    $id = [guid]::NewGuid().ToString('N')
    $pending = Get-SafePath $Workspace 'pending.json'
    $last = Get-SafePath $Workspace 'last.json'
    $journal = [ordered]@{ id = $id; steps = $Plan.Steps }
    for ($i = 0; $i -lt $Plan.Steps.Count; $i++) {
        $step = $Plan.Steps[$i]
        if ($step.action -in 'Add','Update') {
            $stage = Get-SafePath $Workspace "$id-new-$i"
            [IO.File]::WriteAllBytes($stage, $Plan.Payload[$step.path])
            Assert-FileDigest $stage $step.after
        }
    }
    $prepared = Get-SafePath $Workspace "$id-prepared.json"
    [IO.File]::WriteAllText($prepared, (ConvertTo-Json $journal -Depth 6))
    if ($Probe) { & $Probe 'prepared' '' }
    foreach ($step in $Plan.Steps) {
        Assert-FileDigest (Get-SafePath $Project $step.path) $step.before
    }
    [IO.File]::Move($prepared, $pending)
    try {
        for ($i = 0; $i -lt $Plan.Steps.Count; $i++) {
            $step = $Plan.Steps[$i]
            if ($step.action -eq 'Unchanged') { continue }
            $path = Get-SafePath $Project $step.path
            Assert-FileDigest $path $step.before
            if ($null -ne $step.before) {
                $backup = Get-SafePath $Workspace "$id-old-$i"
                [IO.File]::Move($path, $backup)
                if ((Get-Digest (Read-OptionalBytes $backup)) -cne $step.before) {
                    [IO.File]::Move($backup, $path)
                    throw "Concurrent change to $path"
                }
            }
            if ($null -ne $step.after) {
                $null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path))
                $stage = Get-SafePath $Workspace "$id-new-$i"
                [IO.File]::Move($stage, $path)
            }
            if ($Probe) { & $Probe 'published' $step.path }
        }
        foreach ($step in $Plan.Steps) {
            Assert-FileDigest (Get-SafePath $Project $step.path) $step.after
        }
        [IO.File]::Move($pending, $last, $true)
    } catch {
        Restore-Interrupted $Project $Workspace
        throw
    }
}

function Invoke-PilotChange {
    param($Project, $Command, $Fixtures, $Version, $Modules, $Apply, $PreviewId, [scriptblock] $Probe)
    $workspace = Get-PilotWorkspace $Project
    $Project = Join-Path $workspace 'Test project'
    $guard = $null
    try {
        if ($Apply) {
            $guard = [IO.File]::Open((Get-SafePath $workspace 'writer'), 'Open', 'ReadWrite', 'None')
        }
        $pending = [IO.File]::Exists((Get-SafePath $workspace 'pending.json'))
        if ($Command -eq 'Recover') {
            $journal = Read-Journal $workspace 'pending.json'
            $plan = Get-ReversalPlan $Project $workspace $journal -Interrupted
        } elseif ($pending) { throw 'Interrupted transaction. Preview Recover before continuing.' }
        elseif ($Command -eq 'Rollback') {
            $plan = Get-ReversalPlan $Project $workspace (Read-Journal $workspace 'last.json')
        }
        else { $plan = Get-InstallPlan $Project $Fixtures $Version $Modules }

        $identity = [ordered]@{ project = $Project; command = $Command; steps = $plan.Steps }
        if ($Command -eq 'Recover') { $identity.id = $journal.id }
        $token = Get-Digest $utf8.GetBytes((ConvertTo-Json $identity -Depth 6 -Compress))
        $conflicts = @($plan.Steps | Where-Object action -eq 'Conflict')
        $changes = @($plan.Steps | Where-Object action -in 'Add','Update','Retire')
        if ($Apply) {
            if ($conflicts.Count) { throw "Conflict - $($conflicts.path -join ', ')" }
            if ($PreviewId -cne $token) { throw 'Preview missing or stale. Preview again before applying.' }
            if ($Command -eq 'Recover') { Restore-Interrupted $Project $workspace }
            elseif ($changes.Count) { Write-Transaction $Project $workspace $plan $Probe }
        }
        [pscustomobject]@{
            Command = $Command
            Applied = [bool] $Apply
            PreviewId = $token
            Conflicts = @($conflicts | ForEach-Object path)
            ChangeCount = $changes.Count
            Steps = $plan.Steps
        }
    } finally { if ($guard) { $guard.Dispose() } }
}
