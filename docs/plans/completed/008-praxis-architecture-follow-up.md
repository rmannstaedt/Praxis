# Plan 008 · Praxis architecture review follow-up

**Status** Completed · Live user acceptance pending  
**Created and updated** 27 December 2026  
**Owner** Ruben confirmed the product decisions below  
**Baseline** `dev` at `a131aac`, Manager 1.9.6, bundled and development framework 1.7.6. The worktree was clean before drafting.

## Outcome

Make the build tool and Manager agree on valid framework kits. Protect a checkout while a temporary assessment is active, regardless of how Apply was reached. Give framework selection a clear owner, make desktop test failures easier to isolate, and then group the source files by responsibility.

| Order | Finding | Responsible component | Observable result |
| --- | --- | --- | --- |
| 1 | AR-01 · Kit authoring drift | Build and Engine, through a shared kit contract | The CLI can build the same valid inventory as Manager, including skill support files. Historical releases still verify. |
| 2 | AR-02 · Assessment hold bypass | Engine transaction boundary and Manager assessment workflow | Every supported write path respects the same checkout hold. Other batch projects can still apply. |
| 3 | AR-04 · Framework selection in WPF | Manager framework workflow | A selection is shown as current after it has been saved. A failed activation has a clear outcome and can be retried. |
| 4 | AR-05 · Single desktop test | Desktop test suite | Each scenario can be run by name and a failure leaves results for the other scenarios visible. |
| 5 | AR-03 · Flat and misleading layout | Engine, Manager, tests and repository documentation | Folders express ownership and existing build, installation and resource paths continue to work. |

Existing kit verification, maintainer approvals, project-specific instructions, backups and recovery are part of the compatibility boundary. This plan covers a stock Manager or engine from the updated solution and retained releases and project state it supports. It proposes no version bump, kit or pin change, normal installer publication, live installation or edits in customer repositories. Existing acceptance obligations in [Plan 004](../active/004-praxis-manager.md) and [Plan 007](../active/007-framework-adoption.md) stay open until separately evidenced.

Use the [handover](../../../Praxis-Handover.md), [verification guide](../../../docs/Verification.md), [source-quality checks](../../../docs/Code-Quality.md), [engineering standards](../../../.agents/framework/standards.md), [review policy](../../../.agents/framework/policy.md), and the [durable files](../../../.agents/framework/modules/durable-files.md), [.NET](../../../.agents/framework/modules/dotnet.md) and [WPF](../../../.agents/framework/modules/wpf.md) modules. Plan 006 records the existing framework draft and promotion contracts. [Plan 006](../active/006-praxis-v1.6.0.md)

## Confirmed decisions

- **Assessment hold and recovery · AR-02.** Ruben approved binding the hold to the local checkout and requiring the developer to finish or cancel an active assessment before making a new framework change. A prepared assessment in one Manager session should also hold that project in a temporary session or another supported caller. Journal-driven recovery may restore a write that already started, provided it can verify its exact targets and preserve the assessment’s files. Conflicting recovery targets need a clear diagnostic. An assessment stays subject to the existing stale-evidence checks after recovery.
- **Historical 1.7.1 development files · AR-03.** Ruben directed complete deletion of the obsolete development snapshot in Stage 5. Identify its exact tracked files and trace current consumers and links before deleting. Update active readers or links where needed. The published `kits/1.7.1/` archive and the active 1.7.6 development pin have separate identities and stay in place.

## Stage 1 · AR-01 · Unify framework kit authoring

**Type** Behavior correction and compatibility tests · **Status** Verified

The architecture review added a linked `skills/architecture-review/references/review-notes.md` file to a disposable draft. Manager saved a valid release and the CLI failed on the same inventory with *Incomplete or unexpected framework files*. The Engine discovers schema 2 skill contents while the builder still calculates ownership from a fixed set of skill files and names. [KitBuilder](../../../build/Praxis.Build/KitBuilder.cs), [FrameworkDraft](../../../src/Praxis.Engine/Frameworks/FrameworkDraft.cs), [FrameworkInventory](../../../src/Praxis.Engine/Frameworks/FrameworkInventory.cs)

