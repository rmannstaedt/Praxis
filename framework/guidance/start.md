# Working with the pinned Praxis skills

Read the project's `AGENTS.md`, `.agents/project-profile.md`, active decisions and applicable plan. Check the actual branch, pending edits and task boundary. A document can describe a future action without authorising it. Preserve unrelated work. If this checkout has no valid pin or a required source is missing, report the gap before relying on that capability.

## Select the guidance

1. Use the skill for the requested job. Read the selected skill's sibling `references/project-guidance.md` if present. That file belongs to this project. Check its applicability against the current repository and task. Keep examples and instructions for other projects out of the decision. Follow its current links to commands, examples, restrictions, decisions and relevant local standards. Verify old paths before using them.
2. Use [engineering standards](standards.md) and the [review policy](policy.md). Read the selected modules from `.agents/framework.lock.json` when present. An optional `.agents/framework.json` declares project choices and names the project’s own Markdown verification guide. Read that guide before selecting commands. A project without a declaration can use its existing build and test documentation. Use the module table below to identify every applicable guide, including dependencies. Keep SDK selections, supported provider versions and tool commands local.
3. For each outcome keep the requirement, responsible component, affected readers, verification, limitations and remaining obligations together. Use stable IDs from the project. Carry this evidence between plan, reviews, corrections, documentation and handoff. Link one existing record instead of copying mutable status across documents.

## My Thoughts progress log

Use a progress log for work in any Praxis skill expected to take more than about 30 seconds. Open it at the start or when a brief task grows. Follow any earlier logging requirement in the skill. Nested work sends updates to the caller's current section through the reporting channel permitted by the assignment.

Keep one **My Thoughts** log per conversation thread, including when switching skills or resuming work. Reuse the Page already identified for the thread by the user or a previous message. Reopen it in the right sidebar when available. Create a Page only when the thread has no log yet. Start it as a blank personal **Weekly Update**, open it in the sidebar, and rename it **My Thoughts · [first action] · [local creation date and time]**. Share its link in the thread so later runs can find it. Preserve earlier pages and entries.

Start each new action under a level-two heading like **Review the installer · 1 Jan 2027, 13:17**. Use the local date and time when the action begins. When resuming the same action, continue its existing section.

If the client lacks Pages, use one Markdown log per thread in a writable location for run artifacts, with the same action headings. Open it in the sidebar or editor when available and share its link or path in the thread. If the client cannot display the log alongside the conversation, post updates in chat too. If an existing log is temporarily inaccessible or the client has no writable document surface, post updates in chat under the action heading until the log can be resumed.

Post the first update when the action starts. Summarize what you are doing and why, significant decisions or options, what verification found, and any blockers. Post while the user can still steer the work. Finish with the outcome and any remaining work.

## Required standards

