# Standards reconciliation for Praxis 1.7.0

This is the comparison record for [release 1.7.0](../kits/1.7.0/manifest.json). For daily work open [the standards index](../framework/guidance/standards.md), [review policy](../framework/guidance/policy.md) and [module directory](../framework/guidance/modules/). The rules ship in the kit. None of the comparison repositories, their commands or their local tooling are needed at run time.

## What failed and how to check the repair

Framework 1.6.2 delegated type headers to a project requirement. A new project could pass review without ever defining one. The earlier skill comparison covered the review instruction but missed the independent standard that gave it force. In 1.7.0 the core standard carries all five rules. Start, Plan Runner, Code Review and its detailed checks point to them. Profiles can supply stricter requirements.

| Requirement | Evidence expected |
| --- | --- |
| Every authored class, interface, enum and record | A short `//` explaining responsibility and purpose. Inventory each authored partial declaration, nested type, migration and test helper. Verify the explanation manually. |
| Public method with non-obvious expectations | Caller obligations, meaningful effects, failure and guarantees above the method. Clear trivial methods can stand alone. |
| Non-obvious implementation | The constraint, ownership, order or framework behaviour that makes the code necessary, explained in place. |
| Important public or cross-layer contract | Accurate XML documentation for tooling and callers, checked against implementation and failure paths. |
| Behaviour, ownership or sequencing change | Trace affected descriptions beyond the edit. Fix or remove stale explanations in the same change. |

Full Code Review covers the entire solution. Focused work covers changed and affected declarations. Report gaps with counts, exclusions, location, impact and correction. The [Praxis source test](../tests/Praxis.Tests/Verification/SourceQualityTests.cs) checks adjacent nonempty headers on compiler inputs, including attributes, partial declarations and nested types. An XML-only comment, a detached line or an empty header fails. The check cannot judge truth, purpose or inactive code. The [installation tests](../tests/Praxis.Tests/Frameworks/QualityTests.cs) cover the core obligation without .NET and skill routing with all modules for both clients. Other projects receive passive instructions. No analyzer, PowerShell script or build hook is installed.

## Compared inputs

Compared current working files on the development branches. The temporary pack has no repository requirement. Hashes below are SHA-256 prefixes of UTF-8 text with a leading BOM removed, LF line endings and trailing whitespace at end of file stripped. Source ranges are inclusive. Equal or overlapping clauses use one destination. The maps preserve requirement order within groups and call out adapted rules separately. Compare the behaviour and its evidence when maintaining these rules. Matching words alone cannot establish compliance.

| Source | Revision and location | Files |
| --- | --- | --- |
| AegisSync (A) | `dev` at `2a303890`, `.agents/standards` | 7 |
| Cadenza Music Library (C) | `dev-version-2` at `f49452a`, `.agents/standards` | 3 |
| Elena’s Business Ledger (L) | `dev` at `7f15409`, `.agents/standards` | 12 |
| JAQE (J) | `dev` at `f0cb33e`, `.ai/standards`, including pending coding and checklist edits | 12 |
| C#/.NET Windows standards pack (S) | Local `.agents/standards` snapshot | 12 |
| Praxis | `dev` at `61fbea0`, [1.6.2 guidance](../kits/1.6.2/guidance/) and [skills](../kits/1.6.2/skills/) | 3 shared guides, 8 modules, 9 workflows and Code Review checks |

The ranges below refer to [frozen guidance](../kits/1.7.0/guidance/). Core means `standards.md`. Policy means `policy.md`. Each specialist name refers to the same filename under `modules/`.

## AegisSync

