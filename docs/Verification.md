# Verifying Praxis

Run these commands from the solution root with a .NET 10 compatible SDK, Git and the Windows x64 Desktop Runtime. The tests use disposable directories. The desktop suite renders WPF controls offscreen.

```text
dotnet restore Praxis.slnx
dotnet build Praxis.slnx -c Release --no-restore
dotnet run --project tests/Praxis.Trials -c Release --no-build -- pin
dotnet run --project build/Praxis.Build -c Release --no-build -- verify
dotnet test Praxis.slnx -c Release --no-build
```

The pin command verifies the approved development lock before checking its files and project settings. The builder compares the complete authoring tree with the indexed release. The test suite checks the exact embedded bytes, both client layouts, rollback, recovery, WPF, review history and [source quality](Code-Quality.md). Run a normal build again after clearing generated reports.

For exhaustive interruption points set the test environment with `dotnet test tests/Praxis.Tests -c Release --filter FullLifecycleRecoversFromFreshProcess --environment PRAXIS_RECOVERY_MATRIX=1`. The ordinary run samples each operation.

## Windows setup

Install Inno Setup 6 for packaging. From the repository root, build the local installation set with the first command. The remaining commands build two disposable versions and run the live temporary desktop test. Only run the desktop test when authorised.

```text
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release -p:IsolatedTrial=true
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release -p:IsolatedTrial=true -p:ManagerVersion=1.6.3
dotnet run --project tests/Praxis.Trials -c Release --no-build -- setup
```

The 1.6.3 number is a synthetic application upgrade for the test. The test checks both shortcuts and files in its private directory, the running application, collision handling, locked-file refusals, repair, reinstall and removal. Windows registration stays disabled. On a disposable Windows profile, separately verify Start, Settings and standard removal with the [normal package](Manager.md).

## Additional trials

- `dotnet run --project tests/Praxis.Trials -c Release --no-build -- rehearse` prints a fresh disposable lock after an apply, unchanged repeat and exact removal. The command never applies to this source checkout.
- `dotnet run --project tests/Praxis.Trials -c Release --no-build -- clients "<codex.exe>" "<claude.exe>"` uses installed native clients, disposable homes and local inventory requests. It exercises registration in each client, interruption and recovery in each direction, undo and removal. It sends no model prompt.
- `dotnet run --project tests/Praxis.Trials -c Release --no-build -- review "<exchange.json>" "<proposal-id>" "<required-suite>"` checks the [exchange](../framework/guidance/review.schema.json). Add each further mandatory suite as a separate argument. The reviewer supplies the result only. Independently establish proposal, assignment, policy, verification, complete history and reviewer independence. Structural consistency does not grant acceptance.
