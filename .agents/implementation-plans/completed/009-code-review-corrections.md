# Plan 009 · Correct the 1.9.7 code review findings

**Status** Completed. **Created and updated** 27 December 2026. **Owner** Ruben Mannstaedt. **Next** Installed-app acceptance after an authorised build.

Starting revision `c4a90fec25f1b7787a1dbbb411a181acda28588f` has a clean working tree. The 1.7.6 pin verified 24 files and nine skills. [Diagnostic review](../../../artifacts/code-review-c4a90fe/Review.md) recorded four reproductions and one dispatcher risk. [Plan 007](../active/007-framework-adoption.md) owns the adoption contract. [Plan 008](008-praxis-architecture-follow-up.md) records the checkout hold and common kit authoring checks.

Ruben authorised all five fixes and requested Refactor Planning followed by Plan Runner. For CR-05 show a quiet status after about two seconds. Continue between verified stages. The work preserves existing preview and approval boundaries, the checkout hold, all existing integrity checks, manifest and receipt formats, supported archives, the active pin, and the 1.9.7 version. Packaging, installation and publication have separate authorisation.

## Ownership and alternatives

| Boundary | Keep current structure | Local repair | Selected ownership |
| --- | --- | --- | --- |
| Assessment reopen and preparation | The view owns disk I/O, and checkbox eligibility controls whether it reuses saved identity. The reproduced stale report and dispatcher risk remain. | Fixing the checkbox dependency alone would still leave synchronous reconstruction in the view. | Move saved-session preparation into the existing review-item workflow and call it on a worker. Manager's WPF views own delayed status and the final dialog. The assessment store owns session records and Engine still validates the current proposal. |
| Held project choices | Availability is checked before each individual field write, allowing mixed state. | Compute the whole candidate and assign it only when eligible. | Keep the decision in ProjectRow. A new collaborator would have no independent responsibility. |
| Schema and Markdown validation | The builder and runtime can accept different authoring inputs. | Separate fixes in each caller repeat policy and can drift. | Share the existing kit and Markdown rules through the two linked Engine source files. The builder embeds its own approved schema references so authoring and bundling remain independent. |

The change introduces neither a second assessment store nor a separate execution service. The UI consumes prepared data, alternate Manager and builder callers retain their existing entry points, and the shared validators operate on supplied content. All project effects still require the same confirmation and revalidation. Earlier stages are independently reversible by restoring their source and tests together.

## Stage 1 · CR-01 and CR-05 · Resume assessments off the dispatcher

Separate first-install planning input from the availability of the file-replacement option in ReviewItem. Reuse the saved installation identity on reopen even when AGENTS.md is absent. Recalculate the preview from the live checkout and verify it against stored evidence at the existing boundary. Assemble prepared review rows on a worker before constructing the WPF window. Use the same worker path for follow-up lookups. Show “Working… preparing assessment…” in the existing status area after two seconds, while the work remains outstanding. Restore the prior text when the task completes or fails. Keep other batch rows actionable under the existing rules, and preserve the cancel and recovery paths.

Add offscreen tests for reopen and import without AGENTS.md, an edited input that must still fail, and fast and slow work using controlled completion. Focused code and UI review must verify saved and incoming identities, binding on the dispatcher and progress lifetime. Resume here if the tests or review show an incorrect proposal or a stale busy message.

## Stage 2 · CR-02 · Restore pending choices together

In ProjectRow, determine the candidate skills, tools and check state before changing the current row. A failed restore leaves all current choices intact. MainWindow continues to retain the pending choices for review. Exercise a normal rescan/settings transition with one available skill edit and one unavailable tool. Choose Keep current choices and verify the next preview. Verify the normal complete-restore path. Focused review covers both callers and the current-versus-held projection.

## Stage 3 · CR-03 and CR-04 · Align authoring checks

