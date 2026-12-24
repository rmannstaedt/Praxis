# 004 · Praxis Manager

**24 December 2026 · Stage 0 self-adoption passed · Baseline reviews complete with open findings · Manager implementation pending**

Install Praxis Manager once on Windows. Open it to see which code projects use Praxis, which version and integration each uses, and what would change if you moved one of them to another coding environment. Each project can keep working when Manager is closed or removed.

**Starting point.** Ruben confirmed that there are no actual Praxis installations. The first Manager release establishes the compatibility baseline. We can replace the prototype's layouts, locks, manifests and journals. Compatibility with alpha and RC1 packages, installations and archives is out of scope. The isolated trials in [Plan 003](003-praxis-shared-framework.md) remain useful evidence of behaviours worth retaining. A real project's existing skills, instructions and controls still need full protection.

This plan covers Windows setup, the desktop application and project lifecycle management. It defines what a later Agent Teams phase will need from Manager. Ruben authorised self-adoption and reviews in Praxis itself. Other projects, Manager implementation and release decisions remain separate.

| Stage | What the stage proves |
| --- | --- |
| 0 · Praxis self-adoption | Praxis can use a fixed release of its own eight skills while the next version changes. |
| 1 · Installation contract | One project can support several integrations without duplicating its framework. |
| 2 · Windows setup | Installing or removing Manager leaves every project intact. |
| 3 · Project inventory | Discovery explains the evidence for each project, including uncertainty. |
| 4 · Project lifecycle | After several version changes, one uninstall restores the original project guidance. |
| 5 · Integration moves | A project can switch between Codex and Claude Code without losing its rules. |
| 6 · Packaged verification | The installed application delivers these outcomes on disposable projects. |

## A complete user journey

1. Install Manager from Windows setup. On first launch choose workspace folders. Manager remembers them, scans automatically on startup and offers **Rescan**. Use **Add project** to point directly at a project root, even inside a larger repository.
2. Select a project to see its full path, project type, detected guidance, active Praxis integration, installed framework version, available compatible releases and recovery status. A checkbox selects it for a batch. Opening details alone never includes it in an operation.
3. Preview first adoption for Codex. See the existing engineering skills to archive, instructions to preserve and files Praxis will own. Confirm once. Reopen the project in a fresh session and verify which guidance is active.
4. Upgrade the project, deliberately select an older compatible release, then move that installation to Claude Code. Each preview identifies the version, integration and file changes. **Roll back** reverses the most recent change. **Uninstall Praxis** restores the pre-adoption state in one reviewed operation, even after several changes.
5. Update or remove the Windows application. The selected project keeps its pinned guidance and its rollback archive. Reinstall Manager, add the folder and rediscover the actual state from disk.

## Product boundaries

| Owner | Responsibility | Stored state |
| --- | --- | --- |
| Windows setup | Install, upgrade, repair and remove the Manager application and its shortcuts. Check runtime requirements and distribute notices. | Application binaries and Windows registration. Setup never scans or edits projects. |
| Manager | Remember workspaces, manually added roots, scan preferences and trusted local releases. Coordinate user decisions. | Per-user data outside project trees. Rebuildable inventory, with an explicit last-scan time. |
| Project | Define its modules, standards, verification command, approval policy, custom agents and local guidance. | Project-owned files under version control. Preserve their authority throughout every operation. |
| Praxis framework | Supply shared workflows, selected modules, policy and the project's pinned copy. | Portable managed content and a versioned lock in the checkout. A clean clone can use that copy offline. |
| Integration | Describe how one coding environment discovers skills, enters the shared guidance and expresses its capabilities. | Versioned adapter definition and the exact managed entry points it produces. |
| Transaction engine | Plan, validate, apply, undo and recover changes for one working copy. | Private, verified history outside Git, including displaced originals, before and after images and pending operations. |

Keep the existing C# engine and WPF application as the starting point. Give Manager, framework releases and integration definitions independent versions. A Manager update must never upgrade a project's framework implicitly. Keep adapter definitions declarative. Manager owns the code that interprets them. Start with a bundled release and explicitly imported local kits. Verify provenance separately from manifest integrity. Record the trusted origin, version, digest and compatible contracts. Reject altered, incomplete, untrusted or conflicting packages before planning writes.

