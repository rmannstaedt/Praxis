---
name: documentation-refresh
description: Refresh or audit documentation and agent context after changes to code, architecture, commands, configuration, behaviour, artifacts, structure or decisions. Verify claims against implementation without changing product behaviour.
---

# Reconcile documentation

Start with the [shared guidance](../../framework/start.md). If `references/project-guidance.md` exists, check its applicability and use the matching local instructions.

Use the [My Thoughts progress log](../../framework/start.md#my-thoughts-progress-log) for longer documentation updates and audits.

## When to refresh

- After meaningful implementation work.
- After architecture, requirements, workflow, safety, security, UI, CLI, database, service, worker, job, artifact, or project-structure changes.
- After public behavior, command-line behavior, artifact formats, configuration, migrations, or generated outputs change.
- After a feature or refactor changes how the system actually works.
- When documentation may have become stale.
- When documentation claims need checking against implementation.
- Before handing work over to a future Codex session.

For tiny local edits a short progress or handoff note may suffice.

## Required standards

Use the [standards index](../../framework/standards.md) and [review policy](../../framework/policy.md) with the matching modules below. Check the mandatory C# headers, public-method explanations, XML promises and data-flow descriptions against ownership and behaviour. Report gaps outside editing authority. For prose changes inspect inbound links and packaged guides. Treat changes to standards and skills as verification-affecting.

## Supporting modules

Trace each claim to the relevant implementation and test. Resolve the guides in the `modules/` directory beside the shared `start.md`. Apply every matching rule, including dependencies.

- Read `ui.md` for screens, navigation, interaction and accessibility instructions. For Windows Presentation Foundation, also read `wpf.md` and `dotnet.md`.
- Read `dotnet.md` for SDK, build, package, public API and XML documentation claims in managed projects.
- Read `services.md` for host setup, scheduling, worker outcomes or retry instructions. Use `durable-files.md` for schemas for files, report paths, retention and restore instructions.
- Read `database.md` for record semantics, schema, query and upgrade claims. Add `sqlite.md` for SQLite and `sqlserver.md` for SQL Server wherever each is used.

If a matching guide is absent, name the gap and the evidence still needed. Use available project guidance and keep unresolved obligations open.

## Establish the assignment

Identify the audience, requested scope, baseline and source of authority. Distinguish a read-only audit from permission to edit documents. A documentation task confers no authority to alter product behaviour. Preserve unrelated work, historical records and explicit decisions. Update only relevant documentation and agent context. Do not edit source, project files, schemas, migrations or generated artifacts, regenerate outputs or change runtime behaviour without explicit authority for that work. Verify existing claims against implementation before relying on them.

Read the relevant onboarding, setup, architecture, requirements, decision and rule records. Check active plans, progress, handoff and release status. Inspect the current implementation, actual consumers, project and build settings, schemas, tests, shipped output where available and pending changes. Give particular attention to these claims.

- Safety, security, authorization, trust, or privacy guarantees.
- Verification or finalization guarantees.
- [Cryptography and checksum decisions](../../framework/standards.md#before-introducing-cryptography). Check the stated purpose, evidence source and failure behaviour against the actual reader. Keep experimental checks distinct from supported file format requirements. Explain what a successful check establishes and what remains unknown.
- Staging markers, proof artifacts, failed payloads, or equivalent artifact-proof behavior where relevant.
- Project-specific authorization, restricted-scope, trust, signing, or endpoint/service-boundary behavior.
- Retry, resume, cancellation, shutdown, timeout, and partial-failure behavior.
- Destructive action guards.
- CLI commands, options, exit codes, and output.
- Configuration and options.
- Output artifacts, file formats, artifact names, JSON/JSONL formats, report formats, logs, migrations, and retention.
- Service, worker, queue, job, scheduler, and background-processing flow.
- UI state, command availability, validation, progress, accessibility, and control-surface behavior.
- Database schema, migrations, concurrency, transactions, and data access rules.

Check related active plans before refreshing project status. Follow the repository’s plan lifecycle for completed or superseded
work. Keep temporary execution history in plan or context files and put durable decisions, implemented behavior, changed rules,
and current project state in the appropriate project documentation.

Inspect the affected README, agent instructions, profiles, onboarding material and recurring prompts as separate entry points. Follow their actual paths to the authoritative guidance. Search related active, completed and superseded plans. Match the latest applicable verification evidence to the exact behaviour and proposal before changing a status claim.

## Documentation Roles

Follow the repository’s documented roles and existing layout.

- Setup guides and READMEs describe project use and navigation.
- Design and requirements documents describe the system and its expected behavior.
- Engineering standards define conventions and rules.
- Project context records current decisions, progress, and handoffs.
- Implementation plans track staged execution and its verification.
- Skill folders contain their own reusable procedures and bundled references.

Prefer one maintained owner per claim and link to it from other entry points. Keep current operating instructions distinct from historical decisions, release notes, proposals and execution logs. Where a translation, generated page or packaged help file exists, locate the source and regeneration procedure. Preserve audience, language and terminology.

## Trace in both directions

1. From each consequential statement, find the governing requirement, implementing symbol or configuration, actual caller and evidence. Check failure, interruption and recovery as well as success.
2. From each changed behaviour, trace back to the reader who needs to know. Inspect navigation, examples, diagrams, help, comments, rule IDs, automation instructions and other consumers of the affected contract.
3. Record the claim, document and location, intended status, implementation evidence, conclusion and action. Separate implementation present in source from behaviour observed, packaged, deployed or accepted. Avoid upgrading evidence by changing tense.

| Evidence | Action |
| --- | --- |
| Implemented and accurately described | Keep it. Record the verification limit when consequential. |
| Implemented differently from obsolete instructions | Correct the relevant instructions, examples and dependent references. Retain the historical record in context. |
| Implemented but undocumented | Explain the supported behaviour where callers or users will look for it. Avoid promising accidental behaviour. |
| Partially implemented | Identify which paths work and the exact missing case or guarantee. Retain the rule and ID, label the limitation and record the impact, owner and test needed. |
| Not implemented | Preserve its wording and ID. Identify the unmet case, current limitation, consequence, owning component and verification needed. |
| Future proposal | Label it planned, pending or superseded according to the actual decision. Keep it out of current operating instructions. |
| Unclear, including conflicting decisions | Cite both sources, narrow the claim to what can be shown, identify the decisive check and escalate only unresolved intent. |

For example, a requirement says retry preserves the original operation ID. A unit test covers retry within one session, while restart generates a new ID. Keep the requirement, document the restart gap and propose a restart-and-replay test that checks the final effect count. Do not silently relax the requirement or claim coverage across restart.

## Reconcile the documents

Follow naming and status conventions. Update the smallest coherent set of affected claims and links. Keep entry points concise. Put detailed procedures, design decisions and volatile progress in their established homes. Check these common sources of drift.

- Paths and folder names.
- Filenames and documentation conventions.
- Old project names.
- Command names, options, exit codes, and examples.
- Target frameworks and SDK claims.
- Rule IDs.
- Type, namespace, component, or runtime-role names.
- Artifact names and schemas.
- Status claims such as implemented, complete, supported, guaranteed, validated, verified, final, or deprecated.

Hyphenated documentation filenames are preferred where the repository already uses that convention. Do not introduce mixed filename conventions without a reason.

Verify agreement across the document set.

- Setup instructions, project documentation, context, implementation plans, and standards agree on current facts and rules.
- Formal docs and agent context agree on current project state.
- Safety, service or endpoint, staging, finalization, and verification claims match actual implementation.
- Implementation plans distinguish completed work from planned work.
- Progress and handoff files do not present old blockers as current blockers.
- Numbered rule catalogs remain internally consistent.
- Links and referenced paths point to existing files where practical.

## Rule and requirement handling

For domain changes use `domain-analysis` to compare the project-owned record with decisions, examples, code and tests. Preserve rule IDs, sources, status and supersession rationale. A changed implementation alone cannot confirm a business rule. Update the linked record only when authorised, otherwise propose the exact change and identify the owner of any disputed decision.

Preserve established IDs and their histories. Never renumber for appearance or reuse a retired ID. If an authorised decision changes meaning, follow the project's replacement or versioning convention, record the decision and update consumers.

- Update the rule text.
- Update references to that rule.
- Note whether the implementation currently satisfies the rule.
- Distinguish accepted requirements from proposed requirements.
- Avoid presenting future or aspirational rules as currently enforced.

If an implementation gap is discovered against a numbered rule, document it clearly as a gap, limitation, or pending implementation item.

## Handoff, Decisions, and Progress

In handoff notes, record the current goal, state, files in focus, relevant constraints, unresolved issues, and next actions.

In decision records, capture durable choices, rationale, relevant alternatives and tradeoffs, and their implications.

In progress notes, capture recent completed work, current state, evidence or documentation gaps, blockers, and next actions.

Preserve safety and architecture context, important discoveries, warnings and affected areas in handover and progress records. Record implementation verification, final user acceptance and release status as separate facts. Leave closure and plan moves to authorised work. Record a proposal for a move when only the documentation refresh is authorised. Verify incoming links, solution entries and outgoing references when a move is in scope.

## Comments and public contracts

Inspect nearby comments and API or XML documentation for outdated invariants, ordering, error behaviour, return values, cancellation, side effects and ownership. Trace guarantees beyond edited lines. Report stale comments and XML docs. Edit them only with explicit permission for adjacent comment changes. Keep them short and follow coding standards. Avoid a general commenting pass. Preserve the reason for non-obvious mechanics, remove misleading claims and avoid narrating obvious code. Record implementation problems for the owning review.

## Verify the refresh

Always perform a consistency pass. Compare significant safety, security, workflow, verification, UI, database and architecture claims with current code. Record claims that could not be verified. For prose alone no build is needed unless the project requires one. Reassess relevant builds and tests for authorised source, project, generator input, command, artifact format, schema or migration changes. If this work unexpectedly alters source or project files, stop and report the paths and changes. Preserve unrelated edits.

- Check relative links and anchors from the reader's location, including renamed files, casing, solution entries, indexes, manifests and generated destinations. Search for references to the retired path or terminology. Preserve valid historical references.
- Compare examples with the actual parser, configuration defaults, supported versions, tool name, arguments, working directory, output, exit code and cleanup. Use safe sample data. Run only authorised examples in isolation. Mark any unexecuted instructions.
- Check commands against the supported installation as well as the development layout. Check that copied examples exclude private values. Inspect rendered tables, lists and code fences where relevant.
- Apply the project's required verification. Ordinary prose may need only a consistency check. Treat machine-consumed documentation, packaged guidance, templates and generated inputs as behaviour when they control a workflow. Exercise their consumers and check stale generated output.
- Review the diff for accidental changes to code, policy, approvals and unrelated edits. Resolve only changes you own. Report outstanding inconsistencies and rerun affected checks after corrections.

Flag missing, stale or unreachable templates, generator inputs and links before using them to refresh output. Name the affected workflow and report what can be verified without the missing material.

## Report

Include the following, grouping related changes.

- Documents changed.
- Why they changed.
- Implementation/documentation mismatches found.
- Implementation gaps documented.
- Implemented-but-undocumented behavior added.
- Consistency checks performed.
- Rule IDs added, changed, deprecated, or marked not yet implemented.
- Source files inspected for correlation.
- Verification performed.
- Anything intentionally left unchanged.
- Unresolved questions or recommended follow-up reviews.

Distinguish source evidence from observed results and list the mismatch classifications. Name any needed `code-review`, `architecture-review` or `refactor-planning` and the specific reason. If no updates are warranted, give the basis for that conclusion and any remaining gaps.
