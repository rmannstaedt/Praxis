# A shared engineering framework for Codex

**Implementation proposal · 20 December 2026**

## Decision

Maintain one versioned source for the shared skills, standards and independent review tools. Install a **pinned copy** of the selected files in each application repository. Each project owns its engineering decisions, build commands, test environment and examples. A framework release proposes a reviewable update to those repositories. Every checkout continues to use the version recorded in Git until that update is adopted.

Start with a small local pilot. Prove that one upgrade preserves project rules and that one correction avoids an unnecessary Full review. Use the results to establish the dedicated framework repository before rolling it out across the portfolio.

This design follows the policy agreed in *AegisSync-Review-Transfer.md*. The commands and release numbers below illustrate the intended interface. The companion *Engineering-Framework-Pilot.json* contains an inventory and test inputs for implementation. No installer has been deployed.

## 1. What to bring across

The comparison covered the following committed revisions. The entry points and checklist were compared by Git blob identity. Differences warrant reconciliation even when the skill names match. Textual differences alone say nothing about which version is better.

| Project | Revision | Skill entry points | Local skill companions | Standards |
| --- | --- | ---: | ---: | ---: |
| AegisSync | `dev · 15c813a6` | 8 | 8 | 7 |
| Elena’s Business Ledger | `master · e49c5f48` | 8 | 1 | 12 |
| Cadenza Music Library | `main · 891b4760` | 8 | 0 | 3 |
| ChatGPT Project Archiver | `main · e1a4bc10` | 0 | 0 | 0 |

All eight `SKILL.md` files and the code review checklist have **three different versions** across the .NET repositories. The first migration therefore needs to reconcile nine paths per project. In Cadenza, the eight entry points contain 109 references to the old `.ai/` layout. Validate the destination of each reference. Some named standards have no corresponding file in that checkout.

### Extract the lesson and keep the original example

