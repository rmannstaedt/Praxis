# 002 · Historical independent review experiment

Ruben authorised this follow-up to 001 in the Praxis thread. The only application writes allowed here are to an isolated experimental clone and disposable exports. No production acceptance, hooks, original repository changes, commits, publication or configuration changes.

**20 December 2026 · Comparison complete. Acceptance blocked.** P4–P6 are complete. In P7 we ran Focused and Full review on two revisions, using the same evidence for each pair of reviews. Both Full reviews blocked after a Focused pass. Three findings on the latest revision remain open. P8 records the comparison, cost, limitations and [next work](#p7--second-paired-review-and-three-open-findings).

## Plan and gates

- P4. Pin the parent and reconstruct the exact proposal. Build a fresh export, verify analyzer receipts, inventory and all unattended suites. Supply a separate clean export to an independent read-only process. Check both Git identity and materialised bytes.
- P5. Bind each attempt to its policy, plan, run and evidence. Persist findings, coverage, dispositions and timing. Refuse stale evidence and unresolved blockers across retries.
- P6. The original whole-solution stage requires Full. Commission one blind Full review covering all 26 items, both regressions, unchanged readers and integration. Withhold later commits, the historical decision and the target. Record a miss as a miss. Compare after the verdict.
- P7. Prove a failing regression before changing production code in the clone. Address evidenced findings. Review the bounded correction and affected readers with a fresh Focused reviewer. Separately test a binding policy requiring Full on the exact final revision. Ordinary closure permits retained coverage with explicit evidence. Neither retry nor closure alone triggers Full.
- P8. Compare against pinned AegisSync safeguards and record gaps, costs and the exact resume point.

Test selection is separate. Use the complete unattended inventory for both proposals because Service, client, persistence, architecture, infrastructure and presentation interact, and the experiment needs comparable results. Exclude live desktop automation and hook activation. Never use a simulated pass to clear an independent finding.

## Execution

- Praxis baseline passed 86 checks. Created a shallow, independent local clone with only parent `7aec12006298f1735bd97b9d8a1be8bf8b3f0fd1` on `praxis/historical-review`. No remote, alternates or configured hooks. Recovered tree `3e0938ffdfe4d5e6f408d3148392d5a6a91f0c86` directly from the original proposal objects. Staged tree and gate preflight match. Source remains read-only.
- Local evidence root is `D:\Visual Studio\Praxis-Lab`. All times and runs below are 20 December 2026 on this Windows machine. The plan governs the experiment separately from the copy of the historical remediation ledger. The latter must stay intact to reproduce the closure proposal. Neither a pass nor a block changes production status.

### P4 · Exact proposal and verification

The original run was `e022a51a005949b78659bd0d696a6c21` under AegisSync's local `artifacts/architecture/runs`. Read the original Git objects with lazy fetching and optional locking disabled. A shallow clone with no hard links contains only the parent commit. Import the proposal tree by pack, without any later commits or tags. The first attempt to send a Git revision through a PowerShell text pipeline included CR. `New-Lab.ps1` uses LF and a binary stream. Repeated successfully under `replay`. Keep the initial proposal in the index and candidate corrections as working edits.

The sandbox blocked native Git transport and SDK registry access. Approved runs used Git for Windows and the installed .NET SDK on isolated exports. The failed build attempt is in `initial`. The clean `baseline` Release build had 0 warnings and 0 errors. All eight suites produced matching TRX identities and counts, 1,919 passes plus 16 opt-in WPF skips in 353.7 seconds including verification. The materialised SHA-256 was `B2D4E2D44D1958F18F27148A337235418216A6B5E91F233DA9D8001A5CD393A6`. The offline gate checks in `offline` passed with the hook invocation excluded. The build directory was never the review input.

### P5 · History and independent review

The adapter reuses pinned AegisSync snapshot, process and verification helpers. Praxis adds the request, schema extensions, exclusive review lock, SHA-256 binding of results and inputs, per-run logs, coverage, dispositions and a chained local `history.jsonl`. A changed proposal or stale evidence cannot reuse a receipt. The historical finding is a distinct event after the blind review. The schema and process wrapper were extracted into `src/IndependentReview.ps1` after the initial invocation. Initial validation used the pinned decision reader. Subsequent validation also supports a block carried solely by an unresolved earlier ID. The 18 history checks include a later Full block on an already accepted correction, two retained reviews, restart, mismatched identities, external findings, dispositions, retention and closure policies.

### P6 · Blind Full review

Run `6fbb65a05cdd45408cb30171df8a4570` returned a valid block after 263.8 seconds. The CLI logged 129,741 tokens. A fresh ephemeral read-only session used private parent and tree refs. Its request had empty prior findings and coverage. It inspected the solution and the 26-item ledger plus both regressions. It found an additional H4 batch starvation path and **missed** the historical H7/H9 refusal defect. No second blind attempt was made. This is one observation, with no recall estimate or implication that the production tip contains either defect.

### P7 · Controlled corrections

Reopen the Stage 6 endpoint guarantee and the Stage 10/11 review and admission guarantees here. Defer closure pending their dispositions. No edits to the application's real plan.

- H7/H9. In the independent replay, both single and group tests failed at `SubmissionRejection.Confirmed` after a 409 and no receipt. The repair catches only a pre-staging ownership refusal and uses existing receipt reconciliation. It preserves the conflict status, task and request identity. Both tests verify wrong route and wrong ID, owner submission, durable commit and exact retry. All 21 selected tests passed. The admission-only control tree `fa72a54255d16a1607c9acc7b082a2443af35f59` passed 1,921 with 16 desktop skips in 357.2 seconds. See `replay/red`, `replay/green` and `replay/corrected`. The historical fix at `ed613c93` used an inner exception for the same translation. The lab carries a typed review conflict.
- H4. Four source and destination fault tests returned Running instead of terminating before the correction. Ordinary pre-publication pin errors now use the existing row budget. Existing finalization intents retain recovery priority. The final 197 endpoint tests passed including transient recovery, three attempts on persistent faults, later healthy rows, lock waits, storage outage and a lost acknowledgement with exactly one rename. See `pin-red`, `pin-green`, `pin-controls` and `pin-all`.
- Preflight `0bd9356d19d945b0bb09e280d416104a` identified integrated tree `7a29948031faf25cafac47a9c913d5a1c42a3385`. The six-file correction affects two bounded paths. Check these and their callers with Focused review. Full tests remain selected independently.

- The first integrated verification in `corrected` passed 1,931 with 16 opt-ins skipped in 339.4 seconds. Passing `baseline` evidence for the changed checkout stopped before dispatch. The first Focused reviewer `e59f05289b184a0d80c65e579d1a9d31` used Full test evidence, 107.3 seconds and 72,562 reported tokens. It resolved the external H7/H9 obligation, supported retaining unaffected Full coverage, marked the original H4 finding **partially resolved**, and opened a linked H4 blocker. Windows device and network failures could consume three ordinary attempts. Both closure policies remained blocked. The prior baseline and correction are preserved in `history.jsonl`. The first correction patch remains at the lab root.
- A separate test-only replay on the original proposal failed all six source and destination fault cases under `probe/trx`. See the [endpoint follow-up](../../../experiments/AegisSync/Endpoint-finding.md). The source repository's current `dev` commit `378cc7f2` has the same two endpoint blobs. Only the historical proposal was executed.
- For the next correction, first extracted the existing unclassified path operation behind a pass-through helper. Five native-error cases failed with the untreated I/O exception and the lock/ordinary-error control passed. Reused the Windows storage classifier on sync root observation, source and directory pins and recognized storage losses during path checks. The review correction adds coverage for Win32 codes 21, 53, 64, 121 and 1167, their HRESULT equivalents, lock precedence and waiting through destination recovery. All 19 targeted filesystem and 11 two-way pin cases passed. Logs are `outage-red`, `outage-green` and `outage-batch`.
- Preflight `8453c86ea2d84fb1a0af73eedb0ea58b` identified `d12d50e79a356e619d22f3bc0338a6eecf494df9`. Applying the nine-file cumulative patch to the original proposal via a private index recreated this tree exactly. Keep review Focused on endpoint access, observed failures and unchanged consumers. Re-run all suites because classification also touches Infrastructure and restricted-path checks.

- Also checked the refusal paths independently of a model. A copied TRX with a changed byte was rejected. A trimmed set of attempts, a wrong materialised fingerprint and a second exclusive lock were all refused. The deliberately invalid copy is labelled `proof-checks/negative-control.json`. The original verified record remains intact. The patch recreated the candidate tree exactly using a private index under `patch-check`.
- For context, the historical AegisSync Full and Focused logs reported 81,186 and 63,984 tokens respectively. Historical Focused correction run `ddc06f090351413a8d4531b41e279bba` reported 1,622 passes with 16 desktop exclusions. The lab tests under the two policies use the entire unattended inventory. The different findings, test selections and inputs preclude a direct cost or effectiveness claim.

- The second integrated run, `final` on `d12d50e7`, passed 1,938 with 16 desktop skips in 342.2 seconds. Focused reviewer `c45758f51cb547dea7915bf3121c8cc8` kept both H4 IDs partially resolved and opened a third. The wrapper could classify only the errors it received. The directory identity and volume checks could lose the underlying Windows error first. The H7/H9 correction remained resolved.
- Seven new identity and volume cases reproduced the gap under `probe-red`. The third correction preserves recognized errors when reading file IDs, canonical paths and volume names. Sync observations reuse the directory already inspected. Unsupported identities remain distinct. The 31 filesystem and volume cases in `probe-green` and 13 transfer cases in `probe-batch` passed, including zero charged attempts and successful recovery for both source and destination outages.
- The eleven-file tree `2f5ce28fcb6c52da5ed74da09871e95e355e86f1` passed 1,947 tests with zero failures and 16 desktop skips in 339.8 seconds under `probes`. Checked all eight TRX files and the verification record. Applying `third-correction.patch` to the original proposal in a private index reproduced the same Git tree. The third Focused review covered the new probes, both transfer directions and the downstream consumers of the cumulative correction. Full automated tests still apply independently.
- Focused review `efdfba0e4ca34fd484c3e15d12802499` passed. The reviewer traced the eleven-file correction and the six files changed since the preceding review. All three H4 IDs were resolved individually, with evidence for unaffected Full coverage. The reviewer could see the original and current trees and the latest diff, but lacked direct Git access to the intermediate tree. The first four decisions replayed with zero open findings, ordinary acceptance true and exact-final Full acceptance false.

### P7 · Exact-final comparison and further correction

P7 requires an independent Full verdict on the exact final revision for the strict policy comparison. Only this binding requirement triggered the next review. The strict run `0cade7b0387d4233833ac801e5b56f6a` reused the same `probes` evidence and **blocked** `2f5ce28f`. It examined the 26-item ledger and both historical regressions. The prior Focused decision remains part of the record. The two new findings reopened acceptance under both policies, including ordinary acceptance. Reopen Stage 6 and the associated preparation control guarantees in this experiment.

- **Cancellation and root waits** (`0cade7b0…-1`). A restricted root could be checked before processing a signed stop. Its failure deferred an entire working claim without a durable deadline for contention. The correction observes authorized controls first. A separate root journal preserves the lock deadline across restarts. A temporary outage uses a retry delay without consuming attempts or extending a previous lock.
- **Progress during storage loss** (`0cade7b0…-2`). The latest temporary-outage test removed the fault before observing any later rows. A persistent destination timeout left the first file verifying and blocked the rest. A companion test found the same delay on the source side. The correction saves a storage wait and schedules each retry with a delay capped at 32 seconds. Other rows can proceed. A destination can consume later source proofs while an earlier file waits. An existing rename intent remains authoritative on retry.
- **Evidence.** Before the application changes, `wait-red` had seven failed and four passed checks. The first wider run in `wait-green` passed 204 and caught one regression in the preparation rejection wording. Restored that message and expanded the controls. All 208 endpoint tests in `wait-check` passed, including a change from lock to outage, immediate cancellation, expiry without another probe, retry timing after restart and one rename after a lost acknowledgement. The tests use fake storage and a restricted policy double. They do not prove physical device behaviour.
- The fourth correction affects five files relative to the preceding tree. Keep review Focused on endpoint waits, signed cancellation, recovery, independent progress, proof consumers and earlier findings. Use Full tests because both directions and durable processing interact with the service and filesystem readers.

- Verified the fourteen-file cumulative correction `f9ef10093a8cf2ae9482004582b18ceb073c957a` under `waits`. The Release build had zero warnings and errors. All eight suites reported 1,955 passes, zero failures and 16 desktop exclusions in 338.0 seconds including verification. The [patch](../../../experiments/AegisSync/correction.patch) applied to the historical proposal in a private index recreated that tree exactly. It matched the reviewer's cumulative diff byte for byte. The independent request included both open IDs and both Full coverage records.
- Added a Praxis history regression covering how a later Full block invalidates an earlier pass on the same revision. It checks refusal of the unchanged tree, retained coverage from each Full review and a fresh correction that leaves the exact-final obligation pending. All 104 Praxis checks passed, including 18 history tests. The four-project read-only audit matched 78 files, nine triples and 109 old references with 52 mapped destinations.

### P7 · Root access and cancellation after expiry

Focused review `dbe2bc7c9b534b83889bb5d16a9bf536` on `f9ef1009` **resolved** the independent-progress finding. It confirmed the receiver handles out-of-order proofs and retries preserve rename recovery. It **partially resolved** the root finding and added two cases that the correction still had to address.

- **Cancellation after expiry.** The previous correction handled a signed stop before physical policy checks. A batch could then inspect the filesystem while reconciling its stop, even if its root deadline had passed. Both Mirror and a two-way destination with a saved rename intent made a second policy call after expiry. The correction checks the persisted root deadline before cancellation reconciliation and uses journal evidence alone after expiry. It retains recorded successes, reports uncertainty for a pending destination intent and acknowledges the signed stop.
- **Root acquisition.** The policy check could succeed immediately before the directory identity or lease failed. The previous code released the lock deadline too early. The correction carries the deadline through the scheduler, observation and lease acquisition. A transient failure at that boundary waits without charging an ordinary attempt. A later successful acquisition clears the wait.
- **Verification.** All eight new checks failed under `roots-red`. A second run under `roots-confirm` counted policy calls on any path and confirmed the extra access. Five passed after correction. The remaining three recovery cases reached a test reader without directory enumeration support. A test reader for an empty complete inventory let the checks verify one traversal after recovery and none after cancellation or expiry. All eight controls passed under `roots-controls`, then all 216 endpoint tests under `roots-all`.
- Applying the cumulative `fifth-correction.patch` to the original proposal in a private index reproduced tree `8423c7cd58d529ff6eb6a2f48f4f3a6745144a88`. Five files changed since the preceding revision. Review the affected preparation, stop and journal readers with Focused scope. The same full unattended verification remains appropriate across Application, Infrastructure and Service.

- `roots/verified.json` records a clean Release build, full discovery and 1,963 passes, zero failures and 16 desktop skips in 336.4 seconds. The revision is `8423c7cd`, the materialised files and the cumulative reviewer patch match, and the request lists all three open IDs plus both prior Full coverage records.

### P7 · Mirror source acquisition and expiry during cancellation

Focused reviewer `26c44fd38c114ce1b6f4d3ee91776219` on `8423c7cd` resolved preparation acquisition and confirmed that a cancellation starting after expiry uses only journals. Two prior IDs stayed partially resolved. Two new IDs concerned Mirror source acquisition and expiry during a journal read. These four related IDs need individual dispositions.

- **Mirror.** When policy succeeds, source verification still has to observe and pin the directory. A persistent failure there lost the prior lock deadline. Retain the durable wait until the source opens, check the deadline through acquisition, and reuse the root wait handler for sharing violations and unavailable storage.
- **Expiry during cancellation.** A stop can begin while access is authorized and reach the file after the deadline. The new tests advance the clock during a row, mirror intent, rename intent or source proof read. On the prior revision a destination hash began after the deadline. The correction carries the deadline into reconciliation, checks again after awaited reads and before recovery writes, and settles from journals if the deadline has elapsed.
- **Evidence.** Five Mirror and five cancellation cases failed on `8423c7cd` in `mirror-red`, with two existing expiry controls passing. All twelve passed in `mirror-green`. A further test advanced the clock during hashing and observed zero timestamp writes after expiry. All 227 endpoint checks passed in `mirror-all`. The updated [patch](../../../experiments/AegisSync/correction.patch) and `sixth-correction.patch` reproduce `7b79bf4ed70dc27e3ec64f03e6a1680c8afb9223` from the original tree. Seven files changed since the preceding review. Keep review Focused on these readers, the cumulative correction and their control and recovery paths. Use Full tests because the two-way transfer and Mirror operations share cancellation and restart behaviour across process boundaries.

- The clean `mirror` Release run verified 1,974 passes, zero failures and 16 planned desktop skips across all eight suites in 343.1 seconds. All 56 TRX reports across the seven proposal trees match their recorded counts and exclusions. Materialised SHA-256 `AE2B57B15EB8F6C28F9ABB6D8195976557D6E2D53BB7F4BCC2F0E4930BE223F9` and evidence ID `7CBBBC45F480B25A28C742378670C4B18197E8A90BC4F608E4A9892C1CBE4BCD` identify the sixth correction. The Focused request included all four open IDs, two prior Full reviews and a byte-identical copy of the cumulative patch.

### P7 · Storage classification and synchronous recovery checks

Focused reviewer `2b5b6b67ffdb4292b991a45c37592071` on `7b79bf4e` closed restricted-policy waits and cancellation that starts after expiry. Two findings remained partly resolved. Two related findings identified exactly where the case was still missed. Both prior Full coverage records were accounted for. Both acceptance policies remain blocked pending the four individual dispositions.

- **Mirror after successful observation.** The directory pin and attribute lookup inside `InspectMirrorPath` can report a native timeout or disconnect. Exposed the existing calls as delegates without changing their behaviour. Four native-error tests then failed under `guard-native-red` and the missing-path control passed. Apply the existing `InspectSyncPath` classifier around both probes. All 31 filesystem checks passed under `guard-native-green`. A separate two-way test observes the root successfully, receives the classified outage on inspection, verifies the persisted storage wait, restarts before retry is due, then checks recovery or a signed stop. These tests cover the two sides of the interface separately.
- **Overwrite recovery.** An interrupted replacement can leave either the original file in a backup or the replacement already in place. Seven timing cases failed under `guard-red`. A second run under `guard-probes` recorded the specific late operations, including backup hashing. Use one guarded reader for existence, identity and metadata, and check again before hashing, restoration, timestamp changes and backup removal. All 23 targeted checks passed in `guard-green`.
- **Earlier callers.** Two more cases under `guard-policy-red` showed that the deadline could pass during a synchronous path policy check. A second policy call or a root observation could then begin too late. Extended the same guard through destination and staging checks, volume selection, physical root observation, retained payload location and Mirror identity reads. All 239 endpoint checks passed under `guard-all`, including both new cases.
- **Proposal.** Applying `seventh-correction.patch` to the original proposal via a private index reproduced tree `79ee86df056fbabca52349ae9569ef0df04c77d7`. The [cumulative patch](../../../experiments/AegisSync/correction.patch) has SHA-256 `910B05E4D1657CE465D18C8DE1C6FF0F7D593573A4C6865A758F7D64CDD86416`. Ten files changed since the preceding review. Keep review Focused on the correction, its readers and retained coverage. Use Full tests to cover the shared volume resolver and the Application, Infrastructure and Service interactions.

- **Verification.** The clean Release build, full discovery and eight suites took 336.8 seconds. `guard/verified.json` records 1,991 passes, zero failures and 16 planned desktop skips. I rechecked the 64 TRX reports across all eight proposal trees. Materialised SHA-256 `47BF7870B3F9607C48957938F69E470471E521942CBF48393517F1B7500577D2` and evidence ID `4B728B556428BEC1A79E91399AA3A1A5B8A120209EB5B3538F2E622FDDCF114D` identify this candidate. The reviewer received the same cumulative patch, all four open IDs and both Full coverage records.

Focused reviewer `c551fab5b7fa477ba29cae39db894638` **passed** `79ee86df`. It resolved the four remaining findings individually, checked all 37 changed paths in the proposal inventory, and supported retaining unaffected coverage from both earlier Full reviews. The ninth replay showed zero open findings, ordinary acceptance true and exact-final Full acceptance false. P7 explicitly requires an independent Full comparison on this exact revision. Reuse the unchanged `guard` evidence.

### P7 · Second paired review and three open findings

Full reviewer `e634ab959cdf4e9a90818fc5ae39001f` **blocked** `79ee86df`. It reviewed the 26-item ledger, both regressions and the 37 changed paths using the same evidence as the seventh Focused reviewer. All four earlier findings stay resolved. The three IDs below use this Full run ID plus the indicated suffix. Keep Stage 6 and the affected progress guarantees open in this experiment. The historical ledger and solution move are preserved as input. The reviewer’s advice about updating product closure records belongs to a separately authorised product change.

| ID suffix | Issue and observed evidence | What a correction must show |
| --- | --- | --- |
| `-1` | On both endpoints an ordinary I/O or access error during the first destination volume lookup delayed the whole batch. Four scenarios each returned Running on four attempts. Neither healthy sibling completed. | Charge ordinary failures before publication to the affected row. Prove progress for healthy rows, separate lock and storage waits and preserve recovery when a rename intent already exists. |
| `-2` | An ordinary Mirror source that disappeared or became inaccessible returned Running for all four attempts in each scenario. | Reject permanent acquisition failure before mutation. Keep the two-way missing-root contract and the transient lock and storage waits distinct. |
| `-3` | A restricted-root lock appeared in Message with FileWait empty. The initial and restarted waiting samples both had sequence 1. Preparation consumes advancing sequences and job reconciliation reads FileWait. | Publish a visible wait with advancing progress across restart. Prove both consumers see it and clear it on resolution, cancellation and expiry. |

The initial eight probes failed under `gaps/red`. Repeated them across four service passes, two seconds apart on the test clock. Under `gaps/repeat` all eight failed and 17 controls passed. Under `gaps/all` the same eight failed and all 239 prior endpoint cases passed by name. These are tests of the producer using test doubles. The downstream reader paths were inspected in source. Neither a real disconnection nor the live UI was exercised.

The [test-only patch](../../../experiments/AegisSync/open-findings.patch) applies **after** the seventh correction. Applying it in a private index recreated test tree `abd323faf2e78cd2533a1eb829024469f62f4ac9` with only the endpoint test file changed. Its blob matches the file that ran. Keep the reviewed candidate separate from these new tests. The lab checkout still holds `79ee86df` and the separate disposable export `gaps/work` holds the tests. See [reproduction steps](../../../experiments/AegisSync/Endpoint-finding.md#reproduce-the-three-open-findings).

**Resume** — The policy comparison is recorded. Acceptance is blocked under both policies. The next decision is whether to extend this historical experiment into another correction cycle covering both transfer progress and job-status reporting. If continued, start with the eight failing cases in `gaps/work`, add reader and clearance checks for `-3`, then correct only the lab. Carry all three open IDs and all three Full coverage records into the next Focused review. Verify a new revision before dispatch. The original applications, global setup and release status remain unchanged.

## P8 · Comparison with pinned AegisSync

Compared `tools/architecture` and the acceptance standard at the checkpoint with `15c813a6463b5fc0da6a38980951db05da7e012a` using read-only Git objects. The snapshot, reviewer and base schema blobs match. The gate driver, verification, offline checks and acceptance standard have evolved. The [original analysis](../../../docs/AegisSync-Review-Transfer.md) describes the pinned implementation.

| Control | Evidence and remaining gap |
| --- | --- |
| Proposal identity | The actual Git parent, tree and materialised SHA-256 agreed across separate build, reviewer and post-review exports. The adapter verifies its four project helpers against the parent. Only the working proposal was reviewed. Production staged-index bootstrap, partial staging and CI behavior were not exercised. |
| Verification | Release with analyzers, project receipts, eight test suites, unfiltered discovery and TRX multiplicity, performance enabled, and only the prescribed desktop skips. The newer project's affected-suite map, executable-version checks and host reuse were outside this test. All real runs selected Full tests. The offline pilot covers the other test-selection combinations. |
| Reviewer isolation | A fresh desktop CLI with ephemeral context, no user configuration, native Windows read-only mode, no approvals, a private empty working directory, private refs, schema and the pinned ten-minute timeout. Reviewers inspected actual source and diff. This is independence of sessions and duties. The same model family may make correlated mistakes. Read-only mode does not certify that a process can read only the supplied files. |
| History | Replayed review JSON, prior dispositions and the separately attributed historical finding from the journal. Exclusive access, chained digests and separate outcomes detect stale or missing records under ordinary use. The data are local and unsigned. Tamper-proof storage, forced termination during append and hostile concurrent writers remain untested. |
| Coverage | Review reason, purpose, test reason, plan, run, policy, verification identity, affected code, retained coverage and limitations stay distinct. The earlier Full review and its original miss are visible. A reviewer still has to judge whether a retained assertion is true. The code checks identities, presence and dispositions and cannot prove semantic completeness. |
| Enforcement | Ran the historical offline reviewer and inventory checks with the hook subtest excluded. The experiment issues only its own policy comparison. No AegisSync `accepted.txt`, application gate replacement, hooks, CI, installer, live WPF automation or two-machine acceptance. |

### Review sequence and cost

Each row names the Git tree in the isolated lab. Every new tree ran all eight suites, with zero failures and the same 16 opt-in desktop skips. Verification time includes the build, analyzers, discovery, tests and export checks. Review time measures the independent process. Token counts come from its CLI log.

| Tree | Test passes | Verification seconds | Review | Verdict | Open IDs after review | Review seconds | Reported tokens |
| --- | ---: | ---: | --- | --- | ---: | ---: | ---: |
| `3e0938ff` | 1,919 | 353.7 | Full | Block | 1 | 263.8 | 129,741 |
| `7a299480` | 1,931 | 339.4 | Focused | Block | 2 | 107.3 | 72,562 |
| `d12d50e7` | 1,938 | 342.2 | Focused | Block | 3 | 95.1 | 54,305 |
| `2f5ce28f` | 1,947 | 339.8 | Focused | Pass | 0 | 118.6 | 57,744 |
| `2f5ce28f` | 1,947 | Reused | Full | Block | 2 | 187.5 | 78,074 |
| `f9ef1009` | 1,955 | 338.0 | Focused | Block | 3 | 149.6 | 79,961 |
| `8423c7cd` | 1,963 | 336.4 | Focused | Block | 4 | 142.9 | 87,537 |
| `7b79bf4e` | 1,974 | 343.1 | Focused | Block | 4 | 123.1 | 106,707 |
| `79ee86df` | 1,991 | 336.8 | Focused | Pass | 0 | 159.5 | 83,371 |
| `79ee86df` | 1,991 | Reused | Full | Block | 3 | 174.2 | 121,766 |

The first ordinary pass took four reviews, 584.8 seconds and 314,352 reported tokens. Verification of those four proposals took 1,375.1 seconds. The external H7/H9 obligation was added after the blind review and resolved on the first correction. The three IDs carried into the third Focused review describe related H4 failures.

The exact-final Full reviewer used the same proposal, fingerprint and evidence ID as the third Focused reviewer. After the Full block, a direct replay rejected the earlier pass as stale and refused the same rejected tree for another review. The previous ordinary decision explains what would have happened under that policy alone. Once further evidence arrived, both policies required correction.

Across eight distinct proposals, ten independent reviews took 1,521.6 seconds and reported 871,768 tokens. The seven Focused reviews accounted for 896.1 seconds and 542,187 tokens. The three Full reviews accounted for 625.5 seconds and 329,581 tokens. Eight distinct verification runs took 2,729.4 seconds. The paired reviews reused the same proof each time. The admission-only control, targeted runs, and original project gates are outside these totals.

### What the comparison shows

Both paired comparisons produced a Focused pass followed by a Full block. The two Full reviews identified five additional findings across the two proposals. Direct replay refused each superseded pass and prevented review of the same rejected tree. The first pair was followed by four more corrections. The second pair exposed the three outstanding issues above.

The questions given to the reviewer mattered. The blind Full reviewer found a batch stall and missed a known refusal problem. A Focused reviewer then confirmed the corrected refusal behaviour because it was explicitly carried forward. The first paired Full review found two problems after a Focused pass. Both readers had the same files and test results. A high test count alone could not distinguish them.

For this pilot, keep Focused as the default for a bounded correction. Name the affected callers, unchanged readers, restarts and failure conditions in the request. Require a disposition for each prior finding. If a reader cannot support retaining earlier coverage, keep acceptance open and record which interaction needs a Full examination. A changed proposal always needs its own evidence. A retry or the end of a plan supplies no independent reason to expand scope.

This sequence cannot establish a typical detection rate or token saving. The assignments and revisions differed, the two paired reviews were sequential and later reviewers knew the earlier findings. The reported counts cover reviewer invocations only. They exclude authoring, troubleshooting, local targeted tests and time between dispatches.

### Coverage retained and rechecked

- **Refusal identity and retry.** The original Full review missed H7/H9. The added single and group tests and first Focused reviewer covered the changed owner check, HTTP identity, unchanged client, wizard and CLI. The existing receipt lookup remains authoritative before releasing a pending ID. Subsequent endpoint changes do not change submission identity.
- **Batch progress.** The blind reviewer found a batch stall. The first correction restored progress, and two Focused reviews exposed separate ways that storage outages could exhaust the retry budget. The third Focused reviewer confirmed the three repairs, including recovery without charged attempts in both directions. See the [endpoint evidence](../../../experiments/AegisSync/Endpoint-finding.md).
- **Unchanged behavior.** The third Focused review rechecked the Windows path consumers and justified retaining the earlier Full review of dispatch, writer cessation, historical deletion, profiles, editors, settings, trust, formats and project references. Service restart evidence comes from automated tests in disposable hosts. Physical device disruption, remote shares and release verification remain open.
- **Intermediate revisions.** The private review repository exposes the current proposal and its parent. The runner generated the intermediate diffs with the previous run's objects. After review, a separate comparison between the saved Git trees reproduced the cumulative and incremental diffs byte for byte. The reviewer itself could not query the intermediate tree directly. A future adapter can expose a private previous-proposal ref for corrections without giving the initial reviewer later history.

**Final checks for this comparison.** Praxis passed all 104 offline tests. The read-only audit matched 78 files and nine triples across four applications. Of 109 older references, 52 mapped to tracked paths. The journal replay validated all ten independent decisions and retained three open findings. All seven cumulative diffs and six incremental diffs matched their saved Git trees byte for byte. Sequentially applying the two saved patches to the original proposal in a private index reproduced the reviewed tree and then the test-only tree. The original AegisSync checkout remained clean on `dev` at `378cc7f2`.

## Final User Test Instructions

From `D:\Visual Studio\Praxis` use PowerShell 7.4 or newer. These checks do not call a model. The first requires NTFS junction support and Git. The source comparison uses the four local repositories read-only.

```powershell
pwsh -NoProfile -File .\tests\Run.ps1
pwsh -NoProfile -File .\tests\Compare-Sources.ps1
pwsh -NoProfile -File .\experiments\AegisSync\Test-Lab.ps1 -Lab 'D:\Visual Studio\Praxis-Lab'
```

Expect 104 checks and a comparison of 78 files, nine triples and 109 old references, 52 mapped to tracked paths. The final command validates recorded attempts and prints actual verdicts, elapsed seconds and the count of open findings. Read `history.jsonl` and each run's `request.json`, `reviewer/review.json`, `outcome.json` and `experiment.json` in the lab. Keep lab evidence private. Reviewer logs can contain source excerpts.

### Recreate in a fresh directory

This opt-in sequence consumes local build time and Codex allowance. It requires the installed .NET 11 SDK, Git with `clone --revision`, an authenticated desktop `codex.exe` and native Windows MXC. The original unreachable tree and rejection file must still exist locally. The first blind verdict can differ between runs. Check each outcome before continuing and address additional findings in the new lab. An independent block is a valid observation, never permission to waive it.

```powershell
$src = 'D:\Visual Studio\AegisSync'
$new = Join-Path 'D:\Visual Studio' ('Praxis-Lab-' + [guid]::NewGuid().ToString('N'))
$tools = Join-Path $PWD 'experiments\AegisSync'
pwsh -NoProfile -File "$tools\New-Lab.ps1" -Source $src -Lab $new
pwsh -NoProfile -File "$tools\Test-OfflineGate.ps1" -Lab $new
pwsh -NoProfile -File "$tools\Verify.ps1" -Lab $new -Run baseline
pwsh -NoProfile -File "$tools\Review.ps1" -Lab $new -Run baseline -Stage Initial
```

Proceed only after a validated initial decision in the journal. The control below applies the cumulative [patch](../../../experiments/AegisSync/correction.patch) directly to the new clone. It skips intermediate review attempts. The original lab retains seven snapshots from `first-correction.patch` through `seventh-correction.patch`. Each applies independently to the original proposal in a fresh disposable clone. A new review may require different corrections. Use a fresh run name for every changed tree. Keep the staged proposal as the diff base.

```powershell
git -C "$new\AegisSync" apply --check "$tools\correction.patch"
git -C "$new\AegisSync" apply "$tools\correction.patch"
pwsh -NoProfile -File "$tools\Verify.ps1" -Lab $new -Run corrected
$prior = Join-Path $src 'artifacts\architecture\runs\e022a51a005949b78659bd0d696a6c21\rejected-review.json'
pwsh -NoProfile -File "$tools\Review.ps1" -Lab $new -Run corrected -Stage Correction -HistoricalReview $prior
```

Only after a Focused pass, compare the exact-final policy on the same verified tree. No additional build is required for unchanged evidence. A review failure leaves acceptance pending. Investigate the run log before resuming.

```powershell
pwsh -NoProfile -File "$tools\Review.ps1" -Lab $new -Run corrected -Stage Strict
pwsh -NoProfile -File "$tools\Test-Lab.ps1" -Lab $new
```

The scripts leave the new directory in place for inspection. Retire only that disposable directory when its evidence is no longer needed. There are no production hooks or user settings to uninstall.
