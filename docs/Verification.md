# Verifying Praxis

Run these commands from the solution root with a .NET 10 compatible SDK, Git and the Windows x64 Desktop Runtime. The tests use disposable directories. The desktop suite renders WPF controls offscreen.

```text
dotnet restore Praxis.slnx
dotnet build Praxis.slnx -c Release --no-restore
dotnet run --project tests/Praxis.Trials -c Release --no-build -- pin
dotnet run --project build/Praxis.Build -c Release --no-build -- verify
dotnet test Praxis.slnx -c Release --no-build
```

The pin command verifies the current development receipt, its managed files and project settings. The builder compares the complete authoring tree with the indexed release. The test suite checks the exact embedded bytes, both client layouts, rollback, recovery, WPF, review history and [source quality](Code-Quality.md). Run a normal build again after clearing generated reports.

Run only the offscreen WPF scenarios with `dotnet test tests/Praxis.Tests -c Release --no-build --filter FullyQualifiedName~DesktopTests`. Use a scenario's method name as the filter to run it individually. Each case uses its own disposable project and preference files. If overriding the test temp directory, choose a normal path outside any worktree or hidden folder so project discovery can find the fixtures.

The history tests bind each disposable project tree to its own disposable profile. To test a real drive boundary, run `dotnet test tests/Praxis.Tests -c Release --filter UpgradeOnlyHistoryMigrates --environment "PRAXIS_TRIAL_TEMP=D:\Tmp"` with an existing temporary directory on a different drive from Windows TEMP. The test checks the drives, recreates two upgrades, migrates the journals, interrupts a rollback, recovers and compares both restored versions.

For exhaustive interruption points set the test environment with `dotnet test tests/Praxis.Tests -c Release --filter FullLifecycleRecoversFromFreshProcess --environment PRAXIS_RECOVERY_MATRIX=1`. The ordinary run samples each operation.

## Windows setup

Install Inno Setup 6 for packaging. From the repository root, build the local installation set with the first command. The second command builds the current isolated installer, and the third runs the setup trial with the current and previous isolated installers. Only run the live launch checks when authorised.

```text
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release -p:IsolatedTrial=true
dotnet run --project tests/Praxis.Trials -c Release --no-build -- setup
```

Packaging builds and checks the complete installer set in a staging directory before publishing it. Use a new version for a different distribution. For an intentional same-version local replacement, add `-p:ReplaceExistingPackage=true`. The previous verified set is retained beside the current set in a directory ending in `.previous-<id>`. A directory ending in `.pending-replacement` holds the prior set during an interrupted publication. Run the package target again to reconcile it.

Before running the setup trial, build the previous 1.6.2 revision (`502e4e3`) with `IsolatedTrial=true` in a separate checkout. Copy its generated `artifacts/trials/1.6.2/` and `artifacts/build/1.6.2/app/` into the corresponding locations in the current checkout. Current isolated packages carry their verification payload beside the installer under `artifacts/trials/<version>/app/`. The trial starts from the isolated 1.6.2 installer and tests the upgrade to the current Manager, both shortcut paths, installed guides, the running application, collision handling, locked-file refusals, repair, reinstall and removal. Use `setup --files-only` for the silent lifecycle without launching Manager. Windows registration stays disabled. On a disposable Windows profile, separately verify Start, Settings and standard removal with the [normal package](Manager.md).

## Additional trials

- `dotnet run --project tests/Praxis.Trials -c Release --no-build -- rehearse` prints a fresh disposable lock after an apply, unchanged repeat and exact removal. The command never applies to this source checkout.
- `dotnet run --project tests/Praxis.Trials -c Release --no-build -- clients "<codex.exe>" "<claude.exe>"` uses installed native clients, disposable homes and local inventory requests. It exercises registration in each client and in both together, interruption and recovery in each direction, undo and removal. It sends no model prompt.
- `dotnet run --project tests/Praxis.Trials -c Release --no-build -- review "<exchange.json>" "<proposal-id>" "<required-suite>"` checks the [exchange](../framework/guidance/review.schema.json). Add each further mandatory suite as a separate argument. The reviewer supplies the result only. Independently establish proposal, assignment, policy, verification, complete history and reviewer independence. Structural consistency does not grant acceptance.
