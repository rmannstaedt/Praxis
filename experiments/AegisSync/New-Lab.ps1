#requires -Version 7.4
param([Parameter(Mandatory)][string]$Source,[Parameter(Mandatory)][string]$Lab)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/../../src/TrialGit.ps1"
Assert-IsolatedTrialGit
$src = (Resolve-Path -LiteralPath $Source).ProviderPath
$dest = [IO.Path]::GetFullPath($Lab, $PWD.Path)
if ((Test-Path -LiteralPath $dest) -or $dest.StartsWith("$src\",[StringComparison]::OrdinalIgnoreCase)) {
    throw 'Select a fresh lab outside the application'
}
$parentId = '7aec12006298f1735bd97b9d8a1be8bf8b3f0fd1'
$treeId = '3e0938ffdfe4d5e6f408d3148392d5a6a91f0c86'
foreach ($object in $parentId,$treeId) {
    git --no-optional-locks --no-lazy-fetch -C $src cat-file -e $object
    if ($LASTEXITCODE) { throw "Missing local object $object" }
}
$Lab = (New-Item -ItemType Directory -Path $dest).FullName
$clone = Join-Path $Lab 'AegisSync'
$null = New-Item -ItemType Directory -Path "$Lab/empty"
git -c core.hooksPath="$Lab/empty" clone --no-local --no-checkout --no-tags --depth=1 --revision=$parentId --template= -- $src $clone
if ($LASTEXITCODE) { throw 'Clone failed' }
git -C $clone remote remove origin
if ($LASTEXITCODE) { throw 'Remote removal failed' }
git -c core.hooksPath="$Lab/empty" -C $clone switch -c praxis/historical-review $parentId
if ($LASTEXITCODE) { throw 'Branch creation failed' }

# Transfer only the proposal tree. Native stdin requires LF and pack data must stay binary.
$process=[Diagnostics.ProcessStartInfo]::new('git')
$process.WorkingDirectory=$src
$process.UseShellExecute=$false
$process.RedirectStandardInput=$true
$process.RedirectStandardOutput=$true
$process.CreateNoWindow=$true
$process.Arguments='--no-optional-locks --no-lazy-fetch pack-objects --stdout --revs'
$pack=[Diagnostics.Process]::Start($process)
$pack.StandardInput.Write($treeId + [char]10)
$pack.StandardInput.Close()
$fs=[IO.File]::Open("$lab/proposal.pack",'CreateNew','Write')
try{$pack.StandardOutput.BaseStream.CopyTo($fs)}finally{$fs.Dispose()}
$pack.WaitForExit()
if($pack.ExitCode){throw 'read failed'}
$idx=Start-Process git -WorkingDirectory $clone -ArgumentList 'index-pack --stdin' -RedirectStandardInput "$lab/proposal.pack" -WindowStyle Hidden -Wait -PassThru
if($idx.ExitCode){throw 'transfer failed'}

git -C $clone read-tree -mu $treeId
if ($LASTEXITCODE -or (git -C $clone write-tree) -cne $treeId) { throw 'Unexpected proposal' }
$commits = @(git -C $clone cat-file --batch-all-objects --batch-check='%(objecttype) %(objectname)' | Select-String '^commit ')
if ($commits.Count -ne 1 -or $commits[0].Line -cne "commit $parentId") { throw 'Unexpected history' }
. "$PSScriptRoot/Lab.ps1"
Write-Host "Prepared $checkout at $baseCommit with index tree $treeId"
