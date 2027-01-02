# Praxis skill requirements and the Windows standards pack

For the independent follow-up covering all nine skills, project companions and practical scenarios, see [the 1.7.1 audit](Skill-Audit-1.7.1.md).

For the separate document-by-document comparison and restored requirements in framework 1.7.0, use the [standards reconciliation](Standards-Reconciliation.md). The earlier skill comparison below describes historical sources and line numbers. Its comment row did not establish that Praxis required type headers by default.

The [initial comparison](history/Skill-Reconciliation.md) selected material from five development histories. This second check follows the requirements of the eight standards-pack skills, the Code Review checklist and each project companion into the [current authoring source](../framework/skills/). It covers the texts used to instruct the agent. Published kits and the separate skills used to develop Praxis have their own versions.

The ninth skill, [Domain Analysis](../framework/skills/domain-analysis/SKILL.md), originated in Praxis. The [workflow map](Shared-Source.md#domain-analysis-in-162) explains its links to these eight skills. The historical comparison counts below cover the original eight and their checklist.

## How to follow a check

In the 1.8.0 candidate, follow each skill's [startup link](../framework/guidance/start.md), the [index](../framework/guidance/index.md) and the project companion where present. Read the matching subjects and all prerequisites in full. Follow [WPF](../framework/guidance/modules/wpf.md) into [UI](../framework/guidance/modules/ui.md) and [.NET](../framework/guidance/modules/dotnet.md). A queued SQLite write adds [Services](../framework/guidance/modules/services.md), [Database](../framework/guidance/modules/database.md) and [SQLite](../framework/guidance/modules/sqlite.md). Changing provider changes that last selection. Recheck before acting on expanded scope. After interruption or a partial read, retrieve any uncertain text again and report remaining gaps.

Follow the [six user-choice rules](../framework/guidance/choice.md) when planning, implementing and reviewing. Establish the legitimate action and current authority. Check ordinary platform access, reachable controls, the agreed meaning of evidence, recovery proportionate to lasting effects and which decisions still apply. Exercise an authorised success and the actual failure or binding exception. Historical examples below document where a lesson came from. They cannot impose a product policy.

For the editor, the WPF guide explains which bindings, collection state and deferred callbacks can write to a record. UI Review supplies the test. Edit and save A, open B, inspect untouched fields, discard, then reopen B. Check what is visible and what was stored. When reliable automation misses this sequence, the manual test remains mandatory. A successful build cannot close it.

## How to read the comparison

The 126 groups below cover all 2,160 lines of the eight entries and the checklist. The comparison found 57 preserved, 15 relocated, 51 extended and three modified groups. The three modifications concern review scope. No known missing or weakened requirement remains in the mapped material. The counts describe groups of related instructions, not a count of individual tests.

| Review and verification | Planning and continuity |
| --- | --- |
| [Architecture Review](#architecture-review) | [Implementation Plan](#implementation-plan) |
| [Code Review](#code-review) and [checklist](#code-review-checklist) | [Plan Runner](#plan-runner) |
| [UI Review](#ui-review) | [Refactor Planning](#refactor-planning) |
| [Documentation Refresh](#documentation-refresh) | [Handoff Generation](#handoff-generation) |

The standards pack was a temporary source for this comparison. Praxis can be built, verified, installed and used without it. The pack lines and Git blob IDs identify the historical inputs. Future checks use the recorded requirements and versioned Praxis files. Line ranges are inclusive and refer to this comparison. The linked Praxis entry is the default destination. Other labels refer to [Start](../framework/guidance/start.md), [Policy](../framework/guidance/policy.md), the [checklist](../framework/skills/code-review/references/code-review-checks.md) or the named module. The final column describes the required behaviour.

| Result | Meaning |
| --- | --- |
| Preserved | The same obligation applies, including requirements restored in this pass. Wording can differ. |
| Relocated | A supporting document carries some or all of the obligation. The skill identifies when to consult it. |
| Extended | The original obligation remains and Praxis adds checks, examples or evidence requirements. |
| Modified | An explicit Praxis policy changes how the rule applies, as explained below. |
| Missing or weakened | A requirement has no adequate destination. Repair it before treating the comparison as complete. |

**Scope and authority.** A general review of architecture, code or UI covers the whole discipline. “Especially Settings” changes priority. “Only keyboard navigation in Settings” limits scope. Praxis also treats a review assigned to a specific implementation or correction as Focused, including all affected callers and readers. A binding broader review still applies. Select tests separately. The [review policy](../framework/guidance/policy.md) retains any binding project severity scale, then the discipline's specific criteria, then generic examples. A project label cannot erase a consequence.

**Project companions.** The [shared instructions](../framework/guidance/start.md#select-the-guidance) and each skill consult the project's own `references/project-guidance.md` when present. The installed skill, checklist and applicable modules supply the checks even when the project has no additional rules. Local paths, conventions and commands stay with the project. C# and Windows examples apply to those technologies only.

**Restored in this pass.** The first synthesis compressed triggers, general review scope, severity, report requirements and the conditions for mandatory acceptance. It also left the path to technology checks implicit. The updated procedures restore those decisions, including how to report incomplete coverage, what to do before starting a plan and how to resume work safely.

## Architecture Review

[Praxis entry](../framework/skills/architecture-review/SKILL.md) · pack `7c74ced673` · local companion template `09e4afa313`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–32 | Extended | 1–14, 60–94 | Assess ownership, maintainability, topology, guarantees and architectural strengths using concrete counterexamples. Keep this diagnostic. |
| 33–50 | Preserved | 12–29 | Review design drift, major changes, blurred ownership and cross-boundary work. |
| 51–55 | Relocated | 30–44, Start 5–30 | Check project guidance and select applicable technologies. |
| 56–61 | Preserved | 45–49, 55–58 | Inspect decisions, project references, registrations, deployments, tests and Git evidence. |
| 62–72 | Modified | 51–58, Policy 5–13 | Cover the whole discipline for general requests. Apply the bounded-change rule below to implementation and corrections. |
| 73–109 | Extended | 83–131 | Inventory components, workflows, roles, variants and applicable areas. Carry gaps across passes. |
| 110–137 | Preserved | 132–159 | Check layering, boundaries, dependencies and architecture guarantees. |
| 138–167 | Preserved | 160–189 | Locate ownership and look for leakage, misplaced policy and conflicting decisions. |
| 168–193 | Preserved | 190–215, 344–353 | Trace authoritative identity, lineage, historical values and integrity of references. |
| 194–218 | Preserved | 216–240, 344–353 | Check projections and command-to-reader consistency, including the failure window before success. |
| 219–237 | Preserved | 241–259 | Trace process and trust boundaries, environment and deployment assumptions. |
| 238–256 | Extended | 260–284 | Include even a single durable save. Exercise workflow failure, recovery and a change of environment. |
| 257–290 | Extended | 285–328 | Assess SOLID, cohesion, excessive concentration and excessive fragmentation. |
| 291–305 | Preserved | 329–343 | Compare documented and implemented ownership and architecture. |
| 306–319 | Preserved | 344–353, Policy 27–38 | Restore severity by consequence, including financial attribution and false success. |
| 320–339 | Extended | 355–371, Policy 15–39 | Distinguish faults, suspicions, intended design, trade-offs and smaller remedies. Route follow-ups. |
| 340–351 | Preserved | 355–361 | Separate what source shows, prior tests, requested checks run and missing runtime evidence. |
| 352–368 | Extended | 363–371 | Give scoped verdict, strengths, grouped findings, coverage, high-risk write/read matrix, mismatches and next decisions. |

## Code Review

[Praxis entry](../framework/skills/code-review/SKILL.md) · pack `6ca758267d` · local companion template `caf76d697e`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–40 | Extended | 1–14, 67–158, Checklist 23–390 | Review correctness, safety, standards, SOLID, performance, edge cases and proof. Include every applicable detailed check. |
| 41–56 | Preserved | 10–14 | Restore triggers before commit or merge and after agent changes, including effects beyond the diff and trivial exceptions. |
| 57–61 | Relocated | 8, 16–25, Start 5–30 | Apply companion, coding, verification, dependency and specialty guidance. |
| 62–83 | Extended | 27–35 | Separate read-only findings from explicitly requested fixes. Preserve behaviour, scope, comments and verification. |
| 84–89 | Preserved | 27–31 | Read actual solution, configuration, working state, callers, tests and conventions. |
| 90–100 | Modified | 37–41, Policy 5–13 | Distinguish a general audit, including one with emphasis, from a bounded assignment. |
| 101–120 | Extended | 43–66, 125–137 | Inventory, inspect and track applicable concerns, evidence and uncovered paths across passes. |
| 121–131 | Extended | 67–77, 113–123 | Follow connected behaviour and all writers, including programmatic state changes. |
| 132–166 | Preserved | 78–112, .NET 43–47 | Trace domain identity and lineage through references, read models, historic data and decisions. |
| 167–186 | Preserved | 139–158 | Preserve priority order and review beyond the changed lines. |
| 187–194 | Relocated | 31, Checklist 23–86, .NET 9–41 | Use the bundled checklist throughout. Review missing and inaccurate comments and XML documentation for every C# review. |
| 195–208 | Preserved | 159–171 | Restore discipline-specific severity and qualify advisory rules. |
| 209–227 | Extended | 33–35, 125–137, 173–179 | Explain the smallest remedy. Include a lifecycle regression for unintended edits and retain independent review boundaries. |
| 228–255 | Extended | 173–179 | Report severity, evidence, issue class, coverage, split-source gaps, follow-ups and limits even for a clean verdict. |

## Documentation Refresh

[Praxis entry](../framework/skills/documentation-refresh/SKILL.md) · pack `27576f5cc1` · local companion template `a3954c21c6`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–20 | Extended | 1–8, 33–55, 70–86 | Restrict edits to documentation and context. Compare implemented behaviour and claims in both directions. |
| 21–34 | Preserved | 10–20 | Refresh after material changes, suspect drift and before transfer. Keep trivial edits proportionate. |
| 35–39 | Relocated | 8, 22–32, Start 5–30 | Check source-of-truth documents, module scope and local conventions. |
| 40–65 | Preserved | 33–55 | Inspect decision records, plans, Git and source for each operational, data, safety and UI claim. |
| 66–76 | Preserved | 57–69 | Keep setup, requirements, decisions and active context in their respective records. |
| 77–90 | Extended | 70–86 | Distinguish implemented, partial, missing, undocumented and unclear behaviour. Handle obsolete instructions and proposals explicitly. |
| 91–106 | Extended | 70–90, 114–134 | Choose affected readers, update linked claims, preserve history and avoid inventing guarantees. |
| 107–132 | Preserved | 88–113, 140–149 | Check names, paths, commands, schemas, versions, examples, statuses and consistency. |
| 133–144 | Extended | 70–86, 104–113 | Label gaps explicitly and keep accepted requirements intact. |
| 145–158 | Preserved | 114–127 | Preserve stable rule identities and changes of status. |
| 159–166 | Preserved | 128–134 | Separate handoff, progress, durable decisions and archived plans. |
| 167–174 | Preserved | 136–138 | Require explicit authority for adjacent comments or XML edits. |
| 175–189 | Extended | 140–149 | Run consistency checks. Stop and report unexpected source changes. Exercise behaviour-controlling documents. |
| 190–206 | Preserved | 150–166 | Report edits and reasons, inspected source, gaps, rule changes, verification, omissions and follow-ups, including a no-change outcome. |

## Handoff Generation

[Praxis entry](../framework/skills/handoff-generation/SKILL.md) · pack `23068a53d6` · local companion template `c761a84e11`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–23 | Preserved | 1–20 | Restore triggers after reviews, partial work and blockers and before multi-session execution. |
| 24–28 | Relocated | 8, 22–32, Start 5–30 | Respect local handoff and plan locations and technology-specific evidence. |
| 29–34 | Extended | 33–37 | Use the requested or established location, then any existing handoff. Default to the documentation directory, using the root only if none exists. Allow chat-only handoffs. |
| 35–39 | Extended | 37–40 | Read setup instructions. Verify current state, recent changes, pending work, decisions and test evidence. |
| 40–57 | Extended | 42–65 | Include current goal, changes, plan, decisions, safety, evidence, blockers, required reading and first safe action. |
| 58–69 | Extended | 33–65, 97–109 | Prevent invented progress, transcript dumps, private data and checkout cleanup. Handle contradictory records. |
| 70–99 | Preserved | 67–95 | Restore the fallback handoff outline. Use an existing local template first. |
| 100–108 | Extended | 105–109 | Report location, state, evidence, omissions and next step. Validate the restart instructions. |

## Implementation Plan

[Praxis entry](../framework/skills/implementation-plan/SKILL.md) · pack `e9e9cff5ed` · local companion template `c9f0b63dd5`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–26 | Preserved | 1–21 | Select planning, structural assessment or execution. Respect low-risk exceptions and planning-only authority. |
| 27–31 | Relocated | 8, 23–32, Start 5–30 | Select local template, standards and guides for planned changes. |
| 32–36 | Preserved | 34–46 | Read current source, decisions, tests, related plans and user constraints. |
| 37–53 | Extended | 34–46, 80–98 | Make risks and intentional changes explicit. Keep stages reviewable and reversible. |
| 54–64 | Preserved | 42–46 | Use the requested or established location. Update matching plans and identify obsolete ones. |
| 65–94 | Extended | 48–78 | Include all plan fields, state lifetimes, identities, producers, consumers, version combinations and retained data. |
| 95–114 | Extended | 80–109 | Specify stage type, steps, dependencies, checks, rollback, stop criteria, follow-ons and automatic continuation. |
| 115–133 | Extended | 111–128 | Surface material choices before work. Never guess safety, schema or public contract decisions. |
| 134–159 | Extended | 130–156 | Cover risks at the appropriate test level. Require decisive manual scenarios and keep unverified candidates visible. |
| 160–168 | Relocated | 158–167, 23–32, WPF 9–35 | Select all warranted follow-on skills, including UI review for MVVM and binding changes. |
| 169–184 | Preserved | 169–181 | Include exact final test instructions, failure outcomes, evidence, cleanup and remaining acceptance. |
| 185–200 | Extended | 183–187 | Report location, assumptions, goals, risks, stages, decisions, acceptance and next action without starting execution. |

## Plan Runner

[Praxis entry](../framework/skills/plan-runner/SKILL.md) · pack `9758e2fe05` · local companion template `9fac456fb3`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–17 | Extended | 1–8, 21–25, 150–160 | Execute authorised stages including agreed changes. Distinguish explicit holds from informational checkpoints. |
| 18–22 | Relocated | 8–19, Start 5–30 | Check the project's plan locations, verification commands, module coverage and bookkeeping. |
| 23–37 | Extended | 27–41 | Select and revalidate the plan and its dependencies. Check current progress and drift. |
| 38–53 | Preserved | 42–58 | Gather all known decisions in one request before implementation. Continue independent preparation. |
| 54–57 | Preserved | 60–63 | Handle unexpected decisions from new evidence, holding only affected work. |
| 58–76 | Extended | 64–111 | Verify and review each stage. Include affected consumers, behavioural tests, independent review, corrections and integrated checks. |
| 77–92 | Extended | 113–129 | Diagnose failures, retry, record evidence, exceptions and stage status. Preserve unresolved checks. |
| 93–109 | Extended | 131–148 | Protect exact-final evidence, file plans correctly, update indexes and preserve final test instructions and acceptance. |
| 110–116 | Extended | 150–160 | Retain concrete continuation, decision, recovery and failed-test examples. Add explicit scope and release holds. |

## Refactor Planning

[Praxis entry](../framework/skills/refactor-planning/SKILL.md) · pack `83dd01b3e7` · local companion template `b8dc78fb9e`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–19 | Extended | 1–8, 40–50, 131–135 | Decide whether structural change is justified. Preserve behaviour and focus on the next known change. |
| 20–40 | Preserved | 10–27 | Restore concrete triggers for structural review, including excessive splitting and duplicate policy. |
| 41–57 | Preserved | 40–50 | Keep source, symbols and formal docs untouched during planning except authorised plan bookkeeping. |
| 58–73 | Extended | 131–156, 191–199 | Persist justified work automatically, including UI and database changes. Plan follow-on checks. |
| 74–78 | Relocated | 8, 29–38, Start 5–30 | Consult applicable architecture, coding, verification and repository conventions. |
| 79–84 | Preserved | 40–46 | Check contracts, Git, related plans, numbered rules, evidence and scope limits. |
| 85–113 | Extended | 40–50, 201–205 | Compare doing nothing, a local change and moving ownership. Reject speculative work. |
| 114–131 | Extended | 68–101, 117–129 | Prefer buildable, reversible changes. Test the costs of consolidation, extraction, composition and inheritance. |
| 132–145 | Preserved | 52–67 | Map each responsibility, existing and proposed owners, dependent callers and guarantees. |
| 146–170 | Extended | 68–101 | Compare structural alternatives and test for complexity, apparent duplication, repeated guards and reachability. |
| 171–184 | Preserved | 103–115 | Define what cannot change, including identity, timing and side effects. |
| 185–202 | Extended | 117–156, 191–205 | Plan characterisation, transition, wiring, tests, retirement, recovery and follow-up. |
| 203–248 | Extended | 131–156, 191–199 | Restore durable plan fields, dates, status, template, lifecycle, Git and index checks. |
| 249–267 | Preserved | 158–175 | Plan targeted verification, including real boundaries where decisive. |
| 268–274 | Preserved | 40–44, 201–205 | Identify documents, decisions, standards and handoff updates after implementation. |
| 275–292 | Extended | 127–129, 177–189 | Identify risks, commit and rollback points. Require review before dependent high-impact changes. |
| 293–314 | Extended | 191–205 | Report verdict, evidence, alternatives, responsibility map, impact, stages, decisions and plan disposition. |

## UI Review

[Praxis entry](../framework/skills/ui-review/SKILL.md) · pack `6468a1ac6c` · local companion template `64b86bec64`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–27 | Extended | 1–23, 25–45 | Ask what the user sees, can do and can trust. Determine the real UI stack and keep review read-only. |
| 28–40 | Extended | 21–34, WPF 9–35 | Include indirect effects, accessibility, presentation code, automation and destructive actions. |
| 41–45 | Relocated | 8, 25–34, Start 5–30 | Use project guidance and all relevant guides for the actual stack. |
| 46–52 | Preserved | 36–39 | Check requirements, design references, accessibility, Git, code, tests and framework evidence. |
| 53–62 | Modified | 36–45, Policy 5–13 | Cover all surfaces for general reviews. Distinguish extra emphasis from an explicit limit or a bounded change check. |
| 63–93 | Extended | 46–78 | Inventory surfaces, variants, states and workflows. Cover all seven areas, including sound and open results. |
| 94–118 | Preserved | 79–103 | Inspect task clarity, controls, state, usability, recovery, load and accessibility. |
| 119–140 | Relocated | 25–34, UI 1–18, WPF 9–35 | Apply the full WPF checklist for that stack. Check ownership, editable selectors, binding triggers, currency, notifications, dispatcher, commands, styles and automation. |
| 141–151 | Preserved | 119–129 | Verify scope, risk, actual target, permissions, irreversible actions and truthful outcomes. |
| 152–175 | Extended | 104–117, 130–149 | Require save A, open B, inspect, discard, reopen and check storage. Preserve automation diagnostics and require manual acceptance if coverage is missing. |
| 176–186 | Preserved | 151–160 | Restore all four severity levels including inaccessible core workflows and false success. |
| 187–202 | Extended | 162–171 | Require verdict, grouped findings, categories, sound and open coverage, evidence, follow-ons and questions. |

## Code Review checklist

[Praxis entry](../framework/skills/code-review/references/code-review-checks.md) · pack `099e9d28cc`

| Pack lines | Result | Praxis lines | Requirement and application |
| --- | --- | --- | --- |
| 1–41 | Extended | 1–66 | Retain the general checklist and add investigation prompts, counterexamples and scope tracking. |
| 42–63 | Relocated | 63–66, .NET 9–41 | Apply all language and runtime checks in the managed-code guide. |
| 64–83 | Corrected in 1.7.0 | 67–86 | Review missing rationale and XML contracts. The earlier conditional check lost mandatory C# type headers. Shared standards and Code Review now require them. |
| 84–94 | Preserved | 87–97 | Check dependencies, tooling, build inputs and environment. |
| 95–130 | Preserved | 98–133 | Challenge timing assumptions, scheduler passes and machine speed. |
| 131–167 | Preserved | 134–170 | Check contract meaning and compatibility across implementations and consumers. |
| 168–207 | Preserved | 171–210, .NET 43–47 | Verify identity, historic records, references, duplicate display values and failure scenarios. |
| 208–233 | Preserved | 211–236 | Record the operation, source, projection, next reader, recovery and failure window. |
| 234–269 | Extended | 237–274 | Check SOLID, cohesion, abstraction boundaries and the cost of splitting. |
| 270–292 | Preserved | 275–295 | Verify identity, content, staging, backup, restore, publication and import or export. |
| 293–306 | Preserved | 296–307 | Check account, tenant, workspace, authorisation and boundary assumptions. |
| 307–318 | Preserved | 308–317 | Trace database, cache, migration, event and queue consistency. |
| 319 | Relocated | 318, .NET 43–47 | Apply EF Core tracking, lifetime, loading, query and transaction checks. |
| 320–324 | Preserved | 319–323 | Check query cost, messaging, cache invalidation and restart. |
| 325–340 | Preserved | 324–337 | Verify service and job coordination, cancellation and recovery. |
| 341–355 | Preserved | 338–350 | Check UI code, state, progress, threading and user intent. |
| 356–357 | Relocated | 63–66, WPF 9–35 | Use WPF-specific editable selector and notification-thread checks. |
| 358–361 | Preserved | 352–355 | Check remaining UI responsibilities, truthful feedback and test coverage. |
| 362–371 | Preserved | 356–367 | Cover external processes, installers, network effects and IPC. |
| 372 | Relocated | 63–66, .NET 9–41 | Inspect HTTP client lifetime and connection exhaustion. |
| 373–375 | Preserved | 356–367 | Retain IPC boundary and installer elevation, path and rollback checks. |
| 376–391 | Extended | 368–390 | Check test reliability and behavioural evidence. Exercise a failing counterexample and neighbouring control. |

## Repeat the check

1. Compare the changed Praxis skills, checklist and modules with the previous Praxis revision in Git and the obligations recorded above. Check trigger, authority, required action, expected proof, exceptions and reporting separately. Update the destination references when guidance moves.
2. Follow the real installed path from skill to common guidance and optional modules. Test a minimal selection and a complete selection. Where applicable, check both clients and preservation of local companions. The [compatibility checks](../tests/Praxis.Tests/Frameworks/AdapterLayoutTests.cs) verify guide names, selection and link availability.
3. Exercise cases that distinguish the rules, including a general UI review with one area emphasised, stale state crossing records, a missing platform guide, a late-stage choice known before implementation and a review checkpoint without a user hold.
4. Revisit coverage whenever a check moves. A complete line map establishes traceability. Behavioural review must still establish that the agent receives an actionable instruction.
