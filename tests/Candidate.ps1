#requires -Version 7.4
# Exercise two independent source trees. Never invoke the installer.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path $PSScriptRoot
. "$root/src/Bundle.ps1"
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
    if ($workflows.Count -ne 9 -or (Compare-Object $fixture.proposedSharedWorkflowPaths $workflows -CaseSensitive)) {
        throw 'Workflow destinations differ from the audited source inventory'
    }
    foreach ($item in $managed) {
        if ($item.path -cnotmatch '^(\.agents/(skills|framework)/|tools/engineering/)' -or
            $item.path -like '*project-guidance.md' -or $item.module -cnotin $source.manifest.modules.Keys) {
            throw "Ownership conflict at $($item.path)"
        }
    }
    if ($managed.Count -ne 27) { throw 'Unexpected shared file count' }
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
    Write-Host "Candidate passed 2 builds and a kit rebuild, $($one.files) files each, 27 managed paths and $($checked.Count) refusals"
    Write-Host "Manifest $($one.manifestId)"
}
finally {
    if ($first) { & "$root/Remove-PilotTarget.ps1" -Project $first }
    if ($second) { & "$root/Remove-PilotTarget.ps1" -Project $second }
}
