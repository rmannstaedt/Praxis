# 004 · Praxis Manager

**24 December 2026 · Stage 2 Windows registration pending · Stage 5 complete · [Praxis 1.5.0 on dev](#praxis-150-on-dev) · Stage 6 pending**

Install Praxis Manager once on Windows. Open it to see which code projects use Praxis, which version and integration each uses, and what would change if you moved one of them to another coding environment. Each project can keep working when Manager is closed or removed.

**Starting point.** Ruben confirmed that there are no actual Praxis installations. The first Manager release establishes the compatibility baseline. We can replace the prototype's layouts, locks, manifests and journals. Compatibility with alpha and RC1 packages, installations and archives is out of scope. The isolated trials in [Plan 003](003-praxis-shared-framework.md) remain useful evidence of behaviours worth retaining. A real project's existing skills, instructions and controls still need full protection.

This plan covers Windows setup, the desktop application and project lifecycle management. It defines what a later Agent Teams phase will need from Manager. Ruben authorised continued Plan Runner work as far as the prerequisites allow overnight, including desktop checks when needed. Use disposable projects and preserve the everyday Windows profile. Adoption in other projects, Agent Teams implementation, commits and release decisions remain separate.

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
2. Select a project to see its full path, project type, detected guidance, active Praxis integration, installed framework version, available compatible releases and recovery status. **Apply framework** previews the selected row when all boxes are clear. Checked projects define the batch even when filtered out. Confirm the preview before applying.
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

**Handover to Stage 1.** Carry A1, A2, C1, C2 and C3 into the new installation contract. Keep Agent Teams implementation deferred.

## Stage 1 execution record

The baseline is `eb550f34045332f6f0f5bf25d24370be68ad36fd`. Reproduced all five Stage 0 cases on disposable targets before changing the engine. The [installation contract](../../../docs/contracts/004-installation.md) gives the ownership matrix, history rules, first adoption, move and uninstall boundaries. The [example lock](../../../docs/contracts/example-lock.json) includes a deterministic package and adapter selection. The project development pin and old packaged installer are unchanged.

The new tests exercise checkout replacement, nested history placement, package reopening, changed verification settings, exact rollback eligibility, detached or damaged chains, branch changes during recovery and two independent integration consumers. The first example round trip exposed culture-dependent path sorting. The managed file map now uses ordinal ordering on both read and write. Repeating the round trip preserved the bytes.

**First independent Focused correction review.** Tree `d48b406b6536abace4bd3bbf2e1fe93d2d166783` passed the Full offline inventory with 73 installer tests. Run `004-1-contract-1` blocked. It resolved C1, C2 and C3. The original A1 and A2 reproductions passed, but the reviewer transferred the remaining risks to A3 (branch and tip identity) and A4 (a target overlapping history storage). C4 identified a missing verification adapter check on rollback to an installed pin.

Seven new regression cases failed before correction. The engine now checks HEAD and loose or packed tips, validates linked worktree registrations, rejects reserved and obstructed storage paths, and binds adapter bytes to managed rollback through publication. Interrupted recovery can still preserve external adapter edits.

**Second independent Focused correction review.** Tree `d63b0d50deb9732c47521a63bbcb2846593d1a6a` passed the Full offline inventory with 83 installer tests. Run `004-1-contract-2` resolved A3, A4 and C4. It blocked on A5. Adopting or rolling back a non-Git parent could hide a child's completed or pending journal. Tests reproduced both orderings. A separate real Git fixture confirmed the reviewer's concern that reftable could appear to be an unborn branch.

Discovery and storage now share project markers. The engine checks for an established directory address before selecting a new one, refuses an enclosing adoption and validates the full checkout identity before using any journal. Git reftable is explicitly unsupported.

**Third independent Focused correction review.** Tree `ab17ab471108c1b1536b96bd691a395d0b658d4a` passed the Full offline inventory with 94 installer tests. A separate process for each step confirmed both installation orders and byte-exact restoration of both projects. Run `004-1-contract-3` kept A5 open for a manually selected parent whose only marker could be temporarily absent during an update or interrupted rollback. Four cases reproduced that gap with completed and interrupted child transactions. A recovery test and a delayed update test also exposed the need to check for unexpected stores before replacing a lock.

The pending journal now reserves a parent's boundary until publication or recovery completes. Changes recheck the boundary before and around installation lock publication and recovery. All 18 targeted checks passed.

**Fourth independent Focused correction review.** Tree `86f44bdf9fd3d32b3343776d6fc5caf717118ee0` passed the Full offline inventory with 102 installer tests. Run `004-1-contract-4` kept A5 open. A competing writer could complete after preview and before the first writer created its history directory. Three tests reproduced obsolete storage creation, including a duplicate store that prevented recovery.

A bounded Windows mutex now coordinates writers per volume before any directory creation. The engine rechecks the proposal inside the reservation and retains the checkout file guard. Ten targeted cases passed, including cancellation, abandonment, failure and retry. Recheck A5 and earlier coverage on a fresh proposal. Full offline testing covers the shared kit, tools and consumer.

The first verification export for this change failed six existing interruption tests. The new reservation test callback passed an invalid file index to the earlier file checkpoints. Split the two test boundaries and retain the failing log under `artifacts/plan004-stage1/review5/`. This intermediate export was never submitted for approval.

**Stage 1 accepted.** Run `004-1-contract-5` passed independent Focused correction review on `eb550f34045332f6f0f5bf25d24370be68ad36fd-7ba02b7abe6cc88127de697577f77764de845bf2`. The installed exchange validator confirmed the decision, A5 resolution and coverage of all 25 earlier obligations. A1–A5 and C1–C4 are settled. This accepts the engine and its affected WPF readers for development. It grants no release or application adoption.

- In the clean 180-file export, `pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite All` passed on Windows x64, PowerShell 7.7, SDK 11.0.101 targeting .NET 10 and Git 2.54.0.windows.1. Results include 107 installer and offscreen WPF tests with no skips, six pin checks, 76 compatibility checks, two builds and a kit rebuild with 14 expected refusals, 104 pilot tests and the 11 and 17 Submission checks including expected historical failures and tamper refusals.
- Real linked Git worktrees rejected stale branch and tip previews. A second process timed out without creating a writer or changing the project. Separate processes retried successfully, restored different original skills and guidance in both nested installation orders and left history outside both projects. Local evidence is under `artifacts/plan004-stage1/review6/`, including `exchange.json`, `verification.log`, `coordination.log` and `process-smoke.log`. The release package and self-adoption pin stayed unchanged.
- Product constraints remain explicit in the [contract](../../../docs/contracts/004-installation.md). Only Codex can be active. Reftable, automatic history reattachment and cross-host writer coordination remain unsupported. The two-integration proof uses inert consumers.

## Stage 2 execution record

The Stage 1 accepted tree is the implementation baseline. The next change separates the installed application, workspace preferences and Windows setup from project files. Use the existing Inno Setup 6 compiler and a distinct Manager development version. Preserve the old RC1 executable. Verify first launch, settings recovery and the setup lifecycle with disposable targets. No disposable Windows 10 or 11 profile is available on this machine. Windows Sandbox is absent and the only accessible VirtualBox guest is an unrelated XP machine. Exercise the isolated setup build and retain actual Windows registration as a separate obligation.

The [Manager build and trial](../../../installer/README.md#development-checks) now use separate output directories and an explicit three-file payload. Manager 0.1.0 uses the pinned RC1 content. The WPF shell starts empty, reads saved local scan folders and supports a temporary session. Tests exercise stale writers, interrupted saves, corrupt settings, explicit recovery with a backup and offscreen startup and restart. Setup checks the x64 Desktop Runtime. The first isolated trial installed, launched, upgraded, repaired a deliberately damaged notice, removed and reinstalled Manager without altering either test project or its private history. Repeat on the exported proposal, inspect actual UI and request independent Focused review. No setup registration in the everyday profile.

**First independent Stage 2 Focused review.** Tree `f1ff6d19d35557695d1a087058f5452d54b756b9` passed the offline inventory with 114 installer tests and the isolated setup cycle. Run `004-2-manager-1` blocked. S2-1 reproduced two overwrites at conflicting setup locations in disposable trials. S2-2 reproduced an incorrect reset prompt for a rejected drive root. S2-3 reproduced a reload that discarded both pending selections.

Setup now includes a Manager-specific installation record and checks the existing shortcut. Both conflict trials preserve sentinel files. WPF distinguishes invalid folder choices, inaccessible preferences and captured invalid bytes. Reload preserves selections and module edits for unchanged projects. The revised dispatcher and isolated lifecycle tests passed locally. Verify on a fresh export and request independent Focused correction review. Production Start and Settings registration still need a disposable Windows profile.

**Second independent Stage 2 Focused review.** Tree `6a5dfcf4ba13f4f5e9aeced0349125db79b2bd4f` passed the 114 installer tests, other offline suites and the isolated lifecycle checks. Run `004-2-manager-2` resolved S2-1 through S2-3. S2-4 blocked. A replacement shortcut pointing to a different application was deleted at removal. The uninstaller now verifies the current destination and removes only a link to this Manager. The extended trial removed the original link and preserved the replacement byte for byte. Repeat verification on a clean export.

The next export passed offline tests but the desktop trial requested shutdown while startup was still active after repair. Inspected and closed the responding trial, then removed only that temporary installation. The test now waits for an enabled search field and the actual empty workspace count through Windows UI Automation before closing. Retain the failed trial in `artifacts/plan004-stage2/review3/setup.log`.

**Third independent Stage 2 Focused review.** Tree `62414cdb66d5395ba15faf9066f40e105c027178` passed the 114 installer tests, remaining offline inventory and isolated lifecycle including the new readiness check. Run `004-2-manager-4` resolved S2-4 and identified S2-5. A held shortcut survived successful removal and blocked reinstall. A real trial reproduced both outcomes. The uninstaller now checks removal access before changing the installation and reports shortcut removal failure. The extended trial holds each application file and the shortcut separately, then checks launch, removal after release and reinstall. Request independent correction review after clean verification.

**Fourth independent Stage 2 Focused review.** Tree `1cebee767b1405953ed5c35377ec36a6f1887b50` passed offline and isolated tests. Run `004-2-manager-5` kept S2-5 open. A reader permitting deletion but denying read access still caused shortcut misidentification, successful removal and failed reinstall. Retained the reproduction in `review5/extra-before.log`. Reserve read and deletion access until removal starts. The revised trial refused ten combinations across the shortcut and four payload files, checked late readers at the end of confirmation, then launched, removed and reinstalled successfully. Recheck the correction on a clean export.

**Fifth independent Stage 2 Focused review.** Tree `28828085e1d80a7b544a388cde44f2c4172a7adf` passed all offline suites and the extended trial. Run `004-2-manager-6` kept S2-5 open. The timing probe in `review6/extra-before.log` confirmed a reader could enter after release and before shortcut inspection. The correction inspects a bounded private copy and marks the reserved original for deletion through the same file handle. The trial checks both late readers immediately before disposition and again after release. Only an owned shortcut should be gone at that point.

**Shortcut inspection failure.** The clean export `a78635eeb3770e01490de9feec19b420f7391596` passed 114 installer tests and all remaining offline and trial checks, including access at disposition and release. In the independent review for `004-2-manager-7` a forced failure to read the private copy still left the app removed and its shortcut behind. Reproduced in `review7/extra-before.log`. Treat a failed inspection or empty target as inconclusive and refuse removal. A known different target remains untouched. The extended isolated trial confirmed the refusal, working launch, successful retry and reinstall. Preserve the formal decision and carry outstanding obligations into review 8.

**Stage 2 software accepted, Windows profile check outstanding.** `004-2-manager-7` was blocked on S2-5. Independent Focused `004-2-manager-8` resolved S2-5 and passed on `c63f0ccec5c3c7b7322a01e46e0123217ab410ee` with 35 earlier coverage rows rechecked. Validated both exchanges and matched the live source to the 186-file export before updating this record. All earlier S2 findings have recorded dispositions. All five offline suites passed including 114 Release tests, candidate rebuild, 104 pilot tests and both submission rounds. The redirected trial passed denied inspection, ten busy-file cases, both late-reader checks, working retry and reinstallation. See `artifacts/plan004-stage2/review8` for identities, logs and exchange. Standard development setup SHA-256 `10CE34F3BF8572D15CF47A76602EF169DED9D2B13414C2D481873F6C56BE7395`. This is a Stage 2 checkpoint only. Verify the non-redirected build in a disposable Windows 10 or 11 profile including Start and Settings, repair, upgrade and reinstallation before closing the stage.

## Stage 3 execution record

**Project inventory.** Discovery and inspection depend on the verified Manager application and settings contract. They can be tested independently of Windows registration. Revert to the accepted Stage 2 export for the affected files if the inventory proves inconsistent. Preserve all prior review results. Keep the approved development pin intact.

A disposable development copy passed 25 targeted tests. Project discovery and the WPF shell now distinguish scan folders, individual roots and exclusions. Cancellation disables changes until a successful rescan. The Skipped report retains the last observation in this session and saved roots remain available for retry on restart. The version and installed integration come from the lock. Detection accepts additional declarative markers and shows shared guidance and tool-specific evidence separately. A configured model is a bounded hint from an allowlisted top-level field. Manager cannot identify a live model. No client was invoked. Verify the integrated tree, including inaccessible roots, overlapping checkouts, mixed evidence, changed profiles, pending recovery and a newer installed release. Request independent Focused review.

**First independent Stage 3 Focused review.** Tree `7450bc375ca198b83ce731ba479996c46ff42dcc` passed all five offline suites including 122 installer tests and the isolated Manager lifecycle. Run `004-3-manager-1` blocked. Reproduced S3-1 through S3-3 in `artifacts/plan004-stage3/review1/extra-before.log` and S3-4 in `extra-modules.log`. The correction flags a missing lock with residual installation evidence, skips linked optional tool markers while preserving recovery, holds choices across temporary read failures until identity is confirmed and excludes incompatible updates. Explicit core now compares consistently. All 28 targeted tests passed after correction, including recovered and replaced checkout choices and a compatible neighbour. Run all suites on the new export and submit the correction with all four findings.

**Second independent Stage 3 Focused review.** Tree `5725499786095fc93a543af2663b71d569d01ce2` passed 125 installer tests, remaining offline suites and isolated setup. Run `004-3-manager-2` resolved S3-1, S3-2 and S3-4. S3-3 remained open. A different project's apply still discarded visible and held choices during refresh. Reproduced in `review2/extra-before.log`. Refresh now preserves choices after applying changes to neighbours and a release switch explicitly warns before discarding edits, including held choices. The dispatcher applied and undid changes on one project while a second was unavailable and a third had unsaved module edits. All 28 targeted tests passed.

**Third independent Stage 3 Focused review.** Tree `7402ba259fb655547c7f48336763edb6fde7f45e` passed all suites, 125 installer tests and the setup trial. Run `004-3-manager-3` kept S3-3 open. A pending initial installation could leave a row checked with its WPF edit lost. Reproduced in `review3/extra-before.log`. The correction uses the same eligibility rule for preserving choices, bulk selection and checkbox availability. Defer pending, uncertain and temporarily absent edited rows. Recheck after recovery, missing-lock repair, temporary loss of a project marker and actual pin changes. All 28 targeted tests passed.

**Stage 3 accepted.** Independent Focused `004-3-manager-4` passed on `c49b056aba48504e462ad26f7c9d016f3aa2cf48`, resolving S3-3 with all 20 earlier coverage rows rechecked. S3-1 through S3-4 are resolved. Validated the exchange and matched the live source to the 188-file export before updating this record. The inventory software proof covers independent selected folders and manual roots, unavailable locations, cancellation, retry and unchanged selections. All 125 installer tests and the remaining offline inventory passed. The isolated desktop trial again verified versioned fixtures and the application lifecycle. Preserve the formal exchange and preceding failure evidence under `artifacts/plan004-stage3`. Windows registration remains outstanding.

## Stage 4 execution record

**Codex lifecycle.** Begin from the accepted inventory export, retained as the rollback point. Continue testing against disposable repositories and synthetic releases. Keep Windows registration pending. No changes to the development pin or application repositories. The draft used A (built-in), C (rc.3) and previously unused B (rc.2). After adopting A over mixed engineering skills, upgrading to C, downgrading to B, undoing to C and uninstalling directly, the original project snapshot matched with and without a module change. Repeated adoption starts a new chain. The draft verified recovery from a separate process at 126 park and publish points across adoption, upgrade, module changes, downgrade, rollback and uninstall. Recheck all results on the submitted proposal.

The Manager UI adds local release import with an independently supplied digest, individual downgrade, verified backup lookup, direct uninstall and explicit restoration previews. The engine checks both archive and project identity and refuses ambiguous restoration. An unchanged, unique routing section can be removed while keeping surrounding edits. Verify with all suites and a second Release run using PRAXIS_RECOVERY_MATRIX=1, followed by isolated desktop setup and a fresh independent Focused review. Do not treat adapter file tests as client verification.

**First independent Stage 4 Focused review.** Tree `cee507d4dbd0959cbf26dd2e7b4b1fe1743dc747` passed all five offline suites, 135 installer tests, 126 interrupted-write cases, isolated Manager setup and an actual Codex CLI 0.107.0 project inventory before adoption, after adoption and after uninstall (2 → 9 → 2 with matching original paths). Run `004-4-manager-1` blocked. Reproduced S4-1 through S4-5 in `artifacts/plan004-stage4/review1/extra-before.log`. A discovery root cannot be owned by one skill. Both removal paths now bind declaration and verification adapter bytes. Recovery parks the installation record, verifies restored data before reactivating the pin and leaves unresolved external edits pending. Guidance restoration preserves Markdown line boundaries. Recovery previews show requested and resolved target modules. Two initial assertions expected an I/O exception for a changed adapter during publication. Corrected them to require the actual invalid-data refusal and verified the original installation returned. All 22 focused checks then passed, including a held backup, interruption during recovery and an externally edited restored file. Repeat all checks on a fresh proposal.

**Second independent Stage 4 Focused review.** Tree `c2ce4f4894015b326d6ea018a0e684079a4f763d` passed all five offline suites, 150 installer tests, 126 interrupted writes, isolated Manager setup and another Codex inventory (2 → 9 → 2). Run `004-4-manager-2` resolved S4-1 through S4-5 and blocked on two adjacent cases. All 11 new tests failed on the submitted implementation (`artifacts/plan004-stage4/review2/extra-before.log`). S4-6 now recognises independent flat workflows even next to an unrelated SKILL.md at a discovery root. S4-7 checks both recovery slots before accepting a returned prior lock, re-establishes the staged side when needed and parks identical copies without overwriting an existing backup. Reject divergent copies. All 28 targeted checks passed including recovery interrupted again. Repeat the full inventory and submit for fresh review.

The first interactive lifecycle trial used Windows UI Automation, temporary preferences and the isolated installed binary. The initial assertion expected eight workflows on core alone. The manifest assigns seven to core and UI Review to the UI module. Correcting that test expectation gave a passing scan, cancel, adoption, rollback, adoption, restart and uninstall with 21 changes per operation and matching original file hashes. Repeat on the corrected export before relying on this result.

**Stage 4 accepted.** Independent Focused `004-4-manager-3` passed on tree `40eba7329cd8e65c8f993b303f79225a42e92864`. S4-6 and S4-7 are resolved, with the five previously resolved findings and 15 earlier coverage entries accounted for. The reviewer matched the Stage 3 exchange without independently deriving its evidence digest. A separate local recheck recomputed the Stage 3 digest from its ten inputs and validated that exchange again. The Stage 4 exchange is under `artifacts/plan004-stage4/review3`. Confirmed the live checkout matched the 190-source-file export before the status, client notes and solution link updates. Pin, Installer, Framework, Pilot and Submission passed, including 161 Windows Release tests, 76 compatibility checks, candidate builds and rebuild, 104 pilot tests and the expected submission outcomes. The separate `FullLifecycleRecoversFromFreshProcess` run with `PRAXIS_RECOVERY_MATRIX=1` recovered from all 126 simulated park and publish interruptions. These are controlled interruption points with a new recovery process. No physical power-loss test was performed.

**Desktop evidence.** `setup.log` records isolated installation, upgrade, repair, removal and reinstall with two unaffected checkouts. `desktop-trial.ps1` and `desktop.log` record the actual installed Manager in a temporary session. Scanned a disposable workspace, cancelled a preview and applied 21 file decisions. Verified the previous Plan Runner went inactive while a writing skill stayed unchanged. Rolled back, adopted again, restarted, rescanned and uninstalled. Both restorations matched the original files byte for byte. `codex.log` separately confirms discovery in Codex CLI 0.107.0 with WPF selected (2 → 9 → 2). The application matched the production payload. The isolated setup redirects its shortcut and skips Windows registration. Ordinary Start and Settings behaviour still needs a disposable Windows profile.

**Local build.** Manager 0.1.0, framework 1.0.0-rc.1. The setup, portable application, notices and checksum list are in `artifacts/Manager/Plan004-Stage4-FD147B2DFE`. Setup SHA-256 `FD147B2DFE8F45B27E22B08D75927D163380C2227798A1E47E09EF6A63200DA5`. These files are a development checkpoint. Retain the accepted export and build as the rollback point. Re-run the remaining desktop matrix and review on the eventual Stage 6 candidate.

## Stage 5 execution record

[Go to the decision and handoff](#stage-5-decision-and-handoff) for the outcome and next step. Entries below record the work in order.

**Isolated discovery proof.** Read the [client contracts and observations](../../../docs/contracts/004-environments.md). Started with two manual layouts. A separate prototype under `artifacts/plan004-stage5/adapter-trial` then exercised package projection and reversal against the Stage 4 source. Only `installer/Praxis.Engine/AdapterLayout.cs` and `installer/Praxis.Tests/AdapterLayoutTests.cs` are experimental additions there. The sandbox denied a registry read during SDK startup. A normal permitted .NET test run exposed an ambiguous C# identifier in the trial. After renaming it, the three filtered tests passed. Repeated after adding explicit companion resolution. The tests verify unchanged project and adoption identities, shared file hashes, working Markdown links, original project companion paths and exact reconstruction of the starting package. Rejected unsupported integrations, a changed source inventory and a substituted release.

`artifacts/plan004-stage5/client-preflight/adapter-probe.ps1` queried the installed Codex and Claude Code clients using separate disposable roots and isolated settings. The initial Codex layout, projected Claude layout and return Codex layout yielded 8 / 0, 0 / 8 and 8 / 0 matching local skills or commands respectively. See `companion-test.log` and `companion-observations.log`. The separate `mixed-probe.ps1` test obtained the same counts on one unpinned disposable Git project after manually staging and retiring entries. Verified restored payload hashes and unchanged AGENTS.md, CLAUDE.md, Plan Runner companion and verification script (`mixed-observations.log`). No project scripts or model requests were used. The trials establish layout and discovery for the tested versions only. Transactional moves and instruction execution remain unverified. The prototype stays outside the product and has no independent acceptance.

**Resume.** Begin with a mixed-guidance disposable checkout and a failing move/undo test. Bind the exact installed kit and adapter to both sides of the lock and journal, enforce collisions and allow only proven changes to owned sections of AGENTS.md and CLAUDE.md. Preserve local companions, settings and verification. Stage and verify the target before retiring the source. Add the individual WPF preview, repeat both real client checks on one working copy, exercise interrupted moves, rollback and uninstall after A → C → B, then submit a fresh independent Focused review. Leave Stage 2 profile verification, Stage 6 keyboard and scaling checks, the remaining installed application journeys and publication updates open. Keep real application adoption, Agent Teams implementation, commits and release decisions separate.

**Stage 5 implementation authorised · 24 December 2026.** Ruben requested completion, including rollback and recovery in both directions, followed by an independent **Full** review. That explicit request determines scope. Select all five offline suites independently because the move crosses the lock, history, module resolution, UI and restoration. Baseline is the accepted Stage 4 export and its documentation updates. The development pin passed with 23 managed files and eight skills. Start with a mixed-guidance regression. Keep the framework, controls and version fixed. Prove destination ownership before retiring the source, recover with the previous lock published last and test actual clients in isolated repositories. Keep Windows registration and release acceptance separate.

**Stage 5 implementation candidate.** The first mixed-project regression failed because Manager had no Move operation. The initial integrated test then rejected its own managed routing during an unchanged Claude plan. The corrected guard distinguishes a proven switch from an ordinary refresh. A later mislabeled skill test first exercised noncanonical line endings, then passed with the fixture corrected to canonical text. The adapter, lock, planner, history, guard, individual WPF action and previews now support Codex and Claude Code 1.0.0 adapters. The [integration contract](../../../docs/contracts/004-environments.md) and [Manager guide](../../../installer/README.md#move-between-codex-and-claude-code) describe the supported routes. Early tests passed for moves, undo, A → C → B → move → uninstall, blocked routes, stale controls and a changed destination during apply. [Installed client checks](../../../tests/IntegrationClients.ps1) passed in both directions, including abrupt process exit, recovery and restoration of the original Plan Runner. Repeat on a clean export, including all offline suites, the interruption matrix, isolated setup and installed UI, followed by the requested independent Full review. Stage 6 and Windows registration remain separate.

**Clean Windows checkout correction.** The first candidate `f30097a24446a41623043b202e670e6bc37d3dab` failed verification before review. The exported C# source used CRLF. Reading the compiled rule confirmed CRLF inside a raw literal plus a final LF. Its archived text hash disagreed with the lock. The rule now uses canonical LF and routing sections use the project line ending once. Added canonical hash checks for all projected contents and explicit LF/CRLF routing checks for both adapters. Preserve the failed run under `artifacts/plan004-stage5/review1` and repeat in a clean export.

**Stage 5 independent Full review.** Ruben requested Full. The first export exposed a line-ending mismatch in Claude rule generation. After normalising the rule and preserving the project's routing line endings, tree `62db7ede438c03f8ddfcc029c0d601309a7241e2` passed all five offline suites, 186 Release tests, 240 interrupted writes, installed desktop, isolated setup and both client discovery trials. Independent architecture, code and UI reviewers each returned Block on this exact export. Preserve S5-A1/C2/U2 (recovery controls), A2/C3 (ancestor discovery), A3 (imported links), A4 (managed section drift), A5/C6 (Git trial isolation), C1 (late publication changes), C4/U1 (unsaved options), C5 (duplicate Claude rule), U3 (historical target wording) and U4 (update compatibility). Nine new tests reproduced failures in a disposable copy. No external Git write was observed. Next, correct these findings, rerun verification and obtain fresh independent Full decisions. Evidence under `artifacts/plan004-stage5/review2/`.

**Stage 5 corrections for fresh Full review.** Recheck both integration scopes and the verification adapter during move recovery, including automatic recovery. Validate every destination and checkout boundary immediately before publishing the installation lock and again at completion. Bind inherited entries through the Git root, copied Claude rules and managed guidance to their previews. Resolve imported kit links against selected package contents. Check client compatibility before selecting updates. Show the previous installation in rollback confirmations and warn before discarding visible or held module choices. Refuse redirected Git targets in disposable trials. The initial focused run passed 45 tests. The client trial rejected both late duplicate entries, restored each side after reconciliation and discovered the original Plan Runner from a nested directory. The disposable Git test preserved external index and object sentinels. Next, verify a fresh export and submit all earlier findings for independent review.

**Stage 5 second Full review and corrections.** Independent review of `3727b0500325ace6091a2538dd79c63bc4999037` blocked after 205 Release tests, five offline suites, 240 interruption checks and the installed desktop and client trials. The reviewers closed S5-A4/A5, C1–C4/C6 and U1–U4. S5-A1/A2/A3 and C5 remained partially resolved. S5-C7/C8/C9 and U5 extended the findings to other activation paths and changes of checkout or workspace list. Nine more regression cases failed on that proposal. Evidence lives in `artifacts/plan004-stage5/review3/`.

The next correction extends ownership checks to Codex adoption, same-client actions, reverse adoption order and recovery of a managed installation, including unrelated changes to the unowned part of a routing document. Reject imported Markdown that assumes retired paths or needs unsupported mapping. Hold invalidated module choices as session-only text in Skipped, separate from actionable choices. Confirm before removal, including for hidden and unavailable roots. Verify a fresh export and request independent Full review of all three disciplines with the earlier results carried forward.

**Stage 5 rejected verification attempt.** Export `86971a12ec383406daebb775dc34473f4de25a44` passed the two-client checks, including a second A → C → B trial using two synthetic kits, rollback through B, C and A, and direct uninstall from Claude Code at B. The Release suite stopped at 217 passes and one failure. A copied lock with no adoption history and an unowned AGENTS.md section caused an exception instead of a non-applicable preview. Preserve this as S5-R1. No formal decision could be requested against a failed suite. Preliminary independent Full inspection extended S5-A1/A2/A3 with S5-C10/U7 (external adapter drift during ordinary recovery), S5-C11/U6 (nested Codex inside a Claude-managed parent without an AGENTS section) and S5-C12 (quoted reference definitions). Five new tests failed before correction. Retain `artifacts/plan004-stage5/review4/verification.log` and `extra-before.log` with the previous formal findings.

The next proposal binds the observed adapter, including pre-existing absence during same-client recovery, refuses a nested installation regardless of the ancestor client, conservatively rejects unsupported Markdown reference definitions even inside quotes and lists, and explains the copied-lock conflict without granting restoration rights. Verify the clean export against all prior findings and the fresh case for copied pins. Keep Stage 6 and Windows registration separate.

**Stage 5 further Full findings and disposition work.** Tree `13022337b0d000f0353b70135f93b84c5f85bc9c` passed 225 Release tests, all five suites, 240 interrupted writes and both the ordinary and three-release client inventories. The isolated setup build initially overlapped the process holding the test DLLs. It passed after that process exited, as did the installed desktop trial. Retain the failed log as well as the retry in `artifacts/plan004-stage5/review5/`. The independent architecture, code and UI inspections identified three remaining parts of S5-A1/A2/A3 and new S5-C13/C14 and U8. S5-R1 now has a passing regression. Ten new cases failed before correction.

Preflight restoration before uninstall and first-adoption rollback. Derive skill names from the active packages, keeping legacy aliases separate. Preserve the discovery boundary through a pending removal, including when a manually added child sits below a hidden intermediate folder. Check project-owned controls for duplicated activation and direct links to retiring files. Added explicit and automatic restoration, both nesting orders, stale batch and both directions of move to the verification cases. The focused run passed 17 checks and a further 11 passed with titled links and batch assertions. Next, complete fresh verification and independent Full review. Run the setup rebuild after the interruption matrix releases the test binaries.

**Stage 5 Full review of `b5f7ee95e3f8b57be790bd26eedefcbb9b483496`.** All five suites including 238 Release tests, 240 interruption checks, both real client trials, isolated setup and installed WPF passed. The three independent decisions in `artifacts/plan004-stage5/review6/` closed S5-A2, A3, C13, C14 and U8. S5-A1 remained open, with C15 and U11 identifying the same reversal risk. A link pointing at a future target in immutable instructions could prevent restoring the current layout. Reject such a link in either direction before confirming the operation. C16 requires supported project and review schemas even with matching digests. U9 requires discovery of a pending removal after the final marker disappears. U10 requires recognising orphaned Claude entries before offering Codex adoption.

Four reverse-link regressions and nine additional cases failed before correction. Fourteen targeted checks passed after the routing change and 21 passed after the remaining fixes. The final candidate also recognises generated Claude text in partial copies by its identifying sentence, without decoding unrelated personal files as UTF-8. Rebuild and recheck all three disciplines on this exact export. Keep the failed results with the prior decisions.

**Stage 5 Full review of `beb722b1ebff7624bc713c5ef18485f58561edb3`.** All five suites including 251 Release tests, 240 interrupted writes, installation, installed desktop, both clients and the three-release trial passed. Three independent Full receipts in `artifacts/plan004-stage5/review7/` resolved S5-A1, C15, C16 and U9–U11. They identified stale activation of a generated, unselected skill (A6, C17, U12), incomplete imported text despite matching digests (A7, C18) and a private history boundary that could prevent restoring a removed pin (C19). Hold acceptance for the corrected export.

Six optional-entry tests, twelve kit and removal cases and four renamed-rule cases failed on that proposal. Manager now checks unowned generated controls at preview, publication and restoration, reports the path, recognises additional Claude markers, checks the builder's text and skill requirements at import and verifies that the prior pin can be republished before either removal. The Codex-only compatibility fixture now keeps the required companion reference in plain text without Claude's supported mapping. The old missing reference fails kit import directly. All 35 targeted checks passed. Repeat the offline suites, recovery matrix, setup and installed trials and real client inventories before independent Full decisions.

**Stage 5 Full review of `6c68aeecdfde61a46ee4f4dc5486b6f30a46b01d`.** Five suites including 273 Release tests, the separate 240 interrupted writes, setup and both client trials passed. A further control trial ran the project's own disposable verification command through each move and rollback. It reported the same assignments every time, with 13 identical shared files plus the unchanged project declaration, adapter, AGENTS.md and CLAUDE.md. The Full code and UI inspections identified a remaining part of S5-C17 and U12. A generated Codex entry copied to a Claude location could escape the Codex-only inventory, removal and recovery checks. Retain the independent decisions and evidence under `artifacts/plan004-stage5/review8/`.

Six additional cases reproduced this with the optional UI skill. Apply the same content check for both layouts regardless of the current client. Cover renamed rules, commands, local instructions, interrupted removal and same-client recovery, including a clean retry and independent personal workflows. The focused run passed 21 tests. Repeat all verification and independent Full review for the new export.

**Stage 5 Full review of `5d2cb0cd1061e9d0d1b9781d4634c5b9f4e8be6d`.** All five suites including 279 Release tests passed alongside the 240 interrupted writes, installed application, isolated setup, real client inventories and control trial. The six cases for copied skill files passed. The same ownership guarantee still failed for a generated routing section copied out of AGENTS.md. Keep the decisions in `artifacts/plan004-stage5/review9/`. Five further cases failed at inventory before the correction.

Recognise the generated heading in both layouts and remove only the proven owned section from the content examined for duplicate instructions. Check copies of both generated routes in rules, commands, skills and CLAUDE.md. The targeted run passed 31 cases. A further five passed after adding refusal of stale recovery confirmation with an unchanged pending archive. Each reconciled retry recovered the original snapshot, including legitimate project instructions. Verify the corrected export in full.

**Stage 5 Full review of `0694ac094027ca74af19019fdd05c4aa45f2015a`.** All five suites including 284 Release tests, 240 interrupted writes, installed application, isolated setup, real client inventories and project commands passed. The three independent decisions in `artifacts/plan004-stage5/review10/` closed S5-A6, C17 and U12. They identified direct local imports that could outlive their targets (A8, C21, U13), skill descriptions that could prevent discovery (A9, C20, U14) and a missing mandatory Codex guidance target that passed a substring check (C22). Ten additional tests and four further cases failed on this candidate.

Fresh local Codex discovery showed seven skills instead of eight for a list, map, comment-only or empty description. The client accepted 1,024 Unicode scalar values and refused 1,025 with ASCII, accented and supplementary characters. Check the decoded YAML description at kit import, while allowing name-only legacy detection. Check the actual mandatory guidance and companion references and resolve inline kit links in Codex as well as Claude Code. Check direct local imports against the reversible layout, relative to their containing files. Both targeted runs passed 36 tests, the second including stale recovery, retry and the exact Unicode boundary. Keep the probes and prior decisions and repeat full verification against the new export.

**Stage 5 Full review of `8d37b8888b58b6683fedf1f607ec13fb66c838dd`.** The frozen export passed the five offline suites with 298 Release tests, 240 interrupted writes, setup, real client inventories and project commands. Independent inspection found one remaining aspect of S5-A8, C21 and U13. A link or import in an enclosing Git project could target a file being retired in a manually managed child. A byte order mark could hide a first-line import. Preserve the formal receipts and trials in `artifacts/plan004-stage5/review11/`.

Eight additional cases failed before correction. Use the containing file's directory to resolve each local target and the selected project root for comparison, including for inherited controls. Ignore the byte order mark for analysis while retaining exact bytes for confirmation and restoration. Exercise both directions, rollback, stale previews, interrupted recovery and retry, links to a sibling and a separate Git root. The first correction exposed six message assertions when the conflict location changed to an absolute Windows path. Show the path relative to the selected root, including the parent traversal when appropriate. All 30 focused checks passed. Repeat full verification and independent Full review.

**Stage 5 Full review of `4a2da0fa174cbbdd65f19645b763206e670080ae`.** All five suites including 306 Release tests, 240 interrupted writes, setup, client and control checks passed. The previous eight regressions passed. The independent reviewers traced another case under S5-A8, C21 and U13. A balanced parenthesis inside a directory name ended an unquoted Markdown destination early, so Manager could retire the file. Nine additional cases failed. Retain the detailed results in `artifacts/plan004-stage5/review12/`.

Read direct link destinations with balanced parentheses and punctuation escapes. Compare literal Windows and decoded Markdown paths, keeping the raw file intact. Check sibling links and adjacent links independently. Added forward and reverse moves through named folders, refusal before and after interruption, retry, separate Git roots and punctuation, entity and percent-encoded cases. All 36 focused checks passed. Repeat full verification, desktop and client trials and independent Full review on the corrected tree.

**Stage 5 Full review of `3b3b3c76f6950c50a6007794f0f6f9fefa4c98c6`.** The five suites with 321 Release tests, 240 interrupted writes, installed desktop, setup, clients and project controls passed. The independent reviewers found three more paths to a broken local instruction under S5-A8, C21, C23 and U13. A personal skill or command can link directly to a retiring checklist. An unselected module can retain a companion with the same dependency. A named character reference can obscure the destination. Fourteen further cases failed on this build. Retain the logs and three decisions under `artifacts/plan004-stage5/review13/`.

Check the known engineering companions independently of selected skill names and check direct targets in personal entries without claiming those files. Decode escapes and character references once. Refuse an ambiguous local name with a reconciliation message. The first targeted run passed 52 cases. Another 14 passed including inherited references in both directions, a sibling project, a separate checkout, ambiguous and remote links and a complete deselect, reconcile, move, re-enable and roll back sequence. The [client contract](../../../docs/contracts/004-environments.md#project-references) documents supported forms. Repeat verification and independent Full review. Carry forward a Stage 6 keyboard check for focus after toggling WPF with Space.

**Stage 5 Full review of `a016af156ca8033ccd4a261aecfc99839a8d6fb9`.** All five suites with 339 Release tests, 240 interrupted writes, local clients and project control checks passed. The independent reviewers identified remaining cases under S5-A8, C21 and U13. During analysis, removing the owned section from AGENTS.md could join lines and hide a following import. A numeric, escaped or named hash can introduce a Markdown fragment. A leading hash in a local import can be part of a Windows directory name. Twelve cases failed on this build. The first run of the last three could not rebuild while the preceding test host held its own DLL. The retry reproduced all three after that host exited. Keep the results in `artifacts/plan004-stage5/review14/`.

Preserve the line boundary in the analysis view. Distinguish a local import from a Markdown anchor and compare the ordinary decoded destination as well as a possible literal filename. The targeted run passed 57 cases. This includes both directions, rollback, recovery retries, LF and CRLF, and byte comparisons after full removal. Repeat all checks and independent Full review on the corrected proposal.

**Stage 5 Full review of `a7bf5b80f889ab74770a7e81fc74598f1bac577a`.** The five suites with 352 Release tests, 240 interrupted writes, setup, installed desktop, both clients and project control checks passed. The reviewers found that a Markdown prefix could hide an adjacent local import. Codex module recovery could also retire a file linked by a personal Claude command. The first six regressions failed on the frozen implementation. Seven more demonstrated the missing checks for retained readers, including personal companions. Keep the results and decisions in `artifacts/plan004-stage5/review15/` under S5-A8, C21 and U13.

Match each Markdown and import marker independently, preserving document order. Inspect retained entries for both clients when the set of installed files changes, without reserving inactive names. Keep the project’s own controls intact. The three overlapping targeted runs passed 48, 20 and 10 tests. Check the same behaviour on a fresh export with all suites and independent Full review.

**Stage 5 Full review of `072c7e670cb18b0a14cbc7f520f94f35efc0f3c5`.** The Release run passed 369 tests. The 240-interruption matrix, client trials and controls passed. Architecture review identified a depth mismatch between recursive skill discovery and companion checks. Codex listed both a personal skill under a grouping folder and one nested beneath Plan Runner. On this export Manager could retire a file referenced from either companion. Keep the two observed client cases, seven failed checks and the decisions under `artifacts/plan004-stage5/review16/`. The prior review also assigned S5-C24 to the same-client recovery cases.

Use recursive discovery for both skills and their guidance. Fifteen targeted tests passed, including all seven new cases, recovery with a new Manager instance and rollback of an adoption preserving a nested skill. The literal folder trial separately distinguishes a Markdown target beginning with `@skills` from the supported import forms. Clarify that syntax in the client contract. Run all checks again, repeat both additional trials and obtain fresh independent Full decisions.

**Stage 5 Full review of `9c6a82111964e79a77d611c92c6c5fb9ca14c2c3`.** The five suites with 376 Release tests, 240 interrupted writes, clients and controls passed. The nested trial now refuses both unsafe moves. The reviewers also traced two ownership problems. A nested companion could be archived on first adoption, and a copied rule in a personal companion could be missed on return to Codex, leaving a conflict immediately after recovery. Keep the decisions, five failed legacy cases and four failed copied-rule cases in `artifacts/plan004-stage5/review17/`.

Apply the same companion test to adoption, archive validation and discovery at every supported depth. Check personal companions as project controls, including when a legacy skill is inactive. Ordinary legacy support files still go into the archive. Keep independent changes to the companion through rollback and direct removal. The first targeted run passed 26 tests. Another 12 passed with an explicit project import, an independent personal entry, retained legacy files and copied rules in all the supported locations. Repeat full verification and independent Full review.

**Stage 5 Full review of `1a848f7cc603edec78d362c7a6d2b18449bb2475`.** All five suites with 388 Release tests, 240 interrupted writes, setup, clients and project control checks passed. The previous companion ownership and copied rule cases passed. A separate disposable adoption archived an ordinary checklist referenced by the retained companion. Undo restored it. The architecture reviewer initially classed this as advice given the two-layout scope of the client contract, then recorded S5-A11 as blocking after checking the project profile cases. Code and UI cited the install row in this plan under S5-C27 and U16. Preserve the reference on adoption as required by that row. The additional test failed in six cases, while the case where a file remains at the same path passed. Keep the results and decisions in `artifacts/plan004-stage5/review18/`.

Check retained readers for direct references to legacy files that would exist only in the archive. Keep archiving unreferenced support files. Check the same dependency before recovery from an interrupted removal or initial rollback. A replacement at the same path or a reference to a newly supplied kit file is allowed. Twenty targeted checks passed including stale confirmation and reconciled recovery, followed by seven more covering both clients and other legacy locations. Repeat independent Full review and all checks, including the original checklist case.

### Stage 5 decision and handoff

**Stage 5 complete · 24 December 2026.** The independent Full architecture, code and UI decisions passed for tree `01b937261d33757bdbffe260efd7ad6fa557864a`. The evidence and dispositions are in `artifacts/plan004-stage5/review19/Stage5-Review.md` and the three corresponding exchanges. All 55 tracked IDs have final dispositions, including overlapping reports across disciplines. The corrected preview for S5-A11, C27 and U16 names both the live instruction and its disappearing target. The summary and the handover record the result after review. Implementation and test files match the reviewed proposal.

**What changed.** The [adapter](../../../installer/Praxis.Engine/AdapterLayout.cs) projects the exact kit into the target client. The [route checks](../../../installer/Praxis.Engine/IntegrationRoutes.cs), [planner](../../../installer/Praxis.Engine/Planning.cs) and [writer](../../../installer/Praxis.Engine/Transactions.cs) guard the project files, restoration and journal. First adoption keeps companions outside the legacy archive at all supported locations. The WPF project details and confirmation show the active client, target, file decisions and warnings. Consult the [Manager guide](../../../installer/README.md#move-between-codex-and-claude-code) and [client contract](../../../docs/contracts/004-environments.md).

**Measured results.** From the frozen export, run `pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite All`. All five suites passed with 402 Release tests. The additional `dotnet test Praxis.slnx -c Release --no-build --filter FullLifecycleRecoversFromFreshProcess --environment PRAXIS_RECOVERY_MATRIX=1` verified 240 write interruptions across nine operations. A separate [local client trial](../../../tests/IntegrationClients.ps1) stopped a writer process during each direction, verified refusal after an external conflict and retried after reconciliation.

Fresh Codex CLI 0.107.0 and Claude Code 2.1.143 processes reported eight and zero workflows, then zero and eight after the move. Returning and rolling back in each direction restored the exact prior bytes and discovery results. A separate trial exercised A → C → B, moved B, reversed the history, repeated the move and uninstalled to the original files. B and C were test releases. The project adapter ran after adoption, both moves and both rollbacks. The four local controls and 13 shared files were byte-identical across those checkpoints. The project command returned identical review and test assignments across both clients. Discovery cannot prove a model followed instructions. The trials sent no model prompts.

**Packaged trial.** Ran `installer/setup/Build-Manager.ps1`, `installer/setup/Test-ManagerSetup.ps1` and the recorded installed desktop trial with disposable projects and redirected shortcuts. Confirmed cancellation, moves, restart, recovery, both rollbacks, uninstall and restoration including unrelated skills. The Windows build and checksums are in `artifacts/Manager/Plan004-Stage5-E8E9E8DB8A`. Setup SHA-256 `E8E9E8DB8A30C096231B1F592779D41E691993DDFEC4E1F030668C841B69B071`. Keep the prior Stage 4 build and review export. This development checkpoint leaves release acceptance open.

**Next.** Begin Stage 6 with the remaining Stage 2 Windows registration check on a disposable profile. Exercise the installed application through Start and Settings, then check where keyboard focus goes after toggling the WPF module. Complete the other keyboard and scaling checks, long paths, mixed batches, conflicts and the remaining user journeys. Refresh the publications against the verified product. Keep Agent Teams implementation, real project adoption, commits and release separate.

## Praxis 1.5.0 on dev

Ruben chose 1.5.0 for Manager, Windows setup and the included framework after Stage 5. Use the stable version without an RC suffix. Ruben will verify installation before any merge to `master`. The [project profile](../../project-profile.md) keeps the workflows that govern development separately pinned. Earlier builds and published manuals remain historical. The Stage 5 Full review applies to its recorded tree.

**Version verification · 24 December 2026.** Manager, setup, the [kit manifest](../../../installer/Praxis.Engine/Default.manifest.json) and [example lock](../../../docs/contracts/example-lock.json) report 1.5.0. The independent Focused code review passed for tree `59694c0ee89b7e546a6bb77bc3744c4e00ab8b8d`. The review and all five offline suites are recorded in `artifacts/plan004-v150/review1/exchange.json` and `verification.log`. The review uses the approved RC1 development skills. The 1.5.0 kit manifest ID is `5476DAA0326B6F40709A23679C817D98D8FDD9F6A681EBF5BCD143016238EE4B`. Only the catalogue, migration notes and compatibility checks changed inside the kit.

An initial .NET invocation could not read the registry in the sandbox. The retry exposed the outdated manifest while its inputs were changing. Rebuilt with `Build-Candidate.ps1`, replaced the embedded manifest and checked the example lock and identity tests. Eight focused tests passed. From the clean export, `pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite All` passed including 404 Release tests and zero skips. Named checks in `versions-test.log` cover RC1 and prerelease refusals, installation and rollback. `tests/IntegrationClients.ps1` and a separate trial with test releases 1.5.1 and 1.5.2 confirmed discovery, both moves, interruption recovery, exact restoration and uninstall. No model prompts were sent.

Built with `installer/setup/Build-Manager.ps1`. The file version is 1.5.0.0 for setup and Manager. Windows pads the setup product version with spaces. The first setup trial overlapped the test host and could not replace a loaded assembly. After the tests ended, `installer/setup/Test-ManagerSetup.ps1` passed in isolation, including launch, upgrade, repair, removal and reinstall. The application hash matched the production payload and both disposable project histories were unchanged. The local package is `artifacts/Manager/1.5.0/PraxisManager-1.5.0-x64.exe` with SHA-256 `E18EE9A882388591FEE13A3B8C92C713D71A2456DB21B78B626EF65E5E6A36F9`.

**Next.** Ruben will verify installation before any merge to `master`. The isolated trial disabled Windows registration. Verify Start and Settings on a disposable profile and continue the [Stage 6 checks](#stage-6--verify-the-packaged-manager-and-document-it) when authorised. Keep the existing publications identified with their earlier installer pending that refresh. No commit, merge, tag or publication.

### Manager 1.6.3 setup and help

**25 December 2026 · Development branch.** The current local package is PraxisManager-1.6.3-x64.exe under releases/1.6.3. Manager targets the x64 .NET 10 Desktop Runtime and includes the verified framework 1.6.2. The package adds the optional desktop shortcut, optional launch and user-manual actions on the final setup page, and a Settings menu with About and two offline PDF guides. About displays both complete license notices.

The initial independent Focused review found that a desktop link could be mistaken for an installer-owned link based on its target alone. M163-01 is resolved by requiring an installation receipt and checking the desktop link's signature, target, working folder and arguments together. Tests preserved an unrecorded same-target desktop link during upgrade and a customized same-target replacement during uninstall. The correction review verified inputs BA1A25CF85265FF1C3E1D843C430F7BE67C30A0664FAC3FF53111F9133E00964 and reported no blockers.

The corrected Release suite passed all 445 distinct cases, 222 in the integration move group and 223 in the other group, with zero skips. Seven focused tests on the clean correction passed. The isolated file-only trial upgraded 1.6.2, repaired guides, verified both shortcut paths and protected locked or unrelated files. The preceding live isolated trial verified the desktop task, both final-page choices, launch and PDF opening, the Settings menu and both license tabs. The shortcut ownership correction leaves those launch and menu paths intact. Desktop control then stopped.

The final setup SHA-256 is 6D819B6C1D03CBDF5B72E7C060EDAB6A5F6363C5A7F9698938B1725ECCAFDF1B. The production and corrected isolated package inputs contained the same Manager executable. Both PDFs were rendered and checked before packaging. The previous installer retained its recorded checksum. Logs, review exports and PDF rendering checks are under Manager 1.6.3 in the workstation recovery folder.

Ruben’s normal 1.6.3 upgrade and release acceptance remain separate. Use the [current Manager guide](../../../docs/Manager.md).

### Manager 1.7.0 project choices and in-place setup

Manager remembers enabled coding tools, the default tool and separate model preferences. Project rows can select Codex, Claude Code or both. The engine installs their separate entry points with shared guidance and preserves rollback. New projects without a declaration receive module suggestions from bounded, read-only local evidence. The Projects toolbar includes Remove with warnings for saved configuration and unapplied choices. Removed projects remain hidden until manually added or found on explicit Rescan. Manager buttons describe their effects in tooltips.

Production setup retains the per-user Praxis.Manager application identity and reuses the registered standard directory and uninstaller. Windows inspection found one existing 1.6.2 entry at the standard location. The isolated file-only trial replaced 1.6.2 with 1.7.0, reused the uninstaller, verified shortcuts and PDFs, and passed repair, reinstall, conflict and removal checks with registration disabled.

The independent Focused review resolved M170-01 (lost tool draft after disabling a tool) and M170-02 (restoring a disabled installed tool). It verified final inputs 8B38C7F90F5375F2685ED2A3EBB664D92EA960A4554331596AE6A87B2456D223. The full run passed 448 of 449 with one test still expecting the Manager assembly version to be 1.6.3. Updating that expected value to 1.7.0 passed the exact test on rerun, with zero skipped cases and no application or package input change. The reviewer verified that the follow-up difference was this test assertion and confirmed the kit identity assertions. The build retained eight advisory cyclomatic complexity warnings.

Both native tools found nine skills each in the same project during initial adoption and after adding a second tool. Single-tool discovery, recovery, rollback and restoration matched the expected files. The trial's directory cleanup needed a separate retry. No model prompts were sent. The development pin verified as framework 1.6.2, 20 files and nine skills. The updated PDF pages were rendered and the local package's checksums verified.

The local installer is releases/1.7.0/PraxisManager-1.7.0-x64.exe, SHA-256 A2C1F71588D530B639ADC83FA281245ECF461C4F6AFD10C11E4CA436B6236691. Logs, the two test receipts and reviewed inputs are under Coding tools and discovery in the workstation recovery folder. The 1.6.2 and 1.6.3 installers retained their recorded checksums.

**Next.** User acceptance of the normal Windows upgrade and its Installed apps registration remains open. Use the [current Manager guide](../../../docs/Manager.md).

### Manager 1.7.1 coding tools, module evidence and close warnings

Manager shows detected Codex and Claude Code installations in Settings and the project picker. The Coding tools column follows Status. The control is centered vertically and displays selected tools on separate lines. Existing routes for unavailable tools remain visible in the installation detail and change preview. When a rescan changes the effective tools on a checked project, Manager clears that check and reports the reason. Saving a model preference preserves a temporarily unavailable default.

The 1.7.0 module scan chose its first 200 candidates before searching their contents. Inspection of AegisSync reproduced the omission because its job store was absent from that list. 1.7.1 reads eligible project manifests and source without fixed file-count, directory-depth or per-file sampling cutoffs. The scan skips linked paths, nested Git repositories and common generated directories, and checks for cancellation while walking and reading. The corrected scanner found Durable files in the actual AegisSync checkout. A separate regression covers over 200 source files, deeper folders and persistence evidence late in a file.

Reference notes in Skipped caused an unnecessary warning when the user closed Manager after removing a project. Manager now prompts only when actual tool or module edits remain active or on hold. The reference notes describe earlier choices without directing the user to apply them. Review is disabled when selected projects have no tool target.

The independent Focused review approved delivery inputs 6C71131B54F94485F0B00F43838FE31908E9905584E8C887815335BDAA0B41B1 after resolving tool fallback and preference preservation findings. All 25 affected tests passed, including the offscreen WPF checks. The host detection found Codex and no Claude Code. The isolated file lifecycle passed, and a separate isolated upgrade from 1.7.0 to 1.7.1 used the same folder and one uninstaller. Windows registration remained disabled during those trials.

The local installer is releases/1.7.1/PraxisManager-1.7.1-x64.exe, SHA-256 5F65D180E5BF7456F199FDA5B5E1CE3AA86CF60EA18FA6B656C4D33C8FA4268F. The updated PDF guides and license notices are included. The evidence folder is Manager 1.7.1 in the workstation recovery archive.

**Next.** Ruben can test the normal upgrade and check the Projects view with his saved workspace. The workstation upgrade and publication remain separate from this build.

### Manager 1.7.2 module help and coding tool settings

Each module row has a hover description and matching accessibility help. Disabled rows retain that help. Dependency text comes from the selected kit, including UI review and .NET for WPF and Database for SQLite or SQL Server.

Settings offers Show all known tools for custom, testing or planned installations. Enabling an undetected tool explicitly and saving makes it available in Projects, marked as undetected. The override survives restart and can be cleared. The Model preferences section and its hover reminders were retired. Manager continues to show model evidence from project files, and older saved reminder text survives preference writes.

Independent Focused review approved final inputs 8B4DA0B21909AF450E342FC9035B45B01446FDE63304866A9023E88E7FF6EC67. All 25 affected tests passed, including the offscreen WPF checks and the manual-tool save, restart and removal workflow. The isolated file lifecycle passed. An additional silent upgrade from 1.7.1 to 1.7.2 used one folder and one uninstaller with Windows registration disabled.

The local installer is releases/1.7.2/PraxisManager-1.7.2-x64.exe, SHA-256 0730D9E1B8903F40BA42F9E3658425A6B67DCCED07DC816141FA7A21671F0847. The updated PDF guides and license notices are included. Evidence is under Manager 1.7.2 in the workstation recovery archive.

**Next.** Ruben can run the standard upgrade and check the module tooltips and coding tool settings in his workspace.


### Superseded Manager 1.8.0 self-management and licensing candidate

Workspace discovery includes the Praxis source checkout. Manager uses the normal review, update and rollback workflow for its development skills. The Framework authoring, archived kits and installer release folders are protected project targets. The development verifier checks the Manager receipt, the installed file bytes and the project declaration. A disposable checkout upgraded and rolled back its development skills while preserving the release folders. Read-only inspection verified the real checkout at Framework 1.6.2 with 20 managed files and nine skills.

Manager uses Praxis Community and Professional licenses based on the AegisSync terms. Professional deployment scope belongs to the accepted order. The bundled Framework 1.6.2 remains under MIT and matches the archived kit. Setup displays the Manager terms and installs the notices and the refreshed PDF guides. Settings → About shows the version, author, copyright and an offline View license link.

Independent Focused review approved the 196 inputs recorded by 77244B52631FAC11D9B74B4414FFC133D88CD9673FC4A8F0F746993823033B75. All 452 regression cases passed, including the offscreen WPF checks. The isolated file lifecycle passed, including the upgrade from 1.6.2, and the isolated 1.7.2 to 1.8.0 upgrade reused one directory and one uninstaller. Windows registration was disabled throughout the trials. The PDFs were extracted and rendered. The build had nine advisory complexity warnings and zero errors.

The local installer is releases/1.8.0/PraxisManager-1.8.0-x64.exe, SHA-256 7D7CEB2C2F3CC3336828118E472F3A0BC1995261653A57F5EC76F2AAC0979DF8. Its five published file checksums were verified locally. Evidence is under Manager 1.8.0 in the workstation recovery archive.

**Next.** Ruben can run the standard upgrade, rescan his workspace and open About from Settings. Workstation installation, Windows registration and user acceptance remain open.

### Manager 1.7.3 version correction

Ruben chose 1.7.3 for this release. The Manager assembly, installer and two manuals use 1.7.3. Framework 1.6.2, its development receipt, the terms and application behaviour match the reviewed candidate.

Independent Focused review approved the version correction for the 196 inputs recorded by B49E02A38EE009D358C59C2C653492AFE2B6387E63A71AAE87FADBD44BB782EB. Seven affected tests passed, including the offscreen About dialog and the release and kit checks. The isolated setup lifecycle passed. In a separate silent trial, 1.7.3 replaced both 1.7.2 and the draft 1.8.0 in the same folder with one uninstaller and the expected documents. These trials disabled Windows registration. The two updated PDFs were extracted and rendered. The 452-case run remains evidence for the original candidate whose application logic matches this version.

The local installer is releases/1.7.3/PraxisManager-1.7.3-x64.exe, SHA-256 667C4C21DD5CF173F43FB2D6A66CC14E9E7A275DF83F3AD2811125870C8EC796. Its five listed checksums were verified after copying. The obsolete 1.8.0 installer set was moved intact into its recovery archive. The current evidence is under Manager 1.7.3 in that archive.

**Next.** Ruben can run the standard 1.7.3 upgrade. Normal Windows installation, registration and user acceptance remain open.

### Manager 1.7.3 license notice correction

Ruben asked to omit the historical MIT appendix from the Manager terms. The setup page and About viewer now show the Community and Professional terms with a pointer to the bundled kit's license. The archived and embedded Framework 1.6.2 MIT notice and the separate YamlDotNet notice match their prior bytes.

Independent Focused review approved the 196 inputs recorded by EB4E2090462B61163293DB8E3EA8677FAEB8818C05196264FE2F351DC5F2D903. Three affected test cases passed, including the offscreen About dialog and the exact kit rebuild. The isolated setup lifecycle and a separate replacement of the earlier 1.7.3 installation both passed with registration disabled. The replacement verified the exact installed Manager license and reused one uninstaller.

The refreshed installer is releases/1.7.3/PraxisManager-1.7.3-x64.exe, SHA-256 A33170F959F5BC06EA7D1D8FBF7FD008769C21F2BA510979D8328EE31121A90A. All five listed file checksums were verified. The previous installer set is preserved intact in Manager 1.7.3 license correction in the workstation recovery archive.

**Next.** Ruben can use the refreshed setup for the normal installation or to replace an earlier 1.7.3 installation. Windows registration and user acceptance remain open.

### Architecture-review corrections

Ruben authorised all six corrections after the Full architecture review of e5afe97. The stale version assertion and the writer's conflict check were addressed first.

| Finding | Disposition and direct evidence |
| --- | --- |
| AR-01 | File decisions are immutable. The writer confirms readiness and identity from a fresh preview under reservation before publishing. The blocked-preview test verifies that project bytes are preserved. |
| AR-02 | The 1.6.2 compatibility baseline is independent of the bundled default. Packaging checks its approved index identity and embedded bytes. A disposable Manager with bundled 1.6.3 inventoried and upgraded a 1.6.2 receipt, then restored the exact original receipt and files. A changed compatibility manifest was refused. |
| AR-03 | The release test reads the declared version. Engine, Manager, the offscreen window and the generated Win32 manifest agree on 1.7.3. |
| AR-04 | Installer sets are staged and verified before publication. A normal build refuses to replace a different set at the same version. Explicit replacement retains the previous checksum-matched set. Both success and refusal cleaned their private staging folders in the isolated package test. |
| AR-05 | History slots and journal files receive a private access check. Publication verifies native identity and bytes on the handle used to apply the project file's permissions. Tests cover destination inheritance, restored ACLs, mismatched file identity and long stage paths. Newly written format 3 history carries access metadata. Format 2 remains readable and mixed rollback passed. Restored legacy originals without recorded access stay private. |
| AR-06 | Inventory observes cancellation while reading checkout and history state, and reuses the checkout identity within a scan. Module detection streams the candidate list and preserves manifest precedence and full eligible-file coverage. |

Independent Focused review approved all six corrections on the exact proposal 5D4EC485272B3778509D9972E721BD79B30C19C45AC912D6D69A728C3E977254, with 199 source inputs. The prior review findings about staging cleanup, destination permissions, file identity, and long paths were closed on this proposal. Earlier diagnostic runs exposed the effect of running discovery fixtures from a hidden temp root. The final suite used ordinary disposable roots on C: and D:.

The clean Release build retained nine advisory complexity warnings and zero errors. All 456 distinct Release tests passed with zero skipped. Framework 1.6.2 and the development receipt verified. The exact newer-kit round trip and the isolated Windows file lifecycle passed. The isolated production-shaped installer at SHA-256 783229E5F9F1586363019314F92CD57CB564FF42F47764EE729DC0F05E974BC3 was built and its replacement behavior checked in the recovery archive. The evidence folder is Architecture corrections e5afe97.

**Next.** The corrections are ready for a separate release decision. A Manager that supports history format 3 is required to recover or roll back newly recorded format 3 operations. Windows registration and live acceptance remain separate checks.

### Code-review corrections

Ruben authorised all seven corrections from the Full Code Review of 730a344. Correction review was Focused on the named defects and their connected paths. Automated verification used the complete suite because the corrections cross Manager, Engine, build tooling and test process ownership.

| Finding | Disposition and evidence |
| --- | --- |
| CR-01 | Resolved. The review dialog and engine use the same individual-operation rule. Mixed previews keep the eligible installs and the excluded tool choices. The offscreen check covers two moves, a single move and a mixed selection. |
| CR-02 | Resolved. Module evidence reports unreadable files and folders and malformed managed project files. Healthy suggestions survive. Tests exercise blocked enumeration, an exclusively opened source file, and a rescan after clearing both a lock and invalid project XML. |
| CR-03 | Resolved. Application outcomes and skipped details survive a failed inventory refresh. Stale project actions are disabled until rescan. The mixed result fixture verifies a successful install on disk, a failed peer and an unapplied tool choice. |
| CR-04 | Resolved. Skill history checks the archived inventory and every recorded file hash before displaying the identity. Tests cover a changed, missing and additional supporting file. |
| CR-05 | Resolved. The trial launcher joins an owned Windows job before running the command. A timeout keeps the job through descendant shutdown and checks member exits. The trials drain both output streams and bound waits. Fixtures cover each exit order, a held file, input and argument forwarding, and the optional Manager trial's forced cleanup after close refusal. The synthetic close test opens no window. The silent setup lifecycle passed with the final harness. [Windows job semantics](https://learn.microsoft.com/windows/win32/procthread/job-objects) |
| CR-06 | Resolved. Inventory passes cancellation through route enumeration, file reads, project guides and coding-tool evidence. Tests cancel after entering route and environment enumeration, verify the project bytes, and exercise retained WPF list state on cancellation. |
| CR-07 | Resolved. The writer API documents revalidation, the cancellation boundary, recovery records and which operations require individual review. |

The first independent recheck of 9DD0B1DF…5C88 cleared six findings and retained CR-05 because a descendant could outlive the launcher. Review of 8A0590B7…669C verified job containment and identified two adjacent cleanup paths to close. The final independent Focused review approved proposal 0592FE6E2935ADA075CD5F4F6D7237541539EB0C05C961B8C06E7F5637812663 and verified its 200 source inputs. Every modified working input matched the reviewed bytes before this execution record was appended. Git checkout line endings account for the differences in 14 otherwise identical, unchanged inputs.

The exact Release build passed with ten advisory complexity warnings and zero errors. The additional diagnostic is in the trial dispatch entry point. The 13 focused tests and all 468 distinct full-suite tests passed with zero skipped. Framework 1.6.2 and the development pin verified. The isolated file-only setup exercised upgrade, repair, reinstall, conflict preservation and uninstall with registration disabled. The installer used the previously built package with identical application inputs. Evidence is under Code corrections 730a344 / Acceptance evidence in the workstation recovery archive.

**Next step.** The source corrections are ready for a separate release decision. Interactive Windows registration, live coding-client inventory and user installation acceptance remain separate checks.

### Manager 1.7.4 local release

Ruben asked to version the seven reviewed corrections as Manager 1.7.4, build an installer and commit the outstanding work on dev. The Manager, setup, handover and installed guides identify 1.7.4. The bundled framework and separately verified development pin are 1.6.2.

Independent Focused review approved proposal 2CB53E1D58EA94E288BA10FD6F5671ED60334F8255A6CB516D5952AB7EE9D915 with 200 source inputs. The Release build and all 18 release-focused tests passed. The earlier 468-case run covers the same correction code. The six PDF pages were rendered, and their extracted text matches the previous guides with the version updated.

The silent isolated lifecycle passed from 1.6.2, including repair, reinstall, conflict preservation and removal. A separate isolated upgrade from 1.7.3 reused the installation directory and its single uninstaller, verified the Start shortcut and app payload, and preserved the project fixture through removal. Windows registration was disabled throughout.

The local installer is releases/1.7.4/PraxisManager-1.7.4-x64.exe. Its SHA-256 is 70BD23773A96D89DD47837DE5A0CD59EA9CD76C73A0880ABC8E646AB724F48CB. All five listed file checksums passed after local publication. The release evidence is under Manager 1.7.4 in the workstation recovery archive.

**Next step.** Ruben can run the standard 1.7.4 upgrade for user acceptance. Windows registration and the merge to master remain separate checks.

### Manager 1.8.0 local release

Ruben authorised packaging the framework draft workflow as Manager 1.8.0 and committing the outstanding work on `dev`. Manager and both installed guides identify 1.8.0. The bundled framework and independently managed development pin verified at 1.6.2.

Independent Focused review approved the 206-input proposal `9E1F4F5BB7D7C5AFCD18098D94C02DB942294CEA28746792BE5C66E816796E36`. The clean Release build reported zero errors and 11 advisory complexity warnings. Ten draft and offscreen desktop tests plus 11 package and pin tests passed on 1.8.0. The 477-case suite from the draft implementation remains applicable because the approved application, engine, installer code and tests match that run. All eight PDF pages were rendered and the text matches their Markdown sources.

The silent isolated lifecycle passed from 1.6.2, including repair, reinstall, conflict preservation and uninstall. A direct 1.7.4 to 1.8.0 trial reused a single uninstaller and Start shortcut, installed the expected application and guides, and preserved the project fixture through removal. Windows registration was disabled.

The local installer is `releases/1.8.0/PraxisManager-1.8.0-x64.exe`. Its SHA-256 is `A6B747E600D7C3347F012A9BC7487136B906862B3F01BD6636066528FBB86D62`. All five listed file checksums passed after local publication. Evidence is under `D:\Visual Studio\.Praxis-Archive\ee3dc51\Manager 1.8.0 framework drafts`. These plan updates record the checks after the proposal was frozen.

**Next step.** Ruben can use the normal installer and try **Choose bundle → Create draft from …**. For a project test, select the saved framework version and preview it on a disposable project. Interactive Windows acceptance and the merge to master remain separate.

### Manager 1.8.1 local release

Ruben authorised packaging per-project skill selection and the draft editor improvements as Manager 1.8.1 and committing the outstanding work on `dev`. Both installed guides identify Manager 1.8.1 and framework 1.7.1. The archived framework and the checkout’s approved development pin retain their existing identities.

The independent Focused review accepted the 262-input release proposal `574FAFEC284FB7EB975AE81DDE5A3A5AF31C5E834F3A95FFB535B4B8C0C0D9DF` against parent `e558c60801914cd5c4960ae67bd201c8ccbccebb`. The 488 implementation cases in [Plan 006](006-praxis-v1.6.0.md#individual-project-skills-and-complete-standards) cover the same application logic. The 1.8.1 Release run passed 20 focused tests, including the offscreen Manager scenario, both client layouts, and source quality. The ordinary solution restore after single-file publishing cleared the publish-specific asset graph before the quality recheck. Both manuals rendered correctly and matched the release files.

The silent isolated lifecycle passed from 1.6.2 through upgrade, repair, reinstall and removal. A separate 1.8.0 to 1.8.1 upgrade reused the same application directory, both shortcuts and one uninstaller, and installed all expected payload files. Both trials disabled registration. The packaged framework was verified for Codex and Claude Code, and the development pin passed its separate check.

The local installer is `releases/1.8.1/PraxisManager-1.8.1-x64.exe`. Its SHA-256 is `5263C8BD63DE88C41BAB30A290B549C9A5F42ED8BA19730BB93232CC2745C260`. All five listed release checksums passed after packaging. Evidence is under `artifacts/manager-1.8.1/`. This plan entry records the checks performed on the frozen proposal.

**Next step.** Ruben can install 1.8.1 over the existing Manager. In a disposable project, choose individual entries under **Skills**, use **Review changes** and verify that the preview includes the complete shared standards. Interactive Windows acceptance and the merge to master remain separate.

### Manager 1.8.2 local release

Ruben authorised installing framework 1.7.2 in the development checkout, bundling it with Manager 1.8.2, building the local installer and committing the outstanding work on `dev`. This Manager release includes the removal of external framework import. Previously registered releases and releases saved from drafts remain available under **Choose bundle**.

Manager’s transaction updated Praxis to all nine skills and all standards in framework 1.7.2. The project and adoption IDs, Codex integration and project verification declaration were preserved. A repeat preview was empty and Manager reported rollback to 1.7.1. The dedicated verifier supports the project’s individual skill selection and still accepts earlier module-based receipts. The transaction trace is under `artifacts/manager-1.8.2/`.

The independent Focused review accepted the 316-input proposal `564C972AD57A99095E6BB41F5856D9C87E6A8FFA2626865ABB0D7E86F24C1D37` against parent `c0ec217c83324f71dfff56174e2dc183c27f454a`. The archive, bundled kit and 24 managed development files match the verified framework 1.7.2 manifest. A Release build passed with existing complexity advisories. Four groups ran all 489 discovered cases. Of those, 488 passed in the grouped run. The remaining test compared a copied 1.7.1 example receipt with the 1.7.2 result. It passed after refreshing the copied fixture from the corrected documentation. The test inventory and reports are under `artifacts/manager-1.8.2/`.

The final silent isolated setup passed upgrade, repair, reinstall, removal, collision preservation and locked-file refusal. The direct 1.8.1-to-1.8.2 trial reused the directory, shortcuts and single uninstaller. Both trials disabled Windows registration. The final rebuilt package includes two verified PDF manuals for Manager 1.8.2 and framework 1.7.2. All five packaged file checksums passed.

The installer is `releases/1.8.2/PraxisManager-1.8.2-x64.exe`. Its SHA-256 is `6F307779F1D2299A8AE1F45CC41F8A2A1E31FAA9623960CBEDC8CBA250761682`. This entry records verification after the proposal was frozen.

**Next step.** Ruben can run the standard installer to verify Windows shortcuts, Settings registration and the resulting bundle menu on his workstation. User acceptance and the merge to master remain separate.

### Manager 1.8.3 local trial package

Ruben authorised a new local installer for the [conflict choices and framework dialog](006-praxis-v1.6.0.md#preserve-local-changes-and-pending-choices). Use 1.8.3 for this distinct installer set. Manager packages the verified framework 1.7.2. The development pin and framework archive have their own approval.

**Preflight.** Manager and setup read the product version from the project. Align the handover and installed guides. Verify the Release build, version-dependent consumers, rendered manuals and the new normal and isolated packages. Compare behavioural inputs with the independently reviewed 497-case implementation. Exercise the silent isolated setup lifecycle with registration disabled. Focused review covers the packaging delta and maintains the implementation evidence. Ruben owns the normal Windows trial.

**Verification.** Independent Focused review accepted the 324-input proposal `c4cb4020c76b4275fab0f5169e34acdf07f56fd166c51b69c030d4258b8ea552` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. The 497 implementation cases from Plan 006 cover identical application, setup and test code. Release built and 20 version-sensitive and affected cases passed, including the offscreen Manager scenario and source quality. The pin fixture recheck passed using the ordinary checkout after the read-only review export carried file attributes into the disposable fixture. The .NET restore completed under normal permissions after the sandbox denied access to NuGet audit data.

The normal and isolated setup versions are 1.8.3. The installed x64 payload, rendered manuals and all five package checksums verified. The packaged framework was checked for Codex and Claude Code, and the 1.7.2 development pin passed separately. The silent isolated lifecycle passed upgrade from 1.6.2, repair, reinstall, removal, collision preservation and locked-file refusal. The isolated run kept Windows registration disabled. Evidence is under `artifacts/manager-1.8.3/`.

The trial installer is `releases/1.8.3/PraxisManager-1.8.3-x64.exe`. Its SHA-256 is `C1C5F757B143EE729971556225ABB762836C5EF62D9BAD592C1EB648DCB30C83`.

**Resume.** Ruben can run the standard installer and follow the [conflict choices and framework dialog trial](006-praxis-v1.6.0.md#preserve-local-changes-and-pending-choices) on a disposable project. The normal Windows installation and interaction trial are pending, and any merge to `master` follows Ruben's acceptance.

### Manager 1.8.4 framework folder correction

The 1.8.3 user trial exposed that **Open folder** extracted a temporary copy of the included framework. Ruben clarified that the action must open the actual release folder. **Create draft** is the action for an editable copy.

**Preflight.** Setup installs framework 1.7.2 in a versioned folder beside Manager. Manager opens that folder and loads the same files for its included release. The existing embedded identity identifies the original shipped contents. Setup refuses linked destinations and preserves changed files during upgrade, repair and removal. Use Focused review for the Manager, payload and setup delta. Verify the real folder, altered destinations and the isolated setup lifecycle. Registration and live desktop acceptance are separate.

Ruben also requested a choice when the included framework files change. Manager checks the structure and links, then asks whether to use the new contents. An accepted edit keeps its release version and carries a separate content identity through project review, application and rollback. A declined or invalid edit leaves pending choices in place. The first review also identified a startup-to-Rescan fallback to the embedded data and a risk of deleting an edited older framework through the accumulated uninstall log. Rescan now uses the installed source. Framework files are excluded from automatic uninstall, and the current framework folder is cleaned only when it matches the original payload.

**Package verification.** The independent Focused review approved the 325-input proposal `ef28721e4e7e7159d61cb8747f370c556bdfc0a7bae37b9fc330aba1c9a973f7` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. If Manager accepts a change while preparing a review, it refreshes the list and asks the user to confirm the selected projects again. This resolves the review finding that a refresh could shift an individual operation to another row. The development pin verified separately at 1.7.2 with 24 files and nine skills.

A fresh writable export of that proposal built in Release with 14 existing complexity advisories and no errors. All 497 discovered noninteractive cases passed in five groups. The result audit matched assembly, test name and multiplicity with no omissions or skips.

The final silent isolated lifecycle passed from 1.6.2 through upgrade, repair, reinstall and removal. Its edited-framework trial verified that repair, removal and reinstall preserved the folder and edited contents. A direct isolated 1.8.3-to-1.8.4 upgrade reused the single uninstaller and installed all 26 included framework files. Those trials disabled Windows registration. Offscreen WPF verified the actual folder, invalid links, decline and acceptance, pending choices, same-version project update, restart and rollback. Both four-page manuals rendered, and all five package checksums matched. Evidence is under `artifacts/manager-1.8.4/`.

The trial installer is `releases/1.8.4/PraxisManager-1.8.4-x64.exe`. Its SHA-256 is `8CA8284B1BE5E2D73CCE7078BD1BBE2AD7681CA1E2DD88D5F39A1066B81AFF6A`. The 1.8.3 installer retained its recorded checksum.

**Resume.** Ruben can run the standard 1.8.4 installer. Select the included version under **Manage frameworks** and use **Open folder** to inspect `%LOCALAPPDATA%\Programs\Praxis Manager\frameworks\1.7.2`. A valid edit should prompt for acceptance when Manager rescans. Use a disposable project to try the resulting preview and **Apply**. Projects with an edited receipt require Manager 1.8.4 or later to update, roll back or remove their Praxis installation. The standard Windows interaction and registration trial are pending, and any merge to `master` follows Ruben's acceptance.

### Manager 1.8.5 interface trial

Ruben requested that the local framework header show **Framework** followed by its optional alias, with the version in the existing position below it. The draft picker opens the existing review through **Install**. The review validates the draft’s structure and local Markdown links and rechecks the draft before adding the framework. **About** moves to the bottom of Settings. The cyan Praxis mark supplies the application and setup icon, which is inherited by shortcuts to Manager.

Use a Focused review of the WPF and packaging changes against the accepted 1.8.4 proposal. Use a fresh Release build and the complete noninteractive suite because the version and project packaging inputs changed. Verify the menu, alias states, broken-link refusal before publication, icon resources and a silent isolated upgrade. The local package uses the distinct Manager version 1.8.5. Windows registration, final user interaction and release approval remain separate.

**Package verification.** The independent Focused review approved the 326-input proposal `c1a2ee0d47af5166db5e325a2c9eadd85c4832486a542677a7fd776803fb0733` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. The offscreen check verified both local header states, Settings order, the draft picker and refusal to publish a draft whose links were broken after review. The development pin verified separately at framework 1.7.2, with 24 files and nine skills.

A fresh export built in Release with 14 existing complexity advisories and no errors. All 497 discovered noninteractive cases passed in five groups. The results matched the discovered tests by assembly, display name and multiplicity, with no omissions or skips.

The silent lifecycle passed with registration disabled. The direct isolated 1.8.4-to-1.8.5 upgrade reused the same application directory and uninstaller, preserved both shortcut targets and installed all 26 included framework files. The Start and desktop shortcuts inherit the icon embedded in the installed executable. The extracted application and normal setup icons both show the new mark. Both rendered manuals and all five package checksums verified. Evidence is under `artifacts/manager-1.8.5/`.

The local trial installer is `releases/1.8.5/PraxisManager-1.8.5-x64.exe`. Its SHA-256 is `35C7196B88171CCDC1F1CDEDB176CDCDADB326942DCE6589B535EDF6CE9C5C87`. The previous 1.8.4 installer retains its recorded checksum.

**Resume.** Ruben can run the standard 1.8.5 installer over 1.8.4. Use **Manage frameworks** to check the header with an aliased and unaliased local version. Use **Add from draft → Install** to open the draft review and confirm that broken local links stop publication. Check **About** in Settings and the new desktop shortcut icon. Standard Windows interaction and registration are pending, and any merge to `master` follows Ruben's acceptance.

### Manager 1.8.6 inline framework aliases

Ruben approved the 1.8.5 appearance and requested editing aliases in the existing **Manage frameworks** table. Use inline fields for both included and registered releases. Enter or focus leaving the field saves the name, Escape cancels the edit and an empty field clears the alias. Store aliases in workspace preferences at the release version. Refresh the two current-framework labels without rescanning projects or rewriting any framework files.

Use a Focused review against the accepted 1.8.5 proposal. Verify the inline fields, alias removal, restart, failed preferences writes and the current header for both release sources. Carry out a fresh Release build and the complete noninteractive suite for the application package revision. Build version 1.8.6 for the continuing local trial, and verify an isolated upgrade from 1.8.5. Windows registration, final user interaction and release approval remain separate.

**Package verification.** The independent Focused review approved the 326-input proposal `a04f34626b09a6c821c9670c81538f2cd4aede167ed8cea20b4c57589c755556` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. The review identified two interactions addressed before acceptance. Removal identifies a registration by version, manifest and digest so a changed alias cannot obstruct it. Actual included-framework availability is separate from project-list staleness so cancelling a scan cannot prevent a header update. The offscreen check covered both corrections, blank fields, persisted names and a refused preference write.

A fresh Release build completed with 14 existing complexity advisories and no errors. All 497 discovered noninteractive cases passed in five groups. Results matched assembly, display name and multiplicity with no omissions or skips.

The silent lifecycle and direct 1.8.5-to-1.8.6 upgrade passed in disposable targets with registration disabled. The direct upgrade reused the same application directory, shortcut targets and single uninstaller, and installed all 26 framework files. Both manuals rendered and all five package checksums matched. The separately approved development pin verified at framework 1.7.2 with 24 files and nine skills. Evidence is under `artifacts/manager-1.8.6/`.

The local trial installer is `releases/1.8.6/PraxisManager-1.8.6-x64.exe`. Its SHA-256 is `9119724BB3BEA1662BE5B38E1AEEB31608338E4CB208112DD9517598A7B0BBCB`. The 1.8.5 installer retains its recorded checksum.

**Resume.** Ruben can run the standard 1.8.6 installer over 1.8.5. Open **Manage frameworks**, edit an alias in place, and confirm the current header reflects its name. Try clearing the alias and reopening Manager to check persistence. Standard Windows interaction and registration are pending, and any merge to `master` follows Ruben's acceptance.

### Manager 1.8.7 framework wording

Ruben requested **Framework release** in the header, with the optional alias and the existing version beneath, and **Apply framework…** on the main action. That action opens the existing review for confirmation. Framework provenance and edited status remain in the version tooltip. Align the button references in the manuals.

The live checkout’s pin check reports that its installed skill selection differs from the approved declaration. Its receipt and installed skills are preserved. The accepted 1.8.6 snapshot with its verified nine-skill pin is the basis for the isolated build and test. Overlay the wording, tests and packaging metadata for this change. Use Focused review for the wording and unchanged preview entry point. Build the new local trial package and exercise a silent 1.8.6-to-1.8.7 upgrade. Standard Windows registration and user testing remain separate.

**Package verification.** The independent Focused review approved the 326-input proposal `b2daf9781c4f95b2f96223bf582baff8983aa7747c36c4dbc96554617e1eb2e0` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. The offscreen test passed with and without aliases, and the rendered window shows the right-aligned framework label and action. The verified build snapshot retained the approved 1.7.2 pin with 24 files and nine skills. The live checkout’s receipt and skill selection were left intact.

A fresh Release build completed with 14 existing complexity advisories and no errors. All 497 discovered noninteractive tests passed in five groups. The result audit matched assembly, test name and multiplicity with no omissions or skips.

The silent lifecycle and direct upgrade from 1.8.6 passed in disposable targets with registration disabled. The direct upgrade reused the same application directory, shortcuts and uninstaller. Both manuals rendered and all five package checksums matched. Evidence is under `artifacts/manager-1.8.7/`.

The local trial installer is `releases/1.8.7/PraxisManager-1.8.7-x64.exe`. Its SHA-256 is `8D7BD355686FF1378B64F03A404EFF61E8DA6F6AE1CEC64536D3A43BB6EAC135`. The 1.8.6 installer retains its recorded checksum.

**Resume.** Ruben can run the standard 1.8.7 installer over 1.8.6. Check the header with and without a framework alias. Select a disposable project and choose **Apply framework…** to see the review. Standard Windows interaction and registration are pending, and any merge to `master` follows Ruben's acceptance.

### Manager 1.8.8 rollback and pending choices

In the 1.8.7 trial, a successful rollback changed the project receipt and left the completed project checkmark on hold. Reproduced the resulting disabled editor on a disposable project in the offscreen suite. A successfully reviewed action now clears the processed checkmark when there are no outstanding edits. Actual pending skill or tool edits remain available for review.

Ruben requested **On hold** in the project status column and the existing **Apply framework** review for pending choices. The review shows pending and current choices side by side. Users may preview the pending choices or keep the current choices and resume editing. A project on hold is never ready to apply by default. File operations still require the regular confirmation. Remove the separate pending-choice button and the **Skipped** toolbar button. Scan notes remain accessible through the scan status tooltip.

Verify both review choices, the blocked-preview case, cancellation before applying, offscreen rendering and the rollback regression against the approved 1.8.7 source snapshot. Run the independent Focused review and the noninteractive suite. The live checkout’s selected skills differ from its approved pin, so the isolated snapshot is the basis for release verification. Use a disposable target to verify a silent upgrade, and keep Windows registration and user testing separate.

**Package verification.** The independent Focused review approved the 326-input proposal `ff4c1db654fd688c13d60cb675b085c06f34fd037226bc8f70c471d443f47730` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. The approved correction keeps a pending preview separate from the live project row, so cancelling leaves its hold intact. A successful application of its reviewed choices releases the hold. **Keep current choices** explicitly dismisses the pending edits and re-enables editing. The review also verified the existing batch rules and access to scan diagnostics through the status tooltip.

A fresh Release build completed with 14 existing complexity advisories and no errors. All 497 discovered noninteractive tests passed in five groups. The result audit matched assembly, test name and multiplicity with no omissions or skips.

The offscreen Manager scenario passed. The silent setup lifecycle and direct 1.8.7-to-1.8.8 upgrade passed in disposable targets with registration disabled. The direct upgrade reused the same application directory, shortcut targets and single uninstaller, and installed all 26 framework files. Both manuals rendered and all five package checksums matched. The isolated development pin verified at 1.7.2 with 24 files and nine skills. The live Praxis receipt and local history were not changed during verification. Evidence is under `artifacts/manager-1.8.8/`.

The local trial installer is `releases/1.8.8/PraxisManager-1.8.8-x64.exe`. Its SHA-256 is `5AE8C439B40D60D9E35AEFEB147D2BF60C328514CAD880D3E17E592720C7F060`. The previous 1.8.7 installer retains its recorded checksum.

**Resume.** Ruben can run the standard 1.8.8 installer over 1.8.7. In a disposable project, confirm that a completed rollback with no pending edits leaves the skill and tool controls enabled. For a project with actual pending edits, look for **On hold** and choose **Apply framework…** to preview the pending choices or keep the current choices. Standard Windows interaction and registration are pending, and any merge to `master` follows Ruben's acceptance.

### Manager 1.8.9 history backup picker

Ruben asked to remove the backup picker so users are never asked to choose a history folder. Project details explain the requirement for a full uninstall. Rollback and full uninstall still use the history Manager can verify for the checkout.

Use Focused review against the accepted 1.8.8 source. Run the complete noninteractive suite for the cumulative application and setup changes. Verify the current development pin, build the local installer and exercise the isolated upgrade. Ruben authorised committing the outstanding source changes after building the installer. Standard Windows registration and merging to master remain separate.

**Package verification.** The independent Focused review approved the 326-input proposal `6a146f041147ecfb17bc37ab0c663e9417c9d06dc3aae1eeb5602036a17833d3` against parent `3ca507bdf5e8e464c5517f20f5560874e630ac46`. The review verified the removal of the picker and its instructions, the project details, and the unchanged rollback and uninstall checks.

A fresh Release build completed with 13 existing complexity advisories and no errors. All 497 discovered noninteractive tests passed across five groups. The result audit matched assembly, test name and multiplicity. The offscreen test confirmed the message and hidden uninstall action without history, and confirmed that uninstall becomes available again when the original history is present. The development pin and bundled kit both verified at framework 1.7.2.

The isolated Windows setup lifecycle and direct upgrade from 1.8.8 passed. The upgrade preserved both shortcut targets and the single uninstaller, and installed all 26 framework files. Both manuals rendered and all five package checksums matched. Evidence is under `artifacts/manager-1.8.9/`.

The local trial installer is `releases/1.8.9/PraxisManager-1.8.9-x64.exe`. Its SHA-256 is `B50D59AB56509D0DD70701203C6F50497A9EE166154707E6D01F5B5322318FBC`. The 1.8.8 installer retains its recorded checksum.

**Resume.** Ruben can run the standard 1.8.9 installer over 1.8.8 and select a managed project missing its original installation history. The details should explain the full uninstall requirement. Standard Windows interaction and registration are pending, and any merge to `master` follows Ruben's acceptance.

### Apply framework from the selected project row

Ruben reported that selecting a project left **Apply framework** disabled until he checked its box. With all boxes clear, selection of an eligible row now enables a preview for that project. Explicit checks still define the batch, including checks outside the filter. Projects on hold still require a choice in the preview. Retain the selected project across refreshes by identity and clear the target when a filter removes it.

**Verification scope.** WPF owns the selection and sends its targets to the existing Manager preview, confirmation and apply paths. Check the footer and preview together as selection changes, through filtering and a rescan, and with a hidden batch check. Keep rollback selection and existing preview eligibility rules in force. Use a Focused independent review of the interaction, tests, documentation and the new UI guidance.

The UI review skill and UI standards describe this pattern in the framework authoring sources. The next framework release and the installed development pin have separate approval.

**Focused review.** Proposal `381f84107190d710cd5a89f7af4c74d0741e86667c6ad5ec2017d9e00e1db2ea` was blocked on RS-01 because a replacement checkout could inherit the selected path. The correction restores selection by both root and checkout token. The read-only reviewer resolved RS-01 and approved proposal `9b86311bf39398cb424ce9c7b7837a81229598fbc1a204dfed8fe071f0188168` against parent `5de6dcafda9afad8fbc825595f0bbf7362929836`. The two corrected files were reviewed again and the remaining coverage was carried forward. The 352 reviewed inputs matched the working tree before this record was added.

**Verification.** The added offscreen assertion reproduced the disabled action on the baseline. The corrected Release export built with 13 existing complexity advisories and passed seven offscreen and source quality tests. The offscreen check covered the row preview, a hidden checked project, held choices, absent tools and a same-path checkout replacement. The 1.7.2 development pin and bundled archive identity verified. The regenerated user manual matched the build output and only its project selection page changed visually. Evidence is under `artifacts/project-row-apply/`.

The authoring changes require a fresh framework identity. In the disposable draft rehearsal, the builder generated and verified a fresh kit, Manager checked its links and all nine skill layouts, and both archive tests passed. The rehearsal used a test-only version and archive. Use the reviewed 1.7.4 guidance as the baseline when preparing the next release so its cryptography decisions carry forward.

The broader Release run on the first proposal matched all 497 discovered cases by assembly, name and multiplicity. It passed 495 cases in 8 minutes 13 seconds with zero skips. The two archive tests rejected the unpublished authoring bytes under the existing version. Both passed in the separate draft rehearsal. Only the Manager source and offscreen test changed in the correction. The seven current checks cover that delta.

**Resume.** For the live Windows check, open a development build with disposable projects and all boxes clear. Select a row by mouse and by keyboard and confirm **Apply framework** names that project in the preview. Check another row, filter it out and confirm the preview still identifies the checked project. Close the preview and verify project files are unchanged. Installer publication and framework archive approval remain separate.

### Manager 1.8.10 edited framework review

Ruben authorised a local Windows installer to test the edited-framework review. Use the reviewed Manager changes in `9427b64`, increment the product version, and update the shipped guides. Manager bundles the indexed 1.7.2 kit. The development pin has separate approval and remains at 1.7.2.

**Preflight.** The working authoring folder includes two draft UI documents that differ from frozen 1.7.3. Stage the exact indexed 1.7.3 authoring inputs only in the package export and run the ordinary packaging verification there. Review the version, guide, export, package and setup changes in a Focused review. Run the noninteractive inventory and exercise isolated setup and in-place upgrade from 1.8.9. Ruben owns the normal installed-app test.

**Focused review.** The independent reviewer approved the exact 380-input package proposal `032ffad236921cf52b4e7148c3fd5cf54d87f3ebf62953d6756f44f332762f75` against `9427b648814ab10dc9ff7885b07373189eff52dd`. The two authoring files in this export match their frozen 1.7.3 archive bytes. The working draft, release archive and development pin retain their existing files. The reviewer also verified the generated installer sets and isolated upgrade evidence.

**Verification.** The exact export passed the 1.7.3 authoring and 1.7.2 pin checks. The Release build completed with 13 existing complexity warnings and zero errors. All 499 discovered tests passed, including the offscreen framework review. The isolated setup passed installation, upgrade from 1.6.2, repair, locked-file cases, removal, reinstall and shortcut checks. The direct isolated upgrade from 1.8.9 matched all 31 installed payload files and confirmed the new review action in the executable. Evidence is under `artifacts/manager-1.8.10/`.

The local Windows installer is `releases/1.8.10/PraxisManager-1.8.10-x64.exe`. Its SHA-256 is `3716436F54E8F63C201BEBC3D08166474D467379055A8678A5E2C361F0647DB4`. All five package checksums were verified at the final path.

**Resume.** Ruben can run the standard 1.8.10 installer over 1.8.9, then choose the edited 1.7.4 under **Manage frameworks → Use as current**. Verify that the warning lists the changed paths, then review the contents, choose a new version and select **Add and use framework**. Live installed-app acceptance and standard Windows registration are pending.

### Manager 1.8.11 edited framework library

Ruben reached the edited-file warning in the installed 1.8.10. His local 1.7.4 registration points into the protected Praxis kit archive. Choosing that library was rejected while creating a draft, before the review window opened. The failure went to the Manage frameworks footer.

**Correction.** Continue directly to the draft review after approval. Reuse an ordinary writable source library. Use the Manager profile library for a protected source or a draft destination that fails with an I/O or access error. Show failed review preparation through the existing unavailable-framework dialog. Keep the approved file inventory, source recheck, separate version publication and normal registration and selection. Check the affected workflow with disposable libraries and keep installed-app acceptance with Ruben.

**Focused review history.** The read-only reviewer confirmed the archive path fix in proposal `983ac26dd53e3cdc5ed28f6c201e1ccbef12ffae5df0ec79e1c6fb2e80c4d266` and raised PL-01 because an ordinary library without create access lost its former alternate destination. The correction in `4d47ce2cf35e0083cf510fefb2fa36b63fd418292772b24ab64dfdcedbc7a4f3` adds a destination-only retry with a fresh source check, and tests both the alternate destination and refusal of stale approval.

**Focused disposition.** The independent reviewer closed PL-01 on `f72220f3a0cf07ca70880fb6dd2c8cb17d10f2518d4a739e5ed0b42de2909c06` against `9427b648814ab10dc9ff7885b07373189eff52dd`. The final correction retains destination selection in temporary sessions, where Manager has no profile library. The reviewer verified all 380 proposal inputs and checked the two generated setup roles, checksums and isolated upgrade evidence.

**Verification.** The Release export passed the 1.7.2 pin and frozen 1.7.3 authoring checks and built with 13 existing complexity advisories. All 499 discovered noninteractive tests passed. The offscreen check reviewed and saved a new current version from ordinary and protected libraries. It also checked cancellation, temporary destination resolution and a blocked profile destination. The source-change check refused stale approval before the alternate destination was consulted. The isolated setup passed installation, upgrade, repair, locked-file checks, removal and reinstall. The direct isolated 1.8.10 upgrade matched 31 installed payload files and both shortcuts. Evidence is under `artifacts/manager-1.8.11/`.

The standard package is `releases/1.8.11/PraxisManager-1.8.11-x64.exe`. Its SHA-256 is `E4A799480120B4EAD8AB3D364962FF0C56FD02ACA45D506118BBFE1950E0B6F2`. All five package checksums passed at the final path. The installer bundles framework 1.7.2.

**Resume.** Ruben can upgrade the installed Manager from 1.8.10 to 1.8.11, select his registered 1.7.4 and choose **Use as current → Yes**. The review should open directly with a draft under `%LOCALAPPDATA%\Praxis\Manager\frameworks`. Review both changed files and the excluded files, choose an unused version such as 1.7.5 and select **Add and use framework**. Confirm that the new release appears as current. Installed-app acceptance and standard Windows registration are pending.

### Manager 1.8.12 bundled framework 1.7.5

Ruben confirmed the installed 1.8.11 review works and requested a new Manager with 1.7.5 as the default. He moved the saved release into `kits/1.7.5`. Its manifest matches the ID registered by Manager. Check the exact release inventory and keep its existing bytes when adding the index entry. Build against 1.7.5 as the bundled default and retain the independent 1.6.2 compatibility baseline and 1.7.2 development pin. Use the indexed 1.7.3 authoring files for packaging verification in the isolated export, where the working authoring folder has separate draft edits.

**Upgrade scope.** An older Manager can have the new included release in its saved workspace. Adopt the alias when the registration identity matches the default. Keep other registrations and project choices. A conflicting identity for the same version cannot supply files and remains in workspace preferences. Check first launch and the registration transition offscreen. Verify an existing 1.7.2 project can move to 1.7.5 and roll back exactly. Run the package checks, noninteractive suite and isolated setup lifecycle. Use a Focused independent review of the kit, default selection, migrations and affected tests.

**Restart correction.** Before the 1.8.12 installer was delivered, Ruben reported that **Use as current** was forgotten on restart. Save the verified local release identity alongside other workspace preferences. Check it against the registered release on startup. If verification fails, use the included kit and report the reason while keeping the saved choice available for a later retry. Choosing the included kit or removing the saved release clears the choice. Save the choice before swapping the project view so a failed settings write leaves the current release intact. The included 1.7.5 is the startup default for workspaces without a usable local choice.

**Earlier review history.** The independent reviewer found BF-01 and BF-02 in `88db00b84267a5361e8898f827a612783f4882a7aee3c057f3d90d4c401ac27e`. The legacy fixture copied schema-2 module ordering, and the historical example's no-op used the new default. The reviewer closed both on `e75c134f445165dbd663db928235234e81cc6d7d70c903f6a25953a3b808ddab`, which passed nine focused checks and both isolated setup trials. Its broader inventory passed 498 cases with one legacy-adoption failure, BF-03. The tentative `00cebf7a9ea879412ec866fc57796fd51de2924ff7d29ea62b85d7ddd14962a2` did not compile because the explicit skill selection omitted the coding tool. Keep legacy inference coverage on 1.7.2 and check explicit selection on the new 1.7.5 default. Re-export and verify the combined package after the runtime correction.

**Focused disposition.** The independent reviewer approved the exact 406-input proposal `e90aadb11ccc8088e3e9b3501ffae0d007d5960bcd4297f43547ae35e1b69da1` against `9427b648814ab10dc9ff7885b07373189eff52dd`. BF-03 closed with separate legacy inference on 1.7.2 and explicit Codex skill selection on 1.7.5. The reviewer checked the persisted choice, restart verification, fallback, removal, reset, alias promotion and the save boundary between workspace settings and the project view. BF-01 and BF-02 stayed resolved.

**Verification.** All 500 noninteractive cases passed on the exact proposal, including the offscreen restart, failed settings write, missing release fallback and registration upgrade. The Release build had 13 existing complexity advisories. The packaged 1.7.5 kit has manifest identity `7616A8877AAF1A07FCBD6F74ED08671A53CEEA5AAB7D3D21FA69310840C83A34` and all 26 files match Ruben's archive. Both client layouts, the frozen authoring inputs and the 1.7.2 development pin verified. The files-only isolated lifecycle passed. The direct isolated 1.8.11 to 1.8.12 upgrade checked all 31 installed payload files, both shortcuts, the 1.7.5 default and the preserved 1.7.2 manifest. Evidence is under `artifacts/manager-1.8.12/`.

The local standard installer is `releases/1.8.12/PraxisManager-1.8.12-x64.exe`. Its SHA-256 is `4DB64B31846946CDFED04245D67BD770ACA953A75AE0490F3C34070AFE5F665D`. All five package checksums passed at the final path.

**Resume.** Ruben can upgrade from 1.8.11 and confirm the startup default is 1.7.5. Select a different verified local release, choose **Use as current**, and close and reopen Manager. The same release should be current. Select the included version to return to the default. Live installed-app acceptance and standard Windows registration are pending.

### Manager 1.8.13 single framework delivery

Ruben requested framework 1.7.5 as the sole framework shipped with Manager and approved replacing the Praxis development pin. Use the already indexed 1.7.5 archive without changes. The 1.8.12 preview for this checkout showed 18 managed file updates and the updated receipt, with zero additions, removals or conflicts. Applying it through Manager preserved the project and adoption IDs. The pin verified 1.7.5 with 24 files and all nine skills, and a repeat preview offered no changes. The prior independently verified disposable upgrade and rollback covered the same releases.

Remove the full 1.6.2 framework from the executable. Manager rejects a 1.6.2 kit or project receipt and can still read its saved registration metadata. The 1.7.5 manifest provides the shared ownership contract. Preserve the existing identity checks for the included kit and the exact schema-1 module ordering for the other supported 1.x releases. Verify the executable has exactly the 26 current framework resources and the setup payload has the same framework bytes. Keep the 1.7.2 checkout upgrade and restore scenario in a disposable test. Use a Focused independent review, the noninteractive suite and isolated setup trials. The 1.6.2 installer used by a historical setup test is a separate fixture.

**Focused disposition.** The independent reviewer verified all 406 inputs in `3981de71db4ec2626009f507754bb28e6ef0db18173a259f08376d951e1bbf60` against parent `9427b648814ab10dc9ff7885b07373189eff52dd`. SF-01 closed after the Manager guide was corrected to describe the retired release accurately. The reviewer independently checked the managed development files, archive bytes, schema-1 module validation, package resource inventory, binaries, manuals and isolated setup logs.

**Verification.** All 502 discovered noninteractive tests passed on the exact proposal. The new engine verified the actual 1.7.5 development receipt, all 24 managed files and all nine skills. Its repeat preview found no pending changes. Package verification checked that the published executable contains the exact checked engine and all 26 embedded 1.7.5 resources. The isolated payload has one framework directory and the same 26 files. The files-only lifecycle and direct 1.8.12 upgrade passed, including 31 payload comparisons, shortcuts and removal. Evidence is under `artifacts/manager-1.8.13/`.

The standard local installer is `releases/1.8.13/PraxisManager-1.8.13-x64.exe`. Its SHA-256 is `64202A48466315F8B5049D473B1F7DD30721B17EB7470822CDD75D65ED8FE4E2`. All five package checksums passed at the final path.

**Resume.** Ruben can run the standard 1.8.13 setup over 1.8.12 and verify the included release in **About** and the Praxis checkout's installed version on its project row. Standard Windows registration and installed-app acceptance remain separate.


## Manager 1.9.6 with framework 1.7.6

Ruben authorised 1.7.6 as the only kit shipped with Manager 1.9.6 and as the development pin for the Praxis checkout. The ordinary engine preview and apply updated the Architecture Review skill and the receipt in the checkout. The receipt preserved the existing project and adoption IDs and the Codex selection. The repeated preview found nothing to apply. The pin verified all 24 managed files and nine skills against the approved 1.7.6 kit. The kit review and rehearsal are in [Plan 005](005-praxis-code-quality.md#framework-176--source-organisation-in-architecture-review).

- **Focused review** Independent static review accepted `e9dca51b96eb6417c9a08074778699aac27350aa6d585a514b0d89960d35aa89` and verified all 447 inputs. Test, normal package and trial exports matched all inputs. The kit manifest is `3866F5AED5D1E16B52C4ED0F1CAAE732CB28D128ADDE1BC121D248E46762E987`. Its publication and the prior suite cover the unchanged operations. The 1.9.6 verification covers the new default, external library selection, project upgrades, pin, adapters, offscreen Manager and source checks.
- **Tests and setup** All 45 selected Release cases passed with none skipped. The files-only isolated test upgraded from the established 1.6.2 baseline and passed installation, repair and removal, including collision and edited-file checks. The installer used a temporary profile with Windows registration disabled. Verified all 26 exact embedded framework resources in the trial application published from the same inputs and exactly one framework directory with those same 26 files in setup. The normal packaging target verified only 1.7.6 is embedded and refused unexpected payload paths by design. Archived kits stay available for historical verification and explicit local selection.
- **Local installer** The standard x64 installation set is in `releases/1.9.6/`. All five payload checksums match. The installer reports 1.9.6 and has SHA-256 `653D6AEC839DC7A77AC147DDDC018F92F4EEE8C3DE171A0A3C8D5CE522BAF525`. Setup and build verification records are under `artifacts/manager-1.9.6/`. Both updated PDFs were rendered and the revised pages inspected.
- **Resume** Run the standard installer when ready for the workstation trial. Check the application version in **About** and select the included 1.7.6 release in **Manage frameworks** if the workspace already uses a selected local release. Live Manager acceptance and publication remain pending.

## Praxis by Mannstaedt

On 27 December 2026, Ruben chose **Praxis by Mannstaedt** as the application display name. The title, About dialog, setup display labels and [current application guide](../../../docs/Manager.md) use the new name. Setup continues to recognise the existing per-user location and Start menu shortcut. The original project credit remains in About and the README.

The Release build and all 23 focused checks passed. Both bundled PDF guides were regenerated from their current Markdown sources and visually checked. Independent Focused review accepted the scoped proposal. The isolated files-only setup passed the upgrade from 1.6.2, repair and removal with Windows registration disabled. Evidence is under `artifacts/praxis-brand/`.

The existing standard 1.9.6 installer was published before this display-name change. Verify the setup name, installed window title, About and the offline guides in the next authorised standard Windows acceptance trial.


## Praxis by Mannstaedt 1.9.7

The [user manual](../../../docs/manuals/Praxis-User-Manual.pdf) and [administrator's guide](../../../docs/manuals/Praxis-Administrators-Guide.pdf) use screenshots from 1.9.7 and are included in the standard Windows setup. The [product brochure](../../../docs/marketing/Praxis-Product-Brochure.pdf) is a separate publication. All 19 pages were rendered and inspected. Navigation, links and published PDF bytes passed verification.

**Focused review and verification.** The independent reviewer found no blocking issues in proposal `0D0EBA0808D0C84EF02A35BFE96F8F8695151A0AD3A30B09A46284D5368873A2`. The Release build and all 26 selected tests passed. The development pin verified all 24 managed files and nine skills at 1.7.6. Standard packaging checked the single embedded 1.7.6 framework, and all 26 framework files in the isolated setup matched the archive. The files-only trial passed installation, upgrade, repair, reinstall and removal with Windows registration disabled. Evidence is under `artifacts/praxis-1.9.7/`.

**Local installer.** All five payload checksums match at `releases/1.9.7/`. The installer reports Praxis by Mannstaedt 1.9.7 and has SHA-256 `4E3E97A9F0FA63F7B26088EB24DA7D7B4A978CC97A99C70B3297995B2785A27F`.

**Resume.** Ruben can run `releases/1.9.7/PraxisManager-1.9.7-x64.exe` to check the setup, installed window title, **Settings → About** and both guides in **Settings**. Normal Windows registration and installed-app acceptance are pending.


### Restore the main window header height

Ruben’s installed 1.9.7 comparison showed that the two-line brand had raised the main header from 74 to 87 device-independent pixels. Reduce the vertical padding and use a 74-DIP minimum. The brand, byline and header controls fit within the restored height at the default and minimum window widths, and the header can grow for larger content.

**Focused review and verification.** The offscreen regression assertion reproduced 87 DIP before the XAML correction. Both height assertions passed on the updated proposal. The independent Focused reviewer found no blocking issues in MainWindow.xaml (F19778CB2A1614C4D0A623351F19804B4F11B6B743C32AD414342A9E31D93CC1) and DesktopTests.cs (C64BCA2BA2F33A60ED42C4FBDD489070F30490DD4D9FA48EB270514AAD3E38CB). Seven initial cases encountered file-permission failures under the sandbox. The same 24 desktop and source checks passed with standard permissions in the disposable workspace, with zero skipped. Evidence is under `artifacts/praxis-1.9.7/compact-header/`.

**Same-version installation set.** Ruben authorised a new normal Windows install set at 1.9.7. Independent Focused review approved proposal `5CFF0ADB29CA1B90E378F472A81BF34620099AB5B95364BCA54AE6A051CCF3E3`. Across both frozen exports, the prior 433 other source paths match byte for byte, and only the two approved header files differ. The exact-source builds verified the 1.7.6 kit and both guides.

**Setup verification.** The files-only lifecycle passed with Windows registration disabled. A separate disposable reinstall from the previous 1.9.7 to the compact-header 1.9.7 replaced the executable with the expected new bytes, reused the uninstaller and removed the application through it. Evidence is under `artifacts/praxis-1.9.7/compact-header/`.

**Local installer.** The normal x64 installer is `releases/1.9.7/PraxisManager-1.9.7-x64.exe` with SHA-256 `27FF70A4AE2BBEE8D22234E0E46DF857D436FC52B292BCFD3EA42384CC14FD58`. The previous set is retained at `releases/1.9.7.previous-17c0e6dbd95c4f5fa44719310d320fe5/`. All five payload checksums match in both sets.

**Resume.** Close the running Manager and run the revised standard installer over the current 1.9.7 installation. Open Manager and compare the shorter navy header with Ruben’s 1.9.6 reference. The two-line branding should fit above the project list. **Settings → About** should continue to show 1.9.7. Normal Windows registration and installed-app acceptance remain pending.

## Praxis by Mannstaedt 1.9.8

The standard Windows x64 installation set in `releases/1.9.8/` includes the Plan 009 corrections, framework 1.7.6 and both updated PDF guides. The separate product brochure also shows 1.9.8. All 19 publication pages were rendered and inspected. Navigation, links and published PDF bytes passed verification.

**Focused review and tests.** Independent review approved source proposal `6D00E30535C7F272130775962D6D21E4DDF3874349765A6C3C8375F1D95A6FC9` and both setup sets. The code, tests, build, setup and kit sources match the verified Plan 009 export, allowing for line endings and the version declaration. The Plan 009 suite passed all 565 cases. All 41 selected Release tests passed on the 1.9.8 proposal, with zero skipped. A separate offscreen capture verified the window and illustrations at 1.9.8. The 1.7.6 development pin verified all 24 managed files and nine skills.

**Setup verification.** The isolated files-only lifecycle passed installation, upgrade from 1.6.2, repair and removal. A separate 1.9.7 to 1.9.8 trial verified the upgraded executable, guides, all 26 archived 1.7.6 files and reuse of the uninstaller. Removal passed. Both trials had Windows registration disabled. The normal packaging target verified that 1.7.6 is the only embedded kit. Evidence is under `artifacts/praxis-1.9.8/`.

**Local installer.** All five payload checksums match at the final path. The installer is `releases/1.9.8/PraxisManager-1.9.8-x64.exe` and has SHA-256 `B05B0844E393653B687B7D96642DEBB696C1E26ECE63AAE4425339F53168CEB4`.

**Resume.** Close Praxis, run the standard installer over the current installation, and verify 1.9.8 in **Settings → About**. Use a disposable project for the [Plan 009 installed-app test](../completed/009-code-review-corrections.md#final-user-test-instructions). Normal Windows registration and installed-app acceptance remain pending.

### Guide cover artwork

Ruben approved Smooth Electric Blue Plates with the blue reflection removed from the black base. Both guide PDFs in `docs/manuals/` use the approved covers. MuPDF and Poppler rendered both covers. Compared with the selected proof, the pixel changes are confined to the base of each cover, including its antialiasing margin. All 17 pages retain their text, screenshot placement, links and bookmarks, and the guide interiors are pixel-identical. The reproducible rendering and comparison are in `artifacts/praxis-smooth-electric-blue/`.

**Same-version installation set.** Ruben authorised the final guide PDFs and the Smooth Electric Blue Plates branding for the header, Windows executable icon and shortcuts at 1.9.8. The WPF header and the nine-frame Windows icon use the same drawing. Both installed shortcuts derive their icon from the executable. The in-app title strip measures 74 device-independent pixels at the default and minimum widths.

**Focused review and verification.** The independent reviewer approved source proposal `443BA5FE799668E6FB9DA06F6B65B394B59E9FB8BAD2733D2A42C338721B125C` and both setup sets. Seven paths differ from the prior 1.9.8 proposal, including two PDFs and the plan record. All 41 selected Release tests passed, with zero skipped. The 1.7.6 pin and exclusive framework bundle verified. Both setup binaries and the app contain the exact nine approved icon frames. The approved PDFs match the companion and installed bytes. The isolated lifecycle and a separate 1.9.8 to revised 1.9.8 reinstall verified the two shortcuts, reuse of the uninstaller and successful removal. Windows registration was disabled in these trials. Evidence is under `artifacts/praxis-1.9.8/electric-brand/`.

**Local installer.** The revised standard set is at `releases/1.9.8/`. The installer SHA-256 is `97DD99BC8E951C68577587DCF67D5D4CC5977BE8B3024D6C98AF64F783F74C03`. The previous set is retained at `releases/1.9.8.previous-cd17d6fe31df4a9a9d2f95c5ba361da6/`. All five payload checksums match in each set.

**Resume.** Close Praxis and run the revised standard installer over the current installation. Confirm the electric-blue Windows shortcut and compact branded title strip, then open both final guides from **Settings**. Normal Windows registration, visible shell icons and installed-app acceptance remain pending.

### Blue controls and Windows shortcut refresh · 1.9.8

Ruben reported a green desktop shortcut after the artwork update. Both installed shortcuts had an implicit icon location. The installed executable already contained the nine approved blue icon frames. Setup now supplies `Praxis-ElectricBlue.ico` from the same artwork and points the Start menu shortcut, the optional desktop shortcut and Installed apps at that file. This gives Windows a new icon path without clearing the system icon cache. The application uses blue for actions, selection, progress, managed status and review labels. About uses the compact header artwork. Warnings and conflicts remain amber.

**Focused verification.** The 1.7.6 pin verified 24 files and nine skills. Eleven of 438 source paths differed from the previous reviewed installation set, including the plan record. The changes affect the WPF client, setup, their tests and instructions. The engine and framework inputs were unchanged. All 41 selected Release tests passed with none skipped, including desktop behaviours, source quality and repository checks. An initial test of a detached badge read the default style. The corrected test reads the rendered project rows. The palette scan found no green accents in 29 offscreen renders or 45 source colours. Primary text on blue has 7.39 to 1 contrast. Both installer builds verified that the application supplies only framework 1.7.6.

**Independent review.** Reviewer `review_blue_ui` accepted proposal `B230A0EAC68D1E36894C1085862CB2418812DE4C3102DDAC190D2A0B8ACC0166` with a minor test logging observation. The final source ledger `0FDCE39EFEBBA379F0C83459754F29FFEEAA1CB59CBE70D9F75F4BEF5EED8413` on parent `c4a90fec25f1b7787a1dbbb411a181acda28588f` changes only that log from the first accepted proposal. The reviewer confirmed BLUE-01 resolved and accepted the final proposal and both rebuilt sets with no open findings. All 41 tests and both isolated setup scenarios passed again.

**Setup.** The files-only trial covered the upgrade from 1.6.2, desktop selection, repair of a missing icon, locked files, shortcut ownership and removal. A separate 1.9.8 reinstall changed both shortcuts from implicit icons to the explicit blue file, preserved the 31 expected payload files and reused one uninstaller. Both installers and the installed application matched all nine approved frames. Registration stayed disabled. The standard installer is in `releases/1.9.8/` with SHA-256 `4A651F15B1DE93A9A7BCAB4891973EEE716CD635A8F2757892D4B3F20DE7E3DA`. All five payload checksums passed for it and the preceding set in `releases/1.9.8.previous-2fe89a800b0f408897c958c6474b6cce/`.

**Artifact cleanup.** Removed disposable builds, review copies, test installations and superseded artwork proofs. Retained the 1.6.2 setup fixtures, project assessment and linked diagnostic report. Earlier reports, local kit source copies, publication scripts and icon tools are in `artifacts/Praxis-reference.zip` at their original relative paths. All 720 entries were checked against their sources. The current evidence and screenshots are in `artifacts/praxis-1.9.8/blue/`.

**Resume.** Close Praxis, rerun the standard installer and select **Create a desktop shortcut**. Check the desktop and Start menu icons, selection, controls and **Settings → About**. Live shell display, Windows registration and installed-app acceptance remain pending.

### Portfolio and guide artwork · 28 December 2026

Ruben requested a company-facing account of the engineering improvements a team can make with Praxis. The [brochure](../../../docs/marketing/Praxis-Product-Brochure.pdf) follows an illustrative order retry through all nine skills. The [case study](../../../docs/marketing/Praxis-Engineering-Case-Study-Revised.pdf) separates the controlled submission exercise from the architecture changes in [Plan 008](../completed/008-praxis-architecture-follow-up.md) and the isolated Ledger and AegisSync trials. Both have Markdown editions. The two guide PDFs use the application icon and six updated offscreen illustrations. Their wording is unchanged.

**Focused documentation checks.** On Windows, starting at `4cc826e`, the 1.7.6 pin verified 24 files and nine skills. The disposable offline replay from `ee3dc51` reproduced 11 passing checks, both expected regression failures and 17 corrected checks. It did not commission another independent review. Nine distinct Release cases passed across the illustration and assessment runs. One sandbox run reported changed file permissions in the disposable demo folder. The same five cases passed outside the sandbox. The final offscreen guide check passed and both Manager and test outputs match the new source PDFs byte for byte. Existing CA1502 advisories remain. Evidence, rendering scripts and checks are in `artifacts/portfolio-20261228/`.

All 24 pages were rendered and inspected. Checked the application icon on each page, guide contents and return links, PDF bookmarks, Markdown agreement, revision-specific source links and setup references. The five existing 1.9.8 release checksums still match. No application, framework or setup behaviour changed.

**Editorial review.** Revised both portfolio documents for a hiring manager. The brochure now proposes comparing the same change with and without Praxis. The case study distinguishes Ruben’s decisions, the assistant’s work and the results of the isolated trials. The comparison remains a proposed pilot. Verified the requested opening in Markdown and PDF, inspected all seven revised pages and checked their final renders, bookmarks, links and agreement with the source text.

**AI engineering brief.** [Would you approve this refactor?](../../../docs/marketing/Praxis-AI-Engineering.md) leads into a [review exercise](../../../docs/marketing/Praxis-Review-Exercise.md) with a separate [answer and replay](../../../docs/marketing/Praxis-Review-Replay.md). The revised case study distinguishes intent to edit, WPF write paths and the specific regression test for data leaking between records. See the [editor standard](../../../kits/1.7.6/guidance/modules/ui.md#editable-controls-and-user-intent). All 26 files in Ruben’s supplied archive matched the 1.7.6 kit at `4cc826e`. The development pin verified all 24 managed files and nine skills.

**Focused verification.** In two separate exports of `4cc826e`, all three `PreviewMustBeCurrentOnBothSidesOfReservation` cases passed. Substituting the original preview at Transactions.cs line 324 failed only the branch change between validations. The refusal and missing receipt assertions passed but the history directory existed at QualityTests.cs line 309. Restoring the line gave three passes in each export. This comparison tests the code and the regression test. It gives no measure of model performance. The initial sandbox restore stalled. Both completed trials used the local package cache outside the sandbox on Windows x64 with SDK 11.0.101. Evidence, rendering scripts and the shareable ZIP are in `artifacts/lead-20261228/`. Inspected the seven revised PDF pages and checked Markdown agreement, bookmarks, icons, source ranges, current links and all five release checksums. No application, kit or release files changed.

**Next.** A comparison of agent reviews with and without Praxis remains a proposed trial. Keep the verified 1.9.8 set intact. Include the updated guides in the next authorised package and verify its installed copies. The preceding live shell, registration and installed-app checks remain open.

### Manager 1.9.9 · application header and private history

Ruben authorised the header and storage correction together and requested disposable migration tests first. The development pin at 4cc826e verified 24 files and nine skills. Keep framework 1.7.6. Two offscreen checks passed for the header at wide and narrow sizes and for the project view.

Focused architecture review found that Checkout selected the first ancestor outside the worktree because Transactions used same-volume renames for both publication and durable storage. This put application records in the parent of a development checkout. Checkout must resolve the Windows user's data directory and recognise the old location during transition. Transactions owns verified migration under the existing reservation, publication and restart recovery. Assessment and guidance writers must use the same history. Test fixtures own disposable profiles. Keep archived development material separate from installed state.

Verify discovery without writes, migration and restart between drives, refused conflicts, recovery and both rollback points before touching live records. Run the automated suite because the writer serves all lifecycle operations and the fixtures change across suites. Keep implementation review Focused on the header, history, callers, tests and documentation. No release, live desktop or project installation is authorised here.

**Scope confirmed.** Ruben selected the 1:2 header preview. At 1,190 pixels the 85 and 170 pixel gaps adjust with the alias. Only the exact live rollback slot may move after verification. Leave the 12 old trial slots and the separate development archive untouched.

**Verification and correction.** The first Release run passed 572/572. The earlier isolated setup trial passed with registration and desktop launch disabled. Independent Focused review history199-1 of 4cc826e77806712bf3d1b961596568448dbe67ac-9993d81e93d00e4d74c03ea78024cf7b57ed349e blocked on four cases. HIST-01 and HIST-02 reproduced archived uninstall and clean reset failures. The correction validates standalone archive identities separately and checks displaced chains without granting a new adoption access to them. HIST-03 keeps a directory-bound inventory during retirement and resumes after deleting individual files. HIST-04 records the identity of the prepared sibling before publication and checks it before removing a matching file during recovery. The tests now exercise a same-byte collision and an interrupted genuine rename on separate drives. A focused Debug run passed 23/23 including the source quality check, with an additional 3/3 screenshot checks. The actual offscreen WPF header matched the approved preview pixel for pixel. Current evidence is under `artifacts/praxis-1.9.9/`. Recheck affected workflows and the new package on the corrected source and obtain independent correction review before migration.

**Second correction.** Release passed 66 selected checks. Review history199-2 of 4cc826e77806712bf3d1b961596568448dbe67ac-9165545109a71c0880e6a30e83d3c6dfacacb75f closed HIST-01 through HIST-04 and found HIST-05 and HIST-06. Both failures reproduced before correction. The writer now records access and checks interrupted restoration stages for an unchanged lock when only routing changes. Cleanup retains its receipt until the selected old slot has actually been removed. Tests recheck permissions and retry after a competing file is preserved. The two current PDF manuals carry the tagline on all 17 pages. Ruben requested that the engineering case study keep its own tagline. Its original bytes are unchanged.

**Verified 1.9.9 candidate.** Independent Focused review history199-3 passed on 4cc826e77806712bf3d1b961596568448dbe67ac-4da38230cf4c2e4b045f78c9f2db9346a2ea083d. Both remaining findings were resolved. Checked all 442 exported inputs against the working and packaging copies before recording this result. The exchange passed structural validation. The first dependency audit after packaging found the single-file build's linker package in the restored inputs. A normal restore and Release rerun passed all 66 selected cases, including dependency checks, the offscreen header with changing aliases and the real D: to C: interruption and recovery trial. The 572-test run preceded the bounded corrections. The earlier complexity warnings remain advisory.

The final isolated upgrade, repair and removal run passed 48 checks with registration and desktop launch disabled. Verified all five checksums in the local candidate, isolated setup and existing 1.9.8 set, including byte agreement of the two new guides with the installed trial payload. See `artifacts/praxis-1.9.9/` for `verified.trx`, `setup3.log`, `review-3/exchange.json` and `candidate/1.9.9/`.

**Authorised migration.** After the disposable trials, moved only the Praxis checkout's three files into the current user's Manager history. All 34 original files matched their recorded hashes across the two locations, including the 31 files in 12 obsolete trial slots left in place. The archive was left alone. Reopened the rollback preview in a fresh process and verified the same preview identity. The development pin still verifies 1.7.6, 24 files and nine skills. No framework change was applied.

**Next.** Use Manager 1.9.9 or later for this checkout. Normal Windows registration, visible desktop acceptance, workstation installation and publication remain separate decisions. The candidate has not replaced a release.

### Standalone technical introduction

[Making AI-assisted changes reviewable](<../../../docs/marketing/Making AI Assisted Changes Reviewable with Praxis.pdf>) uses the queued-message illustration to explain project rules, independent review and framework adoption. The [Markdown source](<../../../docs/marketing/Making AI Assisted Changes Reviewable with Praxis.md>) and four A4 PDF pages match. Inspected every rendered page and checked the footers, four bookmarks, four linked sources and cited guide headings. The checked-in framework still matches the 1.7.6 kit at `4cc826e`, previously compared with Ruben’s ZIP. The development pin verified 24 files and nine skills. Use the Markdown as the source for a future revision. The comparison described in the paper is a proposed pilot.

### Manager 1.9.9 · renamed guide files

The local candidate and isolated trial install [Praxis User Manual.pdf](<../../../docs/manuals/Praxis User Manual.pdf>) and [Praxis Administrator Guide.pdf](<../../../docs/manuals/Praxis Administrator Guide.pdf>). Manager’s Settings commands and setup’s finish page use the new names. Upgrades keep previous guide copies under the existing uninstall record. The uninstaller checks access to both sets of filenames.

Independent Focused review passed for parent `4cc826e77806712bf3d1b961596568448dbe67ac` and tree `a4c1ba17de38d7bc23f1dfec744789ea4ffbd2e3`. The prior history findings retain their dispositions. Four focused Release cases passed, covering package replacement with either set of names, Manager’s offscreen checks and source quality. The files-only lifecycle passed. A separate isolated upgrade from the earlier 1.9.9 verified path collision refusal, both new guide copies, refusal while a prior guide was in use, and removal of both sets of guides. Matched the guide bytes to the current source, verified all five package checksums and retained the previous local packages.

The candidate is in `artifacts/praxis-1.9.9/candidate/1.9.9/`. See `artifacts/praxis-1.9.9/guide-filenames/` for review identity, focused tests and setup logs. The next acceptance step is the separately authorised workstation check, including the PDF opening actions and standard registration.

### Remove the standalone rehearsal project

Ruben authorised removal of the console rehearsal, its documentation and tests for the retired commands. The existing xUnit project now owns the development receipt check, isolated setup and client discovery scenarios, and the fresh-process recovery test. The test executable uses private child processes for recovery and subprocess isolation. The package target runs the existing embedded framework test for the selected release and checks both client layouts.

The original development receipt check passed before edits. The focused Release run passed seven cases covering the new receipt check, embedded kit and client layouts, exact source inventory, offscreen Manager, package replacement and fresh-process recovery. The complete suite is warranted because the subprocess launcher serves tests across the solution.

Both current case study appendices describe Manager and have had the console rehearsal removed. Verified the first four PDF pages against their earlier text and links and matched the updated appendices to the editable sources.

Independent Focused review passed for parent `4a23c0af1c8735be93361912092f0ba3e7a7fa16` and tree `637547304e843e1328e15109103523d3de9ddd60`. TRIAL-01 is resolved. The 16 fixture cases for the removed review command were deleted, the 14 installation decision cases were unchanged, and the installer rule test passed with the revised fixture. Earlier findings retain their dispositions.

Both installer builds passed the selected-kit test, and a deliberately absent test failed the package gate. The isolated Windows setup test passed upgrade, repair, reinstall and removal. All five checksums and both guide copies matched in each generated package set. Evidence is under `artifacts/remove-praxis-trials/`.

The full noninteractive Release run passed 563 cases in just under 14 minutes, including the cross-drive history and fresh-process recovery checks. Two opt-in cases were skipped in that run. Setup passed separately with registration disabled. The native Codex and Claude inventory scenario remains available for a machine with both executables. The amended fixture was verified separately through the rule test that reads it.

The changes and installer candidate are local. Use the [verification guide](../../../docs/Verification.md) for subsequent checkout and packaging checks. The production candidate is under `artifacts/remove-praxis-trials/candidate/1.9.9/`. Workstation acceptance and publication remain separate release steps.

### Case study build instructions

The newer [Markdown article](<../../../docs/marketing/Guiding AI Coding Agents with Praxis.md>) and [PDF](<../../../docs/marketing/Guiding AI Coding Agents with Praxis.pdf>) are the single edition in `docs/marketing`. The README and handover link to both formats. The appendix uses PowerShell to publish and start Manager. The publish command produced the executable on a clean clone of the public default branch at `7929411`. The first four PDF pages render pixel-identically to the previous copy, and the appendix matches the Markdown text, commands and links.

### Manager 1.9.9 · refreshed workstation test candidate

Rebuilt from a clean export of `dev` at `c7b7b27c960baa7f5ba3bc9e3307bed9b5128ce9` for Ruben’s workstation test. Compared its tree with the accepted rehearsal-removal proposal. Only the documentation and handover differed, so the existing 563-case Release run covers the same executable and test inputs. The checkout receipt and both package builds passed the framework 1.7.6 checks.

The rebuilt isolated setup passed upgrade from 1.6.2, repair, reinstall and removal with Windows registration and app launch disabled. Verified all five checksums and both guide copies in the isolated and standard packages. At Ruben’s request, moved the complete 1.9.9 package to `releases/1.9.9/` and verified all five checksums there. The [standard installer](../../../releases/1.9.9/PraxisManager-1.9.9-x64.exe) has SHA-256 `5024935D44360BB89E4762D06E28F8CC69987D265C542BC9AC13169F6CDA3AA1`. The previous candidate and its checksums are retained under `artifacts/praxis-1.9.9/candidate/`.

See `artifacts/praxis-1.9.9/rebuild-c7b7b27/` for the build logs, isolated setup result and candidate record. The next step is Ruben’s normal Windows installation and registration test.

### Manager 1.9.9 · GitHub release

Ruben confirmed his 1.9.9 workstation test passed and authorised publication. [GitHub release v1.9.9](https://github.com/rmannstaedt/Praxis/releases/tag/v1.9.9) points to the exact tested source commit, `c7b7b27c960baa7f5ba3bc9e3307bed9b5128ce9`. The two release assets are the Windows installer and its standalone SHA-256 checksum. Verified the uploaded digests before publication and downloaded both assets again through their public URLs. The installer hash matched the verified local package and the downloaded checksum.

The public [README](https://github.com/rmannstaedt/Praxis#install) links to the executable and checksum. Its download section was published in `ad9feafadc7a356e3a0f4a4bd4028158a3c665bc`. The source for the download is linked by tag.

### Manager 1.9.9 · merge into master

Ruben authorised the merge of `dev` into `master` and selected the `dev` version of `README.md` for the sole conflict. [Merge commit dde51ae](https://github.com/rmannstaedt/Praxis/commit/dde51ae909b048d7dfe033bf68b184146aeeba62) has the exact tree of `dev` at `0433ae2`. The development receipt check passed, and the public README has the same file identity as `dev` and both release links. GitHub and local `master` point to the merge. The `v1.9.9` tag identifies the tested installer’s source at `c7b7b27`. This closes the 1.9.9 merge step.

The [Guiding article](<../../../docs/marketing/Guiding AI Coding Agents with Praxis.md>) and its [PDF](<../../../docs/marketing/Guiding AI Coding Agents with Praxis.pdf>) link to the public 1.9.9 installer and checksum in the appendix. The PowerShell instructions are unchanged. Verified the PDF link targets against the release assets, checked the rendered appendix and confirmed that the first four pages render pixel-identically.

### Product comparison · 30 December 2026

[Praxis and OpenSpec](<../../../docs/marketing/Praxis and OpenSpec.md>) and the [eight-page PDF](<../../../docs/marketing/Praxis and OpenSpec.pdf>) compare Manager 1.9.9 and kit 1.7.6 with OpenSpec 2.5.0. Checked the release sources, manuals and public project information. The development receipt and 13 targeted tests passed, including project selection, skill selection across both clients, batch outcomes, assessment holds, stale previews, downgrade and rollback. No timed adoption study or comparative coding trial was run.

Point 09 now distinguishes desktop proposal review from the quality of engineering advice. Points 15a and 15b separately cover shared specifications and independent deployment. Rechecked the release guidance and OpenSpec beta documentation. Verified 31 assessments, 68 internal PDF links and 108 source references against Markdown. Inspected pages 1, 4 and 5 and confirmed that the five other pages render identically to the original.

Replaced the introduction in both editions with Ruben’s approved wording. Verified that only the introduction changed in Markdown and in the rendered PDF. All 31 assessments, notes and link checks passed.

Next step if the comparison is refreshed is to recheck the cited releases, Desktop beta status and project visibility. Publication remains a separate decision.