1. Reproduce the result in a disposable copy. Capture the catalogue, manifest, file ownership and verification results before changing the implementation.
2. Share schema 2 inventory and ownership rules and canonical document emission. Start from the existing linked-source arrangement around `KitContract.cs`. Keep the shared code independent of WPF, Engine storage and the bundle being built so that the authoring tool can still bootstrap independently. Keep existing filesystem validation and publication checks at their respective boundaries. Preserve schema 1 handling and the existing manifest and release identity checks.
3. Exercise both authoring paths with nested support Markdown, an added skill with a valid new slug, module assignment and skill retirement. Check matching inventory and emitted bytes for the same inputs, and that both outputs open and support install, update and rollback for both client layouts. Cover bad ownership, unsupported files, missing links, excluded project guidance and the existing refusal to overwrite a changed release under its old version.

**Exit and rollback.** Run the relevant `FrameworkDraftTests`, `InventoryTests`, `RepositoryTests` and `SourceQualityTests`. Rebuild historical 1.7.3 schema 1 input and current 1.7.6 input in disposable trees and compare against archived bytes. Verify builder bootstrap as well as the solution build. Review the shared code and its callers together. If parity fails, revert the stage as a unit and discard the fixture. Update the maintainer build instructions if the accepted input rules need clarification.

## Stage 2 · AR-02 · Enforce the assessment hold in Engine

**Type** Transaction safety, retained-state compatibility and UI feedback · **Status** Verified

The review prepared an assessment, then applied a fresh preview through `Manager.ApplyBatch` without the UI admission callback. Apply succeeded and the assessment remained active. Ordinary Manager wires the callback through `WorkspaceStore`. Temporary mode and direct engine calls can omit it. [AssessmentStore](../../../src/Praxis.Manager/Adoption/AssessmentStore.cs), [GuidanceMerge](../../../src/Praxis.Manager/Adoption/GuidanceMerge.cs), [Transactions](../../../src/Praxis.Engine/Installation/Transactions.cs)

1. Characterize install, update, rollback, uninstall and recovery entry points, including post-install guidance merge. Define the hold’s state transitions using the existing volume writer reservation and verified checkout identity. Prove the bypass using a fresh preview so a stale preview does not mask the defect.
2. Give Engine authoritative admission under that reservation. Use a minimal versioned record in checkout-private history, separate from the installation receipt and private assessment reports. Manager still owns the prompt, temporary skill and evidence. Publish the hold before temporary skill writes, and release it only after verified completion or cleanup. Make an interruption between those steps discoverable and recoverable. Verify session and checkout ownership before changing any temporary files.
3. Preserve discoverable 1.9.x `active.json` sessions for stock upgrades. Under the same reservation, reconcile the standard private assessment location for the exact checkout before first use or mutation. Temporary mode can locate assessment state without loading or storing workspace preferences. Exercise resume and cancel after upgrade. If state is unreadable or cannot be reconciled, offer the recovery location and preserve the files. Close older Manager processes before upgrade; old binaries do not participate in the new contract.
4. Use the same rule for normal Manager, temporary Manager, and direct `Apply` and `ApplyBatch`. Give affected projects an actionable reason in batch results and continue with unaffected projects. Keep assessment optional. Preserve advice and approval behavior, including the project’s option to proceed without preparing an assessment. Prove the journal recovery rule before applying it to other operations.

**Exit and rollback.** Extend `AdoptionAssessmentTests` and the existing lifecycle and offscreen desktop cases. Cover both orderings of prepare versus apply, restart with old and new state, interruption at hold, publication and cleanup boundaries, stale evidence, foreign or damaged records, and changed or recreated checkouts. Include cancellation after a user edits the temporary skill, with only owned files eligible for cleanup. Verify that only the held project is refused in a mixed batch and that retry works after finish or cancel. Verify recovery with and without a conflicting target. Record supported upgrade and cleanup behavior in `docs/Manager.md`. Revert the stage together in development. Before any downgrade of a trial that has written the new state, reconcile its sessions using the new reader and verify ownership; reverting code alone cannot repair durable state.

