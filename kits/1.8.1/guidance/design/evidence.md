# Architecture evidence

### Architecture and design evidence

Compare declared dependencies with actual calls, imports and resolved packages. For configured architecture checks, use fresh inputs and exercise a permitted edge and a prohibited one. Review exceptions at their actual scope and report generated or dynamic edges outside coverage. Handling an error, picking a file, writing logs or arranging layout gives no authority over workflow policy.

Use the project’s thresholds and measurement definitions. Investigate unusually large types, high fan-in, wide constructors, excessive branching and substantial duplicate bodies as review signals. Look across partial declarations and compare the consequences of changing one copy. Branch counts and cyclomatic complexity are distinct. At a configured complexity threshold the agent weighs the existing logic against the extra coordination, state and failure paths a split would create. Inspect smaller changes too. Distinguish copied implementation, duplicated business knowledge expressed differently and intentional checks at distinct boundaries. Record the disposition and tests. Never rewrite a baseline automatically. Require old and new measurements, rationale and independent review for a deliberate revision, plus a design decision for a policy change.

### Design Drift Checks

Apply the [review policy](../policy.md) at each implementation boundary.
One decision has one authority across normal execution, retry and recovery. Trace direct dependencies
and the meaning of the evidence each consumer accepts. A layer check alone cannot establish this.

Before accepting a structural change, check:

- Did Domain gain infrastructure, OS, WPF, transport, JSON, logging, dependency-injection, or filesystem concerns?
- Did Application gain concrete Infrastructure or UI implementation details?
- Did Infrastructure start making business policy, validation, or workflow-outcome decisions?
- Did Presentation or WPF code-behind gain transfer, hashing, verification, finalization, persistence, or durable job execution logic?
- Did a ViewModel start depending directly on concrete Infrastructure?
- Did CLI code duplicate workflow policy that belongs in Application?
- Can a new entry bypass required authorisation or reach unintended resources?
- Does each route preserve agreed checks without acquiring additional restrictions?
- Does the proof still support the actual claim at publication?
- Did a new abstraction make the code clearer, safer, or more testable, or only more indirect?
- Did decomposition create coherent components, or a proliferation of overlapping miniature services?
- Did consolidation improve cohesion, or did it create a broader mixed-responsibility class?
- Did the change make the next likely change easier and safer?
- Did the change preserve runtime topology and communication boundaries?

### Review Escalation

Use the appropriate review mode:

- Use `code-review` for concrete bugs, contract problems, unsafe implementations, local SOLID issues, test gaps, and coding-standard violations.
- Use `architecture-review` for layering, ownership, topology, workflow design, dependency direction, and broad design drift.
- Use `refactor-planning` for substantial unplanned restructuring when available.
- Use `documentation-refresh` when architecture, safety rules, runtime topology, or durable project state changes.

Do not turn an architecture concern into a broad rewrite without a refactor plan.

Do not turn a local code smell into an architecture finding unless it points to a larger ownership or
boundary problem.
