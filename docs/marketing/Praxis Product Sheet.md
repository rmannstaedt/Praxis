# Teach the next AI agent what the last one missed.

**Praxis by Mannstaedt** · AI engineering for software teams

Praxis for Windows gives Codex and Claude Code nine engineering skills. Set shared standards for design and code quality, then tailor the guidance to each project.

## Start with the design

A Praxis **skill** gives an AI agent instructions for a task. **Architecture Review** checks which component owns a business rule and where that rule might be duplicated.

## Follow the agreed plan

With **Plan Runner**, the agent brings open questions to you before it starts coding. It then follows your plan, checks each stage and reports the results.

## Challenge a passing test

Ask a fresh AI agent to use **Code Review**. It examines the code and its tests independently. *Could both be based on the same mistaken assumption?*

### An AegisSync code review

**1,947 tests passed. The queue still stalled.**

**The test**

AegisSync should copy the second file even if the first is blocked. Its test ended the simulated outage *before* checking the second file.

**The question**

One AI reviewer accepted the change. A second, using a broader Praxis review, asked whether the next file could transfer *during* the outage.

**The result**

It couldn’t. The queue stalled. The fix schedules a retry for the first file and lets the second one through.

[Review record](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/.agents/implementation-plans/active/002-historical-review.md?plain=1#L54-L63) · 16 desktop tests skipped

## Keep the lesson with the project

The team can add a question to AegisSync’s own guidance for **Architecture Review**. The next agent can use it before writing a line of code.

> What lets the second file transfer while the first is still waiting for storage?

[See Praxis Manager](#share-the-skills-keep-each-projects-rules)

---

# Share the skills. Keep each project’s rules.

**Praxis by Mannstaedt** · Praxis Manager for Windows

[View the Projects window in the illustrated product sheet](Praxis-Product-Sheet.pdf#page=2)

*Client portal and Document tools are selected. The team can review the conflict in Library service separately.*

## Update a skill once

In **Praxis Manager**, choose which skills each project uses. Save a revised skill as part of a new release, then preview what would change in each project.

## Roll it out in stages

Update the projects that are ready. If a change would replace a local workflow, you can defer that project while you review the differences.

## Keep business rules local

Each skill can use a project’s own `project-guidance.md` file. AegisSync can transfer files out of order. A billing system must create an account before crediting it.

## Close Praxis. Keep working.

Codex and Claude Code read the installed instructions directly from each project. Praxis Manager can stay closed while you work.

## Try it on a bug you know

Give a fresh agent the requirement. Ask it to use **Code Review** on the revision just before the fix. Can it show you how to reproduce the bug?

[github.com/rmannstaedt/Praxis](https://github.com/rmannstaedt/Praxis)

Franz Ruben Mannstaedt · Windows x64 · .NET 10 Desktop Runtime
