# Making AI-assisted changes reviewable

**Franz Ruben Mannstaedt**

Praxis by Mannstaedt is a versioned set of engineering standards and reusable workflows for AI coding assistants. It helps teams give an agent a clear account of what the software must do, then ask a fresh reviewer to challenge the change against that same agreement.

A reviewer can spend more time reconstructing the requirement and tracing dependencies than reading the diff. Passing tests help only if they observe what matters. An agent can misunderstand a rule, implement that misunderstanding and write a test that agrees with it. Before coding, settle the promise to the user, who can make it and what observable result would show it was kept. Afterwards, follow the code that can still break it.

## Illustration · What does “Cancelled” promise?

A message enters a queue. The worker reads it and pauses before dispatch. The user asks to cancel. The application responds, then the worker resumes. Both projects face exactly this sequence.

| | Project A · Cancel while queued | Project B · Commit on queueing |
| --- | --- | --- |
| **Business rule** | The user can cancel until dispatch is authorised. Reading the queue entry leaves that window open. | Queueing commits the message to delivery. A later request is too late. |
| **Response** | **Cancelled** once cancellation has taken effect. | **Too late to cancel.** The delivery will proceed. |
| **When the worker resumes** | It must be denied permission to send that message. | It may send the message as committed. |

A skill is a Markdown workflow an assistant can follow. Architecture Review asks it to establish “who decides, who acts, which state counts and who relies on the result”. Here the agent uses Domain Analysis to confirm the cut-off with the project’s accountable owner and write down examples for either side of it. Architecture Review then traces where the rule will be applied and what the worker reads. The shared question is whether the next action honours the promise. Each project owns the promise itself. [1]

Apply single responsibility at the decision boundary. Give the delivery service authority over cancellation and permission to dispatch. The service decides which action wins for that message ID, the screen reports its decision and the worker obtains permission before sending. If the screen and worker each infer eligibility from their own snapshots, a reviewer must reconstruct two policies and check what happens when the snapshots disagree. Domain-Driven Design gives “Cancelled” one meaning in the project’s language, state transitions and tests.

<!-- pagebreak -->

## How would you settle the review?

Code Review asks the reviewer to derive a passing case and a counterexample from the agreed rule, then trace both through the actual code. In Project A, suppose the author’s test only checks for the word “Cancelled”. It would pass even if the worker held an earlier copy and later sent the message. That is a gap in the test. A trace showing that the worker can reach the sender after accepted cancellation would establish a defect. [2]

> **Implementer:** The cancellation test passes. The screen reports “Cancelled”.
>
> **Reviewer:** Could the worker have read the queue entry before we confirmed cancellation? The test would still pass if it then used that copy to send.
>
> **Implementer:** I’ll pause the real worker at that point, then let it run to completion with a recording adapter at the delivery boundary.

Use a signal to pause after the read and before dispatch. Request cancellation and record the response. Release the worker, wait for that attempt to finish and count submissions for the same message ID at the recording adapter. Run the same setup without a cancellation request to prove the harness can observe a send. Suppose the control records one submission and the cancellation run also records one after “Cancelled”. That observation settles the dispute for this sequence. A cancellation run with zero submissions and a working control would disprove that particular objection. Other interleavings, retries and the real transport would still need evidence where they affect the promise.

In Project B, one submission after **Too late to cancel** is correct under the agreed rule. The same timing would expose a bug if the screen said “Cancelled”, or if a patch suppressed the committed send. A reviewer who carries over Project A’s expected count would reject correct behaviour or recommend the wrong change.

### Give the reviewer a separate assignment

**Independent** describes who examines the work. **Adversarial** describes how they test the argument. Use a fresh, read-only reviewer on the actual proposed revision, with the baseline, agreed rule, tests and prior evidence. An implementer’s summary alone can carry forward the same assumption. Follow the affected behaviour as far as the promise reaches, including unchanged code. A fresh reviewer can use the same model. Their job is to seek a counterexample and withdraw the finding when the evidence defeats it.

The reviewer records the location, violated promise, evidence and a check that could settle the finding. The implementer owns edits and runs the required checks. On correction, recheck affected behaviour on the revised proposal and carry each earlier blocker forward until evidence shows it was fixed, disproved or otherwise accounted for. A verdict records a reviewer’s judgement. The team still decides whether the evidence is enough to merge. [2]

<!-- pagebreak -->

## What should the next agent inherit?

Each project should keep the paused-worker test and its own cancellation contract with the code. Written guidance asks the assistant to trace a risk. The regression test exercises one case, and the team can make it a required CI check. People own the rule, the choice of controls and any decision to accept remaining risk.

