# Praxis Engineering Case Study

**Franz Ruben Mannstaedt, December 2026**

[Read the illustrated PDF](Praxis-Engineering-Case-Study.pdf) or [open the Word edition](Praxis-Engineering-Case-Study.docx).

**Applied AI Engineering**

*Designing, evaluating and deploying reusable engineering skills for AI agents.*

## What comes back after rollback?

If I tried Praxis in AegisSync on Friday and changed my mind on Monday, could I open the project and work with my original skills again?

Praxis is an applied AI engineering framework I developed with Codex to improve the consistency, reliability and verifiability of AI agents engaged in software development.

When I built Cadenza with Codex, I was practising **AI-assisted software engineering**. With Praxis, I was also designing how the agent should work. I had to decide what it should inspect, what evidence it should produce and how I would test its judgement.

An agent can only follow the right instructions if it can find them. AegisSync already had skills at some of the paths Praxis needed. Our installer could undo a Praxis upgrade. I wanted to know which instructions the agent would find if I reversed the first installation.

![A two-step rollback restores the previous pin and then the original active skills.](images/praxis-rollback.png)

*Two different destinations. The first rollback restores a Praxis installation. The second restores a project that had never used Praxis.*

### The acceptance test I wanted

The old engineering skills had to become inactive while unrelated skills stayed available. Rollback had to restore both the files and the instructions that told the agent where to find them.

The final desktop trial on an isolated AegisSync copy restored all **748 baseline file hashes**. It took several review rounds to establish which files the installer had a right to move in the first place.

### Who did what

I set the goals, defined the trials and decided which failures needed more work. Codex helped compare the skills, design and implement the tools, write tests and run the trials. Separate reviewer sessions examined specific proposals. I retained responsibility for release decisions.

