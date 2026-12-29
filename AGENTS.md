# Working on Praxis

Start with [the handover](Praxis-Handover.md), [the project profile](.agents/project-profile.md), the user’s current request and the applicable [plan](.agents/implementation-plans/active/). Check Git status and existing work. Earlier plans and archived prompts describe their own dates and scope.

## Development

- Before relying on the local workflows, run `dotnet test tests/Praxis.Tests -c Release --filter FullyQualifiedName~DevelopmentCheckoutMatchesFrameworkReceipt` from the actual checkout root. Report a failed check before using affected guidance. Read [the installed guidance](.agents/framework/start.md), the matching [local skill](.agents/skills/) and applicable modules. Use Plan Runner for authorised stages.
- Use C# for application, engine, development tools and tests, WPF for the Windows UI, and the MSBuild target under [setup](setup/) for packaging. Keep decisions separate from filesystem effects. Use [the verification guide](docs/Verification.md).
- Change [authoring sources](framework/) when developing a new kit. The [release archive](kits/) and active development skills have separate approval and identity. Never activate a test fixture or silently replace a development pin.
- Keep writes in Praxis and disposable targets. Other application repositories are read-only sources. Preserve settings, hooks, branches and working trees. No global skills or hooks. Obtain explicit authority for live desktop tests. Do not commit, publish, push, install into real projects or change user configuration unless Ruben requests it.
- Complete authorised work while prerequisites hold. Record actual verification and the next step in the active plan. Escalate unresolved material decisions to Ruben. Resolve routine engineering choices within scope.

## Review contract

Only **Focused** and **Full** are user-facing review scopes. Default to Focused for bounded implementation and corrections. Record the engineering reason or binding requirement before automatic Full review. Select automated test scope independently. A retry or plan closure alone cannot trigger a Full review.

Preserve prior blockers until each has an evidenced disposition. Validate proposal identity separately from review scope. For required independent work use a separate read-only reviewer on the matching proposal. A simulated verdict verifies orchestration only. If an independent review is unavailable, state what remains pending. Keep Windows registration, user acceptance and release decisions distinct.
