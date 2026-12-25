# Review policy

This policy governs the three review skills and the runner. Use the decision rules below with the project declaration and its verification guide. The project owns all commands. Apply any project validation to the same evidence and effective obligations. Apply the [authority levels](start.md).

## Scope

**Interpret the request before selecting a scope.** An unqualified invocation of `architecture-review`, `code-review` or `ui-review` is a general audit of that discipline. Route it as `Diagnostic` with `generalRequest=true` and record the request as the reason for **Full**. Cover the entire solution in that discipline, including every relevant interface for a UI audit. An example, open file, screenshot, recent diff, prior review or emphasis such as “especially Settings” directs attention without reducing coverage.

**Strong default.** Use Focused for an explicitly bounded assignment such as a named workflow, a review of a particular change, an implementation check or a correction. Inspect the proposal and affected behaviour across project boundaries. Trace the write or result through its contract, adapters and first consequential reader, then through changed decisions, recovery, persistence, projections and tests until the effect is bounded. An unchanged caller can be affected.

**Hard requirement.** Full covers the whole solution in the requested discipline. Use it for an explicit Full request, a general solution audit, a binding stage or exact-final requirement, or demonstrably unbounded impact. Before any automatic escalation record the actual rule and source or the guarantee and why the affected behaviour cannot be bounded. File count, retries, rejection, a new reviewer, running every test or closing a plan alone never justify Full. Honour a user's Focused limit and record any outstanding obligation.

Choose automated tests independently. Include mandatory and affected suites, tracing consumers through the project's suite map. Run the entire applicable inventory when required or selection is uncertain. Preserve desktop and live restrictions even then. A skipped mandatory suite leaves its obligation open.

## Coverage and consequence

For a question about supplied excerpts or an unbuilt design, give a limited analysis of that material. Name missing context and runtime evidence. A formal review request still needs the required identities and evidence. Never turn an informal assessment into an acceptance record.

Keep the detailed coverage record with the working evidence. Give the user a concise account proportional to the request, including consequential findings and unresolved limits.

Start from the requested guarantee and the baseline. In a Focused review identify affected producers, consumers and variants, including unchanged ones, and give the reason the trace ends where it does. In a Full review account for every relevant component and workflow in the discipline. Use more than one pass when needed. Track coverage in the review notes, grouping rows only when they share evidence.

| Component and variant | Guarantee and trigger | Evidence inspected or run | Assessment and next check |
| --- | --- | --- | --- |
| Worker after reconnect | A retried command has one effect | Commit and receipt paths inspected. Test covers only a lost request. | Open. Lose the reply after commit, repeat the same ID and count effects. |

Distinguish observed failure, a defect established by a code path, a credible risk needing a check, sound behaviour and a missing prerequisite. Give reasons for material exclusions. Identify partial coverage explicitly. Separate source inspection, prior results, checks run on this proposal and environment-specific proof still needed. Do not invent findings or infer readiness from silence.

Use the project's binding severity scale where defined. Otherwise apply the discipline-specific descriptions in the review skill, using the general descriptions below for cases they do not address. Preserve specific consequences such as an inaccessible core workflow even if a local scale uses different labels. Explain reachability, likelihood, affected users or data, recoverability and the cost of a wrong decision. Severity describes impact. Determine blocking status from the violated guarantee, binding obligations and available proof. Keep preferences advisory.

| Severity | Typical consequence |
| --- | --- |
| Critical | Credible loss, corruption, unauthorised effect, irreversible misattribution or false success that permits a dangerous follow-up |
| High | A required workflow fails, a user cannot complete it, or recovery or a consequential decision is unreliable |
| Medium | A bounded defect with a workable recovery, or a specific design or verification gap likely to cause regressions |
| Low | Limited friction, local inconsistency or maintainability cost with a demonstrated effect |

For each finding cite its authority. Distinguish an integrity, safety or correctness invariant, a binding project decision, an engineering default and optional advice. Explain the cost of departing from a default, such as unclear ownership, brittle tests or a riskier change. Group findings by severity, with the most consequential first. Group repeated symptoms under a common cause and list all affected paths. Explain the smallest safe change, trade-offs and the test that could disprove the finding. Give scope, rationale, evidence and residual risk even for a clean result. Keep details in the existing finding text or associated evidence when using structured output. Preserve the exchange format.

## Evidence and correction

1. Bind purpose (Diagnostic, Implementation, Correction or Final), plan, run, framework, effective policy, parent and proposed tree, both scopes, reasons and current test evidence to one request. Recheck the proposal and policy before relying on the result. For independent review use a fresh read-only reviewer on a matching export, with applicable rules, actual changes, tests and prior evidence. The implementer owns edits. An outage, timeout, simulation, missing mandatory check or diagnostic cannot authorise acceptance.
2. Report findings by consequence with a stable ID, location, violated guarantee, trigger, affected reader, evidence and a check that settles it. Separate blocking defects from optional advice. Include coverage, limitations and any challenge to the assignment. Preserve all blockers across attempts. Never resubmit the same rejected proposal for acceptance.
3. On correction compare proposals. Recheck changed and affected guarantees. For each earlier guarantee specify the originating review, proposal, policy, evidence, coverage and limitations, then state what was rechecked or why its inputs, contract and readers remain unaffected. Reopen doubtful coverage. For example, recheck both a refusal response and its retry reader. Retain the receipt lookup only if its inputs and precedence still hold. A new lock also calls for cancellation and deadlock checks.
4. Record a disposition and evidence for every prior blocker. **Resolved** demonstrates a repair. **Invalidated** disproves the claim. **Superseded** transfers the risk to a named new blocker. **Partially resolved** and **unresolved** remain open. New blocking regressions prevent closure.
5. Issue a fresh decision for the actual proposal with the actual review scope. Focused can settle a bounded correction after a Full rejection when earlier coverage is justified and all obligations are met. Preserve an exact-final Full requirement until satisfied on that revision. Report review attempts, time, verification time and remaining gaps separately when measured. Never reuse an earlier receipt for a different proposal.

The versioned [exchange schema](review.schema.json) describes the evidence to check for consistency. Check required fields, identities, test outcomes, outstanding obligations and blocker dispositions before accepting a result. Reviewer independence, completeness of the supplied history, the current tree and actual test execution must be established by the integrating project. A compatible exchange by itself is insufficient for acceptance.
