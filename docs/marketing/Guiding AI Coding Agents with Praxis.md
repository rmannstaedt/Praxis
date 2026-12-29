# Praxis by Mannstaedt · An AI engineering case study

**Franz Ruben Mannstaedt** · December 2026 · Framework 1.7.6

## How I guide AI coding agents and check their work

Praxis is a framework I built to help Codex and Claude Code follow a team’s engineering standards. Here’s what I delegate, what I decide myself and how I’d test whether Praxis improves reviews of your code.

### 1,947 tests passed. Would you merge?

I compared two Praxis review policies on an earlier revision of AegisSync, my file synchronisation application. Two AI reviewers examined the same code and test results. One approved the change. The other found a defect.

The first reviewer traced the effects of the change into untouched code. The second reviewed the whole solution and questioned the timing of a test.

The test simulated a storage fault affecting only the first file in a queue. The second file should still transfer. Waiting for the first could hold up thousands of other files indefinitely.

We restored access and *then* checked that both files had transferred.

| How AegisSync responds | During the outage | After access returns | Original test |
| --- | --- | --- | --- |
| **Incorrect.** Wait for the first file. | Neither file transfers. | Both files transfer. | Pass |
| **Correct.** Schedule a retry and move on. | The second file transfers. | The first file transfers too. | Pass |

**Both implementations could pass.** The test verified recovery. To find out whether the queue kept moving, we had to check the second file *before* restoring access.

When we left the fault in place, the first file stayed in “verifying” and the queue stopped. We changed AegisSync to schedule a retry for that file and move on to the next.

**The AI reviewer found the defect by asking what the test actually proved.**

We ran 1,947 tests on this revision and skipped 16 opt-in desktop tests.

