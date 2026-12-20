# All installer operations use literal paths. The pilot has a deliberately small
# namespace, including when reading an old lock or a recovery journal.
$lockPath = '.agents/framework.lock.json'
$utf8 = [Text.UTF8Encoding]::new($false, $true)

function Get-Digest([byte[]] $Bytes) {
    if ($null -ne $Bytes) { [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($Bytes)) }
}

function ConvertTo-ManagedText([byte[]] $Bytes) {
    $text = $utf8.GetString($Bytes).Replace("`r`n", "`n")
    if ($text.Contains("`r") -or $text.Contains([char]0)) { throw 'Invalid managed text' }
    return ,$utf8.GetBytes($text)
}

function Get-SafePath([string] $Directory, [string] $Relative) {
    $path = $Directory
    if ([IO.File]::GetAttributes($path) -band [IO.FileAttributes]::ReparsePoint) { throw "Link refused at $path" }
    foreach ($segment in $Relative.Split('/')) {
        if ($segment -cnotmatch '^[a-zA-Z0-9._ -]+$' -or $segment -match '[. ]$') {
            throw "Unsafe path $Relative"
        }
        $path = [IO.Path]::Combine($path, $segment)
        try { $attributes = [IO.File]::GetAttributes($path) }
        catch [IO.FileNotFoundException], [IO.DirectoryNotFoundException] { continue }
        if ($attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Link refused at $path" }
    }
    return $path
}

function Get-PilotWorkspace([string] $Project) {
    $temp = [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath())
    $relative = [IO.Path]::GetRelativePath($temp, [IO.Path]::GetFullPath($Project)).Replace('\','/')
    if ($relative -cnotmatch '^(Praxis [a-f0-9]{12})/Test project$') { throw 'Expected a disposable Praxis target' }
    $workspace = Get-SafePath $temp $Matches[1]
    $marker = Get-SafePath $workspace 'pilot'
    $gitDir = Get-SafePath $workspace 'Test project/.git'
    if (![IO.Directory]::Exists($gitDir) -or [IO.File]::ReadAllText($marker) -cne 'Praxis disposable target v1') {
        throw 'Missing disposable Git repository or pilot marker'
    }
    return $workspace
}

function Get-ManagedModule([string] $Path) {
    switch -CaseSensitive ($Path) {
        '.agents/skills/plan-runner/SKILL.md' { return 'core' }
        '.agents/skills/plan-runner/references/checks.md' { return 'core' }
        '.agents/skills/plan-runner/references/verification.md' { return 'core' }
        '.agents/skills/database-migration-review/SKILL.md' { return 'database' }
        default { throw "InvalidPackage - reserved or unsafe path $Path" }
    }
}

function Read-OptionalBytes([string] $Path) {
    try { return ,([IO.File]::ReadAllBytes($Path)) }
    catch [IO.FileNotFoundException], [IO.DirectoryNotFoundException] { return $null }
}

function Get-Release([string] $Fixtures, [string] $Version, [bool] $Database) {
    if ($Version -cnotin '1.0.0','1.1.0') { throw "Unsupported pilot version $Version" }
    $dir = Get-SafePath $Fixtures $Version
    $manifest = [IO.File]::ReadAllText((Get-SafePath $dir 'manifest.json'), $utf8) | ConvertFrom-Json -AsHashtable
    if ($manifest.schemaVersion -isnot [long] -or $manifest.schemaVersion -ne 1 -or
        $manifest.version -isnot [string] -or $manifest.version -cne $Version -or
        $manifest.files -isnot [array] -or $manifest.retired -isnot [array]) { throw 'InvalidPackage - manifest' }

    $payload = [ordered]@{}
    $hashes = [ordered]@{}
    $seen = @{}
    foreach ($entry in $manifest.files) {
        $path = $entry.path
        if ($path -isnot [string] -or $entry.module -isnot [string] -or
            $entry.source -isnot [string] -or $entry.sha256 -isnot [string]) { throw 'InvalidPackage - malformed entry' }
        if ($seen.ContainsKey($path)) { throw "InvalidPackage - duplicate $path" }
        $seen[$path] = $true
        $module = Get-ManagedModule $path
        if ($entry.module -cne $module -or $entry.source -cnotmatch '^[a-z-]+\.md$') {
            throw "InvalidPackage - invalid module or source for $path"
        }
        $bytes = Read-OptionalBytes (Get-SafePath $dir $entry.source)
        if ($null -eq $bytes) { throw "InvalidPackage - missing payload $path" }
        $bytes = ConvertTo-ManagedText $bytes
        $hash = Get-Digest $bytes
        if ($hash -cne $entry.sha256) { throw "InvalidPackage - digest mismatch $path" }
        if ($module -eq 'core' -or $Database) {
            $payload[$path] = $bytes
            $hashes[$path] = $hash
        }
    }
    foreach ($path in $manifest.retired) {
        if ($path -isnot [string]) { throw 'InvalidPackage - malformed retirement' }
        $null = Get-ManagedModule $path
        if ($seen.ContainsKey($path)) { throw "InvalidPackage - duplicate $path" }
        $seen[$path] = $true
    }

    # Validate each complete fixture even when an optional module is disabled.
    $reference = if ($Version -eq '1.0.0') { 'checks' } else { 'verification' }
    $required = @('.agents/skills/plan-runner/SKILL.md', ".agents/skills/plan-runner/references/$reference.md")
    if ($Version -eq '1.1.0') { $required += '.agents/skills/database-migration-review/SKILL.md' }
    if ($manifest.files.Count -ne $required.Count -or @($required.Where({ $_ -cnotin $manifest.files.path })).Count) {
        throw 'InvalidPackage - incomplete file list'
    }
    $modules = @('core')
    if ($Database) { $modules += 'database' }
    $lock = [ordered]@{ schemaVersion = 1; version = $Version; modules = $modules; files = $hashes }
    $json = (ConvertTo-Json $lock -Compress -Depth 5) + "`n"
    [pscustomobject]@{ Payload = $payload; Hashes = $hashes; Retired = $manifest.retired; Lock = $utf8.GetBytes($json) }
}

function New-FileStep($Path, $Action, $Before, $After) {
    [pscustomobject][ordered]@{
        path = $Path
        action = $Action
        before = Get-Digest $Before
        after = Get-Digest $After
    }
}

function Get-InstallPlan($Project, $Fixtures, $Version, $Modules) {
    $oldLock = Read-OptionalBytes (Get-SafePath $Project $lockPath)
    $base = @{}
    if ($null -ne $oldLock) {
        $saved = $utf8.GetString($oldLock) | ConvertFrom-Json -AsHashtable
        $database = $saved.modules -ccontains 'database'
        $previous = Get-Release $Fixtures $saved.version $database
        if ((Get-Digest (ConvertTo-ManagedText $oldLock)) -cne (Get-Digest $previous.Lock)) {
            throw 'Invalid or modified framework lock'
        }
        if ([version]$Version -lt [version]$saved.version) { throw 'Use Rollback to restore the previous installation' }
        if ($Modules.Count -and !$database) { throw 'Module selection is pinned at installation' }
        $base = $previous.Hashes
    } else {
        $database = $Modules -contains 'database'
    }
    $release = Get-Release $Fixtures $Version $database
    $steps = @(
        foreach ($path in @(@($base.Keys) + @($release.Hashes.Keys) | Sort-Object -Unique)) {
            $target = $release.Hashes[$path]
            if ($null -eq $target -and $path -cnotin $release.Retired) { throw "InvalidPackage - undeclared retirement $path" }
            $bytes = Read-OptionalBytes (Get-SafePath $Project $path)
            $current = if ($null -ne $bytes) { Get-Digest (ConvertTo-ManagedText $bytes) }
            $action = Get-PathDecision $false $base[$path] $current $target
            $after = if ($action -eq 'Unchanged') { ,$bytes } else { ,$release.Payload[$path] }
            New-FileStep $path $action $bytes $after
        }
        $lockAction = if ($null -eq $oldLock) { 'Add' }
            elseif ((Get-Digest (ConvertTo-ManagedText $oldLock)) -ceq (Get-Digest $release.Lock)) { 'Unchanged' }
            else { 'Update' }
        if ($lockAction -eq 'Unchanged') { $release.Payload[$lockPath] = $oldLock }
        else { $release.Payload[$lockPath] = $release.Lock }
        New-FileStep $lockPath $lockAction $oldLock $release.Payload[$lockPath]
    )
    [pscustomobject]@{ Steps = $steps; Payload = $release.Payload }
}
