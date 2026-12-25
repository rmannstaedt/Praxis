# How the nine skills fit together

**Framework 1.6.1 candidate**

Praxis now has a local candidate for nine workflows. Start at the [shared guidance](../framework/payload/framework/start.md). A project supplies its own requirements, examples and commands. The [catalogue](../framework/payload/framework/catalog.json) determines the shared files available to it. Every skill can be used on its own.

## Develop and retain a skill

The [development-branch comparison](Skill-Reconciliation.md) records the source choices and test cases for detecting lost behaviour. The [1.6.1 requirements comparison](Skill-Requirements.md) traces the restored checks for the eight original skills. The pilot comparisons below describe the earlier baseline.

Edit [the shared source](../framework/payload/skills/) and the relevant [standards and modules](../framework/payload/framework/). Keep a checklist beside its skill. The separately approved [development installation](../.agents/project-profile.md) remains in force until its own pin replacement. Companions and verification settings belong to each consuming project.

1. Change the catalogue version, migration notes and compatibility expectations together. Keep the existing contract and destination checks. Build from the repository root with `pwsh -NoProfile -File ./Build-Candidate.ps1`. The resulting directory in `artifacts/` is temporary.
2. Verify reproducibility and supported readers. Run Quality, All and the applicable independent reviews. Capture the precise source revision or proposal, compatible Manager version, verification reference and an independently retained manifest SHA-256. A digest identifies bytes and does not establish approval.
3. Only for approved bytes, load `. ./tools/project/KitArchive.ps1` and call `Add-VerifiedKit` with `-Store ./kits -Directory $candidate.directory -ExpectedId $trustedId -Revision $revision -Manager $reader -Changes $notes -Evidence $proof`. Verify the [index](../kits/index.json) and retain the whole new directory and index together under version control. The archive is append-only. Retrying identical bytes can finish an interrupted index write. Reconcile any conflicting directory or digest. Unindexed staging folders require inspection before removal.
4. Run `Get-PraxisSkillHistory architecture-review` after loading the script. Group by `revision` to find each distinct skill and reference set across releases. Each row gives the kit version, location and manifest digest. Compare the standards and selected modules separately when judging behavioural differences. [Manager](../installer/README.md#local-framework-releases) selects a coherent kit and its modules.

The archive begins at 1.5.0. Earlier local candidate folders include two different RC1 digests. The development lock identifies the reviewed MIT RC1. The other RC1 and the alpha are historical trials outside Manager 1.5.0 support. No complete pre-1.5.0 archive is claimed.

## Domain Analysis in 1.6.1

[Domain Analysis](../framework/payload/skills/domain-analysis/SKILL.md) is a new core workflow. One agent can check a decision, interview its owner when needed and pass the result to the calling skill. The profile can require strategic DDD. The [migration guide](../framework/Migrations.md) shows how to point to a project-owned record. The template is inside the skill so the installer never owns a project's answers.

| When | Follow the rule |
| --- | --- |
| Architecture Review and Refactor Planning | Identify who owns a decision, what crosses boundaries and which identities, exceptions and outcomes must survive. |
| Implementation Plan and Plan Runner | Link confirmed rules to acceptance examples. Resolve known choices once and carry open dependencies into the relevant stage. |
| Code Review and UI Review | Check positive and contrasting cases against observed behaviour, including error handling and recovery. |
| Documentation Refresh and Handoff Generation | Keep sources, earlier decisions, unresolved disagreements and resume conditions available to the next session. |

For a trial, give the agent two uses of one term with different consequences and no further answers. Check that the agent isolates the unsettled choice, continues independent work and leaves the record unchanged during a review. Then provide an authoritative decision and verify that the agent revisits only the affected cases.

## Decisions from the three versions

The [source comparison](Source-Comparison.md#compare-the-nine-paths) pins the three blobs for each row below. The [pilot reconciliation](Pilot-Reconciliation.md#differences-and-proposed-ownership) describes the differences and application regression cases. Stage 2 repeated the read-only audit across all four checkouts. All 78 selected identities matched, including three distinct versions of each of the nine paths. The review also compared the topics in seven AegisSync, twelve Ledger and three Cadenza standards. The Archiver inventory contains only the package manifest.

The last column describes what to verify when adopting a skill. Product-level checks remain with the product. The compatibility suite exercises the shared contracts and module selections. It cannot prove how a future reviewer will interpret prose.

| Workflow | Shared decision and reason | Project ownership and check |
| --- | --- | --- |
| [Implementation planning](../framework/payload/skills/implementation-plan/SKILL.md) | Capture outcomes, owners, rollback, material choices and verification per stage. A missing template should leave a usable planning outline. | Keep template, plan path and solution entries local. Try a missing template with a binding final obligation. |
| [Plan runner](../framework/payload/skills/plan-runner/SKILL.md) | Combine early decisions, stage reconciliation and correction history. Retire the automatic broad closure scan. The applicable rule determines what remains outstanding. | Keep project gates, mandatory suite maps, desktop waits and filing conventions. Resume an interrupted stage and verify a Focused limit leaves any exact-final obligation pending. |
| [Code review](../framework/payload/skills/code-review/SKILL.md) | Use the common route. Follow the return value to the next decision because a local assertion can miss a caller defect. | Keep the actual retry protocol and fixtures local. Compare a definite refusal with a lost acknowledgement and observe the next action. |
| [Supporting checklist](../framework/payload/skills/code-review/references/code-review-checks.md) | Retain identity versus snapshots, dependency, ordering, timing and contract checks. Move language and provider mechanics to modules. | Test a rename against an issued snapshot. Check a core-only selection omits platform guidance. |
| [Architecture review](../framework/payload/skills/architecture-review/SKILL.md) | Check dependency direction, authoritative state, projections and runtime ownership. A split or consolidation needs evidence of change cost or failure. | Keep real assembly edges, role maps and boundary suites. Follow a write into an unchanged projection reader. |
| [UI review](../framework/payload/skills/ui-review/SKILL.md) | Enable with UI. Test transitions, user intent and truthful progress. Put dispatcher, binding and shared selection mechanics in WPF. | Preserve the orchestra regression, desktop restrictions and local interaction rules. Edit A, inspect B, discard and reopen B. Compare saved and visible state. |
| [Refactor planning](../framework/payload/skills/refactor-planning/SKILL.md) | Start with justification and an explicit preservation boundary. Save a plan when warranted. Distinguish planning permission from implementation. | Keep tests and plan location local. Check that a planning request leaves production files untouched. |
| [Documentation refresh](../framework/payload/skills/documentation-refresh/SKILL.md) | Compare requirements and observed behaviour in both directions. Preserve stable IDs if code falls short. | Keep authoritative documents, status terms and locations local. Flag a broken link and a missing implementation separately. |
| [Handoff generation](../framework/payload/skills/handoff-generation/SKILL.md) | Carry the exact revision, evidence, remaining risks and next step into the existing record. A single history avoids divergent checkpoints. | Follow the actual context location. Resume with one skipped test and verify it remains outstanding. |

## One owner for each decision

- [Shared guidance](../framework/payload/framework/start.md) owns authority, rule selection and completion. Integrity and evidence obligations bind. The project owns explicit product decisions. Defaults admit a reasoned exception. Advice alone cannot block a change.
- [Engineering standards](../framework/payload/framework/standards.md) own state, identity, contracts, recovery, cohesion and verification. The source standards' language, storage, background work and UI techniques have separate module homes. Local SDKs, provider configurations, CI, interactive restrictions and operating procedures stay local.
- [Review policy](../framework/payload/framework/policy.md) defines the obligations. [Decisions.ps1](../src/Decisions.ps1) remains the sole routing function for pilot and candidate. [ReviewContract.ps1](../src/ReviewContract.ps1) adds binding sources, project obligations and evidence checks. It does not import the pilot simulator or the experiment's requirement for a Full first review. A first Focused review is valid.
- [Modules.ps1](../src/Modules.ps1) reads a strict declaration and resolves dependencies. [Bundle.ps1](../src/Bundle.ps1) derives the exact file list. Its only skill reference destination is the code-review checklist. All nine optional local companions are outside that list.

## Selection examples

| Requested modules | Also available | What stays out |
| --- | --- | --- |
| None | Core with eight skills including Domain Analysis | UI review and all technology guidance |
| [UI](../framework/payload/framework/modules/ui.md) | Core and UI review | WPF and .NET |
| [WPF](../framework/payload/framework/modules/wpf.md) and [SQLite](../framework/payload/framework/modules/sqlite.md) | Core, [UI](../framework/payload/framework/modules/ui.md), [.NET](../framework/payload/framework/modules/dotnet.md) and [database](../framework/payload/framework/modules/database.md) | SQL Server, services and durable files |
| [SQL Server](../framework/payload/framework/modules/sqlserver.md) | Core and database | SQLite and UI |
| [Services](../framework/payload/framework/modules/services.md) and [durable files](../framework/payload/framework/modules/durable-files.md) | Core | Platform, provider and UI guidance |

## What remains local

AegisSync keeps its endpoint roles, service guarantees, recovery decisions, reviewer prompts, existing suite selection and gate. The legacy lower-case `scope` is the parent-tree identity. The [migration contract](../framework/Migrations.md) preserves it as `proposalId` only. Validate enforcement parity before replacing any gate.

Ledger owns its invoice identity, immediate preview, payment, calendar and provider guarantees. Cadenza keeps disc identity, grid behaviour, search publication, playback and editor regressions. Of 109 older Cadenza path mentions, 52 map to tracked paths and 57 need local reconciliation. A matching path alone establishes no semantic equivalence. Archiver keeps its build commands, permissions, archive layout and media handling.

## Inspect the candidate

The [builder](../Build-Candidate.ps1) checks the source, runs the [compatibility suite](../tests/Compatibility.ps1), writes a fresh local directory and verifies its manifest against the snapshot. Its five kit-only entries have null destinations. The 1.6.1 manifest lists 28 potential managed files, including the [MIT License](../LICENSE). The manifest itself brings the complete kit to 34 files. Rebuilding from the kit creates a sibling and keeps the original intact.

[Candidate tests](../tests/Candidate.ps1) compare every byte with the source snapshot across disposable Git repositories and a kit-only rebuild. See [Plan 003](../.agents/implementation-plans/active/003-praxis-shared-framework.md#reproduce-stage-2) for the recorded identity and commands. The [interface](../framework/installer.json) describes future installation. The existing fixture installer still accepts only its original pilot data.
