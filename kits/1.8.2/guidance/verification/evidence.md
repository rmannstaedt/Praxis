# Verification and scratch

## Verification

**Hard requirement.** Record the exact revision and environment, checks performed, failures, skips, unavailable prerequisites and evidence locations. Preserve project restrictions on desktop use, live data and real services. A passing substitute cannot establish behaviour specific to a different engine or environment.

**Hard requirement.** Create a dedicated scratch subdirectory for each verification run under the current user's system temporary directory or the project's established temporary or artifacts area. Use a location that fits the checks and the project's conventions. If neither location meets a check's path requirements, use an existing scratch area that does. Apply this rule across languages and build tools.

Save only the reports needed to document or reproduce the checks in the project's existing verification folder. After saving those reports, remove the run's disposable files and directories when verification finishes, including after a failed or cancelled run.

**Strong default.** Use disposable, deterministic fixtures. Control clocks, randomness and scheduling. Demonstrate the failing case on the old behaviour, the correction and a neighbouring success path. Include the first reader that acts on the result. Prove the final observable state after restart or cancellation where relevant. Check builds, dependency locks and generated output when their inputs change. Record versions and comparable measurements for performance claims.

**Advice.** A compact state table often clarifies which operation owns recovery and which outcomes can safely be retried.

## Selecting evidence

**Strong default.** Choose the smallest check that can actually fail for the suspected reason. Combine evidence when one layer cannot show the whole outcome.

| Claim | Useful evidence | What to challenge |
| --- | --- | --- |
| A dependency or contract is enforced | Effective build inputs, compiler, static analysis, dependency graph and diagnostics | Excluded projects, generated code, configuration-specific rules and suppressed warnings |
| A rule is correct | Boundary examples based on requirements, invalid inputs, competing causes and an unaffected control | Expected values computed by the same logic as the implementation |
| Components agree | Contract tests for each implementation and an integration test across the actual boundary | A substitute hiding paging, transaction, lifetime or timing differences |
| A workflow is safe | End-to-end sequence with interruption, cancellation, recovery and a consequential reader | Checking only a status code, screen message or intermediate file |
| A person can complete a task | Permitted interaction, rendered output, accessible state and persisted result | A screenshot offered as proof of focus, editing, responsiveness or recovery |
| A change meets capacity needs | Comparable workload, hardware, duration, throughput, memory, queue depth and tail latency | A faster happy path bought with unbounded buffering or starving other work |

For a shared decision, vary competing inputs and assert precedence. Use at least one test that could reject a plausible incorrect implementation. Confirm setup, actual assertions, test discovery, filters, skip counts and cleanup. Isolate time, locale, files, users and shared processes. Keep independent evidence distinguishable from the implementation author's own checks. Preserve the project's explicit review obligations.
