# Why Praxis works this way

**Source** — Ruben’s *Codex Skills and Workflows* conversation in the *Code Projects* project,
from the first question about reusing skills through the Praxis seed handover.
These notes preserve the reasoning and examples behind the [handover](../Praxis-Handover.md).
They are design history. The [pilot record](../.agents/implementation-plans/active/001-praxis-pilot.md#exact-resume-point)
defines the current checkpoint. Historical prompts grant no permission to run work.

## What Ruben wanted to carry between projects

Praxis means putting accumulated experience into practice. Ruben wanted to combine the best
ideas from different projects, make a new project easy to start, bring existing projects
onto the same workflows, and get improvements back into older projects cheaply.

A useful test of that ambition is whether a defect in one product improves the next review
in another. Keep the reproducer with the product. Extract the general failure mechanism,
identify any technology-specific checks, then demonstrate the lesson on a second example.

For instance, Cadenza’s orchestra field once carried state from recording A into B.
The general test creates state on A, changes identity, checks B, discards and reopens B.
The WPF module can explain collection views and binding timing. Cadenza owns the exact field.
Try the same pattern with Ledger students, sync profiles, CodeWeave overloads or JAQE documents.
Check what gets saved, played or opened as well as what appears on screen.

## What changed during the discussion

| Earlier idea or observation | Direction carried forward |
| --- | --- |
| Install one global copy of every general skill. | Maintain one source and pin the selected release in each adopting repository. An older branch or a second machine should have the matching guidance. |
| Broad code review by default, because defects surface in untouched files. | Ruben retained that concern and changed the default for implementation to **Focused**. Follow the behaviour through unchanged readers. Use **Full** when requested, required by policy or justified by impact that cannot be bounded. |
| Expose separate operations for first review, corrections and closure. | The user chooses breadth when needed. The runner supplies purpose, previous findings and evidence automatically. Test selection is independent. |
| Run everything in the active directory or pause after every stage. | Run the authorised plan and stages. Select a unique applicable plan, resolve real ambiguity and honour specific waits. A checkpoint normally calls for verification and a recorded decision. |

In an earlier Windows session, Ruben reported that user-level skills under `~/.codex/skills`
loaded while those under `~/.agents/skills` did not. This says nothing conclusive about
repository-local discovery in a current session.
A restart, new session and reverted changes coincided with fewer permission prompts. Several
variables changed together, so the cause remained unknown. The useful future check is to
observe **which skill and companion a fresh session actually selects**, compare that with the
pin, and detect duplicate names. Record access problems separately. The experiment gives
no reason to change global configuration or assume that a successful file copy proves discovery.

## From planning to completion

Ruben wanted Codex to save a plan automatically when a refactor warrants one, so another
session can execute it without reconstructing the conversation. These details matter when
expanding the [pilot runner](../fixtures/1.1.0/plan-runner.md).
The source links below point to the AegisSync revision used in the pilot.

1. **Plan only as much as the work needs.** Prefer one verifiable stage when practical.
   For substantial, risky or cross-session work, create or update the relevant plan.
   Record the owner, what must stay unchanged, observable result, tests and rollback point.
   A planning request can end with a durable plan and zero implementation edits.
2. **Make open questions actionable.** Identify the affected stage, options and consequences.
   Look for decisions already made. Raise unresolved material choices together before dependent
   work. For example, who chooses which data roots a destructive reset may touch, and what
   should happen to an empty root? Those decisions belong in the plan before changing the handler.
3. **Schedule follow-up work when planning.** A code review compares the result with the plan.
   Ownership or topology changes can warrant architecture review. UI transitions can warrant UI
   review. Refresh affected documentation and include the next stage in the handoff.
   See the [planning triggers](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/refactor-planning/SKILL.md#L60-L72).
4. **Give the runner responsibility for filing the plan.** Reconcile the plan with the checkout
   [on resume](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/plan-runner/SKILL.md#L25-L36).
   Once required verification, reviews, documentation and decisions are accounted for,
   move the finished plan from `active/` to `completed/` where that is the project’s
   [filing convention](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/plan-runner/SKILL.md#L105-L118),
   update links and solution entries, and report the final path. If authorised work ends
   before the plan does, record the resume point and keep it active. Clarify ambiguous
   abandonment or replacement. Record pending release tests separately.

## Review examples to keep with the shared skills

### Locate the contract defect

The thread distinguished three ways a caller and implementation can disagree. A reviewer
should name the guarantee, find the first consumer relying on it and show the consequence.
The [original checklist](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/code-review/references/code-review-checks.md#L145-L166)
is a starting point.

| Example | Finding | Check that would settle it |
| --- | --- | --- |
| A Boolean verification result leaves the meaning of success open. | The contract permits different levels of proof. | Would comparing file sizes satisfy the wording when the caller needs equal contents? |
| A caller publishes a ready marker after a write returns. The writer promises nothing about durability. | The caller relies on an undocumented guarantee. | Interrupt the write and inspect what the next reader can observe. Locate who owns publication order. |
| A result explicitly promises verified content, yet a failed comparison still produces success. | The implementation violates a defined guarantee. | Exercise the failure and confirm it can never reach the success path. |

### Judge design by ownership

Ruben questioned two shortcuts in SOLID reviews. Dependency injection can make a long
constructor practical. Ask whether its collaborators support one coherent responsibility
or reveal unrelated policies. Conversely, many tiny classes can obscure a single decision.
Look for classes that always change together, repeat the same policy or force a coordinator
to reconstruct it. Name the concept and demonstrate the cost before recommending a split
or a consolidation. Preserve useful boundaries and real substitution points.
See the [architecture checks](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/architecture-review/SKILL.md#L275-L289).

### Reconcile documentation in both directions

Ruben wanted documentation refresh to expose gaps in the code as well as stale prose.
For each significant claim, distinguish implemented, partial, missing, implemented but
undocumented, and unclear. Preserve the intended requirement and stable rule ID when the
implementation falls short. Record the observed gap and a check that would settle uncertainty.
See the [correlation procedure](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/documentation-refresh/SKILL.md#L77-L89).

## Questions for the next reviewer experiment

In the [submission fixture](../tests/ReviewerFixture.ps1), R1 is the defect where a caller
cannot tell a definite refusal from an uncertain write. This affects whether retry is safe.

The [agreed correction policy](AegisSync-Review-Transfer.md#corrections-after-a-full-review)
already names five dispositions. The [pilot](../src/Review.ps1) checks finding IDs, evidence,
suite selection and retained justifications in memory. It does not interpret five disposition
states or persist coverage by guarantee. These are candidate tests for the real experiment.

- Can a fresh reviewer reproduce R1 from the proposal and test results without receiving
  the implementer’s reasoning? For correction, provide prior findings, the difference between
  proposals, the current tree and fresh checks. Keep implementation with the original agent.
- Can a finding marked **partially resolved** or **unresolved** stay open even when its
  evidence field is populated? For **resolved**, verify the repair. For **invalidated**,
  show why the original claim was wrong. For **superseded**, show where the risk disappeared.
- Can the reviewer distinguish the changed refusal response, the unchanged but affected retry
  decision, and the untouched receipt lookup? Recheck the first two. Retain the third only
  with evidence that its precedence and inputs still hold. Include limitations and the
  originating proposal in the record. A lock introduced by a fix also warrants checking
  cancellation and deadlock.
- Can the report show the reason for each escalation, reviewer calls, time spent reviewing
  versus running tests, and remaining gaps? An unrelated style suggestion should not restart
  acceptance. A newly introduced serious regression must still block it.

## Later ideas from the thread

The proposed onboarding skill would inspect a checkout, suggest modules and a local profile,
and identify missing configuration. A future local project catalogue could show which
repositories are current, eligible for installation or upgrade, or blocked by local edits.
Each project would retain its own preview and rollback.

Additional module ideas included web APIs, distributed services, TypeScript, web applications,
performance, source analysis, large documents and deployment. Technology choices for CodeWeave
and JAQE were provisional. These remain ideas for future planning.
