# Shared engineering standards

Use the [authority levels](start.md). Apply the sections relevant to the proposed behaviour.

## Standards index

| Work | Required reading in this file |
| --- | --- |
| Any change | State, contracts, boundaries, evidence and the applicable Review Checklists |
| C# implementation or review | Comments and XML Documentation, plus the C# coding and tooling standards in the .NET module |
| Design, refactoring or ownership | Architecture Principles and Layer contracts for layered systems |
| Identity, import, business history or external sync | Domain Data Integrity Standards |
| Permissions, privacy, external input or deployment | Security and Boundary Standards |
| New or expanded use of cryptography or checksums | [Before introducing cryptography](#before-introducing-cryptography) and [Cryptography and verification](#cryptography-and-verification) |
| Any verification decision | Testing and Verification Standards and the [review policy](policy.md) |

Use the [module table](start.md) for all matching specialist standards. Read the actual clauses behind each checklist item. A project may add stricter requirements. An exception requires explicit authority, a bounded reason and evidence. Silence in a project profile never removes a shared requirement.

## State and contracts

**Hard requirement.** Identify the owner of every consequential decision and the authoritative state it uses. A successful result must establish the guarantee its caller relies on. Distinguish accepted, partial, refused, failed, cancelled and uncertain outcomes wherever they lead to different actions. Show what is visible after interruption. Never claim completion from progress alone.

Trace identity through creation, conversion, storage, retry, read and publication. A reference identifies a record. A snapshot preserves values at a particular event. Test a rename, deletion, duplicate delivery and stale projection where applicable. A regenerated display label cannot safely identify a durable record. Show how a derived view is invalidated and rebuilt from its owner.

## Boundaries and failure

**Hard requirement.** Preserve data integrity and project access boundaries across components. Validate external input at the responsible boundary. Check who can schedule, observe and perform the operation. Keep private data out of diagnostics and fixtures. Establish which effects are committed, who can retry and what must be reconciled first. Do not retry an uncertain effect without proof of safe replay.

**Strong default.** Keep state transitions and their validation together. Make lifetimes, resource limits, cancellation, ordering and cleanup explicit. Prefer one owner for a policy and a small contract that allows meaningful substitution. Assess cohesion by reasons to change and dependency direction. Splitting a decision across helpers can be as costly as combining unrelated policies. A constructor count alone establishes neither problem.

## Complexity, duplication and dead code

**Strong default.** Treat cyclomatic complexity as an advisory signal. Use the project's configured thresholds. Compare the whole operation before and after a proposed refactor, including its callers and helpers. Prefer clear ownership and visible ordering. Keep a cohesive method together when extracting parts would obscure state changes, introduce flags or make failure and recovery harder to follow. Check consequential paths even below a threshold.

Distinguish duplicated implementation, duplicated knowledge and intentional repetition. Look for independent expressions of the same decision even when a clone detector finds nothing. Prefer one authority per rule. Where separate implementations are necessary, test both against the same examples at the boundaries. Retain checks at distinct times or trust boundaries and read fresh state at each one.

Before removing apparent dead code, trace entry points, configuration, dynamic consumers and compatibility obligations. A lack of observed execution alone cannot establish that removal is safe.

## Verification

**Hard requirement.** Record the exact revision and environment, checks performed, failures, skips, unavailable prerequisites and evidence locations. Preserve project restrictions on desktop use, live data and real services. A passing substitute cannot establish behaviour specific to a different engine or environment.

**Hard requirement.** Create a dedicated scratch subdirectory for each verification run under the current user's system temporary directory or the project's established temporary or artifacts area. Use a location that fits the checks and the project's conventions. If neither location meets a check's path requirements, use an existing scratch area that does. Apply this rule across languages and build tools.

Save only the reports needed to document or reproduce the checks in the project's existing verification folder. After saving those reports, remove the run's disposable files and directories when verification finishes, including after a failed or cancelled run.

**Strong default.** Use disposable, deterministic fixtures. Control clocks, randomness and scheduling. Demonstrate the failing case on the old behaviour, the correction and a neighbouring success path. Include the first reader that acts on the result. Prove the final observable state after restart or cancellation where relevant. Check builds, dependency locks and generated output when their inputs change. Record versions and comparable measurements for performance claims.

**Advice.** A compact state table often clarifies which operation owns recovery and which outcomes can safely be retried.

## Selecting evidence

**Strong default.** Choose the smallest check that can actually fail for the suspected reason. Combine evidence when one layer cannot show the whole outcome.

| Claim | Useful evidence | What to challenge |
| --- | --- | --- |
| A dependency or contract is enforced | Effective build inputs, compiler, static analysis, dependency graph and diagnostics | Excluded projects, generated code, configuration-specific rules and suppressed warnings |
| A rule is correct | Boundary examples based on requirements, invalid inputs, competing causes and an unaffected control | Expected values computed by the same logic as the implementation |
| Components agree | Contract tests for each implementation and an integration test across the actual boundary | A substitute hiding paging, transaction, lifetime or timing differences |
| A workflow is safe | End-to-end sequence with interruption, cancellation, recovery and a consequential reader | Checking only a status code, screen message or intermediate file |
| A person can complete a task | Permitted interaction, rendered output, accessible state and persisted result | A screenshot offered as proof of focus, editing, responsiveness or recovery |
| A change meets capacity needs | Comparable workload, hardware, duration, throughput, memory, queue depth and tail latency | A faster happy path bought with unbounded buffering or starving other work |

For a shared decision, vary competing inputs and assert precedence. Use at least one test that could reject a plausible incorrect implementation. Confirm setup, actual assertions, test discovery, filters, skip counts and cleanup. Isolate time, locale, files, users and shared processes. Keep independent evidence distinguishable from the implementation author's own checks. Preserve the project's explicit review obligations.

## Inputs, diagnostics and deployment

**Strong default.** For each external input identify its owner, allowed scope, units, encoding, bounds and meaning of missing or repeated values. Check validation before a consequential effect. Follow identity and selection through deferred execution, especially when a less privileged user requests work carried out by a different identity.

Trace errors through exception or result conversion, logs, status and recovery. Keep the operation and attempt distinguishable. Use safe identifiers, redact sensitive fields, bound log volume and verify support can reconstruct what happened without private payloads. Check whether diagnostics failing changes the promised outcome.

For dependencies, generators and build tools identify the actual resolved versions, sources, licence constraints, maintenance status, compatibility and update owner. Compare an isolated clean build with the intended installed layout. Verify configuration, ownership of created files and preservation of user data through the supported install, upgrade, repair and removal paths. Keep user acceptance and any separate deployment decision visible.

## Comments and XML Documentation

**Hard requirement for C# in every profile.** Check each authored declaration, including each authored part of a partial type. Exclude only generated output. Put the header immediately above the declaration, before any attributes or XML documentation. XML alone does not satisfy the header rule.

- Give each authored C# class, interface, enum, and record a short `//` header explaining its responsibility and why it exists. Include nested types, authored migrations, and test helpers.
- Put a short `//` comment above a public method when its purpose or caller expectations need explanation. Cover meaningful side effects and guarantees. A trivial method with a clear name and body can stand on its own.
- Use inline comments to explain non-obvious algorithms, transformations, invariants, data ownership, and ordering decisions. Explain which constraint a future change needs to preserve and why.
- Use concise XML documentation when IntelliSense or generated API documentation needs to expose an important public contract or safety guarantee.
- Review affected comments and data-flow descriptions whenever behavior, data ownership, or sequencing changes. Update or remove stale explanations in the same change.

Use XML documentation for important public interfaces, services with ambiguous ownership and contracts relied on across layers. Check IntelliSense promises against callers, error handling, cancellation, ownership and tests. Do not generate boilerplate.

For **Full** code review inventory all authored C# declarations across production, tooling, migrations and tests. For **Focused** review inventory changed and affected declarations. Record counts, exclusions, evidence and every gap. Check the explanation against the actual code. Report missing, empty, misleading or name-only headers as violations with the file, line, symbol, consequence and correction. A green build or an automated count cannot establish accuracy. A missing required comment prevents a clean review. Repair within implementation authority or carry the finding forward explicitly.

## Architecture Principles

Use this section when making or reviewing changes that affect structure, layer boundaries, ownership, dependencies, runtime topology, maintainability, safety guarantees, or broad refactoring.

These principles are reusable across C#/.NET projects. Apply them proportionally. A small console utility does not need the same layout as a large WPF application with services, but both need clear ownership and code that can be changed safely.

### Purpose

The goal is not architectural ceremony. The goal is a system whose responsibilities are clear, whose safety and correctness guarantees are enforceable, and whose future changes do not require guessing where behavior belongs.

Good architecture should:

- make ownership obvious;
- make unsafe behavior hard to express;
- keep policy above implementation details;
- keep implementation details below policy;
- keep UI mechanics separate from backend execution;
- preserve security and trust boundaries;
- make tests meaningful rather than fragile;
- make the next likely change safer.

### Architecture style

Check the project's adopted architecture in its standards, profile and recorded decisions. Clean/Layered Architecture, SOLID and MVVM for WPF are binding wherever adopted. Require explicit approval for any exception. A missing profile cannot relax existing obligations.

For non-trivial business applications, Clean/Layered Architecture is the default unless the project profile says otherwise:

```text
Domain/Core has no inward dependencies.
Application -> Domain/Core.
Infrastructure -> Application + Domain/Core.
Presentation -> Application + Domain/Core.
Executable hosts compose Application + Infrastructure + Presentation as needed.
```

Small tools may collapse these into fewer projects or folders, but responsibility boundaries still apply. Do not put business policy, workflow decisions, persistence details, UI mechanics, and OS integration into one class merely because the project is small.

Vertical-slice or feature-folder architectures are acceptable when the project profile chooses them, provided that business rules, external integrations, persistence details, UI mechanics, and host composition remain intentionally separated.

### Layer ownership

#### Domain/Core

Domain/Core contains core concepts, business rules, value objects, domain services, and invariants.

Domain/Core must not depend on WPF, WinUI, WinForms, ASP.NET, filesystem APIs, registry APIs, network APIs, database APIs, operating-system APIs, JSON/XML/SQL/EF Core/HTTP/named-pipe transport details, logging frameworks, dependency-injection frameworks, CLI, host, installer, or deployment concerns.

Domain/Core should remain understandable without knowing how the application is hosted, displayed, persisted, transported, or deployed.

#### Application

Application owns use cases and workflow policy.

Application may own command/query/use-case orchestration, validation coordination, business workflow sequencing, result models, status models, application-level security policy, retry/resume/cancellation semantics for application workflows, and abstractions for external capabilities.

Application decides what should happen and in what order. It may define interfaces for external capabilities, but it must not depend on concrete Infrastructure or Presentation implementations.

#### Infrastructure

Infrastructure implements technical details: filesystem/path access, serialization, database implementations and migrations, EF Core DbContexts, HTTP clients, cryptography integration, Windows services, registry, event log, named pipes, OS APIs, external processes, logging sinks, artifact writers, report writers, and caches.

Infrastructure may enforce low-level safety mechanics, such as path validation and atomic write behavior, but it must not become the hidden owner of business policy or workflow decisions.

#### Presentation

Presentation owns user interaction and presentation state: views, screens, dialogs, navigation, ViewModels or presenters, commands, validation display, selection, filtering, sorting, progress display, and UI-specific interaction mechanics.

Presentation may request work, display work, and control interaction. It must not perform durable backend execution such as transfer, hashing, verification, finalization, database migrations, long-running jobs, or service-owned processing.

#### Executable hosts

Executable hosts compose and run the system. Hosts include console apps, WPF applications, Windows services, ASP.NET hosts, worker services, test harnesses, and installer/bootstrapper entry points.

Hosts may reference Application, Infrastructure, Domain/Core, and Presentation as needed for composition. They should not become owners of workflow policy, business rules, or persistence semantics.

### Runtime boundaries

Runtime boundaries must remain explicit, intentional, and safe.

When the project has multiple runtime actors, identify which component may accept user intent, authorize work, coordinate work, execute work, observe progress, mutate durable state, publish results, and recover after interruption.

A component must not silently gain authority to command another component, mutate another component's data, bypass trust checks, or treat an implementation artifact as proof of success.

### Workflow and state ownership

Workflow state should have one clear owner.

- UI state belongs to Presentation.
- Use-case state belongs to Application.
- Durable job state belongs to the component responsible for job execution and recovery.
- Database schema state belongs to the persistence component and migration policy.
- External system state belongs behind an adapter boundary.

State transitions should be explicit for workflows, jobs, tasks, imports, exports, background operations, UI screens, and database migrations.

Do not represent bounded workflow state as arbitrary strings inside the application. Use enums, discriminated result models, or dedicated value types.

### Design principles

Use SOLID to clarify ownership, not to add ceremony.

Prefer simple components with one clear reason to change, cohesive design over both god-classes and excessive micro-class fragmentation, composition over inheritance unless inheritance expresses a stable `is-a` relationship, explicit dependencies over service locators, domain/application types over raw transport/persistence/UI DTOs, and meaningful abstractions at real boundaries.

Avoid broad managers that mix policy, persistence, UI, and side effects; helper classes that become dumping grounds; premature interfaces for every class; factories or base classes with no real ownership value; pass-through layers; and moving code into Infrastructure merely because it touches a technical API while the decision itself is business policy.

### Abstraction and decomposition

Before introducing a new abstraction, ask what responsibility it owns, which layer owns it, what policy/boundary/lifecycle/guarantee it protects, what substitution or test seam it provides, and whether it makes the code clearer or only more indirect.

Before splitting a class, ask whether there are multiple reasons to change, a real boundary between responsibilities, an independently meaningful extracted part, simpler callers, and a clearer workflow.

Before consolidating classes, ask whether they represent one concept that was falsely decomposed, always change together, have nearly identical inputs/outputs/lifecycles/names, or create orchestration complexity mainly because too many tiny collaborators must be stitched together.

Small classes are good when they have clear names, stable responsibilities, useful boundaries, independent tests, or meaningful substitution points. Large classes are acceptable only when they represent one coherent responsibility and do not mix unrelated policy, implementation, UI, persistence, security, and orchestration concerns.

### Dependency injection

Dependency injection is the normal composition mechanism, but it does not remove responsibility concerns.

Large constructors are design signals, not automatic findings. A large constructor is acceptable when the class is an explicit orchestrator/composition-facing service, dependencies are at appropriate abstraction levels, dependencies align with one coherent responsibility, collaborators are meaningful and stable, and tests remain understandable.

A large constructor is suspicious when dependencies come from unrelated layers or concerns, some dependencies are only needed by one unrelated method, the class is coordinating work that belongs elsewhere, the dependency set reveals mixed ownership, or the class is hard to test because it has too many behavior axes.

### Architecture decisions

Document non-obvious architecture decisions in the repository's chosen location, usually `docs/decisions/` or `.agents/context/decisions.md`.

Document decisions when they affect dependency direction, project layout, runtime topology, persistence format, database technology, security boundary, job/workflow ownership, UI architecture, public contracts, migration, or compatibility.

Do not turn local code smells into architecture findings unless they point to a larger boundary or ownership problem. Do not turn architecture concerns into broad rewrites without a refactor plan.

### Design drift checklist

Before accepting a structural change, check:

- Did Domain/Core gain infrastructure, OS, UI, transport, JSON, logging, DI, or filesystem concerns?
- Did Application gain concrete Infrastructure, UI, database, or host implementation details?
- Did Infrastructure start making business, validation, security, or workflow-outcome decisions?
- Did Presentation gain long-running execution, persistence, transfer, verification, finalization, database, or service-owned logic?
- Did a host become a hidden owner of business workflow?
- Did a new abstraction make the code clearer, safer, or more testable, or only more indirect?
- Did decomposition create coherent components or a proliferation of overlapping miniature services?
- Did consolidation improve cohesion or create a broader mixed-responsibility class?
- Did the change preserve runtime authority, trust, and communication boundaries?
- Did the change make the next likely change easier and safer?

## Layer contracts for layered systems

Keep these boundaries even when the roles share one process or project. Apply technology and workflow clauses when the corresponding feature exists. Preserve existing behaviour unless the owner explicitly approves changing it. Never add layers for hypothetical needs.

### Core Architecture

Allowed dependency direction:

```text
Domain has no inward dependencies.
Application -> Domain.
Infrastructure -> Application + Domain.
Presentation -> Application + Domain.
Executable hosts compose Application + Infrastructure + Presentation as needed.
```

Dependency direction protects policy from implementation details.

Higher-level policy must not depend on lower-level technical mechanisms. Lower-level implementation must
not quietly become the owner of business, workflow, or safety policy.

### Layer Ownership

#### Domain

Domain contains core domain concepts, domain rules, and invariants only.

Domain must not depend on:

- WPF;
- file-system APIs;
- JSON or JSONL persistence;
- Windows services;
- SMB;
- HTTP;
- named pipes;
- operating-system details;
- logging frameworks;
- dependency-injection frameworks;
- UI or CLI concerns.

Domain should remain understandable without knowing how the system is hosted, displayed, persisted,
transferred, or executed.

#### Application

Application owns:

- workflows;
- validation coordination;
- plan generation;
- sync policy;
- orchestration;
- verification coordination;
- finalization policy;
- report/result models;
- application-level safety gates;
- abstractions for external concerns.

Application decides what should happen and in what order.

Application may define interfaces for external capabilities, but it must not depend on concrete
Infrastructure or Presentation implementations.

#### Infrastructure

Infrastructure implements technical details, including:

- filesystem access;
- hashing;
- JSON/JSONL persistence;
- manifest and artifact writing;
- endpoint-work artifact stores;
- endpoint-work roots;
- reports;
- OS-specific behavior;
- transport or host integration details.

Infrastructure must not decide sync policy.

Infrastructure may enforce low-level safety mechanics, but it must not become the owner of application
workflow decisions.

#### Presentation

Presentation contains:

- WPF Views;
- ViewModels;
- commands;
- UI state;
- profile and folder-pair editing;
- plan review;
- filtering;
- progress display;
- report display;
- UI-specific interaction mechanics.

Presentation depends on Application abstractions rather than concrete Infrastructure.

Presentation may request work, display work, and control user interaction. It must not perform backend
execution work such as transfer, hashing, verification, finalization, durable job execution, or
endpoint processing.

#### Executable Hosts

CLI, service host, and WPF executable are composition/execution hosts.

They may reference Application, Infrastructure, and Domain to wire the application.

Executable hosts should compose and run the system. They should not become owners of workflow policy
or domain rules.

### Model, projection and import

Domain owns entities, enums and identity. Keep EF annotations, SQL, import mechanics, UI state and projections outside it. Application owns use cases, options, validation, DTOs, edit models and reusable view/filter semantics. Infrastructure owns EF Core, migrations, storage, import parsing and UI-state persistence. Presentation owns the navigation catalogue, selection, layout, grouping, display and commands. The WPF executable wires the layers and keeps keyboard routing, hit testing, column plumbing, scrolling, dispatcher timing, double-click, Enter and visual measurements in the view. Keep policy, projection, imports and persistence out of code-behind.

For catalogues document and preserve the actual invariants before changing a model. For example, when `Disc.Id` is an internal key and `Disc.DiscIndex` a required unique display number (`CD`), child tracks reference the former. Keep filing, media and audio metadata at the owning disc level. Preserve internal unknown enum values and the specified blank display mapping. Protect persisted category names and layout keys. When a quoted, semicolon-delimited Windows-1252 CSV seeds a SQL Server store, preserve encoding, delimiter, quoting and import-only status. Do not silently change the system of record. Require approval before changing any such contract.

### View And Projection Ownership

- The application projector owns persisted-domain to display row projection and user-visible view/filtering rules.
- The repository owns persistence access, not display decisions.
- ViewModels own presentation state, commands, selected view state, row loading, grouping, sorting, and selected rows.
- The column layout view model and related layout policy own result-grid column visibility, order, widths, indentation, and title header behavior.
- WPF code-behind may implement framework mechanics required to make the view behave correctly.

If a change feels like it belongs in more than one place, stop and identify the ownership before editing.

### Simplicity Rules

- Prefer small classes with explicit names.
- Prefer explicit orchestration over hidden magic.
- Prefer composition over inheritance.
- Prefer focused collaborators over broad base classes.
- Keep helper methods close to the behavior they support until repetition or ownership pressure justifies extraction.
- Review every new dependency for layer direction and responsibility drift.
- Do not introduce abstractions unless they clarify ownership, isolate dependencies, or remove real duplication.
- Do not split code only because a file is long; split when responsibilities or reasons to change diverge.
- Do not centralize unrelated behavior merely to reduce file count.
- Do not over-normalize architecture at the cost of understandability.

### Architectural Warning Signs

Watch for:

- a ViewModel gaining persistence knowledge
- a repository gaining display or grouping rules
- Application services referencing WPF types
- Domain types depending on infrastructure or presentation details
- the main window code-behind gaining business/application decisions
- the application projector accumulating unrelated rules without clear structure
- repeated logic appearing in multiple layers
- a change requiring edits in many unrelated files
- a bug recurring because ownership is unclear

When these appear, consider using:

- `architecture-review` skill
- `refactor-planning` skill

### Review Questions

Before making architecture-relevant changes, ask:

- Which layer owns this responsibility?
- Which direction should this dependency point?
- Is this a domain rule, application rule, presentation rule, persistence detail, or WPF mechanic?
- Does this abstraction clarify ownership or merely add ceremony?
- Does this change preserve user-visible behavior?
- Could this change break persisted UI state, import assumptions, or catalog identifiers?
- What verification would prove this change is safe?

### Escalation

Use the `architecture-review` skill when:

- layer boundaries may be drifting
- ownership is unclear
- a change touches multiple subsystems
- a large class or service may have multiple responsibilities
- you need a design sanity check before continuing

Use the `refactor-planning` skill when:

- architecture review finds structural drift
- a persistent bug suggests unclear ownership
- the current structure makes the next change harder than it should be
- a refactor may be needed, but the smallest safe approach is not obvious

### Design Principles

Use SOLID to clarify ownership, not to add ceremony.

Good design in the system should:

- make ownership obvious;
- make unsafe behavior hard to express;
- keep workflow policy above implementation details;
- keep implementation details below policy;
- keep UI mechanics separate from backend execution;
- keep verification and finalization guarantees explicit;
- make tests meaningful rather than fragile;
- make the next likely change safer.

Avoid both extremes:

- broad god-classes that own too many responsibilities;
- excessive micro-class fragmentation where a coherent concept is scattered across many tiny, overlapping classes.

A class, service, interface, or abstraction should exist because it expresses a real responsibility, boundary,
policy, substitution point, lifecycle, or test seam.

It should not exist merely because a pattern suggests it.

### Abstraction and Decomposition Principles

A consumer that needs durable evidence must require that capability in its constructor.
For example, maintenance requires a complete active-job inventory. A best-effort list in a view can
omit unavailable rows. Substituting it for complete inspection could hide a writer.
Keep one adapter when several roles use the same underlying resource. Specify in the
contract which optional observations may be rebuilt, and exercise behavior shared by
production adapters and test doubles with the same boundary cases.

Before introducing a new abstraction, ask:

- What responsibility does this abstraction own?
- Which layer owns it?
- What policy or boundary does it protect?
- What guarantee does it express?
- What substitution or testing need does it satisfy?
- Would the code be clearer with this abstraction, or only more indirect?

Before splitting a class, ask:

- Are there multiple reasons to change?
- Is there a real boundary between the responsibilities?
- Will the extracted part be independently meaningful?
- Will callers become simpler or more complicated?
- Will the workflow become clearer or more scattered?

Before consolidating classes, ask:

- Do these classes represent one concept that was falsely decomposed?
- Do they always change together?
- Do they have nearly identical inputs, outputs, names, or lifecycles?
- Is orchestration complex mainly because too many tiny collaborators must be stitched together?
- Would a cohesive component, class hierarchy, strategy family, or domain model express the design more clearly?

Small classes are acceptable when they have clear names, stable responsibilities, useful substitution points,
independent tests, or meaningful architectural boundaries.

Large classes are acceptable only when they represent a coherent responsibility and do not mix unrelated policy,
implementation, UI, persistence, and orchestration concerns.

### Dependency Injection Principles

Dependency injection is the normal composition mechanism, but it does not remove responsibility concerns.

Large DI constructors are design signals, not automatic findings.

A large constructor is acceptable when:

- the class is an explicit orchestrator or composition-facing service;
- dependencies are at appropriate abstraction levels;
- dependencies align with one coherent responsibility;
- collaborators are meaningful and stable;
- tests remain understandable.

A large constructor is suspicious when:

- dependencies come from many unrelated layers or concerns;
- some dependencies are only needed by one unrelated method;
- the class is coordinating work that belongs in another service;
- the dependency set reveals mixed ownership;
- the class is hard to test because it has too many behavior axes.

### Design Drift Checks

Apply the [review policy](policy.md) at each implementation boundary.
One decision has one authority across normal execution, retry and recovery. Trace direct dependencies
and the meaning of the evidence each consumer accepts. A layer check alone cannot establish this.

Before accepting a structural change, check:

- Did Domain gain infrastructure, OS, WPF, transport, JSON, logging, dependency-injection, or filesystem concerns?
- Did Application gain concrete Infrastructure or UI implementation details?
- Did Infrastructure start making sync-policy, validation-policy, or workflow-outcome decisions?
- Did Presentation or WPF code-behind gain transfer, hashing, verification, finalization, persistence, or durable job execution logic?
- Did a ViewModel start depending directly on concrete Infrastructure?
- Did CLI code duplicate workflow policy that belongs in Application?
- Did endpoint code gain arbitrary command execution, bypass trusted-orchestrator authorization, or bypass restricted-path policy when enabled?
- Did orchestrator-side planning/submission bypass suspicious-batch safety gates?
- Did the change preserve the staged workflow and checksum proof model?
- Did a new abstraction make the code clearer, safer, or more testable, or only more indirect?
- Did decomposition create coherent components, or a proliferation of overlapping miniature services?
- Did consolidation improve cohesion, or did it create a broader mixed-responsibility class?
- Did the change make the next likely change easier and safer?
- Did the change preserve runtime topology and communication boundaries?

### Review Escalation

Use the appropriate review mode:

- Use `code-review` for concrete bugs, contract problems, unsafe implementations, local SOLID issues, test gaps, and coding-standard violations.
- Use `architecture-review` for layering, ownership, topology, workflow design, dependency direction, and broad design drift.
- Use `refactor-planning` before implementing structural changes.
- Use `documentation-refresh` when architecture, safety rules, runtime topology, or durable project state changes.

Do not turn an architecture concern into a broad rewrite without a refactor plan.

Do not turn a local code smell into an architecture finding unless it points to a larger ownership or
boundary problem.

## Domain Data Integrity Standards

Use this section when a project has durable business data, financial records, audit history, billing, payments, external-system synchronization, imports, exports, or any workflow where one record's state must not be confused with another record's state.

These standards apply alongside `modules/database.md` when the data is database-backed and alongside `modules/durable-files.md` when the data is stored in files, reports, logs, JSON, PDFs, exports, or other durable artifacts.

### Purpose

The goal is to make durable business state hard to corrupt and easy to audit.

Review and design should make it clear:

- which durable entity owns each fact or state;
- which references identify exact entities;
- which values are display snapshots rather than references;
- which external identifiers are authoritative only inside an external system;
- how derived views avoid applying one entity's state to another entity;
- how migrations preserve or intentionally reset identity and lineage.

For business-critical data, descriptive similarity is not identity. A student name, date, time, plan title, filename, amount, or status label may help humans understand a row, but it must not be the only link used to apply invoice, payment, completion, audit, tax, import, export, or reconciliation state unless that value is explicitly unique, immutable, and documented as the domain identity.

### Core Principles

- Prefer stable identifiers for durable references.
- Treat names, titles, dates, times, amounts, descriptions, filenames, and formatted text as mutable or non-unique unless the domain explicitly proves otherwise.
- Store both a stable reference and an issued-time snapshot when old output must remain historically accurate.
- Make the authoritative owner of each state transition explicit.
- Do not infer financial, audit, billing, tax, payment, completion, reconciliation, printed, imported, exported, or finalized state from matching descriptive fields.
- Preserve identity through each transformation: UI model, use-case DTO, domain model, persistence entity, artifact writer, report, and read model.
- Make stale or missing references visible and safe. They must not silently attach state to the wrong entity.
- Tests for durable state must include collision scenarios where different entities share the same descriptive values.

### Stable Identity

A stable identity is a value that identifies exactly one durable business object for as long as any data may refer to it.

Good stable identities include:

- database primary keys when they are durable within the same database;
- immutable public IDs generated by the application;
- external-system IDs when the external system owns that entity and the local row records the mapping;
- natural keys only when the business domain guarantees they are unique, immutable, and normalized.

Weak identities include:

- display names and short names;
- addresses, emails, phone numbers, account labels, or customer-entered text;
- dates and times;
- prices, amounts, plan names, invoice titles, or product descriptions;
- filenames or generated report paths;
- compound keys built from mutable or non-unique descriptive fields;
- external IDs reused outside the boundary where they are authoritative.

Natural keys are allowed only when all of these are true:

- the domain says the value is unique and immutable;
- the application validates and enforces that uniqueness;
- persistence has a matching uniqueness constraint where practical;
- the key cannot change because of ordinary user editing, localization, formatting, import cleanup, or external-system refresh;
- collision and rename/edit cases are tested.

If any of those conditions are not true, use a surrogate or generated stable identity and treat the natural value as display data.

### References Versus Snapshots

References and snapshots solve different problems. Do not substitute one for the other.

A reference points to a current durable entity. It is used for ownership, lineage, locking, updates, joins, permission checks, reconciliation, and state application.

A snapshot preserves what was true when an action happened. It is used for invoices, receipts, reports, exports, audit history, legal/tax documents, and old UI display that must not change when current catalog data changes.

Many business workflows need both:

- the reference answers "which exact thing was this about?";
- the snapshot answers "what did the user/customer see or agree to at that time?"

Examples:

- An invoice line should reference the exact local lesson, plan/catalog identity, customer/student, and invoice it belongs to, while also storing issued-time display text and price.
- A payment record should reference the exact invoice or receivable it settles, while preserving payment-time method, amount, date, and external transaction label.
- A report row may display names and formatted dates, but the underlying persisted or reconstructable data should include stable source IDs when later actions depend on it.

### Authoritative State Ownership

For each important state, identify the owning entity and write path.

Ask:

- Which durable row or artifact owns this state?
- Which workflow is allowed to change it?
- Which components may only project or display it?
- Which state is copied for history, and which remains live?
- What happens if the source row is edited, deleted, refreshed from an external system, or recreated?

States that usually require exact ownership include:

- invoiced, issued, finalized, printed, paid, outstanding, credited, refunded, voided;
- completed, cancelled, skipped, rescheduled, deleted;
- imported, exported, reconciled, verified, published, archived;
- tax/VAT applicability and tax registration snapshots;
- plan/catalog identity, price, quantity, period, and commercial terms;
- user/account/customer/student ownership and authorization scope.

Applying any of these states by descriptive matching is a high-risk design. It can be acceptable only when the descriptive key is a documented, enforced stable identity.

### Lineage Through Transformations

Every transformation that carries durable business data should preserve the identifiers needed by later stages.

Review boundaries such as:

- UI display model to command/request model;
- command/request model to domain object;
- draft object to issued/final object;
- domain object to persistence entity;
- persistence entity to query/read model;
- local record to external API payload;
- external API response to local mapping;
- database row to PDF/report/export;
- migration source row to migrated row.

At each boundary, ask:

- Which IDs are required downstream?
- Were any IDs dropped because the display did not need them?
- Can a later component reconstruct identity only by matching descriptive fields?
- Are optional/default IDs allowed to become "unknown but accepted" state?
- Are foreign keys, indexes, uniqueness constraints, and nullability aligned with the domain contract?

If a component drops an ID that a later component needs to apply state safely, that is a data-integrity defect even if the current UI still displays correctly.

### External System Identity

External systems often have their own IDs. Treat them as scoped identities, not universal truth.

For each external ID, document or infer:

- which external system owns it;
- whether it is stable across edits, moves, imports, deletion/recreation, account changes, and calendar/file/folder changes;
- whether the local system owns a row mapped to it;
- whether local audit/billing state can outlive or intentionally diverge from the external object.

When external data is operational scheduling state and local data is billing/audit state, keep those authorities separate. External edits may update local operational rows only while the business state is still editable. Once a local row is billed, issued, paid, exported, reconciled, or otherwise auditable, later external edits must not silently rewrite that local audit state.

### Financial, Billing, Tax, And Audit Data

Financial and audit data require the strongest identity discipline.

For invoices, payments, credits, receipts, tax/VAT calculations, accounting exports, and issued PDFs:

- issued records must be immutable except through explicit corrective workflows;
- line items must reference the exact source entities they bill, credit, or settle;
- displayed names, descriptions, prices, taxes, addresses, account data, and payment terms should be issued-time snapshots when old documents must remain accurate;
- invoice numbers must not be consumed or skipped unless the domain explicitly records the failed/voided number;
- deleting or resetting test data must not be mistaken for a production correction workflow;
- payment state must belong to the exact invoice/receivable, not to rows that merely match amount, date, student/customer, or period;
- tax applicability must be based on the documented business rule and stored inputs, not accidentally on current settings if old invoices are viewed later.

Any review finding where money, tax, invoice, payment, credit, receipt, issued document, or audit state can attach to the wrong durable entity should be treated as Critical unless the impact is clearly bounded to disposable test data.

### Database And Persistence Expectations

When persistence is database-backed:

- use explicit primary keys, foreign keys, unique constraints, and indexes where the database should enforce identity or relationship rules;
- make required references non-nullable once the workflow needs them;
- do not rely on optional/default ID values such as `0`, empty strings, or nulls in finalized records unless they represent a documented legacy or unknown state;
- align EF Core entity fields, domain models, DTOs, migrations, and repository projections so identities are not lost;
- review generated migrations for identity/lineage loss, not only for destructive operations;
- add migration tests when real durable data must be preserved;
- add collision tests for repository queries that apply status or find related records.

When persistence is file/artifact-backed:

- include stable source IDs in durable machine-readable artifacts when future actions depend on them;
- do not use filenames, display headings, or formatted text as the only durable relationship unless they are documented stable IDs;
- preserve enough lineage in reports/logs to diagnose which exact rows were acted on.

### Review Triggers

Apply this standard whenever a change:

- adds, removes, renames, or maps an ID field;
- changes a database schema, migration, DTO, entity, domain model, read model, or report model;
- creates, issues, finalizes, prints, pays, reconciles, imports, exports, deletes, or locks business records;
- groups, deduplicates, matches, joins, or correlates records;
- syncs with an external system;
- displays historical documents or old generated output;
- changes plan/catalog/customer/student/account/payment/tax data used by issued records;
- introduces fallback matching or "best effort" reconciliation;
- changes tests around persistence or durable state.

### Review Checklist

Before accepting a change involving durable business state, ask:

- What is the exact durable entity being changed, billed, paid, displayed, locked, deleted, imported, exported, or reconciled?
- What stable ID identifies it?
- Is that ID carried through every layer and persisted where needed?
- Are display fields treated as snapshots or live references deliberately?
- Can two different entities share the same name/date/time/title/amount/period?
- If yes, are there tests proving state does not cross between them?
- Does the database enforce relationships that the domain depends on?
- Does the application fail safe when a reference is missing, stale, deleted, or ambiguous?
- Are migrations preserving identities or explicitly documenting accepted data reset/breakage?
- Are external IDs scoped to the external system boundary and mapped to local durable IDs when local audit state matters?
- Does generated output preserve historical truth without depending on current mutable catalog/settings data?
- Would this design still be safe after rename, reschedule, duplicate, delete/recreate, import, sync refresh, retry, crash, or migration?

### Severity Guidance

- **Critical**: state involving money, tax, invoice, payment, credit, receipt, audit, finalization, deletion, or data ownership can attach to the wrong durable entity, be silently lost, or be reported falsely.
- **High**: important business state relies on mutable or non-unique descriptive matching, but the known impact is not financial/audit critical.
- **Medium**: identity is preserved today but contracts are loose, tests do not cover collisions, or future changes are likely to break lineage.
- **Low**: naming, documentation, or clarity issue around identity that does not currently threaten correctness.

When uncertain, treat identity ambiguity in durable financial or audit paths as a blocker until proven safe.

## Security and Boundary Standards

Use this section when changes involve authentication, authorization, secrets, credentials, tokens, keys, file paths, permissions, IPC, named pipes, network calls, uploads/downloads, external processes, installers/updaters, privacy, logging, encryption, trust boundaries, or dependency safety.

These standards apply proportionally to the project risk level. A local utility and a multi-user service have different threat models, but both need safe defaults and honest boundaries.

### Core principles

- Treat external input as untrusted until parsed, validated, and authorized when applicable.
- Keep trust boundaries visible in code, UI, logs, and documentation.
- Fail closed for safety- or security-affecting uncertainty.
- Use least privilege.
- Do not log or persist secrets accidentally.
- Do not rely on UI restrictions as authorization.
- Do not execute arbitrary remote or user-controlled commands.
- Do not report secure, verified, trusted, or authorized state unless the required proof actually exists.

### Threat model

For security-relevant changes, identify assets being protected, trusted and untrusted inputs, users/roles/processes involved, local machine boundaries, network or IPC boundaries, filesystem boundaries, database boundaries, external service boundaries, failure impact, and acceptable recovery behavior.

Document the threat model when the decision affects future maintenance.

### Secrets

Secrets include passwords, API keys, access tokens, refresh tokens, private keys, connection strings with credentials, recovery codes, signing keys, and sensitive certificates.

- Do not commit secrets.
- Do not put secrets in source code, sample config, logs, reports, telemetry, screenshots, or test output.
- Store secrets using the project-approved secret store.
- Mask secrets by default in UI and logs.
- Provide deliberate reveal/copy flows only when needed.
- Avoid passing secrets through broad configuration objects or generic dictionaries.
- Avoid storing secrets in durable artifacts unless the artifact is explicitly protected.
- Redact secrets in exception messages and diagnostics.

### Authentication and authorization

- Authenticate the caller/process/user before accepting sensitive commands across a trust boundary.
- Authorize the specific action, resource, and scope.
- Do not rely on UI hiding or disabled buttons as authorization.
- Distinguish unauthenticated, unauthorized, malformed, unsupported, and failed requests.
- Scope access by account, tenant, workspace, environment, machine, root path, or role where relevant.
- Use secure defaults when configuration is missing or ambiguous.

### Path and filesystem safety

Paths are external input unless created wholly by trusted code.

- Normalize and validate paths before safety-sensitive use.
- Resolve relative paths against an explicit base.
- Reject path traversal outside allowed roots.
- Check unexpected root changes, drive changes, UNC paths, symlinks, junctions, and reparse points where relevant.
- Treat casing and normalization differences intentionally.
- Do not assume a path remains safe after time passes; revalidate before finalization when the filesystem may change.
- Avoid broad recursive delete/copy/move operations unless roots and scope are explicit and tested.
- Do not place user data, logs, or databases under build output unless they are test artifacts.

### IPC and local process boundaries

For named pipes, sockets, file drops, registry signals, service control, or other IPC:

- Define who is allowed to send commands.
- Authenticate/authorize when crossing user, process, service account, or machine boundaries.
- Keep command sets narrow and explicit.
- Do not expose arbitrary command execution.
- Validate all payloads.
- Include correlation ids for traceability.
- Treat file-drop protocols as untrusted input until validated and claimed safely.
- Avoid leaving malformed or unauthorized requests in active processing locations.

### Network boundaries

- Use TLS for sensitive network communication.
- Validate certificates according to platform defaults unless the project has a documented trust model.
- Do not disable certificate validation to make development easier.
- Use explicit timeouts, cancellation, and retry policy.
- Do not retry non-idempotent operations unless replay is safe.
- Validate response structure and status before using data.
- Treat remote data as untrusted.
- Avoid logging full URLs when query strings may contain secrets.

### External processes

- Prefer structured argument passing over shell invocation.
- Do not concatenate command strings with untrusted input.
- Capture exit code, stdout/stderr as appropriate, timeout, cancellation, and diagnostic context.
- Treat output as untrusted input.
- Use allowlisted executable paths or project-approved tools when possible.
- Do not run external processes elevated unless necessary and approved.
- Do not treat process exit code 0 as full workflow success unless the contract proves the required outcome.

### Data privacy

- Collect and persist only what the project needs.
- Treat file paths, usernames, machine names, email addresses, document names, and free-text input as potentially sensitive.
- Redact or summarize sensitive values in shareable reports.
- Keep telemetry free of secrets, file contents, private messages, and unnecessary raw paths.
- Make exports, uploads, sharing, publishing, and external links explicit in UI.
- Honor retention and cleanup policies.

### Before introducing cryptography

**Hard requirement.** Treat a new cryptographic feature or a new use of an existing mechanism as a design decision. This includes content hashes, checksums used for verification, signatures, encryption, key management and certificate pinning. An advisory comparison becoming a reason to reject input is a new decision even if the algorithm stays the same.

Before writing code or changing a format, check whether a binding requirement or the project owner's explicit decision already covers this use. Cite it and stay within its scope. A rule about which algorithm to use applies once the need for that mechanism is established.

For an open choice, explain the trade-offs in plain language and obtain the owner's explicit agreement before implementing that part. A general request to build an importer or improve security leaves the choice open. Continue independent work. Keep a brief record in the plan, decision log or task notes.

1. **Purpose.** What could go wrong, who would be affected and at which step? Identify the required guarantee and who supplies the evidence. Distinguish accidental corruption, content identity, origin, confidentiality and permission to act.
2. **Choice.** Compare the proposed mechanism with the simplest design that meets the same requirements. If existing safeguards already suffice, recommend adding nothing. Explain what each option leaves unresolved and give a recommendation.
3. **Consequences.** State what happens when evidence is missing, stale or wrong. Who could be blocked and how could they recover? Identify affected readers, stored data, keys, backups and the cost of a future change. Plan how to preserve required guarantees through migration and rollback.
4. **Decision.** Record the owner, source, agreed scope and a check that demonstrates the outcome. Keep proposed, declined, experimental and approved uses distinct. Limit an agreed experiment to disposable data and its stated scope. Seek a separate decision before production use.

Explain any lasting commitment up front, even for a prototype. Once a check controls access or becomes part of a file format, changing it can require human review, migration and compatibility work. Do not assume a future assistant can undo it.

Routine use of an approved mechanism for its agreed purpose, ordinary collection hashing and running existing verification tools need no fresh decision. Preserve mandatory safeguards and existing protections throughout.

**Example.** A user wants to preview a package description. Which fields and paths can the reader safely display? A later step may need to establish that the package still matches the reviewed copy. Trusting its publisher raises a third question. Identify the evidence each step needs before proposing a check. A checksum supplied alongside the file can help detect accidental corruption. By itself it cannot identify the publisher.

### Cryptography and verification

- Use platform cryptography APIs and well-known algorithms.
- Do not design custom cryptography.
- If a transfer or verification is safety-relevant, use SHA-256 or stronger for content hashing unless compatibility or the system designer requires otherwise.
- Do not use MD5 or SHA-1 for security decisions.
- A matching digest is evidence of a content match. Establish the source and trustworthiness of the expected value separately.
- Use HMAC, digital signatures, authenticated encryption, or trusted transport when authenticity matters.
- Manage keys as secrets with rotation and storage policy.
- Distinguish integrity, authenticity, confidentiality, and authorization in contracts and UI text.

### Dependency and supply-chain safety

- Do not add production dependencies casually.
- Prefer established packages with clear maintenance, licensing, and security posture.
- Explain why a new dependency is needed and what alternatives were considered.
- Avoid packages for trivial functionality.
- Keep package versions consistent with project policy.
- Run vulnerability checks when the project profile requires them.
- Do not ignore package security warnings without documenting the reason and risk.

### Installers and updates

When the project has installers, updates, or deployment automation:

- Define install location, data location, log location, service account, privileges, and rollback behavior.
- Do not overwrite user data during update.
- Verify downloaded updates or packages when updates cross a trust boundary.
- Make elevation prompts and permission changes explicit.
- Preserve diagnostics for failed install/update/uninstall.
- Do not silently weaken file permissions to make installation easier.

### Review checklist

Before accepting a security/boundary change, ask:

- What trust boundary is crossed?
- Is the caller/user/process authenticated and authorized where needed?
- Are external inputs parsed and validated at the boundary?
- Are paths normalized, scoped, and revalidated before dangerous use?
- Are secrets kept out of source, logs, reports, telemetry, and UI by default?
- Does the change fail closed for unknown safety-affecting values?
- Can the change execute arbitrary commands or access arbitrary paths?
- Are destructive operations scoped and explicit?
- Are logs useful without leaking sensitive data?
- Does the [cryptography decision](#before-introducing-cryptography) cover this use, its failure behaviour and the cost of changing it later?
- Is cryptographic wording accurate about what is actually proven?

## Testing and Verification Standards

Use this section when adding, changing, reviewing, or selecting tests, build commands, verification commands, analyzers, formatters, CI checks, UI automation, performance checks, or manual validation.

The goal is confidence, not ritual. Prefer focused verification that catches real regressions over broad tooling that creates noise.

### Recommended default posture

For .NET projects, unless a stricter project rule or existing toolchain applies, use the following defaults. Other stacks use their own tools for the equivalent checks.

- Use xUnit for unit and integration tests.
- Use FlaUI for WPF UI automation only where real UI behavior must be tested end-to-end.
- Use EditorConfig for formatting and basic style consistency.
- Keep nullable enabled. Follow the coding standard for explicit exceptions.
- Prefer compiler warnings, nullable analysis, targeted analyzers, and meaningful tests over broad style gates.
- Do not require StyleCop, SonarQube, or similar broad analyzer gates by default.
- Treat external analyzers as advisory unless the project profile makes them required.

This is intentionally high-signal. Tools should help maintain readability, maintainability, correctness, and performance. They should not turn harmless style preferences into blocking work.

### Test levels

Use the lowest test level that proves the behavior.

Use unit tests for domain rules, validation, parsing/formatting, result models, state transitions, error mapping, deterministic calculations, and ViewModel command/state behavior.

Use integration tests for behavior crossing important boundaries: filesystem, database, serialization format, HTTP client/server contract, service/worker coordination, dependency injection composition, migrations, import/export, and artifact generation.

Use scenario/end-to-end tests sparingly for high-value workflows where confidence requires multiple layers to work together.

Use UI automation for critical WPF workflows, navigation and command wiring, accessibility/automation identifiers, and high-risk user-visible regressions. Avoid using UI automation for every ViewModel state transition.

### What to test

Add or update tests for non-trivial behavior changes, bug fixes, parsing and validation, data transformation, serialization and migration, retry/resume/cancellation behavior, failure and partial failure paths, authorization/path/trust boundaries, destructive operation safeguards, state machine transitions, public contracts, concurrency behavior where risk is meaningful, and UI state regressions that have happened before.

Do not rely on build success alone for safety-sensitive changes.

### Test quality

Good tests are readable, focused, and behavior-oriented.

- Prefer observable behavior over implementation details.
- Use clear test names that describe the scenario and expected outcome.
- Keep arrange/act/assert obvious.
- Avoid excessive mocking when it hides behavior or makes tests brittle.
- Prefer fakes or in-memory adapters when they express the behavior more clearly.
- Use real filesystem/database/provider tests when provider behavior matters.
- Use characterization tests before refactoring risky legacy behavior.
- Keep fixtures deterministic and isolated.
- Avoid sleeps in tests; use controllable time, explicit signals, or wait conditions.
- Do not make tests depend on local machine paths, user profile data, clock time, culture, network access, or test order unless explicitly intended.

### xUnit guidance

When using xUnit:

- Keep test classes focused by subject or behavior area.
- Use `Theory` for meaningful input variations, not for hiding unrelated cases.
- Use fixtures for expensive shared setup only when isolation remains clear.
- Avoid sharing mutable state across tests.
- Use temporary directories unique to each test or test class where filesystem tests need files.
- Use `IAsyncLifetime` for async setup/cleanup when appropriate.
- Make assertions specific enough to diagnose failure.

### FlaUI guidance for WPF

When using FlaUI:

- Prefer testing critical workflows, not incidental layout.
- Use stable automation ids.
- Wait for observable UI state, not fixed delays.
- Keep tests resilient to harmless visual changes.
- Avoid asserting exact coordinates, incidental control order, or theme details.
- Run UI tests separately from fast unit tests when they are slow or environment-sensitive.
- Capture useful diagnostics on failure when practical: screenshots, window title/state, key visible text, and logs.

### Build and command verification

The project profile should define standard commands. In the absence of project-specific commands, use the narrowest useful command.

Examples:

```text
dotnet build <solution-or-project> -nodeReuse:false
dotnet test <solution-or-project> -nodeReuse:false
dotnet format <solution-or-project> --verify-no-changes
```

Rules:

- Run relevant tests after meaningful source changes when possible.
- Run project/solution build after project-file or broad source changes when possible.
- Documentation-only changes do not require a build unless source/project files or generated docs changed.
- Do not claim verification passed unless it was actually run.
- If a command fails because of missing SDK, unavailable NuGet/network, locked files, environment restrictions, or OS constraints, report that clearly.
- Do not retarget the project merely to satisfy the local environment.
- Prefer `-nodeReuse:false` for command-line builds/tests to avoid leaving idle MSBuild worker processes behind.

### Analyzer and formatter policy

Use analyzers to catch real issues. Avoid analyzer noise.

Recommended baseline:

- EditorConfig for formatting and common conventions.
- Nullable reference types where practical.
- Compiler warnings treated seriously.
- Built-in .NET analyzers where they produce high-signal warnings.
- Security/package vulnerability checks when the project profile requires them.

Avoid by default:

- broad style-only gates that block work without improving clarity or correctness;
- analyzer rules that fight the project's intended architecture;
- rules that require noisy suppression comments;
- mandatory SonarQube/StyleCop gates without a project decision.

When enabling an analyzer rule as blocking, it should catch real bugs or security issues, prevent maintainability problems already seen in the project, enforce an architectural boundary, protect performance for realistic workloads, improve accessibility/user-visible correctness, or have a low false-positive rate.

Suppression should be explicit and justified when the warning is meaningful. Do not scatter suppressions to satisfy tooling without understanding the issue.

### Performance verification

Performance work should be evidence-driven.

Avoid premature micro-optimization. Measure realistic workloads when performance is the reason for a change. Watch for unbounded memory use, unbounded concurrency, UI-thread blocking, repeated full scans, N+1 database queries, and unnecessary large allocations. For UI performance, inspect perceived responsiveness, flicker, focus loss, selection loss, and progress smoothness.

### Manual verification

Manual verification is useful when automated tests are too expensive or not yet available, especially for UI, installer, service lifecycle, permissions, and accessibility.

When relying on manual verification, record environment, steps performed, expected behavior, observed behavior, and remaining unverified risks.

Do not describe manual inspection as automated test coverage.

### Verification summary

Every completed coding task should summarize build command run or skipped, test command run or skipped, format/analyzer command run or skipped when relevant, manual verification performed when relevant, why any expected verification could not be run, and what remains unverified.

## Review Checklists

Use this section as a compact review aid. It does not replace the detailed standards.

Apply checklists by consequence. Do not turn advisory style preferences into blocking review comments.

### Severity triage

Block or escalate when the change can:

- produce false success;
- hide partial failure;
- corrupt, lose, or silently discard user data or durable state;
- apply invoiced, paid, completed, issued, printed, reconciled, finalized, deleted, tax, or audit state to the wrong durable entity;
- bypass security, authorization, path, permission, or trust boundaries;
- leak secrets or unnecessary sensitive data;
- perform destructive operations without explicit intent and appropriate recovery/confirmation;
- move responsibilities across architecture boundaries in a way that makes future changes unsafe;
- make cancellation, retry, resume, shutdown, or recovery dishonest;
- materially regress user-visible behavior or accessibility;
- create unbounded memory, I/O, CPU, concurrency, or UI-thread work.

Treat as important but usually non-blocking: readability and naming issues that affect maintainability, avoidable duplication, weak tests for changed behavior, insufficient logging context, minor layering pressure, and plausible performance concerns.

Treat as advisory: cosmetic preferences, style nits covered by formatting, low-value analyzer suggestions, and visual polish unrelated to clarity/accessibility/safety/workflow.

### General code review

- Is the change scoped to the task?
- Are names accurate about behavior and guarantees?
- Do added or changed types and public methods follow the mandatory Comments and XML Documentation rules above?
- Do affected comments and data-flow descriptions still match the implementation?
- Were concrete SOLID issues found during the work reported to the maintainer with the type, principle, and practical impact?
- Are contracts explicit about success, failure, partial success, cancellation, and unsupported input?
- Are bounded states typed rather than internal strings?
- Are nullability annotations honest?
- Are external inputs validated at the boundary?
- Are exceptions handled without hiding failure?
- Are logs useful without leaking sensitive data?
- Are dependencies justified?
- Are tests focused on changed behavior?
- Were relevant build/test commands run or clearly reported as not run?

### Architecture review

- Does each responsibility live in the right layer/component?
- Did Domain/Core stay free of UI, Infrastructure, database, OS, transport, logging, and DI concerns?
- Did Application avoid concrete Infrastructure/Presentation details?
- Did Infrastructure avoid owning business workflow decisions?
- Did Presentation avoid durable backend execution?
- Did executable hosts stay focused on composition and host lifecycle?
- Did a new abstraction improve clarity, safety, testability, or duplication?
- Did decomposition improve cohesion or scatter one concept across too many collaborators?
- Did the runtime authority/trust boundary remain explicit?

### Persistence and artifacts

- Are JSON/JSONL/log/report formats appropriate and inspectable?
- Is there a version field where migration is plausible?
- Are serialization settings treated as part of the contract?
- Are durable references represented by stable identities rather than display text, filenames, dates, names, or amounts?
- Are snapshots and references both preserved when old output must stay historically accurate?
- Can readers mistake incomplete files for complete files?
- Are writes atomic/durable enough for the risk?
- Are failure artifacts preserved?
- Does cleanup avoid deleting recovery/audit/support evidence?
- Are paths and sensitive values redacted where needed?

### Database

- Is the project actually database-bound?
- Is data access in the owning layer?
- Are durable business relationships represented by stable IDs, foreign keys, unique constraints, or documented/enforced natural keys?
- Can two plausible rows with the same descriptive values remain distinct through queries, migrations, and read models?
- Are migrations reviewed and non-destructive unless approved?
- Are transaction boundaries explicit?
- Are queries parameterized?
- Are result sets bounded or streamed where needed?
- Are concurrency conflicts first-class outcomes?
- Are credentials protected?
- Were migration/data-access tests run or skipped with explanation?

### Services, workers, and jobs

- Who owns the job and durable state?
- Can a restart recover or truthfully mark in-progress work?
- Are cancellation, timeout, shutdown, retry, and failure distinct?
- Are retries bounded and idempotent or otherwise replay-safe?
- Can work be claimed or executed twice unsafely?
- Can incomplete staged work be processed or published?
- Is finalization blocked until required verification succeeds?
- Are progress and terminal results truthful?
- Are malformed or unauthorized work items rejected safely?

### UI

- Does the screen explain what is happening now?
- Does it avoid blank or misleading waiting states?
- Are workflow states bounded, typed, and stable?
- Can late data regress the UI, flicker, overwrite selection, or show stale detail?
- Are empty, loading, error, partial-success, and success states designed?
- Are disabled commands understandable?
- Is dangerous work clearly visible before execution?
- Are copy, verification, and final success distinct where they matter?
- Is keyboard navigation adequate for important workflows?
- Are focus, accessible names, contrast, target size, and non-color cues adequate?
- Does the layout survive expected window sizes, zoom levels, density, localization, and text expansion?

### WPF/MVVM

- Did ViewModels stay focused on presentation state and application coordination?
- Did code-behind stay limited to WPF mechanics?
- Are bindings simple and reliable?
- Are commands derived from typed state?
- Can stale async results overwrite current UI state?
- Are UI updates performed on the UI thread?
- Are large lists virtualized?
- Are automation ids stable where UI tests or accessibility need them?
- Are ViewModel tests used instead of brittle UI automation where appropriate?

### Security and boundaries

- What trust boundary is crossed?
- Is the caller/user/process authenticated and authorized where needed?
- Are external inputs parsed and validated at the boundary?
- Are paths normalized, scoped, and revalidated before dangerous use?
- Are secrets kept out of source, logs, reports, telemetry, and UI by default?
- Does the change fail closed for unknown safety-affecting values?
- Can the change execute arbitrary commands or access arbitrary paths?
- Are destructive operations scoped and explicit?
- Is cryptographic language accurate about what is proven?

### Final response checklist

When summarizing work, include what changed, why it changed, verification performed, verification skipped and why, and known risks or follow-up work.

Never claim that a build, test, analyzer, migration, runtime scenario, or manual verification passed unless it was actually performed.
