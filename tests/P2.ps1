. "$root/src/Files.ps1"
. "$root/src/Transaction.ps1"
$kit = "$root/Framework.ps1"
$fixtures = "$root/fixtures"
$runner = '.agents/skills/plan-runner/SKILL.md'
$old = '.agents/skills/plan-runner/references/checks.md'
$new = '.agents/skills/plan-runner/references/verification.md'
$local = '.agents/skills/plan-runner/references/project-guidance.md'
$db = '.agents/skills/database-migration-review/SKILL.md'
$protected = @('AGENTS.md','.agents/project-profile.md','.agents/framework.json',$local,
    '.agents/skills/custom/SKILL.md','tools/project/Verify.ps1','.agents/implementation-plans/local.md','unrelated.txt')
$targets = [Collections.Generic.List[string]]::new()

function New-TestProject {
    $project = & "$root/New-PilotTarget.ps1"
    $targets.Add($project)
    foreach ($path in $protected) {
        $full = Join-Path $project $path
        $null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($full))
        [IO.File]::WriteAllBytes($full, [byte[]](255,0,13,10,42))
    }
    return $project
}

function Get-Snapshot($Directory) {
    $state = [ordered]@{}
    foreach ($file in (Get-ChildItem -LiteralPath $Directory -Force -Recurse -File | Sort-Object FullName)) {
        $relative = [IO.Path]::GetRelativePath($Directory, $file.FullName).Replace('\','/')
        $state[$relative] = (Get-FileHash -LiteralPath $file.FullName).Hash
    }
    return $state
}

function Assert-GitFiles($Project, $Managed) {
    $status = @(git --no-optional-locks -c core.fsmonitor=false -C $Project status --short --untracked-files=all --ignored)
    if ($LASTEXITCODE) { throw 'git status failed' }
    $expected = @(($protected + $Managed) | Sort-Object)
    Assert-Equal @($status | ForEach-Object { $_.Substring(3) } | Sort-Object) $expected 'git status file inventory'
    if ($status -match '^(?!\?\?|!!)') { throw 'Unexpected index changes' }
    Write-Host "Git status ($($status.Count) paths including $($protected.Count) private files) $($Managed -join ', ')"
}

function Invoke-CheckedInstall($Project, $Version, [string[]] $Modules = @()) {
    $parameters = @{ Project = $Project; Version = $Version; Modules = $Modules }
    $preview = & $kit Install @parameters
    $applied = & $kit Install @parameters -Apply -PreviewId $preview.PreviewId
    Assert-Equal $applied.Steps $preview.Steps 'preview and apply'
    return $applied
}

function Assert-Blocked($Project, $Path) {
    $before = Get-Snapshot $Project
    $preview = & $kit Install -Project $Project -Version 1.1.0
    Assert-Equal $preview.Conflicts @($Path) 'blocking path'
    Assert-Throws { & $kit Install -Project $Project -Version 1.1.0 -Apply -PreviewId $preview.PreviewId } 'Conflict'
    Assert-Equal (Get-Snapshot $Project) $before 'no partial writes'
}

try {
    $primary = New-TestProject
    $workspace = Get-PilotWorkspace $primary
    $initial = Get-Snapshot $primary
    Test-Case 'isolated target and read-only preview' {
        Assert-Throws { & $kit Install -Project $root -Version 1.0.0 } 'disposable'
        $before = Get-Snapshot $workspace
        $preview = & $kit Install -Project $primary -Version 1.0.0 -Modules database
        Assert-Equal $preview.ChangeCount 3 'first install'
        Assert-Throws { & $kit Install -Project $primary -Version 1.0.0 -Apply } 'PreviewId'
        Assert-Equal (Get-Snapshot $workspace) $before 'preview writes'
    }
    Test-Case 'first install, exact repeat, project files and Git metadata' {
        $result = Invoke-CheckedInstall $primary 1.0.0 database
        Assert-Equal $result.Steps[-1].path $lockPath 'lock last'
        Assert-GitFiles $primary @($runner,$old,$lockPath)
        $before = Get-Snapshot $workspace
        Assert-Equal (Invoke-CheckedInstall $primary 1.0.0).ChangeCount 0 'repeat 1.0.0'
        Assert-Equal (Get-Snapshot $workspace) $before 'repeat writes'
        $current = Get-Snapshot $primary
        foreach ($path in $initial.Keys) { Assert-Equal $current[$path] $initial[$path] $path }
    }
    $v1 = Get-Snapshot $primary
    Test-Case 'clean upgrade, renamed reference and optional module' {
        $result = Invoke-CheckedInstall $primary 1.1.0
        $expected = @{$runner='Update'; $old='Retire'; $new='Add'; $db='Add'; $lockPath='Update'}
        Assert-Equal $result.ChangeCount 5 'upgrade count'
        $current = Get-Snapshot $primary
        foreach ($step in $result.Steps) {
            Assert-Equal $step.action $expected[$step.path] $step.path
            Assert-Equal $current[$step.path] $step.after "published $($step.path)"
        }
        foreach ($path in $initial.Keys) { Assert-Equal $current[$path] $initial[$path] $path }
        Assert-GitFiles $primary @($runner,$new,$db,$lockPath)
        $before = Get-Snapshot $workspace
        Assert-Equal (Invoke-CheckedInstall $primary 1.1.0).ChangeCount 0 'repeat 1.1.0'
        Assert-Equal (Get-Snapshot $workspace) $before 'upgrade repeat writes'
    }
    Test-Case 'fresh install equals upgrade byte for byte' {
        $fresh = New-TestProject
        $null = Invoke-CheckedInstall $fresh 1.1.0 database
        $snap = Get-Snapshot $fresh
        $expected = Get-Snapshot $primary
        foreach ($path in $runner,$new,$db,$lockPath) { Assert-Equal $snap[$path] $expected[$path] $path }
    }
    Test-Case 'core stays core' {
        $core = New-TestProject
        $null = Invoke-CheckedInstall $core 1.0.0
        Assert-Equal (Invoke-CheckedInstall $core 1.1.0).ChangeCount 4 'core upgrade'
        Assert-GitFiles $core @($runner,$new,$lockPath)
    }
    Test-Case 'rollback includes exact prior lock' {
        $preview = & $kit Rollback -Project $primary
        $null = & $kit Rollback -Project $primary -Apply -PreviewId $preview.PreviewId
        Assert-Equal (Get-Snapshot $primary) $v1 'rollback current and private bytes'
    }
    Test-Case 'rollback refuses concurrent edit' {
        $target = New-TestProject
        $null = Invoke-CheckedInstall $target 1.0.0
        $preview = & $kit Rollback -Project $target
        [IO.File]::AppendAllText("$target/$runner", 'changed')
        $before = Get-Snapshot $target
        Assert-Throws { & $kit Rollback -Project $target -Apply -PreviewId $preview.PreviewId } 'Conflict'
        Assert-Equal (Get-Snapshot $target) $before 'rollback conflict'
    }
    foreach ($path in $runner,$old) {
        Test-Case "modified $path" {
            $target = New-TestProject
            $null = Invoke-CheckedInstall $target 1.0.0 database
            [IO.File]::AppendAllText("$target/$path",'local')
            Assert-Blocked $target $path
        }
    }
    Test-Case 'manual deletion' {
        $target = New-TestProject
        $null = Invoke-CheckedInstall $target 1.0.0
        [IO.File]::Move("$target/$runner", "$target/saved.md")
        Assert-Blocked $target $runner
    }
    Test-Case 'identical unowned collision' {
        $target = New-TestProject
        [IO.File]::Copy("$fixtures/1.1.0/plan-runner.md","$target/$runner")
        Assert-Blocked $target $runner
    }
    Test-Case 'modified lock cannot claim a path' {
        $target = New-TestProject
        $null = Invoke-CheckedInstall $target 1.0.0
        $file = "$target/$lockPath"
        [IO.File]::WriteAllText($file, [IO.File]::ReadAllText($file).Replace($runner,$local))
        Assert-Throws { & $kit Install -Project $target -Version 1.1.0 } 'modified framework lock'
    }
    Test-Case 'CRLF is equivalent but a stale preview cannot write' {
        $target = New-TestProject
        $null = Invoke-CheckedInstall $target 1.0.0
        $preview = & $kit Install -Project $target -Version 1.1.0
        $file = "$target/$runner"
        [IO.File]::WriteAllText($file, [IO.File]::ReadAllText($file).Replace("`n","`r`n"))
        $before = Get-Snapshot $target
        Assert-Throws { & $kit Install -Project $target -Version 1.1.0 -Apply -PreviewId $preview.PreviewId } 'stale'
        Assert-Equal (Invoke-CheckedInstall $target 1.0.0).ChangeCount 0 'CRLF'
        Assert-Equal (Get-Snapshot $target) $before 'preserve CRLF'
    }
    Test-Case 'complete recheck before first write' {
        $target = New-TestProject
        $null = Invoke-CheckedInstall $target 1.0.0
        $preview = & $kit Install -Project $target -Version 1.1.0
        $before = Get-Snapshot $target
        Assert-Throws {
            Invoke-PilotChange $target Install $fixtures 1.1.0 @() $true $preview.PreviewId {
                param($point)
                if ($point -eq 'prepared') { [IO.File]::AppendAllText("$target/$runner",'concurrent') }
            }
        } 'changed file'
        $before[$runner] = (Get-FileHash -LiteralPath "$target/$runner").Hash
        Assert-Equal (Get-Snapshot $target) $before 'only concurrent change'
    }
    Test-Case 'write failure reverts all published files and lock' {
        $preview = & $kit Install -Project $primary -Version 1.1.0
        Assert-Throws {
            Invoke-PilotChange $primary Install $fixtures 1.1.0 @() $true $preview.PreviewId {
                param($point,$path)
                if ($point -eq 'published' -and $path -eq $lockPath) { throw 'injected failure' }
            }
        } 'injected failure'
        Assert-Equal (Get-Snapshot $primary) $v1 'restore on error'
    }
    Test-Case 'concurrent edit during failure is kept and recovery stays pending' {
        $target = New-TestProject
        $null = Invoke-CheckedInstall $target 1.0.0
        $preview = & $kit Install -Project $target -Version 1.1.0
        $before = Get-Snapshot $target
        Assert-Throws {
            Invoke-PilotChange $target Install $fixtures 1.1.0 @() $true $preview.PreviewId {
                param($point,$path)
                if ($point -eq 'published' -and $path -eq $runner) {
                    [IO.File]::WriteAllText("$target/$runner",'user edit')
                    throw 'injected failure'
                }
            }
        } 'Recovery pending'
        Assert-Equal ([IO.File]::ReadAllText("$target/$runner")) 'user edit' 'concurrent edit'
        Assert-Throws { & $kit Install -Project $target -Version 1.1.0 } 'Interrupted'
        $recover = & $kit Recover -Project $target
        Assert-Equal $recover.Conflicts @($runner) 'recovery flags changed path'
        Assert-Throws { & $kit Recover -Project $target -Apply -PreviewId $recover.PreviewId } 'Conflict'
        $before[$runner] = (Get-FileHash -LiteralPath "$target/$runner").Hash
        Assert-Equal (Get-Snapshot $target) $before 'unaffected recovery'
    }
    Test-Case 'child exits after lock publication, fresh detection and recovery' {
        $preview = & $kit Install -Project $primary -Version 1.1.0
        & pwsh -NoProfile -File "$PSScriptRoot/Interrupt.ps1" -Project $primary -PreviewId $preview.PreviewId
        Assert-Equal $LASTEXITCODE 73 'forced interruption'
        Assert-Equal (Get-Snapshot $primary)[$lockPath] $preview.Steps[-1].after 'new lock reached disk'
        Assert-Throws { & $kit Install -Project $primary -Version 1.1.0 } 'Interrupted'
        $recover = & $kit Recover -Project $primary
        Assert-Equal $recover.ChangeCount 5 'recovery preview'
        foreach ($step in $recover.Steps) { Assert-Equal $step.after $v1[$step.path] "restore $($step.path)" }
        $restored = & $kit Recover -Project $primary -Apply -PreviewId $recover.PreviewId
        Assert-Equal $restored.Steps $recover.Steps 'recovery preview agrees'
        Assert-Equal (Get-Snapshot $primary) $v1 'recovered bytes including lock'
        Assert-Equal (Invoke-CheckedInstall $primary 1.1.0).ChangeCount 5 'successful retry'
    }
    Test-Case 'interrupted rollback restores upgraded state' {
        $before = Get-Snapshot $primary
        $preview = & $kit Rollback -Project $primary
        Assert-Throws {
            Invoke-PilotChange $primary Rollback $fixtures $null @() $true $preview.PreviewId {
                param($point,$path)
                if ($point -eq 'published' -and $path -eq $runner) { throw 'rollback interruption' }
            }
        } 'rollback interruption'
        Assert-Equal (Get-Snapshot $primary) $before 'reversed rollback'
    }
    Test-Case 'junction escape' {
        $target = New-TestProject
        $outside = Join-Path (Get-PilotWorkspace $target) 'outside'
        $null = [IO.Directory]::CreateDirectory($outside)
        $link = "$target/.agents/skills/database-migration-review"
        $null = New-Item -ItemType Junction -Path $link -Target $outside
        try {
            Assert-Throws { & $kit Install -Project $target -Version 1.1.0 -Modules database } 'Link refused'
            Assert-Equal @(Get-ChildItem -Force -LiteralPath $outside).Count 0 'outside unchanged'
        } finally { [IO.Directory]::Delete($link) }
    }
    $invalid = @(
        ,@('duplicate', { $m.files += $m.files[0] }, 'duplicate')
        ,@('companion', { $m.files[0].path = $local }, 'reserved')
        ,@('traversal', { $m.files[0].path = '../outside.md' }, 'unsafe')
        ,@('rooted', { $m.files[0].path = 'C:\outside.md' }, 'unsafe')
        ,@('source escape', { $m.files[0].source = '../outside.md' }, 'source')
        ,@('missing optional payload', { $m.files[2].source = 'missing.md' }, 'missing payload')
        ,@('content mismatch', { $m.files[0].sha256 = 'wrong' }, 'digest mismatch')
        ,@('implicit retirement', { $m.retired = @() }, 'undeclared retirement')
        ,@('incomplete manifest', { $m.files = @($m.files[0]) }, 'incomplete file list')
        ,@('wrong module', { $m.files[2].module = 'core' }, 'invalid module')
    )
    $target = New-TestProject
    $null = Invoke-CheckedInstall $target 1.0.0
    $copy = Join-Path (Get-PilotWorkspace $target) 'fixtures'
    Copy-Item -LiteralPath $fixtures -Destination $copy -Recurse
    foreach ($scenario in $invalid) {
        Test-Case "package/$($scenario[0])" {
            $before = Get-Snapshot $target
            $m = Get-Content -Raw -LiteralPath "$fixtures/1.1.0/manifest.json" | ConvertFrom-Json
            & $scenario[1]
            [IO.File]::WriteAllText("$copy/1.1.0/manifest.json", (ConvertTo-Json $m -Depth 6))
            Assert-Throws { Invoke-PilotChange $target Install $copy 1.1.0 @() $true 'invalid' } $scenario[2]
            Assert-Equal (Get-Snapshot $target) $before $scenario[0]
        }
    }
} finally {
    foreach ($project in $targets) { & "$root/Remove-PilotTarget.ps1" -Project $project }
}
