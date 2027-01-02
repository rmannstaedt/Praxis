# Project context

Use the applicable `AGENTS.md` for local instructions when present. Follow the project’s relevant links, including any existing profile it links to. A separate profile is optional. Read an existing `.agents/project-profile.md` or `.ai/project-profile.md` when the project uses it as an entry point and it is relevant to the task.

1. Use the skill for the requested job. Read the selected skill's sibling `references/project-guidance.md` if present. That file belongs to this project. Check its applicability against the current repository and task. Keep examples and instructions for other projects out of the decision. Follow its current links to commands, examples, restrictions, decisions and relevant local standards. Verify old paths before using them.
2. Use the project’s declaration and verification guidance where relevant. Read `.agents/framework.lock.json` only when the task depends on what Praxis installed, such as confirming the installed framework version, inspecting a managed file, or investigating an update. Read only the fields needed for that task. Use [engineering standards](standards.md) and the [review policy](policy.md). Keep SDK selections, supported provider versions and tool commands local.
3. For each outcome keep the requirement, responsible component, affected readers, verification, limitations and remaining obligations together. Use stable IDs from the project. Carry this evidence between plan, reviews, corrections, documentation and handoff. Link one existing record instead of copying mutable status across documents.

Discover the repository’s own standards, including `.agents/standards/`, earlier `.ai/standards/`, local instructions and decision records, even when no companion links to them. Establish which are current, compare each applicable requirement and preserve stricter obligations. Compare the applicable local instructions with current declarations when present and report any conflicting rule to its owner. Record and resolve conflicts with the owning authority before accepting affected work.

Follow any `.agents/README.md` or other entry points the project already uses for architecture, constraints, decisions, progress and handoff. Check the current `.agents/context/` or legacy `.ai/context/` when present. Follow the project’s numbered and named rule catalogues, domain records, UI and CLI contracts, release holds and verification evidence as applicable. Read the latest matching record and note what remains unknown if a document is absent or outdated.

When switching from an existing skill bundle, compare the previously active entry and its references with the replacement before relying on the replacement for affected work. Trace every local requirement to an active source such as a standard, plan, profile or project companion. A retained file must also be reachable from the selected client. If a local rule survives only in the outgoing skill, record its obligation, trigger and evidence in project-owned guidance with the maintainer’s authority. Keep the existing workflow for that requirement until coverage is established. Resolve competing instructions using the review policy and ask only for material decisions not already made.

Before substantial systems design, architecture decisions or refactoring, use `domain-analysis` when available, or apply the same questions directly. Check what the project knows about each affected business decision. Also use it when business meaning is unclear or changes. Establish the terms, decision owner, normal example, exception and consequences. Reuse current answers. Routine work with established rules needs no interview. Keep the requested scope and return the evidence to the calling workflow. The project’s instructions can require strategic Domain-Driven Design and link to a project-owned domain record.

## Related skills when available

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
