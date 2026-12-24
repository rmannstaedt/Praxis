#requires -Version 7.4
# Exercise each entry point before it can read a client or application source.
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/../experiments/Submission/Evidence.ps1"
$trial = [IO.Directory]::CreateTempSubdirectory("Praxis Git isolation ").FullName
$sentinel = [IO.Directory]::CreateDirectory("$trial/sentinel").FullName
$local = [IO.Directory]::CreateDirectory("$trial/local").FullName
[void][IO.Directory]::CreateDirectory("$sentinel/objects")
[IO.File]::WriteAllText("$sentinel/index",'exact index sentinel')
[IO.File]::WriteAllText("$sentinel/objects/note",'exact objects sentinel')
function Get-TrialInventory {
    (Get-ChildItem -LiteralPath $sentinel -Force -Recurse | Sort-Object FullName | ForEach-Object {
        $_.FullName
        if (!$_.PSIsContainer) { (Get-FileHash -LiteralPath $_.FullName).Hash }
    }) -join '|'
}
$before = Get-TrialInventory
$cases = @{
    GIT_DIR = $sentinel
    GIT_WORK_TREE = $sentinel
    GIT_COMMON_DIR = $sentinel
    GIT_INDEX_FILE = "$sentinel/index"
    GIT_OBJECT_DIRECTORY = "$sentinel/objects"
}
foreach ($name in $cases.Keys) {
    $previous = [Environment]::GetEnvironmentVariable($name)
    try {
        [Environment]::SetEnvironmentVariable($name,$cases[$name])
        foreach ($action in @(
            { & "$PSScriptRoot/IntegrationClients.ps1" }
            { New-ExampleRepository $local }
            { & "$PSScriptRoot/../experiments/AegisSync/New-Lab.ps1" -Source $sentinel -Lab "$trial/lab" }
        )) {
            try { & $action; throw "Expected isolation refusal for $name" }
            catch { if ($_.Exception.Message -cne "Cannot isolate trial Git with $name set") { throw } }
        }
        if ($before -cne (Get-TrialInventory) -or (Get-ChildItem -LiteralPath $local -Force)) { throw "Git paths changed with $name" }
    }
    finally {
        if ($null -eq $previous) { Remove-Item -LiteralPath "Env:$name" }
        else { [Environment]::SetEnvironmentVariable($name,$previous) }
    }
}
New-ExampleRepository $local | Out-Null
if (![IO.File]::Exists("$local/repository.git/index") -or $before -cne (Get-TrialInventory)) { throw 'Private Git inventory differs' }