[AegisSync review record](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/.agents/implementation-plans/active/002-historical-review.md?plain=1#L54-L63) · [Worker behaviour](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/modules/services.md?plain=1#L3-L14) · [github.com/rmannstaedt/Praxis](https://github.com/rmannstaedt/Praxis)

## What would still pass if the code were wrong?

An agent can misunderstand a requirement once and give me code and a test that agree perfectly. I want to catch that misunderstanding before the agent writes either.

Praxis combines shared engineering standards with nine **skills**. Each skill gives an AI coding agent instructions for a particular task, from establishing a business rule to reviewing a correction.

I built **Praxis Manager** in C# with Codex. The Windows application lets me maintain the guidance in one place. For each project, I choose the version and skills to install, preview the changes and decide which local workflows to keep.

Codex and Claude Code read the instructions from the project, even with Manager closed. I set the acceptance criteria and make the release decisions.

### What can the next project learn from AegisSync?

Suppose the first job in a queue creates a customer account and the second applies a payment to it. Now the second job *must* wait. There’s no account to credit until the first job succeeds.

Praxis asks two questions. Can independent work continue during a failure? Does blocked work resume afterwards? Each project defines which operations are independent.

| Skill | How I’d use it in AegisSync |
| --- | --- |
| Domain Analysis | Establish whether the second file may transfer before the first. |
| Implementation Plan | Plan the fix and both checks. The second file must transfer during the outage. The first must transfer after recovery. |
| Plan Runner | Implement the retry as planned. Run both checks and record the results. |
| Code Review | Could the worker pass the outage test by abandoning the first file? The recovery test should catch that. |

### When should the agent interrupt me?

If stage five needs a decision I can make now, I want to be asked before stage one begins.

**Plan Runner** reads the entire plan, checks earlier decisions and brings the remaining questions to me or the domain expert all at once. It then follows the plan as written, verifying each stage.

It asks again only if something unexpected requires our intervention. While we settle the question, the agent continues with any work that can safely proceed either way.

[Nine skills](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/start.md?plain=1#L47-L71) · [Domain Analysis](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/domain-analysis/SKILL.md?plain=1#L10-L17) · [Implementation Plan](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/implementation-plan/SKILL.md?plain=1#L82-L115) · [Plan Runner](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/plan-runner/SKILL.md?plain=1#L48-L79)

## Which decisions can I leave to an agent?

I want an agent to use the decisions I’ve already made and to recognise the ones I still owe it. Here’s one that came up during an AI review of Praxis Manager.

### Should one assessment stop updates to every project?

Before an update, I can ask Claude Code to compare the proposed instructions with the project’s existing rules. Praxis calls this an **assessment**. It helps me spot rules we might lose.

Codex and Claude Code can share project files. An update for Codex could change the very files Claude Code is assessing. I might then act on advice about an obsolete version.

The Windows interface blocked updates to that project. An AI reviewer found that batch updates could bypass that check by calling the C# engine directly. We reproduced the fault.

**I chose to protect the local copy of the project.** Praxis refuses updates for either assistant in that copy until the assessment ends. With Codex, I put the check in the engine, where single and batch updates both have to pass it.

| With Claude Code assessing A | Result | Mistake this would catch |
| --- | --- | --- |
| Try a Codex update in project A. | Praxis blocks it. | Protecting only Claude Code. |
| Include project B in the batch. | B updates. | Blocking every project. |
| Cancel A’s assessment and retry. | A updates. | Leaving A on hold. |

A fix that blocked every project would pass the first check. The second catches it.

### One rule, three calls. Is that duplication?

Suppose I approve a preview of the files Praxis intends to change. While Praxis waits for its turn to write, a colleague edits one of them. Applying the old preview could overwrite that edit.

The engine calls `ConfirmReady` to check that the proposed changes still match the preview. It checks at the outset and again after acquiring the write lock. That lock coordinates Praxis updates, but a text editor can still change a file. So the engine checks once more just before writing.

Could we safely remove one of those calls? I’d use **Refactor Planning** to specify a test. I’d edit the file while Praxis waits, then verify that it refuses the update and preserves my edit. I’d run the same test before and after the change.

I want the agent to reuse the rule. Reusing the *answer* could lose someone’s work.

[Decision](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/.agents/implementation-plans/completed/008-praxis-architecture-follow-up.md?plain=1#L23-L28) · [Reproduction](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/.agents/implementation-plans/completed/008-praxis-architecture-follow-up.md?plain=1#L106-L113) · [C# engine](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/src/Praxis.Engine/Installation/Transactions.cs#L292-L338) · [Regression test](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L130-L161) · [Shared standard](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/standards.md?plain=1#L19-L43) · [Refactor Planning](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/refactor-planning/SKILL.md?plain=1#L99-L107) · [Assessments](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/docs/Manager.md?plain=1#L86-L94)

## How I’d put Praxis to the test

A review of the whole solution caught the stalled queue. In an earlier trial, a review of the same scope missed a known defect I’d kept out of the brief. How would we know whether Praxis improves reviews of your code?

### How much should the reviewer examine?

A **Focused** review follows the consequences of a particular change. If a service changes its reply, I want the reviewer to trace that reply into the client that decides whether to retry, even if nobody touched the client.

If I can’t establish where the effects end, I ask for a **Full** review of the solution. The stricter policy in the AegisSync trial required one even after the Focused review had passed. Either review can use the entire test suite.

### What happens to a rejection in a new session?

An agent could submit rejected code to a fresh reviewer who has never seen the objection. How would that reviewer know to check whether the problem was fixed?

Praxis requires a record of the revision, the test results and the response to each finding. In a separate trial, we resubmitted rejected code unchanged, omitted a response and altered a test count. Our validation script rejected all three attempts.

### Give me a change your team had to fix twice

> What triggered the fault? Why did the first fix appear to work? What would a reviewer have had to observe to show it was still wrong?

I’d agree the answers with the engineer who fixed it, then keep them out of the review. We’d take the revision containing the first fix and ask the same model to review it in separate sessions, with the same requirements, tools and time budget.

In half the sessions we’d use your existing instructions. In the other half we’d add the relevant Praxis skills. We’d repeat this across several changes, including some with no known defects.

Your engineers would score the findings without knowing which instructions each reviewer used. We’d compare missed defects, false alarms and time spent verifying claims.

For AegisSync, “add a test for storage failure” would earn no credit. We already had one. The insight worth keeping was **when to look at the second file**.

[Review scope](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/policy.md?plain=1#L5-L13) · [Earlier review](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/.agents/implementation-plans/active/002-historical-review.md?plain=1#L32-L36) · [Review policy](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/policy.md?plain=1#L40-L48) · [Validation trials](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/.agents/implementation-plans/active/003-praxis-shared-framework.md?plain=1#L89-L96) · [Author’s profile](https://github.com/rmannstaedt)

## Get started with Praxis

### Install on Windows

[Download Praxis 1.9.9 for Windows x64](https://github.com/rmannstaedt/Praxis/releases/download/v1.9.9/PraxisManager-1.9.9-x64.exe) · [SHA-256 checksum](https://github.com/rmannstaedt/Praxis/releases/download/v1.9.9/PraxisManager-1.9.9-x64.exe.sha256)

Install the x64 .NET 10 Desktop Runtime, then run the installer.

### Build Praxis from source

These commands build the latest code on the repository’s default branch.

On Windows x64, you’ll need Git, the .NET 10 SDK and the .NET 10 Desktop Runtime. Open PowerShell in the folder where you want to create a fresh copy of the repository.

```powershell
git clone https://github.com/rmannstaedt/Praxis.git
Set-Location Praxis
dotnet publish src/Praxis.Manager/Praxis.Manager.csproj `
  -c Release -r win-x64 --self-contained false `
  -o .\artifacts\praxis-manager
.\artifacts\praxis-manager\Praxis.Manager.exe
```

If you move the executable, take the whole `artifacts\praxis-manager` folder with it. In Manager, try **Apply framework** and **Roll back** on a disposable checkout to see the file decisions.

### What else is worth checking?

In a separate trial on a copy of AegisSync, Praxis archived 12 files. After rollback, **all 748 checksums matched**.

A migration checklist can survive an update even if the instruction to read it disappears. **Keep that instruction in your project’s own rules** and check that the agent follows it.

[Praxis on GitHub](https://github.com/rmannstaedt/Praxis) · [Build instructions](https://github.com/rmannstaedt/Praxis#develop) · [Verification guide](https://github.com/rmannstaedt/Praxis/blob/master/docs/Verification.md) · [AegisSync rollback trial](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/.agents/implementation-plans/active/003-praxis-shared-framework.md?plain=1#L242-L250)
