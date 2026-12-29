# Engineering standards for AI coding agents

**Praxis by Mannstaedt** · Franz Ruben Mannstaedt · December 2026  
Praxis Manager 1.9.9 · Praxis framework 1.7.6

An AI agent can deliver a working feature and still leave you maintaining two copies of the same business rule. Praxis gives Codex and Claude Code shared standards for software architecture and code quality, from the first design decision through implementation, testing and independent review.

The **Praxis framework** combines these standards with skills that guide an agent through specific tasks. Each skill can also use a project’s own instructions. **Praxis Manager** for Windows lets you preview updates to shared skills and choose when each project adopts them.

## You click Send. Can you still change your mind?

In this example adapted from our **Architecture Review** skill, you click **Send**. Your email joins an outgoing queue. A background process called the *worker* takes a copy. Before it asks for permission to send that copy, you notice a mistake and click **Cancel**. The email is still queued.

Before coding, our **Domain Analysis** skill directs the agent to check the project’s rules and ask the business owner about any gaps. Two projects can handle the same sequence differently.

| Project | When is it too late to cancel? | What you should see | What happens next? |
| --- | --- | --- | --- |
| A | Once the worker gets permission to send. | “Cancelled” | The worker must discard its copy. |
| B | As soon as the email joins the queue. | “Too late to cancel” | The worker must send the email. |

## How can the wrong answer pass a test?

Suppose the AI coding agent assumes Cancel always works. It makes the screen say “Cancelled” and writes a test that checks only for that word. **The test passes in both projects.**

In B, the test expects the wrong answer. Fix the screen to say “Too late to cancel” and the agent’s test will fail. We have to correct the test as well.

In A, the screen says exactly what it should. But can the worker still send its copy?

