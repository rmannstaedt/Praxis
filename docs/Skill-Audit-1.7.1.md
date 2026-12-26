# Praxis framework 1.7.1 skill audit

The audit compared the nine Praxis skills with the original engineering skill bundles and the requirements their supporting files supplied. The independent reviewers received the original sources and Praxis 1.7.0. They reported omissions before editing began, then checked the revised candidate and ran scenarios with failing cases and controls. The verified candidate became [framework 1.7.1](../kits/1.7.1/manifest.json).

## Inputs and comparison method

| Source | Development reference | Bundle files | Supporting templates and indexes |
| --- | --- | ---: | ---: |
| AegisSync (A) | `dev` at `2a303890` | 17 | 2 |
| Cadenza Music Library (C) | `dev-version-2` at `f49452a` | 9 | 0 |
| Elena’s Business Ledger (L) | `dev` at `7f15409` | 10 | 2 |
| JAQE (J) | `dev` at `f0cb33e` | 16 | 3 |
| Windows standards pack (S) | Local comparison snapshot | 17 | 4 |
| Praxis (P0 denotes the earlier authoring source) | Local 1.7.0 archive and development lineage at `61fbea0` | 10 | [Shared guidance](../kits/1.7.0/guidance/) |

Bundle files include the skill entry, its checklist and the available project companions. The comparison covers all current development entries, including the eight workflows shared across projects and Domain Analysis, which originated in Praxis. Reviewers checked historical variants to resolve changed requirements, including the earlier UI fallback and legacy document rules. The [earlier history inventory](history/Skill-Reconciliation.md) identifies the wider development history. The [standards reconciliation](Standards-Reconciliation.md) maps the 46 external subject standards and their themed modules. These records cover distinct parts of the bundle.

For each group below the reviewer checked applicable triggers, authority, required reading, actions, negative checks, evidence, exceptions and reporting against the corresponding Praxis instructions. Compare connected clauses together when a rule depends on an exception or selects a second guide. Repeated text was examined once with all source variants recorded. Use the independent review and scenario notes to check why a material difference counts as restored, retained, project-owned or an intentional policy choice. Ranges under “Praxis 1.7.0” locate the original match or gap. They are historical line numbers. The link for each skill goes to the corrected release. Authoring work stays in [framework](../framework/).

## Restorations

| Area | Requirement carried into 1.7.1 |
| --- | --- |
| Start and project adoption | Discover the README, context records, legacy profile, named rules and local gates. Follow effective paths for the selected client. Compare outgoing local instructions with the replacement and carry each applicable local obligation into reachable project-owned guidance. |
| Independent review | An assigned reviewer works read-only, issues the configured verdict, distinguishes baseline conditions from regressions, and never starts another review or acceptance gate. |
| Architecture Review | Identify ownership and lifecycle hidden by base classes. Trace real implementations and test substitutes. Report source coverage, prior execution evidence and newly executed checks as separate observations. |
| Code Review | Check lost or unreachable rules when reviewing a skill migration even when installation validates. Preserve the full checklist and all five mandatory C# commenting rules, including in core-only profiles. |
| Documentation Refresh | Compare the affected onboarding and recurring prompts, current and historical plan statuses, evidence and acceptance. Report missing templates. Retain safety context and important findings. |
| Domain Analysis | An independent review reports unresolved domain rules to the implementer without triggering another review or assuming authority to initiate a stakeholder interview. |
| Handoff Generation | Find current acceptance records in completed plans and carry the exact evidence and pending action into the handoff. |
| Implementation Plan | Record completion criteria, next stage, stage impacts on final user tests and reasons for any omitted applicable reviews. A meaningful manual scenario or an explicit project obligation carries the mandatory user test statement. |
| Plan Runner | Require a valid next stage and final test instructions, restore the 13 stage report fields and the user-action classification, constrain build reuse, verify plan indexing and preserve final user testing and handoff evidence. |
| Refactor Planning | Keep both implementation and test source unchanged during planning. Describe each stage’s goal, affected types, preservation results, risk and follow-on work, including characterisation where current behaviour is uncertain. |
| UI Review | Describe a reproducible manual scenario for any required interaction left untested, with visible and saved outcomes where applicable. Keep the stronger cross-record edit and discard regression. |

## From the source bundles to Praxis

### Architecture Review

