# Services and background jobs

**Hard requirement.** Define who owns the job, each durable transition and its recovery. Distinguish a refusal before work starts from an uncertain remote outcome. Preserve the operation identity across retries.

**Strong default.** Exercise duplicate delivery, lost acknowledgement, expired claim, resource contention, interrupted shutdown, late completion and restart. Name the authority for leases and time. Bound waits and retry costs. Verify cancellation while queued and running, progress of healthy work during a local failure, and recovery after a shared outage. Trace the response through the actual retry decision and verify effect counts.

## Trace a complete job

Record the operation ID, request snapshot, caller, worker, attempt, claim, deadline and durable result. Map allowed transitions, who owns them and whether a late transition can override a terminal result. Distinguish queue acceptance, execution, verification, publication and acknowledgement. Check each observation against the state a restart will read.

- Claim the same work from two workers. Pause the owner, expire the claim, let a replacement finish, then resume the original. Check which worker may publish and count effects.
- Stop the host while queued, during execution and after commit. Distinguish shutdown from user cancellation, timeouts, retries and permanent refusal. Verify draining, resumability and callbacks from the old host.
- Exercise missed, duplicate and overlapping schedules. When calendar time matters, test time-zone changes and ambiguous times. Use a controlled clock for durations. Check retry limits, pacing and the terminal action for repeatedly failing work.
- Hold one destination slow while submitting healthy work. Observe queue depth, concurrent workers, resource use, progress, backpressure and fairness. Verify the recovery path after the dependency returns.
- Check the service identity, resource visibility and protocol version against the actual host. Trace correlation through the request, messages, logs and final report. Ensure status queries expose the correct job and handle unavailable or partial results honestly.

## Service, Worker, and Job Design Standards

Use this section when changes involve Windows services, hosted services, worker processes, scheduled jobs, background queues, durable jobs, progress aggregation, cancellation, retry, resume, startup recovery, shutdown, IPC, staging, verification, finalization, or service-owned state.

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

Name roles generically and consistently in the project profile.

Common roles:

- Control surface: UI, CLI, API, or scheduler that accepts user or automation intent.
- Coordinator: application/service component that validates, authorizes, sequences, and tracks work.
- Worker: component that performs a bounded piece of work.
- Job store: durable state used to recover, resume, audit, or report work.
- Artifact store: logs, reports, manifests, payload metadata, failed-work records, or diagnostic output.
- External participant: remote service, process, endpoint, file share, database, queue, or OS service.

A role should not gain authority accidentally. Be explicit about who may command, mutate, observe, recover, and finalize work.

### Job model

Use a durable job model when work is long-running, expensive, user-visible, destructive, safety-relevant, resumable, scheduled, or needs audit/support.

A job model should define job identity, owner component, input snapshot, approval/authorization state if applicable, phases/stages, item/action state when work is per-item, progress counters, cancellation state, retry state, terminal outcome, error details, artifact/report locations, and recovery behavior after restart.

Common terminal states include `Completed`, `CompletedWithWarnings` or `PartialSuccess`, `Failed`, `Cancelled`, and lifecycle-specific states such as `Abandoned` or `Expired`.

Do not report `Completed` when required verification, finalization, publication, or cleanup did not happen.

### State transitions

- Use typed states, not raw strings.
- Treat unknown safety-affecting state values as invalid and fail closed.
- Persist state before executing work when recovery needs to know that work was attempted.
- Persist final state and failure evidence before discarding working data.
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
- Use idempotency keys, leases, item state, optimistic concurrency, or deduplication where repeated execution is possible.
- Do not let retry hide persistent failures.
- Record retry exhaustion as a distinct outcome where it matters.

### Scheduling and automation

Scheduled jobs and automation should pass through the same safety gates as interactive jobs unless the project profile explicitly defines a different automation policy.

- Destructive work must remain explicit and scoped.
- Suspicious mass changes or unusual batch sizes should be blocked, escalated, or require policy approval when the consequence is high.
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

