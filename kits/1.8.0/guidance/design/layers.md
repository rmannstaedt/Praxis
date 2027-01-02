# Layer contracts

## Layer contracts for layered systems

Keep these boundaries even when the roles share one process or project. Apply technology and workflow clauses when the corresponding feature exists. Preserve existing behaviour unless the owner explicitly approves changing it. Never add layers for hypothetical needs.

### Core Architecture

Follow the project's dependency rules. For example, in a domain-centred design, application code depends on the domain, external adapters implement the required interfaces and the host wires up the parts. Follow one actual call and return path to verify that domain decisions stay independent of the UI, storage and transport.

Higher-level policy must not depend on lower-level technical mechanisms. Lower-level implementation must
not quietly become the owner of business, workflow, or safety policy.

### View And Projection Ownership

Locate the component that maps stored data to visible records. Trace which rules express the user's view choices and which enforce business invariants. Find the actual owners of selection, ordering, filtering, grouping and layout. A control can own layout and sorting when that fits the design. Keep persistence independent of display choices. Isolate toolkit mechanics from domain decisions.

Exercise a refresh with an active selection and a pending edit. Verify that row identity, saved preferences and display state still follow the project's contract. Check which source the next action will use.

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
- a projection accumulating unrelated rules without clear structure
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
- Could this change break persisted UI state, import assumptions, or record identifiers?
- What verification would prove this change is safe?

### Map authority

In a layered design the domain owns business invariants and meaning. Application coordinates use cases, policy, cancellation and recovery. Infrastructure implements IO and translates external contracts. Presentation owns navigation, selection, layout, editing and display. Hosts compose these responsibilities. Keep toolkit dependencies, serialisation and process details out of domain decisions. Enforce required access in the trusted operation even when the interface also checks. Check import mapping, projection, identifiers and derived caches through their next reader. Preserve the actual product’s ordering, grouping, filtering and identity invariants through a rebuild.
