---
name: domain-analysis
description: Establish the business rules needed for systems design, architecture review, implementation planning or refactoring. Use for domain discovery, owner interviews, conflicting requirements, changes in business meaning, bounded contexts or a project domain record. Check existing answers before asking questions.
---

# Domain Analysis

Start with the [shared guidance](../../guidance/start.md). If `references/project-guidance.md` exists, check its applicability and follow the relevant local instructions. One agent can perform this workflow. Return the result to the original task without starting a second plan or review.

## Identify the decision

Before substantial systems design, architecture decisions or refactoring, ask what the system must decide, for whom and with what consequences. Also revisit a rule when new evidence changes its meaning. Scope the investigation to decisions the work can affect. For a mechanical change with no affected business decision, continue without an interview or new document.

1. Read the applicable project instructions and any relevant domain record, glossary, workflows, decisions, contracts and earlier answers. Locate the accountable human owner of each rule. Check dates, scope and superseding decisions. A current decision by the owner can settle a question without another interview.
2. Walk a real case from the initiating person or event through the decision to every visible and durable effect. Check code, tests, data examples and operational instructions. Separate observed behaviour from intended behaviour. A passing test demonstrates an expectation someone encoded. Identify the source that authorises it.
3. Identify ambiguous terms, missing exceptions and conflicting claims. Check whether each source describes the same context and period. Preserve both sides of any genuine disagreement. Show what would change under each interpretation and who can resolve it. Never promote an inference to a confirmed rule by repetition.

## Required standards

Follow the [standards index](../../guidance/index.md), matching prerequisites and [review policy](../../guidance/policy.md) for this assignment. Apply the identity and history guidance when durable records are involved. Capture authoritative identities, historical snapshots, aggregate ownership, units, lifecycle and import assumptions before design. Trace ambiguous relationships to examples and failing boundary cases.

## User choice

Name the decision owner. Contrast observed behaviour with current intent and include an authorised counterexample to any proposed restriction. Follow the five questions before treating it as a requirement. Recheck scope when new effects appear, after a retry and on resumption. Read added topics before acting. Apply the common rules even when this is the only skill installed.

## Interview only where an answer matters

Ask the user or identified decision owner in small batches. Lead with the unresolved case that would most change the outcome. Use their words. Explain briefly why the answer matters. Follow the answer before choosing the next question. Avoid a fixed questionnaire or asking the user to select an implementation pattern.

- Start with a concrete event and the expected outcome. Vary one condition at a time. For instance, “What should happen when a single file disappears?” Then, “What if the entire folder is unreachable?”
- If someone asks for a “verified” import, ask what the user needs to know before viewing, accepting or using it. Contrast a damaged file with an intact file from an unknown publisher. Carry the agreed outcomes into the [cryptography decision](../../guidance/security/cryptography.md).
- Where relevant, ask who may act, what identifies the same thing over time, which transition is allowed, what must always remain true and which exceptions take precedence. Check partial results, concurrent actions, time boundaries, reversibility and what the user must be able to recover.
- Restate the rule in the owner's language. Give an example and a counterexample with observable outcomes. Invite correction. Attribute confirmation only to the person or authoritative decision that supplied it. If the user lacks authority, record the proposed interpretation and the owner needed.
- Stop as soon as the decision is supported, the user has no more information or they end the interview. Silence leaves the question open. In a read-only review or unattended run, report missing decisions within the assignment's communication limits. Do not repeatedly prompt or expand a review into a discovery project.

## Model the business at the right scale

**Strategic Domain-Driven Design (DDD) is required when the project’s instructions declare it domain-aware.** Consult the domain owner on the language and boundaries. Use the same agreed terms in conversation, design, code and tests. A small project can have one bounded context and a short glossary.

1. Define the ubiquitous language within each bounded context. Give each term its meaning, examples, distinctions and common misleading synonyms. Check where the same word means different things or several names conceal one concept.
2. Map each context to the responsibilities, decisions and invariants it owns. Identify the authoritative source, permitted writers and downstream consumers. Trace the processes, state changes and events that cross boundaries. Specify who translates terminology, identities and units, how stale or conflicting facts are handled and which information must survive the crossing.
3. Check the model against a normal case, an exception and a recovery path with the owner. Distinguish business boundaries from existing folders, tables or services. For example, “available” in a catalogue may mean listed, while in fulfilment it may require stock that can be reserved.

**Tactical DDD is optional.** Consider entities for enduring identity, value objects for equality and validation, aggregates for rules that must hold together, repositories for persistence boundaries, domain services for decisions spanning concepts and domain events for facts other parties need. For each proposal show the rule it protects, the failure it prevents, its costs and a simpler alternative. A stable identity alone does not require a repository. Leave design selection to the authorised design work.

## Assess each decision separately

| Knowledge | Evidence and consequence |
| --- | --- |
| **Sufficient** | Cite the applicable confirmed rule, source and example. Proceed within the existing authority. |
| **Conditional** | State the unresolved choice and effects of each answer. Continue work valid under every plausible answer. Isolate the choice and defer commitments that depend on it. |
| **Insufficient** | Hold the dependent decision. Identify the missing fact, accountable owner and evidence required to resume. Continue independent work. |

These assessments describe available knowledge. They grant no review verdict, permission to edit, release approval or exception to a binding requirement. For disputed behaviour, distinguish preserving today's behaviour in a refactor from approving it as the desired rule. Raise any behavioural correction separately.

## Keep knowledge with the project

Use the existing project-owned, Git-versioned record. Where none exists and documentation is authorised, start with `docs/domain/Domain.md` and link it from `AGENTS.md` or the project’s existing linked guidance when in scope. Keep it outside managed skills, framework content and installation metadata. Respect existing IDs and link authoritative sources. Preserve prior decisions, why they changed and their replacements. Summarise agreed conclusions without private transcripts, personal data or secrets.

Use the following template selectively. A single file is enough until separate linked records make maintenance easier.

```markdown
# Domain
## Glossary and context map
Term and meaning by context | Owner and responsibility | Translation at boundary
## Processes and events
Actor or trigger | Preconditions | Decision | State change and effects | Recovery
## Rules
### DOM-AREA-001 — Short business statement
- Context, scope and invariant
- Status, source link, accountable decision owner and decision date
- Example and expected result
- Counterexample, exceptions and precedence
- Verification and links to decisions, implementation and tests where available
- History, superseded decisions and rationale
## Open questions
Question | Affected choice | Consequence | Owner | Evidence to resume
```

Use **confirmed** for authoritative intent, **inferred** for a conclusion from observations, **proposed** for an option awaiting agreement, **disputed** for incompatible claims and **unknown** for missing information. Record unknown owners or dates honestly. Keep rule status separate from the knowledge assessment for a particular decision. Change the record only within an authorised documentation task. Otherwise return the proposed delta to the writer. A missing record alone need not block work supported by other evidence.

In an assigned independent review, report an unresolved rule to the implementer with the affected consequence and the evidence the domain owner would need to supply. Do not start a recursive review or assume authority to contact another party.

## Carry the rule through delivery

For each affected decision return the assessment, rule IDs and sources, examples, open questions, work that can proceed and precise conditions for resuming deferred work. Pass these to the requesting workflow. Reopen only affected rules when the scope, an exception, a contradiction or a new decision invalidates an earlier answer.

For example, an owner may distinguish “unavailable” from “absent”. Record what can still be done in each case and what observation justifies that distinction. Trace it through the decision owner, every writer and reader, recovery, visible choices and tests. Preserve the rule ID through design, review, documentation and handoff. The project owns the decision.