### Queues, claims, leases, staging, and finalization

When work is claimed from a queue, file drop, database table, or IPC mechanism:

- claiming must be atomic enough to prevent duplicate workers from processing the same work unsafely;
- leases should have expiration/recovery behavior;
- poison items should be moved, marked, or recorded after retry exhaustion;
- malformed or unauthorized work should fail closed;
- working items should not remain forever in limbo after process death;
- startup recovery should reconcile incomplete claims before accepting new work when needed.

When jobs stage payloads, files, reports, database updates, or publishable results:

- staging location should be explicit and appropriate to the final destination;
- readers must not mistake staged/incomplete data for final data;
- finalization must happen only after required verification succeeds;
- finalization should be atomic or compensating where practical;
- failed staged data should be preserved or cleaned according to project policy;
- cleanup must not remove evidence needed for diagnosis or recovery.

### Windows services and IPC

For Windows services and hosted workers:

- keep service host code focused on composition and host lifecycle;
- keep workflow policy in Application or an explicit worker/coordinator component;
- use dependency injection lifetimes that match worker state;
- avoid long-running mutable state in singletons unless it is explicitly synchronized and owned;
- observe and log background exceptions;
- support graceful shutdown;
- define service account, permissions, working directories, log locations, and data locations;
- avoid requiring administrative privileges unless the project truly needs them;
- document install/update/uninstall behavior when the service is deployed.

For named pipes, sockets, file drops, HTTP endpoints, or other command channels:

- authenticate and authorize command sources where the channel crosses a trust boundary;
- validate all requests at the boundary;
- do not expose arbitrary command execution;
- make allowed commands explicit and narrow;
- include correlation ids for request/result matching;
- report unauthorized, malformed, unsupported, and failed requests distinctly;
- avoid treating request receipt as work success.

### Testing and review checklist

Test or inspect normal completion, failure before work starts, per-item failure, partial success, cancellation, timeout, retry and retry exhaustion, restart during active work, duplicate claim prevention, malformed work item handling, unauthorized request handling, progress aggregation, finalization blocked when verification fails, and cleanup preserving necessary evidence.

Before accepting a service/worker/job change, ask:

- Who owns the job and durable state?
- Can the job recover after process or machine restart where required?
- Can work be duplicated unsafely?
- Can incomplete staged work be processed or published?
- Is finalization blocked when verification fails?
- Are cancellation and interruption states explicit?
- Are retries bounded and safe?
- Are malformed or unauthorized requests rejected safely?
- Are completed, failed, cancelled, and partial outcomes durable and inspectable?
- Are logs and progress truthful?

## Verified transfers across endpoints

Apply this contract to orchestrated, staged file transfers. For each deployment draw the actual topology. A UI, orchestrator and local endpoint can share a machine while a remote endpoint owns its own roots. Co-location grants no extra authority. For other jobs verify the equivalent guarantees where the same risk exists. These examples do not require a service deployment.

