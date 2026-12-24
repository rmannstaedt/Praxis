#requires -Version 7.4
# Work on independent file copies only. Never change the live pin or execute a changed tool.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path $PSScriptRoot
$trial = Join-Path ([IO.Path]::GetTempPath()) ("Praxis pin " + [guid]::NewGuid().ToString('N'))
$adapter = 'tools/project/Verify-Praxis.ps1'
$lock = '.agents/framework.lock.json'
$declaration = '.agents/framework.json'
$skill = '.agents/skills/plan-runner/SKILL.md'

function Test-LocalPin([string] $Failure) {
    $result = & pwsh -NoProfile -File "$trial/$adapter" -Suite Pin 2>&1
    if ($Failure) {
        if ($LASTEXITCODE -eq 0 -or ($result -join ' ') -notmatch $Failure) {
            throw "Expected '$Failure', got $result"
        }
    } elseif ($LASTEXITCODE -ne 0) { throw "Pin verification failed. $result" }
}

& "$root/$adapter" -Suite Pin
$null = New-Item -ItemType Directory -Path $trial
try {
    $pin = Get-Content -Raw -LiteralPath "$root/$lock" | ConvertFrom-Json -AsHashtable
    foreach ($path in @($pin.files.Keys) + @($adapter,$lock,$declaration)) {
        [void][IO.Directory]::CreateDirectory((Split-Path "$trial/$path"))
        [IO.File]::Copy("$root/$path","$trial/$path")
    }
    Test-LocalPin
    $source = "$trial/framework/payload/skills/plan-runner"
    [void][IO.Directory]::CreateDirectory($source)
    Set-Content -LiteralPath "$source/SKILL.md" -Value 'Unreleased development edit'
    Test-LocalPin
    foreach ($path in $skill,'tools/engineering/Modules.ps1',$lock) {
        Add-Content -LiteralPath "$trial/$path" -Value 'Changed managed file'
        Test-LocalPin 'Development pin differs'
        [IO.File]::Copy("$root/$path","$trial/$path",$true)
    }
    $text = Get-Content -Raw -LiteralPath "$trial/$declaration"
    Set-Content -LiteralPath "$trial/$declaration" -Value $text.Replace('"wpf"','"ui"')
    Test-LocalPin 'Project declaration differs'
    Write-Host 'Development pin passed 6 checks'
}
finally {
    if ([IO.Path]::GetDirectoryName($trial) -eq [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath()) -and
        [IO.Path]::GetFileName($trial) -cmatch '^Praxis pin [a-f0-9]{32}$') {
        Remove-Item -LiteralPath $trial -Recurse -Force
    }
}
