# Design and decomposition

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

### Applying the principles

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
