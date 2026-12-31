# How the Praxis v2 behaviour specification was reconciled

**31 December 2026 · Historical review of the 87 acceptance scenarios in Draft 3**

The [current specification](../../Praxis-v2-Behaviour.feature.md) keeps these scenarios after the numbered behaviours. [Plan 010](../../../.agents/implementation-plans/active/010-praxis-v2.md#how-the-behaviour-lists-were-reconciled) records the comparison of the behaviour lists for Draft 4. Only the current specification and plan go forward for agreement.

[Comparison decisions](#what-changed) · [Independent check of the new process](#applying-the-new-rule-to-itself) · [Outstanding decisions](#what-remains-open)

## What changed

**A test that counted one send could pass with the wrong recipient.** [061] now requires a confirmation and zero reminders for Anna, a refusal and exactly one reminder for Ben. It covers normal delivery and restart. Either the wrong recipient or an extra reminder fails. [032] makes a different distinction. An absent timestamp leaves a claim unverified. A recorded late finish fails the specified completion check.

The [archived requirements](draft-2/Praxis-v2-Requirements.md) were the sole product input to the [independent specification](Independent-Behaviour.feature.md). Its author saved the 92 examples before seeing [Draft 2](draft-2/Praxis-v2-Behaviour.feature.md). The [comparison](Behaviour-Comparison.md) identifies differences in both directions. The original bookshop examples and other worked examples in the requirements were shared inputs.

Draft 3 retains the purpose and numbers of 001–047. It revises 032 from a single ambiguous observation into a table and clarifies the scope of 005. The new cases begin at 048. The table below accounts for every independent example. The last column also identifies checks best kept in a plan stage or user exercise. A reference records a design decision. Product behaviour still has to be demonstrated.

| Independent examples | Draft 3 | Basis | Decision and reason |
| --- | --- | --- | --- |
| [I001], [I002], [I003] | [015], [017], [087] | FLOW-01, FLOW-06 | Use one empty project through delivery in U11. Keep the existing worker in the separate deadline exercise. Starting with an existing worker halfway through the same trial would hide missing setup. |
| [I004], [I005], [I006], [I007] | [016], [018], [062], [086] | FLOW-02, FLOW-04, FLOW-05 | Preserve the short wording correction. Test actual scope on restart and after an external edit. A similar plan or changed destination cannot supply permission. S04 covers ambiguous targets. |
| [I008], [I009], [I010], [I011] | [019], [020], [021], [068] | DEC-01–05 | Limit capture to the authorised topic. Two options alone leave a choice open. Reserve “disputed” for conflicting claims, as required by HIST-02. Check who changed an agreement and what survives the original session. |
| [I012], [I013], [I014], [I015] | [022], [023], [065], [068] | HIST-01–04 | Cancellation cannot expose an exporter that leaks only on acceptance. Inspect the accepted, corrected and repeated import, the source limits and the decision that protects a missing drive. |
| [I016], [I017], [I018] | [002], [004], [059], [069] | REQ-01–03 | Use a measurable boundary and distinguish a current observation from the rule. Keep renaming, retirement and direct specialist access in the S03 exercises. The sample timing target applies only to that exercise. |
| [I019], [I020], [I021] | [003], [004], [059], [060], [066] | REQ-04–06, BDD-04 | A changed screen proves no delivery. Require an observed send before claiming a conflicting send. Preserve historical versions and test a link that opens correctly but points to the wrong outcome. |
| [I022], [I023] | [001], [002], [003], [056] | BDD-01–03 | Keep the bookseller’s plain-language introduction. Have an unfamiliar reader predict the charges in U14, then inspect the work and recovery plan. |
| [I024], [I025], [I026], [I027] | [005], [006], [007], [008], [009], [085], [086] | BDD-06–07 | Retain silence, ambiguity and the response table. Adopt S04’s scoped reading. Agreeing the whole design and starting one stage is distinct from agreeing only that stage. Add an unauthorised speaker, a weakened check and unaffected work. |
| [I028], [I029], [I030], [I031] | [039], [040], [043], [044], [045], [073] | ADV-01–03 | Independence covers the initial cases and later assertions. Add a previously exposed author, the full-price control and the reason for a local helper check. The owner must first settle the recalculation rule. |
| [I032], [I033], [I034] | [041], [042], [046], [047], [072] | ADV-04–05 | Show a legitimate test correction as well as an altered expectation. Keep a passing result separate from the author’s eligibility. The broader action to take when an executable test author is unavailable remains under D13. |
| [I035], [I036], [I037], [I038] | [010], [011], [012], [013], [014], [070], [071] | BDD-05, TDD-01–03 | Separate missing bindings, setup failure, already correct prices and a missing receipt. Keep the observed charge, the unaffected control and the preservation check after restructuring. |
| [I039], [I040] | [074] | ENG-06 | Use conflicting quotation and payment amounts to judge the improvement. Keep distinct boundary checks when they serve different purposes. |
| [I041], [I042], [I043], [I044], [I045] | [058], [059], [060], [061] | BDD-03, ENG-01–02, REQ-04 | Correct I042 and I045. Agree the new rule before approving its delivery. Ask for cancellation and require a successful response. Count each person’s sends during ordinary delivery and after restart. |
| [I046], [I047], [I048], [I049] | [018], [036], [062], [063], [064] | ENG-03–04 | A hidden third finding still blocks its dependants. Preserve review scope on retry and require independent acceptance for the actual proposal. U3 and S04 retain the client and document checks. |
| [I050], [I051], [I052], [I053] | [037], [083], [084] | ENG-05 | Retain the unknown outcome and who may inspect it. Add a candidate accepted but undeployed, and an observed delivery failure that remains a failure after successful recovery. S09 also verifies a successful deployment. |
| [I054], [I055], [I056], [I057] | [024], [025], [075] | DES-01–04, DES-11 | Retain the default and one active choice per project. Check incomplete modules and common obligations. The detailed catalogue and legacy parity checks remain in S01A and S02A. |
| [I058], [I059], [I060], [I061], [I062] | [024], [025], [026], [074], [075] | DES-05–06 | Keep the different reasons behind the advice. A preference alone cannot block delivery. Keep the full GRASP, Simple Design and conditional Functional Design exercises in S06A and U7. A trial alone cannot establish support. |
| [I063], [I064], [I065], [I066], [I067] | [026], [027], [028] | DES-07–08, CMP-01–04 | Compare one concern with identical inputs. Keep the existing recommendation when justified, explain changed evidence and report the unexamined adapter. U10 tests the complete comparison and follow-up. |
| [I068], [I069], [I070], [I071], [I072] | [028], [029], [076], [077], [078], [079] | DES-09–12 | Count only examined components. Separate commissioning a plan, adopting guidance and executing a refactor. Correct I071 by obtaining approval before interrupting the switch. |
| [I073], [I074], [I075], [I076], [I077] | [030], [031], [032], [068] | IMP-01–04 | Trace effects in both directions. Keep release authority local. Split an unknown completion order, a known late finish and an observed pass. Timing alone cannot establish the cause of the delay. |
| [I078], [I079], [I080], [I081], [I082], [I083] | [032], [033], [063], [080], [081] | PROG-01–05 | An empty run or an earlier approval cannot erase contrary evidence. Require the reason for each hold and passive inspection. S05 covers later rejection and repeatable report data. |
| [I084], [I085], [I086], [I087], [I088] | [020], [034], [035], [082] | VIEW-01–04 | Follow the check back to the same project. Keep the keyboard, display, competing edit and cancellation trials. U4 exercises editing and rejection in both clients where supported. |
| [I089], [I090], [I091], [I092] | [021], [038], [066], [067], [078] | SAFE-01–04 | Separate a partial save from rollback. A newer edit must survive recovery. Preserve version independence. S10 retains older-reader, ownership and upgrade checks. |

## Applying the new rule to itself

The owner then requested independent specification and reconciliation as standard design work. The initial comparison predates that request. A fresh subagent therefore considered just this addition. The four points below were its only product input. The [six new requirements](../../Praxis-v2-Requirements.md#independent-behaviour-specification-and-reconciliation) express that scope in the current document.

- **R1** For each new or materially revised design, the normal design author and a fresh eligible subagent independently describe what users can observe for the same in-scope agreed requirement revisions. Both initial interpretations are preserved before comparison. The subagent works from requirements and public domain facts only, has not written the affected implementation or primary draft, and has not seen proposed solutions, plans or suggested tests.
- **R2** After both are recorded compare their predicted effects in both directions, including omissions, contradictions, unsupported assumptions and shared blind spots. Keep the distinguishing conditions and consequences visible.
- **R3** Reconcile into one readable testable specification. Link each material difference to its sources, disposition, reason and affected scenarios. Resolve factual issues against requirements. An authorised owner settles missing business policy. Unresolved behaviour cannot silently be treated as agreed.
- **R4** Present exactly one reconciled specification and its matching plan for explicit or unambiguous implicit user agreement. Permission to implement is separate. Drafts remain evidence. Affected work stays pending if independence cannot be established or inputs change. Preserve unaffected work and history.

### Initial design notes

- **P1** R1 · A change is proposed to the deadline for cancelling a reminder. Both authors work from the same deadline revision. Each records examples separately. Only after both originals are saved does either see the other’s answers.
- **P2** R2 · One specification asks whether one message was sent. The other specifies which customer received it. Substituting the wrong customer would pass the first description. Keep the distinguishing observation and the existing late-cancellation control.
- **P3** R2 · Both authors repeat a loophole. Both check cancellation before delivery without deciding what happens when the worker restarts. A reviewer challenges the missing restart even though the drafts agree and cover the same requirement.
- **P4** R3 · The drafts disagree on an exact deadline. If the owner’s rule already settles it, show the reason. Otherwise show both consequences, retain the question, obtain the owner’s answer and trace it to the updated example.
- **P5** R4 · Review one reconciled set of examples and one matching plan. A request to review the two drafts permits no implementation. Check the owner’s limited approval survives restart.
- **P6** R4 · A changed business rule or an author who saw the first draft early makes the affected comparison unusable. Obtain a fresh independent interpretation. Unrelated approved work retains its decision.

### Independent account before comparison

| Example | Given | When | Then |
| --- | --- | --- | --- |
| J001 · R1 | A new booking design covers cancellation and refunds. | The two authors prepare their descriptions. | Both use the same agreed requirement revisions and independently describe what the customer sees. The second author receives only those requirements and public domain facts. |
| J002 · R1, R4 | The proposed second author wrote the refund implementation, helped draft the primary description or saw suggested tests. | Their contribution is offered as independent evidence. | The affected design stays pending until an eligible author completes an independent interpretation. |
| J003 · R1 | The primary author has finished while the second author is still working. | Someone requests a comparison. | Comparison waits until both original descriptions are recorded. Subsequent corrections leave both originals available. |
| J004 · R2, R3 | One author describes cancellation confirmation alone and the other describes refund timing alone. | The descriptions are compared. | Both omissions are identified. The reconciliation records which sources support each outcome, the decision and reason, and the scenarios affected. |
| J005 · R2, R3 | The agreed rule permits cancellation up to and including noon, and the authors disagree about a request received exactly at noon. | The difference is reconciled. | The specification states that the request succeeds and records the inclusive deadline as the reason. |
| J006 · R2, R3 | Both authors assume an email receipt and both overlook a required on-screen confirmation. | Their descriptions are checked against the requirements. | The missing confirmation and unsupported email assumption are both identified. Agreement between authors alone cannot establish the email requirement. |
| J007 · R3, R4 | The requirements leave the refund amount for a partly used booking unspecified. | The authors propose different amounts. | The affected behaviour remains visibly undecided until an authorised owner settles it. The resulting decision is linked to both proposals and the affected scenarios. |
| J008 · R3, R4 | All material differences are settled. | The user is asked to agree. | They receive one readable specification with observable outcomes and one matching plan. Both original descriptions remain available as evidence. |
| J009 · R4 | The user unambiguously accepts the presented specification and plan but gives no implementation instruction. | That acceptance is recorded. | The design is agreed and implementation still awaits permission. |
| J010 · R1, R4 | The user previously agreed to cancellation and refund behaviour. | A materially revised refund requirement changes the expected payment amount. | The affected work returns to independent interpretation and reconciliation against the new revision. Unaffected agreements and earlier evidence remain intact. |

### Decisions after the second comparison

The second author saw P1–P6 only after giving J001–J010. The comparison added seven adverse challenges. These are identified below so later suggestions remain distinguishable from the initial observations.

| Inputs | Decision | Basis and result |
| --- | --- | --- |
| P1, P6, J001–J003, J010 | Keep both originals and verify eligibility. Also reject different rule revisions and indirect disclosure through a plan. | REC-01, REC-02, REC-06 · 048–050, 057, 073 |
| P2, J004 | Combine complementary checks. Keeping the customer’s identity alone would allow duplicates. | REC-03 · 051 and 061 |
| P3, J006 | Challenge shared omissions and unsupported promises. Include restart where required. Ask when the consequence is unspecified. | REC-03 · 052 and 061 |
| P4, J005, J007 | Use the inclusive deadline directly. Retain the refund question for the authorised owner. Reject a dismissal without a recorded reason. | REC-04 · 053–054, 085 |
| P5, J008, J009 | Reject a stale plan. Keep review, implicit agreement, the authority to act and the scope recovered after restart distinct. | REC-05, BDD-06 · 005, 055–056, 086 |
| P6, J002, J010 | Reopen changed scope. A previous agreement retrieved after restart remains evidence for its own revision only. | REC-06, BDD-07 · 007, 050, 057, 086 |

## What remains open

- Draft 4 supersedes Draft 3. No implementation permission is recorded here.
- The booking and reminder rules are sample policies. The responsible domain owner settles missing policy. The person approving the design can have a different role. Ambiguous authority leaves work pending.
- The author records and comparisons document this design exercise. The reliability of client isolation, author evidence and the practical exceptions for unit tests still require the D13 investigation. A missing independent specification holds the affected design under REC-02 and REC-06.
- The first-use journey, reader comprehension, actual test results and recovery behaviour need implementation and observation. See [U16](../../../.agents/implementation-plans/active/010-praxis-v2.md#reconcile-a-design-before-work-begins) for the repeatable exercise.

[001]: ../../Praxis-v2-Behaviour.feature.md#example-001--a-bookstore-owner-sees-what-a-customer-will-pay
[002]: ../../Praxis-v2-Behaviour.feature.md#example-002--resolve-an-ambiguity-before-presenting-it-as-a-promise
[003]: ../../Praxis-v2-Behaviour.feature.md#example-003--a-design-review-finds-an-uncovered-outcome
[004]: ../../Praxis-v2-Behaviour.feature.md#example-004--a-later-agreement-survives-archival-of-the-earlier-plan
[005]: ../../Praxis-v2-Behaviour.feature.md#scenario-outline-005--interpret-the-owners-response-in-context
[006]: ../../Praxis-v2-Behaviour.feature.md#example-006--silence-is-not-a-decision
[007]: ../../Praxis-v2-Behaviour.feature.md#example-007--the-owner-sees-what-a-change-of-discount-would-mean
[008]: ../../Praxis-v2-Behaviour.feature.md#example-008--two-proposals-are-still-on-the-table
[009]: ../../Praxis-v2-Behaviour.feature.md#example-009--a-change-to-the-delivery-method-can-also-require-a-new-decision
[010]: ../../Praxis-v2-Behaviour.feature.md#example-010--the-checkout-example-is-ready-to-read-but-cannot-run-yet
[011]: ../../Praxis-v2-Behaviour.feature.md#example-011--a-flat-discount-passes-one-example-but-violates-the-rule
[012]: ../../Praxis-v2-Behaviour.feature.md#example-012--show-that-the-same-example-catches-the-defect-and-verifies-its-repair
[013]: ../../Praxis-v2-Behaviour.feature.md#example-013--preserve-working-behaviour-during-an-internal-redesign
[014]: ../../Praxis-v2-Behaviour.feature.md#example-014--a-missing-observation-cannot-be-replaced-by-a-passing-substitute
[015]: ../../Praxis-v2-Behaviour.feature.md#example-015--start-with-a-business-problem
[016]: ../../Praxis-v2-Behaviour.feature.md#example-016--a-small-correction-stays-small
[017]: ../../Praxis-v2-Behaviour.feature.md#example-017--change-how-much-explanation-i-receive
[018]: ../../Praxis-v2-Behaviour.feature.md#example-018--resume-after-an-interruption
[019]: ../../Praxis-v2-Behaviour.feature.md#example-019--an-idea-remains-open-until-someone-decides
[020]: ../../Praxis-v2-Behaviour.feature.md#example-020--someone-else-corrected-the-wording
[021]: ../../Praxis-v2-Behaviour.feature.md#example-021--continue-without-the-original-assistant
[022]: ../../Praxis-v2-Behaviour.feature.md#example-022--recover-a-decision-that-changed
[023]: ../../Praxis-v2-Behaviour.feature.md#example-023--keep-private-details-out-of-shared-knowledge
[024]: ../../Praxis-v2-Behaviour.feature.md#example-024--the-default-review-still-catches-a-broken-promise
[025]: ../../Praxis-v2-Behaviour.feature.md#example-025--each-project-retains-its-own-principles
[026]: ../../Praxis-v2-Behaviour.feature.md#example-026--seek-a-second-opinion-on-a-working-transfer-queue
[027]: ../../Praxis-v2-Behaviour.feature.md#example-027--part-of-an-earlier-review-no-longer-applies
[028]: ../../Praxis-v2-Behaviour.feature.md#example-028--compare-first-and-decide-later
[029]: ../../Praxis-v2-Behaviour.feature.md#example-029--restore-a-previous-choice-without-undoing-later-work
[030]: ../../Praxis-v2-Behaviour.feature.md#example-030--ask-about-several-jobs-sharing-one-destination
[031]: ../../Praxis-v2-Behaviour.feature.md#example-031--a-separate-client-team-keeps-its-release-authority
[032]: ../../Praxis-v2-Behaviour.feature.md#scenario-outline-032--did-b-finish-while-a-was-blocked
[033]: ../../Praxis-v2-Behaviour.feature.md#example-033--a-result-disappears
[034]: ../../Praxis-v2-Behaviour.feature.md#example-034--follow-a-release-hold-to-the-next-useful-action
[035]: ../../Praxis-v2-Behaviour.feature.md#example-035--a-late-answer-from-project-a-must-not-affect-project-b
[036]: ../../Praxis-v2-Behaviour.feature.md#example-036--approval-applied-to-a-different-change
[037]: ../../Praxis-v2-Behaviour.feature.md#example-037--the-deployment-result-is-unknown
[038]: ../../Praxis-v2-Behaviour.feature.md#example-038--reverse-an-upgrade-without-losing-engineering-knowledge
[039]: ../../Praxis-v2-Behaviour.feature.md#example-039--the-developer-takes-a-different-role
[040]: ../../Praxis-v2-Behaviour.feature.md#example-040--a-developer-wrote-only-one-part-of-checkout
[041]: ../../Praxis-v2-Behaviour.feature.md#example-041--reviewing-a-test-does-not-change-who-wrote-it
[042]: ../../Praxis-v2-Behaviour.feature.md#example-042--no-independent-test-author-is-available
[043]: ../../Praxis-v2-Behaviour.feature.md#example-043--the-test-author-forms-a-separate-view
[044]: ../../Praxis-v2-Behaviour.feature.md#example-044--returning-to-the-basket-changes-the-price-twice
[045]: ../../Praxis-v2-Behaviour.feature.md#example-045--a-small-pricing-rule-can-be-tested-independently
[046]: ../../Praxis-v2-Behaviour.feature.md#example-046--an-unexpected-charge-is-disputed
[047]: ../../Praxis-v2-Behaviour.feature.md#example-047--the-test-author-helps-repair-checkout
[056]: ../../Praxis-v2-Behaviour.feature.md#example-056--the-user-reviews-one-result
[058]: ../../Praxis-v2-Behaviour.feature.md#example-058--establish-the-original-deadline
[059]: ../../Praxis-v2-Behaviour.feature.md#example-059--agree-a-later-deadline-without-starting-work
[060]: ../../Praxis-v2-Behaviour.feature.md#example-060--a-success-message-can-hide-a-delivery
[061]: ../../Praxis-v2-Behaviour.feature.md#scenario-outline-061--count-deliveries-separately-for-each-customer
[062]: ../../Praxis-v2-Behaviour.feature.md#example-062--keep-a-correction-within-the-users-instructions
[063]: ../../Praxis-v2-Behaviour.feature.md#example-063--an-unresolved-finding-drops-out-of-a-summary
[064]: ../../Praxis-v2-Behaviour.feature.md#example-064--a-small-correction-still-needs-a-broad-test
[065]: ../../Praxis-v2-Behaviour.feature.md#example-065--accept-a-corrected-import-safely
[066]: ../../Praxis-v2-Behaviour.feature.md#example-066--a-save-stops-halfway
[067]: ../../Praxis-v2-Behaviour.feature.md#example-067--recovery-must-respect-a-later-edit
[068]: ../../Praxis-v2-Behaviour.feature.md#example-068--a-new-maintainer-wants-to-remove-a-safeguard
[069]: ../../Praxis-v2-Behaviour.feature.md#example-069--a-measurable-promise-has-a-boundary
[070]: ../../Praxis-v2-Behaviour.feature.md#example-070--checkout-never-starts
[071]: ../../Praxis-v2-Behaviour.feature.md#example-071--the-price-is-already-right
[072]: ../../Praxis-v2-Behaviour.feature.md#example-072--correct-a-test-that-read-the-wrong-receipt
[073]: ../../Praxis-v2-Behaviour.feature.md#example-073--suggested-answers-arrived-before-the-test-was-written
[074]: ../../Praxis-v2-Behaviour.feature.md#example-074--a-quotation-and-a-charge-disagree
[075]: ../../Praxis-v2-Behaviour.feature.md#example-075--a-choice-must-explain-its-advice
[076]: ../../Praxis-v2-Behaviour.feature.md#example-076--an-assessment-counts-only-what-was-inspected
[077]: ../../Praxis-v2-Behaviour.feature.md#example-077--ask-for-a-plan-without-adopting-a-change
[078]: ../../Praxis-v2-Behaviour.feature.md#example-078--the-project-changes-after-a-switch-was-approved
[079]: ../../Praxis-v2-Behaviour.feature.md#example-079--an-approved-switch-is-interrupted
[080]: ../../Praxis-v2-Behaviour.feature.md#example-080--skipped-checks-have-different-consequences
[081]: ../../Praxis-v2-Behaviour.feature.md#example-081--every-task-is-ticked-and-the-release-still-has-to-wait
[082]: ../../Praxis-v2-Behaviour.feature.md#example-082--inspect-the-evidence-without-a-mouse
[083]: ../../Praxis-v2-Behaviour.feature.md#example-083--personal-acceptance-and-deployment-are-separate
[084]: ../../Praxis-v2-Behaviour.feature.md#example-084--the-expected-version-runs-but-breaks-its-promise
[085]: ../../Praxis-v2-Behaviour.feature.md#example-085--approval-comes-from-the-wrong-person
[086]: ../../Praxis-v2-Behaviour.feature.md#example-086--a-limited-go-ahead-stays-limited-after-a-restart
[087]: ../../Praxis-v2-Behaviour.feature.md#example-087--follow-one-idea-all-the-way-through
[I001]: Independent-Behaviour.feature.md#example-i001--work-from-an-idea-with-no-existing-project
[I002]: Independent-Behaviour.feature.md#example-i002--find-the-question-that-would-change-the-design
[I003]: Independent-Behaviour.feature.md#example-i003--return-to-discovery-without-starting-over
[I004]: Independent-Behaviour.feature.md#example-i004--honour-the-limits-of-one-grant-across-checkpoints
[I005]: Independent-Behaviour.feature.md#example-i005--recover-a-half-finished-stage-in-another-client
[I006]: Independent-Behaviour.feature.md#example-i006--refuse-an-accidental-new-target
[I007]: Independent-Behaviour.feature.md#example-i007--spend-effort-where-failure-matters
[I008]: Independent-Behaviour.feature.md#example-i008--limit-the-record-to-the-requested-topic
[I009]: Independent-Behaviour.feature.md#example-i009--keep-guesses-disagreements-and-decisions-apart
[I010]: Independent-Behaviour.feature.md#example-i010--correct-the-author-before-changing-the-project
[I011]: Independent-Behaviour.feature.md#example-i011--take-the-explanation-to-another-machine
[I012]: Independent-Behaviour.feature.md#example-i012--select-discussions-by-scope-not-by-coincidence
[I013]: Independent-Behaviour.feature.md#example-i013--distinguish-a-reversal-from-a-newer-suggestion
[I014]: Independent-Behaviour.feature.md#example-i014--redact-and-preview-before-sharing
[I015]: Independent-Behaviour.feature.md#example-i015--inherit-a-conflict-and-challenge-a-deletion
[I016]: Independent-Behaviour.feature.md#example-i016--ask-the-owner-about-an-apparent-contradiction
[I017]: Independent-Behaviour.feature.md#example-i017--make-a-quality-promise-falsifiable
[I018]: Independent-Behaviour.feature.md#example-i018--review-changes-without-erasing-a-predecessor
[I019]: Independent-Behaviour.feature.md#example-i019--reconcile-the-three-versions-of-done
[I020]: Independent-Behaviour.feature.md#example-i020--walk-the-evidence-in-either-direction
[I021]: Independent-Behaviour.feature.md#example-i021--reject-a-convincing-link-to-the-wrong-example
[I022]: Independent-Behaviour.feature.md#example-i022--let-the-customer-predict-the-bill
[I023]: Independent-Behaviour.feature.md#example-i023--inspect-the-matching-work-before-checkout-changes
[I024]: Independent-Behaviour.feature.md#example-i024--separate-agreement-from-the-right-to-act
[I025]: Independent-Behaviour.feature.md#example-i025--avoid-guessing-what-yes-covered
[I026]: Independent-Behaviour.feature.md#example-i026--a-changed-promise-invalidates-a-decision-only-where-it-matters
[I027]: Independent-Behaviour.feature.md#example-i027--detect-a-material-plan-only-change
[I028]: Independent-Behaviour.feature.md#example-i028--derive-the-adverse-case-independently
[I029]: Independent-Behaviour.feature.md#example-i029--return-to-the-basket
[I030]: Independent-Behaviour.feature.md#example-i030--check-everyone-who-wrote-the-exercised-path
[I031]: Independent-Behaviour.feature.md#example-i031--classify-proof-by-what-it-establishes
[I032]: Independent-Behaviour.feature.md#example-i032--keep-an-inconvenient-failure
[I033]: Independent-Behaviour.feature.md#example-i033--recheck-roles-after-collaboration
[I034]: Independent-Behaviour.feature.md#example-i034--no-eligible-author-is-available
[I035]: Independent-Behaviour.feature.md#example-i035--distinguish-readiness-from-execution
[I036]: Independent-Behaviour.feature.md#example-i036--prove-that-the-fix-changed-the-charge
[I037]: Independent-Behaviour.feature.md#example-i037--handle-an-unexpectedly-green-first-run
[I038]: Independent-Behaviour.feature.md#example-i038--prove-preservation-during-reorganisation
[I039]: Independent-Behaviour.feature.md#example-i039--distinguish-repeated-knowledge-from-similar-code
[I040]: Independent-Behaviour.feature.md#example-i040--measure-the-claimed-benefit
[I041]: Independent-Behaviour.feature.md#example-i041--establish-the-first-cut-off
[I042]: Independent-Behaviour.feature.md#example-i042--reject-the-extension-once
[I043]: Independent-Behaviour.feature.md#example-i043--fail-two-different-implementations-for-the-right-reasons
[I044]: Independent-Behaviour.feature.md#example-i044--challenge-a-design-that-stops-at-the-screen
[I045]: Independent-Behaviour.feature.md#example-i045--observe-both-sides-of-final-permission
[I046]: Independent-Behaviour.feature.md#example-i046--leave-a-useful-checkpoint-for-a-successor
[I047]: Independent-Behaviour.feature.md#example-i047--keep-a-missing-finding-open
[I048]: Independent-Behaviour.feature.md#example-i048--choose-testing-separately-from-review
[I049]: Independent-Behaviour.feature.md#example-i049--decline-borrowed-approval
[I050]: Independent-Behaviour.feature.md#example-i050--package-a-candidate-without-releasing-it
[I051]: Independent-Behaviour.feature.md#example-i051--confirm-what-is-running
[I052]: Independent-Behaviour.feature.md#example-i052--detect-a-broken-deployment
[I053]: Independent-Behaviour.feature.md#example-i053--lose-contact-during-delivery
[I054]: Independent-Behaviour.feature.md#example-i054--keep-the-existing-default
[I055]: Independent-Behaviour.feature.md#example-i055--apply-the-same-admission-criteria
[I056]: Independent-Behaviour.feature.md#example-i056--teach-with-three-contrasting-designs
[I057]: Independent-Behaviour.feature.md#example-i057--use-the-adopted-principles-throughout-a-change
[I058]: Independent-Behaviour.feature.md#example-i058--explain-who-should-decide
[I059]: Independent-Behaviour.feature.md#example-i059--remove-speculation-while-preserving-intent
[I060]: Independent-Behaviour.feature.md#example-i060--account-for-the-functional-design-trial
[I061]: Independent-Behaviour.feature.md#example-i061--keep-binding-obligations-across-selections
[I062]: Independent-Behaviour.feature.md#example-i062--surface-a-broken-selection-before-use
[I063]: Independent-Behaviour.feature.md#example-i063--compare-a-working-scheduler-without-adopting-anything
[I064]: Independent-Behaviour.feature.md#example-i064--reuse-the-part-of-a-prior-assessment-that-still-applies
[I065]: Independent-Behaviour.feature.md#example-i065--compare-the-same-concern-side-by-side
[I066]: Independent-Behaviour.feature.md#example-i066--ask-why-the-advice-would-change
[I067]: Independent-Behaviour.feature.md#example-i067--count-one-broken-promise-once
[I068]: Independent-Behaviour.feature.md#example-i068--inspect-the-denominator
[I069]: Independent-Behaviour.feature.md#example-i069--decline-plan-and-then-adopt-for-future-work
[I070]: Independent-Behaviour.feature.md#example-i070--detect-a-stale-switch-even-if-the-name-matches
[I071]: Independent-Behaviour.feature.md#example-i071--recover-the-choice-without-undoing-source-edits
[I072]: Independent-Behaviour.feature.md#example-i072--keep-the-work-on-a-separate-grant
[I073]: Independent-Behaviour.feature.md#example-i073--add-a-second-simultaneous-job-in-theory
[I074]: Independent-Behaviour.feature.md#example-i074--specify-decisive-observations-without-guessing-the-policy
[I075]: Independent-Behaviour.feature.md#example-i075--disprove-an-inference-from-two-successful-transfers
[I076]: Independent-Behaviour.feature.md#example-i076--reverse-the-investigation
[I077]: Independent-Behaviour.feature.md#example-i077--respect-separate-release-owners
[I078]: Independent-Behaviour.feature.md#example-i078--refresh-a-result-while-the-plan-stays-open
[I079]: Independent-Behaviour.feature.md#example-i079--resist-the-appeal-of-a-completed-checklist
[I080]: Independent-Behaviour.feature.md#example-i080--distinguish-an-optional-skip-from-a-required-one
[I081]: Independent-Behaviour.feature.md#example-i081--separate-a-mechanical-match-from-engineering-judgement
[I082]: Independent-Behaviour.feature.md#example-i082--withdraw-stale-reassurance
[I083]: Independent-Behaviour.feature.md#example-i083--inspect-an-unfamiliar-project-safely
[I084]: Independent-Behaviour.feature.md#example-i084--follow-a-blocker-and-return
[I085]: Independent-Behaviour.feature.md#example-i085--inspect-without-approving
[I086]: Independent-Behaviour.feature.md#example-i086--finish-loading-the-wrong-project-last
[I087]: Independent-Behaviour.feature.md#example-i087--work-without-a-mouse-or-colour
[I088]: Independent-Behaviour.feature.md#example-i088--bring-one-question-into-the-chosen-client
[I089]: Independent-Behaviour.feature.md#example-i089--upgrade-only-what-the-maintainer-selected
[I090]: Independent-Behaviour.feature.md#example-i090--release-one-thing-at-a-time
[I091]: Independent-Behaviour.feature.md#example-i091--interrupt-publication-between-related-records
[I092]: Independent-Behaviour.feature.md#example-i092--continue-without-optional-integrations
