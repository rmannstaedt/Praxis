#requires -Version 7.4
param([Parameter(Mandatory)][string]$Output)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$root=Split-Path $PSScriptRoot
. "$root/tools/project/SourceAnalysis.ps1"

function Assert-Control([bool]$Condition,[string]$Label) {
    if (!$Condition) { throw "Quality control failed $Label" }
}
function Expect-Failure([string]$Reason,[scriptblock]$Action) {
    try { & $Action } catch { if ($_.Exception.Message -match $Reason) { return }; throw }
    throw "Accepted $Reason"
}
function Get-TestScores($Text) {
    $tokens=$issues=$null
    $tree=[Management.Automation.Language.Parser]::ParseInput($Text,[ref]$tokens,[ref]$issues)
    if ($issues) { throw "$issues" }
    (Get-ScriptDecisions $tree 'fixture.ps1').score
}
$sample='if ($x) { $x-- };' * 24
$scores=Get-TestScores ("function Outer { $sample function Inner { $sample if (1) {} } }")
Assert-Control (($scores -join ',') -ceq '1,25,26') 'separate nested functions'
Assert-Control ((Get-TestScores 'if ($a -and $b) {} elseif ($c) {} else {}; switch ($x) { 1 {} 2 {} default {} }; foreach ($n in $x) {}') -eq 7) 'decision count'

function Test-CopyPair($First,$Second,[int]$Size) {
    $a=@{path='a';tokens=$First}
    $b=@{path='b';tokens=$Second}
    @(Find-QualityCopies @($a,$b) $Size | Where-Object { $_.first -ne $_.second }).Count
}
$sequence=@(1..50 | ForEach-Object { @{key="t$_";line=$_} })
Assert-Control ((Test-CopyPair $sequence $sequence 50) -eq 1) 'exactly 50'
Assert-Control ((Test-CopyPair $sequence $sequence[0..48] 50) -eq 0) 'only 49'
$snippet='class C { int Count(int x) { int n = x+2; return n; } }'
Expect-Failure 'Parse failed' { $null=Read-CSharpSource 'class Example {' }
Assert-Control (@(Read-CSharpSource "#if NET10_0`nclass Active {}`n#endif" @('NET10_0')).Count -gt 0) 'target constants'
$a=@(Read-CSharpSource $snippet)
$b=@(Read-CSharpSource ($snippet.Replace(' n',' local').Replace(' x',' arg')))
Assert-Control ((Test-CopyPair $a $b $a.Count) -eq 1) 'C# local names'
$c=@(Read-CSharpSource ($snippet.Replace('+2','-2')))
Assert-Control ((Test-CopyPair $a $c $a.Count) -eq 0) 'different operations'

# Independently expressed eligibility checks can diverge without a matching block.
$floor=[version]'1.5.0'
$eligible={param([version]$v) $v.Major -eq 1 -and $v -ge $floor}
$drift={param([version]$v) $v.CompareTo($floor) -gt 0 -and $v.Major -lt 2}
Assert-Control ((& $eligible $floor) -and !(& $drift $floor)) 'divergent floor'
$reader={param($v) & $eligible $v}
foreach ($v in '1.4.9','1.5.0','1.6.0','2.0.0') {
    Assert-Control ((& $reader $v) -eq ($v -in '1.5.0','1.6.0')) "shared version rule $v"
}
$settings=Import-PowerShellDataFile "$root/tools/project/Quality.psd1"
$engine=$settings.Projects['Praxis.Engine']
$assets=Get-Content -Raw -LiteralPath "$root/installer/Praxis.Engine/obj/project.assets.json" | ConvertFrom-Json -AsHashtable
$assets.project.restore.frameworks['net10.0-windows'].projectReferences['unexpected']=@{}
Expect-Failure 'project references' { Assert-QualityDependencies $root 'Praxis.Engine' $engine $assets }
$name='Praxis.Engine'
$inputs=Get-Content -LiteralPath "$Output/$name.inputs"
$run=(Get-Content -LiteralPath "$Output/$name.sarif" -Raw | ConvertFrom-Json -AsHashtable).runs[0]
$refs=Get-Content -LiteralPath "$Output/$name.references"
$packs=Get-Content -LiteralPath "$Output/$name.packs"
Expect-Failure 'unapproved assembly' { Assert-QualityReferences $root $name $engine $assets ($refs+"$root/Other.dll") $packs }
Expect-Failure 'compiler inputs' { Assert-QualityCompilation $root $name @('installer/Praxis.Engine/Absent.cs') @() }
Expect-Failure 'threshold inputs' { Assert-QualityAnalyzers $root $name @($inputs -notlike '*CodeMetricsConfig.txt') $run }
Expect-Failure 'editor configuration' { Assert-QualityAnalyzers $root $name ($inputs+"$root/installer/$name/.editorconfig") $run }
$invocation=$run.invocations[0]
$overrides=$invocation.ruleConfigurationOverrides
foreach ($id in 'IDE0051','CA1502') {
    $invocation.ruleConfigurationOverrides=@($overrides | Where-Object { $_.descriptor.id -ne $id })
    Expect-Failure "unavailable analyser $id" { Assert-QualityAnalyzers $root $name $inputs $run }
}
$invocation.executionSuccessful=$false
Expect-Failure 'failed analyser invocation' { Assert-QualityAnalyzers $root $name $inputs $run }

