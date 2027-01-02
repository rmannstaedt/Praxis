# Delivery and claims

### Queues, claims, leases, staging, and finalization

When work is claimed from a queue, file drop, database table, or IPC mechanism:

- claiming must be atomic enough to prevent duplicate workers from processing the same work unsafely;
- leases should have expiration/recovery behavior;
- poison items should be moved, marked, or recorded after retry exhaustion;
- do not execute unauthorised work or act on malformed instructions whose meaning cannot be determined. Report the affected request and preserve valid work.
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

### Coordinated work

For work crossing a trust boundary, identify the caller, intended executor, allowed effects and who can assert completion. Test an authorised request, an unauthorised request and an unavailable participant independently. Scope delegated work to its actual destination and authority. Track stale instructions, cancellation, replay, competing workers and late reports. When a contract requires authentication or verified content, establish how evidence is bound to the exact operation, input and result before claiming the guarantee. Use the existing trust mechanism if it suffices. No particular topology, protocol, transport, signature or storage layout follows from background execution.

Exercise independent and shared outages, bounded resource use, cancellation during staging, restart after publication but before acknowledgement and a duplicate delivery. Reconcile the destination before retry. Distinguish the retryable cause, cost, deadline and recovery after exhaustion. Account for work skipped, incomplete or finished with warnings and show the next action.
