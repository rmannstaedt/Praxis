#requires -Version 7.4
# Builds with a fixed disposable destination, a local shortcut and no Windows registration.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -AssemblyName UIAutomationClient
$root = (Resolve-Path "$PSScriptRoot/../..").Path
$lab = [IO.Directory]::CreateTempSubdirectory("Praxis setup ").FullName
Write-Output "Trial directory $lab"
$profile = "$lab/Trial profile"
$app = "$profile/Programs/Praxis Manager"
$workspace = "$lab/Workspace"
$shortcut = "$profile/Start Menu/Praxis Manager.lnk"
$engine = "$root/installer/Praxis.Tests/bin/Release/net10.0-windows"
& dotnet build "$root/Praxis.slnx" -c Release | Out-Host
if ($LASTEXITCODE) {throw 'Build failed'}
foreach ($file in 'YamlDotNet.dll','Praxis.Engine.dll') {
    [void][Reflection.Assembly]::LoadFrom((Join-Path $engine $file))
}
function Get-TrialInventory {
    if (!(Test-Path -LiteralPath $workspace)) {return 'absent'}
    (Get-ChildItem -LiteralPath $workspace -Force -Recurse | Sort-Object FullName | ForEach-Object {
        $hash = if ($_.PSIsContainer) {'folder'} else {(Get-FileHash -LiteralPath $_.FullName).Hash}
        [IO.Path]::GetRelativePath($workspace,$_.FullName) + '=' + $hash
    }) -join "`n"
}
function Assert-Projects {
    if ((Get-TrialInventory) -cne $baseline) {throw 'Project or history changed'}
}
function Invoke-TrialSetup([string]$File,[string]$Step) {
    $log = "$lab/$Step.log"
    $process = Start-Process -FilePath $File -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',"/LOG=`"$log`"") -WindowStyle Hidden -PassThru
    if (!$process.WaitForExit(60000)) {throw "Timed out checking $Step"}
    if ($process.ExitCode) {Get-Content -LiteralPath $log -Tail 18; throw "Failed $Step with $($process.ExitCode)"}
    Assert-Projects
    Write-Output "PASS $Step"
}
function Test-RefusedDestination([string]$File,[string]$Kind) {
    $trial = [IO.Directory]::CreateDirectory("$lab/Conflict $Kind").FullName
    $copy = Join-Path $trial (Split-Path $File -Leaf)
    Copy-Item -LiteralPath $File -Destination $copy
    $target = "$trial/Trial profile/Programs/Praxis Manager"
    if ($Kind -eq 'directory') {
        $null = [IO.Directory]::CreateDirectory($target)
        [IO.File]::WriteAllText("$target/unins000.dat",'unrelated install')
        $sentinel = "$target/LICENSE"
    } else {
        $sentinel = "$trial/Trial profile/Start Menu/Praxis Manager.lnk"
        $null = [IO.Directory]::CreateDirectory((Split-Path $sentinel))
    }
    [IO.File]::WriteAllText($sentinel,'unrelated user data')
    $process = Start-Process -FilePath $copy -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',"/LOG=`"$trial/refusal.log`"") -WindowStyle Hidden -PassThru
    if (!$process.WaitForExit(30000) -or !$process.ExitCode -or (Test-Path -LiteralPath "$target/Praxis.Manager.exe") -or
        [IO.File]::ReadAllText($sentinel) -cne 'unrelated user data') {throw "Failed to preserve $Kind"}
    if ($Kind -eq 'directory' -and [IO.File]::ReadAllText("$target/unins000.dat") -cne 'unrelated install') {throw 'Modified unrelated installer data'}
    Write-Output "PASS preserved unrelated $Kind"
}
function Test-TrialApp([string]$Setup) {
    foreach ($name in 'LICENSE','YamlDotNet-LICENSE.txt','Praxis.Manager.exe') {
        $from = Join-Path (Split-Path $Setup) "app/$name"
        if ((Get-FileHash -LiteralPath $from).Hash -cne (Get-FileHash -LiteralPath "$app/$name").Hash) {throw "Incorrect installation of $name"}
    }
    $link = (New-Object -ComObject WScript.Shell).CreateShortcut([IO.Path]::GetFullPath($shortcut))
    if ($link.TargetPath -ine [IO.Path]::GetFullPath("$app/Praxis.Manager.exe") -or $link.Arguments -cne '--temporary-session') {throw 'Shortcut mismatch'}
    $process = Start-Process -FilePath $link.TargetPath -ArgumentList $link.Arguments -WorkingDirectory $lab -WindowStyle Hidden -PassThru
    try {
        $ready = $false
        $search = [System.Windows.Automation.PropertyCondition]::new([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'Search')
        $count = [System.Windows.Automation.PropertyCondition]::new([System.Windows.Automation.AutomationElement]::AutomationIdProperty,'Selection')
        $scope = [System.Windows.Automation.TreeScope]::Descendants
        for ($i=0; $i -lt 150 -and !$process.HasExited; $i++) {
            $process.Refresh()
            if ($process.MainWindowTitle -eq 'Praxis Manager' -and $process.Responding) {
                $window = [System.Windows.Automation.AutomationElement]::FromHandle($process.MainWindowHandle)
                $editor = $window.FindFirst($scope,$search)
                $selection = $window.FindFirst($scope,$count)
                if ($editor -and $editor.Current.IsEnabled -and $selection -and $selection.Current.Name -eq '0 of 0 selected') {
                    $ready = $true
                    break
                }
            }
            Start-Sleep -Milliseconds 100
        }
        if (!$ready) {throw "Manager did not reach the empty workspace. Check process $($process.Id)"}
    } finally {
        if (!$process.HasExited -and (!$process.CloseMainWindow() -or !$process.WaitForExit(15000))) {
            throw "Manager trial $($process.Id) failed to shut down"
        }
    }
    if ($process.ExitCode) {throw "Manager exited with $($process.ExitCode)"}
    Assert-Projects
    Write-Output "PASS shortcut, launch, exit, installed bytes and both notices"
}
function New-TrialSetup([string]$Version) {
    $path = & "$PSScriptRoot/Build-Manager.ps1" -Version $Version -IsolatedTrial
    $expected = "Trial-PraxisManager-$Version-x64.exe"
    if ((Split-Path $path -Leaf) -cne $expected) {throw 'Expected isolated package'}
    foreach ($binary in $path, (Join-Path (Split-Path $path) 'app/Praxis.Manager.exe')) {
        $info = [Diagnostics.FileVersionInfo]::GetVersionInfo($binary)
        if ($info.FileVersionRaw -ne [version]"$Version.0") {throw "Unexpected version in $binary"}
    }
    Copy-Item -LiteralPath $path -Destination $lab
    return $path
}
function Remove-TrialApplication([string]$Step,[string]$KeepShortcutHash = '') {
    Invoke-TrialSetup "$app/unins000.exe" $Step
    if (!(Select-String -Quiet -SimpleMatch -LiteralPath "$lab/$Step.log" -Pattern 'Trial verified both late shortcut readers were denied.')) {
        throw 'Missing late access check'
    }
    if (!$KeepShortcutHash -and !(Select-String -Quiet -SimpleMatch -LiteralPath "$lab/$Step.log" -Pattern 'Trial verified the owned shortcut was gone at release.')) {
        throw 'Missing atomic shortcut removal check'
    }
    for ($i=0;$i -lt 60 -and (Test-Path -LiteralPath $app);$i++) { Start-Sleep -Milliseconds 100 }
    if (Test-Path -LiteralPath $app) {throw 'Application directory remains'}
    if ($KeepShortcutHash) {
        if ((Get-FileHash -LiteralPath $shortcut).Hash -cne $KeepShortcutHash) {throw 'Replacement shortcut changed'}
        Write-Output 'PASS preserved replacement shortcut during uninstall'
    } elseif (Test-Path -LiteralPath $shortcut) {throw 'Manager shortcut remains'}
}

$first = New-TrialSetup '1.5.0'
$second = New-TrialSetup '1.5.1'
$baseline = Get-TrialInventory
Test-RefusedDestination $first 'directory'
Test-RefusedDestination $first 'shortcut'
Invoke-TrialSetup (Join-Path $lab (Split-Path $first -Leaf)) 'install-empty'
Test-TrialApp $first

# Create a second, disposable release from the compiled release resources.
$assembly = [Praxis.Engine.Bundle].Assembly
$manifest = Get-Content -Raw -LiteralPath "$root/installer/Praxis.Engine/Default.manifest.json" | ConvertFrom-Json
$originalVersion = $manifest.frameworkVersion
$manifest.frameworkVersion = '1.5.1'
foreach ($entry in $manifest.files) {
    $resource = $assembly.GetManifestResourceNames() | Where-Object { $_.Replace('\','/') -ceq $entry.source }
    $reader = [IO.StreamReader]::new($assembly.GetManifestResourceStream($resource))
    try { $text = $reader.ReadToEnd().Replace("`r`n","`n") } finally { $reader.Dispose() }
    if ($entry.path -eq '.agents/framework/catalog.json') { $text = $text.Replace($originalVersion,$manifest.frameworkVersion) }
    $file = "$lab/kit/$($entry.source)"
    $null = [IO.Directory]::CreateDirectory((Split-Path $file))
    [IO.File]::WriteAllText($file,$text)
    $entry.sha256 = (Get-FileHash -LiteralPath $file).Hash
}
[IO.File]::WriteAllText("$lab/kit/manifest.json",($manifest | ConvertTo-Json -Depth 20))
$versions = @([Praxis.Engine.Bundle]::BuiltIn,[Praxis.Engine.Bundle]::Open("$lab/kit/manifest.json"))
foreach ($release in $versions) {
    $project = [IO.Directory]::CreateDirectory("$workspace/$($release.Version)").FullName
    [IO.File]::WriteAllText("$project/Foo.csproj",'<Project/>')
    $manager = [Praxis.Engine.Manager]::new($release)
    $manager.Apply($manager.Plan($project))
    if ($manager.Inspect($project).Version -cne $release.Version) {throw 'Wrong pin'}
}
$baseline = Get-TrialInventory
if (@(Get-ChildItem -LiteralPath "$workspace/.praxis-history" -Filter 'previous.json' -Recurse).Count -ne 2) {throw 'Expected independent histories'}
$upgrade = Join-Path $lab (Split-Path $second -Leaf)
Invoke-TrialSetup $upgrade 'upgrade'
Test-TrialApp $second
[IO.File]::WriteAllText("$app/YamlDotNet-LICENSE.txt",'Simulated damage in disposable install')
Invoke-TrialSetup $upgrade 'repair'
Test-TrialApp $second
$originalLink = (Get-FileHash -LiteralPath $shortcut).Hash
foreach ($busyFile in $shortcut,"$app/Praxis.Manager.exe","$app/Manager.install","$app/LICENSE","$app/YamlDotNet-LICENSE.txt") {
    foreach ($share in [IO.FileShare]::Read,[IO.FileShare]::Delete) {
        $hold = [IO.File]::Open($busyFile,[IO.FileMode]::Open,[IO.FileAccess]::Read,$share)
        try {
            $refusal = Start-Process -FilePath "$app/unins000.exe" -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-') -WindowStyle Hidden -PassThru
            if (!$refusal.WaitForExit(30000) -or !$refusal.ExitCode) {throw "Expected refusal for busy file $busyFile (sharing $share)"}
        } finally { $hold.Dispose() }
    }
}
[IO.File]::WriteAllText("$app/deny-snapshot.test",'Test a failed shortcut inspection')
try {
    $denied = Start-Process -FilePath "$app/unins000.exe" -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-') -WindowStyle Hidden -PassThru
    if (!$denied.WaitForExit(30000) -or !$denied.ExitCode) {throw 'Expected refusal on inaccessible snapshot'}
} finally { [IO.File]::Move("$app/deny-snapshot.test","$lab/deny-snapshot.test") }
Write-Output 'PASS refused removal after a failed private shortcut inspection'
if ((Get-FileHash -LiteralPath $shortcut).Hash -cne $originalLink) {throw 'Shortcut changed on refusal'}
Test-TrialApp $second
Write-Output 'PASS both read and delete denial on shortcut and each payload file, retained working application'
Remove-TrialApplication 'remove'
Invoke-TrialSetup $upgrade 'reinstall'
Test-TrialApp $second
$replacement = (New-Object -ComObject WScript.Shell).CreateShortcut([IO.Path]::GetFullPath($shortcut))
$replacement.TargetPath = [IO.Path]::GetFullPath("$lab/Different.exe")
$replacement.Save()
Remove-TrialApplication 'final-removal' (Get-FileHash -LiteralPath $shortcut).Hash
Write-Output 'PASS isolated trial. Two pins and both checkout histories stayed unchanged. Windows registration still requires a disposable user profile.'
