# Verifying Praxis

## Routine receipt integrity check

For handover, resumption and before relying on installed guidance, compare the raw SHA-256 hashes of the files listed in the approved `.agents/framework.lock.json` with their recorded values. Use the approved receipt as the baseline. Warn the user if its identity is uncertain or the check cannot be completed, or if managed files are missing or changed. A discrepancy establishes a difference, not a defect. The check is advisory only: continue authorised work without waiting for a matching hash or user acknowledgement. An actual missing capability is a separate issue. This is a read-only integrity check, not a build or a new installation validation. Use ordinary local file-hash tools, for example PowerShell 7 from the checkout root:

```powershell
try {
    $files = (Get-Content -LiteralPath '.agents/framework.lock.json' -Raw -ErrorAction Stop | ConvertFrom-Json -AsHashtable -ErrorAction Stop).package.files
    if (-not $files -or $files.Count -eq 0) { throw 'No managed files in receipt.' }
    $bad = foreach ($path in $files.Keys) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf -ErrorAction Stop)) { "Missing: $path"; continue }
        if ((Get-FileHash -LiteralPath $path -Algorithm SHA256 -ErrorAction Stop).Hash -cne $files[$path]) { "Modified: $path" }
    }
    if ($bad) { $bad | ForEach-Object { Write-Warning $_ -WarningAction Continue } }
    else { "Verified $($files.Count) managed files." }
} catch {
    Write-Warning "Receipt integrity check unavailable: $($_.Exception.Message)" -WarningAction Continue
}
```

Do not use the test runner, restore packages or build merely to perform this check. Earlier plan and project-profile references to the receipt test as a startup check are superseded by this procedure.

## Development and release verification

Run these commands from the solution root with a .NET 10 compatible SDK, Git and the Windows x64 Desktop Runtime. The tests use disposable directories. The desktop suite renders WPF controls offscreen.

```text
dotnet restore Praxis.slnx
dotnet build Praxis.slnx -c Release --no-restore
dotnet test tests/Praxis.Tests -c Release --no-build --filter FullyQualifiedName~DevelopmentCheckoutMatchesFrameworkReceipt
dotnet run --project build/Praxis.Build -c Release --no-build -- verify
dotnet test Praxis.slnx -c Release --no-build
```

The framework receipt check verifies the current development pin, its managed files and project settings. The builder compares the complete authoring tree with the indexed release. The test suite checks the exact embedded bytes, both client layouts, rollback, recovery, WPF and [source quality](Code-Quality.md). Run a normal build again after clearing generated reports.

Run only the offscreen WPF scenarios with `dotnet test tests/Praxis.Tests -c Release --no-build --filter FullyQualifiedName~DesktopTests`. Use a scenario's method name as the filter to run it individually. Each case uses its own disposable project and preference files. If overriding the test temp directory, choose a normal path outside any worktree or hidden folder so project discovery can find the fixtures.

The history tests bind each disposable project tree to its own disposable profile. To test a real drive boundary, run `dotnet test tests/Praxis.Tests -c Release --filter UpgradeOnlyHistoryMigrates --environment "PRAXIS_TRIAL_TEMP=D:\Tmp"` with an existing temporary directory on a different drive from Windows TEMP. The test checks the drives, recreates two upgrades, migrates the journals, interrupts a rollback, recovers and compares both restored versions.

For exhaustive interruption points set the test environment with `dotnet test tests/Praxis.Tests -c Release --filter FullLifecycleRecoversFromFreshProcess --environment PRAXIS_RECOVERY_MATRIX=1`. The ordinary run samples each operation.

## Windows setup

Install Inno Setup 6 for packaging. The first command builds the local installation set. The second builds the current isolated installer. Use the third to test setup with the current and previous isolated installers.

```text
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release -p:IsolatedTrial=true
dotnet test tests/Praxis.Tests -c Release --filter FullyQualifiedName~IsolatedSetupUpgradesRepairsAndUninstalls --environment PRAXIS_VERIFY_SETUP=1
```

Packaging builds and checks the complete installer set in a staging directory before publishing it. Use a new version for a different distribution. For an intentional same-version local replacement, add `-p:ReplaceExistingPackage=true`. The previous verified set is retained beside the current set in a directory ending in `.previous-<id>`. A directory ending in `.pending-replacement` holds the prior set during an interrupted publication. Run the package target again to reconcile it.

Before running the setup test, build the previous 1.6.2 revision (`502e4e3`) with `IsolatedTrial=true` in a separate checkout. Copy its generated `artifacts/trials/1.6.2/` and `artifacts/build/1.6.2/app/` into the corresponding locations in the current checkout. Current isolated packages carry their verification payload beside the installer under `artifacts/trials/<version>/app/`. The test upgrades from 1.6.2 and checks shortcuts, installed guides, collisions, locked files, repair, reinstall and removal. Setup runs silently with registration disabled. For an authorised live launch check, also pass `--environment PRAXIS_VERIFY_SETUP_LAUNCH=1`. Verify Start, Settings and standard removal with the [normal package](Manager.md) on a disposable Windows profile.

## Native coding clients

The native client test uses disposable homes and local inventory requests to check skill discovery after adoption, migration between clients, interruption, recovery and removal.

```text
dotnet test tests/Praxis.Tests -c Release --filter FullyQualifiedName~NativeClientsDiscoverInstalledSkillsAcrossChanges --environment PRAXIS_VERIFY_CODING_TOOLS=1 --environment "PRAXIS_CODEX_EXE=C:\Path\codex.exe" --environment "PRAXIS_CLAUDE_EXE=C:\Path\claude.exe"
```
