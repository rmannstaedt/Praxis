# Would Praxis improve our reviews?

**Praxis by Mannstaedt** · Franz Ruben Mannstaedt · December 2026  
Praxis Manager 1.9.9 · Praxis framework 1.7.6

I’d start with a change my team had to fix twice. Could a Praxis AI reviewer have spotted why the first fix would fail? How long would it have taken an engineer to check the finding?

## What are we comparing?

Praxis gives AI coding agents shared engineering standards and skills. Each skill can also use a project’s own `project-guidance.md` file. I’d test the two contributions separately.

| Question | Existing guidance | Alternative guidance |
| --- | --- | --- |
| Does Praxis help? | The team’s usual review instructions. | The same instructions plus the relevant Praxis skills and standards as supplied. |
| Does a local check help? | The **Architecture Review** skill and the project’s rules. | The same skill and rules, plus one check in the skill’s local guidance. |

## Could the reviewer tell a defect from correct behaviour?

A background worker takes a copy of a queued email. The user clicks Cancel before dispatch. In one project, ask the reviewer to check what stops the worker sending its copy after “Cancelled”. In the other, ask what ensures the worker still sends it after “Too late to cancel”.

Include a defective change and a correct one for each policy. An engineer records the trigger, the agreed rule and the observation that settles each case. The reviewers see the requirements and the code under review. Keep the diagnosis and any subsequent fix out of sight.

For each comparison, give fresh AI reviewers the same revisions, requirements, model, tools, time budget and number of review passes. Have engineers assess the findings without knowing which instructions each reviewer received.

## What would justify the extra work?

Count missed defects and false alarms separately. Record a genuine gap in test coverage in its own right. Measure the time engineers spend checking findings and maintaining guidance.

I’d also try Praxis Manager on disposable copies of two projects. Can the team update one, defer the other and confirm that each agent still finds the right local instructions?

**I’d keep the guidance if the extra defects it caught justified the effort.** If the reviewers missed just as many defects and the team spent longer checking their findings, I’d reconsider.

[Project guidance](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/start.md?plain=1#L5-L9) · [Review scope](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/policy.md?plain=1#L5-L13) · [Evidence and correction](https://github.com/rmannstaedt/Praxis/blob/4cc826e77806712bf3d1b961596568448dbe67ac/kits/1.7.6/guidance/policy.md?plain=1#L38-L48) · Administrator’s Guide, p. 5
