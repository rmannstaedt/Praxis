#requires -Version 7.0
# Create a disposable workspace. No hooks, staging, commits or configuration changes.
$ErrorActionPreference = 'Stop'
foreach ($name in 'GIT_DIR','GIT_WORK_TREE','GIT_COMMON_DIR','GIT_INDEX_FILE','GIT_OBJECT_DIRECTORY') {
    if ([Environment]::GetEnvironmentVariable($name)) { throw "Cannot isolate git init with $name set" }
}
$homePath = Join-Path ([IO.Path]::GetTempPath()) ("Praxis " + [guid]::NewGuid().ToString('N').Substring(0,12))
$project = Join-Path $homePath 'Test project'
$null = New-Item -ItemType Directory -Path $homePath
git init --quiet --template= -- $project
if ($LASTEXITCODE) { throw "Cannot initialise $project" }
[IO.File]::WriteAllText("$homePath/pilot", 'Praxis disposable target v1')
[IO.File]::WriteAllText("$homePath/writer", '')
$project
