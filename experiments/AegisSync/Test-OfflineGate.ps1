#requires -Version 7.4
# Exercise the historical review and inventory controls in a private copy.
param([Parameter(Mandatory)][string]$Lab)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Lab.ps1"
$offline = (New-Item -ItemType Directory -Path "$Lab/offline-$([guid]::NewGuid().ToString('N'))").FullName
foreach ($file in 'Snapshot.ps1','Review.ps1','Verification.ps1','review.schema.json') {
    Copy-Item -LiteralPath "$checkout/tools/architecture/$file" -Destination $offline
}
$path = 'tools/architecture/Test-Gate.ps1'
if ((git -C $checkout rev-parse "$baseCommit`:$path") -cne (git -C $checkout hash-object "--path=$path" -- $path)) {
    throw 'Unexpected offline test script'
}
$check = Get-Content -Raw -LiteralPath "$checkout/$path"
$check = $check.Replace('    & "$PSScriptRoot/Test-Hook.ps1"', '').Replace('and hook checks passed.', 'checks passed. Hook test excluded.')
if ($check.Contains('Test-Hook')) { throw 'Unexpected hook command' }
$check | Set-Content -LiteralPath "$offline/Test-Gate.ps1"
Push-Location -LiteralPath $checkout
try {
    pwsh -NoProfile -File "$offline/Test-Gate.ps1"
    if ($LASTEXITCODE) { throw 'Offline gate checks failed' }
} finally { Pop-Location }
