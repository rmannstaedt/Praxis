# Shared engineering standards

Use the [authority levels](start.md). Apply the sections relevant to the proposed behaviour.

## State and contracts

**Hard requirement.** Identify the owner of every consequential decision and the authoritative state it uses. A successful result must establish the guarantee its caller relies on. Distinguish accepted, partial, refused, failed, cancelled and uncertain outcomes wherever they lead to different actions. Show what is visible after interruption. Never claim completion from progress alone.

Trace identity through creation, conversion, storage, retry, read and publication. A reference identifies a record. A snapshot preserves values at a particular event. Test a rename, deletion, duplicate delivery and stale projection where applicable. A regenerated display label cannot safely identify a durable record. Show how a derived view is invalidated and rebuilt from its owner.

## Boundaries and failure

**Hard requirement.** Preserve data integrity and project access boundaries across components. Validate external input at the responsible boundary. Check who can schedule, observe and perform the operation. Keep private data out of diagnostics and fixtures. Establish which effects are committed, who can retry and what must be reconciled first. Do not retry an uncertain effect without proof of safe replay.

**Strong default.** Keep state transitions and their validation together. Make lifetimes, resource limits, cancellation, ordering and cleanup explicit. Prefer one owner for a policy and a small contract that allows meaningful substitution. Assess cohesion by reasons to change and dependency direction. Splitting a decision across helpers can be as costly as combining unrelated policies. A constructor count alone establishes neither problem.

## Verification

**Hard requirement.** Record the exact revision and environment, checks performed, failures, skips, unavailable prerequisites and evidence locations. Preserve project restrictions on desktop use, live data and real services. A passing substitute cannot establish behaviour specific to a different engine or environment.

**Strong default.** Use disposable, deterministic fixtures. Control clocks, randomness and scheduling. Demonstrate the failing case on the old behaviour, the correction and a neighbouring success path. Include the first reader that acts on the result. Prove the final observable state after restart or cancellation where relevant. Check builds, dependency locks and generated output when their inputs change. Record versions and comparable measurements for performance claims.

**Advice.** A compact state table often clarifies which operation owns recovery and which outcomes can safely be retried.