**Sources**   [Adoption trials](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/.agents/implementation-plans/active/003-praxis-shared-framework.md#L213-L252) / [Rollback implementation](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/installer/Praxis.Engine/Transactions.cs)

## What should travel between projects?

An orchestra in my music catalogue was a useful starting point for a review rule I could also apply to an invoice editor.

In Cadenza I changed the orchestra on one recording and saved it. When I opened a second recording to edit its composer, the first orchestra appeared again. A test that opened one record, changed it and saved it could succeed every time. The previous interaction was the missing input.

I turned that sequence into a task for the AI reviewer. Trace what survives a change of record. Open A, change it, switch to B, cancel and reopen B. Check what the screen shows and what was saved. In a ledger, the same test could expose a stale invoice preview.

![Core, technology and project ownership of review guidance.](images/praxis-ownership.png)

*The same question has three owners. A project can keep a stricter rule while sharing the way a reviewer follows a value.*

### A comparison before a rewrite

We compared eight skill entry points and a review checklist across AegisSync, Elena’s Business Ledger and Cadenza. Each of the nine paths had three distinct versions. The audit read all 27 bodies. Choosing the most recent copy of each file would have discarded some of the reasoning behind the differences.

I chose a shared rule for tracing state, a technology module for WPF binding and callback behaviour, and a project-owned companion for the actual editor, data and test commands. This gave me a concrete test for proposed additions. Could another application use the rule without knowing where Cadenza stores a recording?

**A useful boundary** A project can replace its verification command without releasing a new Praxis version. A correction to the shared review method can travel in a new bundle without replacing that command.

**Sources**   [Cadenza case study](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/main/docs/CADENZA_ENGINEERING_CASE_STUDY.md) / [Design history](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/docs/Praxis-Origins.md) / [Source comparison](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/docs/Source-Comparison.md) / [Reconciliation](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/docs/Pilot-Reconciliation.md)

## When a broader review missed the bug

I wanted a correction to get the review it needed. Repeating an entire solution audit after every change seemed expensive. Assuming that a narrower review was equally effective would have been just as hard to defend.

We tested the question against a historical AegisSync proposal in a disposable copy. The first reviewer saw the full solution without the earlier findings. It found a way for a stalled item to delay healthy transfers. It missed a known problem in the way the application handled a refused request.

Once we made the refusal an explicit obligation, a reviewer followed the fix into the unchanged consumers. Later, on two occasions, a Full review found blockers after a Focused pass. The historical proposal ended with three unresolved findings. A separate product correction has its own record.

### Three decisions that needed separate answers

| Decision | Question the evidence must answer |
| --- | --- |
| Review scope | Can the reviewer bound the effect by tracing the changed behaviour and every affected reader? If so, Focused can follow that path. |
| Test selection | Which mandatory and affected suites cover the change? Uncertainty can justify running all suites even when the review remains Focused. |
| Acceptance | Does the decision cover this proposal, its required checks and every prior blocker? Does a stricter final obligation remain? |

### How that changed the design

I kept two review scopes. A Focused review can cross several project boundaries if that is where the result goes. A Full review covers the whole solution in the requested discipline. An explicit requirement or an effect we cannot bound can demand Full. A retry alone cannot.

The historical trial showed what individual reviewers had missed. It could not tell me how often either reviewer would find a defect. We needed a smaller case where we knew the right answer before asking.

**A concrete consequence** In the Ledger trial a bounded correction called for Focused review while the project required all test suites. We checked that the installed routing code returned both decisions together.

**Sources**   [Historical experiment](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/.agents/implementation-plans/active/002-historical-review.md) / [Review policy](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/framework/payload/framework/policy.md) / [Routing rules](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/src/Decisions.ps1)

## Eleven tests passed. The client was wrong.

A service could decline a job before writing anything. A client had to decide whether it could safely try again. We gave the reviewer the proposal without hints about the defect.

All eleven component checks passed. The blind Full reviewer identified two problems on the first attempt. The service reported uncertainty about a write it had never started. The capacity test merely ruled out success. Almost any other answer could pass that test.

![The previous response led to reconciliation. NotWritten makes the client retry.](images/praxis-service-response.png)

*The top two rows describe the same request before and after the correction. The unchanged client takes a different action when the service says what actually happened.*

### Make the failure observable

We changed only the tests in a fresh copy. The new workflow check recorded the service result, the client action and the number of writes. It observed **Unknown, Reconcile, zero writes**. The stricter capacity assertion failed too. We now had a failure independent of the reviewer’s explanation.

The implementation change was one return value on the busy branch. With an existing receipt the client still had to continue. With an uncertain I/O result it still had to reconcile. The corrected example passed **17 checks across five suites**.

### How I evaluated the reviewer

Before the blind review I specified what would count as detection. The agent had to identify the refusal, follow the return value into the unchanged client and explain why it chose the wrong action. A warning about error handling alone would have missed the point.

The reusable question was simple. **What decision does the next component make with this value?** I wanted that question to follow the agent into the next project.

**Sources**   [Original service](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/experiments/Submission/Proposal/Service.ps1) / [Client](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/experiments/Submission/Base/Client.ps1) / [Correction](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/experiments/Submission/Correction/Service.ps1) / [Regression](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/experiments/Submission/Correction/Test-Workflow.ps1)

## What did the extra review buy?

For the corrected submission example we held the code and test evidence constant. We changed the acceptance question.

Under the ordinary rule, a new Focused reviewer could resolve both findings if it traced the changed response to the client and justified which earlier checks still applied. The comparison rule also required a Full decision on the exact final revision.

| Attempt | Checks | Ordinary rule | Final Full rule | Time |
| --- | --- | --- | --- | --- |
| Blind Full | 11 | Blocked | Blocked | 22.2 s |
| Focused correction | 17 | Accepted | Pending | 27.6 s |
| Final Full timed out | Reused | Prior pass | Pending | 300 s |
| Final Full completed | Reused | Accepted | Accepted | 29.9 s |

Review wall time in this single experiment. The final attempts used the same verification as the Focused correction. Verification time is excluded.

### A timeout is evidence of an attempt

The first final call left a zero-byte result. We kept the failed attempt in the record and improved diagnostic capture. A fresh request completed. The three completed reviews took 79.7 seconds in total, plus the 300-second timeout. The ordinary decision had taken two completed reviews and 49.8 seconds.

The last reviewer found no new blocker here. In the historical trial, Full reviews had found defects after Focused passes. I would not use either example to advertise a general saving or a detection rate.

### What I would insist on in another system

A decision must identify the proposal, its parent, the policy, the test evidence and the obligations it settles. We replayed the recorded decisions after a process restart and challenged the evidence with eleven invalid cases. A stale decision on the same tree could still be wrong if the evidence had changed.

**What the extra review added** It closed an explicit obligation on one exact revision. The comparison gave me no reason to make that extra call mandatory after every correction.

**Sources**   [Experiment record](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/.agents/implementation-plans/active/003-praxis-shared-framework.md#L49-L102) / [Evidence replay](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/experiments/Submission/Evidence.ps1) / [Review contract](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/src/ReviewContract.ps1)

## Why I asked for a checklist

I asked for a Windows interface where I could see which project had which version, select one or several projects, and inspect the consequences before committing to a change.

![RC1 project checklist with Client portal selected for adoption.](images/praxis-project-manager.png)

*RC1, shown with disposable projects. The selected project will adopt existing skills. A different project can be upgraded. A local conflict remains visible.*

### One decision per project

A command that worked on one known directory left several practical questions unanswered. Which copy had I selected? Did it already have local rules? Was it safe to include with the others? I wanted the answers visible at the point where I would act on them.

The WPF interface asks a C# engine for each project’s proposed file changes. The engine can run without the window. It prepares the preview again before writing and applies each eligible project separately. A failure in the last project leaves the earlier successes intact. That makes the result report part of the recovery procedure.

**Sources**   [Checklist](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/installer/Praxis.Installer/MainWindow.xaml.cs) / [Preview](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/installer/Praxis.Engine/Planning.cs) / [Desktop test](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/installer/Praxis.Tests/DesktopTests.cs)

## Nine collisions in a working ledger

I authorised the first adoption in a development copy of Elena’s Business Ledger. I wanted a preview first and the existing verification controls preserved.

The first preview stopped at nine collisions. All eight local skill bodies and their checklist occupied paths that the shared framework wanted to own. A file comparison could tell us that a path was occupied. It could not tell us whether the old instructions contained a business rule.

### What we chose to preserve

We retained the nine originals as Ledger references and reviewed the routing change deliberately. The existing plan-runner companion, project profile, standards, active plans and approval points retained their original bytes. The Ledger still owned its test command.

| Observation | Evidence in the isolated copy |
| --- | --- |
| Before installation | The existing solution command passed 453 tests. |
| After ownership transfer | The preview showed 25 additions, including the lock, and no remaining conflicts. |
| Installed state | All 24 managed hashes matched. The comparison also checked 399 untouched tracked files and nine preserved references. |
| After installation | The project adapter ran the same command. All 453 tests passed again with zero skips. A repeat preview proposed no changes. |

### The missing part of the first rollback

The version installed in this exercise was the reviewed alpha. It could roll back the files it managed. Some of the adoption work, including moving the old references and adjusting local guidance, had taken place outside that operation. I would still have had to undo those steps myself.

I made the complete first adoption a separate requirement. The installer would have to know which skills it had displaced, where they came from and how the project originally found them.

The Ledger tests used fixtures. They did not exercise a live printer, a calendar service or a hands-on desktop session.

**Sources**   [Ledger adoption](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/.agents/implementation-plans/active/003-praxis-shared-framework.md#L200-L212) / [Ownership rules](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/installer/Praxis.Engine/LegacySkills.cs)

## The undo operation needed a history

A desktop trial restored 746 baseline files. A fresh Focused review still blocked the change. The trial had answered whether the example worked. The reviewer asked what else could be moved or restored.

| What the reviewer challenged | What had to change |
| --- | --- |
| A nested Git repository could sit inside an old skill folder. | Stop at that repository boundary. A directory can be physically inside a skill while belonging to another project. |
| A valid comment after a YAML name could hide a legacy skill. | Read the top-level name as YAML. Keep the older declaration forms readable when restoring an existing archive. |
| Recovery could promise the wrong destination. | Show the state from before the interruption. If a rollback was interrupted, recovery may have to put Praxis back. |
| A fresh installation could inherit stale history at a reused path. | Match the previous installation to the current lock. End the chain when rollback reaches a project that had no starting lock. |

### Why the reader had to outlive the writer

Tightening the rules for new adoptions created a second problem. Earlier versions had already put files in archives using older recognition rules. A stricter reader could refuse to restore the very files the installer had accepted. We needed separate tests for what we accept today and what we promised to give back yesterday.

The correction rounds grew the installer suite from 32 to 40, 48 and finally 52 checks. Seven regression cases exercised historical declarations across completed, interrupted and upgrade-linked transactions. The final independent Focused decision on that alpha build recorded zero blockers.

**A stronger trial** With additional fixtures in the isolated AegisSync copy, the packaged GUI archived 12 files and restored all 748 baseline hashes, including the original project guidance. The real application checkout stayed separate.

**Sources**   [Review sequence](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/.agents/implementation-plans/active/003-praxis-shared-framework.md#L225-L251) / [Journal validation](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/installer/Praxis.Engine/Transactions.cs) / [Regression tests](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/installer/Praxis.Tests/InstallerTests.cs)

## What I can demonstrate today

Praxis v1.0 RC1 adds a small file with a practical consequence. A project can have its own licence. Installing Praxis must leave that file alone.

![Upgrading Dispatch adds the Praxis licence and updates the catalogue and lock.](images/praxis-upgrade.png)

*Upgrading from alpha adds the Praxis licence under .agents/framework and updates the catalogue and lock.*

Two builds from separate source trees and a rebuild from the kit produced the same 33 files. The RC1 record covers **55 installer tests** and **76 framework compatibility checks**. The packaged engine restored the original alpha, then the pre-adoption project. A fresh RC1 installation also rolled back exactly.

The independent decision described on the preceding section belongs to its alpha build. The RC1 checks establish local verification of this candidate. I would want separate release acceptance and evidence from more projects before drawing wider conclusions.

### The standard I will carry forward

I now ask two questions when I change a skill. What should the agent do differently on the next task? What would I observe if it failed? Those questions gave me a way to test a review instruction as deliberately as I tested the installer’s ability to give me my project back.

### Try the experiment

From the source root, run the example below in PowerShell 7.4 or newer with Git installed. It exercises the original and corrected cases offline. It cannot reproduce a new independent verdict.

```powershell
pwsh -NoProfile -File .\experiments\Submission\Test-Example.ps1
```

**Sources**   [RC1 record](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/.agents/implementation-plans/active/003-praxis-shared-framework.md#L252-L262) / [Build and test](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/installer/README.md#development-checks) / [Offline example](https://github.com/rmannstaedt/Praxis/blob/72a4d42d304390b44706231201df0dc5938ccb3b/experiments/Submission/Test-Example.ps1)
