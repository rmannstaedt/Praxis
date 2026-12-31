# Praxis v2 · Comparing the two behaviour specifications

**31 December 2026 · Independent specification comparison · Historical review**

> This comparison predates [reconciliation](Reconciliation.md). Its Draft 2 and requirements links point to the archived inputs. The [current specification](../../Praxis-v2-Behaviour.feature.md) incorporates the decisions recorded afterwards.

[System requirements](draft-2/Praxis-v2-Requirements.md) · [Draft 2](draft-2/Praxis-v2-Behaviour.feature.md) · [Independent specification](Independent-Behaviour.feature.md) · [Ranked findings](#ranked-findings) · [Review notes](#review-notes) · [All 75 requirements](#requirement-index)

**Independent author’s recommendation.** Keep Draft 2 as the owner’s reading path. Add the decisive examples below before relying on it for acceptance. The independent set is a source of challenges and controls. It also contains assumptions that need correcting.

I wrote and checked the independent set from the 31 December 2026 requirements before reading Draft 2. I then compared the stated situations, actions and expected results in both documents against those requirements. [D001] through [D047] refer to Draft 2, including the response table at [D005]. [I001] through [I092] refer to the frozen independent set. Its references reach all 75 IDs. A reference indicates intent. An example earns its place by distinguishing outcomes that matter. Neither document establishes that the product works.

## Ranked findings

The order reflects the potential consequences of accepting the wrong behaviour.

### 1. Check which customer received a reminder after cancellation

**[BDD-03], [TDD-01], [TDD-02], [ENG-01], [REQ-04], [IMP-02]** · [D015], [D017], [D018], [D024] ↔ [I041]–[I046]

Draft 2 asks the right question and catches a broken guarantee in review. A team could pass those examples with a worker that always refuses cancellation after claim. The independent sequence changes the agreement, rejects the first proposal, catches the old response and the misleading screen repair, and counts actual sends per reminder across restart. Keep those observations. If A was cancelled in time and B was cancelled too late, one send is the expected total. Sending A alone produces that same total and breaks both promises.

Tighten [I045] first. It assumes cancellation succeeds in the action. Start with a claimed reminder for which final permission is withheld. Request cancellation and **require confirmation**. Resume, then repeat with a restart. Require zero sends for that reminder. In a separate normal delivery, grant permission first and require “Too late” and exactly one send. A worker that always refuses must fail even if it never reports false success.

### 2. Preserve the difference between a promise, a signed design and permission

**[BDD-06], [BDD-07], [FLOW-04], [FLOW-05], [REQ-04]** · [D004]–[D009], [D018] ↔ [I004]–[I006], [I024]–[I027], [I042]

[D005] is the stronger owner exercise. It distinguishes “stage one only”, agreement with a hold, a request for information and praise for the plan alone. Retain the table. Add [I024]’s recorded decision with both revisions, scope, user and source, [I025]’s unauthorised speaker, and [I005]’s external edit before resumption.

**Correct my [I042].** Its last sentence makes accepting an extended customer rule sound conditional on permission to correct the product. [D004] gets the chronology right. The owner can agree revision 2 today while revision 1 runs, the revised pair awaits review and implementation remains unauthorised. Show each state independently. Also retain [I026]’s continuation of unrelated authorised work.

### 3. Exercise writes that succeed, fail halfway or land in the wrong project

**[DEC-03], [HIST-01], [HIST-03], [SAFE-01], [SAFE-02]** · [D020]–[D023], [D035], [D038] ↔ [I008]–[I015], [I089]–[I092]

[D022] and [D023] make selection and cancellation easy to understand. An importer that discloses a private address **only when the user accepts** would pass both. Carry [I014] through correction, exclusion, acceptance and a second identical import. Inspect the shared result for private material, instructions acted upon and duplicate entries. Keep the distinction between native access and supplied extracts.

A second risk is publishing a revised requirement but leaving the old examples current. Use [I091] to interrupt between writes, make an external correction, reopen both projects and inspect what persisted before recovery. [D038]’s rollback is valuable but exercises a different failure.

### 4. Separate absence of proof from a failed observation

**[PROG-01], [PROG-02], [PROG-03], [PROG-04], [VIEW-04], [IMP-04]** · [D030], [D032]–[D034] ↔ [I073]–[I075], [I078]–[I083], [I088]

[D032] says both transfers finished **after** access returned, then asks for the relative timing. That already establishes the order of completion. It says little about earlier partial progress. [I075] also stops short of an explicit verdict on a known late finish. State the sample criterion as *B completes while A is blocked* and split it three ways.

| Evidence | Expected judgement |
| --- | --- |
| Two successes, no ordering information | Unknown. Ask for the missing order. |
| B finishes only after access returns | This run fails the completion criterion. The cause remains open. |
| B finishes during the outage and A finishes after restoration | Both observations pass for the tested scope. |

Keep [D034]’s route from the hold to a client request. Add [I088]’s return trip. Check that the refreshed Manager, client and machine-readable result agree, even when a required exercise was skipped and all tasks were checked off.

### 5. Carry unresolved work through review and delivery

**[ENG-03], [ENG-04], [ENG-05], [FLOW-04], [PROG-05]** · [D018], [D036]–[D038] ↔ [I046]–[I053]

[D036] rejects approval of a different proposal. [D037] gives an excellent unknown-deployment case. Add the reviewer who merely simulates acceptance, the Focused correction requiring a full test suite and the third unresolved finding that vanished from a later summary. A retry alone cannot expand review. Verify dependent work stays blocked while unrelated work continues.

Demonstrate the candidate awaiting human acceptance, then separately authorise a disposable deployment. A correct version sending a cancelled reminder is an observed failure. Record recovery and verify what runs afterwards. Preserve [D037]’s explicit identification of who may inspect an unreachable target, which [I053] omits.

### 6. Challenge a switch as thoroughly as a comparison

**[DES-05], [DES-06], [DES-07], [DES-09], [DES-10], [DES-12], [CMP-02], [CMP-03]** · [D024]–[D029] ↔ [I054]–[I072]

Keep [D026]’s useful question about a working queue and [D027]’s partial reuse. Extend them with one concern shown under all three approaches on the same revision, one inaccessible adapter and the same cancellation defect under each choice. Include Simple Design and identify the actual limits of the Functional Design trial.

[D028]’s unchanged source could conceal a changed selection. Inspect the choice, permissions and plans after declining. After approval, edit the project before applying the switch. In another trial, interrupt the approved switch. [I068] adds an important denominator check. Four examined components plus two plans never amount to six examined components. **Fix [I071]’s order** so explicit approval clearly precedes the interrupted switch.

## What to retain and what both still miss

- **Customer comprehension** — Combine [D001]–[D003] with [I021]–[I023]. Start with the bookseller predicting the prices without the plan. Then show the pair and trace the full-price purchase to its check. A link to yesterday’s check should expose a gap even when it opens successfully. Keep [I017]’s measurable quality boundary as a separate sample under [REQ-02] and [BDD-03].
- **Independent authorship** — Keep the focused challenges in [D039]–[D047]. [I028]–[I034] add the unknown business rule, unchanged full-price control, authorship of revisions and reasons for local helper checks. Both need an adverse trial where an otherwise eligible author has already seen suggested answers before choosing cases. Preserve any useful execution result, disclose the exposure and leave the blind derivation unproven under [ADV-02] and [ADV-05]. Also exercise a genuine test fault under [ADV-04]. Have an eligible author correct a misread receipt, retain the original failure and reason, then rerun without changing the owner’s price.
- **A real first use** — [D015]–[D018] and [I001]–[I006] describe portions of [FLOW-06]. My suggested route jumps from an empty project to an existing worker. Run one bounded project continuously from the idea through delivery, interruption and recovery. Keep the existing-worker variant separate. Verify that a newcomer can explain what changed and why work resumed there.
- **Avoid inferring a decision or a result** — [D019]’s open choices are safer than [I009]’s automatic “disputed” label for two suggestions. Require evidence of disagreement under [DEC-02]. [I019] should supply an observed conflicting send or leave the worker outcome unverified under [REQ-04]. A changed message alone cannot establish the send.

## Remaining decisions

One scope question is worth making explicit for the owner. In [D005], does “Go ahead with stage one” record agreement to the pair for stage one alone or to the whole design with execution limited to stage one? [I024] does not resolve that distinction. Either reading leaves later execution unauthorised. Show the recorded scope before anyone resumes.

Before acceptance, settle what evidence is sufficient to verify independent authorship and what weight to give each source when records conflict. Agree which client facilities and display scales can actually be supported, what performance is acceptable, and where delivery authority ends for each target. The requirements leave those choices open. An extract-only demonstration cannot establish native history access.

**Recommended first revision.** Keep the short owner route, repair the timing example, add the changed cancellation promise and include the accepted-import and interrupted-write trials. Use the other challenges as focused follow-up examples. Preserve the independent original for comparison.

## Review notes

The coordinator checked the independent findings against the three documents and added the links and index. The test author received the requirements alone for the first pass, saved the independent file and only then read Draft 2. The requirements themselves include worked examples and references to Draft 2. Shared examples therefore carry less weight than a new way to expose an error.

| Check | Draft 2 | Independent |
| --- | --- | --- |
| Rules | 10 | 15 |
| Numbered examples | 47 | 92 |
| Cases recognised by the Gherkin parser | 51, including five responses in [D005] | 92 |

Both files retain their original wording. These checks cover how the documents read and parse. Some independent examples describe several trials in prose. Each alternative still needs its own observation before anyone can report it passed.

**Three points to reconcile before the next draft**

- **Permission for one stage.** The independent author had no access to the plan. [Stage S04](../../../.agents/implementation-plans/active/010-praxis-v2.md#s04--start-continue-and-correct-work-through-one-entry-point) already limits agreement to the scope the user named. Reflect that proposed rule in [D005] by recording which part of the design the user accepts as well as which work may begin. A user who approves the whole design and authorises only stage one has made a different decision from someone who accepts only stage one.

- **Open choices and disagreement.** [DEC-02] keeps unanswered proposals open. [HIST-02] explicitly keeps contradictory suggestions disputed. [I009] needs to say whether the seven-day and ten-day suggestions are incompatible claims about the existing rule or options for a future decision. In either case the user has yet to confirm an answer.
- **Unavailable test author.** [ADV-05] requires Praxis to show the gap and affected work. [I034] goes further by holding the change. [Plan 010, decision D13](../../../.agents/implementation-plans/active/010-praxis-v2.md#decisions-before-dependent-work) proposes that default. Keep it visible for a decision before treating it as agreed policy.

## Requirement index

This index was added by the coordinator after the independent comparison. The first column links to the relevant section of the [requirements](draft-2/Praxis-v2-Requirements.md). The questions are prompts for the reader. Compare the expected effects in each example to see whether it answers the question.

Draft 2 references retain the assignments from the then-current [Plan 010](../../../.agents/implementation-plans/active/010-praxis-v2.md#index-of-behaviour-examples). The linked plan now covers the reconciled design. Independent references come from the author’s labels under each example. Both sources reference every requirement. A reference can cover only part of a rule, and a useful example may appear under another rule. Use the links to inspect the examples before judging coverage.

[From idea to agreement](#from-idea-to-agreement) · [Design, proof and authorship](#design-proof-and-authorship) · [Engineering and design principles](#engineering-and-design-principles) · [Consequences, progress and Manager](#consequences-progress-and-manager) · [Discussion history and project safety](#discussion-history-and-project-safety)

### From idea to agreement

| Requirement | Question to try | Draft 2 | Independent |
| --- | --- | --- | --- |
| [FLOW-01] | Can a newcomer start in either client and an expert still use a specialist directly? | [D015] | [I001], [I002], [I005], [I016] |
| [FLOW-02] | What changes when a spelling correction becomes a change to stored data? | [D016] | [I002], [I007], [I034] |
| [FLOW-03] | Does shortening the explanation leave the obligations intact? | [D017] | [I001], [I003], [I041], [I057], [I066] |
| [FLOW-04] | When permission ends at stage three, what stops stage four? | [D005], [D017] | [I004], [I006], [I008], [I024], [I025], [I027], [I050], [I053], [I088] |
| [FLOW-05] | What happens when someone edits a file between interruption and resumption? | [D007], [D018], [D042] | [I005], [I006], [I046] |
| [FLOW-06] | Can a user return to a single unanswered design question without starting over? | [D015] | [I001], [I002], [I003], [I007], [I041], [I052] |
| [DEC-01] | What gets recorded when only one of two discussions is in scope? | [D019] | [I008], [I009], [I011] |
| [DEC-02] | Can a maintainer distinguish the owner’s decision from a deduction based on a test? | [D019] | [I009], [I013] |
| [DEC-03] | Can approval from an old view overwrite a newer decision? | [D020] | [I008], [I010], [I085] |
| [DEC-04] | Can a colleague recover the decision after the framework is removed? | [D021] | [I011], [I089] |
| [DEC-05] | Will a new developer learn why a seemingly redundant check exists before removing it? | [D019] | [I009], [I015], [I076] |
| [REQ-01] | What happens when the code and a passing test disagree with the owner? | [D001] | [I002], [I015], [I016] |
| [REQ-02] | Can the owner recognise the difference between 94 and 95 timely replies out of 100? | [D001] | [I017] |
| [REQ-03] | Do a rename and a retirement preserve earlier evidence? | [D004] | [I018], [I026], [I042], [I085], [I091] |
| [REQ-04] | Can someone distinguish what is agreed, what is partly built and what is running? | [D004] | [I019], [I043], [I051] |
| [REQ-05] | Can an engineer trace a failed check back to a promise and find the missing work? | [D001] | [I020], [I021], [I044], [I084] |
| [REQ-06] | Can a maintainer recover the latest rule after two revisions and an archived plan? | [D004] | [I015], [I018], [I020] |

### Design, proof and authorship

| Requirement | Question to try | Draft 2 | Independent |
| --- | --- | --- | --- |
| [BDD-01] | What exactly does a design-only request produce in an established project? | [D001] | [I022], [I023] |
| [BDD-02] | Can a shop owner spot a wrong charge without reading the plan? | [D002], [D044] | [I022] |
| [BDD-03] | Could sending the wrong reminder still give the expected total number of sends? | [D002], [D003] | [I017], [I022], [I029], [I041], [I043], [I045], [I074] |
| [BDD-04] | What if the planned check exists but belongs to an older rule? | [D003], [D004] | [I020], [I021], [I023] |
| [BDD-05] | Can a failed checkout setup be distinguished from an incorrect price? | [D010] | [I031], [I035], [I036], [I045] |
| [BDD-06] | Did the user accept both documents, and exactly how much work may begin? | [D005], [D006], [D008] | [I024], [I025] |
| [BDD-07] | What happens to unrelated authorised work when a purchase rule changes? | [D007], [D008], [D009] | [I026], [I027], [I042] |
| [TDD-01] | If the first test passes, does anyone establish what it actually observed? | [D011], [D012] | [I035], [I036], [I037], [I040], [I041], [I043], [I045] |
| [TDD-02] | Can a developer make a failure disappear by changing the expected result? | [D011], [D014], [D044], [D046] | [I029], [I032], [I036], [I037], [I040], [I043] |
| [TDD-03] | Who checks the actual charge when automation can see only the displayed price? | [D013], [D014] | [I038], [I072] |
| [ADV-01] | Who supplied the expected outcomes for the integration test? | [D039], [D040], [D041], [D045] | [I028], [I030], [I031], [I038] |
| [ADV-02] | Did the independent author form a view before receiving the proposed solution? | [D043], [D044] | [I028], [I029] |
| [ADV-03] | Does a local check for a private helper leave the business rule independently covered? | [D045] | [I031] |
| [ADV-04] | What happens when the tester helps write the fix? | [D046], [D047] | [I032], [I033] |
| [ADV-05] | Can the team tell who wrote, ran and reviewed each test and what is still outstanding? | [D041], [D042], [D047] | [I028], [I030], [I033], [I034] |

### Engineering and design principles

| Requirement | Question to try | Draft 2 | Independent |
| --- | --- | --- | --- |
| [ENG-01] | Which part of the system can still prevent a send? | [D015] | [I001], [I002], [I003], [I044] |
| [ENG-02] | Could a plan that updates only the screen pass design review? | [D003] | [I021], [I023], [I044], [I046], [I072] |
| [ENG-03] | Does a third unresolved finding survive when a later summary lists only two repairs? | [D012], [D018] | [I004], [I045], [I046], [I047] |
| [ENG-04] | Can a Focused review still require the complete automated suite? | [D036], [D041] | [I034], [I048], [I049], [I061], [I082] |
| [ENG-05] | Is a failed deployment recorded as failed even when recovery succeeds? | [D037] | [I050], [I051], [I052], [I053] |
| [ENG-06] | Does the proposed improvement fix conflicting prices without losing necessary checks? | [D013] | [I039], [I040], [I059] |
| [DES-01] | Does the default module challenge both a lost guarantee and needless complexity? | [D024] | [I039], [I054], [I056], [I061] |
| [DES-02] | Can the same readiness checks reject an incomplete module before anyone uses it? | [D024] | [I055], [I060] |
| [DES-03] | Is there exactly one active choice for each project in both clients? | [D025] | [I054], [I057], [I069] |
| [DES-04] | Does the selected guidance apply when a developer goes straight to review? | [D025] | [I057], [I061] |
| [DES-05] | If guidance changes after approval, which decisions can still be relied upon? | [D025] | [I062], [I070] |
| [DES-06] | Which findings are broken promises and which are design preferences? | [D026] | [I055], [I056], [I058], [I059], [I060], [I061] |
| [DES-07] | Can someone compare choices and cancel without changing the project? | [D026] | [I063], [I067] |
| [DES-08] | Can the reader see what each judgement rests on and which evidence is missing? | [D026] | [I063], [I064], [I065], [I067] |
| [DES-09] | Do four examined components and one inaccessible component remain distinguishable? | [D028] | [I068], [I069] |
| [DES-10] | Does requesting a refactoring plan leave the active choice and code unchanged? | [D028] | [I068], [I069], [I071], [I072] |
| [DES-11] | Can an engineer identify the exact guidance behind an older decision? | [D029] | [I057], [I071], [I090] |
| [DES-12] | Does restoring a previous selection preserve a later repair? | [D029] | [I070], [I071] |
| [CMP-01] | Can a comparison be the entire task when no switch is intended? | [D028] | [I063] |
| [CMP-02] | Can an unchanged observation be reused without endorsing a changed retry rule? | [D027] | [I064] |
| [CMP-03] | Can two design approaches share a finding for different reasons? | [D026] | [I058], [I065], [I067] |
| [CMP-04] | What new evidence would change the recommendation? | [D026] | [I066], [I067] |

### Consequences, progress and Manager

| Requirement | Question to try | Draft 2 | Independent |
| --- | --- | --- | --- |
| [IMP-01] | Which decisions, documentation and clients could a change invalidate? | [D030] | [I042], [I073], [I074], [I076] |
| [IMP-02] | Can a code change be traced back to the promise it threatens and vice versa? | [D030] | [I042], [I075], [I076] |
| [IMP-03] | Which client combinations can still work without a coordinated release? | [D031] | [I077] |
| [IMP-04] | What can an engineer learn without commissioning a change? | [D030] | [I073], [I074], [I075] |
| [PROG-01] | Do two views of the same evidence agree and refresh after a requirement changes? | [D032] | [I078], [I088] |
| [PROG-02] | Can an empty test run or a skipped mandatory exercise appear successful? | [D032] | [I019], [I050], [I079], [I080] |
| [PROG-03] | Could eventual success hide a transfer that waited unnecessarily? | [D010], [D032] | [I047], [I049], [I075], [I079], [I081] |
| [PROG-04] | What remains supported if a newer rejection follows an earlier approval? | [D033] | [I078], [I081], [I082] |
| [PROG-05] | Could inspecting a report contact an external service or execute a command? | [D033] | [I048], [I080], [I083] |
| [VIEW-01] | Can the user follow a hold to its cause and return to the same selection? | [D034] | [I078], [I084] |
| [VIEW-02] | What happens when two clients try to confirm different wording? | [D035] | [I010], [I085] |
| [VIEW-03] | Can someone using only the keyboard navigate and cancel while a project loads? | [D035] | [I086], [I087] |
| [VIEW-04] | Can the user take a question to the coding client and see the answer on return? | [D034] | [I088] |

### Discussion history and project safety

| Requirement | Question to try | Draft 2 | Independent |
| --- | --- | --- | --- |
| [HIST-01] | What happens if an authorised discussion is truncated or unavailable? | [D022] | [I012], [I092] |
| [HIST-02] | Does a later suggestion override a decision made by the owner? | [D022] | [I013], [I014] |
| [HIST-03] | Does private material stay out of an accepted import as well as a cancelled one? | [D023] | [I014] |
| [HIST-04] | Can a new maintainer follow a reversal to a test that still assumes the old rule? | [D022] | [I013], [I015] |
| [SAFE-01] | Does changing the application release leave the framework and development pin alone? | [D038] | [I054], [I062], [I089], [I090] |
| [SAFE-02] | Can recovery after a partial save destroy someone else’s later edit? | [D020] | [I006], [I010], [I070], [I091] |
| [SAFE-03] | Can work continue after changing clients without Manager or conversation history? | [D021] | [I005], [I011], [I092] |
| [SAFE-04] | Does cancelling a large refresh leave a trustworthy result on reopening? | [D016] | [I007], [I012], [I077], [I083], [I086], [I092] |

[FLOW-01]: draft-2/Praxis-v2-Requirements.md#1-one-way-to-start-or-resume
[FLOW-02]: draft-2/Praxis-v2-Requirements.md#1-one-way-to-start-or-resume
[FLOW-03]: draft-2/Praxis-v2-Requirements.md#1-one-way-to-start-or-resume
[FLOW-04]: draft-2/Praxis-v2-Requirements.md#1-one-way-to-start-or-resume
[FLOW-05]: draft-2/Praxis-v2-Requirements.md#1-one-way-to-start-or-resume
[FLOW-06]: draft-2/Praxis-v2-Requirements.md#1-one-way-to-start-or-resume
[DEC-01]: draft-2/Praxis-v2-Requirements.md#2-capture-engineering-decisions-while-they-are-made
[DEC-02]: draft-2/Praxis-v2-Requirements.md#2-capture-engineering-decisions-while-they-are-made
[DEC-03]: draft-2/Praxis-v2-Requirements.md#2-capture-engineering-decisions-while-they-are-made
[DEC-04]: draft-2/Praxis-v2-Requirements.md#2-capture-engineering-decisions-while-they-are-made
[DEC-05]: draft-2/Praxis-v2-Requirements.md#2-capture-engineering-decisions-while-they-are-made
[REQ-01]: draft-2/Praxis-v2-Requirements.md#3-maintain-requirements-independently-of-delivery-plans
[REQ-02]: draft-2/Praxis-v2-Requirements.md#3-maintain-requirements-independently-of-delivery-plans
[REQ-03]: draft-2/Praxis-v2-Requirements.md#3-maintain-requirements-independently-of-delivery-plans
[REQ-04]: draft-2/Praxis-v2-Requirements.md#3-maintain-requirements-independently-of-delivery-plans
[REQ-05]: draft-2/Praxis-v2-Requirements.md#3-maintain-requirements-independently-of-delivery-plans
[REQ-06]: draft-2/Praxis-v2-Requirements.md#3-maintain-requirements-independently-of-delivery-plans
[BDD-01]: draft-2/Praxis-v2-Requirements.md#behaviour-and-approval-requirements
[BDD-02]: draft-2/Praxis-v2-Requirements.md#behaviour-and-approval-requirements
[BDD-03]: draft-2/Praxis-v2-Requirements.md#behaviour-and-approval-requirements
[BDD-04]: draft-2/Praxis-v2-Requirements.md#behaviour-and-approval-requirements
[BDD-05]: draft-2/Praxis-v2-Requirements.md#behaviour-and-approval-requirements
[BDD-06]: draft-2/Praxis-v2-Requirements.md#behaviour-and-approval-requirements
[BDD-07]: draft-2/Praxis-v2-Requirements.md#behaviour-and-approval-requirements
[TDD-01]: draft-2/Praxis-v2-Requirements.md#test-driven-design
[TDD-02]: draft-2/Praxis-v2-Requirements.md#test-driven-design
[TDD-03]: draft-2/Praxis-v2-Requirements.md#test-driven-design
[ADV-01]: draft-2/Praxis-v2-Requirements.md#independent-authorship-of-adverse-tests
[ADV-02]: draft-2/Praxis-v2-Requirements.md#independent-authorship-of-adverse-tests
[ADV-03]: draft-2/Praxis-v2-Requirements.md#independent-authorship-of-adverse-tests
[ADV-04]: draft-2/Praxis-v2-Requirements.md#independent-authorship-of-adverse-tests
[ADV-05]: draft-2/Praxis-v2-Requirements.md#independent-authorship-of-adverse-tests
[ENG-01]: draft-2/Praxis-v2-Requirements.md#4-design-implement-and-correct
[ENG-02]: draft-2/Praxis-v2-Requirements.md#4-design-implement-and-correct
[ENG-03]: draft-2/Praxis-v2-Requirements.md#4-design-implement-and-correct
[ENG-04]: draft-2/Praxis-v2-Requirements.md#4-design-implement-and-correct
[ENG-05]: draft-2/Praxis-v2-Requirements.md#4-design-implement-and-correct
[ENG-06]: draft-2/Praxis-v2-Requirements.md#4-design-implement-and-correct
[DES-01]: draft-2/Praxis-v2-Requirements.md#what-changes-with-the-selection
[DES-02]: draft-2/Praxis-v2-Requirements.md#what-changes-with-the-selection
[DES-03]: draft-2/Praxis-v2-Requirements.md#what-changes-with-the-selection
[DES-04]: draft-2/Praxis-v2-Requirements.md#what-changes-with-the-selection
[DES-05]: draft-2/Praxis-v2-Requirements.md#what-changes-with-the-selection
[DES-06]: draft-2/Praxis-v2-Requirements.md#what-changes-with-the-selection
[DES-09]: draft-2/Praxis-v2-Requirements.md#assessing-and-adopting-a-change
[DES-10]: draft-2/Praxis-v2-Requirements.md#assessing-and-adopting-a-change
[DES-11]: draft-2/Praxis-v2-Requirements.md#assessing-and-adopting-a-change
[DES-12]: draft-2/Praxis-v2-Requirements.md#assessing-and-adopting-a-change
[DES-07]: draft-2/Praxis-v2-Requirements.md#6-design-principle-comparison
[DES-08]: draft-2/Praxis-v2-Requirements.md#6-design-principle-comparison
[CMP-01]: draft-2/Praxis-v2-Requirements.md#6-design-principle-comparison
[CMP-02]: draft-2/Praxis-v2-Requirements.md#6-design-principle-comparison
[CMP-03]: draft-2/Praxis-v2-Requirements.md#6-design-principle-comparison
[CMP-04]: draft-2/Praxis-v2-Requirements.md#6-design-principle-comparison
[IMP-01]: draft-2/Praxis-v2-Requirements.md#7-find-the-consequences-of-a-change
[IMP-02]: draft-2/Praxis-v2-Requirements.md#7-find-the-consequences-of-a-change
[IMP-03]: draft-2/Praxis-v2-Requirements.md#7-find-the-consequences-of-a-change
[IMP-04]: draft-2/Praxis-v2-Requirements.md#7-find-the-consequences-of-a-change
[PROG-01]: draft-2/Praxis-v2-Requirements.md#8-check-progress-against-evidence
[PROG-02]: draft-2/Praxis-v2-Requirements.md#8-check-progress-against-evidence
[PROG-03]: draft-2/Praxis-v2-Requirements.md#8-check-progress-against-evidence
[PROG-04]: draft-2/Praxis-v2-Requirements.md#8-check-progress-against-evidence
[PROG-05]: draft-2/Praxis-v2-Requirements.md#8-check-progress-against-evidence
[VIEW-01]: draft-2/Praxis-v2-Requirements.md#9-make-the-evidence-visible-in-manager
[VIEW-02]: draft-2/Praxis-v2-Requirements.md#9-make-the-evidence-visible-in-manager
[VIEW-03]: draft-2/Praxis-v2-Requirements.md#9-make-the-evidence-visible-in-manager
[VIEW-04]: draft-2/Praxis-v2-Requirements.md#9-make-the-evidence-visible-in-manager
[HIST-01]: draft-2/Praxis-v2-Requirements.md#10-recover-knowledge-from-selected-discussions
[HIST-02]: draft-2/Praxis-v2-Requirements.md#10-recover-knowledge-from-selected-discussions
[HIST-03]: draft-2/Praxis-v2-Requirements.md#10-recover-knowledge-from-selected-discussions
[HIST-04]: draft-2/Praxis-v2-Requirements.md#10-recover-knowledge-from-selected-discussions
[SAFE-01]: draft-2/Praxis-v2-Requirements.md#11-conditions-that-apply-throughout
[SAFE-02]: draft-2/Praxis-v2-Requirements.md#11-conditions-that-apply-throughout
[SAFE-03]: draft-2/Praxis-v2-Requirements.md#11-conditions-that-apply-throughout
[SAFE-04]: draft-2/Praxis-v2-Requirements.md#11-conditions-that-apply-throughout
[D001]: draft-2/Praxis-v2-Behaviour.feature.md#example-001--a-bookstore-owner-sees-what-a-customer-will-pay
[D002]: draft-2/Praxis-v2-Behaviour.feature.md#example-002--resolve-an-ambiguity-before-presenting-it-as-a-promise
[D003]: draft-2/Praxis-v2-Behaviour.feature.md#example-003--a-design-review-finds-an-uncovered-outcome
[D004]: draft-2/Praxis-v2-Behaviour.feature.md#example-004--a-later-agreement-survives-archival-of-the-earlier-plan
[D005]: draft-2/Praxis-v2-Behaviour.feature.md#scenario-outline-005--interpret-the-owners-response-in-context
[D006]: draft-2/Praxis-v2-Behaviour.feature.md#example-006--silence-is-not-a-decision
[D007]: draft-2/Praxis-v2-Behaviour.feature.md#example-007--the-owner-sees-what-a-change-of-discount-would-mean
[D008]: draft-2/Praxis-v2-Behaviour.feature.md#example-008--two-proposals-are-still-on-the-table
[D009]: draft-2/Praxis-v2-Behaviour.feature.md#example-009--a-change-to-the-delivery-method-can-also-require-a-new-decision
[D010]: draft-2/Praxis-v2-Behaviour.feature.md#example-010--the-checkout-example-is-ready-to-read-but-cannot-run-yet
[D011]: draft-2/Praxis-v2-Behaviour.feature.md#example-011--a-flat-discount-passes-one-example-but-violates-the-rule
[D012]: draft-2/Praxis-v2-Behaviour.feature.md#example-012--show-that-the-same-example-catches-the-defect-and-verifies-its-repair
[D013]: draft-2/Praxis-v2-Behaviour.feature.md#example-013--preserve-working-behaviour-during-an-internal-redesign
[D014]: draft-2/Praxis-v2-Behaviour.feature.md#example-014--a-missing-observation-cannot-be-replaced-by-a-passing-substitute
[D015]: draft-2/Praxis-v2-Behaviour.feature.md#example-015--start-with-a-business-problem
[D016]: draft-2/Praxis-v2-Behaviour.feature.md#example-016--a-small-correction-stays-small
[D017]: draft-2/Praxis-v2-Behaviour.feature.md#example-017--change-how-much-explanation-i-receive
[D018]: draft-2/Praxis-v2-Behaviour.feature.md#example-018--resume-after-an-interruption
[D019]: draft-2/Praxis-v2-Behaviour.feature.md#example-019--an-idea-remains-open-until-someone-decides
[D020]: draft-2/Praxis-v2-Behaviour.feature.md#example-020--someone-else-corrected-the-wording
[D021]: draft-2/Praxis-v2-Behaviour.feature.md#example-021--continue-without-the-original-assistant
[D022]: draft-2/Praxis-v2-Behaviour.feature.md#example-022--recover-a-decision-that-changed
[D023]: draft-2/Praxis-v2-Behaviour.feature.md#example-023--keep-private-details-out-of-shared-knowledge
[D024]: draft-2/Praxis-v2-Behaviour.feature.md#example-024--the-default-review-still-catches-a-broken-promise
[D025]: draft-2/Praxis-v2-Behaviour.feature.md#example-025--each-project-retains-its-own-principles
[D026]: draft-2/Praxis-v2-Behaviour.feature.md#example-026--seek-a-second-opinion-on-a-working-transfer-queue
[D027]: draft-2/Praxis-v2-Behaviour.feature.md#example-027--part-of-an-earlier-review-no-longer-applies
[D028]: draft-2/Praxis-v2-Behaviour.feature.md#example-028--compare-first-and-decide-later
[D029]: draft-2/Praxis-v2-Behaviour.feature.md#example-029--restore-a-previous-choice-without-undoing-later-work
[D030]: draft-2/Praxis-v2-Behaviour.feature.md#example-030--ask-about-several-jobs-sharing-one-destination
[D031]: draft-2/Praxis-v2-Behaviour.feature.md#example-031--a-separate-client-team-keeps-its-release-authority
[D032]: draft-2/Praxis-v2-Behaviour.feature.md#example-032--both-transfers-finish-but-one-waited-unnecessarily
[D033]: draft-2/Praxis-v2-Behaviour.feature.md#example-033--a-result-disappears
[D034]: draft-2/Praxis-v2-Behaviour.feature.md#example-034--follow-a-release-hold-to-the-next-useful-action
[D035]: draft-2/Praxis-v2-Behaviour.feature.md#example-035--a-late-answer-from-project-a-must-not-affect-project-b
[D036]: draft-2/Praxis-v2-Behaviour.feature.md#example-036--approval-applied-to-a-different-change
[D037]: draft-2/Praxis-v2-Behaviour.feature.md#example-037--the-deployment-result-is-unknown
[D038]: draft-2/Praxis-v2-Behaviour.feature.md#example-038--reverse-an-upgrade-without-losing-engineering-knowledge
[D039]: draft-2/Praxis-v2-Behaviour.feature.md#example-039--the-developer-takes-a-different-role
[D040]: draft-2/Praxis-v2-Behaviour.feature.md#example-040--a-developer-wrote-only-one-part-of-checkout
[D041]: draft-2/Praxis-v2-Behaviour.feature.md#example-041--reviewing-a-test-does-not-change-who-wrote-it
[D042]: draft-2/Praxis-v2-Behaviour.feature.md#example-042--no-independent-test-author-is-available
[D043]: draft-2/Praxis-v2-Behaviour.feature.md#example-043--the-test-author-forms-a-separate-view
[D044]: draft-2/Praxis-v2-Behaviour.feature.md#example-044--returning-to-the-basket-changes-the-price-twice
[D045]: draft-2/Praxis-v2-Behaviour.feature.md#example-045--a-small-pricing-rule-can-be-tested-independently
[D046]: draft-2/Praxis-v2-Behaviour.feature.md#example-046--an-unexpected-charge-is-disputed
[D047]: draft-2/Praxis-v2-Behaviour.feature.md#example-047--the-test-author-helps-repair-checkout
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
