# AegisSync follow-up · A failed path check can stall later two-way transfers

A fresh reviewer found this while reviewing the historical closing proposal in [experiment 002](../../.agents/implementation-plans/active/002-historical-review.md). The reviewer had no previous findings. The archived rejection concerned a different problem.

## What happens

Consider a signed two-way copy batch with three files. The first file becomes inaccessible, or the first destination's parent directory disappears. The endpoint must hold the verified path open while it works. Opening it can throw before a payload read or write starts.

At parent `7aec1200`, `EndpointWorkService.cs` lines 1261 and 1545–1548 acquired these handles outside the row error classifier. An ordinary I/O or access-denied error reached the claim handler near line 138. It deferred the entire claim by a second, leaving the row budget untouched. Repeating that failure can indefinitely postpone the healthy second and third files in a fresh uninterrupted batch. The direct observation was a Running outcome where the batch should have settled. The indefinite repetition follows from the retry path.

The tests used in-memory files and signed requests. They showed no live-data loss. They did not exercise a physical Windows share. The test doubles can inject access failures that a real path policy might sometimes catch sooner.

| Evidence | Observed result |
| --- | --- |
| `Praxis-Lab\pin-red` | All four persistent source or destination I/O and access-denied scenarios returned Running. |
| `Praxis-Lab\pin-all` | All 197 endpoint tests passed including 10 new cases. A bad row exhausts three attempts, healthy rows succeed, a transient failure recovers and explicit waits avoid the attempt budget. A lost acknowledgement followed by an inaccessible recovery path results in only one rename. |
| Local `dev` at `378cc7f24318e02242aa97658c4808f47a4b80c1` | Read-only Git inspection matched the historical blobs of `EndpointWorkService.cs`, `EndpointPayloadAccess.cs` and `EndpointWorkServiceTests.cs`. The historical admission issue already has its own correction there. No application checkout or test run was performed on that tip. |

## Reproduce the endpoint issue alone

Use Windows PowerShell 7.4+, .NET 11, Git and a new historical clone. These steps use the [test-only patch](endpoint-regression.patch). Do not apply the combined historical experiment to a live project.

```powershell
Set-Location -LiteralPath 'D:\Visual Studio\Praxis'
$tools = Join-Path $PWD 'experiments\AegisSync'
$new = Join-Path 'D:\Visual Studio' ('Praxis-Probe-' + [guid]::NewGuid().ToString('N'))
pwsh -NoProfile -File "$tools\New-Lab.ps1" -Source 'D:\Visual Studio\AegisSync' -Lab $new
git -C "$new\AegisSync" apply --check "$tools\endpoint-regression.patch"
git -C "$new\AegisSync" apply "$tools\endpoint-regression.patch"
Push-Location -LiteralPath "$new\AegisSync"
try {
    dotnet test tests/AegisSync.Application.Tests/AegisSync.Application.Tests.csproj -c Release -nodeReuse:false --filter 'FullyQualifiedName~TwoWayPinFailureLeavesOtherRowsRunnable'
} finally { Pop-Location }
```

The six selected cases all failed against the original proposal in `Praxis-Lab\probe\trx`. For the corrected comparison use a separate fresh clone and the [combined correction](correction.patch) with the same test command. The first failing run used only the four persistent cases. The later patch adds transient and recovery controls.

## What the first three correction reviews established

1. The first candidate fixed the stall but charged ordinary attempts for some Windows errors that signal a lost volume or connection. The first Focused reviewer kept H4 open. The next correction reused the storage classifier for source files, sync roots and destination folders.
2. The second Focused reviewer traced a disconnect through the Windows calls that determine directory and volume identity. Those calls could discard the native error before classification. Seven new tests reproduced the loss. Preserving the error at the point of failure let the existing code distinguish a temporary outage from an unsupported identity.
3. The third Focused reviewer verified all three H4 findings on tree `2f5ce28f`. The 31 filesystem and volume cases in `probe-green` and 13 transfer cases in `probe-batch` passed. Both transfer directions recovered from a temporary outage without spending an attempt. A persistent ordinary error still exhausted its own row budget, and a lost acknowledgement still resulted in a single rename.

## What changed when the outage persisted

The separate Full review of that same tree found two more problems. Earlier tests had cleared the outage before retrying. That proved recovery, but left a practical question unanswered. What happens to the second and third files while the first one stays offline?

- **A stop must reach the endpoint.** A restricted folder policy can fail before the endpoint checks a pending cancellation. The lab now checks authorized controls before physical access. A lock keeps its original deadline across restarts, including when a later probe reports lost storage. A storage outage on its own does not use a file-lock deadline.
- **Healthy files must be able to finish.** The new first-row tests left a path offline in a three-file batch. The delay affected both directions. The lab saves a separate retry time for the affected file and continues working on the others. The receiver can also find a later proof while an earlier source is waiting. A saved rename intent still takes precedence.

The first targeted run in `wait-red` failed seven checks. After correction all 208 endpoint tests in `wait-check` passed. The next Focused review resolved the file-progress issue. It found two more ways a root wait could end incorrectly.

## What happens at the deadline

The endpoint needs to check the stored deadline before it reconciles a cancellation. Once the lock has expired, inspecting the affected files is no longer permitted, even to determine whether an earlier write finished. The lab tests leave a rename unacknowledged, hold the root until expiry, restart, and submit a signed cancellation. The endpoint must acknowledge the cancellation and keep the rename outcome unconfirmed. The equivalent Mirror test also requires zero further path checks.