## Stage 3 · AR-04 · Give framework selection one owner

**Type** Manager workflow refactor · **Status** Verified

1. Trace startup selection, **Use as current**, saving a draft, resetting to the included framework and removing the active local registration. `FrameworkManagerWindow` currently delegates these through `MainWindow`. Move selection, exact registration identity and persistence decisions into a bounded Manager workflow with no WPF dependency. Keep prompts, display and dispatcher coordination at the view boundary.
2. Use the existing `WorkspaceStore` comparison on save. Only publish the new Engine instance and scan state after durable selection succeeds. Preserve the verified saved draft if later registration or activation fails, show the result accurately, and make retry reuse the saved release. Preserve the digest check, aliases, edited-release confirmation, bundled fallback and temporary mode’s preference behavior.
3. Cover preference save failure and competing changes, cancellation, stale selection and restart after activation. Exercise the paths from the actual dialog offscreen and assert saved state as well as visible state.

**Exit and rollback.** Run `WorkspaceTests`, the relevant framework draft and offscreen desktop cases, and an architecture and UI review of the affected boundary. Compare the startup and launch behavior against the baseline. Roll back the workflow extraction as a unit. Retain the current settings schema and only amend the Manager guide where the user needs a different instruction. [MainWindow framework workflow](../../../src/Praxis.Manager/MainWindow.Frameworks.cs)

## Stage 4 · AR-05 · Make desktop scenarios independent

**Type** Test structure and evidence · **Status** Verified

1. Inventory the scenarios, assertions and rendered screenshots in the single STA test. Include startup and preferences, project selection and routing, adoption and backups, lifecycle operations, and framework draft and switching cases. Map them to separately named cases before splitting.
2. Give each case disposable preferences and project directories. Reuse an STA dispatcher fixture only where WPF requires shared application lifetime. Shut windows down and drain outstanding UI work between cases; avoid a suite-wide scheduling change. Preserve meaningful assertions and screenshot evidence.
3. Compare test discovery and run representative cases independently and together. On a disposable test copy, inject an early assertion failure and show that a later case still produces a result. Remove the injected failure and verify the clean suite.

**Exit and rollback.** Publish the coverage mapping and the listing and results for `DesktopTests`. Update `docs/Verification.md` with the filters if useful. If coverage or isolation regresses, restore the previous harness while retaining tests from earlier stages. Move test files to their final folders in Stage 5. [DesktopTests](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs)

## Stage 5 · AR-03 · Reorganise source folders by ownership

**Type** Behavior-preserving moves, snapshot cleanup and path maintenance · **Status** Verified

Check the final types and callers after Stages 1–4. In the move proposal, map each file to the responsibility it serves. Review existing folders and their contents too, including assets that belong to a feature.

| Area | Proposed layout and representative files |
| --- | --- |
| `Praxis.Engine` | `Frameworks/` for bundles, drafts, inventory and the kit contract. `Integration/` for adapters, tools and routing. `Projects/` for discovery and checkout identity. `Installation/` for planning, transactions, their history and recovery, and checkout assessment admission. Place shared helpers with a feature only where their callers confirm that ownership. |
| `Praxis.Manager` | `Frameworks/` for the workflow, management window and draft dialogs. `Projects/` for project rows, batch preview, routing and conflicts. `Adoption/` for assessment, guidance review and the built-in Framework Adoption skill. `Settings/` for workspace and coding-tool configuration. `Help/` for About, licenses and guide launch. Keep the shell, theme and app icon at their existing paths. |
| `Praxis.Tests` | `Desktop/`, `Frameworks/`, `Installation/` and `Verification/` where their scenarios share an owner. Check partial classes and fixture users before splitting files between folders. Keep test names and IDs from Stage 4. |
| Build, Trials and setup | Keep the current small entry points and project structure. Adjust the builder’s linked-source paths and other project items when their targets move. |
| Historical development snapshot | Confirm the 24 obsolete files are `.agents/framework/catalog.json` and the tracked files in its old `guidance/` and `skills/` subtrees. Trace current consumers, update active references to the current guidance where needed, then delete the exact inventory in a separately reviewable change. Verify the snapshot is absent and `kits/1.7.1/` still verifies. |

