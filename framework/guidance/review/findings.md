# Findings and severity

### Severity triage

These are review findings. They do not confer permission to restrict users. Apply the review policy and identify current authority, concrete consequences and legitimate actions before proposing a remedy.

Escalate a review finding when the change can

- produce false success;
- hide partial failure;
- corrupt, lose, or silently discard user data or durable state;
- apply consequential state to the wrong durable entity;
- bypass security, authorization, path, permission, or trust boundaries;
- leak secrets or unnecessary sensitive data;
- perform destructive operations without explicit intent and appropriate recovery/confirmation;
- move responsibilities across architecture boundaries in a way that makes future changes unsafe;
- make cancellation, retry, resume, shutdown, or recovery dishonest;
- materially regress user-visible behavior or accessibility;
- create unbounded memory, I/O, CPU, concurrency, or UI-thread work.

Treat as important but usually non-blocking: readability and naming issues that affect maintainability, avoidable duplication, weak tests for changed behavior, insufficient logging context, minor layering pressure, and plausible performance concerns.

Treat as advisory: cosmetic preferences, style nits covered by formatting, low-value analyzer suggestions, and visual polish unrelated to clarity/accessibility/safety/workflow.

### General code review

- Is the change scoped to the task?
- Are names accurate about behavior and guarantees?
- Do added or changed types and public methods follow the mandatory Comments and XML Documentation rules above?
- Do affected comments and data-flow descriptions still match the implementation?
- Were concrete SOLID issues found during the work reported to the maintainer with the type, principle, and practical impact?
- Are contracts explicit about success, failure, partial success, cancellation, and unsupported input?
- Are bounded states typed rather than internal strings?
- Are nullability annotations honest?
- Are external inputs validated at the boundary?
- Are exceptions handled without hiding failure?
- Are logs useful without leaking sensitive data?
- Are dependencies justified?
- Are tests focused on changed behavior?
- Were relevant build/test commands run or clearly reported as not run?

### Final response checklist

When summarizing work, include what changed, why it changed, verification performed, verification skipped and why, and known risks or follow-up work.

Never claim that a build, test, analyzer, migration, runtime scenario, or manual verification passed unless it was actually performed.
