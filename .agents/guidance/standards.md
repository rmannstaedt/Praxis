# Standards index

## Standards index

Find active project rules in project instructions, decisions, context, plans, verification guides and current or legacy standards directories. Check any relevant project declaration against actual sources, deployment and dependencies. Carry the requirement, owner, reader, evidence and exceptions together. A local rule for one project has no authority over another. Enforce binding guarantees. Explain departures from defaults. Advice never prevents an action.

## Comments and XML Documentation

**Hard requirement for C# in every profile.** Check each authored declaration, including each authored part of a partial type. Exclude only generated output. Put the header immediately above the declaration, before any attributes or XML documentation. XML alone does not satisfy the header rule.

- Give each authored C# class, interface, enum, and record a short `//` header explaining its responsibility and why it exists. Include nested types, authored migrations, and test helpers.
- Put a short `//` comment above a public method when its purpose or caller expectations need explanation. Cover meaningful side effects and guarantees. A trivial method with a clear name and body can stand on its own.
- Use inline comments to explain non-obvious algorithms, transformations, invariants, data ownership, and ordering decisions. Explain which constraint a future change needs to preserve and why.
- Use concise XML documentation when IntelliSense or generated API documentation needs to expose an important public contract or safety guarantee.
- Review affected comments and data-flow descriptions whenever behavior, data ownership, or sequencing changes. Update or remove stale explanations in the same change.

Use XML documentation for important public interfaces, services with ambiguous ownership and contracts relied on across layers. Check IntelliSense promises against callers, error handling, cancellation, ownership and tests. Do not generate boilerplate.

For **Full** code review inventory all authored C# declarations across production, tooling, migrations and tests. For **Focused** review inventory changed and affected declarations. Record counts, exclusions, evidence and every gap. Check the explanation against the actual code. Report missing, empty, misleading or name-only headers as violations with the file, line, symbol, consequence and correction. A green build or an automated count cannot establish accuracy. A missing required comment prevents a clean review. Repair within implementation authority or carry the finding forward explicitly.

## Before introducing cryptography

Before adding or extending any cryptographic mechanism or making a checksum decisive, follow the owner decision in the route below.

- Read [Cryptography and verification](security/cryptography.md) — new mechanisms, proof contracts, checksums or a change to their use
