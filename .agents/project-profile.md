# Developing Praxis

This solution contains the Windows Manager, its project engine, a C# framework build tool, and two test projects. Follow [AGENTS.md](../AGENTS.md), the [handover](../Praxis-Handover.md), [Plan 004](implementation-plans/active/004-praxis-manager.md) for outstanding Windows acceptance and [Plan 006](implementation-plans/active/006-praxis-v1.6.0.md#execution-record-and-resume-point) for the architecture backlog.

## Use the approved skills

Run `dotnet run --project tests/Praxis.Trials -c Release -- pin` before using the installed workflows. The check binds the [lock](framework.lock.json) to an approved SHA-256, verifies every managed byte and checks the [declaration](framework.json) and verification guide. Report failures before relying on affected workflows.

The development pin is 1.6.2 with durable files and WPF, including .NET and UI. It supplies [nine local skills](skills/) and [shared guidance](framework/start.md). The [authoring sources](../framework/) and [archived kit](../kits/) remain separate copies. New framework work must leave the development pin unchanged until its replacement is authorised.

## Verification and release

Use [the project verification guide](../docs/Verification.md) and [code quality rules](../docs/Code-Quality.md). Run applicable checks during iteration and the complete suite for cross-cutting changes. Keep live clients, interactive desktop trials, application adoption, Windows registration and release approval as separate decisions. The implementing and reviewing agents investigate complexity, duplication and unused code. Full test selection alone does not determine review scope.

## Replacing or restoring this pin

Verify the new kit independently, rehearse a disposable installation, an unchanged repeat and rollback. After approval, transfer only the selected managed paths from the verified release, retaining local project instructions and companions. Reconcile retired paths explicitly. Update the profile, lock, expected lock digest in [DevelopmentPin](../tests/Praxis.Trials/DevelopmentPin.cs), verification and instructions as one change. The source checkout is excluded from Manager operations, including nested projects. For recovery, restore the complete approved development set and corresponding verifier from the same revision. Never mix a new lock with old skills.
