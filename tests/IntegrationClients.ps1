#requires -Version 7.4
# Optional Windows client trial. Use a separate pwsh process after a Release build.
# Only temporary Git projects are targets. No prompts, project code or live accounts.
param([string]$Manifest,[string]$ExpectedId)
$ErrorActionPreference='Stop'
. "$PSScriptRoot/../src/TrialGit.ps1"
Assert-IsolatedTrialGit
$root=(Resolve-Path "$PSScriptRoot/..").Path
$dir=[IO.Directory]::CreateTempSubdirectory("Praxis client trial ").FullName
$codexHome=[IO.Directory]::CreateDirectory("$dir/isolated-home").FullName
$project=[IO.Directory]::CreateDirectory("$dir/consumer").FullName
foreach ($item in 'YamlDotNet.dll','Praxis.Engine.dll') {
    [void][Reflection.Assembly]::LoadFrom((Join-Path $root "installer/Praxis.Tests/bin/Release/net10.0-windows/$item"))
}
git -c init.defaultBranch=main init --quiet --template= $project
if ($LASTEXITCODE -or ![IO.File]::Exists("$project/.git/HEAD")) {throw 'trial init failed'}
$kit = if ($Manifest) { [Praxis.Engine.Bundle]::Open($Manifest) } else { [Praxis.Engine.Bundle]::BuiltIn }
if ($Manifest -and $kit.Id -cne $ExpectedId) { throw 'Unexpected trial kit' }
$engine = [Praxis.Engine.Manager]::new($kit)
$bin=(Get-Command codex.ps1 -ErrorAction Stop).Source
function New-TrialProcess([string]$Program,[string]$HomePath) {
    $psi=[Diagnostics.ProcessStartInfo]::new($Program)
    $psi.WorkingDirectory=$project
    $psi.RedirectStandardInput=$psi.RedirectStandardOutput=$psi.RedirectStandardError=$true
    $psi.UseShellExecute=$false
    $psi.CreateNoWindow=$true
    $psi.Environment.Clear()
    foreach ($name in 'PATH','SystemRoot','COMSPEC','SystemDrive','windir','ProgramFiles','PATHEXT') {
        $psi.Environment[$name]=[Environment]::GetEnvironmentVariable($name)
    }
    foreach ($name in 'HOME','USERPROFILE','LOCALAPPDATA','APPDATA','TEMP','TMP') { $psi.Environment[$name]=$HomePath }
    $psi
}
function Read-TrialSkills([string]$phase,[string]$inventoryRoot=$project) {
    $psi=New-TrialProcess 'pwsh' $codexHome
    $psi.Environment['CODEX_HOME']=$codexHome
    foreach($part in '-NoProfile','-NonInteractive','-File',$bin,'app-server'){$psi.ArgumentList.Add($part)}
    $process=[Diagnostics.Process]::Start($psi)
    $stderr=$process.StandardError.ReadToEndAsync()
    function Receive-Local([int]$id) {
        for ($count=0;$count -lt 100;$count++){
            $pending=$process.StandardOutput.ReadLineAsync()
            if(!$pending.Wait(10000)){throw 'client read timeout'}
            if(!$pending.Result){throw "client closed before response $id"}
            $data=$pending.Result | ConvertFrom-Json
            if ($data.id -eq $id) {
                if ($data.error){throw $data.error.message}
                return $data.result
            }
        }
        throw 'missing response'
    }
    try {
        $process.StandardInput.WriteLine('{"id":1,"method":"initialize","params":{"clientInfo":{"name":"praxis-trial","title":"Praxis disposable skill check","version":"0.1.0"}}}')
        $null=Receive-Local 1
        $process.StandardInput.WriteLine('{"method":"initialized"}')
        $process.StandardInput.WriteLine((@{id=2;method='skills/list';params=@{cwds=@($project);forceReload=$true}}|ConvertTo-Json -Compress -Depth 6))
        $result=Receive-Local 2
        if (!$result.data -or $result.data[0].cwd -ne $project) {throw 'unexpected client working directory'}
        $skills=@($result.data[0].skills|Where-Object {$_.path.StartsWith("$inventoryRoot\",[StringComparison]::OrdinalIgnoreCase)})
        if(@($skills | Where-Object { !$_.enabled }).Count -ne 0 -or $skills.Count -ne $codexCount -or ($codexCount -eq $expected.Count -and (Compare-Object @($expected) @($skills.name)))){throw "Codex inventory differed at $phase"}
        if ($codexCount -eq 1 -and $skills[0].name -ne 'plan-runner'){throw 'Legacy Plan Runner missing'}
        "$phase | $($skills.Count) local skills | " + (($skills|Sort-Object name|ForEach-Object {$_.name+'='+[IO.Path]::GetRelativePath($project,$_.path)}) -join ', ')
    } finally {
        $process.StandardInput.Close()
        if(!$process.WaitForExit(5000)){throw "trial did not exit after closing stdin PID $($process.Id)"}
        $process.Dispose()
    }
}
$claudeBin=(Get-Command claude.exe -ErrorAction Stop).Source
$homeFolder=[IO.Directory]::CreateDirectory("$dir/isolated-claude").FullName
function Read-ClaudeMarkers([string]$phase) {
    $psi=New-TrialProcess $claudeBin $homeFolder
    $psi.Environment['CLAUDE_CONFIG_DIR']=[IO.Directory]::CreateDirectory("$homeFolder/.claude").FullName
    $psi.Environment['CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC']='1'
    $psi.Environment['DISABLE_AUTOUPDATER']='1'
    $psi.Environment['ANTHROPIC_BASE_URL']='http://127.0.0.1:1'
    foreach ($arg in '--print','--verbose','--input-format','stream-json','--output-format','stream-json','--no-session-persistence','--strict-mcp-config','--setting-sources','project','--tools','','--permission-mode','dontAsk'){$psi.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($psi)
    $stderr=$process.StandardError.ReadToEndAsync()
    $stdout=$process.StandardOutput.ReadToEndAsync()
    try {
        $process.StandardInput.WriteLine('{"type":"control_request","request_id":"praxis-local-inventory","request":{"subtype":"initialize","hooks":{}}}')
        $process.StandardInput.Close()
        if (!$process.WaitForExit(20000)){throw "trial timeout PID $($process.Id)"}
        $events=@($stdout.Result -split "\r?\n"|Where-Object {$_}|ForEach-Object {$_|ConvertFrom-Json -Depth 50})
        $control=@($events|Where-Object {$_.type -eq 'control_response' -and $_.response.request_id -eq 'praxis-local-inventory'})
        if($control.Count -ne 1 -or $control[0].response.subtype -ne 'success'){
            "No local result, status $($process.ExitCode), event types $($events.type -join ',')";$stderr.Result.Substring(0,[Math]::Min(230,$stderr.Result.Length));throw 'Claude initialization failed'
        }
        $commands=@($control[0].response.response.commands|Where-Object {$_.name -in $expected})
        if($commands.Count -ne $claudeCount -or ($claudeCount -eq $expected.Count -and (Compare-Object @($expected) @($commands.name)))){throw "Claude inventory differed at $phase"}
        "$phase | $($commands.Count) matching commands | "+(($commands | ForEach-Object {$_.name}|Sort-Object)-join ', ')
    } finally { $process.Dispose() }
}


$legacy=[IO.Directory]::CreateDirectory("$project/.codex/skills/old-plan").FullName
[IO.File]::WriteAllLines("$legacy/SKILL.md",@('---','name: plan-runner','description: Trial local workflow','---','Old local workflow'))
[IO.File]::WriteAllText("$project/AGENTS.md","Preserve project controls.")
[IO.File]::WriteAllText("$project/CLAUDE.md","Apply local standards.")
$null=[IO.Directory]::CreateDirectory("$project/tools/project")
[IO.File]::WriteAllText("$project/tools/project/Verify.ps1","# preserve local checks")
$null=[IO.Directory]::CreateDirectory("$project/.agents/skills/plan-runner/references")
[IO.File]::WriteAllText("$project/.agents/skills/plan-runner/references/project-guidance.md","Keep local checks.")
[IO.File]::WriteAllText("$project/.agents/framework.json",'{"schemaVersion":1,"modules":["wpf"],"verificationAdapter":"tools/project/Verify.ps1","interactiveTests":"explicit","independentReview":"requiredForImplementation"}')
function Get-TrialInventory {
 (Get-ChildItem -LiteralPath $project -Recurse -File -Force|Where-Object {$_.FullName -notlike "$project\.git\*"} | Sort-Object FullName | ForEach-Object {[IO.Path]::GetRelativePath($project,$_.FullName)+'='+(Get-FileHash -LiteralPath $_.FullName).Hash}) -join [Environment]::NewLine
}
function Test-TrialInventory([string]$stage,[string]$client,[int]$codexCount,[int]$claudeCount,[string]$snapshot){
 $status=$engine.Inspect($project)
 if($status.Issue -or $status.Recovery -or $status.Conflict -or [string]$status.Integration -cne $client -or (Get-TrialInventory) -cne $snapshot){throw "Different state in $stage $($status.Issue)"}
 Read-TrialSkills "Codex $stage"
 Read-ClaudeMarkers "Claude $stage"
 "PASS $stage | exact file hashes and active pin"
}
function Test-InterruptedMove([string]$destination,[string]$beforeState) {
 $assembly=[IO.Path]::GetDirectoryName([Praxis.Engine.Manager].Assembly.Location)
 & pwsh -NoProfile -File "$dir/interrupt.ps1" $project $destination $assembly $Manifest $ExpectedId
 if($LASTEXITCODE -ne 73 -or !$engine.Inspect($project).Recovery){throw 'Expected process interruption'}
 $newManager=[Praxis.Engine.Manager]::new([Praxis.Engine.Bundle]::BuiltIn)
 $preview=$newManager.Undo($project,$true)
 if(!$preview.CanApply -or !$preview.SwitchesIntegration -or $preview.SourceIntegration -cne $destination){throw 'No matching recovery preview'}
 # Introduce a conflicting workflow after confirmation in this temporary checkout only.
 $other = if ($destination -eq 'claude-code') { "$project/.codex/skills/competing/SKILL.md" } else { "$project/.claude/commands/plan-runner.md" }
 [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($other))
 $content=[Text.Encoding]::UTF8.GetBytes("---`nname: plan-runner`ndescription: Another trial workflow`n---`nOther workflow")
 [IO.File]::WriteAllBytes($other,$content)
 $refused=$false
 try { $newManager.Apply($preview) } catch [IO.InvalidDataException] { $refused=$true }
 if(!$refused -or !$newManager.Inspect($project).Recovery -or !$newManager.Undo($project,$true).Blocked -or
    [Convert]::ToBase64String([IO.File]::ReadAllBytes($other)) -cne [Convert]::ToBase64String($content)){throw 'Competing workflow was not protected'}
 [IO.File]::Delete($other)
 $newManager.Apply($newManager.Undo($project,$true))
 if((Get-TrialInventory) -cne $beforeState){throw 'Recovery differed'}
 "PASS abrupt exit while moving to $destination and fresh recovery"
}
[IO.File]::WriteAllText("$dir/interrupt.ps1",@'
param([string]$Trial,[string]$Client,[string]$AssemblyDirectory,[string]$Manifest,[string]$ExpectedId)
$ErrorActionPreference='Stop'
if([IO.Path]::GetDirectoryName([IO.Path]::GetDirectoryName($Trial)) -ne [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath()) -or (Split-Path (Split-Path $Trial) -Leaf) -notlike 'Praxis client trial *'){throw 'Not a trial'}
foreach($item in 'YamlDotNet.dll','Praxis.Engine.dll'){[void][Reflection.Assembly]::LoadFrom((Join-Path $AssemblyDirectory $item))}
$kit = if ($Manifest) { [Praxis.Engine.Bundle]::Open($Manifest) } else { [Praxis.Engine.Bundle]::BuiltIn }
if ($Manifest -and $kit.Id -cne $ExpectedId) { throw 'Changed trial kit' }
$m=[Praxis.Engine.Manager]::new($kit)
$preview=$m.Move($Trial,$Client)
if(!$preview.CanApply){throw 'Move refused'}
$execute=$m.GetType().GetMethod('Execute',[Reflection.BindingFlags]'NonPublic,Instance')
$stop=[Action[string,int]]{param($phase,$index)
    if($phase -eq 'published' -and $preview.Changes[$index].Kind.ToString() -eq 'Retire'){
        [Environment]::Exit(73)
    }
}
$null=$execute.Invoke($m,@($preview,$stop,[Threading.CancellationToken]::None,$null))
throw 'Not interrupted'
'@)
$before=Get-TrialInventory
$engine.Apply($engine.Plan($project))
$expected=@('architecture-review','code-review','documentation-refresh','handoff-generation',
    'implementation-plan','plan-runner','refactor-planning','ui-review')
if ([version]$kit.Version.Split('-')[0] -ge [version]'1.6.1') { $expected+='domain-analysis' }
$codexState=Get-TrialInventory
Test-TrialInventory 'adoption' 'codex' $expected.Count 0 $codexState
Test-InterruptedMove 'claude-code' $codexState
Test-TrialInventory 'recovered Codex' 'codex' $expected.Count 0 $codexState
$engine.Apply($engine.Move($project,'claude-code'))
$claudeState=Get-TrialInventory
Test-TrialInventory 'forward' 'claude-code' 0 $expected.Count $claudeState
Test-InterruptedMove 'codex' $claudeState
Test-TrialInventory 'recovered Claude' 'claude-code' 0 $expected.Count $claudeState
$engine.Apply($engine.Move($project,'codex'))
Test-TrialInventory 'return' 'codex' $expected.Count 0 $codexState
$engine.Apply($engine.Undo($project))
Test-TrialInventory 'undo return' 'claude-code' 0 $expected.Count $claudeState
$engine.Apply($engine.Undo($project))
Test-TrialInventory 'undo forward' 'codex' $expected.Count 0 $codexState
$engine.Apply($engine.Move($project,'claude-code'))
$engine.Apply($engine.Uninstall($project))
Test-TrialInventory 'uninstall' '' 1 0 $before
$repo=$project
$project=[IO.Directory]::CreateDirectory("$repo/src/component").FullName
$codexCount=1
Read-TrialSkills 'Codex inherited from enclosing Git root' $repo
