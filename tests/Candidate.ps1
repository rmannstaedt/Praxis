#requires -Version 7.4
# Exercise two independent source trees. Never invoke the installer.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path $PSScriptRoot
. "$root/tools/project/KitArchive.ps1"
$source = Get-PraxisSnapshot $root
$checked = [Collections.Generic.List[string]]::new()

function Expect-Refusal([string] $Label, [string] $Message, [scriptblock] $Operation) {
    try { $null = & $Operation }
    catch {
        if ($_.Exception.Message -notmatch $Message) { throw }
        $checked.Add($Label)
        return
    }
    throw "Accepted $Label"
}

function Copy-CandidateInput([string] $Target, [switch] $WindowsLines) {
    foreach ($file in $source.manifest.files) {
        $path = Join-Path $Target $file.source
        $null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path))
        $text = [Text.Encoding]::UTF8.GetString($source.bytes[$file.source])
        if ($WindowsLines) { $text = $text.Replace("`n","`r`n") }
        [IO.File]::WriteAllText($path,$text)
    }
}

function Assert-IdenticalCandidates($Builds) {
    foreach ($build in $Builds) {
        $null = Test-PraxisBundle $build.directory $source.manifestId
        $paths = @(Get-PraxisTreeFiles $build.directory $build.directory)
        if (Compare-Object @($source.bytes.Keys) $paths -CaseSensitive) { throw 'File lists differ' }
        if ($build.manifestId -cne $source.manifestId) { throw 'Manifest identities differ' }
        foreach ($path in $paths) {
            $actual = [IO.File]::ReadAllBytes("$($build.directory)/$path")
            if (![Linq.Enumerable]::SequenceEqual[byte]($actual,$source.bytes[$path])) { throw "Different bytes at $path" }
        }
        & "$($build.directory)/tests/Compatibility.ps1"
    }
}

function Assert-Ownership {
    $fixture = Read-PraxisJson ([IO.File]::ReadAllText("$root/docs/Engineering-Framework-Pilot.json"))
    $managed = @($source.manifest.files | Where-Object { $null -ne $_.path })
    $workflows = @($managed.path -clike '.agents/skills/*')
    $expected = $fixture.proposedSharedWorkflowPaths + '.agents/skills/domain-analysis/SKILL.md'
    if ($workflows.Count -ne 10 -or (Compare-Object $expected $workflows -CaseSensitive)) {
        throw 'Workflow destinations differ from the audited source inventory'
    }
    foreach ($item in $managed) {
        if ($item.path -cnotmatch '^(\.agents/(skills|framework)/|tools/engineering/)' -or
            $item.path -like '*project-guidance.md' -or $item.module -cnotin $source.manifest.modules.Keys) {
            throw "Ownership conflict at $($item.path)"
        }
    }
    if ($managed.Count -ne 28) { throw 'Unexpected shared file count' }
    $notice = @($managed | Where-Object { $_.source -ceq 'LICENSE' })
    if ($notice.Count -ne 1 -or $notice[0].module -cne 'core' -or $notice[0].path -cne '.agents/framework/LICENSE') {
        throw 'Missing or misplaced Praxis license'
    }
    foreach ($project in $fixture.projects) {
        foreach ($file in $project.files) {
            if ($file.path -cin $managed.path -and $file.path -cnotin $workflows) {
                throw "Unexpected overlap with $($project.repo) $($file.path)"
            }
        }
    }
}

