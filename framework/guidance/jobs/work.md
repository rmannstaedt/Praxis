# Work and recovery

This section applies only when the project has services, workers, jobs, or background processing. Do not introduce that complexity unless the project needs it.

### Core principles

- Long-running work needs an owner.
- Durable work needs truthful state.
- Background exceptions must be observed.
- Cancellation, retry, timeout, shutdown, and failure are distinct outcomes.
- Recovery should be proportional to the risk and cost of the work.
- UI, CLI, and API surfaces may request and observe work; they should not secretly own service execution.
- Queue acceptance, process start, copy completion, or worker dispatch is not proof of end-to-end success unless the contract explicitly says so.

### Runtime roles

Use consistent names for the roles present in the project.

Common roles:

- Control surface: UI, CLI, API, or scheduler that accepts user or automation intent.
- Coordinator: application/service component that validates, authorizes, sequences, and tracks work.
- Worker: component that performs a bounded piece of work.
- Job store: durable state used to recover, resume, audit, or report work.
- Artifact store: logs, reports, manifests, payload metadata, failed-work records, or diagnostic output.
- External participant: remote service, process, endpoint, file share, database, queue, or OS service.

A role should not gain authority accidentally. Be explicit about who may command, mutate, observe, recover, and finalize work.

### Job model

Decide whether recovery, audit, scheduling or replay requires durable state. A visible, repeatable task with no lasting effects can simply restart. Persist only what the actual guarantee needs.

Where a job model is needed, consider the applicable parts of job identity, owner component, input snapshot, approval/authorization state if applicable, phases/stages, item/action state when work is per-item, progress counters, cancellation state, retry state, terminal outcome, error details, artifact/report locations, and recovery behavior after restart.

Common terminal states include `Completed`, `CompletedWithWarnings` or `PartialSuccess`, `Failed`, `Cancelled`, and lifecycle-specific states such as `Abandoned` or `Expired`.

Do not report `Completed` when required verification, finalization, publication, or cleanup did not happen.

### State transitions

- Use typed states, not raw strings.
- Keep unknown state explicit. Withhold only the guarantee or effect that requires known state.
- Persist state before executing work when recovery needs to know that work was attempted.
- When recovery or audit depends on working data, preserve the necessary outcome and failure evidence before discarding it.
- Completed actions should not repeat unnecessarily after restart.
- Retried actions should preserve attempt history or summarized retry evidence.
- Interrupted individual operations may be redone from the beginning when that is simpler and safe, but the contract must say so.

### Cancellation, timeout, shutdown, retry, and idempotency

- Cancellation is a requested stop, not a generic failure.
- Timeout is a time-bound failure or cancellation depending on the contract.
- Shutdown is host lifecycle and must be handled separately from user cancellation.
- Pass cancellation tokens through long-running call chains.
- Cancellation should leave durable state truthful and recoverable.
- Do not abandon in-flight operations without recording whether their outcome is unknown, cancelled, failed, or safe to retry.
- Define which failures are transient.
- Define retry limits, backoff, and final failure behavior.
- Do not retry non-idempotent work unless replay is safe.
- Where repetition would cause harm, use the simplest adequate protection. Prefer existing guarantees. Check whether an operation identifier, concurrency check or reconciliation is needed.
- Do not let retry hide persistent failures.
- Record retry exhaustion as a distinct outcome where it matters.

### Scheduling and automation

Scheduled jobs and automation should pass through the same safety gates as interactive jobs unless the project’s instructions explicitly define a different automation policy.

- Destructive work must remain explicit and scoped.
- Show the consequences of unusual changes. Use any locally authorised warning or approval policy within its actual scope.
- Missed schedules, overlapping runs, disabled schedules, and scheduler shutdown should be represented truthfully.
- Avoid overlapping jobs unless concurrency is intentionally supported.
- Automation should not silently bypass user review requirements that exist for safety.

### Progress and observability

Progress should be useful and truthful.

- Define progress units: items, bytes, records, phases, or steps.
- Distinguish discovered total, estimated total, and known total.
- Do not show precise percentages when the denominator is unstable.
- Preserve progress through restarts when durable progress matters.
- Aggregate progress in the component that owns coordination.
- Logs, UI state, and durable job state should not contradict each other.
- High-volume per-item progress should be bounded, summarized, or stored in a suitable artifact.