A separate test allows the folder policy check to succeed, then fails the Windows identity observation or directory lease. The original deadline must remain in force until the folder opens. After access returns, the test expects exactly one inventory traversal. After cancellation or expiry it expects none.

All eight regression cases failed on `f9ef1009`. The updated lab passed all 216 endpoint tests under `roots-all`. See the [current cumulative patch](correction.patch) and [review sequence](../../.agents/implementation-plans/active/002-historical-review.md#review-sequence-and-cost) for the applicable proposal and verdict.

### If the deadline passes during a stop

A signed stop may start while access is still allowed. A journal read can take the endpoint past the deadline. The tests advance the clock during a read of a row, a Mirror intent, a rename intent or a source proof. The previous revision then started hashing the destination. The sixth correction checks the deadline again when the read finishes and before recovery writes. An extra case lets a hash start in time and finish late. It verifies that the endpoint makes no timestamp write.

The same reviewer found that Mirror could lose its original deadline when the folder policy passed but opening the source failed. The lab now keeps the wait through source acquisition. Five Mirror cases and five cancellation cases failed on `8423c7cd`. Those ten cases and two existing controls passed in `mirror-green`. All 227 endpoint checks passed in `mirror-all` on `7b79bf4e`.

### If the next operation begins too late

The sixth Focused review isolated two remaining gaps. Inspecting the Mirror source after a successful root observation could still lose a native storage error. During cancellation, one slow filesystem call could also take the clock past the deadline and the next call would begin anyway. In one interrupted overwrite the logs recorded a metadata read and a checksum of the backup after expiry.

The seventh correction classifies errors from the path pin and the attribute lookup. A missing path keeps its existing meaning. Recovery checks the deadline before each file probe and before a new hash or write. The same check applies when resolving the staging volume and observing the root.

Four native timeout and disconnect cases, seven overwrite cases and two policy timing cases reproduced the gaps. The corrected lab passed 31 filesystem and 239 endpoint checks. The filesystem tests inject native errors, while the two-way endpoint tests start from the resulting classified exception and exercise restart, retry and signed cancellation. They do not disconnect a volume or a real endpoint. The [experiment record](../../.agents/implementation-plans/active/002-historical-review.md) separates the findings, test runs and review decisions.

## Reproduce the three open findings

The second paired Full review blocked revision `79ee86df`. The [eight test cases](open-findings.patch) cover three issues on that specific lab revision. They are separate from the [combined correction](correction.patch). The 1,991 original passes predate these cases.

In a **new disposable lab**, follow the setup above through `New-Lab.ps1`. Leave out the earlier `endpoint-regression.patch` because those tests already appear in the combined correction. Run the following in the same PowerShell session with `$new` pointing to that fresh lab and `$tools` to the Praxis experiment directory.

```powershell
Push-Location -LiteralPath "$new\AegisSync"
try {
    git apply --check "$tools\correction.patch"
    if ($LASTEXITCODE) { throw 'Expected the original lab proposal' }
    git apply "$tools\correction.patch"
    if ($LASTEXITCODE) { throw 'Correction failed' }
    git apply --check "$tools\open-findings.patch"
    if ($LASTEXITCODE) { throw 'Expected the seventh correction' }
    git apply "$tools\open-findings.patch"
    if ($LASTEXITCODE) { throw 'Test patch failed' }
    dotnet test tests/AegisSync.Application.Tests/AegisSync.Application.Tests.csproj -c Release -nodeReuse:false --filter 'FullyQualifiedName~EndpointWorkServiceTests' --logger trx --results-directory "$new\endpoint-replay"
} finally { Pop-Location }
```

The expected result is a failing run with these eight failures and 239 passes. Confirm the test names because a build error can also return a nonzero exit code.

| Test | Cases | What the lab observed |
| --- | ---: | --- |
| `VolumeLookupFailureLeavesOtherRowsRunnable` | 4 | The first destination lookup failed with an ordinary I/O or access error on the sending or receiving endpoint. After four passes neither healthy file had finished. |
| `MirrorSourceRejectsPermanentRootFailure` | 2 | A missing or inaccessible source kept returning Running through four attempts. |
| `RestrictedRootPublishesFileWaitAcrossRestart` | 2 | The producer wrote text into Message but left FileWait empty. Both samples had sequence 1. The preparation reader checks for a higher sequence and job reconciliation reads FileWait. |

The tests use a controlled clock, signed requests and injected failures. They establish repeated delay and the missing progress fields. Indefinite deferral follows from the retry code. Visibility and clearance in both progress consumers need separate end-to-end checks.

## Relevance to AegisSync

The read-only comparison on 20 December 2026 found identical Git blobs for all 17 endpoint and filesystem implementation files touched through the seventh correction and their two test files between the original proposal and local `dev` at `378cc7f2`. The two admission and HTTP files and their contract tests already differ. This comparison makes the endpoint cases worth testing on the current branch. It cannot establish how that branch behaves at runtime.

Start a separately authorized product investigation with the test-only reproducer above. Include persistent outages, signed stops after lock expiry and a saved rename intent in the follow-up. Keep the admission and endpoint changes separate. Product acceptance would require its own independent review and normal gate.
