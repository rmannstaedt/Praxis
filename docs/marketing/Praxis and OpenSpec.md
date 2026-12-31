# Praxis and OpenSpec

**Praxis Manager 1.9.9  /  Framework 1.7.6  /  OpenSpec 2.5.0** · 30 December 2026

**Praxis** helps teams establish and maintain the engineering quality of software developed with AI coding agents.

**OpenSpec** helps teams establish and maintain a shared understanding of what that software should do.

This assessment draws on published code and manuals. All 13 Praxis checks of setup, updates and recovery passed. The review included no timed usability study or head-to-head coding trial.

The assessment names the stronger fit for each task. “Depends” means the choice turns on the team’s goal. The rows overlap, so adding up wins would be misleading. Select a number to read the reasoning and sources for that row.

| No. | Decision | Praxis | OpenSpec | Assessment |
|:---:|:---|:---|:---|:---|
| [01](#01-initial-adoption-on-windows) | Initial adoption on Windows | Preview and apply the included skills | Start with one change in the project | **Praxis** |
| [02](#02-explaining-the-workflow) | Explaining the workflow | Choose a task such as an architecture review | Follow one change from idea to archive | **OpenSpec** |
| [03](#03-graphical-installation) | Graphical installation | Windows installer, bundled framework and guides | Desktop beta needs prior command-line setup | **Praxis** |
| [04](#04-terminal-setup) | Terminal setup | Set up projects through Manager | Install the CLI, then run openspec init | **OpenSpec** |
| [05](#05-operating-systems) | Operating systems | Windows x64 Manager | Windows, macOS and Linux CLI | **OpenSpec** |
| [06](#06-coding-assistants) | Coding assistants | Codex and Claude Code | Codex, Claude Code, Cursor, Copilot and more | **OpenSpec** |
| [07](#07-rolling-out-to-many-projects) | Rolling out to many projects | Scan, preview, defer and apply in batches | Share a preset pinned to a Git revision | **Praxis** |
| [08](#08-reversing-adoption) | Reversing adoption | Restore a verified installation from history | Remove tooling and choose which files to keep | **Praxis** |
| [09](#09-desktop-workspace) | Desktop workspace | Compare workflows before updating guidance | Track decisions and annotate requirements | **Depends** |
| [10](#10-public-visibility) | Public visibility | Smaller public project | Much larger GitHub audience | **OpenSpec** |
| [11](#11-requirements-discovery) | Requirements discovery | Find who can settle conflicting rules | Question assumptions and explore options | **Praxis** |
| [12](#12-writing-requirements) | Writing requirements | Record decisions, examples and exceptions | Write capability requirements with scenarios | **OpenSpec** |
| [13](#13-current-product-behaviour) | Current product behaviour | Maintain domain records, guides and decisions | Merge changes into capability specifications | **OpenSpec** |
| [14](#14-domain-driven-design) | Domain-driven design | Map language, boundaries and ownership | Group related behaviour by capability | **Praxis** |
| [15a](#15a-shared-specifications-across-repositories) | Shared specifications across repositories | Link project records to a shared contract | Share specifications through a store | **OpenSpec** |
| [15b](#15b-independently-deployed-components) | Independently deployed components | Check supported versions and safe rollback | Describe compatibility and plan migration | **Praxis** |
| [16](#16-architecture-decisions) | Architecture decisions | Trace who decides, acts and owns state | Record alternatives, rationale and risks | **Depends** |
| [17](#17-existing-architecture) | Existing architecture | Audit dependencies, ownership and drift | Explore the system around a question | **Praxis** |
| [18](#18-coding-standards) | Coding standards | Apply supplied standards and local rules | Add project rules and check existing patterns | **Praxis** |
| [19](#19-technical-guidance) | Technical guidance | Specialist modules for services, data, .NET and UI | Define and share stack-specific presets | **Praxis** |
| [20](#20-safe-refactoring) | Safe refactoring | Identify behaviour to preserve and test it | Plan a change with no new product behaviour | **Praxis** |
| [21](#21-implementation-plans) | Implementation plans | Define stages, dependencies and rollback points | Link proposals, design, scenarios and tasks | **Depends** |
| [22](#22-execution-and-resumption) | Execution and resumption | Recheck the plan, code and evidence at each stage | Apply pending tasks and record progress | **Depends** |
| [23](#23-automated-progress-checks) | Automated progress checks | Keep decisions and evidence in the plan | Query status and progress through the CLI | **OpenSpec** |
| [24](#24-requirement-traceability) | Requirement traceability | Connect rules to owners, tests and consumers | Connect scenarios to implementation and tests | **Depends** |
| [25](#25-customising-workflows) | Customising workflows | Edit a release and retain local guidance | Share schemas, rules, presets and actions | **Depends** |
| [26](#26-implementation-review) | Implementation review | Review code, architecture or user interaction | Verify delivery against the change documents | **Praxis** |
| [27](#27-independent-review) | Independent review | Specify reviewer isolation and revision identity | Recommend a fresh session for more independence | **Praxis** |
| [28](#28-unresolved-review-findings) | Unresolved review findings | Carry each open finding into the next review | Recheck the revised change and its tasks | **Praxis** |
| [29](#29-what-tests-prove) | What tests prove | Check failure timing, recovery and affected readers | Review scenarios and their test coverage | **Praxis** |
| [30](#30-enforcing-checks) | Enforcing checks | Define evidence for a project to validate | Validate structure and instruct the agent | **Neither alone** |

**Licence texts** · [Praxis Manager](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/LICENSE) · [Praxis framework](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/LICENSE) · [OpenSpec](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/LICENSE)

## Reasons and sources

### Getting started

#### 01 Initial adoption on Windows

**Praxis.** For a Windows team using Codex or Claude Code on an existing project, the deciding factor is control over the first edit. Praxis preselects all nine skills, previews file changes and offers rollback. Apply the guidance, reopen the assistant and ask for a review. OpenSpec can start with one change without documenting the whole system. Teams comfortable in a terminal may prefer that route.

[Praxis setup](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/manuals/Praxis%20User%20Manual.md#add-projects-and-choose-skills) · [Skill defaults](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/src/Praxis.Manager/Projects/ProjectRow.cs#L110-L118) · [OpenSpec on existing projects](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/docs/existing-projects.md) · [Project setup](https://openspec.dev/docs/setup) · [Rollback](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md#undo-or-recover)

#### 02 Explaining the workflow

**OpenSpec.** OpenSpec gives a newcomer a single story to follow. Explore an idea, review a proposal, implement it and update the product specification. Its optional Onboard skill walks through a real change. A Praxis user can ask for a review in ordinary language, but explaining how its nine skills work together takes more context.

[OpenSpec quickstart](https://openspec.dev/docs/quickstart) · [Profiles](https://openspec.dev/docs/profiles) · [Onboard](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-onboard/SKILL.md) · [Praxis workflows](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/start.md)

#### 03 Graphical installation

**Praxis.** A developer can install and configure Praxis through Windows dialogs. The x64 .NET 10 Desktop Runtime is a prerequisite. OpenSpec offers a standalone installer and an assistant-led route. Its Desktop beta still expects the command-line tool and project to be set up first. That extra step matters to someone seeking a graphical route throughout.

[Praxis manual](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/manuals/Praxis%20User%20Manual.md) · [Windows release](https://github.com/rmannstaedt/Praxis/releases/tag/v1.9.9) · [OpenSpec installation](https://openspec.dev/docs/installation) · [Desktop beta](https://openspec.dev/blog/openspec-desktop/)

#### 04 Terminal setup

**OpenSpec.** After installing the command-line interface (CLI), a developer runs openspec init in the project folder and selects the coding tools. A coding assistant can also guide installation. The standalone CLI avoids a Node.js dependency. Developers can build Praxis Manager from a terminal, but they normally set up projects in its window.

[OpenSpec installation](https://openspec.dev/docs/installation) · [Initialisation](https://openspec.dev/docs/setup) · [Praxis project setup](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md#choose-projects)

#### 05 Operating systems

**OpenSpec.** OpenSpec’s CLI runs on Windows, macOS and Linux. A developer can follow the same project setup instructions on each platform. Praxis leaves readable files in the repository when Manager closes, so colleagues can still consult the guidance. They need Windows to administer the framework through Manager.

[OpenSpec platforms](https://openspec.dev/docs/installation) · [Praxis requirements](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md) · [User manual](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/manuals/Praxis%20User%20Manual.md)

[Back to the comparison](#praxis-and-openspec)

### Managing adoption

#### 06 Coding assistants

**OpenSpec.** OpenSpec publishes installation targets for a wider range of coding assistants. That matters if different teams choose their own tools. Praxis supports both of its clients in one project and shares the engineering guidance between them. For a team already standardised on those two clients, the extra breadth may carry little weight.

[OpenSpec tool matrix](https://openspec.dev/docs/supported-tools) · [Praxis tool selection](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md#choose-projects) · [Client tests](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/tests/Praxis.Tests/Installation/SkillSelectionTests.cs)

#### 07 Rolling out to many projects

**Praxis.** With twelve repositories on one workstation, an engineer can select a framework release, review the edits and defer a project with conflicts. OpenSpec presets give teams a reproducible way to share rules across projects. Praxis earns the preference for managing the rollout from one view and reporting the outcome for each project.

[Praxis batch workflow](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/manuals/Praxis%20User%20Manual.md) · [Batch test](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L130-L161) · [OpenSpec presets](https://openspec.dev/docs/presets) · [Update previews](https://github.com/Fission-AI/OpenSpec/releases/tag/v2.4.1)

#### 08 Reversing adoption

**Praxis.** Praxis can restore the previous framework files and selection when the local history is intact and the checkout still matches. Conflicting edits can stop restoration. OpenSpec documents removal of its tooling and generated files, with the option to keep specifications and change history. Praxis rollback leaves application code written by an agent in place.

[Praxis recovery](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md#undo-or-recover) · [Selection tests](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/tests/Praxis.Tests/Installation/SkillSelectionTests.cs) · [OpenSpec removal](https://openspec.dev/docs/installation)

#### 09 Desktop workspace

**Depends.** Praxis Manager shows which local workflows an update would replace. OpenSpec Desktop keeps decisions and open questions beside the chat. Developers can annotate requirements and accept an agent’s edits. The beta runs only on Macs with Apple silicon. This comparison covers the review interface. It makes no claim about the quality of the agent’s advice.

[Praxis workflow comparison](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md#review-project-workflows) · [Framework editor](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md#edit-a-framework-in-manager) · [OpenSpec Desktop](https://openspec.dev/blog/openspec-desktop/)

#### 10 Public visibility

**OpenSpec.** OpenSpec’s website reported about 78,000 GitHub stars at the time of review, consistent with the public repository count. Praxis had a much smaller public footprint. This supports a judgement about visibility. Star counts tell us little about production use, defect rates or the effort a particular team will spend on adoption.

[OpenSpec website](https://openspec.dev/) · [OpenSpec repository](https://github.com/Fission-AI/OpenSpec) · [Praxis repository](https://github.com/rmannstaedt/Praxis)

[Back to the comparison](#praxis-and-openspec)

### Defining product behaviour

#### 11 Requirements discovery

**Praxis.** If a test permits a refund that the support team refuses, who decides which is right? OpenSpec Explore encourages the agent to investigate assumptions and resolve uncertainties. Praxis goes further in this case. It asks for the accountable owner, the evidence for each interpretation and an example that would change the decision.

[Praxis Domain Analysis](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/domain-analysis/SKILL.md) · [OpenSpec Explore](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-explore/SKILL.md)

#### 12 Writing requirements

**OpenSpec.** OpenSpec’s standard workflow gives a requirement a predictable home and asks for a scenario that illustrates it. Its CLI can check the structure of the specification. Praxis can capture a rule and a counterexample in a domain record, but OpenSpec makes it easier to review the precise wording of a proposed behaviour change.

[OpenSpec schema](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/schemas/spec-driven/schema.yaml) · [Validator](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/src/core/validation/validator.ts) · [Praxis domain records](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/domain-analysis/SKILL.md)

#### 13 Current product behaviour

**OpenSpec.** Six months after three changes to refunds, a new engineer wants today’s rule. OpenSpec can merge additions, revisions, removals and renames into the main specification while retaining the change history. Praxis directs the agent to reconcile documentation with the implementation. OpenSpec offers a clearer starting point for the capabilities the team has documented.

[OpenSpec archive workflow](https://openspec.dev/docs/quickstart) · [Archive logic](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/src/core/archive.ts) · [Praxis documentation](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/documentation-refresh/SKILL.md)

#### 14 Domain-driven design

**Praxis.** “Available” can mean listed in a catalogue or ready to reserve in a warehouse. When a project opts into domain-driven design, Praxis asks the team to define the meaning and owner in each context. It leaves the choice of technical patterns open. OpenSpec can express both behaviours clearly, but its standard template gives less direction on discovering where the meaning changes.

[Praxis domain modelling](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/domain-analysis/SKILL.md) · [OpenSpec capability model](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/schemas/spec-driven/schema.yaml)

#### 15a Shared specifications across repositories

**OpenSpec.** A service and two clients can share one contract while each team keeps its own skills and plan. OpenSpec stores let a team publish a specification that other repositories can reference in read-only mode. Worksets open related folders together. Both features are in beta. Praxis supports linking to a common record but leaves its location and organisation to the team.

[OpenSpec stores](https://openspec.dev/docs/stores) · [Worksets](https://openspec.dev/docs/worksets) · [Praxis guidance](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/start.md) · [Praxis planning](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/implementation-plan/SKILL.md)

#### 15b Independently deployed components

**Praxis.** Can Accounting upgrade its API while Invoicing stays on its current release? OpenSpec prompts teams to plan migration and rollback. Praxis also asks which versions can run together, what happens if either side rolls back and how incompatible versions fail safely. These checks help teams release independently while honouring a shared contract.

[Praxis planning](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/implementation-plan/SKILL.md#L77-L80) · [Architecture review](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/architecture-review/SKILL.md#L83) · [Version checks](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/architecture-review/SKILL.md#L266) · [OpenSpec design](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/schemas/spec-driven/schema.yaml)

[Back to the comparison](#praxis-and-openspec)

### Improving the codebase

#### 16 Architecture decisions

**Depends.** Where should cancellation take effect if a worker has already copied a queued order? Praxis prompts the designer to trace which state the worker reads before acting. OpenSpec gives the team a clear place to compare alternatives, record the chosen policy and explain the trade-offs. Choose according to whether the harder task is finding the boundary or recording the decision.

[Praxis Architecture Review](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/architecture-review/SKILL.md) · [OpenSpec design instructions](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/schemas/spec-driven/schema.yaml)

#### 17 Existing architecture

**Praxis.** Praxis can start with an architecture audit before anyone proposes a feature. It asks whether every route to a decision enforces the same rule. In Praxis itself, a test checks that an assessment blocks an update to that project in both single and batch operations, while a second project can still update. OpenSpec Explore can investigate the same question once raised.

[Praxis audit](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/architecture-review/SKILL.md) · [Batch regression test](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L130-L161) · [OpenSpec Explore](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-explore/SKILL.md)

#### 18 Coding standards

**Praxis.** A .NET team might already use a pattern that confuses two outcomes, such as a refused job and a job whose status is unknown. Praxis asks whether the caller needs to act differently. OpenSpec can encode that rule and check local consistency. Praxis brings a reason to challenge an existing convention even when new code follows it perfectly.

[Praxis standards](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/standards.md) · [OpenSpec configuration](https://openspec.dev/docs/project-config) · [Verify](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-verify-change/SKILL.md)

#### 19 Technical guidance

**Praxis.** For a .NET team using Windows Presentation Foundation (WPF), SQLite or SQL Server, Praxis already supplies relevant checks for editing, persistence and recovery. OpenSpec lets the team distribute its own guidance through presets. The advantage depends on the stack. A team using other technologies should inspect the available modules before giving this row much weight.

[Praxis module guide](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/start.md) · [Kit contents](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/manifest.json) · [OpenSpec presets](https://openspec.dev/docs/presets)

#### 20 Safe refactoring

**Praxis.** A repeated check can be essential if the file changed while a process waited for a lock. Praxis asks what might change between calls and how to prove a proposed simplification safe. Its own engine rechecks an approved preview after waiting. OpenSpec can plan a refactor without changing the product specification. Praxis gives the agent more help identifying what could break.

[Praxis Refactor Planning](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/refactor-planning/SKILL.md) · [Engine example](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/src/Praxis.Engine/Installation/Transactions.cs#L323-L380) · [OpenSpec schema](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/schemas/spec-driven/schema.yaml)

[Back to the comparison](#praxis-and-openspec)

### Planning and delivery

#### 21 Implementation plans

**Depends.** An OpenSpec proposal lets a team review an entire feature and the tasks needed to deliver it in one place. A Praxis plan asks where a migration can pause safely, what must survive and which checks allow the next stage to proceed. The deciding factor is how much sequencing and recovery the work requires.

[Praxis Implementation Plan](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/implementation-plan/SKILL.md) · [OpenSpec task design](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/schemas/spec-driven/schema.yaml) · [Custom schemas](https://openspec.dev/docs/customize-schemas)

#### 22 Execution and resumption

**Depends.** OpenSpec Apply follows pending tasks, marks completed work and pauses when the design or scope needs attention. Praxis Plan Runner checks the recorded stage against the working files and earlier evidence before resuming. A checklist suits a small feature. The extra checks help when a partial migration changes the next safe step.

[Praxis Plan Runner](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/plan-runner/SKILL.md) · [OpenSpec Apply](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-apply-change/SKILL.md) · [Task tracking](https://github.com/Fission-AI/OpenSpec/releases/tag/v2.5.0)

#### 23 Automated progress checks

**OpenSpec.** A team building a dashboard can ask the OpenSpec CLI which documents exist and how many tasks remain. Version 2.5.0 also identifies which files hold those tasks. Praxis defines structured review evidence, but its standard Plan Runner relies on interpreting the plan for stage progress. Task counts alone cannot establish that the feature works.

[OpenSpec CLI](https://openspec.dev/docs/cli) · [Tracking files](https://github.com/Fission-AI/OpenSpec/releases/tag/v2.5.0) · [Praxis Plan Runner](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/plan-runner/SKILL.md) · [Review schema](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/review.schema.json)

#### 24 Requirement traceability

**Depends.** To find the code behind a written requirement, OpenSpec Verify looks for implementation evidence and scenario coverage. To learn who relies on a changed result, Praxis traces it through callers, persistence and recovery, including unchanged code. A service can return exactly the documented response while an older client still makes the wrong retry decision.

[OpenSpec Verify](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-verify-change/SKILL.md) · [Praxis planning](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/implementation-plan/SKILL.md) · [Consequence tracing](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/policy.md#coverage-and-consequence)

#### 25 Customising workflows

**Depends.** Choose OpenSpec when teams need different proposal templates, document dependencies or steps before and after a change. Choose Praxis when the challenge is introducing revised standards while preserving a project’s own procedures. Praxis can compare workflows during adoption. OpenSpec can pin a shared preset to a Git commit and combine it with local configuration.

[Praxis adoption](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md#review-project-workflows) · [Drafts](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/Manager.md#edit-a-framework-in-manager) · [OpenSpec schemas](https://openspec.dev/docs/customize-schemas) · [Presets](https://openspec.dev/docs/presets) · [Actions](https://openspec.dev/docs/lifecycle-actions)

[Back to the comparison](#praxis-and-openspec)

### Review and verification

#### 26 Implementation review

**Praxis.** OpenSpec’s optional Verify workflow checks tasks, scenarios, design and code patterns. Rules for drafting an individual document do not automatically reach Verify. Praxis reviewers consult the standards again. A Focused review follows consequences into unchanged code. A Full review covers the whole solution in the chosen discipline. Either can reveal a missing scenario.

[OpenSpec Verify](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-verify-change/SKILL.md) · [Rule scope](https://openspec.dev/docs/project-config) · [Profiles](https://openspec.dev/docs/profiles) · [Praxis Code Review](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/code-review/SKILL.md) · [UI Review](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/skills/ui-review/SKILL.md) · [Scope](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/policy.md#scope)

#### 27 Independent review

**Praxis.** A fresh conversation helps reduce the influence of the author’s explanation. Praxis also describes how to give a separate, read-only reviewer the same revision and evidence, and how to record its decision. That makes a review easier to audit. The project still has to arrange the isolation and establish that the reviewer actually saw the right files.

[Praxis review controls](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/policy.md#independent-acceptance-controls) · [Evidence format](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/review.schema.json) · [OpenSpec review guidance](https://openspec.dev/docs/lifecycle-actions)

#### 28 Unresolved review findings

**Praxis.** If a reviewer raises three defects and the author fixes two, the third must survive a change of reviewer. Praxis requires evidence for each finding and keeps partial repairs open. OpenSpec can track corrective tasks and repeat verification. Its standard Verify report gives less direction on carrying an unresolved objection from one revision to the next.

[Praxis correction policy](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/policy.md#evidence-and-correction) · [Finding history](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/review.schema.json) · [OpenSpec report](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-verify-change/SKILL.md)

#### 29 What tests prove

**Praxis.** In an AegisSync trial, 1,947 tests passed and 16 desktop tests were skipped. One reviewer noticed a test restored access before checking a second file. A stalled queue could pass. Praxis service standards ask about progress during a fault and recovery afterwards. OpenSpec can preserve both scenarios. The trial compared Praxis review policies only.

[Trial record](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/.agents/implementation-plans/active/002-historical-review.md#L54-L63) · [Service guidance](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/modules/services.md#L1-L14) · [OpenSpec review guide](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/docs/reviewing-changes.md) · [Verify](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/skills/openspec-verify-change/SKILL.md)

#### 30 Enforcing checks

**Neither alone.** OpenSpec validates specification structure in software. Its lifecycle actions rely on the agent. Praxis Manager enforces its own file checks, while engineering acceptance depends on the project’s tools. If a failed test must prevent a merge, run it in continuous integration and require a passing result. Neither set of skills enforces that policy alone.

[OpenSpec validator](https://github.com/Fission-AI/OpenSpec/blob/v2.5.0/src/core/validation/validator.ts) · [Action limits](https://openspec.dev/docs/lifecycle-actions) · [Praxis engine](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/src/Praxis.Engine/Installation/Transactions.cs#L323-L380) · [Acceptance policy](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/kits/1.7.6/guidance/policy.md#engineering-acceptance)

[Back to the comparison](#praxis-and-openspec)
