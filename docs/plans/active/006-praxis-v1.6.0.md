# Plan 006 · Praxis v1.6.0

**25 December 2026 · 1.6.2 cleanup and verification completed · Profile and library features pending**

Read the [latest execution entry](#execution-record-and-resume-point) and [1.6.2 verification record](../../../docs/Verification-1.6.2.md) first. The original 1.6.0 design, paths, commands and example versions below are historical. Use the [current instructions](../../../docs/Verification.md) for the reorganised solution.

## Outcome

Ship one Windows application, Praxis Manager, that can maintain a library of versioned frameworks, define reusable profiles and apply them to projects. A developer can take a copy of the resulting project to another machine, open it in the chosen coding client and use its skills with Manager closed or absent. The application being developed acquires no Praxis build or runtime dependency.

Deliver the change in **one release**. The stages below order the work and give the implementer safe places to resume. Complete the whole conversion, investigate all quality findings and remove PowerShell before delivery. No customer migration period or gradual enablement.

~~~text
Workstation                                      Project
                                                 ┌───────────────────────────────┐
  Versioned frameworks ─┐                        │ Selected skills + supporting  │
                        ├─► Manager ── Apply ──► │ documents + client routing    │
  Reusable profiles ────┘     ▲                  │              │                │
                              │                  │              ▼                │
                         Preview reads           │        Coding client ◄─ Local │
                         installed state ◄────── │ Passive receipt         files │
                                                 └───────────────────────────────┘
~~~

Only **Apply** and other explicitly confirmed management operations change a project. The client reads ordinary project files. It never needs a connection back to the library. Verification instructions tell the agent which evidence to obtain using the project's own tools. Installing a checklist cannot run a test or establish a pass.

## Starting point and authority

- Start from `dev` at `d438f391e00ecae004f6cd2582c3604bdb07d936` **plus the current working tree**, including uncommitted [Plan 005](005-praxis-code-quality.md#execution-record-and-resume-point) work. Capture the actual inputs again at execution. [Plan 004](004-praxis-manager.md#praxis-150-on-dev) records Manager, setup and the embedded kit at 1.5.0. At that baseline, the development pin is a separate `1.0.0-rc.1`.
- Plan 005 measured the whole inventory and verified a **disposable, unpublished** 1.6.0 candidate under `artifacts/quality/005/rehearsal/kits/1.6.0`. Its manifest SHA-256 is `BBBD0508558F561BDCF93C11403C7B5369971D1B6F2705545A58C8061FF8D266`. Preserve that evidence under its original identity. Build a fresh 1.6.0 release in a new catalogue format and location. Never promote, patch or silently replace the rehearsal or a frozen kit.
- Ruben confirmed no existing installations and no backward compatibility requirement. Start with clean formats for releases, profiles, workspace, installation receipts and history. Remove old readers, migration and legacy takeover. An unknown prior installation, occupied location or unsupported format produces a clear refusal and leaves the original intact. No automatic import, reset or deletion. Retain repair, reversal and recovery **within the new format**.
- This request covers planning. Follow [AGENTS.md](../../../AGENTS.md) for implementation authority and isolation. Use disposable targets only. Keep real application repositories, user settings, global skills and hooks untouched. No release, publication, commit or merge is authorised here.
- **Roadmap update, 30 December 2026.** Ruben deferred Agent Teams to v3 for reconsideration. [Plan 010](010-praxis-v2.md) covers the v2 priorities. Team orchestration, assignment of an independent Quality Engineer, providers and team experiments remain outside 1.6.0. Mutation testing remains an undecided extension. Existing independent review obligations continue.

## Decisions and ownership

These are the implementation defaults for 1.6.0. The implementer records the concrete contracts in Stage A. Escalate a conflict with the agreed architecture to Ruben before building the affected part.

| Owner and stages | Decision and consequence |
| --- | --- |
| Ruben, product scope · A–G | Manager, Windows setup and the first clean framework release start at 1.6.0. Thereafter an approved compatible framework can change independently of the application. No customer-specific version suffixes. |
| Manager and C# engine · B, E | A framework version identifies one immutable set of skills, guidance and verification documents. Show each skill's change history across releases by comparing its complete content and contract. The selectable unit is the framework release. No independent mixing of skill versions. |
| Manager · B, E | Keep verified copies and separately revisioned profiles in Manager's per-user storage outside projects. Author Markdown in an ordinary editor. Use Manager to validate, assemble, retain, compare, import and distribute releases. No dependence on an author's working folder after import. |
| Profile resolver · C–E | A named profile revision targets one exact release and selects capabilities. Many projects can share it. Each project has one applied revision and one active integration. Editing a profile creates a new revision. Projects retain their previous state until explicitly updated. |
| Project owner · C–G | Local skills and documents are manually maintained. Manager can check declared interfaces and report conflicts. It never edits, copies into its library, archives, upgrades, restores or removes local content. |
| Praxis maintainers · A, F, G | Use C#, the .NET SDK, xUnit, MSBuild and the existing Inno Setup compiler. Keep WPF and the Windows Desktop Runtime on the Manager side. No shipped helper, background service, database, PowerShell runtime or mandatory project SDK. |

**Decisions during delivery.** Ruben owns authorisation to replace the development pin and to conduct live desktop or Windows registration trials. Schedule those with the implementation and acceptance work. Release approval and verification before merging to `master` remain separate. No decision about Agent Teams, mutation testing or individual skill numbering blocks this plan.

## Project contract

A profile selects **skills**, **guidance** and **verification instructions** independently. Technology guidance describes practices. For example, selecting WPF guidance can bring in .NET and UI documents without installing a runtime. A documentation-only profile must work without them. Replace the fixed seven-skill core and all-or-nothing module assumptions with explicit dependencies.

| Choice per capability | Result in a project |
| --- | --- |
| Praxis | Install the selected framework files and display the reason for every required supporting file. Own only the recorded paths or bounded routing sections. |
| Local | Suppress the framework implementation. Bind a documented project-owned provider, with the required identity, type, interface revision, entry point and supporting references. Keep paths and client details specific to that project. |
| Omit | Supply nothing. Preserve any unrelated files. If a selected consumer requires this capability, identify the dependency and block Apply until resolved. |

Resolve required dependencies once, display automatic additions and respect explicit exclusions. Optional links must disappear or remain meaningful when a component is absent. Reject ambiguity, conflicting providers, missing required contracts and cycles with the affected path through the dependencies. Structural validation cannot attest to a local skill's behaviour. Omission does not disable a user's own client configuration.

Project output consists of the selected Markdown and notices, minimal client discovery and routing files, and a passive management receipt. Retain the appropriate `.agents/skills/` or `.claude/skills/` layout and required guidance for that client. Keep shared documents once. The receipt may use `.agents/framework.lock.json` and records release and manifest identity, profile revision and digest, integration, resolved choices and managed hashes. Only Manager needs it. Never ship a second resolver, an executable adapter, the complete framework catalogue or a profile interpreter. Preserve existing project instructions and `references/project-guidance.md`.

**Example.** Two projects use the same release. A installs just Documentation Refresh with its supporting documents. B uses Praxis Implementation Plan, customer Plan Runner and Code Review, local verification instructions and no UI Review. Applying later revisions can change Documentation Refresh in A and Implementation Plan in B. It has no authority over B's local files.

## Implementation stages

Use the [engine](../../../installer/Praxis.Engine/), [WPF application](../../../installer/Praxis.Installer/) and [test project](../../../installer/Praxis.Tests/) already in the solution. Put decision rules in the engine, filesystem effects behind its existing boundaries and display logic in Manager. Keep new formats in isolated fixtures until all readers agree. Do not expose a partially converted installation.

### A · Establish the baseline and protect the checkout

**Entry** — Implementation authorised. Read the latest handover, this record and the [repository instructions](../../../AGENTS.md). Verify the existing pin with its current command before relying on it.

1. Capture the revision, pending tracked and untracked inputs, exact kit identities and test evidence. Make a verified recovery copy of irreplaceable local work and immutable historical material outside the maintained source and build inputs. Preserve links to the evidence. Git HEAD alone cannot restore this baseline.
2. Record the new catalogue, profile, local interface, receipt and transaction contracts under [docs/contracts](../../../docs/contracts/). Write expected inventories for A and B above, both client layouts and two same-format release fixtures. Map every PowerShell entry point and consumer to a replacement or a justified retirement.
3. [Projects.cs](../../../installer/Praxis.Engine/Projects.cs) recognises this checkout by `Praxis.slnx` and `Build-Candidate.ps1`. Replace that test with stable source markers before removing the builder. Protect the library and staging roots against project selection as well. Enforce at discovery, manual add and write time.

**Proof and exit** — Record a baseline inventory, archive hash check and tests for a renamed checkout without the builder, its children, explicit selection, a normal neighbouring repository and a stale row. Protected paths receive zero writes. Resolve an incomplete baseline or a failed exclusion before proceeding.

### B · Build a reproducible framework library

**Entry** — A complete. Use new-format fixtures until C supplies the final passive content. Start from [framework source](../../../framework/payload/) and the [archive design](../../../docs/Shared-Source.md). Replace the release decisions in `Bundle.cs`, `Praxis.Engine.csproj` and `KitRegistration.cs`.

1. Implement pure C# validation and assembly. Define stable IDs, kinds, interface versions, required and optional references, allowed passive file types, canonical paths, exact hashes and deterministic ordering. Reject executable content types, escapes, ambiguous paths, unsupported formats, dangling references and incomplete inventories.
2. Separate build inputs from the embedded default. Build the engine against source contracts without requiring the release it will produce. Generate a test seed with that engine and embed the verified bytes in a test package. Freeze the production seed in F. Compare a clean rebuild against each seed. Remove the hard-coded `kits/1.5.0` include and old manifest assumptions.
3. Stage and verify complete copies, check external imports against an independently supplied identity, publish the index last and reopen by identity. Reimport of identical bytes is harmless. Reject a reused version with different bytes. Retain prior releases and prevent removal of referenced versions. Derive skill history from all owned files and show changed shared dependencies separately.

**Proof and exit** — Two independent builds match byte for byte. Test a changed checklist, changed shared guidance, corrupt import, held file, interrupted publication and restart after the original folder vanishes. Record manifest hashes, history and the reopened index. Failure preserves the previous library and projects.

### C · Resolve profiles into self-contained project files

**Entry** — B's validated data available. Change `Planning.cs`, `AdapterLayout.cs`, `IntegrationRoutes.cs`, [catalogue and policy](../../../framework/payload/framework/) and [all eight skills](../../../framework/payload/skills/).

1. Implement the three choices and dependency rules above as a pure resolver. Validate a reusable profile separately from each project's local bindings. Persist immutable revisions, explicit exclusions and the exact framework identity. Selecting a different framework requires an explicit profile revision and a visible difference report.
2. Replace executable module and verification adapters, minimum PowerShell fields and hard-coded review tool links. Write self-contained policy, local interface instructions and examples. Project commands remain project-owned. Manager never runs commands supplied in a profile, framework or project.
3. Project the result for Codex and Claude Code, including only necessary routing, e.g. `.claude/rules/praxis.md` for Claude Code. Check every rendered reference from the actual destination. A required unavailable verification stays visibly outstanding.

**Proof and exit** — Snapshot A, B and a complete profile in both layouts. Exercise each skill individually, substitute multiple local providers, omit guidance, break a contract, introduce a cycle, collide by name and remove a required local file. Record exact file sets, dependency reasons and actionable refusals. Resolution and preview make no project writes.

### D · Apply only the changes Manager owns

**Entry** — C's projections and receipts verified. Adapt `Installation.cs`, `Checkout.cs`, `Storage.cs`, `Transactions.cs` and routing. Retire name-based adoption and backup logic in `LegacySkills.cs`.

1. Compare actual files, recorded ownership and proposed inventory. Show add, update, unchanged, remove, local and conflict outcomes. Require confirmation for the reviewed changes. Bind preview to the project, integration, current receipt, release, revision, resolved files and local contract observations. Recheck after reservation and before publication. Reject stale plans, unowned collisions and unexplained edits.
2. Journal only owned changes durably outside the worktree before writing. Guard new destinations, preserve unowned text, publish new routes before retiring obsolete entries and write the receipt last. Keep shared documents while still required. Preserve per-project results on cancellation or partial batch failure.
3. Support change of profile, client switch, same-format upgrade and downgrade, repair, rollback, recovery and uninstall. For a managed-to-local handover, explicitly relinquish ownership of reviewed files in place before manual customisation. Invalidate restore rights to those paths, including older history. Require a valid local binding for dependent work. For a return to management the owner first clears conflicting local paths and requests a fresh preview.
4. Recover only known before/after states. On interference, keep the journal, identify the conflict and offer safe recovery. Never overwrite a local edit to make rollback succeed.

**Proof and exit** — In disposable repositories compare before/after hashes for every transition and a no-change repeat. Interrupt each publication and reversal boundary, change local bindings mid-preview, race two writers, edit a managed file and try restoring pre-handover history. Record recovery on restart, exact restored owned state or safe refusal, and untouched local files throughout.

### E · Make the workflow usable in Manager

**Entry** — D passes. Update `WorkspaceStore.cs`, `KitRegistration.cs`, `MainWindow.xaml` and its code-behind, `ProjectRow.cs` and `ReviewWindow.xaml.cs`.

1. **Frameworks** — Show the bundled release, library, manifest identity, contents, skill history and differences. Make creation from a source folder, validation, import and export available in Manager. Distinguish an unpublished draft from a retained release.
2. **Profiles** — Create, copy, revise and compare selections. Explain required documents and conflicts in ordinary language. Show affected projects before offering to apply a revision. Keep profiles and history across restarts.
3. **Projects** — Show installed versus proposed version, profile and revision, client, local bindings and drift. Offer review, apply, recovery and removal with clear per-project outcomes. A rescan, restart, library import or profile edit alone changes no project.

**Proof and exit** — Run offscreen WPF and engine tests with two projects sharing one profile. Update only one, cancel a batch, restart, lose a library entry and exercise recovery. Check keyboard navigation, scaling, long names and accessible conflict descriptions. Save screen evidence and compare displayed changes with the actual journal. No invalid or stale row can apply.

### F · Remove PowerShell from the entire maintained solution

**Entry** — A's inventory and D–E's workflows are available. Use the build prerequisites in G. Develop replacements alongside B–E as their contracts settle. Retire each old path only after its replacement or retirement evidence is ready. Make a single coordinated cutover.

The planning inventory counted **65** PowerShell files across tracked and non-ignored new files. Recount at implementation. Check callers and generated content as well as extensions.

| Current location | Required disposition |
| --- | --- |
| Root (4) and `src/` (10) | Replace candidate assembly and file operations with B–D. Move review decisions, exchange validation, blocker history and pilot fixture creation to testable C# where still needed. Remove the parallel script installer and wrappers. |
| `tools/` (8) | Move pin, quality, inventory and archive checks to C# and reviewed data. Replace the three installed engineering scripts with passive guidance and maintain deterministic review contract checks for Praxis development. |
| `tests/` (14) and C# launch sites | Port durable behaviours to xUnit. Replace `QualityTests.cs` shell calls and `LifecycleTests.cs` generated recovery scripts. Use a disposable .NET test process for real interruption. Run supported clients via non-PowerShell entry points. Remove obsolete format tests only after mapping the guarantees they protected. |
| `experiments/` (21) and `kits/` (6) | Preserve immutable snapshots and historical evidence separately with verified identities before retiring their scripts from the working distribution and maintained tree. Keep the relevant positive and negative pilot and Submission cases as offline C# fixtures. Never rewrite historical bytes to make a scan pass. |
| [Windows setup](../../../installer/setup/) (2) | Replace build and setup-test scripts with a release-only MSBuild target invoking .NET publish and Inno Setup directly, plus isolated C# package tests. Retain the current per-user x64 setup, notices, ownership checks and uninstall protections. |

1. Preserve [Plan 005 quality coverage](../../../docs/Code-Quality.md). Measure the entire maintained tree including new files, reconcile compiler and XAML inputs, verify per-file analyser settings, package and assembly references, dead code and indirect entry points. Retain negative controls for disabled rules, missing settings and unapproved dependencies. Retire PowerShell analysis when its inputs are gone.
2. Keep configurable CA1502 threshold 25 **advisory**. The implementing and reviewing agents weigh extraction against total complexity and investigate consequential paths below threshold. Retain the 50-token clone detector and manually trace duplicated knowledge and intentional boundary checks. Resolve defects now and document justified retention with evidence. A failed measurement stays incomplete.
3. Align Manager and setup versions at 1.6.0. Rebuild, freeze and verify the final passive seed and embedded copy. Prove a disposable development adoption, no-change repeat and exact reversal. With pin authority, switch the reviewed skills, shared files, declaration, lock, project instructions (then split between `.agents/project-profile.md` and [AGENTS.md](../../../AGENTS.md)) and verifier together. Verify the approved lock and bytes independently before using the new workflows. Check discovery in a fresh session. Retain the previous verified set for whole-set recovery.
4. Remove remaining shell files, build hooks, package resources, dependencies, solution entries, active instructions and hidden launch paths. Scan for script extensions, `pwsh`, Windows PowerShell, shell shims, generated scripts and `System.Management.Automation`. Include CI, examples, published output and embedded payloads. Keep dated evidence identifiable as history. No wrapper in another scripting language.

**Proof and exit** — Record a disposition for every inventory item and test obligation. On an isolated Windows image where both PowerShell editions are unavailable to the test process and children, run the commands below, inspect process evidence, install the package in isolation and exercise both integrations. Keep live checks subject to the desktop permissions in this plan. An unavailable client leaves that trial pending. A shell dependency, failed pin or missing regression blocks completion. Restore the reviewed pin set together if cutover fails. Never weaken the check to continue.

### G · Verify and document the complete release

**Entry** — A–F complete. Prepare these commands and tools during F. Use a clean export of the exact proposal, including tracked and new inputs, on Windows with Git, the .NET 10 SDK and Desktop Runtime, and Inno Setup 6 for packaging. The following are the **planned** post-conversion commands. `PackageManager` is a new target.

~~~text
dotnet restore Praxis.slnx
dotnet build Praxis.slnx -c Release --no-restore
dotnet test Praxis.slnx -c Release --no-build
dotnet msbuild installer/Praxis.Installer/Praxis.Installer.csproj -t:PackageManager -p:Configuration=Release
~~~

1. Make the ordinary offline test run cover the pin, quality, Manager, framework, retained pilot and Submission guarantees. Keep the measured inventory and reports fresh. Use focused tests during development. Run the entire applicable inventory on the integrated candidate because selection, file ownership, persistence, packaging and the verification machinery all change together. Test independent rebuilds and verify embedded, exported and installed identities.
2. Check that `Directory.Build.props` under `installer/`, assembly and setup versions, seed, notices, [solution](../../../Praxis.slnx) and sample receipts agree. Verify setup only after test hosts release package files. Exercise fresh installation, repair, same-format test upgrade, uninstall and reinstall. Preserve user libraries, profiles, settings, projects and recovery history. Carry forward the outstanding [Plan 004 desktop and documentation checks](004-praxis-manager.md#stage-6--verify-the-packaged-manager-and-document-it).
3. Update [README](../../../README.md), [Manager guide](../../../installer/README.md), shared-source and quality guides, [project quick start](../../../Praxis-Start.txt), contracts, handover and affected manuals and illustrations. Document authoring, library backup and restore, profile selection, local interfaces, handover, verification limitations, recovery and removal. Check links and installation examples against the actual package. Keep historical editions labelled and publication separate.

**Proof and exit** — Record source, framework, application and setup identities, clean logs, test counts and omissions, review evidence and manual results. Prove that a second machine can use an installed project without Manager or its library. Stop release on unexplained differences, incomplete required checks or unresolved blockers. No earlier trial counts as v1.6.0 acceptance.

## Review and recovery

Follow the [review policy](../../../.agents/framework/policy.md) and [repository instructions](../../../AGENTS.md). Arrange architecture review of the B–D ownership and dependency boundaries, code review of affected readers and failure paths, and UI review of E and setup interactions. Obtain a fresh independent decision on the integrated proposal. Default to **Focused** for bounded work and corrections. Record the source of a binding requirement or why the effect is unbounded before **Full**. This plan adds no automatic Full or exact-final Full rule. Automated test scope is independent.

Bind each verdict to the actual proposal, policy, run and evidence. Carry prior blockers and justified coverage forward across corrections. A simulation proves orchestration only. Record an unavailable independent review or missing live trial as pending. Implementation review, Windows acceptance and release approval are separate decisions.

**Recovery boundary** — Until acceptance, keep drafts and installations disposable. Retain A's protected baseline and stage evidence. Withdraw a failed candidate, restore only the identified authoring or development files from that baseline after checking for intervening edits, and rerun its matching verification. Never reset the working tree wholesale. For a partially applied project use the journal and D's ownership rules. Downgrade tests use two new-format fixtures. There is no conversion path to 1.5.0.

## Final user tests

Use a disposable Windows account with desktop and registration authority, x64 Desktop Runtime, the recorded setup, both supported clients, two empty Git projects and the delivered samples. Include a second isolated client environment with no Manager, library, PowerShell or Praxis-specific runtime. Use inert local providers with unique text and record their hashes. No customer data or paid prompts.

| Trial | Action | Expected result |
| --- | --- | --- |
| Windows installation | Install 1.6.0. Open it from Start, check Settings, repair and relaunch. Try keyboard navigation, scaled display and long paths. | One correctly registered Manager. Notices and release identities agree. No project changes on launch. |
| Library and profiles | Import a second same-format fixture, remove its original folder, restart and inspect one changed skill. Try a conflicting copy with the same version. | Both verified versions remain selectable. The changed support file is visible. The conflict preserves the original. |
| Minimal project | Apply example A to Codex. Inspect the preview, repeat and open a fresh client. | Only the chosen skill and required files appear. Links work. Repeating produces zero changes. |
| Customer project | Apply B to Claude Code. Break a required local declaration, preview and restore it manually. Revise the profile and update only B. | The missing contract blocks writes, then the update succeeds. A is unchanged. Local hashes match after manual restoration. |
| Independence | Close and uninstall Manager. Copy the projects alone to the second environment. Inspect skill discovery and follow guidance to a verification step. | Selected and local entries resolve offline from the project. Unavailable project tools are reported honestly. No call to Manager. |
| Recovery and cleanup | Reinstall, inspect the saved state, switch clients on A, roll back, then remove managed files from both projects. Uninstall Manager. | Owned state is reversible. Local files, unrelated instructions and history survive. Windows registration is removed. |

Retain logs and file comparisons, then discard only the disposable environments. Discovery proves availability. Behaviour of a customer's own instructions requires separate project evidence. A live client or registration check that cannot run stays open.

## Execution record and resume point

**Planning only · 25 December 2026.** No local plan template was present. This plan follows the installed [Implementation Plan skill](../../../.agents/skills/implementation-plan/SKILL.md). The existing pin verified 23 files and eight skills at `1.0.0-rc.1`. No implementation stage, desktop trial or release decision has been made.

**First executable step** — Once implementation is authorised, start A by verifying the current pin and capturing the actual working tree, candidate identities and PowerShell inventory before any code changes. Continue in order while prerequisites hold. At each exit append the revision, checks and evidence locations, failures and dispositions, remaining authority and next action here. Update [the handover](../../../Praxis-Handover.md) to point to the current entry.

**25 December 2026 · Later update · Manager and framework 1.6.2**

Ruben authorised repository cleanup, PowerShell retirement, replacement of the development set with the nine passive skills and an isolated live desktop check. This covers the relevant parts of A, F and G for the existing application. The original stages still describe work needed for the wider product design.

- Preserved source at `ee3dc51eb77dcc1cdd2d441bef9e49b93b175c2d`, the old approved skills, historical outputs and isolated lab under `D:\Visual Studio\.Praxis-Archive\ee3dc51`. All 65 script and data inputs are accounted for in the [verification record](../../../docs/Verification-1.6.2.md). The last disposable browser cache initially resisted removal. Ruben later confirmed removal, and the checkout check verified its absence and cleared the empty directories.
- Replaced the old tools and setup wrappers with C#, xUnit and MSBuild. Checked the selected kit, embedded bytes, 20-file development lock, all nine skills, native client discovery, recovery and isolated Windows setup. All 445 tests passed in the corrected clean export. Independent Focused review cleared CR-01 through CR-03. See the record for identities, quality findings and logs.
- Real Windows registration, Ruben’s installation trial and release approval remain open under [Plan 004](004-praxis-manager.md). The separate trial on an image without either shell remains open. No publication or merge was authorised.

**Resume** — For installation acceptance use [the current Manager guide](../../../docs/Manager.md). Before further feature work reconcile B–E with the current C# kit, engine and desktop workflows. The reusable library, user-defined profiles and project-owned providers still need design implementation and integrated verification. Reuse the current checks in F and G, preserving the approved checkout and earlier evidence. The earlier v2 assignment for Agent Teams was superseded by [Plan 010](010-praxis-v2.md).

### NuGet maintenance follow-up

**25 December 2026 · Completed.** Ruben authorised replacing deprecated xUnit v2 and checking the other NuGet dependencies. The solution remains on .NET 10. The full 445-case Release suite, clean Debug and Release quality checks, dependency audits and independent Focused review passed. The [verification record](../../../docs/Verification-1.6.2.md#nuget-maintenance) identifies the actual proposal and evidence. The existing installer and Windows acceptance status are unchanged.

### Framework drafts and versioned skill inventories

**25 December 2026 · Development build · Completed.** Ruben authorised the Manager workflow for drafting and saving framework versions. This covers the authoring and versioned inventory parts of B, the managed retirement behavior in D and the draft and release selection workflow in E. The draft keeps a verified source identity and stores module choices locally. Manager publishes the reviewed release under a new version and registers it for later selection. Bundled kits and protected repository sources use a separately selected writable library.

- The format 2 manifest supplies the version's skill folders and supporting Markdown. Projects record its inventory for ownership and recovery. Confirmed upgrades retire unchanged files owned by the earlier release, preserve project-owned companions and flag locally edited managed paths. A first installation preserves an existing local skill if its replacement is outside the chosen modules.
- Corrected proposal `59616CD0894C04504D2B502DB5902BB6054525F51FB3A3FEF6E9060E039CE64D` covers 206 inputs from `b8a28238e10c40ba5cd9099bcc997bc303d55eac` and the working edits. The clean Release build reported zero errors and 11 advisory complexity warnings. The 1.6.2 development pin (20 files and nine skills) and archived framework verified. Ten Focused tests passed, including the offscreen Manager workflow. All 477 discovered Release tests passed across three groups, with zero failed or skipped.
- Independent Focused re-review approved this exact proposal after verifying that module choices persist across resume and that first installation preserves local skills outside the selected modules. Focused scope covered the draft and workflow changes, including their installation and recovery contracts. The full automated suite covered the shared engine. Evidence is under `D:\Visual Studio\.Praxis-Archive\ee3dc51\Framework drafts b8a2823\Final verification`.

**Resume** — The [local Manager 1.8.0 package](004-praxis-manager.md#manager-180-local-release) includes the [draft workflow](../../../docs/Manager.md#edit-a-framework-in-manager). Interactive Windows acceptance remains open. Reusable profile authoring and project-owned providers remain outside this slice. Agent Teams remains separate.

### Framework 1.7.0 standards

**26 December 2026 · Verified.** Ruben authorised framework 1.7.0, selection for future Manager builds and a separate Manager update of Praxis’s own skills. The [standards reconciliation](../../../docs/Standards-Reconciliation.md) maps the 46 external standards files and Praxis baseline to the shipped rules. The four application comment policies are retained in full, including a mandatory `//` explanation per authored C# type declaration. Restored workflow routing and added headers to 91 declarations, including two ordinary interop structs. The Praxis source check covers 103 class, interface, enum and record declarations in the current solution. A reviewer still owns meaning, non-obvious public-method behaviour and inactive variants.

- **Source and integration.** Parent `61fbea0`. The [archived manifest](../../../kits/1.7.0/manifest.json) is `4524870A7B6AE539088559DB5CC3E79A30C9AC3A2945D79B8D157822D375149A`. Rebuilt with Praxis.Build, tested 1.6.2 upgrade, unchanged repeat and rollback for Codex, Claude Code and both with all modules in disposable projects, then froze and verified the kit. The 1.6.2 ownership baseline remains unchanged. Manager’s preview for this checkout updated managed files and the receipt only. Checked the resulting hashes, unchanged project and adoption IDs and the same requested WPF and durable-files modules. The pin trial verified 20 files and nine workflows. The package trial verified 1.7.0 for both clients. Manual sources and all eight rendered PDF pages reflect the new build selection.
- **Corrections.** Independent Focused framework review of `53FFCCB` identified applicability of product examples, platform defaults, local standards discovery and automated receipt scope. ST-1 through ST-4 resolved and independently accepted on the frozen manifest. Corrected the test cancellation token and a misplaced JournalKind header caught by the new Roslyn check. Independent integration review verified the archived kits and installed hashes. Follow-up review of the public-method comments on `EC124756` caught an overstatement about the draft mutex and a root-validation ambiguity. Both resolved on `BEADF12A8D863A6F3DCFEDEB3E685D36249E5CCEAA6FB5CE260E4F9516991A9A` and independently accepted. The review was Focused on the standards, release selection, comments, tests and affected consumers. Full automated coverage followed from the shared configuration and framework changes.
- **Evidence.** A clean Release build and all 481 discovered cases passed on `3D278A4372AA08B781B068B6D4BB1932AD7D1FDA06E3E61B1BBB3462D1158412` across three disjoint groups (151, 175, 155). Reconciled assembly, display names, multiplicity and unique IDs with discovery. No skips. Only comments changed in the implementation afterwards. Rebuilt the final 201 inputs and reran 19 focused cases including header controls, source inventory, packaged content, both layouts, repository upgrades and compatibility. All passed. Local inventories and TRX evidence are under `artifacts/quality/Release/standards-1.7.0/`. The 11 existing CA1502 signals remain advisory. No production control flow changed. The single 52-token production clone is the existing WPF window initialisation and work-area sizing. The remaining matches are in tests. No unrelated structural changes were made.

**Resume.** Future builds include 1.7.0. The previously built Manager 1.8.0 installer remains unchanged and can import the new manifest. No live desktop trial, other project adoption, setup rebuild, Windows registration, publication or merge was requested. Keep those decisions separate.

### Framework 1.7.1 skill audit

**26 December 2026 · Verified.** Ruben requested the independent audit of all nine skills, their supporting documents and earlier project bundles. He separately authorised freezing 1.7.1, selecting it for future Manager builds and updating the development checkout.

- The [audit](../../../docs/Skill-Audit-1.7.1.md) records 69 original skill, checklist and companion inputs, 11 project-owned templates and indexes, the Praxis baseline and the supporting standards. Three independent reviewers compared the instructions and checked the corrected package. Nine synthetic scenarios with controls passed. They exercised reasoning and guidance paths without taking live desktop or client acceptance as passed.
- Restored the mandatory final user test status where it applies, all 13 stage report fields, actionable planning and handoff requirements, local preservation before adoption, direct independent review, lifecycle ownership, documentation and precise manual UI verification. The local SDK choices, commands and policy restrictions remain with each project. No PowerShell or new runtime dependency was introduced.
- The [release manifest](../../../kits/1.7.1/manifest.json) is `822602963367F7912DDDD3B65D754245D9465CE98782E0DA3504B8B53FAC88F6`. All 25 entries, the reconstructed authors' files and both client projections verified. Fresh installation, 1.7.0 update, unchanged repeat, companion preservation and rollback passed with core and all modules, each client alone and both. All 100 distinct module selections passed the separate link inspection. The archived 1.7.0 and 1.6.2 identities still match.
- Manager applied the approved preview to Praxis itself. Verified 20 files, nine active skills and the original project and adoption IDs, tools and module requests against the 1.7.0 rollback record. The selected default and embedded package now match 1.7.1.
- Release build and all 482 cases passed, with 151, 176 and 155 in three groups. Verified the case multiset against discovery by assembly and display name, with zero skips and duplicate IDs. The verified 204-input list is `CE70AAD1BA9FD85F039B23626F92F1AA93C4A075ED213745F3779B79362ACBDB`. Evidence is in `artifacts/quality/Release/skill-audit-1.7.1/`. The existing complexity advisories remain.

**Resume.** Future Manager builds include 1.7.1. The existing installer can import the new manifest. Live Windows setup and release acceptance remain under [Plan 004](004-praxis-manager.md).

### Framework draft picker

**26 December 2026 · Verified in development.** Duplicate v1.8.0 menu labels came from saved full paths displayed by leaf name. A folder deleted in Explorer left its registration behind. The replacement uses one Resume draft item, a picker with full paths and availability, a Browse action, and explicit removal of a saved path or confirmed permanent draft deletion. The draft editor describes how Included with and Core workflows affect future installs.

- Focused review covered the bundle menu, picker, workspace persistence, draft marker and deletion boundaries, published release preservation and the WPF module binding. Parent `e558c60801914cd5c4960ae67bd201c8ccbccebb`. The first review found protected authoring and malformed marker gaps. The corrected proposal `69D1B4B5D60542BDC8CD4677B1801995E851C370AFCDA8BF5245BAAE26B799A7` resolved both and was independently accepted. The disposal path preserves linked and out-of-layout files and checks the selected root again after staging. A pre-delete refusal attempts to return the folder to its original path and reports a surviving staging location when necessary.
- Release build and 22 selected tests passed, including same-name and missing entries, malformed markers, cancellation and scoped deletion, protected authoring, replaced directories, junctions, settings, WPF bindings, published release preservation and full source measurement. Offscreen render and TRX evidence are in `artifacts/draft-picker/`. The user manual was regenerated and checked against the existing guide pages and new draft steps.

**Resume.** This is a Manager change for the next build. Live Windows verification remains separate. When authorised, use two disposable same-name drafts from different libraries. Delete one externally, verify the missing status and location-only removal, then cancel and confirm deletion of the other. Check the resulting list after restart, preserve a sibling published release, and use the new module choices to review a test version.

### Automatic draft preview

**26 December 2026 · Verified in development.** The draft editor reads files and shows the release changes on open. The preview updates when the version or skill assignment changes. Reload files refreshes edits made outside the open dialog. Save uses the latest valid preview and still rechecks its identity before publishing. The manual explains that optional modules provide their own guidance and can also supply specialist skills.

- Focused review covered open, reload, assignment, rapid version changes, close, and save-time revalidation. Initial review found that WPF could display a rejected module choice. Corrected the row reload and retained it through a failed read. Independent review accepted `6CCBAA9FC765A5E8312E587BC5237226BBBCFA18290EC18C07EC4EDB31DD14AA` against parent `e558c60801914cd5c4960ae67bd201c8ccbccebb`.
- Release build and all 22 selected tests passed. The offscreen scenario exercised auto-open, invalid and superseded version inputs, assignment, a locked marker and a failed reload, external edits, explicit reload, and saving the displayed version. The prior test still refuses saving when files change after preview. Evidence and the rendered draft are under `artifacts/draft-preview/`.

**Resume.** This is a Manager change for the next build. Use a disposable draft for interactive acceptance when authorised. Edit one file before opening, then edit another while open and use Reload files. Inspect the list, complete a valid version and save it from that preview.

### Individual project skills and complete standards

The project details now let the user choose individual skills. A fresh project starts with all skills checked. Existing projects start with the skills already installed that are available in the selected release. Apply installs the chosen skills and their supporting files, plus all shared standards in that release. A project can keep a locally owned skill by leaving its Praxis counterpart unselected during adoption.

The draft editor lists skills read from disk. Creating a version and choosing skills for a project are separate operations. Saved draft assignments and framework catalogue fields remain readable for existing release and history formats. Project verification settings remain project-owned. Existing module-based receipts remain readable and updates take effect through the reviewed transaction.

Verification covers both coding tool layouts, standards-only installation, retention of project-owned files, standby and interrupted-project selections, draft preview and rollback. The Focused independent review covers the file projection, receipt and history transitions, installed guidance and affected WPF workflows. Automated verification uses the complete Release suite because the file selection and receipt affect ordinary install, change and recovery.

- The independent Focused review accepted proposal `9BFA15CE09C2B96AC96CD4A2187193D28840952870EDB88004236D8E8F7D08A2` against parent `e558c60801914cd5c4960ae67bd201c8ccbccebb`. The updated guidance explains how an omitted related workflow affects its link and how a standards-only project's own instructions can direct the coding tool to the shared guidance.
- Release build and all 14 focused tests passed. The documented standards-only, local-skill, upgrade mapping, downgrade and rollback cases passed, as did the offscreen Manager scenario. Both manuals were rendered and the revised pages inspected. The development pin and bundled framework 1.7.1 passed verification. Evidence is under `artifacts/skill-selection/`.
- The complete Release run exercised 488 cases. It passed 485 and exposed three assertions for the retired module interface. All three corrected cases passed from the final reviewed snapshot. Application code was identical across the two runs. See `full-release.trx` and `legacy-regressions.trx`.

**Resume.** For interactive verification when authorised, use two disposable projects. Apply different sets of skills, inspect the shared standards and both selected and omitted entries, then reopen Manager and repeat the preview. Exercise a local replacement, rollback and a draft with an added and a retired skill. Review the saved kit by selecting it for either project.

### Remove external framework import

Manager’s bundle menu lists the included release, previously registered releases and releases saved from drafts. The user retired external framework import. Manager verifies a saved release against its recorded identity before selection. Saving a draft continues to verify the reviewed files and register the resulting release. The project pin, file ownership and history contracts continue to use their existing fingerprints.

Local registrations from prior Manager versions remain selectable and can be forgotten explicitly. There is no migration or deletion of workspace data as part of this change.

The independent Focused review accepted proposal `7BD6A54ADB3B2DB5B0310CFBCC6AF9274F214B7A1AD99BC5419480320417CE20` against `c0ec217c83324f71dfff56174e2dc183c27f454a`. The Release build and all 20 affected tests passed. The offscreen test confirmed the import action is gone and both pre-existing registrations and newly saved drafts remain usable. The updated administrator PDF was rendered and the revised pages inspected. The development pin and the archived 1.7.1 kit both verified.

A separate authoring rebuild check reported “Release version already used” on both the working tree and the unchanged parent. The earlier authoring edits differ from the frozen 1.7.1 contents. Evidence is under `artifacts/remove-framework-import/`. Framework publication remains a separate decision.

**Resume.** This change is verified in the development build. On a subsequent package candidate, check **Choose bundle** and verify that a saved draft can still be selected.

### Framework 1.7.2 local release

Ruben authorised freezing the current authoring files as 1.7.2. The release includes the nine skills and the three guidance documents edited on the parent revision. Only the version field changed in the authoring files during this release. The framework archive, Manager’s selected 1.7.1 kit and the 1.7.1 development installation are separate.

- Independent Focused review accepted source proposal `5BAEF3FA6BD18114C1B1043752D6B18E99C698776B29880AECE244EFF6E93DC3` against `c0ec217c83324f71dfff56174e2dc183c27f454a` and candidate manifest `9E1AA5D15A2ED77C936E319DC41865B6C5E585C92D6128EEC321F823519FA919`. All 26 files in [the frozen archive](../../../kits/1.7.2/) match the reviewed candidate. All four archived manifest identities and the development installation verified.
- The candidate passed disposable fresh installation, upgrade from 1.7.1, unchanged repeat, project-owned companion preservation and exact rollback for Codex, Claude Code and both together. The 26 focused Release tests passed. Packaging preparation now verifies the current authoring files against their frozen release and checks the selected bundle against its own approved archive entry. The 1.7.1 bundle verification passed. Evidence is under `artifacts/framework-1.7.2/`.

**Resume.** Framework 1.7.2 is available in the local archive. Select it for a future Manager build or for the development installation when separately authorised. Recheck the embedded kit and lifecycle before shipping a Manager installer with the new default.

### Manage frameworks

Ruben requested one Manager dialog for selecting the current framework, adding and removing available frameworks, creating drafts from available versions and saving a draft as a new version. The list identifies each release by version and optional alias. Adding an existing release checks its structure and local Markdown files and headings without verifying file digests at that step. Selecting it as current or using it to create a draft follows the existing bundle integrity contract. Removing a local entry leaves files and installed copies in place. The included release remains available and is the default on restart.

**Preflight.** Manager owns the workspace list and optional alias. Engine owns release validation and publishing. The first readers are the dialog and Manager's project scan. Preserve existing workspace entries, exact-identity checks, pending-choice confirmation, draft ownership and retry after a settings-write failure. Keep the existing engine and workspace save paths. The dialog owns WPF selection and progress only. Verify a duplicate or unavailable version, a failed publication, removal and re-add, restart and installed-project preservation. Use Focused review for the Manager workflow, persistence and existing publication boundary. Automated verification follows the affected suite and source-quality checks.

**Implementation.** The new dialog replaces the bundle menu. It reuses the draft picker and editor, keeps the version and alias after a failed save, and checks a new version before it can enter the framework list. Both manuals describe the workflow. Preserve independent review and live Windows acceptance as separate checks.

**Review history.** Independent Focused review of `212cce739f71bf00f4fdb66b585f6096491ea3045d776f0b1441c86384b66d56` found MF-01 (invalid input could escape UI error handling) and MF-02 (missing local Markdown anchors could pass). The correction reports malformed bundle entries and invalid UTF-8 as validation errors and checks local heading targets during listing and draft publication.

The Focused correction review of `296efa7b4ecffddff7fed0d1157908e456bfa242502fbbd2d905ee99fa308ada` resolved MF-01 and MF-02 and found MF-03 (a literal example in a code block could be mistaken for a broken link). The reviewer independently resolved MF-03 and accepted `139e9226fea3a7025c8e2ad7c4a7c712b8d5a5f9b17e6479c18a899d87fb5a2e` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. The final correction excludes code blocks and spans from the anchor check and exercises fenced, indented and inline examples alongside real broken links.

**Verification · 26 December 2026.** The 321-input proposal matched the built and reviewed files. Release built with the 11 existing complexity advisories. The development pin and bundled framework 1.7.2 verified. Both updated PDFs were rendered and compared with the build outputs. The normal Windows permissions retry completed all 495 discovered Release cases across five groups (127, 108, 122, 137 and one offscreen WPF case), with zero failures or skips in 368 seconds. Assembly, display names, multiplicity and test IDs reconciled. The earlier sandboxed attempt reported permission changes on disposable project files and was stopped. Evidence and the rendered dialog are under `artifacts/manage-frameworks/`.

**Final user trial.** On an authorised disposable Windows instance, open **Manage frameworks** and check that the included version is current. Add a local release with an alias, select it, create a draft, then add the draft as a newer version without an alias. Remove the current local entry and confirm Manager returns to the included release and keeps the release folder. Add the same local release again and verify its version is selectable. Try a draft with a missing referenced file and confirm the draft stays open and the version is absent from the list. Record Manager and framework versions, observed results and any failures before release acceptance.

**Resume.** The development change is ready for that live Windows trial when authorised. Installer packaging and release acceptance remain separate under [Plan 004](004-praxis-manager.md).

### Preserve local changes and pending choices

The user authorised comparison, preservation and explicit resolution of local changes, preservation of pending Manager selections, a single framework listing check and opening selected content in Explorer.

**Preflight.** Manager owns the interaction and pending choices. The engine owns conflict eligibility and the journal. Keep the existing release checks and pinned history evidence. Bind replacement to the observed bytes and refreshed preview. Before replacing reviewed local content, save a user-accessible copy. Preserve the observed bytes in interrupted recovery and the pinned bytes in rollback history. For conflicts without a safe automated replacement, provide inspection and preservation controls. For project choices, retain the previous selection until it can be validated or explicitly reapplied. Focused review covers these changes and the affected archive readers. Verify disposable project updates, rollback, recovery, stale decisions and the framework and draft selectors.

The user limited the new interaction to Review before an ordinary project operation. Interrupted-operation handling keeps its existing UI. On six disposable projects with 21 file decisions each, Apply took 296–343 ms, measured from entry to return with the preview prepared in advance.

Initial independent Focused review of `f6bc824b257f32ab44dd30412afdc4e35150f0c5ec097d1ead7b2fced0adfd92` found PR-01 (a successful apply could put an already-applied selection on hold) and PR-02 (edited files made the rollback preview unreachable). The correction consumes completed selections before rescan and enables a read-only rollback preview when matching history exists.

The independent reviewer resolved both findings on `5fc195d6d4e381036df3460fd13ca6936545fd0516e71cdc5aca73158d4998e5` and accepted the final 324-input proposal `a517e7fd518420552734286ab2cdf0b9fc6272cc4c29e87f2bcde4443e9752d9` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. The latter changes only the offscreen test assertions for the combined choice messages.

**Verification · 26 December 2026.** Release built, the 1.7.2 development pin and kit verified, and the two updated PDFs were rendered and inspected. Four groups passed 496 cases with the final production code. The revised offscreen Manager scenario passed from the final reviewed export. Reconciled all 497 discovered cases by assembly, display name, multiplicity and test ID. Reports and inventory are under `artifacts/manage-frameworks/preservation-tests/`.

**Post-completion user test: mandatory.** On an authorised disposable Windows instance, launch the development Manager with `--temporary-session`. Install Praxis in a test project, edit one managed skill, and compare the files in **Review changes**. Keep the local file and confirm the project is skipped. Rescan with pending choices, then back up the edit outside the project, apply the replacement and confirm the copy is readable. Open a selected framework and draft from their lists in Explorer. Record the observed results and clean up the disposable project and backup after acceptance.

**Resume.** Live Windows acceptance is pending. Installer packaging and release acceptance remain separate under [Plan 004](004-praxis-manager.md).

### Framework 1.7.3 test selection

Ruben asked to put the revised test-scope rule in the shared framework. The release guidance treats proven version metadata edits independently of substantive changes, including in a mixed change. Check the version on the affected outputs and exercise any affected version-dependent behaviour. Select other tests by changed behaviour, affected consumers and binding project checks. Reuse earlier results when comparison establishes that they still apply.

**Focused verification.** The independent review approved proposal `1768ce8505f9441bdf3d3059851425c144404e3714017c338ff4afb8edb9f330` against parent `b7e168c23c8b1c030355914d3474a5b5a33dd3c7` and manifest `11D99CC417828651CB4F482B8611D1190B026916C437437E4BA83B73D32011B4`. The [frozen kit](../../../kits/1.7.3/manifest.json) matches all 26 candidate files. The archive index adds 1.7.3 and retains the prior identities. All 7 targeted repository, packaging and source-quality tests passed. Disposable trials passed fresh installation, upgrade from 1.7.2, unchanged repeat, companion preservation and exact rollback for Codex, Claude Code and both together. Evidence is under `artifacts/framework-1.7.3/`.

**Resume.** Select the 1.7.3 manifest through **Manage frameworks → Add existing release** to try it in Manager. Manager 1.8.9 and the separately approved development pin use 1.7.2. Select a new bundled or development version with separate approval.

### Review edited local releases before selecting them

Ruben requested that **Use as current** list the changed files and offer to accept the edits as a new verified framework version. The engine checks the saved manifest identity and copies the declared files into a separate draft after the user agrees to review them. The draft identifies excluded unlisted files. The existing editor validates links and previews the file decisions. **Add and use framework** saves and registers the reviewed release under a newer version and opens it through the ordinary verification path before selecting it.

**Preflight.** Manager owns the dialog, destination selection and confirmation. The engine owns the source identity, draft snapshot and release verification. Test that declining leaves the active framework and saved entries alone. Exercise stale edits, missing files, unlisted backups, changed metadata and successful adoption under a distinct version. Keep wider project installation and Windows registration separate.

**Local release preparation.** Built the edited 1.7.4 guidance and UI-review skill as a standalone 1.7.5 package at `artifacts/local-frameworks/1.7.5/manifest.json`. Its manifest identity is `1A215A7CCC8E8337D28993012438EE1FCBFC5D8F44600B49C5FC0AC29C494608`. Independent review matched all 25 assets and verified the two edited files byte for byte. The two editor backups stayed in the source folders. Manager 1.8.8's actual listing and registration-opening code rejected the edited original and accepted the new local kit.

**Focused review.** Proposal `3b77bab113774dc11fb2b1f883e72c22ade9cc8bcb468760c30270593bd5588a` was blocked on ED-01 because Manager disabled the action for an already-current release. The correction lets any local release be rechecked and distinguishes successful handling from a failed check. The independent reviewer resolved ED-01 and accepted the 380-file proposal `a32f4e0b63ac1a2bc566dd9a13578a76700207483153c5a756bb9b1d2a172128` on parent `308797a1d632d351e6596770ced7f858af50f1a4`. Its coverage included the first implementation captured in that intervening commit.

**Verification.** The corrected isolated Release build completed with 13 existing complexity advisories and passed 24 affected draft, release, offscreen and source quality tests with no skips. The offscreen check selected a local release, edited it while current, declined the first offer and then reviewed and selected the new version. Engine tests cover missing files, changed metadata, stale edits and backups. All built and working inputs matched the reviewed proposal before this evidence entry. The 1.7.2 development pin and indexed kit verified. Evidence is under `artifacts/edited-framework-selection/`.

**Resume.** For live Windows verification, start a development build with a disposable framework library. Register a local release, edit two Markdown files and choose **Use as current**. Confirm that the warning names both files and declining leaves the original selection. Repeat, save through **Add and use framework** and confirm the new version displays as current. This is separate from applying the framework to a project and from installer packaging.

**Runnable trial build.** The installed executable matched the earlier 1.8.9 setup payload byte for byte. It predates the new review flow. The standalone executable at `artifacts/manager-review-preview/app/Praxis.Manager.exe` uses commit `9427b648814ab10dc9ff7885b07373189eff52dd` and also displays 1.8.9. Its binaries match the isolated Release build, which passed all 24 focused tests with no skips. Reading the registered 1.7.4 source found the two changed UI files and the two unlisted backups. Its draft saved a 1.7.5 release in a disposable library and passed ordinary selection checks. The original source was checked for byte equality afterward. The next live check starts from the standalone executable. Installer packaging remains separate.