function Assert-RelativeKitPaths($Trial,$Baseline) {
    $previous=[Environment]::CurrentDirectory
    $sibling=(New-Item -ItemType Directory "$Trial/other").FullName
    Copy-Item -LiteralPath "$root/kits/$($Baseline.version)" -Destination "$Trial/source" -Recurse
    Push-Location $Trial
    try {
        # PowerShell can change locations independently of the process.
        [Environment]::CurrentDirectory=$sibling
        $null=Add-VerifiedKit -Store ./relative -Directory ./source -ExpectedId $Baseline.manifestId `
            -Revision 'trial' -Manager $Baseline.manager -Changes 'location' -Evidence 'relative paths'
        $index=Read-KitIndex ./relative
        $row=Get-PraxisSkillHistory architecture-review ./relative
        if ($index.kits.Count -ne 1 -or $row.manifest -ne (Resolve-Path "./relative/$($Baseline.version)/manifest.json").Path -or
            (Get-ChildItem -Force -LiteralPath $sibling)) { throw 'Used the wrong working directory' }
    } finally {
        [Environment]::CurrentDirectory=$previous
        Pop-Location
    }
}

function Assert-SkillRevisions($Store,[string[]]$Versions) {
    # Change every entry in one trial, then only the checklist in the next.
    $entries = @($source.manifest.files.path -clike '.agents/skills/*/SKILL.md')
    if ($entries.Count -ne 9) { throw 'Expected nine skill entries' }
    foreach ($entry in $entries) {
        $skill = $entry.Split('/')[2]
        $history = @(Get-PraxisSkillHistory $skill $Store)
        if (($history.version -join ',') -cne ($Versions -join ',')) { throw "Incomplete history for $skill" }
        if ($history[0].revision -ceq $history[1].revision) { throw "Missing candidate revision for $skill" }
        $hasChecklist = $skill -ceq 'code-review'
        $fileCount = if ($hasChecklist) { 2 } else { 1 }
        if ($history[-2].files -ne $fileCount -or $history[-1].files -ne $fileCount) {
            throw "Incorrect reference inventory for $skill"
        }
        if (($history[-2].revision -cne $history[-1].revision) -ne $hasChecklist) {
            throw "Reference-only change misclassified for $skill"
        }
    }
}

function New-TrialRelease($Folder,[version]$Current) {
    $next=[version]::new($Current.Major,$Current.Minor,($Current.Build+1)).ToString()
    $catalog="$Folder/framework/payload/framework/catalog.json"
    [IO.File]::WriteAllText($catalog,[IO.File]::ReadAllText($catalog).Replace(('"{0}"' -f $Current),('"{0}"' -f $next)))
    $compatibility="$Folder/tests/Compatibility.ps1"
    [IO.File]::WriteAllText($compatibility,[IO.File]::ReadAllText($compatibility).Replace("'$Current'","'$next'"))
    & "$Folder/Build-Candidate.ps1"
}

function Assert-KitArchive($Candidate,$Trial) {
    $store="$Trial/verification"
    $null=New-Item -ItemType Directory -Path "$store/index.json" -Force
    $baseline=(Read-KitIndex "$root/kits").kits[0]
    if ($baseline.version -cne '1.6.1' -or $baseline.manifestId -cne $Candidate.manifestId) {
        throw 'Candidate differs from the included framework'
    }
    Assert-RelativeKitPaths $Trial $baseline
    $common=@{Store=$store; Revision='fixture'; Manager='1.6.1'; Changes='trial'; Evidence='2026-12-24T11:00:00Z'}
    $included=@{Directory="$root/kits/$($baseline.version)"; ExpectedId=$baseline.manifestId}
    # Force index replacement to fail after publishing the complete first folder.
    Expect-Refusal 'interrupted archive' 'Move' { Add-VerifiedKit @common @included }
    if (![IO.Directory]::Exists("$store/$($baseline.version)")) { throw 'Did not reach index publication' }
    [IO.Directory]::Move("$store/index.json","$Trial/interrupted-index")
    $null=Add-VerifiedKit @common @included
    $hash=(Get-FileHash "$store/index.json").Hash
    if ((Read-KitIndex $store).kits[0].evidence -cne $common.Evidence) { throw 'Lost evidence identity' }
    $null=Add-VerifiedKit @common -Directory $Candidate.directory -ExpectedId $Candidate.manifestId
    if ((Get-FileHash "$store/index.json").Hash -cne $hash) { throw 'Retry rewrote archive' }
    $other="$Trial/variant"
    Copy-CandidateInput $other
    foreach ($entry in Get-ChildItem "$other/framework/payload/skills" -File -Recurse -Filter SKILL.md) {
        [IO.File]::AppendAllText($entry.FullName,"Separate trial.")
    }
    $different=& "$other/Build-Candidate.ps1"
    Expect-Refusal 'same version different digest' 'Different identity' {
        Add-VerifiedKit @common -Directory $different.directory -ExpectedId $different.manifestId
    }
    $updated=New-TrialRelease $other $Candidate.frameworkVersion
    $null=Add-VerifiedKit @common -Directory $updated.directory -ExpectedId $updated.manifestId
    [IO.File]::AppendAllText("$other/framework/payload/skills/code-review/references/code-review-checks.md","Separate trial.")
    $variant=New-TrialRelease $other $updated.frameworkVersion
    $null=Add-VerifiedKit @common -Directory $variant.directory -ExpectedId $variant.manifestId
    Assert-SkillRevisions $store @($baseline.version,$updated.frameworkVersion,$variant.frameworkVersion)
    $missing="$store/$($baseline.version)/framework/payload/framework/start.md"
    [IO.File]::Move($missing,"$Trial/original.md")
    Expect-Refusal 'missing archive input' 'Missing framework' { Read-KitIndex $store }
    [IO.File]::WriteAllText($missing,'altered')
    Expect-Refusal 'altered archive input' 'Manifest does not match' { Read-KitIndex $store }
}

Assert-Ownership
$first = $second = $null
try {
    $first = & "$root/New-PilotTarget.ps1"
    $second = & "$root/New-PilotTarget.ps1"
    Copy-CandidateInput $first
    Copy-CandidateInput $second -WindowsLines
    $one = & "$first/Build-Candidate.ps1"
    $two = & "$second/Build-Candidate.ps1"
    $rebuilt = & "$($two.directory)/Build-Candidate.ps1"
    Assert-IdenticalCandidates @($one,$two,$rebuilt)
    Assert-KitArchive $one $first
    $bundle = $two.directory
    Expect-Refusal 'wrong pin' 'Unexpected manifest identity' { Test-PraxisBundle $bundle ('0' * 64) }
    $policy = "$bundle/framework/payload/framework/policy.md"
    $original = [IO.File]::ReadAllBytes($policy)
    [IO.File]::AppendAllText($policy,'Changed')
    Expect-Refusal 'changed policy' 'Manifest does not match' { Test-PraxisBundle $bundle }
    [IO.File]::WriteAllBytes($policy,$original)
    [IO.File]::WriteAllText("$bundle/manifest.json",'{}')
    Expect-Refusal 'edited manifest' 'Manifest does not match' { Test-PraxisBundle $bundle }
    $manifestPath = "$first/framework/payload/framework/catalog.json"
    $catalogue = [IO.File]::ReadAllText($manifestPath)
    foreach ($case in @(
        @('two owners','Duplicate ownership',{ $data.modules.ui.skills+='plan-runner' }),
        @('unsafe skill','Invalid skill',{ $data.modules.ui.skills=@('../local') }),
        @('module cycle','Module cycle',{ $data.modules.ui.requires=@('wpf') }),
        @('unknown dependency','Unknown module',{ $data.modules.wpf.requires=@('missing') }),
        @('unknown version','Unsupported review',{ $data.contracts.review=1 }),
        @('unknown contract','Invalid fields',{ $data.contracts.scope=1 }),
        @('unrecognised path grant','Invalid fields',{ $data.modules.core.path='.agents/framework.json' }),
        @('substituted domain skill','Incomplete skill set',{ $data.modules.core.skills[-1]='other' }),
        @('earlier candidate','Unsupported framework version',{ $data.frameworkVersion='1.6.1-rc.1' }),
        @('missing skill','Incomplete skill set',{ $data.modules.ui.skills=@() })
    )) {
        $data = Read-PraxisJson $catalogue
        & $case[2]
        [IO.File]::WriteAllText($manifestPath,(ConvertTo-Json $data -Depth 10))
        Expect-Refusal $case[0] $case[1] { Get-PraxisSnapshot $first }
    }
    [IO.File]::WriteAllText($manifestPath,$catalogue)
    $runner = "$first/framework/payload/skills/plan-runner/SKILL.md"
    $entry = [IO.File]::ReadAllText($runner)
    [IO.File]::WriteAllText($runner,$entry.Replace('name: plan-runner','name: code-review'))
    Expect-Refusal 'alias collision' 'Invalid skill entry' { Get-PraxisSnapshot $first }
    [IO.File]::WriteAllText($runner,$entry)
    $companion = "$first/framework/payload/skills/code-review/references/project-guidance.md"
    [IO.File]::WriteAllText($companion,'project owned')
    Expect-Refusal 'project-owned companion' 'Unowned file' { & "$first/Build-Candidate.ps1" }
    if ([IO.File]::ReadAllText($companion) -cne 'project owned' -or
        @(Get-ChildItem -LiteralPath "$first/artifacts").Count -ne 1) { throw 'Refusal changed output' }
    $lost = "$second/framework/payload/framework/modules/database.md"
    [IO.File]::Move($lost,"$second/held.md")
    Expect-Refusal 'missing reference' 'Missing framework' { Get-PraxisSnapshot $second }
    Write-Host "Candidate passed 2 builds and a kit rebuild, $($one.files) files each, 28 managed paths and $($checked.Count) refusals"
    Write-Host "Manifest $($one.manifestId)"
}
finally {
    if ($first) { & "$root/Remove-PilotTarget.ps1" -Project $first }
    if ($second) { & "$root/Remove-PilotTarget.ps1" -Project $second }
}
