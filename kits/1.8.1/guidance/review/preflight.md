# Author preflight

### Author preflight

Before a fix, stage, refactor, tooling or test change, run the configured preflight. Record behaviour, owner, authoritative mutation, consequential reader and boundaries to preserve. Find existing policy and tests. Name the invariant, a failure example and a regression check. Characterise behaviour before restructuring. Resolve all five SOLID questions using the design decisions. Only unresolved material product or design choices need the owner. The implementing agent owns verification and fixes.

For new or expanded uses of cryptography or checksums, trace the [decision](../security/cryptography.md) to the exact operation it covers. Reviewers should flag an unapproved addition as well as a lost guarantee. When recommending a new control, cite the unmet requirement and the failure it prevents. A preference for a particular mechanism alone cannot make its absence a defect.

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