| Document and input lines | Praxis location | Requirement disposition |
| --- | --- | --- |
| architecture-principles 1–28 | Core 83–121, 229–249 | Keep Clean/Layered direction, SOLID and MVVM where adopted. Treat service topology separately from logical layering. |
| 29–120 | Core 250–347 | Preserve Domain exclusions and ownership of workflow, platform mechanisms, display and composition. |
| 121–146, 147–206 | services 166–243 | Control surface, orchestrator and endpoints, including local roots on the coordinator host. Machine names are deployment data. |
| 207–239 | services 244–276 | Plan, approval, pairing, safeguards, baseline, destination proof, publication and truthful retry or failure. |
| 240–264, 265–304, 305–326 | Core 419–505 | SOLID, split and consolidation decisions, meaningful collaborators, constructor pressure, inventory guarantees across adapters. |
| 327–362 | Core 506–542 | Trace each drift check, shared authority and reviewer escalation. |
| automated-review 1–16, 123–137 | Policy 52–68 | Implementer preflight and five explicit SOLID evidence tests for all change sizes. |
| 17–38 | Policy 69–77 | Exact scope, isolated Release inputs, analyzer evidence, discovery and case multiplicity. Narrow additions exemption requires proof. |
| 39–70 | Policy 40–49, 78–85 | Isolated reviewer, access and identity, timeout, failure, exclusive gate, prior rejection and fresh receipts. Use project-owned commands. A direct reviewer records evidence separately. |
| 71–82 | Policy 69–77 | Prose, guide headers, packaged shortcuts, link and solution integrity. Instructions, standards and verification changes need code checks. |
| 83–114 | Policy 69–77 | Consumer suite mapping, version metadata, installer and roles, complete integration range. Preserve local names, runner and opt-in switches in project guidance. |
| 115–122 | Policy 5–14, 78–85 | The completed remediation’s temporary seven-suite bypass belongs only to its historical proposal. Honour actual final requirements. Plan closure alone never escalates Praxis review scope. |
| 138–157 | Policy 86–90, Core 30–37 | Compiler edges, semantic ownership, evidence of wiring, positive and negative controls and measurement history. Preserve all five investigation thresholds. Local rule IDs, counts and named exceptions stay local. Keep Praxis’s own 25 complexity signal and 50-token clone window. |
| coding-standards 1–48 | dotnet 49–87 | Scope, blockers, recorded deviations and nullable analysis. The approved SDK and platform belong to the project. Preserve .NET 11 where required without retargeting another product. |
| 49–100, 101–172 | dotnet 147–270 | Code shape, inheritance, DI, contracts, mutability, typed signals, culture and validation. |
| 173–212, 213–261 | dotnet 271–357 | Async context, cancellation, concurrency, file and stream safety, checksum scope and finalization. |
| 262–329 | dotnet 358–425 | Error categories, privacy, correlation, durable formats, network, process and configuration boundaries. |
| 330–352, 353–360, 361–372 | dotnet 426–508, Core 69–82 | UI, WPF, mandatory comments and test obligations. Shared rules apply without the optional module. |
| 373–409 | dotnet 550–593, Policy 69–77 | Verification commands, failure disclosure and every additional safety question. |
| persistence-and-artifacts 1–27, 28–53, 54–68 | durable-files 148–217 | Exact artifact roles and format examples, failed claims, retention, producer, consumer, recovery dependency, trace fields, evolution and cleanup. |
| service-and-job-design 1–42 | services 277–316 | Signed work, local scheduling, pairing, full inventory, leases, replay, transition and failure semantics. |
| 43–77 | services 317–351 | File protocol, per-action proof, crash recovery, three attempts, post-rename verification, interruption versus wait time and failed claims. Example IDs and reserved suffixes use neutral names. |
| 78–120 | services 352–394 | Reserved staging, verification before publication, failed payload and safety checklist. |
| ui-design-standards 1–90, 91–145 | ui 20–164 | Consequence, user mental model, navigation, progress, state and workflows. |
| 146–217, 218–306 | ui 165–325 | Control behaviour, selector write paths and explicit commits, visual language, validation, tables and filters. |
| 307–398, 399–448 | ui 326–467 | Risk and asynchronous states, keyboard and accessibility, density, localisation, privacy, interruption, help and latency. |
| 449–459, 460–515 | ui 468–533 | Telemetry remains disabled by default. Preserve consent, minimisation and learning constraints when expressly enabled. Preserve testing and checklist requirements. |
| ui-mechanics 1–30, 31–55, 56–93, 94–109 | ui 560–665 | Apply matching file-sync cases only. Preserve folder pairs, plan actions and reasons, differences, progress, warnings, retained histories, review and control-surface tests. |

## Cadenza

