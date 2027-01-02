# Layer ownership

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
