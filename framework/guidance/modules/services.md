# Services and background work

**Hard requirement.** Define who owns the job, each durable transition and its recovery. Distinguish a refusal before work starts from an uncertain remote outcome. Preserve operation identity when retries could otherwise duplicate or misattribute effects. A repeatable assessment with no lasting effects can be discarded and started again once the problem is fixed. It needs no durable job record.

**Strong default.** For the mechanisms actually in use, exercise duplicate delivery, lost acknowledgement, expired claim, resource contention, interrupted shutdown, late completion and restart. Name the authority for leases and time. Bound waits and retry costs. Verify cancellation while queued and running, progress of healthy work during a local failure, and recovery after a shared outage. Trace the response through the actual retry decision and verify effect counts.

## Trace a complete job

For a durable job trace the applicable parts of its identity, inputs, caller, workers, attempts, claims, deadlines and lasting results. Map allowed transitions, who owns them and whether a late transition can override a terminal result. Distinguish queue acceptance, execution, verification, publication and acknowledgement. Check each observation against the state a restart will read.

Use the cases below where the design has the relevant features. They do not require adding a scheduler, lease or protocol.

- Claim the same work from two workers. Pause the owner, expire the claim, let a replacement finish, then resume the original. Check which worker may publish and count effects.
- Stop the host while queued, during execution and after commit. Distinguish shutdown from user cancellation, timeouts, retries and permanent refusal. Verify draining, resumability and callbacks from the old host.
- Exercise missed, duplicate and overlapping schedules. When calendar time matters, test time-zone changes and ambiguous times. Use a controlled clock for durations. Check retry limits, pacing and the terminal action for repeatedly failing work.
- Hold one destination slow while submitting healthy work. Observe queue depth, concurrent workers, resource use, progress, backpressure and fairness. Verify the recovery path after the dependency returns.
- Check the service identity, resource visibility and protocol version against the actual host. Trace correlation through the request, messages, logs and final report. Ensure status queries expose the correct job and handle unavailable or partial results honestly.

- Read [Work and recovery](../jobs/work.md) — job state, progress, dispatch, shutdown, cancellation or retry
- Read [Delivery and claims](../jobs/claims.md) — claim, lease, staged result, service identity or IPC
- Read [Worker verification](../jobs/verify.md) — worker changes or review
