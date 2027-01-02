# Verifying Praxis

<a id="routine-receipt-integrity-check"></a>

## Compare installed files with the receipt

Use this read-only comparison when a task requires an exact match to a recorded installation. Examples include verifying an authorised pin change or investigating a reported installation problem. For ordinary work and resumption, use the skills as they exist in the checkout. Preserve deliberate local edits. The comparison identifies which files match the receipt. Report differences when they matter to the question being investigated. Run the following PowerShell 7 commands from the checkout root.

```powershell
try {
    $files = (Get-Content -LiteralPath '.agents/framework.lock.json' -Raw -ErrorAction Stop | ConvertFrom-Json -AsHashtable -ErrorAction Stop).package.files
    if (-not $files -or $files.Count -eq 0) { throw 'No managed files in receipt.' }
    $bad = foreach ($path in $files.Keys) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf -ErrorAction Stop)) { "Missing: $path"; continue }
        if ((Get-FileHash -LiteralPath $path -Algorithm SHA256 -ErrorAction Stop).Hash -cne $files[$path]) { "Differs from receipt: $path" }
    }
    if ($bad) { $bad }
    else { "$($files.Count) managed files match the receipt." }
} catch {
    Write-Warning "Receipt comparison unavailable: $($_.Exception.Message)" -WarningAction Continue
}
```

The full development receipt test also checks the project declaration and verification guide. Run it when development or pin verification calls for that coverage. Earlier records that prescribe a startup receipt check describe the former procedure.

## Development framework pin

The [development receipt](../.agents/framework.lock.json) records the installed framework. The authoring source, indexed kit and Manager bundle are separate selections.

Verify a proposed kit independently and rehearse installation, an unchanged repeat and rollback in a disposable checkout. When Ruben authorises the pin change, select the Praxis checkout in Manager, review the file decisions and apply the verified kit. The receipt and managed files advance together. Verify the pin and review their Git changes together before recording the approved state.

Use Manager rollback for a change with local history, or restore the complete managed set and receipt from the same approved Git revision. Manager protects the authoring, kit archive and installer release folders from project installation.

## Routine isolated checks

