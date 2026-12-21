#requires -Version 7.4
# Run only in the isolated historical lab. Verification and review get different exports.
param([Parameter(Mandatory)][string]$Lab, [Parameter(Mandatory)][ValidatePattern('^[a-z0-9-]+$')][string]$Run)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. "$PSScriptRoot/Lab.ps1"
$runDir = (New-Item -ItemType Directory -Path "$Lab/$Run").FullName
$start = [DateTimeOffset]::UtcNow
$build = New-LabExport "$runDir/build"
$build | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath "$runDir/input.json"
Write-Host "Verifying $($build.Scope)"
Push-Location -LiteralPath "$runDir/build/work"
try {
    $env:AEGISSYNC_RUN_UI_TESTS = '0'
    $env:AEGISSYNC_RUN_PERF_TESTS = '1'
    $analysis = (New-Item -ItemType Directory -Path "$runDir/analyzers").FullName
    dotnet build AegisSync.slnx -c Release -nodeReuse:false -p:RunAnalyzers=true "-p:AegisAnalysisDirectory=$analysis" -v:q
    if ($LASTEXITCODE) { throw 'Release build failed' }
    Assert-AnalysisReceipts (Get-Location).Path $analysis
    $expected = @(Get-UnfilteredCases)
    $expected | Set-Content -LiteralPath "$runDir/discovered.txt"
    @{ Full = $true; Required = $expected.Count; Filter = '' } | ConvertTo-Json | Set-Content -LiteralPath "$runDir/selection.json"
    dotnet test AegisSync.slnx -c Release --no-build --no-restore -nodeReuse:false -m:1 `
        -p:VSTestTestCaseFilter= -p:VSTestSetting= -p:RunSettingsFilePath= -p:VSTestCLIRunSettings= `
        --logger trx --results-directory "$runDir/tests"
    if ($LASTEXITCODE) { throw 'Full noninteractive tests failed' }
    $suites = @{}
    $observed = [Collections.Generic.List[string]]::new()
    $skips = @()
    foreach ($report in Get-ChildItem -LiteralPath "$runDir/tests" -File -Filter '*.trx') {
        [xml] $test = Get-Content -Raw -LiteralPath $report.FullName
        $name = [IO.Path]::GetFileNameWithoutExtension(@($test.TestRun.TestDefinitions.UnitTest)[0].storage)
        Assert-TestOutcomes $name $test
        foreach ($case in Get-ReportedCases $name $test) { $observed.Add($case) }
        if ($suites.ContainsKey($name)) { throw "Duplicate suite $name" }
        $suites[$name] = [int]$test.TestRun.ResultSummary.Counters.passed
        $skips += @($test.TestRun.Results.UnitTestResult | Where-Object outcome -eq 'NotExecuted' | ForEach-Object testName)
    }
    Assert-RequiredSuites $suites @(Get-ChildItem tests -Directory -Filter 'AegisSync.*.Tests' | ForEach-Object Name)
    Assert-Discovery $expected $observed.ToArray()
    $suites | ConvertTo-Json | Set-Content -LiteralPath "$runDir/suites.json"
    Copy-Item -LiteralPath 'artifacts/architecture/signals.json' -Destination $runDir
} finally { Pop-Location }

$review = New-LabExport "$runDir/review"
Assert-LabIdentity $build $review
$summary = [ordered]@{
    proposalId = $build.Scope
    fingerprint = $build.Fingerprint
    testScope = 'Full'
    passed = ($suites.Values | Measure-Object -Sum).Sum
    skipped = $skips
    seconds = [math]::Round(([DateTimeOffset]::UtcNow - $start).TotalSeconds,1)
    hookTests = 'Excluded by isolation agreement'
    files = Get-EvidenceHashes $runDir
}
$summary | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath "$runDir/verified.json"
Write-Host "Verified $($summary.passed) passes, $($skips.Count) desktop opt-ins excluded in $($summary.seconds)s"