| Source | Reuse across projects | Keep with the application |
| --- | --- | --- |
| AegisSync | [Skill companions](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/plan-runner/references/project-guidance.md#L1-L22), staged work, isolated read-only review, evidence tied to the proposal, correction history and gate self-tests. | Endpoint roles, trust policy, production assembly rules, eight-suite map, service exceptions and historic remediation details. |
| Ledger | [Profile-based routing and four levels of guidance](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/AGENTS.md#L18-L62), [identity, snapshots and ownership](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/standards/domain-data-integrity.md#L33-L104), [provider-specific tests](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/standards/database-standards.md#L143-L150) and [deterministic fixtures](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/standards/testing-and-verification.md#L39-L52). | Lesson and invoice identity, payment rules, VAT policy, Google Calendar, SQLite recovery and printer semantics. |
| Cadenza | [State transition tests](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/standards/ui-mechanics.md#L34-L47), [compiled dependency checks](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/tests/Cadenza.Tests/ArchitectureBoundaryTests.cs#L11-L58) and the separation of unattended and [desktop-driving tests](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/AGENTS.md#L84-L87). | Disc identity, grid geometry, playback choices, search publication rules, SQL Server setup and desktop availability requirements. |
| Project Archiver | [Honest partial completion](https://github.com/rmannstaedt/chatgpt-project-archiver/blob/e1a4bc10d486b730d726c9f033a0c284761233c4/README.md#L63-L75) and a way to prove that a shared workflow can call a different build system. | Browser permissions, archive layout, media cache rules and [npm commands](https://github.com/rmannstaedt/chatgpt-project-archiver/blob/e1a4bc10d486b730d726c9f033a0c284761233c4/package.json#L6-L12). |

**An example of a rule worth promoting.** Cadenza once showed the orchestra from recording A while editing B. The shared UI rule should require the test to create state on A, switch to B, inspect B, discard and reopen it. The WPF guidance should discuss binding triggers and shared collection views. The Cadenza companion should identify the orchestra field and the relevant regression test. The CodeWeave equivalent would switch between two overloads and let the older result arrive last.

**A second example.** The ledger distinguishes the identity of a lesson from the values printed on an issued invoice. Promote the rule that a stable reference answers “which record?” and a historical snapshot answers “what was true then?”. Keep the invoice-specific fields local. Apply the same distinction to the identity of a reviewed Git proposal and the evidence recorded for that proposal.

## 2. Establish one owner for every file

### Shared source

The future framework repository should contain the eight workflows, applicable standards, a small module catalogue, the review policy and schema, reusable verification tools, tests, migration instructions and a release builder. Use one release number for compatible versions of all these components.

Start with the familiar names `implementation-plan`, `plan-runner`, `code-review`, `architecture-review`, `ui-review`, `refactor-planning`, `documentation-refresh` and `handoff-generation`. Keep common procedures independent of technology. Move C# examples, WPF bindings, provider behaviour and service recovery into optional references. A project with no UI can omit `ui-review` through its module selection.

### Installation in an application repository

| Location | Owner | Update rule |
| --- | --- | --- |
| `AGENTS.md` | Project | Create a short starter on an empty project. For an existing file propose a small integration patch. Keep the link to the shared entry point stable. |
| `.agents/project-profile.md` | Project | Owns human-readable boundaries, authoritative documents, business rules and exceptions. |
| `.agents/framework.json` | Project | Owns enabled modules, command identifiers, local test restrictions and explicit review obligations. Validate against a schema. |
| `.agents/skills/<name>/SKILL.md` | Framework | Install the same bytes in every project selecting the skill. |
| `.agents/skills/<name>/references/project-guidance.md` | Project | Reserved local companion. Preserve existing files. Create a minimal starter only where useful. |
| `.agents/skills/<name>/references/<shared-file>` | Framework | Manage only paths listed in the release manifest. Never replace the enclosing directory. |
| `.agents/framework/` | Framework | Shared entry point, review policy, applicable standards, schemas and templates. |
| `tools/engineering/` | Framework | Versioned gate and validation code. |
| `tools/project/` | Project | Build and test adapters, suite lists and local policy tests. May delegate to existing scripts. |
| `.agents/framework.lock.json` | Installer | Exact release, resolved modules, schema versions and content hashes of managed files. Commit with the installed files. |
| Plans, decisions, context, local standards, extra skills, solution entries, hooks and CI | Project | Preserve by default. Change through the project’s own migration when required. |

The framework owns an **allowlist of files**. Placing a local companion inside a skill directory is safe because the installer never claims directory ownership. A user-created skill remains local. A later name collision stops the proposed upgrade before writing.

Codex [discovers repository skills](https://learn.chatgpt.com/docs/build-skills#where-codex-loads-local-skills) in `.agents/skills`. Same-name skills can both appear, so avoid installing a second global copy. A [Codex plugin](https://developers.openai.com/plugins/build/plugins) is a useful future distribution option for people who only need the skills. For these projects, keeping the files, review gate and lock together makes the engineering rules reproducible on another PC, in CI and when reopening an older branch.

### Rule selection

Use the ledger’s four levels in every project. Hard requirements protect correctness and integrity. Project requirements identify the agreed technology and product constraints. Strong defaults allow an evidenced exception. Advice remains optional. A preference cannot become a blocking defect merely because it appears in a checklist.

Give each shared rule one authoritative definition. Skills reference that rule. A project companion adds its local application and test. If a local rule conflicts with a hard requirement, report both sources and resolve the conflict deliberately. When a project has a stricter acceptance requirement, preserve it. Review only the standards applicable to the project and task.

For example, the ledger and Cadenza can both select `database`. The ledger adds `sqlite` and Cadenza adds `sqlserver`. They share transaction and identity guidance, then run tests against the appropriate provider. Keep the SDK version in the consuming project. The inspected [AegisSync coding standard](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/standards/coding-standards.md#L36-L38) explicitly names .NET 11.

For the ledger, an initial project declaration could be as short as the following. Adapter names represent project functions to be implemented or mapped to existing commands. The schema defines a fixed set of supported fields.

```json
{
  "schemaVersion": 1,
  "modules": ["dotnet", "ui", "wpf", "database", "sqlite", "durable-files"],
  "verificationAdapter": "tools/project/Verify.ps1",
  "interactiveTests": "explicit",
  "independentReview": "requiredForImplementation"
}
```

The installer resolves common dependencies and records them in the lock. The adapter reports which tests ran, which were skipped and where the evidence can be checked. The shared gate controls acceptance. A project can add a stricter release rule without editing the shared runner.

## 3. Give developers one short workflow

I would start with a PowerShell 7 installer supplied in each release, using a local release directory for the pilot. This fits the existing Windows tooling and avoids adding an application dependency. Keep the installer separate from the code it installs. The release includes the file manifest, compatible schema versions, release notes, payload and migrations. A package must remain available by exact version.

The following **proposed commands** show the developer experience. The script runs from the selected release directory. By default all commands are read-only unless `-Apply` is specified.

```powershell
$kit = 'D:\Engineering\releases\1.0.0\Framework.ps1'
$project = 'D:\Visual Studio\Code Weave Visualizer'

# Preview a new installation, then apply the same selection.
& $kit Init -Project $project -Modules dotnet,ui
& $kit Init -Project $project -Modules dotnet,ui -Apply
& $kit Check -Project $project

# Inspect an existing project before its one-time adoption.
& $kit Adopt -Project 'D:\Visual Studio\MusicLibrary'

# Later, use the next release to preview and apply an upgrade.
$next = 'D:\Engineering\releases\1.1.0\Framework.ps1'
& $next Update -Project $project
& $next Update -Project $project -Apply
& $next Check -Project $project
```

**New project.** Detect candidate modules from the checkout, show the selected files, create missing project-owned starters once, resolve dependencies, install shared files and write the lock. A docs-only project can begin with planning guidance. Clearly show which verification and independent review capabilities are ready, missing or unconfigured. Never report acceptance while a required adapter or reviewer is unavailable.

**Existing project.** First inventory the current files, active plans, skill names, guidance, tests, CI and hooks. Compare the three workflow variants. For each meaningful difference, record one decision to promote it to the common source, extract it to a technology module, retain it locally or retire it with a reason. Present the proposed changes as a diff. Adopt only the reconciled paths. Even an identical pre-existing file needs explicit ownership transfer once. Keep existing skill names, solution entries, desktop restrictions and active plans working.

**Every checkout.** Check versions, file identities, skill names, profile schema, required references, retired paths, duplicate names, adapter availability and link targets. Running the installer twice with the same inputs must give an empty diff. A clean clone contains the shared procedures. Report any machine-local setup separately, including Codex availability and Git hook activation. Detect existing hooks before offering integration. Preserve their order and failure behaviour.

## 4. Upgrade safely and extend the system

Compare the last installation lock, the actual checkout and the target release **before writing any file**. Use explicit UTF-8 and line-ending rules for managed text so a Windows checkout does not appear modified merely because Git converted line endings. Preserve project-owned bytes exactly.

| Situation | Action |
| --- | --- |
| New managed path is vacant | Add it. |
| Current contents match the pinned version | Apply the target revision or leave the file unchanged. |
| A managed file was edited or deleted locally | Stop the update and show the difference. Extract the change or reconcile it upstream. |
| A new release collides with an unowned path | Stop and require explicit adoption or a different path. |
| A release targets a reserved local path | Reject the package. |
| A file is explicitly retired | Remove only a previously managed, unchanged file. Preserve companions and other local files. |
| A file is missing from an incomplete release | Reject the release. Never infer retirement from missing content. |

Validate paths, duplicate names, module dependencies and the complete payload first. Reject paths escaping the checkout, including through links. Prepare the change in a temporary location. Recheck the inputs just before applying. Keep recovery data for touched paths and write the lock last. On failure restore the previous managed state while protecting concurrent user edits. Detect interrupted upgrades on the next run. Do not stage, commit, push or change Git configuration implicitly.

Use patch releases for compatible corrections, minor releases for compatible additions, and major releases for incompatible contracts. Document changes in enforcement even when file formats are unchanged. Give incompatible upgrades a previewable migration and a rollback procedure. Return to the previous release by reverting the framework update as a unit, including its lock and any related project migration. Recheck compatibility before resuming the project.

### Example release

Suppose version 1.1.0 improves `plan-runner` and adds `database-migration-review`. Register the new skill with the `database` module, document its trigger and supply tests for adoption, activation, rejection and upgrade. The installer derives the selected list from the catalogue. It requires no per-project code change for an existing module to acquire the skill.

| Hypothetical upgrade after adoption | AegisSync | Ledger | Cadenza |
| --- | --- | --- | --- |
| Updated plan runner | Yes | Yes | Yes |
| New database migration review | No | Yes | Yes |
| Project companions overwritten | 0 | 0 | 0 |

For several repositories use a local list of checkout paths. One `Status` command should show installed release, target release, availability of required components and conflicts. A batch preview should produce one independent proposal per repository. Apply selected updates on each project’s development branch, run that project’s checks and keep the diff reviewable. A conflict in one project must leave that project unchanged and visible in the summary. Never fetch the latest framework during an ordinary build, review or Codex session.

### How improvements flow back

If a product uncovers a general mistake, preserve a small reproducer there first. Add a general regression case to the framework, implement the rule once, and test it against a project where it should apply and one where it should not. Publish one release and review the resulting project diffs. The feedback process works in both directions. A solution-specific fix can stay local indefinitely.

## 5. Preserve independent review without repeated full scans

A direct copy from AegisSync would import conflicting instructions. Its [code review](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/code-review/SKILL.md#L90-L98), [architecture review](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/architecture-review/SKILL.md#L62-L67) and [UI review](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/ui-review/SKILL.md#L53-L57) assume broad coverage unless the user restricts it. The [plan runner](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/plan-runner/SKILL.md#L77-L87) calls for a whole-solution review at closure. The [gate](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Invoke-Gate.ps1#L65-L78) recognises a dated remediation plan. A shared scope policy should replace these competing defaults in the migrated workflows, skill descriptions, templates, reviewer prompt, gate and tests.

**One decision per proposal.** Default to Focused for ordinary implementation, corrections and named requests. Honour general solution reviews and explicit Full requests. Record the rationale before automatically choosing Full for a binding obligation or an impact that cannot be bounded. A fresh session, more files, rejection, a full test run or plan closure alone cannot escalate scope. A Focused review can follow affected behaviour through every project.

Keep review scope, review purpose and test scope separate. The policy resolves explicit requests and requirements. The implementer records the impact assessment and the reviewer can challenge it. If a user explicitly limits a review to Focused and acceptance requires Full, complete the requested assessment and leave that acceptance requirement outstanding.

**Preserve proposal identity.** The current [review code](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Review.ps1#L109-L130) uses the field `scope` for the Git parent and proposed tree. Reinterpreting it as Full or Focused would break the [identity check](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Review.ps1#L81-L98). Introduce a versioned schema. Map the old identity to `proposalId` and add separate fields for `reviewScope`, `purpose`, `testScope`, `reason`, `planId`, `frameworkVersion` and the effective policy identity. Validate required fields against the request. Older receipts remain historical evidence. Missing scope cannot establish a Full verdict.

**Keep the review independent.** Verify the exact working-tree or staged proposal. Supply the reviewer with a pristine matching export, actual Git evidence, the applicable project rules and test results. Keep it read-only and separate from implementation. Reject mismatched evidence, missing mandatory checks and unresolved blockers. Give previous findings stable identifiers and require a disposition for each. A model outage leaves verification pending. CI can report the deterministic checks it ran.

**Close on evidence.** After a Full review identifies a local flaw, review the correction and affected readers with Focused scope. Explain which earlier conclusions still hold. Reopen incomplete areas. Issue a fresh decision for the final proposal and retain the actual scope. Require a new Full review when the policy demands one on that exact revision or new evidence warrants escalation. Keep live release and desktop tests separate.

## 6. Implementation sequence and exit criteria

| Stage | Work | Evidence needed to proceed |
| --- | --- | --- |
| 1. Reconcile | Compare nine workflow paths and the applicable standards from the pinned sources. Assign every meaningful difference an owner. | A decision table, the two-scope rules and a fixture for each conflict. No existing checkout changed. |
| 2. Prove distribution | In a disposable project install one shared plan runner and local companion. Upgrade it, add an optional skill, then repeat and roll back. | Identical local files, a zero-change second run, blocked local edits, successful recovery from an interrupted write and no unrequested hook changes. |
| 3. Prove review | Use a fake reviewer to test decision handling, then perform a genuine independent run on a small fixture. | A known defect is rejected, a correction passes, a stale receipt fails and both closure policies work. A simulated reviewer cannot supply real acceptance. |
| 4. Establish the shared source | After the pilot, publish the eight reconciled skills, selected standards, gate tooling, compatibility tests and installer together in a dedicated repository. | Two clean installations of the same selection produce identical managed files. A clean checkout requires no separate skills repository. |
| 5. Adopt incrementally | Begin with the ledger in a development checkout. Follow with Cadenza and use CodeWeave as the clean installation where available. Migrate AegisSync’s working gate after parity. | The ledger preserves immediate invoice preview and retry identity. Cadenza preserves the A-to-B regression and desktop restrictions. CodeWeave preserves symbol identity. AegisSync keeps all mandatory checks and adds no duplicate reviewer calls. |
| 6. Prove portability | Exercise a TypeScript fixture based on Project Archiver, then preview a shared upgrade across projects. | No .NET-only instructions apply to TypeScript. Required files update once, unrelated modules stay absent and each repository can roll back independently. |

### How to use the pilot data

*Engineering-Framework-Pilot.json* contains 78 selected file identities across four repositories, the proposed ownership decisions, 14 path cases and 16 review-routing cases. Use the repository and blob identifiers as historical comparison points. Recheck current files, active branches and uncommitted changes before adoption. The inventory never authorises an overwrite.

A small in-memory model matched the 30 expected outcomes. It also checked the nine existing workflow paths per .NET repository and the hypothetical database skill upgrade. These results validate examples of the decision rules. They leave the real installer, Windows filesystem behaviour, hooks, application tests and live independent reviewer to be proven during the pilot.

### First request for Codex

> Work in an isolated pilot directory. Read this implementation proposal and Engineering-Framework-Pilot.json. Treat the referenced application repositories as read-only sources. Start by comparing the three versions of each of the nine workflow paths. Record what belongs in shared procedures, optional modules or local companions, together with the reason for each choice. Flag only unresolved product or enforcement decisions.
>
> Build the smallest working installer pilot for one shared plan runner, a reserved local companion and an optional database skill. Use temporary Git repositories. Implement read-only preview, explicit application, conflict detection, version checks, rollback and a second run with zero changes. Implement review-scope selection as a separate pure function. Use the JSON cases as data-driven tests and add integration cases for interrupted writes and local changes between preview and apply.
>
> Demonstrate an ordinary correction after a Full rejection, an exact-final-revision Full requirement and a full test run paired with a Focused review. Report the observed results, limitations and the next decision. Keep live application repositories, hooks, account settings and remote repositories unchanged.