[Open the corrected release file](../kits/1.7.1/skills/architecture-review/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A/S | 1–61, 62–108 | Entry, authority, inputs, scope, coverage, full solution procedure | 1–134 and Start |
| C | 1–92 | Same procedure, plus local README, rules, architecture, plan and drift records | 1–134 and Start |
| L | 1–98 | Same inputs and approval boundaries, affected consumers and solution review | 1–134 and Start |
| J | 1–96 | Same with legacy profile and local standards | 1–134 and Start |
| A/S | 110–217 | Layering, policy ownership, domain identity, lineage, authoritative reads and projections | 136–243 |
| A/S | 219–289 | Trust, topology, workflow safety, SOLID and drift | 245–331 and Services |
| A/S | 291–368 | Docs, severity, authority, verification and report | 333–375 and Policy |
| C | 93–279 | Boundary checks, runtime, safety, inheritance, evidence, severity and output | 136–375 and Policy |
| L | 99–341 | Same, including lineage, durable evidence and inspected tests | 136–375 and Policy |
| J | 97–339 | Same, including domain authority and same-session caveats | 136–375 and Policy |

### Code Review

[Open the corrected release file](../kits/1.7.1/skills/code-review/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A/S | 1–131 | Inputs, triggers, reviewing vs fixing, scoped and connected path review | 1–80, Start and Policy |
| A/S | 132–255 | Durable identity, priorities, checklist, findings, verification and reporting | 82–183 and Code Review checks |
| C | 1–188 | Inputs and verification, scheduler and C# checks, missing guidance and severity | 1–183 and Code Review checks |
| L | 1–226 | Identity, historical records, local design and contracting across callers | 1–183 and Code Review checks |
| J | 1–231 | Project authority, verification, identity, code ownership and regression evidence | 1–183 and Code Review checks |

### Documentation Refresh

[Open the corrected release file](../kits/1.7.1/skills/documentation-refresh/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A/S | 1–76 | Triggers, required inputs, distinguishes command, plan, durable, status and acceptance sources | 1–72 and Start |
| A/S | 77–143 | Implementation correlation, workflow, consistency and mismatch handling | 74–116 |
| A/S | 145–206 | Rule IDs, handoff and progress, comments, verification and user report | 118–170 |
| C | 1–187 | Onboarding, README, authoritative progress and current/finished plans, comments and output | 1–170 and Start |
| L | 1–189 | Same, including verification and acceptance provenance | 1–170 and Start |
| J | 1–226 | Same, plus legacy profile, applicable companion, safety and verification rule references | 1–170 and Start |

### Domain Analysis

[Open the corrected release file](../kits/1.7.1/skills/domain-analysis/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| P0 | 1–89 | Project-owned definitions, owner interview, strategic and tactical DDD, assessments and handoff | 1–93 and Core domain rules |
| Ledger/Pack standards | domain-data-integrity 1–217 | Stable identity, snapshots, lineage, audit history, ownership, finance and verification | Core 543–759 and Domain Analysis |

### Handoff Generation

[Open the corrected release file](../kits/1.7.1/skills/handoff-generation/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A/S | 1–108 | Triggers, authority and placement, current evidence, files, exclusions, blockers, next action, report and template | 1–113 |
| C/J | 1–105 | Read setup, implementation and plans, verify status, safe next step and restart | 1–113 |
| L | 1–109 | Project handoff path, completed plan evidence and all template fields | 1–113 |

### Implementation Plan

[Open the corrected release file](../kits/1.7.1/skills/implementation-plan/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A/S | 1–114 | Scope, role, inputs, content, templates and stage controls | 1–114 |
| A/S | 115–200 | Decisions, checks, follow-ons, final acceptance and output | 115–191 |
| C | 1–204 | Planning, stage fields, decisions, verification, acceptance and 10 report items | 1–191 |
| L | 1–206 | Same, plus affected systems, durable records and acceptance template | 1–191 |
| J | 1–209 | Same with local companion, paths and required verification details | 1–191 |

### Plan Runner

[Open the corrected release file](../kits/1.7.1/skills/plan-runner/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A | 1–129 | Selection, authority, stage execution, corrections, evidence, blocker and closure practice | 1–164 and Policy |
| S | 1–116 | Same baseline before AegisSync correction and cost additions | 1–164 and Policy |
| C | 1–277 | Plan selection, entry/exit conditions, decisions, classification, tests, final acceptance and 13 reporting fields | 1–164 and restored stage report |
| L | 1–269 | Same with local solution mapping, completion and final acceptance | 1–164 and restored stage report |
| J | 1–306 | Same with informative review stops, legacy profile, preflight and ready/blocked transitions | 1–164 and restored stage report |
| P0 | 1–160 | Existing exact-proposal and correction scope, review separation and continuity | 1–164 and Policy |

### Refactor Planning

[Open the corrected release file](../kits/1.7.1/skills/refactor-planning/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A/S | 1–144 | Triggers, planning authority, justification, local rules, ownership, alternatives | 1–70 and Start |
| A/S | 146–247 | Structural checks, behaviour-preserving boundary, stages and durable plan | 72–160, 195–209 |
| A/S | 249–314 | Verification, documentation, risk, recovery, follow-ons and result | 162–209 |
| C/L | 1–278, 1–280 | Scope, inspect without editing, responsibility, preservation and removal, durable stages, characterisation, rollback, output | 1–209 and Start |
| J | 1–327 | Same plus automation policy and scoped testing and verification conditions | 1–209 and Policy |

### Ui Review

[Open the corrected release file](../kits/1.7.1/skills/ui-review/SKILL.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A/S | 1–117 | Triggers, scope, full inventory, observable interactions and core checks | 1–106 and UI |
| A/S | 119–202 | WPF, safety cases, testing and limits, findings and report | 108–175, WPF 9–191 and UI |
| C | 1–156 | Task flows, UI stack, WPF, persisted/visible state and manual proof | 1–175, UI and WPF |
| L | 1–162 | Same, with project scope, regression sequences and on-screen effects | 1–175, UI and WPF |
| J | 1–156 | Same with project companion references and legacy standards | 1–175, UI and WPF |

### Code Review checklist

[Open the corrected release file](../kits/1.7.1/skills/code-review/references/code-review-checks.md).

| Source | Lines | Requirements compared | Praxis 1.7.0 |
| --- | --- | --- | --- |
| A/S | 1–82 | General, platform and comment checks | 1–85 and .NET 17–37 |
| A/S | 84–205 | Build, timing, contracts, domain and boundary validation | 87–209 |
| A/S | 208–339 | Authoritative data, SOLID, files, security, database and services | 211–336 |
| A/S | 341–391 | WPF, safety, installer, external processes and test evidence | 338–390 and WPF |
| C/L/J | 1–286, 1–352, 1–375 | Platform, editing, inheritance, durable identity, cross-boundary timing, statuses, comments, verification and test evidence | 1–390 and all applicable modules |


## Project companions and supporting documents

| Input | Requirements and disposition |
| --- | --- |
| AegisSync architecture and Code Review companions | Project-specific architecture, trusted actors, separate machines, named standards and commands stay in their companions. Shared architecture and review guidance preserves comparable ownership, baseline and verification checks. |
| AegisSync Documentation Refresh and UI Review companions | Keep applicable contacts, document locations, UI labels and approval rules in their project. Check actual controls, job transitions, operator risk and what proves the result with Core, UI, WPF and Services. |
| AegisSync Implementation Plan, Plan Runner, Refactor Planning and Handoff companions | Keep acceptance commands, suite maps, installed-service checks and exact final tree policy when binding for that project. Bind the test result to the proposal, prohibit gate bypass, update local indexes and report pending installation tests. |
| Ledger Code Review and Plan Runner companions | Preserve applicable project-layer rules, local sign-off, local plan filenames and maintained solution placement. Apply the portable checklist, completed-plan and solution-index checks. |
| JAQE companions | Read the matching applicability conditions. Keep the optional routing markers and placeholders. A copied AegisSync example supplies no JAQE-specific requirement unless the project adopts it. |
| Pack companions and project profile | Use the applicability, technology, source-of-truth, verification, restrictions and handoff fields through Start and each workflow. Optional scaffolds stay optional. |
| AegisSync plan README and template | Keep the local directory layout and commands. Provide stage status, entry conditions, controlled stops, preservation boundaries, expected effects, risks, completion evidence, test impacts, next stage, closure and versioned links. State the authoritative source for steady-state requirements. |
| Ledger, JAQE and pack plan templates | Keep the project’s required layout, stage fields, completion log, scope, follow-on reviews and final test instructions. Reproduce the mandatory status when a manual test or binding project rule applies. |
| Ledger, JAQE and pack handoff templates | Preserve current state, goal, completed work, important files, decisions, checks run, checks still needed, risks, blockers, next action and what to read. |
| Praxis shared guidance | Compare all three shared guides, eight technology guides, both schemas and the catalogue with the frozen baseline. The existing standards, checklist, schemas, licence, module membership and dependency rules carry forward. The Start and Policy changes above add authority, discovery and migration checks. |

## Intentional policy choices

- **Review scope.** Full means an unqualified or explicitly Full audit, a binding stage or final requirement, or unbounded consequences with a stated reason. Focused covers a limited change and its affected readers. Keep the project’s stricter binding rules, including a required final Full review where adopted. An ordinary closure or retry alone does not trigger Full. Automated suite breadth follows its own requirements.
- **User acceptance.** Cadenza, Ledger and JAQE make the final user test status explicit. Restore the exact wording for meaningful manual scenarios and binding local requirements. Retain the source bundles’ automated fallback when the result can be established that way and no separate user test is required. Keep pre-stage prerequisites distinct from later acceptance.
- **Local rules.** Source projects own their SDKs, paths, machines, UX terminology, deployment details, commands, hooks and acceptance requirements. The release includes portable instructions and requires the maintainer to preserve all applicable local clauses and references before adoption. Retention of a companion file alone cannot prove that the correct client loads it. Archived entry points, superseded guidance and earlier temporary remediation exceptions remain historical evidence.
- **Domain requirements.** Domain Analysis carries the original Praxis rules, the project’s established identities and authoritative evidence, strategic DDD where adopted, and proportional selection of tactical patterns.

## Evidence for individual corrections

| Earlier requirement | Finding | Correction in 1.7.1 |
| --- | --- | --- |
| AegisSync architecture companion 12–14 and Code Review companion 7–16 | A direct independent assignment needed the same read-only and no-recursion rules as an automated reviewer. | Policy 78–86 requires one direct, read-only inspection, the local result format and separate baseline findings. |
| Cadenza architecture 192, Ledger 253 and JAQE 251 | Inheritance could pass a general SOLID check without tracing ownership or lifetime. | Architecture Review 333 checks the base contract, constructors, overrides, resource lifetime and disposal for actual adapters and substitutes. |
| AegisSync and pack architecture 340–350, Ledger 318–325 | Earlier coverage, inspected tests and executed tests could be reported together. | Architecture Review 367–369 requires separate source and observed evidence and names untested conditions. |
| AegisSync and pack refactor 41–56 and 132–144, C/L/J planning mode | Planning protected production source explicitly but omitted test source and several owner categories. | Refactor Planning 48 and 72 protect tests and include CLI parsing, transport, IPC, reports and diagnostics in the owner map. |
| AegisSync and pack refactor 185–247 and 293–314, C/L/J plan stages | The stage goal, changed types, preservation outcome, risks and downstream actions needed explicit coverage. | Refactor Planning 133 records them and requires characterisation when behaviour is uncertain. |
| Praxis Domain Analysis 1–89 and revised independent review policy | The original domain workflow lacked explicit routing for an unresolved rule seen by an assigned reviewer. | Domain Analysis 85 sends the consequence and needed evidence to the implementer without a recursive review. |
| AegisSync and pack Architecture Review and Code Review entries and C/L/J Read First lists | Source routing missed legacy profiles, context conventions and obligations embedded in retiring entries. | Start 13–17 discovers current authority and preserves reachable local obligations. Code Review checks the old rule when assessing migration. |
| C/L/J Documentation Refresh input and progress sections, earlier Praxis documentation-refresh blob `dc5091ca` | Onboarding prompts, prior plan records, acceptance evidence and missing templates were too implicit. | Documentation Refresh 61, 142 and 158 names the sources and conditions. |
| Earlier Praxis UI Review blob `15bc57ac` and A/S UI 152–175 | An unavailable non-editor interaction needed reproducible manual proof. | UI Review 155 extends the exact manual scenario requirement across all applicable interactions. |
| Cadenza Runner 194–209 and 255–275, Ledger 186–201 and 247–267, JAQE 214–229 and 284–304 | The mandatory post-completion user test wording and full stage reporting were weaker. | Plan Runner 141–153 restores the status sentence, 13 fields, both user-action outcomes and automatic continuation. Implementation Plan 189 records the test status in the plan as well. |
| AegisSync Runner companion 10–22, Ledger companion 11–14 and original Praxis runner | Reuse of compiled output, gate scope, plan index placement and handoff update needed explicit controls. | Plan Runner 113, 139, 161 and 163 binds reuse to matching inputs, preserves the gate and updates the actual plan paths and handoff. |
| AegisSync and Ledger planning templates and C/L/J Plan Runner preflight | A bare stages list could omit the next unfinished stage, actual gates and final test impact. | Plan Runner 46 and Implementation Plan 115 require an actionable next stage and final test plan, stage completion criteria and reasons for omitting an applicable recommended review. |
| Ledger Handoff 28–40 and project handoff template | The active plan alone could omit current acceptance evidence held by a completed plan. | Handoff Generation 46 starts from the plan with authority for the current acceptance. |

## Independent scenario walkthroughs

Each reviewer followed the corresponding installed entry and matching modules from the frozen candidate. These tabletop runs checked instruction-level outcomes without live clients, external services or desktop interaction.

| Skill | Deliberate gap or failure | Control and expected difference |
| --- | --- | --- |
| Architecture Review | Worker restart crosses a generated registration into a desktop-only service. Trace the unchanged caller, ownership and restart proof within the bounded review. | Worker-owned service permits restart with the UI closed. Avoid the false finding and report remaining runtime proof. |
| Code Review | Green core-only build includes an uncommented nested record. Raise a standards violation and include it in the inventory. | Adjacent type has a meaningful header. No finding for that declaration. |
| Documentation Refresh | README uses an old completion receipt, current installer acceptance is pending and an onboarding template is missing. Correct the status and report the gap. | The unchanged claim has current matching evidence. Preserve it. |
| Domain Analysis | An unavailable folder cannot establish a deletion. Retain pair identity and hold a disputed rule. | A reachable root can establish a particular missing file. Route that case to review. |
| Handoff Generation | Only a completed plan shows pending installation acceptance. Carry forward the verified package and release hold. | A matching acceptance receipt resolves the pending action. Retire the obsolete blocker. |
| Implementation Plan | A schema cutover plan offers only a build. Require actual compatible reads, authority, interruption, rollback or repair, and evidence. | A test demonstrates the deployed producer and reader combination. Record exact automated evidence where no manual obligation applies. |
| Plan Runner | An informational stop follows successful verification. Report the stage and continue to the ready next stage, while retaining the final manual release check. | A manual prerequisite for the next stage holds that stage and leaves unrelated authorised work available. |
| Refactor Planning | A fake masks real provider nullability and rollback. Require a disposable provider case and an explicit preservation boundary. | A local routine fix needs no new structural plan unless requested. |
| UI Review | Closing a modal after a refresh removes the original trigger and loses focus. With desktop unavailable, provide exact keyboard steps and expected visible and saved outcomes. | With the trigger intact, verify normal focus return and avoid an unrelated finding. |

## Release evidence

- The independent reviewers accepted manifest `822602963367F7912DDDD3B65D754245D9465CE98782E0DA3504B8B53FAC88F6`. Each matched all 25 manifest entries. The static link check covered all 100 distinct module selections after dependency expansion and both client path layouts.
- Manager passed fresh adoption, upgrade from 1.7.0, installed file and receipt verification, unchanged repeat, project companion preservation and rollback in six disposable configurations covering core and all modules with each client and both. The Claude layout was compared after accounting for its explicit link and companion rewrites.
- The release archive and selected default use the same validated manifest. The Praxis checkout applied the reviewed update and verified 20 managed files and nine workflows. Its project identity, adoption identity, tool selection and module requests were preserved.
- The Release build succeeded. All 482 discovered tests passed across three disjoint groups (151, 176, 155). The reported cases matched discovery by assembly, display name and multiplicity. There were no skips or duplicate case IDs. The suite exercised the real installed receipt, new bundled default, earlier compatibility kit, all selected skill routes and authored C# headers. The 11 existing complexity advisories remain.
- The [active plan](../.agents/implementation-plans/active/006-praxis-v1.6.0.md#framework-171-skill-audit) records the release, acceptance boundary and first next action. The local evidence directory at `artifacts/quality/Release/skill-audit-1.7.1/` contains the 204 verification-input hashes, three TRX reports and the normalised source fingerprints. Its `requirements.tsv` enumerates source paragraphs, list items and table rows with names, line ranges and the corresponding comparison group. It is an index into the audit, including examples, repeated and historical material. The reviews and scenarios establish the dispositions.
- The original Manager 1.8.0 installer includes framework 1.6.2. Future builds use 1.7.1. The updated PDF guides describe that future build selection. Release acceptance and live desktop tests retain their existing prerequisites.