In KitContract and the builder use the same schema comparison as Bundle. Embed the two approved schema references from archived 1.7.6 in the builder, independently of the packaging selection. Formatting-only changes continue to compare equal. Reject schema drift before the builder stages a candidate or publishes an archive. Confirm the current authoring archive and an older supported reader still verify.

In MarkdownAnchors use a single code-aware view for live-link projection and checking. Preserve the original characters in fenced or indented code, inline code and comments. Keep the existing refusal for unsupported live reference definitions and for missing live links. Test both a draft and the authoring CLI, along with projected client bytes. Focused review covers the shared validation, known package inputs and compatibility.

## Verification and release boundary

Run focused regressions as stages finish and record matching independent read-only review using the repository policy. Run the clean Release build, full noninteractive suite, development pin and builder verification on the integrated proposal. Keep evidence under `artifacts/plan-009/`. Recheck source identity and all five dispositions before closing implementation. Live assistant invocation and registered Windows acceptance remain under Plans 004 and 007.

## Final User Test Instructions

Post-completion user test: mandatory. After a separately authorised installed candidate is available, use a disposable project with a legacy review skill and no AGENTS.md. Prepare an assessment, reopen Manager, import the report and confirm the same proposal is accepted. During a slow preparation, check that the status appears quietly and clears when the dialog is ready. Confirm the quick path skips the status. Repeat with a captured project document edited after assessment preparation. Manager should identify the stale evidence and the project receipt should remain absent. Keep the project, preferences and reports in a disposable profile for the test. Record the observed resume, status and import result before accepting the installed candidate.

## Execution record

- 27 December 2026. Plan created. Baseline reproduction logs and the diagnostic report are available. Stage 1 can proceed.
- 27 December 2026 · Stage 1 verified. The exact proposal `3696DD7A…` passed independent Focused code and UI review. All 46 selected offscreen desktop, adoption and guidance cases passed with none skipped (`stage-1-verified.trx`). The new cases accept an unchanged reopened assessment without AGENTS.md, reject an edited policy and show the delayed status while the dispatcher remains responsive. The status clears on failure. Continue at Stage 2.
- 27 December 2026 · Stage 2 verified. The unavailable-tool case failed on the original code while the complete restore case passed (`stage-2-before.trx`). The first full desktop rerun showed an older scenario expecting the mixed selection and relying on it for the removal warning. The correction retains the warning by reading deferred choices and verifies the intact current selection. Independent Focused review approved `119DB0FF…`. All 21 desktop cases passed on that proposal with none skipped (`stage-2-corrected.trx`). Continue at Stage 3.
- 27 December 2026 · Stage 3 verified. Focused review closed CR-03 and required corrections for CR-04. Added regression coverage for list paragraphs, quoted fences, literal comment markers, headings, thematic breaks, unmatched inline spans and nested comments. The final scanner keeps uncertain cross-line inline code and nested multiline comments subject to validation. Independent Focused review approved `22805F3C…` and confirmed the accepted Stage 1 and 2 code still matches. All 32 selected authoring and quality cases passed (`stage-3-root-comment.trx`). Compared 234 archived layout combinations with the prior engine. Their bytes match and both engines refuse the existing 1.7.4 UI document mismatch (`root-comment-layouts.txt`). Earlier integrated attempts were superseded during corrections. Continue with the full noninteractive suite on the exact accepted source.
- 27 December 2026 · Integrated verification complete. The independently approved proposal `22805F3C6ACB8988580A203353CDAA1DC6A61DC117377A50877D844855F8A856` built in a clean Release export with 13 existing advisory warnings and zero errors. All **565** discovered noninteractive cases passed with none skipped in 7 minutes 42 seconds. Discovery and execution matched by assembly, display name and multiplicity. The 1.7.6 pin, current authoring archive, indexed 1.7.1 manifest and the single embedded 1.7.6 kit passed. Both client layouts verified. Evidence is under `artifacts/plan-009/` in `verified-build.log`, `verified-discovery.txt`, `verified.trx`, and the focused stage reports. Implementation is complete. Installed-app acceptance remains pending under the final user test instructions.
