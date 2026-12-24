# Review policy

This policy governs the three review skills and the runner. The executable route is `Get-ReviewRoute` in `tools/engineering/Decisions.ps1`. Use the contract validator with the same project declaration and effective obligations. Apply the [authority levels](start.md).

## Scope

**Strong default.** Use Focused for a bounded change, a named review or a correction. Inspect the proposal and affected behaviour across project boundaries. Trace the write or result through its contract, adapters and first consequential reader, then through changed decisions, recovery, persistence, projections and tests until the effect is bounded. An unchanged caller can be affected.

**Hard requirement.** Full covers the whole solution in the requested discipline. Use it for an explicit Full request, a general solution audit, a binding stage or exact-final requirement, or demonstrably unbounded impact. Before any automatic escalation record the actual rule and source or the guarantee and why the affected behaviour cannot be bounded. File count, retries, rejection, a new reviewer, running every test or closing a plan alone never justify Full. Honour a user's Focused limit and record any outstanding obligation.

Choose automated tests independently. Include mandatory and affected suites, tracing consumers through the project's suite map. Run the entire applicable inventory when required or selection is uncertain. Preserve desktop and live restrictions even then. A skipped mandatory suite leaves its obligation open.

## Evidence and correction

1. Bind purpose (Diagnostic, Implementation, Correction or Final), plan, run, framework, effective policy, parent and proposed tree, both scopes, reasons and current test evidence to one request. Recheck the proposal and policy before relying on the result. For independent review use a fresh read-only reviewer on a matching export, with applicable rules, actual changes, tests and prior evidence. The implementer owns edits. An outage, timeout, simulation, missing mandatory check or diagnostic cannot authorise acceptance.
2. Report findings by consequence with a stable ID, location, violated guarantee, trigger, affected reader, evidence and a check that settles it. Separate blocking defects from optional advice. Include coverage, limitations and any challenge to the assignment. Preserve all blockers across attempts. Never resubmit the same rejected proposal for acceptance.
3. On correction compare proposals. Recheck changed and affected guarantees. For each earlier guarantee specify the originating review, proposal, policy, evidence, coverage and limitations, then state what was rechecked or why its inputs, contract and readers remain unaffected. Reopen doubtful coverage. For example, recheck both a refusal response and its retry reader. Retain the receipt lookup only if its inputs and precedence still hold. A new lock also calls for cancellation and deadlock checks.
4. Record a disposition and evidence for every prior blocker. **Resolved** demonstrates a repair. **Invalidated** disproves the claim. **Superseded** transfers the risk to a named new blocker. **Partially resolved** and **unresolved** remain open. New blocking regressions prevent closure.
5. Issue a fresh decision for the actual proposal with the actual review scope. Focused can settle a bounded correction after a Full rejection when earlier coverage is justified and all obligations are met. Preserve an exact-final Full requirement until satisfied on that revision. Report review attempts, time, verification time and remaining gaps separately when measured. Never reuse an earlier receipt for a different proposal.

The versioned [exchange schema](review.schema.json) and validation tools check evidence consistency. Reviewer independence, completeness of the supplied history, the current tree and actual test execution must be established by the integrating project. A compatible exchange by itself is insufficient for acceptance.
