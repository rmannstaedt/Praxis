# Security review

### Review checklist

Before accepting a security/boundary change, ask:

- What trust boundary is crossed?
- Is the caller/user/process authenticated and authorized where needed?
- Are external inputs parsed and validated at the boundary?
- Are paths normalized, scoped, and revalidated before dangerous use?
- Are secrets kept out of source, logs, reports, telemetry, and UI by default?
- Can an unknown value confer authority, falsely imply success or unnecessarily prevent independent work?
- Can the change execute arbitrary commands or access arbitrary paths?
- Are destructive operations scoped and explicit?
- Are logs useful without leaking sensitive data?
- Does the [cryptography decision](cryptography.md) cover this use, its failure behaviour and the cost of changing it later?
- Is cryptographic wording accurate about what is actually proven?

### Security and boundaries

- What trust boundary is crossed?
- Is the caller/user/process authenticated and authorized where needed?
- Are external inputs parsed and validated at the boundary?
- Are paths normalized, scoped, and revalidated before dangerous use?
- Are secrets kept out of source, logs, reports, telemetry, and UI by default?
- Can an unknown value confer authority, falsely imply success or unnecessarily prevent independent work?
- Can the change execute arbitrary commands or access arbitrary paths?
- Are destructive operations scoped and explicit?
- Is cryptographic language accurate about what is proven?

## Inputs, diagnostics and deployment

**Strong default.** For each external input identify its owner, allowed scope, units, encoding, bounds and meaning of missing or repeated values. Check validation before a consequential effect. Follow identity and selection through deferred execution, especially when a less privileged user requests work carried out by a different identity.

Trace errors through exception or result conversion, logs, status and recovery. Keep the operation and attempt distinguishable. Use safe identifiers, redact sensitive fields, bound log volume and verify support can reconstruct what happened without private payloads. Check whether diagnostics failing changes the promised outcome.

For dependencies, generators and build tools identify the actual resolved versions, sources, licence constraints, maintenance status, compatibility and update owner. Compare an isolated clean build with the intended installed layout. Verify configuration, ownership of created files and preservation of user data through the supported install, upgrade, repair and removal paths. Keep user acceptance and any separate deployment decision visible.