| Document and input lines | Praxis location | Requirement disposition |
| --- | --- | --- |
| architecture-principles 1–32, 33–51 | Start 11–18, Core 104–121, 229–249, Policy 52–68 | Binding architecture discovered from local standards even without a profile. Maintain inward dependencies and all five SOLID tests. |
| 52–88, 89–121, 122–149 | Core 250–347, dotnet 121–146 | Entity and domain identity, use cases, options, validation, DTO and edit projections, EF and imports, navigation, view mechanics and executable composition. |
| 150–165 | Core 342–347, 543–760 | Preserve primary and display identifiers, metadata ownership, child relations, CSV quoting and encoding, store authority, enum presentation and persisted view keys as the catalogue case. Require approval for model changes. |
| 166–188, 189–207, 208–235 | Core 348–418 | Projection and layout responsibility, simplicity, dependency checks, warning signs, questions and escalation. |
| coding-standards 1–41 | dotnet 88–120 | Scoped edits, behaviour preservation, search, parsers, generated files, naming, type inference, nullable handling and cohesive helpers. |
| 42–67 | dotnet 121–146 | WPF mechanics, explicit validation, failure visibility, repository boundaries and imports. |
| 68–114 | Core 69–82, dotnet 449–456, 469–508 | All five mandatory comment rules plus framework traps, stale rationale, service ownership and XML discipline. |
| 115–149 | dotnet 550–593, Policy 69–77 | Actual solution commands, isolated outputs for locks, no shared workers, complete required non-interactive suite, desktop permission, performance automation and owned-process cleanup. |
| 150–161, 162–180 | wpf 345–402, dotnet 594–613 | Grouped and flat navigation, bidirectional and boundary jumps, widths, restored state, scope, verification, documentation and referrals. |
| ui-mechanics 1–33, 34–50 | wpf 193–242 | Owner boundaries, every binding and selection write path, record reuse, autocomplete, caret zero, CRLF, reentrancy, Delete, undo and STA versus live checks. |
| 51–76 | wpf 243–268 | Group order, viewport geometry, request generations, trailing reserve, boundary clamping, focus, exact-target guard and column rebuilding. |
| 77–95, 96–119 | wpf 269–311 | Stored width bounds and application timing, tree hit testing, typed prefixes, focus, shortcut precedence and media command handling. |
| 120–138, 139–152 | wpf 312–344 | Complete publication, membership, caching, preload and render ownership, virtualised scrolling and measured anchors. |
| 153–193, 194–210 | wpf 345–402 | Entire interaction checklist, cross-record save, discard and reopen sequence, visible and stored values, and rationale at WPF traps. Keys and product names describe adopted behaviours. |

## Ledger, JAQE and the standards pack

The three collections contain the same twelve filenames. Compare the rows by subject across all three. Ranges refer to S unless L or J is specified. The two applications retain the five mandatory comment rules verbatim. Ledger’s UI and WPF text matches the pack after normalisation. Its additional SOLID reporting check survives in Core. JAQE’s earlier local directory name is a discovery option, never a dependency.

| Document | Input lines | Destination and differences |
| --- | --- | --- |
| architecture-principles | 1–145 | Core 83–227. All ownership, topology, state, decomposition, DI, decision and drift rules. Strengthened with the layer and ownership requirements from A and C. |
| coding-standards | 1–44, 45–61 | dotnet 49–120, 147–184. Incorporate the longer composition and substitution rules even where L and J condense them to one sentence on line 45. |
| coding-standards | 62–116, 117–155 | dotnet 185–308, 509–549. Names, results, DTOs, typed states, comparison, nullability, async and service lifetimes. L and J 46–139. |
| coding-standards | 156–189, 190–228 | dotnet 309–425, 509–549. Stream and file failure, verification, hash scope, structured errors, formats, external tools and configuration. L and J 140–212. |
| coding-standards | 229–236, L and J 213–219 | Core 69–82, dotnet 449–456, 469–508. Require the stronger four-project rule over general selective-comment advice. |
| database-standards | 1–167 | database 15–181. Retain all provider, schema, query, transaction, migration, history, testing and checklist rules alongside Praxis SQLite and SQL Server specifics. |
| domain-data-integrity | 1–217 | Core 543–759. Stable IDs, references and snapshots, authoritative ownership, financial history, external lineage, migration, review triggers and severity. |
| persistence-and-artifacts | 1–126, L and J 1–124 | durable-files 21–146. Preserve the pack’s independent producer and consumer version combinations or coordinated upgrade and verification, omitted in L and J. |
| review-checklists | 1–134, L 1–137, J 1–136 | Core 1049–1185. Use L’s full checklist including missing comments, changed descriptions and concrete SOLID reports with type, principle and practical impact. |
| security-and-boundaries | 1–147 | Core 761–907. Preserve each ownership, permission, secrets, input, process, network, privacy, dependency and installer rule. |
| service-worker-and-job-design | 1–148 | services 17–164. Preserve role, lifetime, state, shutdown, retries, claims, progress, Windows and test rules independently of the transfer case. |
| testing-and-verification | 1–139 | Core 909–1047, Policy 69–77. Include levels, failure cases, xUnit, desktop permission, build, format, analyzer, performance and evidence. Scope stack-specific defaults to .NET. |
| tooling-and-dependencies | 1–58 | dotnet 614–671. Preserve SDK selection, tools, NuGet, CI, generator inputs and checklist. Use project-owned commands. |
| ui-design-standards | 1–98, 99–141 | ui 20–236, 534–559. Preserve task, state, workflow, controls, user intent, visual grouping, activation click, saved layout and monitor bounds. |
| ui-design-standards | 142–218 | ui 237–369, 534–559. Feedback, validation, stable selection, incidental resize handles, stale results, sorting, filters, destructive defaults and asynchronous ownership. |
| ui-design-standards | 219–266 | ui 370–467, 477–559. Accessibility, resize, localisation, privacy, verification and regression lessons. |
| wpf-mvvm-standards | 1–155 | wpf 37–191. Preserve complete MVVM ownership, commands, binding, dispatcher, lifetime, state transitions, resource, accessibility and verification rules alongside the Cadenza mechanics. |

