# Review policy

This policy governs the three review skills and the runner. Use the decision rules below with the project’s instructions and any applicable declaration and verification guide. The project owns all commands. Apply any project validation to the same evidence and effective obligations. Apply the [authority levels](choice.md).

## Scope

**Interpret the request before selecting a scope.** An unqualified invocation of `architecture-review`, `code-review` or `ui-review` is a general audit of that discipline. Route it as `Diagnostic` with `generalRequest=true` and record the request as the reason for **Full**. Cover the entire solution in that discipline, including every relevant interface for a UI audit. An example, open file, screenshot, recent diff, prior review or emphasis such as “especially Settings” directs attention without reducing coverage.

**Strong default.** Use Focused for an explicitly bounded assignment such as a named workflow, a review of a particular change, an implementation check or a correction. Inspect the proposal and affected behaviour across project boundaries. Trace the write or result through its contract, adapters and first consequential reader, then through changed decisions, recovery, persistence, projections and tests until the effect is bounded. An unchanged caller can be affected.

**Hard requirement.** Full covers the whole solution in the requested discipline. Use it for an explicit Full request, a general solution audit, a binding stage or exact-final requirement, or demonstrably unbounded impact. Before any automatic escalation record the actual rule and source or the guarantee and why the affected behaviour cannot be bounded. File count, retries, rejection, a new reviewer, running every test or closing a plan alone never justify Full. Honour a user's Focused limit and record any outstanding obligation.

Choose automated tests independently. Include mandatory and affected suites, tracing consumers through the project's suite map. Run the entire applicable inventory when required or selection is uncertain. Preserve desktop and live restrictions even then. A skipped mandatory suite leaves its obligation open.

## Coverage and consequence

Use the coverage route for a review, including a retry.

## Evidence and correction

Retain every blocker until supported by a disposition. Recheck the proposal and its readers.

## Engineering acceptance

Prepare before editing and verify before accepting.

### Verifying a proposal

Choose the evidence route for changed work.

### Independent acceptance controls

Read the independent review route when required.

- Read [Review coverage and corrections](review/coverage.md) — review, retry, rejection or final verdict | [Findings and severity](review/findings.md)
- Read [Author preflight](review/preflight.md) — before implementing or changing tests or tooling
- Read [Verify the proposal](review/proposal.md) — testing a proposal, closing a stage or checking acceptance
- Read [Independent review](review/independence.md) — independent decision or automated review gate | [Review coverage and corrections](review/coverage.md)
