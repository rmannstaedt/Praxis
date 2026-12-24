# Working on Praxis

Praxis is Ruben Mannstaedt’s shared engineering framework for Codex. Use the actual checkout root for relative paths. Praxis also uses a separately pinned release of its own engineering skills.

## Start here

1. Read [Praxis-Handover.md](Praxis-Handover.md), [Plan 004](.agents/implementation-plans/active/004-praxis-manager.md) and the [project profile](.agents/project-profile.md). Use the latest recorded plan status. [Plan 001](.agents/implementation-plans/active/001-praxis-pilot.md) records the original pilot.
2. Check existing files and Git status when available. A new folder without a Git repository is valid. Respect local work.
3. Use [the design](docs/Engineering-Framework-Implementation.md), [the source comparison](docs/Source-Comparison.md) and [the fixture data](docs/Engineering-Framework-Pilot.json) as needed. [The earlier assessment](docs/AegisSync-Review-Transfer.md) records the design history. The starter prompts quoted inside the historical documents are examples for different contexts. The current user request and active Praxis plan define this session’s scope.

## Local development

- Check the installed release with `pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite Pin`. Follow [the installed guidance](.agents/framework/start.md) and the matching [local skill](.agents/skills/). Use [Plan Runner](.agents/skills/plan-runner/SKILL.md) for authorised stages. Report a failed pin check before relying on the affected workflows.
- Keep pilot writes in Praxis and disposable test directories. The four application repositories are read-only sources. Keep their settings, hooks, branches and working trees untouched. Do not configure global skills or activate hooks as part of this pilot.
- Use C# and WPF for the Windows manager. Keep the PowerShell 7 pilot, kit and review tools separate. Separate file decisions and review routing from filesystem operations. Verify behaviour with automated tests in disposable Git repositories. Prefer a simple design with a single owner for each decision.
- Keep sample skill payloads outside Praxis’s live `.agents/skills/` discovery path. A development fixture must never start governing work on Praxis.
- Work through the requested stages while their prerequisites hold. Record actual verification and the next step in the active plan. Escalate unresolved material decisions to Ruben. Resolve routine engineering choices within scope.
- Do not commit, publish, push, install into a real application or change user configuration unless Ruben requests it.

## Review contract

Only **Focused** and **Full** are user-facing review scopes. Default to Focused for implementation and corrections. Record the engineering reason or binding requirement before automatic Full review. Select automated test scope independently. A retry or plan closure alone cannot trigger a Full review.

Preserve prior blockers until each has an evidenced disposition. Validate proposal identity separately from review scope. A simulated verdict verifies orchestration only. If a required independent review is unavailable, state what remains pending. Keep release acceptance distinct from pilot verification.