**Exit and rollback.** Compare move inventory and bytes, and inspect every actual path edit. Preserve namespaces, `x:Class`, resource keys including `Praxis.FrameworkAdoption.md`, and public API and test identities. Update linked compile items, XAML URIs where required, source-quality expectations and documentation links. Check resolved project references and build inputs in Debug and Release. Run the full noninteractive suite at this stage because the moves cross C#, WPF, build tooling and test discovery. Verify the pinned and bundled 1.7.6 release and the installer payload mapping. Use the isolated files-only setup trial if setup inputs change. Verify the obsolete snapshot paths are absent and the archived kits and development pin are unchanged. Revert the source moves or the snapshot deletion separately if a path or active reader was missed.

## Verification and advancement

Run the focused checks for each stage from the solution root. Save test results and observations under a disposable verification run directory, and record its location, proposal identity, findings and disposition below. Use the commands in [Verifying Praxis](../../../docs/Verification.md). At Stage 5, run `dotnet build Praxis.slnx -c Debug` and the guide’s Release build, `pin`, `verify` and `dotnet test Praxis.slnx -c Release --no-build`.

Once implementation is authorised, Plan Runner can advance in order when the implementation agent has recorded passing checks, any required independent review of the exact proposal has passed, and the next stage has no unresolved decision. Start with Focused review for each bounded stage. Record a reason or requirement before any Full review. Select automated test scope separately. If a check fails, keep the evidence and resume at that stage after correcting it. If an independent reviewer is unavailable, record the outstanding review and hold work that relies on it. Use Code Review for each proposal, Architecture Review after the ownership changes and the moves, UI Review for Stages 2 and 3, and Documentation Refresh and Handoff at closure.

## Final User Test Instructions

**Post-completion user test: mandatory.** Pending. Ruben can run this on a separately authorised Windows candidate with disposable copies of two small projects containing an `AGENTS.md` and a local workflow. Use a disposable Windows profile. In both projects include a local `.agents/skills/code-review/SKILL.md` that declares `name: code-review` and a short description, so Praxis offers workflow review. Keep one untouched baseline copy of each. Use the candidate built from this plan’s source tree.

1. In the first project choose **Apply framework… → Review project workflows… → Assistant assessment** and confirm the prompt is ready. Restart Manager and open the same review. Verify the prepared session can resume. Launch the candidate with `--temporary-session`, add the two disposable projects, check both rows and choose **Apply framework…**. Confirm the batch preview. The first should report that its assessment must be finished or cancelled. The second can apply.
2. Return to the normal session, reopen the assessment in the first project and choose **Cancel assessment**. Open a fresh preview and apply. Verify the original instructions follow the chosen preview option. Check that the generated skill was cleaned up. Use **Roll back…** on the disposable project and compare the restored files with the baseline.
3. In **Manage frameworks**, choose a valid saved test release and **Use as current**. Restart Manager and verify the same release is selected. Switch back to the included release. Record the candidate version, the two batch results, the observed settings after restart and the rollback comparison. Close Manager and remove only the disposable copies, test framework and trial profile.

Stock Windows registration, live coding-assistant handoff and any distribution decision retain their separate acceptance records. Offscreen automation can verify the controls and project effects ahead of live testing.

## Execution record

