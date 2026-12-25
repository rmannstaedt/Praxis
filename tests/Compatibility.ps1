#requires -Version 7.4
# Runs against shared source or the same paths in the self-contained candidate.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path $PSScriptRoot
$framework = "$root/framework/payload/framework"
. "$root/src/Bundle.ps1"
. "$root/src/ReviewContract.ps1"
$checks = [Collections.Generic.List[string]]::new()
function Check-Contract($Name,[scriptblock] $Body) {
    try { $null = & $Body }
    catch { Write-Host "FAIL $Name"; throw }
    $checks.Add($Name)
}
function Confirm-Value($Actual, $Expected) {
    if (![object]::Equals($Actual,$Expected)) { throw "Expected [$Expected], observed [$Actual]" }
}
function Deny-Change($Name, $Pattern, [scriptblock] $Action) {
    Check-Contract $Name {
        try { $null = & $Action }
        catch { if ($_.Exception.Message -match $Pattern) { return }; throw }
        throw "Expected refusal for $Name"
    }
}

$profile = '{"schemaVersion":1,"modules":[],"verificationAdapter":"tools/project/Verify.ps1","interactiveTests":"explicit","independentReview":"requiredForImplementation"}'
function Read-Selection([string] $Modules) {
    Read-PraxisProject $framework $profile.Replace('[]',"[$Modules]")
}
function Assert-PortableGuidance([string] $Body) {
    # A conditional pointer to an optional guide is safe in a core-only project.
    if ($Body.Replace('`wpf.md`','') -match 'WPF|\.NET|C#') { throw 'Platform leak' }
}
function Assert-SelfContainedGuidance([string] $Body) {
    # Plain text instructions and code spans can direct an agent outside the kit too.
    if ($Body.Replace('\','/') -match 'standards[ -]pack|\.agents/(?:README\.md|standards/)') {
        throw 'External guidance reference'
    }
}
$project = Read-Selection ''
$catalog = Read-PraxisJson ([IO.File]::ReadAllText("$framework/catalog.json"))
$layout = Get-PraxisLayout $catalog
Check-Contract 'version set' {
    Confirm-Value $project.frameworkVersion '1.6.1'
    Confirm-Value ($catalog.contracts.Values -join ',') '1,1,1,2,1'
    $api = Read-PraxisJson ([IO.File]::ReadAllText("$root/framework/installer.json"))
    Confirm-Value $api.defaultMode 'Preview'
    Confirm-Value ($api.commands -join ',') 'Init,Adopt,Update,Check,Rollback'
    Confirm-Value ($api.readOnly -join ',') 'Check'
    Confirm-Value ($api.applyRequires -join ',') 'project,frameworkVersion,manifestId,previewId'
    Confirm-Value $api.lockPath '.agents/framework.lock.json'
    Confirm-Value $api.projectPath '.agents/framework.json'
}
Check-Contract 'quality review survives core-only adoption without an analyser' {
    $checksPath="$root/framework/payload/skills/code-review/references/code-review-checks.md"
    $body=[IO.File]::ReadAllText($checksPath)
    foreach ($area in 'Cyclomatic complexity','Dead code','Duplicated implementation','Duplicated knowledge','Intentional repetition') {
        Confirm-Value $body.Contains("| $area |") $true
    }
    $review=[IO.File]::ReadAllText("$root/framework/payload/skills/code-review/SKILL.md")
    Confirm-Value $review.Contains('If a checker is missing, report that gap') $true
    Confirm-Value ([IO.File]::ReadAllText("$framework/standards.md").Contains('advisory signal')) $true
}
Check-Contract 'core only and optional modules' {
    Confirm-Value ($project.modules -join ',') 'core'
    Confirm-Value ((Read-Selection '"wpf","sqlite"').modules -join ',') 'core,database,dotnet,sqlite,ui,wpf'
    Confirm-Value ((Read-Selection '"sqlserver"').modules -join ',') 'core,database,sqlserver'
    Confirm-Value ((Read-Selection '"ui"').modules -join ',') 'core,ui'
    Confirm-Value ((Read-Selection '"services","durable-files"').modules -join ',') 'core,durable-files,services'
}
Deny-Change 'a module pointer cannot disguise a platform instruction' 'Platform leak' {
    Assert-PortableGuidance 'Read `wpf.md`. Require WPF for every project.'
}
Deny-Change 'external standards paths in prose are refused' 'External guidance reference' {
    Assert-SelfContainedGuidance 'Read `.agents\standards\example.md` before reviewing.'
}
Check-Contract 'C# review uses the installed comments checklist' {
    $moduleBody = [IO.File]::ReadAllText("$framework/modules/dotnet.md")
    $reference = 'references/code-review-checks.md'
    Confirm-Value $moduleBody.Contains($reference) $true
    $checklist = [IO.File]::ReadAllText("$root/framework/payload/skills/code-review/$reference")
    Confirm-Value $checklist.Contains('## Comments and XML Documentation') $true
}
Check-Contract 'skills identify optional guides by their installed names' {
    $guides = @($layout.Values | Where-Object { $_.path -clike '*/modules/*.md' })
    Confirm-Value $guides.Count ($catalog.modules.Count - 1)
    foreach ($entry in $layout.Values) {
        if ($entry.path -cnotlike '*/SKILL.md' -and $entry.path -cnotlike '*/start.md') { continue }
        $body = [IO.File]::ReadAllText("$root/$($entry.source)")
        $section = [regex]::Match($body,'(?ms)^## Supporting modules\r?\n(.+?)(?=^## |\z)').Groups[1].Value
        foreach ($guide in $guides) {
            $name = [IO.Path]::GetFileName($guide.path)
            if (!$section.Contains(('`{0}`' -f $name))) { throw "$($entry.path) lacks a route for $name" }
        }
    }
}
Check-Contract 'domain workflow is available from every entry and leaves knowledge project-owned' {
    Confirm-Value ('domain-analysis' -cin $catalog.modules.core.skills) $true
    foreach ($entry in $layout.Values) {
        if ($entry.path -clike '*/SKILL.md' -or $entry.path -clike '*/start.md') {
            $body = [IO.File]::ReadAllText("$root/$($entry.source)")
            if ($entry.path -cnotlike '*/domain-analysis/SKILL.md' -and !$body.Contains('`domain-analysis`')) {
                throw "Missing domain workflow route in $($entry.path)"
            }
        }
        if ($entry.path -like 'docs/*' -or $entry.path -eq '.agents/project-profile.md') { throw 'Claimed project documentation' }
    }
}
foreach ($module in $catalog.modules.Keys) {
    Check-Contract "portable links and selection $module" {
        $modules = @(Resolve-PraxisModules $catalog @($module))
        $selected = @($layout.Values | Where-Object { $_.module -cin $modules })
        $skills = @($selected | Where-Object { $_.path -clike '*/SKILL.md' })
        Confirm-Value $skills.Count (8 + [int]('ui' -cin $modules))
        foreach ($file in $selected) {
            if ($file.source -cnotlike '*.md') { continue }
            $path = "$root/$($file.source)"
            $body = [IO.File]::ReadAllText($path)
            if ($body -match 'AegisSync|Cadenza|Business Ledger|\.ai/|[A-Za-z]:\\') { throw 'Local rule leaked' }
            Assert-SelfContainedGuidance $body
            if ('dotnet' -cnotin $modules) { Assert-PortableGuidance $body }
            foreach ($match in [regex]::Matches($body,'\]\(([^)]+)\)')) {
                $destination = [IO.Path]::GetFullPath($match.Groups[1].Value,[IO.Path]::GetDirectoryName($path))
                $relative = [IO.Path]::GetRelativePath($root,$destination).Replace('\','/')
                if ($relative -cnotin $selected.source) { throw "Unavailable reference in $path to $relative" }
            }
        }
    }
}
foreach ($bad in @(
    @('"schemaVersion":1','"schemaVersion":2'),
    @('"modules":[]','"modules":[],"scope":"Full"'),
    @('"modules":[]','"modules":[],"Modules":["ui"]'),
    @('"modules":[]','"modules":["wpf","wpf"]'),
    @('"modules":[]','"modules":["new-stack"]'),
    @('"modules":[]','"modules":["WPF"]'),
    @('"explicit"','"automatic"'),
    @('"requiredForImplementation"','"optional"'),
    @('tools/project/Verify.ps1','../tools/project/Verify.ps1')
)) {
    Deny-Change "invalid project $($bad[1])" 'Incompatible JSON|Duplicate JSON|Unknown module' {
        Read-PraxisProject $framework $profile.Replace($bad[0],$bad[1])
    }
}
Check-Contract 'scopes are independent' {
    $bounded = Get-PraxisAssignment $project Correction @{previousFullRejected=$true;allTestsNeeded=$true}
    Confirm-Value $bounded.reviewScope 'Focused'
    Confirm-Value $bounded.testScope 'Full'
    $audit = Get-PraxisAssignment $project Diagnostic @{generalRequest=$true}
    Confirm-Value $audit.reviewScope 'Full'
    Confirm-Value $audit.testScope 'Focused'
    Confirm-Value (Get-PraxisAssignment $project Final).reviewScope 'Focused'
}
Deny-Change 'unjustified stage' 'binding rule' { Get-PraxisAssignment $project Implementation @{stageRequiresFull=$true} }
Deny-Change 'unjustified impact' 'unbounded impact' { Get-PraxisAssignment $project Correction @{unboundedImpact=$true} }
Check-Contract 'record escalation before review' {
    $impact = 'A shared result changed and the set of consumers cannot be enumerated'
    $route = Get-PraxisAssignment $project Correction @{unboundedImpact=$true} -ImpactReason $impact
    Confirm-Value $route.reviewScope 'Full'
    Confirm-Value $route.reason.Contains($impact) $true
    $stage = Get-PraxisAssignment $project Implementation @{stageRequiresFull=$true} -StageRule 'Plan 1 section 4'
    Confirm-Value $stage.reason.Contains('Plan 1 section 4') $true
}
$strict = Read-PraxisProject $framework $profile.Replace('}',',"finalRequiresFull":true}')
Check-Contract 'retain exact-final requirement and honour caller limit' {
    $final = Get-PraxisAssignment $strict Final @{finalRequiresFull=$false}
    Confirm-Value $final.reviewScope 'Full'
    $limited = Get-PraxisAssignment $strict Final @{request='Focused'}
    Confirm-Value $limited.reviewScope 'Focused'
    Confirm-Value $limited.fullRequirementOutstanding $true
    Confirm-Value (Get-PraxisAssignment $strict Correction).reviewScope 'Focused'
}
$old = ('a' * 40) + '-' + ('b' * 40)
$current = ('a' * 40) + '-' + ('c' * 40)
Check-Contract 'legacy identity only' {
    $mapped = ConvertFrom-PraxisLegacyIdentity @{scope=$old;verdict='pass'}
    Confirm-Value $mapped.proposalId $old
    Confirm-Value $mapped.Count 1
}
Deny-Change 'legacy breadth as identity' 'legacy identity' { ConvertFrom-PraxisLegacyIdentity @{scope='Full'} }
Deny-Change 'mixed identity' 'legacy identity' { ConvertFrom-PraxisLegacyIdentity @{scope=$old;proposalId=$current} }
Deny-Change 'mixed scope' 'legacy identity' { ConvertFrom-PraxisLegacyIdentity @{scope=$old;reviewScope='Focused'} }

# Synthetic evidence checks the contract only. No reviewer or receipt.
function New-Exchange {
    $assignment = Get-PraxisAssignment $strict Correction @{allTestsNeeded=$true}
    $request = [ordered]@{
        schemaVersion=2;frameworkVersion=$strict.frameworkVersion;policyVersion=1
        planId='plan';policyId='policy';runId='second';proposalId=$current;evidenceId='run-tests'
    }
    foreach ($name in 'reviewScope','reason','purpose','testScope','testReason','fullRequirementOutstanding') {
        $request[$name] = $assignment.$name
    }
    $verification = @{
        proposalId=$current;policyId='policy';evidenceId='run-tests';testScope='Full'
        suites=@(@{id='client';status='passed';evidence='client.log'},@{id='desk';status='passed';evidence='desk.log'})
    }
    $history = @{open=@('R1');rejected=@($old);coverage=@()}
    $result = @{
        context=(@{} + $request);verdict='pass';limitations='No desktop'
        coverage=@(@{guarantee='response';coverage='Refusal reports zero writes'},
                   @{guarantee='caller';coverage='Client retries a definite refusal'})
        blockers=@();dispositions=@(@{id='R1';status='resolved';evidence='client retries after refusal'})
        assessments=@()
    }
    foreach ($guarantee in 'response','caller','receipt') {
        $history.coverage += @{
            runId='first';planId='plan';proposalId=$old;frameworkVersion=$strict.frameworkVersion;policyId='policy'
            evidenceId='old-tests';reviewScope='Full';testScope='Focused'
            guarantee=$guarantee;coverage="inspected $guarantee";limitations='single process'
            impact=if ($guarantee -eq 'receipt') { 'unchanged' } else { 'affected' }
        }
        $result.assessments += @{
            runId='first';guarantee=$guarantee
            action=if ($guarantee -eq 'receipt') { 'retained' } else { 'rechecked' }
            evidence=if ($guarantee -eq 'receipt') { 'Same lookup inputs and precedence' } else { "client.log verifies $guarantee" }
        }
    }
    @{Framework=$framework;Project=$strict;Assignment=$assignment;Request=$request;Verification=$verification
      RequiredSuites=@('desk','client');History=$history;Result=$result}
}

Check-Contract 'round trip from a JSON response' {
    $trial = New-Exchange
    $trial.Result = Read-PraxisJson (ConvertTo-Json $trial.Result -Depth 20)
    Confirm-Value (Test-PraxisExchange @trial).verdict 'pass'
}
Check-Contract 'retain unaffected guarantee only' {
    $trial = New-Exchange
    $observation = Test-PraxisExchange @trial
    Confirm-Value $observation.verdict 'pass'
    Confirm-Value $observation.fullPending $true
}
function New-FinalExchange {
    $trial = New-Exchange
    $trial.Assignment = Get-PraxisAssignment $strict Final @{allTestsNeeded=$true}
    foreach ($field in 'purpose','reviewScope','reason') {
        $trial.Request[$field] = $trial.Result.context[$field] = $trial.Assignment.$field
    }
    $trial
}
Deny-Change 'Full must revisit all prior areas' 'Recheck first/receipt' {
    $trial = New-FinalExchange
    Test-PraxisExchange @trial
}
Check-Contract 'exact final Full after a correction' {
    $trial = New-FinalExchange
    $trial.Result.assessments[2].action = 'rechecked'
    $trial.Result.assessments[2].evidence = 'receipt.log verifies precedence'
    $trial.Result.coverage += @{guarantee='receipt';coverage='Confirmed receipt wins'}
    Confirm-Value (Test-PraxisExchange @trial).fullPending $false
}
Check-Contract 'explicit bound leaves Final pending' {
    $trial = New-Exchange
    $trial.Assignment = Get-PraxisAssignment $strict Final @{request='Focused';allTestsNeeded=$true}
    foreach ($field in 'purpose','reason','fullRequirementOutstanding') {
        $trial.Request[$field] = $trial.Result.context[$field] = $trial.Assignment.$field
    }
    Confirm-Value (Test-PraxisExchange @trial).fullPending $true
}
Check-Contract 'initial Focused with no prior findings' {
    $trial = New-Exchange
    $trial.History = @{open=@();rejected=@();coverage=@()}
    $trial.Result.assessments = @()
    $trial.Result.dispositions = @()
    $trial.Assignment = Get-PraxisAssignment $project Implementation @{allTestsNeeded=$true}
    $trial.Project = $project
    $trial.Request.purpose = $trial.Result.context.purpose = 'Implementation'
    Confirm-Value (Test-PraxisExchange @trial).fullPending $false
}
foreach ($field in (New-Exchange).Request.Keys) {
    Deny-Change "missing $field" 'Incompatible review' {
        $trial = New-Exchange
        $trial.Result.context.Remove($field)
        Test-PraxisExchange @trial
    }
}
foreach ($case in @(
    @('wrong parent','Mismatched proposalId',{ $trial.Result.context.proposalId=$old }),
    @('old field','Incompatible review',{ $trial.Result.context.scope=$current }),
    @('wrong policy','Mismatched policyId',{ $trial.Result.context.policyId='previous' }),
    @('wrong evidence','Mismatched evidenceId',{ $trial.Verification.evidenceId='old-tests' }),
    @('wrong review scope','Mismatched reviewScope',{ $trial.Result.context.reviewScope='Full' }),
    @('wrong purpose','Mismatched assignment purpose',{ $trial.Result.context.purpose=$trial.Request.purpose='Final' }),
    @('wrong test scope','Mismatched testScope',{ $trial.Verification.testScope='Focused' }),
    @('rejected tree','Unchanged rejected',{ $trial.History.rejected=@($current) }),
    @('mandatory skip','failed suite',{ $trial.Verification.suites[0].status='skipped' }),
    @('omitted suite','Incomplete suite',{ $trial.RequiredSuites+='ui' }),
    @('missing disposition','Missing prior',{ $trial.Result.dispositions=@() }),
    @('partial','open findings',{ $trial.Result.dispositions[0].status='partially resolved' }),
    @('open','open findings',{ $trial.Result.dispositions[0].status='unresolved' }),
    @('superseded','replacement blocker',{ $trial.Result.dispositions[0].status='superseded' }),
    @('unjustified disposition','Incompatible review',{ $trial.Result.dispositions[0].evidence=' ' }),
    @('retained affected reader','Recheck',{ $trial.Result.assessments[1].action='retained' }),
    @('unknown impact','Recheck',{ $trial.History.coverage[2].impact='unknown' }),
    @('conflicting origins','Mismatched proposalId',{ $trial.History.coverage[2].proposalId=$current }),
    @('different plan','another plan',{ $trial.History.coverage[2].planId='other' }),
    @('previous framework','Recheck',{ foreach ($past in $trial.History.coverage) { $past.frameworkVersion='older' } }),
    @('previous policy','Recheck',{ foreach ($past in $trial.History.coverage) { $past.policyId='older' } }),
    @('missing guarantee','Missing guarantee',{ $trial.Result.assessments=$trial.Result.assessments[0..1] }),
    @('wrong origin','Unknown or duplicate coverage',{ $trial.Result.assessments[2].runId='another' }),
    @('omitted caller','Missing current coverage',{ $trial.Result.coverage=@($trial.Result.coverage[0]) }),
    @('unaccounted rejection','Missing prior coverage',{ $trial.History.rejected+=('d'*40+'-'+'e'*40) }),
    @('lost history','Missing prior coverage',{ $trial.History.coverage=@();$trial.Result.assessments=@() })
)) {
    Deny-Change $case[0] $case[1] {
        $trial = New-Exchange
        & $case[2]
        Test-PraxisExchange @trial
    }
}
Check-Contract 'supersession transfers the obligation' {
    $trial = New-Exchange
    $trial.Result.dispositions[0] = @{id='R1';status='superseded';replacement='R2';evidence='risk moved to recovery'}
    $trial.Result.blockers = @(@{id='R2';detail='unsafe recovery'})
    $trial.Result.verdict = 'block'
    Confirm-Value (Test-PraxisExchange @trial).verdict 'block'
}
Write-Host "Compatibility passed $($checks.Count) checks"