Before introducing cryptography or giving a checksum a new role, apply the [cryptography decision](standards.md#before-introducing-cryptography). This includes prototypes and direct edits without a plan. Reuse an explicit decision for the same purpose and scope. Resolve any new choice with the project owner before implementing it.

Discover the repository’s own standards, including `.agents/standards/`, earlier `.ai/standards/`, local instructions and decision records, even when no companion links to them. Establish which are current, compare each applicable requirement and preserve stricter obligations. Read an authoritative legacy `.ai/project-profile.md` where the project uses that layout. Compare it with current declarations if both exist, and report any conflicting rule with its owner. Record and resolve conflicts with the owning authority before accepting affected work.

Discover the project and `.agents/README.md` entry points and existing context records for architecture, constraints, important decisions, progress and handoff. Check the current `.agents/context/` or legacy `.ai/context/` when present. Follow the project’s numbered and named rule catalogues, domain records, UI and CLI contracts, release holds and verification evidence as applicable. Read the latest matching record and note what remains unknown if a document is absent or outdated.

When switching from an existing skill bundle, compare the previously active entry and its references with the replacement before relying on the replacement for affected work. Trace every local requirement to an active source such as a standard, plan, profile or project companion. A retained file must also be reachable from the selected client. If a local rule survives only in the outgoing skill, record its obligation, trigger and evidence in project-owned guidance with the maintainer’s authority. Keep the existing workflow for that requirement until coverage is established. Resolve competing instructions using the review policy and ask only for material decisions not already made.

Read the [standards index](standards.md) and [engineering acceptance rules](policy.md). Follow each relevant section and module through to its detailed requirements. The index and checklists direct coverage. They cannot establish compliance on their own. State which standards, local additions, exceptions and evidence governed the outcome. If an applicable module is missing, identify the gap and its effect on the verdict. Never silently omit the subject.

Every authored C# class, interface, enum and record requires a short `//` header explaining its responsibility and why it exists. This applies to every authored partial declaration, nested type, migration and test helper. Verify public-method expectations, inline rationale, XML contracts and changed data flow. Missing explanations are findings.

## Supporting modules

Resolve each filename below relative to the `modules/` directory beside this document, irrespective of which client loaded the skill. Start with the project's declared modules, lock and applicable companion. Verify the actual stack in project files, imports, runtime registration, deployment settings and affected source. A project may use more than one stack. Follow every matching row for the work in scope, including the dependencies of each match. These are instructions to read, never requirements to install technology.

Use the installed Praxis guides for the engineering checks. Apply additional rules declared by the project where relevant, including coding and verification for implementation, design and runtime constraints for architecture, and UI and accessibility rules for the actual stack. For plans, execution, documentation and handoffs, follow the project's own templates, record locations, verification commands and bookkeeping when defined. If the project has no extra standards or companion, proceed with the installed guidance and the skill's defaults.

| Guide | When to consult it | Related guides |
| --- | --- | --- |
| `dotnet.md` | Managed projects such as `.csproj`, solution builds, assemblies, package references, language contracts, async tasks, data access or tests on that runtime | Pair with the applicable subject guides below. |
| `ui.md` | Any screen, interaction, accessibility or user-visible outcome, including a change behind a screen | Include the guide for the actual presentation framework when available. |
| `wpf.md` | Windows Presentation Foundation. Look for its project setting, PresentationFramework references or System.Windows controls and bindings. XAML alone is inconclusive. | Always read `ui.md` and `dotnet.md` too. |
| `services.md` | Hosts, workers, scheduled or queued jobs, interprocess communication, service lifetimes, remote calls or recovery | Include storage and client guides wherever effects cross those boundaries. |
| `durable-files.md` | File identity, imports, exports, publication, retained reports, backups, restore, cleanup or file-based recovery | Include the data or service guide if another component relies on the artifact. |
| `database.md` | Persistent records, mappings, queries, migrations, transactions, consistency or concurrency | Identify the actual provider from configuration, registration and schema. |
| `sqlite.md` | SQLite connections, migrations, locking, backup or restart | Always include `database.md`. |
| `sqlserver.md` | SQL Server connections, migrations, permissions, isolation or restore | Always include `database.md`. |

**If guidance is missing**, name the guide and the evidence of applicability. Use the installed common checks and any authoritative local equivalent. Record exactly what was covered, what remains unverified and how to settle it. Keep mandatory evidence open. Continue unaffected work. Do not fetch a different release, activate modules, change a profile or silently classify a missing guide as inapplicable.

For example, a desktop selector that triggers a queued write can require presentation, runtime, worker, database and provider checks together. Determine the provider from the actual deployment. A shared solution containing several providers does not make all of them relevant to every operation.

## Choose the right workflow

Before substantial systems design, architecture decisions or refactoring, use `domain-analysis` to check what the project knows about each affected business decision. Also use it when business meaning is unclear or changes. Reuse current answers. Routine work with established rules needs no interview. Keep the requested scope and return the evidence to the calling workflow. The project profile can require strategic Domain-Driven Design and point to a project-owned domain record.

| Request | Begin with | Pass on |
| --- | --- | --- |
| Establish domain knowledge or clarify a business decision | `domain-analysis` | Rule IDs, contexts, contrasting examples, sources and which decisions can proceed |
| Assess ownership, dependencies or a design | `architecture-review` | Boundary map, guarantees and counterexamples |
| Find defects or review a correction | `code-review` | Findings, affected readers, evidence and open proof |
| Evaluate an interaction or interface | `ui-review` where installed | Journey, transitions, user impact and reproduction |
| Decide whether to restructure | `refactor-planning` | Justification, alternatives and preservation boundary |
| Turn an outcome into staged work | `implementation-plan` | Durable stages, decisions, checks and rollback |
| Carry out authorised stages | `plan-runner` | Changed proposal, actual verification, dispositions and progress |
| Reconcile claims and current behaviour | `documentation-refresh` | Corrected claims, implementation gaps and evidence |
| Pause or transfer work | `handoff-generation` | Verified state, explicit holds and next safe action |

Use related skills when their decisions are needed. Reuse an existing plan or review record. Avoid starting a second execution loop. Check availability before invoking a skill. Where a needed capability is missing, report its effect on the task and continue work that remains supported.

## Which rules can block work?

| Level | Authority | How to apply it |
| --- | --- | --- |
| Hard requirement | Integrity, safety or evidence obligation | Preserve it. Stop dependent work on a conflict and report the two sources and the consequence. |
| Project requirement | Explicit project decision, contract, user constraint or binding plan | Enforce within its scope, including stricter acceptance and environment rules. Only the responsible authority can change it. |
| Strong default | Recommended way to meet a goal | Use unless concrete evidence justifies an exception. Record the alternative and its consequences. |
| Advice | A useful option or preference | Label as optional. Advice alone never blocks. |

Procedures below describe the normal workflow. Standards label binding invariants and defaults. Resolve routine engineering choices within authority. For an unresolved material choice, collect decisions already made, name the affected stage, give options, costs and a recommendation, and ask the decision owner before dependent changes. Continue independent authorised work.

## Completion

A stage can close when the agreed outcome is demonstrated on the current proposal, required checks and independent reviews are accounted for, blockers have evidenced dispositions, and affected documentation and the plan agree. Record any unmet condition and a precise resume point. Keep release, live-environment and desktop obligations visible under their own milestones.