- **27 December 2026.** Drafted against `a131aac`. The development pin check verified framework 1.7.6, 24 files and nine skills. The review’s two disposable reproductions were the starting evidence for Stages 1 and 2.
- **27 December 2026.** Ruben approved the checkout-wide assessment hold and journal recovery policy and directed deletion of the 1.7.1 development snapshot during Stage 5.
- **27 December 2026.** Ruben authorised all five stages with Plan Runner. AR-01 reproduced in `artifacts/plan-008/ar01-before-04bbb5e13d4d4de0bc3a3592f81c6e74`. The initial implementation passed 34 focused tests (`ar01.trx`). Independent review found AR01-R1 in client link validation. The first correction closed that finding and exposed AR01-R2 in skill metadata. Both checks are now shared between the builder and Engine, with negative fixtures. The final correction was reviewed and verified against `ar01-headers-proposal.txt` (ledger digest `A5039493…`). A test attempt under hidden `.codex` paths failed five discovery cases because the project scanner skips hidden ancestors. The exact rerun used a disposable non-hidden sibling directory and passed.
- **27 December 2026.** AR-02 direct `ApplyBatch` bypass reproduced by `ar02-before.trx`. Admission now lives in Engine under the same reservation that publishes the temporary skill. Mixed batches, fresh previews and independent journal recovery have focused cases. The first verification passed 25 of 27 cases. One offscreen inventory failure used the excluded `.codex` test root and one asserted the previous wording of a nested-checkout refusal. The nested boundary still blocks the write. The correction and rerun are recorded below.
- **27 December 2026 · Stage 1 verified.** `review_ar01_yaml` accepted exact proposal `A5039493…`. The clean Release build, 37 focused tests (`ar01-exact-headers.trx`), both archive rebuilds, builder verification and the 1.7.6 pin passed. AR01-R1 and AR01-R2 were closed.
- **27 December 2026 · Stages 2 and 3 verified.** `review_ar02_ar04_closure` accepted the exact pre-move source at `0F536758…`. The Release build and all 64 affected tests passed (`ar02-ar04-ar05.trx`). AR02-R1 now aligns the recovery button and footer. AR02-R2 keeps the active registration until owned staging and empty boundaries have been cleared. Four interruption states are covered. AR04-R1 exercises competing saves even when Use as current selects the same digest. The registration check and framework persistence now live in `FrameworkWorkspace`.
- **27 December 2026 · Stage 4 verified.** The desktop suite contains 15 named methods and 16 cases. The scenario assertions and all 28 render calls were retained. See `ar05-coverage.txt` for the scenario mapping. Exception propagation and the dispatcher timeout replace the original outer thread/error assertions. Cases share an STA dispatcher and use separate disposable folders. `review_ar05` accepted the pre-move fixture. The deliberate failure in an isolated copy produced its expected assertion failure while all 15 other desktop cases passed (`ar05-failure-probe.trx`). The injection was removed from the probe source.
- **27 December 2026 · Stage 5 implemented.** Moved 75 files and verified their bytes immediately after relocation (`ar03-source-moves.txt`). Updated linked compiler inputs, the embedded adoption resource path and affected documentation links. Deleted the 24 obsolete development snapshot files and their empty subfolders. The runtime can still recognise other checkouts that carry the older catalogue. Source folder changes preserve public types and project names.
- **27 December 2026 · Stage 5 verified.** `review_ar03` accepted the Focused source proposal `5CE7E82E…`. Debug and Release builds passed with the 13 existing advisory complexity warnings. `dotnet test Praxis.slnx -c Release --no-build --no-restore` passed all 549 discovered tests in 5 minutes 46 seconds (`final.trx`, `final-discovery.txt`). Discovery and execution matched by assembly, name and multiplicity. The development pin and builder verification passed for 1.7.6. `verify-indexed 1.7.1` confirmed the published archive is still intact. The isolated package contained only framework 1.7.6. `setup --files-only` passed upgrade, repair, reinstall and removal without launching Manager or registering it with Windows (`ar03-isolated-package.log`, `ar03-setup-files-only.log`). Evidence is under `artifacts/plan-008/`.
- **Next.** Run the live user scenarios above on a separately authorised Windows candidate. Plan 004’s registration and Plan 007’s live coding-assistant acceptance stay pending.
