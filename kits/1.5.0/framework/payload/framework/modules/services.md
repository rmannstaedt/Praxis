# Services and background jobs

**Hard requirement.** Define who owns the job, each durable transition and its recovery. Distinguish a refusal before work starts from an uncertain remote outcome. Preserve the operation identity across retries.

**Strong default.** Exercise duplicate delivery, lost acknowledgement, expired claim, resource contention, interrupted shutdown, late completion and restart. Name the authority for leases and time. Bound waits and retry costs. Verify cancellation while queued and running, progress of healthy work during a local failure, and recovery after a shared outage. Trace the response through the actual retry decision and verify effect counts.