[Architecture principles](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/standards.md?plain=1#L84-L103) · [Domain Analysis](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/domain-analysis/SKILL.md?plain=1#L12-L16) · [Architecture Review](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/architecture-review/SKILL.md?plain=1#L8-L10) · User Manual, pp. 3–4

## How does Praxis challenge a passing test?

In Project A, the **AI coding agent** changed only the Cancel button and its test. Our **Code Review** skill directs the reviewer to trace the effects of that change into the worker, even though nobody touched the worker’s code.

### Where should the cancellation rule live?

Our **Architecture Review** skill asks who decides and who acts. **Domain-Driven Design** helps us distinguish a request from a promise. “Cancellation requested” describes what the user did. “Cancelled” promises that the email will never be sent.

If the screen accepts cancellation while the worker treats its copy as permission to send, the reviewer has two rules to reconcile. The user may see “Cancelled” just as the email goes out.

The **Architecture Review** skill requires the AI reviewer to check the design against **SOLID’s single responsibility principle**. Here, the reviewer recommends giving the dispatch service sole authority to accept cancellation or authorise sending. The screen reports the decision. The worker needs permission to send. If the cut-off changes, the rule changes in one place.

### Who starts the review?

The engineer asks Codex or Claude Code to use the **Code Review** skill supplied by Praxis Manager. With no further instructions, the review covers the whole codebase. The engineer can add context or limit the review to a particular change.

In this example, the coding tool starts a fresh AI reviewer with read-only access. It works without input from the agent that designed and wrote the change. The reviewer checks the code against the agreed rules and judges for itself what the test proves.

> “Identify assumptions shared by code and tests.”  
> *Praxis Code Review skill*

*An illustrative exchange after the independent review*

**AI reviewer** “The test ends as soon as the screen says ‘Cancelled’.”

**AI coding agent** “Yes. That’s what the user should see.”

**AI reviewer** “But the test would still pass if the worker sent the email a second later.”

The reviewer is **independent** because it took no part in writing the change. Both agents can use the same model. The review is **adversarial** because it looks for a way the promise could fail while the test passes.

So far, all we have is a gap in the evidence. We know what the user saw. But did the email go out?

[State and contracts](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/standards.md?plain=1#L19-L23) · [SOLID checks](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/architecture-review/SKILL.md?plain=1#L303-L313) · [Code Review](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/code-review/SKILL.md?plain=1#L31-L51) · [Independent review](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/policy.md?plain=1#L40-L44)

## What would prove the reviewer wrong?

Suppose the AI reviewer suspects the worker will send its copy after cancellation. Under the Praxis review policy, a finding needs evidence and a check that could disprove it.

### What happens when the worker resumes?

The **AI coding agent** that wrote the original test now writes and runs a second automated test. A recorder stands in for the mail service and counts the emails it receives.

The test pauses the worker after it takes its copy, simulates a click on Cancel, records the reply and lets the worker finish. A second run without cancellation checks that the worker can send.

| After “Cancelled” | Without cancellation | What the results mean in Project A |
| --- | --- | --- |
| One email | One email | Handing over a cancelled email is a defect. |
| No email | One email | The reviewer withdraws the objection for this sequence. A retry after a restart is still untested. |
| No email | No email | Even without cancellation, the worker sent nothing. We can’t tell whether cancellation worked. |

In B, the correct reply is “Too late to cancel”. Both runs should send the email. Applying A’s rule would lose a message, so each project needs its own regression test.

### Who decides whether to release?

If the additional test confirms the defect, the AI coding agent corrects the implementation and reruns the tests. A fresh AI reviewer then examines the revised code and the test results to establish whether the original problem has been resolved.

If the evidence disproves the reviewer’s objection, the reviewer withdraws it.

The **Plan Runner** agent presents the results of the work, including the test evidence and any outstanding concerns.

**You decide whether to release.**

### What should the next agent learn?

Each installed Praxis skill can have its own `project-guidance.md` file. The agent reads it alongside the shared skill and applies the instructions relevant to its task. Project A’s team could add this to its local guidance for **Architecture Review**.

> When reviewing a proposed change to the queue, trace what happens if the worker already has a copy when cancellation is confirmed. What stops that copy reaching the mail service?

[Evidence and correction](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/policy.md?plain=1#L38-L48) · [Independent acceptance](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/policy.md?plain=1#L81-L89) · [Plan Runner](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/skills/plan-runner/SKILL.md?plain=1#L143-L155) · [Project guidance](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/start.md?plain=1#L5-L9)

## One skill, seven projects

Project B uses the same **Architecture Review** skill. Its own `project-guidance.md` file can direct the agent to look for the opposite failure. Could a click on Cancel cause the worker to discard the email even though the screen says “Too late to cancel”?

### Why not copy the skills between repositories?

For a single repository, putting rules in `AGENTS.md` and copying the skills may be enough. With seven projects you have seven copies to maintain. Miss one and the next agent gets outdated advice. Overwrite one and you may erase a local rule.

Praxis keeps local guidance separate from the shared skill. Project A can refine its cancellation check without a new framework release or any changes to the other six projects.

### What if the shared skill itself needs improving?

**Praxis Manager** shows which framework release and skills each project uses. A maintainer can edit the skill in a draft, save a new framework release alongside the original and preview the changes across all seven projects.

Upgrading the Windows application leaves existing projects alone. Selecting a release changes what the preview shows. Each project keeps its current version until the team applies the update.

Codex and Claude Code each find the shared guidance through their own skill files. Once the files are in the project, the agents can use them even when Praxis Manager is closed.

### Why might one project wait?

Suppose the preview shows that an update would replace a review workflow that predates Praxis in Project B. Only that workflow tells reviewers to check that a retry uses the original delivery reference. B’s mail service relies on that reference to spot duplicate emails.

Project A can update immediately. B’s team can wait until it has moved the check into its local guidance for **Code Review** and verified that the next reviewer still finds it.

### What can both projects share?

Think back to the Cancel button. *What must the worker do to honour the reply on screen?* In A, it must discard the email. In B, it must send it.

**The two projects can share the question. Each still owns the answer.**

The companion engineering case study, *How I guide AI coding agents and check their work*, opens with two reviewers examining the same change to AegisSync. One approved it. The other found a defect.

User Manual, pp. 4–9 · Administrator’s Guide, pp. 4–8 · [Skill files](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/docs/Shared-Source.md?plain=1#L8-L14) · [AegisSync review record](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/.agents/implementation-plans/active/002-historical-review.md?plain=1#L54-L63)
