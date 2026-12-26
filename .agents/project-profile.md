# Developing Praxis

This solution contains the Windows Manager, its project engine, a C# framework build tool, and two test projects. Follow [AGENTS.md](../AGENTS.md), the [handover](../Praxis-Handover.md), [Plan 004](implementation-plans/active/004-praxis-manager.md) for outstanding Windows acceptance and [Plan 006](implementation-plans/active/006-praxis-v1.6.0.md#execution-record-and-resume-point) for the architecture backlog.

## Use the approved skills

Run `dotnet run --project tests/Praxis.Trials -c Release -- pin` before using the installed workflows. The check validates the [project receipt](framework.lock.json), verifies every managed byte and checks the [declaration](framework.json) and verification guide. Report failures before relying on affected workflows.

The development pin is 1.7.1 with durable files and WPF, including .NET and UI. It supplies [nine local skills](skills/) and [shared guidance](framework/start.md). The [authoring sources](../framework/) and [archived kit](../kits/) remain separate copies. New framework work must leave the development pin unchanged until its replacement is authorised.

## Verification and release

Use [the project verification guide](../docs/Verification.md) and [code quality rules](../docs/Code-Quality.md). Run applicable checks during iteration and the complete suite for cross-cutting changes. Keep live clients, interactive desktop trials, application adoption, Windows registration and release approval as separate decisions. The implementing and reviewing agents investigate complexity, duplication and unused code. Full test selection alone does not determine review scope.

## Replacing or restoring this pin

Verify the new kit independently and rehearse an installation, unchanged repeat and rollback in a disposable checkout. When Ruben authorises the update, select this checkout in Praxis Manager, review the file decisions and apply the verified kit. The project receipt and managed files advance together. Run the pin check and review their Git changes together before recording the approved state. Use Manager rollback for a change with local history, or restore the complete managed set and receipt from the same approved Git revision. The authoring, kit archive and installer release folders are protected from project installation.