## Praxis baseline and routing

All three shared guides, eight technology modules, nine entry points, the detailed Code Review checks and the project receipt were compared separately from the other projects. The source and release layouts remain compatible with Manager 1.8.0. Existing rules on module resolution, review scope, user authority, project records, safety and evidence continue to apply. The SQLite and SQL Server modules are unchanged. The review policy retains the distinction between review scope and suite selection.

| Workflow | Added obligation |
| --- | --- |
| Architecture Review | Resolve adopted architecture, dependency direction, authority, substitution and projection ownership. |
| Code Review | Complete the declaration inventory, five comment checks and full subject checklists. Report omissions even for projects without a local standard. |
| Documentation Refresh | Compare implementation, contracts, headers and data flow. Report issues outside editing authority. |
| Domain Analysis | Establish identity, ownership, history, units, lifecycle and import assumptions before design. |
| Handoff Generation | Transfer standards, exclusions, violations, evidence and outstanding acceptance. |
| Implementation Plan | Assign requirement owners, comment and verification checks and approval boundaries. |
| Plan Runner | Perform preflight, implement explanations and check coverage before completion. |
| Refactor Planning | Compare complexity and coordination costs, distinguish duplication types and preserve rationale when owners move. |
| UI Review | Trace input, focus, selection, layout, state reuse and visible versus stored results. |

## Input fingerprints

| File | A | C | L | J | S |
| --- | --- | --- | --- | --- | --- |
| architecture-principles.md | `b137499b879d` | `5db8014bd0d7` | `cd325231cd76` | `4c8d0f82776c` | `cd325231cd76` |
| automated-review.md | `e20057ccb6d1` | — | — | — | — |
| coding-standards.md | `5680f6a3d6c5` | `ca59ab3428fb` | `aba146897b68` | `aba146897b68` | `42cc97569747` |
| database-standards.md | — | — | `137aa2534580` | `137aa2534580` | `137aa2534580` |
| domain-data-integrity.md | — | — | `5fa89f06d121` | `5fa89f06d121` | `5fa89f06d121` |
| persistence-and-artifacts.md | `a54dbddf7945` | — | `0a0248eaaa95` | `0a0248eaaa95` | `2e0937b6ff66` |
| review-checklists.md | — | — | `85ee0c36e127` | `e901e68a7071` | `1f9182e8a415` |
| security-and-boundaries.md | — | — | `ca5514ba0712` | `ca5514ba0712` | `ca5514ba0712` |
| service-and-job-design.md | `93ce2786158e` | — | — | — | — |
| service-worker-and-job-design.md | — | — | `f0f0540a5989` | `f0f0540a5989` | `f0f0540a5989` |
| testing-and-verification.md | — | — | `0ca11ab05c67` | `0ca11ab05c67` | `0ca11ab05c67` |
| tooling-and-dependencies.md | — | — | `ae797d4234eb` | `61d5d558ce06` | `ae797d4234eb` |
| ui-design-standards.md | `897ed62ffdc4` | — | `8ea4ea0a6de7` | `8ea4ea0a6de7` | `8ea4ea0a6de7` |
| ui-mechanics.md | `48a1406fb175` | `cec3f5386b2b` | — | — | — |
| wpf-mvvm-standards.md | — | — | `fa25e0bd999a` | `fa25e0bd999a` | `fa25e0bd999a` |