### What the project list can establish

The **Detected** column reports evidence in the checkout. The **Praxis** column reports the validated installation. The details pane names the evidence, its location and any uncertainty.

| Observation | Display or action |
| --- | --- |
| A shared instruction file such as `AGENTS.md` alone | Shared guidance. Leave the environment and model unconfirmed. |
| Tool-specific configuration for Codex, Claude Code or another recognised tool | List each detected environment and its markers. Distinguish detection from support for managed changes. |
| Several environments, one managed integration | Show them all and identify the active Praxis integration separately. Preserve the others. |
| No matching evidence | Allow manual selection of a supported integration. |
| Missing, inconsistent or unfamiliar installation data | Distinguish a clean project from an uncertain installation. Explain the conflict and block unsafe writes. |
| Unavailable folder or incomplete scan | Retain the saved project with its last observation clearly marked stale. Revalidate before any operation. |

Show the coding environment, provider and model family separately. For example, show **Codex** as the integration and **OpenAI** as the provider when supported by the evidence. Report the configured model and its source when available. Otherwise show **Unknown**. An instruction file cannot identify a live session's model. Scan known paths and allowlisted fields only. Never run project code, load project plug-ins, inspect credentials or contact an AI service during discovery.

## Design for Agent Teams now

**Design test.** A future project should be able to use Codex for implementation and Claude Code for investigation while keeping one framework version, one set of project rules and a separately authorised independent reviewer. Adding that capability should require neither a new project identity nor a second copy of the framework.

- **Identity.** Give the project a stable portable identity when adopted. Distinguish each local checkout or worktree, its current revision and its installation history. Two clones can share project identity while retaining separate pins and recovery records. Neither a folder name nor a path alone proves continuity. A replaced directory, moved checkout or branch switch requires fresh inspection.
- **Integrations.** Represent installed integrations as a collection with stable identifiers, adapter versions, capabilities and owned files. The first UI manages one active integration per project. Express that limit in the operation policy. Model a move as a change of binding while retaining project identity. Keep provider and model preferences independently selectable in the future.
- **Ownership.** Store shared files once. Record each adapter's entry points and the consumers of shared paths. An integration may retire only its own routes and files with no remaining owners. Keep project-created agent definitions, companion files and unrelated skills outside that inventory.
- **Future roles.** A later team definition can refer to a project, a role, an eligible integration, model requirements and effective permissions. Capture capability requirements separately from advertised and actually verified capabilities. A missing capability must be visible. Never silently substitute a different provider. A role label cannot prove isolation.
- **Coordination and review.** Keep future assignments, messages, participants, budgets, attempts and reports in a separate versioned record. Link that record to the project, checkout, plan, framework, integration, proposal, policy, evidence and individual review runs. A team report can raise a finding. Only the authorised independent review process can issue an acceptance decision. Ruben retains product and release authority.

Prove the design in Stage 1 with an inert test fixture containing two integration descriptors sharing a framework file. Use two test consumers to resolve different integrations by ID. Save and reload the data, remove one integration in memory and verify the other still resolves its shared files. Reject an unknown required capability and a second activation under the initial single-integration policy. The fixture contains no agents, team files, model calls or live assignments.

**Deferred to a later plan.** Leave the Teams tab, role editor, provider sessions, coordination database, messaging, scheduling and execution for a separate decision. Preserve the [review policy](../../../framework/payload/framework/policy.md) and [review exchange](../../../framework/payload/framework/review.schema.json).

A future experiment must map the [Submission experiment](../../../experiments/Submission/Run-Review.ps1) contract to the installed one explicitly. Start with an isolated comparison of an equally resourced solo investigation, independent reports and a bounded challenge. Measure missed defects, false alarms, evidence, cost and intervention before investing in coordination.

## Project operations