**A proposed addition to the shared skill.** Framework 1.7.6 already asks reviewers to follow the promise to the worker. Add a counterexample in which the worker reads the item *before* the response and later acts on its earlier view. Ask who authorised the action and what happened at the point of delivery. Try the draft on broken and correct implementations of both policies. It should flag a send after accepted cancellation in A and a misleading confirmation in B, while accepting the correct cases on this point. Keep the example if it helps. Back a recurring, mechanically checkable rule with a test or analyser. [1, 3]

### When the files are worth managing

You can put the project’s rules in `AGENTS.md` and copy a few skills by hand. For one repository with a small, stable set of rules, that may be enough. The work grows when several teams need to know which shared version they have, compare changes against local instructions and adopt on different schedules. Praxis Manager 1.9.9 is the Windows application for that work. It includes framework 1.7.6 and previews file changes for each checkout before you apply them. Reviewers are assigned through the team’s own process. [4]

| Action | What changes |
| --- | --- |
| **Upgrade Manager** | Updates the Windows application and its included release. |
| **Select a release** | **Use as current** chooses the framework for future previews. |
| **Apply to a checkout** | An approved preview updates the chosen skills and shared standards in that project. |

Use **Create draft** to edit a copy of the skill as Markdown. After checking the examples, reload the draft and use **Add framework** to save a verified release under a new version. Select it, then preview applying it. Project A can adopt it now while Project B reconciles an older local workflow. Check which of B’s rules the client can still reach. A rule preserved only in a backup is inactive until it is merged into active guidance. [4]

Start a fresh client session after applying. Codex discovers the installed entries in `.agents/skills`. Claude Code uses `.claude/skills` and the project rule `.claude/rules/praxis.md`. Both can use the shared framework guidance. Back up the checkout and its installed receipt alongside its matching private history in the Windows profile. Recovery of an interrupted change uses its journal. The history available for that checkout determines which earlier states can be restored. [4, 5]

<!-- pagebreak -->

## Find out whether it earns its place

Start with a change whose consequences reach beyond the edited file, such as a worker retry or a state transition that another component relies on. Shared guidance is worth trying when reviewers repeatedly reconstruct the same contracts. If the team already finds its rules and verifies the effects quickly, more instructions may add reading and upkeep.

Choose proposals with known defects and correct changes, including cases where similar projects require different outcomes. Review each proposal with and without the proposed guidance. Use fresh sessions and hold the requirements, model, tools, time budget and number of passes fixed. Test a different model in a separate comparison. Keep the implementer’s conclusions out of both assignments. Shuffle the findings before engineers assess them so they cannot see which instructions were used.

| Measure | What the engineers record |
| --- | --- |
| **Missed defects** | Known failures the review failed to identify. |
| **False alarms** | Findings that the agreed requirement and evidence defeat. |
| **Checking time** | Human time spent reproducing or disproving findings. |
| **Maintenance effort** | Time spent writing, testing, updating and distributing guidance. |

Count both kinds of error. In an exploratory comparison on selected Django patches, a majority vote among reviewers still accepted some wrong patches and rejected some correct ones. That result depends on the patches and scoring rules used in the preprint. [6]

Agree beforehand what would justify the effort. Catching a consequential defect early with little extra checking may be worth more than a long list of minor findings. If correct changes keep getting flagged, engineers spend longer settling objections, or keeping the rules current costs more than the checks save, narrow the guidance and run the comparison again.

### Sources and further reading

[1] **Praxis framework 1.7.6.** Architecture Review, “Follow the evidence”. Domain Analysis, “Identify the decision”. Engineering Standards, “Layer Ownership” and “Test quality”.

[2] **Praxis framework 1.7.6.** Code Review, “Review procedure”. Review policy, “Evidence and correction” and “Independent acceptance controls”.

[3] **Practice accounts.** Gumirov Brothers, [11 December 2026](https://www.youtube.com/watch?v=y03Ur-i1rS4&t=385s) and [8 December 2026](https://www.youtube.com/watch?v=iHjiMAGdD9Y&t=165s). Lauren Tan, [Get into AI workshop](https://www.youtube.com/watch?v=kGXnNfmvhv4&t=1074s), on observing behaviour, testing skills and automating repeatable checks.

[4] **User Manual 1.9.9.** “Preview and apply a change”, “Keep or replace AGENTS.md” and “Work with framework releases”.

[5] **Administrator’s Guide 1.9.9.** “Pilot before rolling out” and “Back up and recover safely”. See also the Manager guide, “Change the installed coding tools”.

[6] **Shen et al.** [More Effort or a Different Model?](https://arxiv.org/html/2611.33639v2#S4.SS2.SSS1), preprint, §§4.2.1 and 6.
