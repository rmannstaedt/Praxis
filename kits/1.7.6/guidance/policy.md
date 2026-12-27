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

## Engineering acceptance

### Author preflight

Before a fix, stage, refactor, tooling or test change, run the configured preflight. Record behaviour, owner, authoritative mutation, consequential reader and boundaries to preserve. Find existing policy and tests. Name the invariant, a failure example and a regression check. Characterise behaviour before restructuring. Resolve all five SOLID questions using the design decisions. Only unresolved material product or design choices need the owner. The implementing agent owns verification and fixes.

For new or expanded uses of cryptography or checksums, trace the [decision](standards.md#before-introducing-cryptography) to the exact operation it covers. Reviewers should flag an unapproved addition as well as a lost guarantee. When recommending a new control, cite the unmet requirement and the failure it prevents. A preference for a particular mechanism alone cannot make its absence a defect.

| Principle | Required evidence |
| --- | --- |
| Single responsibility | Name the owner, reason to change and lifetime of state. Reject a second authority for a decision. |
| Open/closed | Trace a plausible next change. Identify repeated policy, unrelated edits and whether a shared rule belongs in an existing collaborator. |
| Substitution | Compare real adapters, fakes, restart and failure paths. Reject silently dropped guarantees, unsupported required operations and false success. |
| Interface segregation | Check each consumer needs its dependencies and that optional telemetry cannot substitute for required durable capabilities. |
| Dependency inversion | Verify references and semantic ownership. Keep workflow policy in Application, technical mechanisms in adapters and UI state in Presentation. |

Trace the mutation through its next consequential reader. Check cancellation, concurrent sessions, lock expiry,
verification, replay, diagnostics and data integrity where applicable. Require regression evidence for the changed
behavior. Reject new or worsened concrete defects and unexplained weakening of the gate. Existing unrelated debt
is outside the change. Record optional improvements separately. A finding gives location, consequence and correction.

### Verifying a proposal

- At each meaningful change or stage, verify the actual proposal. Inspect scope first. For working changes use the parent plus tracked changes and intended nonignored new files. Exclude private and unrelated files. For an authorised staged check use the exact index, including partial staging. Verify that proposal once before commit. Keep any opt-in limited to that invocation. Do not equate a commit, hook, build or CI run with independent acceptance.
- For an automated acceptance gate use a fresh isolated export. Build Release, verify compilation and analyzer receipts, architecture tests and gate self-checks. Discover tests without filters. Keep suite selection, required cases, discovery, results and version checks together. Compare selected and executed cases by assembly, display name **and multiplicity**. Investigate missing, extra, duplicate or skipped cases. Allow only an explicitly documented opt-in skip such as live WPF automation. Never claim that skipped behaviour was verified.
- Select suites from the substantive changes and their affected consumers. Always exercise the changed behaviour and honour project-required checks. A leaf host, infrastructure, desktop or CLI change requires its consumers and architecture checks. A test-project edit requires checks for the affected tests and architecture. Run the complete non-interactive suite, including applicable performance cases, for cross-cutting changes or when the affected suites cannot be determined. For integration or CI use the full base-to-head range and all suites unless a documented exemption covers that range. Preserve separate desktop, installed-service, multi-machine, user and release checks.
- Assess a version bump separately, even in a mixed change. Use a diff to identify edits limited to values of `Version`, `AssemblyVersion`, `FileVersion` or `InformationalVersion` and matching version references in documentation. Build the affected outputs and verify their compiled version, package metadata and accompanying version references. Check affected version-dependent behaviour, such as a compatibility threshold. Metadata edits alone are exempt from widening the test scope. Changes to framework selection, dependencies or build behaviour are substantive.
- Reuse recorded results for earlier work when a comparison shows the relevant source, tests and build inputs still match the verified proposal. Record the comparison, the reused results and the checks run on the current proposal. Cover changed inputs with fresh checks, including the metadata and any version-dependent behaviour described above. For setup definitions, installer tools, guides or service templates verify syntax, role and template identities, empty initial pairing keys and exact repository sources. Running setup requires separate authority.
- Only a documented test-addition exemption can omit review of new ordinary Fact or Theory methods on conventional test classes. Record added tests and prove removal of those methods leaves identical pre-existing syntax. Still run deterministic verification. Review changed tests for lost coverage and independently review infrastructure, architecture tests and coverage controls. Never override stricter project requirements.
- For pure prose, plan, context, screenshots, PDFs or simple solution entries for them, inspect consistency, local links, headings, inbound references including unchanged pages and solution paths. Verify required PDF names, headers, installer entries and shortcuts against the guide inventory. Changes to agent instructions, standards, skills, hooks, templates, CI or build rules require code verification even in Markdown.

### Independent acceptance controls

An assigned independent reviewer completes the assigned inspection directly. Do not start a recursive review or acceptance gate, delegate the verdict, or edit the proposal. Compare against the actual baseline and report pre-existing conditions separately from new or worsened findings. Use the required structured result when the project defines one. The implementer owns remedies and further verification.

A configured automated reviewer must start non-interactively in an empty working directory isolated from proposed instructions. Give it a second clean export with the full proposal, diff, parent and tree identities from trusted records, standards, schema, measurements and prior findings. Require read-only isolation including native isolation where prescribed on Windows. Do not let it edit, execute proposed code, run another gate, use network tools or delegate review to the owner. Trace unchanged callers, implementations and readers. A reviewer can reject a scope that misses affected behaviour.

For a local automated gate, hold exclusive ownership from history lookup through disposition, final verification and receipt. Reject competing runs for the same checkout and proposal. Bound reviewer input, output and exit together (ten minutes by default). On timeout stop only the owned process tree, retain logs and diagnostics, preserve work and retry when prerequisites return. Fail closed on access failure, outage, invalid response, stale identity, missing suites, unresolved blockers or failed checks. Never resubmit an unchanged rejection for another verdict.

For configured automated gates require a successful exit and a fresh matching acceptance receipt in the new run directory. For a direct independent review record the actual reviewer, proposal, scope, decision and evidence without claiming an automated receipt. Match parent, tree, materialised paths and bytes across verification, review and final export. Check rejections against their original identity. Send corrections, prior blockers, additions, removals and current evidence to the next reviewer. Re-establish coverage for a new parent, unrelated edits or insufficient prior evidence. Even byte-identical changes with a new identity need fresh confirmation and verification. Re-run after authorised corrections. Do not commit, close the stage or advance dependent work on failure. Check the complete ledger at closure and honour an explicit final Full requirement under Scope.

### Architecture and design evidence

Check both declared project edges and actual resolved dependencies on assemblies, platform APIs, policy, execution, comparison, UI and endpoint components. Require fresh inputs for every configured production analyzer, verify wiring and exercise positive and negative compiler examples. Limit exceptions to specific owners and operations, including nested types. Handling an HTTP exception, checking a staged revision, picking a file, writing runtime logs or arranging layout gives no authority over workflow policy. Report dynamic and generated edges outside analyzer coverage.

Investigate types over 400 declaration lines across parts, constructors over eight parameters, interfaces over twelve declared members, methods over twenty counted branches and identical bodies of at least 100 tokens under different owners. These are review signals. Preserve stricter local measurements, including smaller clone windows. Branch counts and cyclomatic complexity are distinct. At a configured complexity threshold such as 25 the agent weighs the existing logic against the extra coordination, state and failure paths a split would create. Inspect smaller changes too. Distinguish copied implementation, duplicated business knowledge expressed differently and intentional checks at distinct boundaries. Record the disposition and tests. Never rewrite a baseline automatically. Require old and new measurements, rationale and independent review for a deliberate revision, plus a design decision for a policy change.