| Action | Result after confirmation | Condition to demonstrate |
| --- | --- | --- |
| Install or adopt | Pin the chosen framework and integration. Archive displaced engineering skills outside discovery and activate the new routes. | Prove previous engineering entries are inactive. Preserve unrelated skills, references, project standards, verification controls, hooks and licences. |
| Upgrade or change modules | Apply a compatible newer release or selected module change. Save the previous pin and contents. | Honour the project declaration. Require explicit retirement of obsolete owned files. Repeating an identical operation writes nothing. |
| Downgrade | Install a selected older compatible release, including one never installed here. | Validate the reverse transition, modules and adapter support. Record a new change that can itself be rolled back. |
| Move integration | Preserve the framework version and project rules. Prepare the destination, validate its routes, then retire superseded Praxis entry points. | Preview both sides together. Block a collision, duplicate activation, missing equivalent control or unsupported destination. Undo restores the original binding and routes. |
| Roll back | Restore the exact preceding installation, including version, modules, adapter and guidance. Rolling back first adoption restores the originals. | Follow the recorded change chain independently of version order. Permit successive rollbacks while valid prior history exists. |
| Uninstall Praxis | Restore displaced files at their original paths and remove owned additions in one operation. End the adoption history for that installation. | Validate the complete chain and final destinations before writing. Retain the pre-uninstall state for recovery. A later adoption starts a fresh chain. |
| Recover | Restore the state immediately before an interrupted operation. | Show the actual destination, including when undo or uninstall was interrupted. Verify completion after a process restart. |

**Missing history.** A new clone can contain a valid pin without the originating machine's private archive. Show exactly which actions remain possible. Block a promised restoration if its originals cannot be verified. Offer to locate and verify the matching archive. If it is unavailable, explain what must be reconciled manually. Never represent deletion of managed files as a complete restoration.

**Shared instructions.** Preserve unowned content in files such as `AGENTS.md` and `CLAUDE.md`. Track the precise managed section, its original context and the changes made on adoption. Preserve unrelated later edits when their boundaries are provable. Otherwise surface a conflict. Treat an unrecognised prototype file as existing local work. No automatic import, cleanup or silent overwrite.

**One transaction per working copy**

1. Preview the exact root, current and target pins, integration versions, module selection, declaration, affected paths, history and conflicts. Bind confirmation to that preview. Cancelling leaves the project untouched.
2. Acquire the writer lock and recheck all inputs, including changed files, on-disk identity, nested project boundaries and package bytes. A stale preview requires a fresh decision.
3. Stage and verify replacements. Persist recovery information before changing project files. Check each destination again, publish or remove the installation lock last and verify the resulting state.
4. Preserve concurrent edits. On failure restore verified originals or leave an explicit recoverable pending operation. A pending operation takes precedence over new changes.

## Implementation stages

Each stage builds on the preceding evidence. Keep implementation and tests in Praxis and disposable targets. Source applications remain read-only. Use synthetic compatible bundles for multi-version tests. Keep prototype fixtures outside live skill discovery paths.

### Stage 0 · Praxis self-adoption and baseline reviews