Ruben authorised these checks on 31 December 2026 for ongoing Praxis work. Use them when they answer a question in the authorised task. Carry the decision across handovers and plans. No additional confirmation is needed for routine local verification, disposable engine and filesystem tests, offscreen WPF checks or [native client inventories](#native-coding-clients) within these limits.

- Use local tools and controlled inputs. Keep test writes inside the checkout's normal build and test outputs or owned disposable targets. Use disposable profiles, history, settings and working folders for exercises that can change state. Run client inventories against synthetic fixtures or a disposable copy using isolated homes, without signing in, using personal accounts, sending model prompts, contacting model services, installing software, executing project hooks or interacting with a live desktop. Bound subprocess lifetimes and clean up only owned fixtures.
- Select the relevant checks yourself, including documented opt-ins that fit this scope. Check which clients are available independently. When a combined test needs an absent tool, run any usable independent checks. Record the version, observed result and remaining gap. Resume that check when its prerequisite returns. A substitute cannot establish the missing result.
- Continue unrelated authorised work without waiting for a reply. Group outstanding decisions and explain the consequences. Ask only where the actual effect requires additional authority or an unresolved material choice. Existing constraints on live desktop interaction, real projects, persistent settings, installation, Windows registration, work prompts, independent acceptance and release still apply. An unsuccessful mandatory check keeps its dependent outcome open.

Choose these checks based on the work in scope.

## Development and release verification

Run these commands from the solution root with a .NET 10 compatible SDK, Git and the Windows x64 Desktop Runtime. The tests use disposable directories. The desktop suite renders WPF controls offscreen.

```text
dotnet restore Praxis.slnx
dotnet build Praxis.slnx -c Release --no-restore
dotnet run --project build/Praxis.Build -c Release --no-build -- verify
dotnet test Praxis.slnx -c Release --no-build
```

The full test suite includes the development receipt test. The builder compares the complete authoring tree with the indexed release. The test suite checks the exact embedded bytes, both client layouts, rollback, recovery, WPF and [source quality](Code-Quality.md). Run a normal build again after clearing generated reports.

Run only the offscreen WPF scenarios with `dotnet test tests/Praxis.Tests -c Release --no-build --filter FullyQualifiedName~DesktopTests`. Use a scenario's method name as the filter to run it individually. Each case uses its own disposable project and preference files. If overriding the test temp directory, choose a normal path outside any worktree or hidden folder so project discovery can find the fixtures.

The history tests bind each disposable project tree to its own disposable profile. To test a real drive boundary, run `dotnet test tests/Praxis.Tests -c Release --filter UpgradeOnlyHistoryMigrates --environment "PRAXIS_TRIAL_TEMP=D:\Tmp"` with an existing temporary directory on a different drive from Windows TEMP. The test checks the drives, recreates two upgrades, migrates the journals, interrupts a rollback, recovers and compares both restored versions.

For exhaustive interruption points set the test environment with `dotnet test tests/Praxis.Tests -c Release --filter FullLifecycleRecoversFromFreshProcess --environment PRAXIS_RECOVERY_MATRIX=1`. The ordinary run samples each operation.

## Plan 012 candidate verification

The checkout builds Manager 1.10.0 with framework 1.8.1. Use `verify 1.8.2` to compare current authoring with the frozen kit and `verify-indexed 1.8.1` for the selected bundle manifest. The development receipt remains separate.

To reproduce the original [Plan 012 comparison](plans/012-selective-framework-guidance.md#measurement-and-verification), use two fresh **disposable exports** of the proposal including untracked source additions, the development receipt and the indexed kits. In the first export set `Version` to 1.9.11 and `FrameworkVersion` to 1.7.9 in `Directory.Build.props` and run `verify-indexed 1.7.9`. Keep 1.10.0 / 1.8.0 in the second. Both exports need the indexed 1.8.0 authoring version for the archive tests. Compare candidate files and run discovery and the suite for each selection. Use separate temporary drives or run sequentially because installation writers share a reservation on each drive.

Exercise the old reader on the new kit, both client layouts, draft changes, interrupted operations and history with and without original bytes. Record native discovery separately from observed task reads. For Windows setup, add the accepted 1.9.11 source's isolated trial with its original 1.7.9 payload under `artifacts/trials/1.9.11/`. Include the earlier trials below. Build the isolated 1.10.0 installer in the second export and run the entire `FullyQualifiedName~IsolatedSetup` filter with `PRAXIS_VERIFY_SETUP=1`. Reopen the saved workspace and check the project remains on 1.7.9 until updated. Verify the 1.8.0 nested paths on disk and their removal on uninstall. Registration, interactive startup and assisted reading still require their own observations.

## Windows setup

Install Inno Setup 6 for packaging. The first command builds the local installation set. The second builds the current isolated installer. Use the third to test setup with the current and previous isolated installers.

```text
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release -p:IsolatedTrial=true
dotnet test tests/Praxis.Tests -c Release --filter FullyQualifiedName~IsolatedSetupUpgradesRepairsAndUninstalls --environment PRAXIS_VERIFY_SETUP=1
```

Packaging builds and checks the complete installer set in a staging directory before publishing it. Use a new version for a different distribution. For an intentional same-version local replacement, add `-p:ReplaceExistingPackage=true`. The previous verified set is retained beside the current set in a directory ending in `.previous-<id>`. A directory ending in `.pending-replacement` holds the prior set during an interrupted publication. Run the package target again to reconcile it.

Before running the setup test, build the previous 1.6.2 revision (`502e4e3`) with `IsolatedTrial=true` in a separate checkout. Copy its generated `artifacts/trials/1.6.2/` and `artifacts/build/1.6.2/app/` into the corresponding locations in the current checkout. Current isolated packages carry their verification payload beside the installer under `artifacts/trials/<version>/app/`. The test upgrades from 1.6.2 and checks shortcuts, installed guides, collisions, locked files, repair, reinstall and removal. Setup runs silently with registration disabled. For an authorised live launch check, also pass `--environment PRAXIS_VERIFY_SETUP_LAUNCH=1`. Verify Start, Settings and standard removal with the [normal package](Manager.md) on a disposable Windows profile.

For the one-time repair trigger, retain the genuine isolated 1.9.9, 1.9.10 and current installers in `artifacts/trials/` and run `dotnet test tests/Praxis.Tests -c Release --no-build --filter FullyQualifiedName~IsolatedSetup --environment PRAXIS_VERIFY_SETUP=1`. The suite verifies the synchronous repair report, confirms that upgrading from 1.9.10 and ordinary reinstallation do not repeat the repair, preserves the older framework release, and deletes the disposable profile under the current account. The same-version 1.10.0 upgrade test for 1.8.1 uses the retained 1.8.0 trial with setup SHA-256 beginning `CF62DC90`. The withdrawn private-bundle replacement test applies to a build bundling 1.8.0. Separate legacy-permission fixtures test actual protected-object repair.

## Native coding clients

### Standalone startup inventory

For new discovery questions use [Praxis.ClientInventory](../build/Praxis.ClientInventory/Praxis.ClientInventory.csproj), a development-only C# console executable with no project or package dependencies. It is not part of Manager, setup, the routine receipt check or a handover. Reuse earlier matching observations first. No additional client permission is needed within the standing isolated-check decision, but any security approval imposed by the execution host still applies.

Build the utility once from the checkout root, then invoke its executable directly. Select exactly one client and one layout. For this workstation choose a scratch base outside real discovery ancestors (`D:\workspace`); the utility creates the base if needed, creates a unique disposable subdirectory and removes that subdirectory on exit. The normal Windows temp folder can lie beneath actual user skill directories, so the utility refuses such a base rather than inventing an isolated result. Supply another absolute scratch base if needed.

```powershell
dotnet build build/Praxis.ClientInventory -c Release
& '.\build\Praxis.ClientInventory\bin\Release\net10.0-windows\Praxis.ClientInventory.exe' --self-test
& '.\build\Praxis.ClientInventory\bin\Release\net10.0-windows\Praxis.ClientInventory.exe' codex git-child --temp-root 'D:\workspace'
& '.\build\Praxis.ClientInventory\bin\Release\net10.0-windows\Praxis.ClientInventory.exe' claude plain-child --temp-root 'D:\workspace'
```

`--help` lists the available layouts: empty, ordinary and Git parent/child/deep/sibling, nested Git, routes and aliases, Claude extra directory, and linked worktree variants. An optional absolute native executable path follows the layout, before `--temp-root`, if automatic detection cannot find the correct binary. Git layouts also require local `git.exe`. Each actual invocation reports the client version, selected layout, fixture working directory, distinct entries with the provenance the client provides, count of other entries, non-Git fixture and Git-marker preservation, and cleanup outcome. Capture the JSON on standard output as evidence when needed; diagnostics and the scratch path are on standard error. Exit 0 means the inventory and cleanup completed, not that any particular discovery assumption is true. Exit 1 reports an unsuccessful operation or cleanup, 2 invalid arguments, and 3 an unavailable client. `--self-test` exercises offline controls without launching a client.

The utility does not send model or work prompts, use personal homes or credentials, execute project hooks, install frameworks, change ACLs, register anything or start a desktop. It bounds subprocess waits and rejects incomplete responses. Its cleanup removes only the owned scratch directory; Windows Git's read-only DOS attribute on its own synthetic loose objects is cleared solely to permit deletion, without changing file permissions, ownership or inheritance. An unsuccessful cleanup reports the exact residual path instead of trying elevated or permission-changing operations. A killed or forcibly interrupted host can still leave a disposable directory. This is a startup observation, not a lifecycle, instruction-following or interactive-session test.

### Installed lifecycle verification

The native client test uses disposable homes and local inventory requests to check skill discovery after adoption, migration between clients, interruption, recovery and removal. The [standing decision](#routine-isolated-checks) covers this test within those limits. The existing combined test requires both executables. Its single-project result cannot establish [nested discovery](reviews/praxis-1.9.10/Skill-Discovery.md).

```text
dotnet test tests/Praxis.Tests -c Release --filter FullyQualifiedName~NativeClientsDiscoverInstalledSkillsAcrossChanges --environment PRAXIS_VERIFY_CODING_TOOLS=1 --environment "PRAXIS_CODEX_EXE=C:\Path\codex.exe" --environment "PRAXIS_CLAUDE_EXE=C:\Path\claude.exe"
```
