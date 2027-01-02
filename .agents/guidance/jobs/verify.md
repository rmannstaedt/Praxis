# Worker verification

### Testing and review checklist

For the actual contract, test or inspect normal completion, failure before work starts, per-item failure, partial success, cancellation, timeout, retry and retry exhaustion, restart during active work, duplicate claim prevention, malformed work item handling, unauthorized request handling, progress aggregation, effects that actually depend on required proof, and cleanup preserving necessary evidence.

Before accepting a service/worker/job change, ask:

- Who owns the job and durable state?
- Can the job recover after process or machine restart where required?
- Can work be duplicated unsafely?
- Can incomplete staged work be processed or published?
- Does failed required verification prevent a verified claim while preserving available actions?
- Are cancellation and interruption states explicit?
- Are retries bounded and safe?
- Are malformed or unauthorized requests rejected safely?
- Are outcomes inspectable for as long as needed, with durable evidence where required?
- Are logs and progress truthful?

### Restart or recover

Interrupt a repeatable assessment and fix the cause. Check that the user can start afresh. Interrupt publication after a possible effect and inspect the actual destination before retrying. Verify one intended effect and a truthful status. A failed advisory check on a completed copy leaves the copy available. A missing required proof prevents claiming the corresponding guarantee.