1. Keep the installer exclusion for the framework source and keep global skills unchanged. Check the MIT RC1 manifest and packaged engine against the recorded trial. Preview adoption with WPF and durable files in a disposable consumer. Check every destination in Praxis and preserve existing guidance, project controls and local work.
2. Bring the verified consumer's files and lock into version control as independent copies. Add a project declaration, profile and local verification adapter. Route work through the pinned skills. Keep development sources, fixtures and historical experiments outside discovery. Make replacement of the development pin an explicit reviewed change, independent of rebuilding a kit.
3. Check all eight skill identities, module dependencies, managed hashes, verification tools and discovery in a fresh session. Test repeat preview, rollback and deliberate source divergence in isolation. Record how to undo this special adoption without removing unrelated work.
4. After those checks, run the installed architecture and code review workflows against the current solution. The requested solution-wide baseline calls for **Full** coverage of each discipline under the [installed review policy](../../framework/policy.md#scope). These are diagnostic audits. Review the bounded adoption change independently as **Focused** implementation work. Choose suites separately. Record the tree, results, findings by consequence and outstanding evidence.

**Exit evidence.** A verified project pin, usable local workflows, reproducible checks, independent adoption review and both solution reports. Preserve open findings for explicit disposition before the affected Manager work. This development pin places no RC1 migration requirement on Manager.

### Stage 1 · Define the new installation contract

- Trace the current [bundle builder](../../../src/Bundle.ps1), [installer contract](../../../framework/installer.json), [bundle reader](../../../installer/Praxis.Engine/Bundle.cs), [planner](../../../installer/Praxis.Engine/Planning.cs) and [journal](../../../installer/Praxis.Engine/Transactions.cs). Record which behaviours to preserve and which prototype assumptions to retire.
- Specify the portable project identity, framework and adapter manifests, path ownership, lock, local checkout identity and transaction history. Prefer one provider-neutral framework directory with small environment-specific entry points. Check every relative link, module rule, companion lookup and verification adapter against the proposed layout.
- Version the history format independently of the framework. Record operation kind and predecessor explicitly, including same-version moves and downgrades. Define how to bind private history to a checkout, reattach a moved archive safely and reject stale or circular history. Keep transaction files outside every managed worktree on a suitable volume.
- Replace tests devoted solely to old formats with equivalent behavioural tests for the new contract. Keep coverage for lost history, archive eligibility, nested repositories, interrupted operations and edits made after preview.

**Exit evidence.** A documented layout and ownership matrix, deterministic package and lock examples, the two-integration design test, a clean single-integration checkout and refusal tests for ambiguous ownership, unknown contracts and stale identity. Review the design against the first adoption, move and uninstall journeys before building the UI around it.

### Stage 2 · Build the Windows application and setup

- Evolve [the WPF application](../../../installer/Praxis.Installer/MainWindow.xaml.cs) into Praxis Manager. Use the existing Windows x64 and .NET 10 foundation. Provide a separately built Windows setup package, a Start menu entry and removal through Windows settings. Prefer per-user installation. Document runtime requirements and include all distribution notices.
- Separate UI state and local preferences from the engine. Save workspace choices atomically. Handle missing or invalid settings with visible recovery options. Keep setup and application startup independent of the source checkout.

**Exit evidence.** On a disposable Windows profile, install, launch, upgrade, repair, remove and reinstall Manager. Compare project and history contents before and after. Demonstrate that setup works with zero projects and that an application upgrade leaves two differently pinned Stage 1 fixtures intact.

### Stage 3 · Discover projects and explain their state

- Extend [project discovery](../../../installer/Praxis.Engine/Projects.cs) with remembered scan roots, startup scanning, cancellation, manual addition, removal from the list and clear reports of skipped locations. Keep scan folders and explicit project roots distinct. Allow an explicitly chosen nested or unrecognised root after validation.
- Cover Git worktrees, Visual Studio solutions and projects, Node, Python and Rust markers. Retain exclusions for build output, dependencies, links, the framework source and test labs. Deduplicate overlapping scans by working copy. Keep distinct checkouts visible.
- Implement evidence-based detection for Codex and Claude Code, with a way to register additional detectors. Show all matches, the managed integration, pin, available compatible versions, conflicts and recovery state. Separate inspection from planning an update to the currently bundled release.

**Exit evidence.** Restart and rescan a mixed workspace with duplicate names, spaces, nested projects, multiple guidance formats, inaccessible folders, an unavailable drive and explicit roots outside the scan. Verify stable selection, correct version reporting and zero project writes. Removing a list entry has no uninstall effect.

### Stage 4 · Manage the full lifecycle for one integration

- Deliver the Codex integration first. Extend [adoption](../../../installer/Praxis.Engine/LegacySkills.cs), planning, release selection, history and recovery together. Implement every action in the operations table except moving between environments. Use declared skill identities and ownership evidence to match existing workflows across supported folders. Flag ambiguous matches for resolution before changing anything.
- Keep the familiar checklist, project details, module selection, review window and result report. Support one, several or all eligible projects for installation, upgrade and rollback. Show hidden selections, reasons for skipped projects and the target of every change. Apply each project independently. Keep downgrades, moves and uninstall individual in this first design.

**Exit evidence.** Use disposable releases A, B and C in ascending order. Adopt A over mixed legacy paths, upgrade to C, downgrade to previously unused B and roll back to C. Restart and uninstall directly to the original project. Compare file hashes, guidance, active skill discovery and unrelated controls. Repeat with a module change, two independent checkouts, a stale preview and one failing member of a batch. Inject interruption at each write boundary and prove recovery from a fresh process.

### Stage 5 · Move between coding environments

- Add the Claude Code integration. For both integrations record the client version, supported entry points, precedence, shared guidance behaviour and limits. Verify the supported clients against disposable projects before advertising support. Treat the choice of tool separately from credentials, conversation history and provider subscriptions.
- Keep projects with mixed guidance usable. Preview the specific routes that will be created, retained and retired. Stage the destination before retiring the source. Validate both the new discovery path and the absence of stale Praxis activation. Explain when a fresh client session is needed.

**Exit evidence.** Move Codex → Claude Code → Codex, including a project with existing instructions for both. Repeat the Stage 4 adoption, upgrade and downgrade sequence, move B to Claude Code and uninstall. Compare the restored files with the original pre-adoption baseline. Verify the same engineering rules and project commands at each destination. In separate trials, roll back a move and interrupt another. Test an unsupported tool, a destination collision and a shared instruction that cannot safely be reassigned. Record file-level results separately from observed client behaviour. If a client is unavailable, mark its support unverified. A simulated client proves only the adapter logic.

### Stage 6 · Verify the packaged Manager and document it

- Exercise the installed application on the live Windows desktop with disposable projects. Cover keyboard access, scaling, long paths, project selection, all individual operations, mixed batches, conflicts and recovery after restart. Compare on-screen previews and results with the actual files and active routes.
- Update the installer guide, README and affected publications for the new product. Document the first supported versions, setup, scan scope, trusted kit import, project handoff, archive backup, recovery limits and the difference between removing Manager and uninstalling Praxis from a project.
- Record package identities, test inventories, unresolved limitations and the independent review outcome for the actual candidate. Keep application adoption, pilot closure, tagging and public release as explicit decisions.

**Exit evidence.** A reproducible setup package, verified notices, desktop and recovery evidence, working documentation links, and a fresh independent decision covering the changed behaviour and every earlier blocker. Record any unmet obligation as pending.

## Verification and handover

Use the [project adapter](../../../tools/project/Verify-Praxis.ps1) from the repository root. Start with `pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite Pin`. Use the [suite map](../../project-profile.md#verification) for focused iteration. Omit the suite for all offline checks, including the following entry points. Select tests independently of review scope.

~~~powershell
dotnet test Praxis.slnx -c Release
pwsh -NoProfile -File ./tests/DevelopmentPin.ps1
pwsh -NoProfile -File ./tests/Compatibility.ps1
pwsh -NoProfile -File ./tests/Candidate.ps1
pwsh -NoProfile -File ./tests/Run.ps1
pwsh -NoProfile -File ./experiments/Submission/Test-Example.ps1
~~~

Run the relevant engine and WPF cases for each change. Exercise the framework and candidate suites when changing the catalogue, payload, contracts or builder. Use the pilot and Submission checks for changes affecting shared review decisions or evidence. At the packaged milestone, account for the complete applicable inventory and separately record desktop and client checks. A skipped mandatory check stays open.

Follow [the Praxis review contract](../../../AGENTS.md#review-contract). Default to **Focused** for bounded implementation and corrections. Record the binding requirement or unbounded consequence before automatic **Full** review. Trace changes through unchanged readers. Bind independent decisions to the exact proposal, policy and verification evidence. Carry earlier blockers forward until each has an evidenced disposition. An unavailable reviewer, timeout or simulation leaves independent acceptance pending.

For each stage record the proposal, files and contracts changed, observed checks, omissions, review findings and dispositions, then the precise next action. Keep local evidence private and link concise results here.

**Draft checkpoint · 24 December 2026.** Inspected the current solution, installer, framework, transaction code and Agent Teams proposal. Verified the 13 links in this plan, five test entry paths, six stage checks, the handover link and 113 solution paths. The .NET CLI listed all three projects. These were documentation checks. Implementation and product testing have yet to begin.

## Stage 0 execution record

**24 December 2026.** Started from `c90b101` plus the uncommitted plan, solution entry and handover pointer. The source remains excluded from the installer. Checked the Windows package and embedded libraries against the MIT trial. The approved manifest is `4BE7BD8316F76A783A72F501C030D10AB79124CD036C321B140E6CD2208F6831`.

The clean consumer preview proposed 23 managed files and a lock. All destinations were vacant here. Repeated adoption proposed zero changes. Rollback in the disposable consumer preserved its guidance, declaration and adapter. Reinstallation reproduced the exact lock. Copied ordinary files into Praxis, kept the source and fixtures separate and added the [project profile](../../project-profile.md), declaration, adapter, regression checks, routing, line endings and solution entries. The source checkout uses a reviewed file change for rollback. Its installer history stays empty.

The initial preview correctly required a local adapter. After adding it, a fresh Codex `skills/list` query reported all eight skills enabled at repository scope with no errors. The sandbox blocked the first .NET CLI invocation during registry access. A permitted rerun of the adapter passed all offline suites. The project pin gates verification, so we selected the entire offline inventory for both the adoption and the subsequent solution reviews. No desktop session, application rollout, tag or release is part of this stage.

### Verification and decisions

The [development lock](../../framework.lock.json) is a version and file inventory. Its SHA-256 is `5C920BC67787862E4F34A36E00C2FB8B457AE8F536878346398D28FF14C7DB11`. It allows ordinary edits and makes unintended changes detectable. The separate installed copies remain usable while development changes the source.

The final implementation export contained 172 files. The reviewed parent and proposed Git tree were `c90b101c2b80eb6dcdf8833d46c35221e2743b9f` and `2e09386c4c56fa9cd76c9b33fed5b39443993126`. The review reports, updated status, solution pointers and a correction to the policy link in this record follow that export. The source and installed policies had identical content at review time.

On Windows, PowerShell 7.7.0, Git 2.54.0.windows.1 and SDK 11.0.101, ran `pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite All` in the clean export. The .NET 10 Windows tests passed 55 of 55, including offscreen WPF. Six development pin checks, 76 compatibility checks and 104 pilot checks passed. Candidate verification reproduced two builds and one rebuild, with 14 expected refusals. Submission passed 11 original and 17 corrected checks, reproduced the two expected original failures and refused both altered evidence cases.

| Run | Scope and purpose | Result |
| --- | --- | --- |
| `004-0-adoption-1` | Independent Focused implementation review | **Pass.** The fresh read-only reviewer verified the export, pin, discovery, isolation, checks and rollback boundary. The reviewer used the supplied test evidence. |
| `004-0-architecture-1` | [Full architecture diagnostic](../../../docs/reviews/004-architecture.md) | **Block.** A1 and A2 remain open. |
| `004-0-code-1` | [Full code diagnostic](../../../docs/reviews/004-code.md) | **Block.** C1 and C2 remain open. C3 records an additional usability issue. A1 and A2 are counted once. |

The installed `Test-PraxisExchange` validator confirmed all three exchanges against the export and suite inventory. Local evidence is under `artifacts/self-adoption-004/`. The `review1` directory holds the proposal, diff, file digests, clean verification log, review exchanges and the five supplementary observations. Diagnostics are separate from adoption and confer no release authority. No installer fixes were included.

**Resume point.** Stage 1 awaits authorisation. Begin with the ownership matrix and explicit tests for checkout replacement (A1) and history placement (A2). Cover package readability (C1) when defining accepted versions. Require confirmation to reflect the current declaration (C2) and distinguish installed status from rollback eligibility (C3). Carry each finding until a tested disposition is recorded. Keep the two-integration design test in Stage 1. Agent Teams implementation remains deferred.
