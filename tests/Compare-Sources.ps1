#requires -Version 7.0
# Optional, read-only source audit. No checkout, network fetch or worktree content.
param([string] $Parent = (Split-Path (Split-Path $PSScriptRoot)), [switch] $Details)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$data = Get-Content -Raw -LiteralPath "$PSScriptRoot/../docs/Engineering-Framework-Pilot.json" | ConvertFrom-Json
$folders = @{
    'rmannstaedt/AegisSync' = 'AegisSync'
    'rmannstaedt/elenas-business-ledger' = "Elena's Business Ledger"
    'rmannstaedt/Cadenza-Music-Library' = 'Cadenza Music Library'
    'rmannstaedt/chatgpt-project-archiver' = 'ChatGPT Project Archiver'
}
$paths = $data.proposedSharedWorkflowPaths
if ($data.projects.Count -ne 4 -or $paths.Count -ne 9 -or @($paths -like '*/SKILL.md').Count -ne 8) {
    throw 'Unexpected inventory shape'
}
$versions = @{}
$checked = 0
$links = @()
foreach ($project in $data.projects) {
    $repo = $project.repo
    $argsGit = @('--no-optional-locks','--no-lazy-fetch','-C',(Join-Path $Parent $folders[$repo]))
    $revision = $project.revision
    git @argsGit cat-file -e "$revision^{commit}" 2>$null
    if ($LASTEXITCODE) {
        $revision = git @argsGit rev-parse --verify HEAD
        Write-Host "$repo missing local pin, checking exact inventory blobs at $revision"
    }
    $tree = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
    git @argsGit ls-tree -r $revision | ForEach-Object {
        if ($_ -cmatch '^\d+ blob (\w+)\t(.+)$') { $tree.Add($Matches[2], $Matches[1]) }
    }
    if ($LASTEXITCODE) { throw "Cannot inspect $repo" }
    foreach ($file in $project.files) {
        $path = $file.path
        if (!$tree.ContainsKey($path) -or $tree[$path] -cne $file.gitBlob) {
            throw "$repo $path expected $($file.gitBlob) at $revision, got $($tree[$path])"
        }
        $checked++
        if ($path -cnotin $paths) { continue }
        $lines = @(git @argsGit cat-file blob $file.gitBlob)
        if ($LASTEXITCODE -or !$lines.Count) { throw "Unreadable workflow $repo $path" }
        $versions[$path] += @($file.gitBlob)
        if ($Details) {
            Write-Host "$repo $path $($file.gitBlob) ($($lines.Count) lines)"
            Write-Host (($lines -cmatch '^(## |description:)') -join ' | ')
        }
        if ($repo -like '*/Cadenza-*') {
            $links += [regex]::Matches(($lines -join "`n"),'\.ai/[\w./*-]*') | ForEach-Object {
                $destination = $_.Value.Replace('.ai/', '.agents/').TrimEnd('*','/')
                $found = $tree.ContainsKey($destination) -or @($tree.Keys -clike "$destination/*").Count -gt 0
                [pscustomobject]@{ Destination = $destination; Exists = $found }
            }
        }
    }
    Write-Host "$repo matched $($project.files.Count) files"
}
foreach ($path in $paths) {
    if ($versions[$path].Count -ne 3 -or @($versions[$path] | Sort-Object -Unique).Count -ne 3) {
        throw "$path expected three different blobs"
    }
    Write-Host "$path $(( $versions[$path] | ForEach-Object { $_.Substring(0,8) } ) -join ' ')"
}
if ($checked -ne 78 -or $links.Count -ne 109) { throw "Found $checked files and $($links.Count) old references" }
$links | Group-Object Destination | ForEach-Object {
    Write-Host "$($_.Name) exists=$($_.Group[0].Exists) occurrences=$($_.Count)"
}
Write-Host "Matched $checked files, 9 triples, $($links.Count) old references, $(@($links | Where-Object Exists).Count) mapped to tracked paths"
