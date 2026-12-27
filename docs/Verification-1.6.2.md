# Praxis Manager 1.6.2 verification

**25 December 2026 · Development branch · Local Windows x64 package**

Open [Praxis.slnx](../Praxis.slnx) to develop the application. For installation, use `releases/1.6.2/PraxisManager-1.6.2-x64.exe`. The two licence files and SHA256SUMS.txt sit beside it. The installer is unsigned and requires the .NET 10 Desktop Runtime. [Verification](Verification.md) gives the commands to reproduce the checks.

## Scope and identity

The requested reorganisation covers the existing Manager, retirement of the scripts, replacement of this checkout’s development skills and verification in isolation. The new Manager and framework use 1.6.2 to distinguish them from the archived script-based 1.6.1 release. The framework index contains one kit. The original [Plan 006](../.agents/implementation-plans/active/006-praxis-v1.6.0.md#execution-record-and-resume-point) also describes future work on reusable profiles, a framework library and project-owned providers.

| Item | SHA-256 |
| --- | --- |
| Setup | `29A3E3C76585F928FA87801025B3679B7F63BD09655A06A06B205F040772ED98` |
| Manager executable in the package input and the isolated installation | `56A6CB5B13DCF879435C6217DDBF5E0C41560BF382BA08BE435E03390EC06175` |
| [Kit manifest identity](../kits/index.json) | `CDB7F0B9BC0B2D3136039EFA21C63BFA43A57C20A91E789E37AE2FF177D88FF5` |
| [Approved development lock](../.agents/framework.lock.json) | `4A5CEB2FC84225F6DB373C3BD9D399A91B82A010E46C8EFD8F353945069E1F05` |

All nine [skill documents](../framework/skills/) and the detailed Code Review checklist match the archived 1.6.1 kit byte for byte. The previous authoring files match after line ending normalisation. The active development copy is the specific release of Praxis used when working on Praxis itself. Ruben authorised replacing 1.0.0-rc.1 with 1.6.2. The pin check validated 20 managed files and nine workflows. The checkout selects durable files and WPF, which include .NET and UI guidance. New projects normally get eight core skills, plus UI Review when UI or WPF applies.

## Where the former scripts went

The source snapshot at `ee3dc51eb77dcc1cdd2d441bef9e49b93b175c2d` contained 64 PowerShell scripts and one data file. This table accounts for all 65 inputs. Old paths and commands in dated records describe the earlier revisions only.

| Previous group | Count | Current disposition |
| --- | ---: | --- |
| Root and src | 14 | [Praxis.Engine](../src/Praxis.Engine/) owns project inspection, planning, application and recovery. [Praxis.Build](../build/Praxis.Build/) constructs and verifies kits. C# trials exercise review contracts, history and disposable repositories. Retired the parallel pilot installer and wrappers. |
| tools | 8 | The C# builder, [development verifier](../tests/Praxis.Trials/DevelopmentPin.cs), [quality tests](../tests/Praxis.Tests/Verification/SourceQualityTests.cs) and review checks replace active maintenance tasks. Removed the three old engineering scripts with the approved development set. |
| tests | 14 | [xUnit tests](../tests/Praxis.Tests/) and [C# trials](../tests/Praxis.Trials/) cover current release, quality, project operations, review history, clients and interruption scenarios. Historical pilot runs, fixtures and one-time comparisons remain archived. |
| installer/setup | 2 | [MSBuild](../setup/Package.targets) publishes and runs Inno Setup 6. [SetupTrial](../tests/Praxis.Trials/SetupTrial.cs) exercises the installed application. |
| kits/1.6.1 | 6 | Preserved the entire old kit in the source snapshot. The current [kit](../kits/1.6.2/) carries passive content. |
| experiments | 21 | Retired both completed experiments from the maintained solution. The archive retains their source and evidence. |

## Results

The clean export used SDK 11.0.101, targeting .NET 10 on Windows with Desktop Runtime 10.0.16. It did not use an existing build directory, the original lab or a separate standards pack.

| Check | Result |
| --- | --- |
| Release build and tests | Build succeeded. All 445 tests passed in the corrected clean export, with zero skipped. The original C# suite passed 419 tests and the first export passed 441 before review corrections. |
| Kit and checkout | Verified the indexed kit against authoring inputs and the approved development lock. Rehearsed application, an unchanged repeat and removal in disposable storage. |
| Native client discovery | All seven checkpoints passed with disposable homes. Codex and Claude Code inventories matched the active client, including recovery after forced process exit in each direction, undo and removal. No model prompts were sent. |
| Isolated Windows setup | Passed install, shortcut and target checks, Manager startup with an empty workspace, exit, upgrade, repair, ten locked-file refusals, collision and access checks, removal, reinstall and preservation of a replaced shortcut. The trial uses private paths and disables registration. Its synthetic 1.6.3 upgrade is test data. |
| Package | The installed 1.6.2 Manager matched the normal package input. All three entries in SHA256SUMS.txt matched the release files. |

The initial setup trial read the uninstall log while cleanup was still finishing. The trial now waits for completion. The corrected lifecycle passed. An additional 29 focused tests passed after adding the skills to Solution Explorer and normalising line endings in the example lock. Those two changes preserved the project graph and the JSON values.

## Review and findings

An independent **Focused** review withheld approval on the first input list (`64D5338A574FD0757DDDDC8CF793324D7725900AE4596F8B610D26C59ACAB0CD`). The reviewer rechecked all three corrections and cleared the 133 inputs recorded in `Final/Inputs.txt` (`462974823A6FA6E87C805CB576D44F3D60356051FF86DDBF52110471B5AD206A`). The subsequent solution display and example line-ending edits are described above. The review concerns the implementation. Windows registration, user acceptance and publication remain separate.

| Finding | Correction and evidence |
| --- | --- |
| CR-01 · Incomplete review history | Required origins, planned inputs and outstanding blocker dispositions are checked again. Regression tests reject incomplete histories. |
| CR-02 · Missing or inconsistent kit | Engine build and packaging verify the selected version. Preflight compares packaged and archived content and renders both clients with core and all modules. Selecting absent version 1.99.0 failed as expected. |
| CR-03 · Reports missing on incremental build | Declared compiler reports as additional compile outputs. Clearing generated reports while retaining intermediate files and rebuilding regenerated the reports. |

The [quality rules](Code-Quality.md) treat complexity above 25 as a request for investigation. The build had eight existing CA1502 warnings. The following decisions keep related checks visible together.

| Methods and scores | Reason to retain the current boundaries |
| --- | --- |
| Checkout.Inspect 26, Projects.Discover 32, IntegrationRoutes.InspectDirectory 46 | Discovery must consider parent paths, links, ownership and competing client routes together. Splitting traversal and rejection criteria would require passing partially classified state. Tests cover inherited and conflicting controls. |
| Planning.Inspect 34, Plan 38, Undo 35 | The preview, permitted changes and exact restoration depend on the same observations. Tests cover stale previews, conflicts and recovery. |
| Transactions.ValidateTransition 26, Publish 34 | The order of checks, publication and rollback determines whether the original can be recovered. Tests cover interruption, cancellation and rollback. |

All 64 implementation matches at the 50-token threshold occurred within tests. The longest pair (116 tokens in IntegrationTests.cs at lines 940 and 1539) repeats preservation checks for different failure inputs. Keeping each scenario’s expected state explicit makes failures easier to diagnose. The engine owns file decisions. Checks at preview and write time are deliberately repeated because the project can change between them. The compiler and analyser run reported no unreachable code or unused private member findings.

## Recovery and open checks

The private workstation archive is `D:\Visual Studio\.Praxis-Archive\ee3dc51`. Check its SHA256SUMS.txt before extracting into a separate directory. Source.zip contains the Git snapshot. Development.zip contains the original development set. Artifacts.zip preserves earlier generated evidence, and Praxis-Lab.zip preserves the isolated experiment including its uncommitted work. Treat these as private project data. The Final folder contains the corrected build, test, client and setup logs.

The old browser test cache at `artifacts/architecture/praxis-map/checks/sandbox-browser` contained 185 files (4,724,711 bytes). It was excluded from the archive and from all build inputs. Deletion after a normal restart, deletion with administrator restore privileges and startup registration failed with Windows error 5. No startup operations for the cache were added. Read-only CHKDSK on the Home volume found no filesystem problems and reported zero bad sectors. Ruben later confirmed removal. The checkout check verified its absence and removed the three empty parent directories. The installer and verification report checksums matched after cleanup. The workstation archive's Cache Cleanup folder retains the diagnostic logs.

The normal installer still needs the real Windows Start, Settings and uninstall checks on a disposable account, followed by Ruben’s acceptance before any merge. Verification ran on a workstation with PowerShell installed. A separate Windows image without either edition and the exhaustive optional recovery matrix remain outside these results.

## NuGet maintenance

The [test project](../tests/Praxis.Tests/Praxis.Tests.csproj) now uses xUnit.net v3 through `xunit.v3.mtp-off` 4.0.4, the Visual Studio adapter 4.0.2 and Microsoft.NET.Test.Sdk 18.13.0. It keeps the VSTest commands in the [verification guide](Verification.md). The explicit test-only pin of Microsoft.Bcl.AsyncInterfaces 11.0.1 updates a dependency of xUnit. The Manager still targets .NET 10 and ships YamlDotNet 18.1.2, already current. The existing installer and notices matched their original checksums.

The new xUnit analyser code fix added 486 runner cancellation arguments across eight test source files. A Roslyn syntax comparison after removing those arguments matched the previous test code. The [quality checks](../tests/Praxis.Tests/Verification/SourceQualityTests.cs) reconcile the restored package versions and the xUnit runner sources. Both runner versions discovered 445 cases across the same 186 methods.

On 25 December 2026 the full Release run passed all 445 cases with zero skips. The isolated Debug and Release quality runs each passed five. Clean builds retained the eight existing CA1502 findings. The updated clone report places all 116 matches within tests. NuGet reported no outdated, deprecated or vulnerable dependencies in any of the five projects, including transitive packages, against the configured sources.

The independent Focused review found no blockers on the 178-input proposal `19B43D734062D2C920F7A82F999071063C70912417040A6408604AA6C4BEB3E3`. The inputs matched after the full run. Test results, the proposal and the NuGet logs are in the workstation archive’s NuGet Migration folder. This maintenance check did not change Windows installation acceptance.
