# Architecture and ownership

## Architecture Principles

Use this guidance when making or reviewing changes that affect structure, layer boundaries, ownership, dependencies, runtime topology, maintainability, safety guarantees, or broad refactoring.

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

- Read [Design and decomposition](structure.md) — design, structural change or drift
- Read [Layer contracts](layers.md) — layered systems and adapter responsibilities
- Read [Architecture evidence](evidence.md) — architecture, dependency or design review
- Read [Layer ownership](components.md) — whenever using this guide
