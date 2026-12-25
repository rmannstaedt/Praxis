# Praxis · Project handover

**25 December 2026 · Ruben Mannstaedt · D:\Visual Studio\Praxis**

## Start here

**Praxis Manager and included framework 1.6.1.** Manager starts with the [1.6.1 kit](kits/1.6.1/manifest.json). Core includes [Domain Analysis](framework/payload/skills/domain-analysis/SKILL.md) and UI adds the ninth skill. The included kit sets the minimum supported framework version. There are no earlier installations to migrate. Earlier releases remain in Git history. Keep the separately approved development pin at RC1. See the [requirements comparison](docs/Skill-Requirements.md) and [compatibility notes](framework/Migrations.md). Windows installation acceptance and any merge to `master` remain separate.

**[Plan 006 · Praxis v1.6.0](.agents/implementation-plans/active/006-praxis-v1.6.0.md#execution-record-and-resume-point) · Planned.** Implementation has not started. This plan brings versioned frameworks, reusable profiles and project-owned local capabilities into one Windows Manager and removes PowerShell throughout Praxis. Start with Stage A once authorised. Preserve the unpublished Plan 005 rehearsal as evidence and reconcile the planned version label with 1.6.1 before establishing the new baseline without backward compatibility. Agent Teams is reserved for v2.0.

**[Plan 005 · Code quality and versioned skill delivery](.agents/implementation-plans/active/005-praxis-code-quality.md#execution-record-and-resume-point).** The [quality checks](docs/Code-Quality.md) and [kit archive](docs/Shared-Source.md#develop-and-retain-a-skill) support a separate 1.6.0 framework candidate. That rehearsal used Manager 1.5.0, its embedded 1.5.0 kit and the RC1 development pin. See the plan for actual verification, independent review and outstanding decisions. The work is independent of Agent Teams. Plan 004 registration, published guides and installation acceptance remain separate.

**[Praxis 1.5.0 on dev](.agents/implementation-plans/active/004-praxis-manager.md#praxis-150-on-dev).** Manager, Windows setup and the bundled framework used 1.5.0 at this checkpoint. Ruben will verify installation before any merge to `master`. Keep the separate development pin and earlier trial packages intact.
**[Plan 004 · Stage 5 complete](.agents/implementation-plans/active/004-praxis-manager.md#stage-5-decision-and-handoff).** Independent Full architecture, code and UI reviews passed. Manager moves Praxis between Codex and Claude Code with rollback and interruption recovery. The [client trials](docs/contracts/004-environments.md) cover discovery and file restoration. See the [Manager guide](installer/README.md) and the checkpoint at `artifacts/Manager/Plan004-Stage5-E8E9E8DB8A`. Next is Stage 6, starting with the remaining Stage 2 Windows registration check on a disposable profile. Use disposable projects for the desktop matrix and update the publications before release assessment.

**[Plan 004 · Stage 0](.agents/implementation-plans/active/004-praxis-manager.md#stage-0-execution-record).** Praxis uses the MIT RC1 pin for its own development. Self-adoption passed independent Focused review. Read the [project profile](.agents/project-profile.md) for verification and update instructions. The [architecture](docs/reviews/004-architecture.md) and [code](docs/reviews/004-code.md) audits identified four blockers and one usability issue. Stage 1 resolved all five in the development engine.

**Historical checkpoint · Praxis v1.0 RC1.** The local Windows project manager in `artifacts/Installer/Praxis.Installer.exe` includes the `1.0.0-rc.1` framework bundle. Verification covered a fresh installation and an upgrade from the original `0.1.0-alpha.1` pin, with exact rollback in both cases. [RC1 verification](.agents/implementation-plans/active/003-praxis-shared-framework.md#praxis-v10-rc1)

The Ledger development copy at `D:\Visual Studio\Praxis-Lab\Ledger-Praxis-Adoption\Elena's Business Ledger` uses the independently reviewed `0.1.0-alpha.1` pin on `codex/praxis-ledger-adoption`. Its eight prior skills and checklist were preserved as Ledger references. The 453 Ledger tests passed both before and after adoption. The branch remains local and uncommitted. [Ledger adoption record](.agents/implementation-plans/active/003-praxis-shared-framework.md#first-adoption-in-the-ledger-development-copy)

The original pilot passed 104 offline checks. The [historical comparison](.agents/implementation-plans/active/002-historical-review.md) remains a separate record with three open findings on its last historical proposal. AegisSync later accepted its own fix at `f29d0bc6`. The remaining handover describes the original design and starting point.

**Full adoption rollback passed independent Focused review before RC1.** The reviewed alpha package passed 52 installer tests. Its live trial in the isolated AegisSync copy archived 12 legacy files, verified 23 managed files and restored all 748 baseline files. A separate upgrade trial restored the previous Praxis skill bytes and lock before restoring the original skills and guidance. The real AegisSync checkout stayed clean. The review closed the remaining historical journal finding and retained all earlier resolutions. [Review and trial record](.agents/implementation-plans/active/003-praxis-shared-framework.md#focused-corrections-and-repeat-verification)

Praxis is the agreed name for a reusable, versioned engineering framework for Codex. Ruben has created the project folder and a new Codex project. This handover carries the decisions from the original discussion into a fresh thread. No access to that thread is required.

**The first deliverable is a working, isolated pilot.** Show that one shared skill can be installed and upgraded without changing a project’s private guidance. Then demonstrate that correcting a defect after a Full rejection can lead to Focused acceptance when the evidence and applicable rules permit it.

The seed includes a documents-only Visual Studio solution. There is no production installer, registered skill, deployed gate or published framework release yet. The earlier assessment and proposal remain as written. Their embedded starter requests are historical. Use `Praxis-Start.txt` for this project.

## What prompted the work

The [notes from the original discussion](docs/Praxis-Origins.md) preserve Ruben’s design priorities,
how the review policy evolved and examples to carry into the shared skills.

AegisSync’s independent reviewer caught an interaction between two implementation stages after 1,919 automated tests passed. A submission could be refused without giving the caller enough information to choose a safe retry. That is why the reviewer must trace a change through its next consequential reader.

Repeated whole-solution scans during corrections also cost time and consumed Codex allowance. Ruben wants the benefit of independent review at a cost proportionate to the affected behaviour. A reviewer may inspect the entire proposed tree even when its assignment is Focused.

## Decisions to carry forward

| Area | Agreement |
| --- | --- |
| Distribution | One shared source, versioned releases and a pinned local copy in every adopting project. A branch should retain its matching guidance. No background upgrades. |
| Ownership | Manage individual paths through a manifest and lock. Preserve local rules, profiles, commands, plans, history, hooks and extra skills. Reserve each skill’s `references/project-guidance.md` for its project. |
| Modularity | Keep core workflows common. Select technology modules from the project profile. Prefer one definition of each rule, with product examples in local guidance. |
| Authority | Distinguish hard requirements, explicit project decisions, strong defaults and advice. An advisory preference alone cannot block acceptance. |
| Upgrades | Compare pinned, current and incoming content before writing. Preview by default, apply explicitly, detect conflicts and interrupted writes, and support rollback. Repeating an unchanged installation must produce zero changes. |
| Review | A separate read-only reviewer examines the actual proposal. The implementing agent owns fixes and verification. Ruben decides material product and architectural questions. |
| Evidence | Tie each new acceptance decision to the exact proposal, policy and observed tests. Preserve unresolved findings. A previous receipt never certifies a new change. |
| Integration | Reuse existing application controls until replacement parity is demonstrated. A prototype must not overwrite live project guidance. |

## Full and Focused

**Focused** is normal for features, fixes, plan stages, rework and named reviews. Follow consequences into unchanged callers, contracts, adapters, tests, failure paths and later readers. Bound the work by behaviour, even when it crosses several projects.

**Full** covers the solution in the requested discipline. Use it for an explicit or general whole-solution request, a binding plan or release requirement, or a fundamental change whose impact cannot reliably be bounded. Record why every automatic escalation is needed. A rejection, a new reviewer session, many files, plan closure or a full test run is insufficient by itself.

Keep purpose internal. Diagnostic analysis, implementation acceptance, correction verification and final acceptance can each have an appropriate scope. Select test breadth independently. If a user explicitly limits a review to Focused while release policy requires Full, honour that limit and leave the unmet requirement visible.

After a Full rejection, check each blocker, inspect the correction and its downstream effects, and identify earlier evidence that still applies. Fresh Focused acceptance may close the work when all obligations are met. Require Full again if the exact final revision needs that verdict or new evidence warrants escalation. Never label a Focused check as Full.

**Migration trap.** AegisSync already uses the field `scope` for a Git parent and proposed tree. Preserve this identity as `proposalId` when introducing `reviewScope`. Its historical closure trigger names one dated remediation plan. Its plan runner and several review descriptions also assume broad coverage. Reconcile all of these rules together.

## What has already been established

- AegisSync, the ledger and Cadenza share eight skill names. The eight entry points and the bundled code review checklist each have three different Git blobs. Reconcile nine paths across three projects, not nine separate skills.
- The initial comparison identified 109 old `.ai/` references in Cadenza’s eight skill entry points. Check each link’s destination, since some standards differ between projects.
- The supplied JSON identifies 78 selected files in four repositories. A prior in-memory model matched the 14 file cases and 16 review-routing cases. The new implementation must run them independently. No Windows installer, production gate or live reviewer has been tested by that model.
- The proposed ninth workflow is project onboarding. Its purpose would be to inspect a checkout and propose a local profile. Keep it on the backlog until the basic installation and upgrade path works. The database migration skill is a separate example for testing optional modules.

## Files and next action

| File relative to the project root | Use |
| --- | --- |
| `AGENTS.md` | Working conventions for developing Praxis itself. |
| `.agents/implementation-plans/active/001-praxis-pilot.md` | Original isolated pilot stages, completion criteria and progress log. |
| [002 historical review](.agents/implementation-plans/active/002-historical-review.md) | Independent AegisSync review experiment, evidence, limitations and resume point. |
| `docs/Source-Comparison.md` | Proposed ownership decisions, links to the exact 27 workflow inputs and an index of supporting material. |
| `docs/Engineering-Framework-Implementation.md` | Architecture, proposed PowerShell interface, release process and rollout. |
| `docs/Engineering-Framework-Pilot.json` | Pinned file identities, proposed modules and test vectors. It is not an installation manifest. |
| `docs/AegisSync-Review-Transfer.md` | Earlier assessment, review policy and motivating product cases. |
| `Praxis.slnx` | Visual Studio solution containing the seed documents. |
| `Praxis-Start.txt` | First message for a new Codex conversation. |

Start with the comparison and the two independent decision functions. Use disposable Git repositories for the first installer run. Record failures, corrections and evidence in the plan so a fresh session can continue from the last verified step.

Once the pilot works, test a real independent reviewer separately. Establish the shared release source, then adopt incrementally. The ledger is the first existing application candidate. Follow with Cadenza and use CodeWeave as the clean installation when available. Move AegisSync after its existing enforcement has been matched. Use the TypeScript Project Archiver to test portability. No application rollout is part of the opening task.
