---
name: documentation-refresh
description: Refresh or audit documentation against requirements, implementation, tests and observed behaviour. Use for stale instructions, rule changes, status drift, renamed artifacts, missing coverage or contradictory claims.
---

# Reconcile documentation

Start with the [shared guidance](../../framework/start.md). Read this skill’s `references/project-guidance.md` if present and the applicable installed modules.

## Establish the assignment

Identify the audience, requested scope, baseline and source of authority. Distinguish a read-only audit from permission to edit documents. A documentation task confers no authority to alter product behaviour. Preserve unrelated work, historical records and explicit decisions.

Read the relevant setup, architecture, requirements, decision and rule records. Check active plans, progress, handoff and release status. Inspect the current implementation, actual consumers, project and build settings, schemas, tests, shipped output where available and pending changes. Give particular attention to these claims.

- Safety, security, authorization, trust, or privacy guarantees.
- Verification or finalization guarantees.
- Checksum behavior.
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
| Partial or missing implementation of an accepted rule | Preserve its wording and ID. Identify the unmet case, current limitation, consequence, owning component and verification needed. |
| Future proposal | Label it planned, pending or superseded according to the actual decision. Keep it out of current operating instructions. |
| Conflicting decisions or unclear evidence | Cite both sources, narrow the claim to what can be shown, identify the decisive check and escalate only unresolved intent. |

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

## Comments and public contracts

Inspect nearby comments and API or XML documentation for outdated invariants, ordering, error behaviour, return values, cancellation, side effects and ownership. Trace guarantees beyond edited lines. Update source comments only within authority. Preserve the reason for non-obvious mechanics, remove misleading claims and avoid narrating obvious code. Record implementation problems for the owning review.

## Verify the refresh

- Check relative links and anchors from the reader's location, including renamed files, casing, solution entries, indexes, manifests and generated destinations. Search for references to the retired path or terminology. Preserve valid historical references.
- Compare examples with the actual parser, configuration defaults, supported versions, tool name, arguments, working directory, output, exit code and cleanup. Use safe sample data. Run only authorised examples in isolation. Mark any unexecuted instructions.
- Check commands against the supported installation as well as the development layout. Check that copied examples exclude private values. Inspect rendered tables, lists and code fences where relevant.
- Apply the project's required verification. Ordinary prose may need only a consistency check. Treat machine-consumed documentation, packaged guidance, templates and generated inputs as behaviour when they control a workflow. Exercise their consumers and check stale generated output.
- Review the diff for accidental changes to code, policy, approvals and unrelated edits. Resolve only changes you own. Report outstanding inconsistencies and rerun affected checks after corrections.

## Report

Summarise the documents and reasons for changes, evidence inspected, mismatch classifications, stable IDs affected, verification actually performed and unresolved limitations. Name any needed `code-review`, `architecture-review` or `refactor-planning` and the specific reason. If no updates are warranted, give the basis for that conclusion and any remaining gaps.
