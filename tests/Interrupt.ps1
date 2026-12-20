# Runs only in a child pwsh. Stop immediately after publishing the lock,
# bypassing catch/finally in the writer, to exercise next-process recovery.
param([string] $Project, [string] $PreviewId)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
. "$root/src/Decisions.ps1"
. "$root/src/Files.ps1"
. "$root/src/Transaction.ps1"
Invoke-PilotChange $Project Install "$root/fixtures" 1.1.0 @() $true $PreviewId {
    param($point, $path)
    if ($point -eq 'published' -and $path -eq '.agents/framework.lock.json') {
        [Environment]::Exit(73)
    }
}
throw 'Expected process interruption'