function Invoke-Fixture([string]$Body,[int]$Limit,[string]$Expected,[bool]$Success) {
    Set-Content -LiteralPath "$trial/CodeMetricsConfig.txt" -Value "CA1502: $Limit"
    Set-Content -LiteralPath "$trial/Fixture.cs" -Value "public class Fixture { $Body }"
    $log=& dotnet build "$trial/Fixture.csproj" -t:Rebuild -c Release --source $offline 2>&1
    if (($LASTEXITCODE -eq 0) -ne $Success -or ($Expected -and ($log -join ' ') -notmatch "Fixture\.cs\(1,\d+\):\s+(warning|error) $Expected\b") -or
        (!$Expected -and ($log -join ' ') -match 'CA1502')) { throw "Fixture $Limit $Expected failed. $log" }
}
$trial=& "$root/New-PilotTarget.ps1"
try {
    $offline=(New-Item -ItemType Directory "$trial/empty").FullName
    Copy-Item -LiteralPath "$root/installer/Directory.Build.props","$root/installer/.editorconfig" -Destination $trial
    Set-Content -LiteralPath "$trial/Fixture.csproj" -Value '<Project Sdk="Microsoft.NET.Sdk" />'
    $branch='if (x > 0) x--; '
    $method='public int Run(int x) { '+($branch*24)+'return x; }'
    Invoke-Fixture $method 25 '' $true
    $longer=$method.Replace('return x;', $branch+'return x;')
    Invoke-Fixture $longer 25 'CA1502' $true
    Invoke-Fixture $longer 26 '' $true
    Invoke-Fixture 'private void Lost() {} public int Run() { return 1; return 2; }' 25 'IDE0051' $false
    Invoke-Fixture 'public int Run() { return 1; return 2; }' 25 'CS0162' $false
    $config=Join-Path $trial '.editorconfig'
    $testInputs=@((Join-Path $trial 'Unaffected.cs'),(Join-Path $trial 'Fixture.cs'))
    $baseRules=[IO.File]::ReadAllText($config)
    Assert-SourceRules @($config) $testInputs
    foreach ($id in 'CA1502','IDE0051') {
        [IO.File]::WriteAllText($config,$baseRules+"`n[Fixture.cs]`ndotnet_diagnostic.$id.severity = none`n")
        Expect-Failure "effective $id severity in .*Fixture.cs" { Assert-SourceRules @($config) $testInputs }
    }
    [IO.File]::WriteAllText($config,$baseRules)
    $members="function Below { $sample }`nfunction Above { $sample if (1) {} }"
    Set-Content "$trial/threshold.ps1" $members
    foreach ($limit in 25,26) {
        $test=Get-SourceSignals $trial @('Fixture.cs','threshold.ps1') @{PowerShellComplexity=$limit;CloneTokens=50}
        if ($limit -eq 25) {
            Assert-Control ($test.scripts.Count -eq 1 -and $test.scripts[0].path -ceq 'threshold.ps1' -and
                $test.scripts[0].member -ceq 'Above' -and $test.scripts[0].line -eq 2 -and
                $test.scripts[0].score -eq 26) 'PowerShell advisory location'
        } else { Assert-Control ($test.scripts.Count -eq 0) 'PowerShell threshold change' }
    }
    $short='function Lost { return 1; Write-Host unreachable };'
    Set-Content "$trial/a.ps1" ($short+"`n"+'$first=5; $first++')
    Set-Content "$trial/b.ps1" '$other=5; $other++'
    $signals=Get-SourceSignals $trial @('Fixture.cs','a.ps1','b.ps1') @{PowerShellComplexity=25;CloneTokens=5}
    Assert-Control ($signals.unreferenced.member -eq 'Lost' -and $signals.unreachable.Count -eq 1 -and
        $signals.copies.Count -eq 1) 'script reference, termination and clone evidence'
    $pair=$signals.copies[0]
    Assert-Control ($pair.first -ceq 'a.ps1' -and $pair.line -eq 2 -and $pair.second -ceq 'b.ps1' -and
        $pair.otherLine -eq 1) 'both clone locations'
    Set-Content "$trial/a.ps1" 'if ('
    Expect-Failure 'Parse failed' { Get-SourceSignals $trial @('Fixture.cs','a.ps1') $settings }
} finally { & "$root/Remove-PilotTarget.ps1" -Project $trial }
Write-Host 'Quality controls passed for thresholds, dead code, duplication, configuration, graph and inventory.'
