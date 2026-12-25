# Checks by consequence

Use the [standards](../../../framework/standards.md) and selected module guidance. Choose checks by affected behaviour. Record which guarantee each test demonstrates.

| Area | Ask | Useful counterexample |
| --- | --- | --- |
| Contract | Is success unambiguous? Does the reader demand more than the writer promises? Does the implementation meet its own promise? | A Boolean permits size-only verification, a caller assumes durability on return, or comparison fails yet reports success. These call for different fixes. |
| Identity | Which ID survives retry, import and projection? Which values must stay historical? | Rename the live record, read a past event, then redeliver the same input. |
| Authoritative state | Does every read resolve the state the write actually committed? | Interrupt between the write and a derived update, then reopen or rebuild. |
| Failure | Who decides whether retry is safe? What is known after a timeout? | Compare refusal before any write with loss of acknowledgement after a write. Observe the caller's next action and the final effect count. |
| Timing | Are ordering, deadlines and cancellation independent of machine speed? | Delay the first response until after the second. Cancel during a wait and check cleanup and progress of unrelated work. |
| API and data | Are old inputs interpreted consistently? Are missing fields distinguished from empty or zero? | Round-trip an older file, an unknown version and an interrupted upgrade. |
| Composition | Does each abstraction own a decision? Can a substitute preserve failure semantics? | Exchange an adapter and compare errors, lifetime and cleanup. |
| Dependencies | Which runtime and build dependencies changed? Can a clean checkout reproduce the output? | Compare resolved versions, generated code, required build tools and packaging on a clean build. |
| Execution boundaries | Are environment, working directory, output, timeout and exit status accounted for? | An external job reports partial work, fails or exits while its consumer waits. Confirm that the caller reports the true outcome. |
| Proof | Would the test fail on the original defect? Does it observe the actual reader? | Replace a permissive assertion with the exact result, next action and durable effect. |