Preserve the required signatures and checksum checks for these transfers. Before extending them to a different workflow, apply the [cryptography decision](../standards.md#before-introducing-cryptography) to that workflow's participants, risks and recovery needs.

The UI controls and observes.

The Orchestrator service owns sync policy, approvals, safety gates, durable jobs, preparation
coordination, progress aggregation, recovery, and reports.

Endpoint services own local file stats, enumeration, hashing, verification, finalization, failed
payload handling, and endpoint result artifacts for their assigned roots.

The supported service roles are `orchestrator` and `endpoint`. Architecture work should use
Orchestrator and Endpoint terminology consistently.

Runtime topology and communication boundaries must remain explicit, intentional, and safe,
including which components may call, command, observe, or mutate which other components.

### Runtime Ownership

#### UI / Control Surface

The UI may:

- create and edit profiles;
- request scans and plans;
- review plans;
- approve or reject proposed work;
- observe progress;
- display reports and results.

The UI must not:

- perform backend execution;
- bypass Application workflow;
- directly finalize endpoint work;
- silently perform destructive operations.

#### Orchestrator Service

The orchestrator service owns approved job execution and coordination.

It may:

- execute approved plans;
- coordinate endpoint-local work;
- submit approved endpoint work;
- track progress;
- collect results;
- produce durable job outcome artifacts.

It must not:

- bypass plan-before-execution;
- bypass suspicious-batch gates;
- treat copy completion as verification;
- invent endpoint success without endpoint proof.

#### Endpoint Service

The endpoint service owns endpoint-local execution, verification, and finalization for approved staged work.

It may:

- receive approved work from trusted/paired orchestrators;
- process staged payloads;
- verify local content;
- finalize local endpoint changes;
- report endpoint-local success or failure.

It must not:

- execute arbitrary remote commands;
- accept work from untrusted orchestrators;
- touch paths outside allowlists or restricted roots when such policy is enabled;
- finalize incomplete or unverified staged payloads;
- report success without sufficient local proof.

### Workflow Invariants

These invariants must remain stable unless an explicit architecture decision changes them:

- Plans before actions.
- UI controls; services execute.
- Copy completion alone is not proof.
- Destination-local verification before finalization.
- No silent destructive operations.
- Two-way sync requires baseline state.
- Endpoint services accept work only from trusted/paired orchestrators.
- Endpoint services do not execute arbitrary commands.
- Optional restricted-path policy is available for deployments that need local root scoping.
- Suspicious mass-change plans are blocked or escalated before execution.
- Partial failure must be represented truthfully.
- Durable artifacts must reflect what actually happened, not what should have happened.

### Verification and Finalization Principles

the system safety depends on truthful verification.

The design must preserve these principles:

- Verification must prove the intended content, not merely the existence of a copied file.
- Hash/checksum contracts must clearly state what was proven.
- Hash algorithm choice must be explicit where the safety guarantee depends on it.
- Source-changed-during-read cases must not create false success.
- Staged payloads must not be finalized before required payload and metadata are durable.
- Endpoint-work requests and results must not make incomplete work appear complete.
- Finalization must happen only after required local verification succeeds.
- Failures must be durable enough to diagnose later.
- Retry, resume, and cancellation must leave truthful state.

Use this section for changes involving services, jobs, endpoint communication, staging,
endpoint-work artifacts, verification, finalization, failed payloads, endpoint trust, optional
restricted-path policy, suspicious-batch guards, or resumability.

### Service roles

- UI controls and observes jobs.
- Orchestrator service owns approved job policy, durable job state, sync policy, safety gates,
  preparation coordination, upfront signed endpoint bucket dispatch, progress aggregation,
  resume/recovery/reconciliation, logs, and status.
- Endpoint services own trusted-orchestrator authorization, optional restricted-path enforcement,
  local file stats, enumeration, hashing, staged payload verification, source proof,
  finalization, failed payload handling, and result artifacts.
- Endpoint services own local ordering and resource scheduling inside approved endpoint work
  batches. The orchestrator chooses the policy and approved actions and publishes the signed source
  and destination buckets up front; endpoints decide how to chew through approved local work,
  including source proof production, destination proof waiting, retry, and restart recovery.
- Orchestrator owns suspicious-batch detection because planning, approval, submission, and
  automation policy are orchestrator-side responsibilities.
- Public service roles are `orchestrator` and `endpoint`.

### Job model

Reserve and recover through complete inventories. Record interruption and genuine
resumption under the run writer lease. Publish current state with its completion
revision. A missing operation on an adapter must never look like an absent proof,
a successful write or an available lease. Require dispatch preconditions through
every executor, including replay. Keep test-only endpoint simulators out of host
composition. Require pairing for every service instance, including co-located endpoints.

- Approved plans create durable jobs.
- Jobs persist per-action state transitions.
- Jobs can be reconstructed after service or machine restart.
- `Completed`, `Failed`, and `Cancelled` are terminal job states. Automatic safety/action failures
  should produce `Failed`; user-chosen `Ignore` actions should not.
- Completed/finalized actions should not repeat unnecessarily.
- Interrupted individual file transfers may be redone from the beginning.
- Invalid safety-affecting artifact values must fail closed rather than defaulting to permissive
  behavior.

### Endpoint-work protocol

Remote endpoint communication is file-based over endpoint-work roots. The orchestrator addresses
each endpoint by id using a root map such as `source-id=<path>` and `destination-id=<path>`.

Endpoint-work roots follow this shape:

```text
incoming -> working -> completed/<operationId>/result.json
incoming -> working -> failed/<operationId>/failure.json
working/<operationId>.endpoint-progress.json
working/<operationId>.endpoint-activity.jsonl
working/<operationId>.<actionId>.endpoint-item-state.json
working/<operationId>.<actionId>.endpoint-source-proof.json
failed/<operationId>/payload.transfer-failed when payload evidence is preserved
```

Endpoint services must claim local work before processing and write durable completed/failed
results. Startup recovery applies the same trusted-orchestrator authorization, optional
restricted-path policy, and expected staging-root checks before any endpoint-local source,
payload, or final-destination I/O. Process-down recovery does not count as a row processing
failure attempt. Real row processing failures retry twice, for three total attempts, before the row
is failed. Completed rows remain completed.

Only repeatable, precommit payload errors consume the three attempts. A lock on a proof
or rename intent parks its own row without holding the volume lane. Preserve both the
record and any earlier payload deadline. After any uncertain rename, reconcile the verified
identity and checksum before reporting success. Never retry a rename as a payload read.
Endpoints enforce the signed wait limits locally. Settle expired locks from stored evidence
alone. Keep the 24-hour default interruption policy separate from minute-based waits.

File-based orchestrator submissions must not remain in `.processing.json` limbo after
pre-execution failure. Safe/readable failures should become normal failed job artifacts; unsafe or
unreadable claims should move to `failed-submissions/<timestamp-safe-id>/` with `failure.json`.

### Staging

- Large payloads should stage on the same volume as the final destination.
- Use application-reserved staged names and suffixes such as `.transfer-part`.
- Do not rely on plain `.part` semantics.
- Endpoint services process signed endpoint-work requests, not raw payload files.
- When restricted-path mode is enabled, the configured policy must allow staged payload paths as
  well as source and final-destination paths.
- Destination endpoint-work finalization must not begin until payload copy is complete and closed.
- Destination endpoint-work may wait for source proof/payload, but must not finalize from source
  proof alone.
- Endpoint-work request/result/progress publication should be durable and inspectable.

### Verification and finalization

- Endpoint verifies staged payloads locally.
- Finalization requires checksum match.
- Destination preconditions must be revalidated before finalization.
- Source-side proof for a copied file should be produced exactly once. If checksum preparation
  already produced an approved source checksum for that action, execution should reuse it; otherwise
  the source endpoint hashes while staging.
- Existing destination files are replaced/quarantined only according to approved plan policy.
- Failures write durable failure metadata.
- Deletes, overwrites, replacements, and quarantine moves must be explicit approved plan actions.

### Safety checklist

Before accepting a service/job change, check:

- Can the endpoint process an incomplete payload?
- Is endpoint work authorized by the trusted-orchestrator pairing mechanism before local endpoint
  operations?
- If optional restricted-path mode is enabled, are paths checked against that policy before local
  endpoint operations?
- Are suspicious mass-change plans blocked or escalated before execution, including scheduled jobs?
- Is finalization blocked when checksum verification fails?
- Are failed payloads moved or recorded in a structured failed area?
- Are endpoint process restarts recovered without counting as row processing failures?
- Are real row failures limited to three total attempts before durable failed evidence?
- Can a restart recover current job/action state?
- Are completed/failed result artifacts durable and inspectable?
- Is cleanup conservative and reportable?
- Are cancellation and interruption states explicit?
