# User interfaces

Identify the actual presentation framework for each surface. For Windows Presentation Foundation, also read `wpf.md` and `dotnet.md` in this directory. Apply their checks to bindings, commands, dispatcher work and automation. Follow the [shared guidance](../start.md) for missing guides and other stacks.

**Hard requirement.** Show the operation, target, progress and remaining choices truthfully. Preserve unsaved input or warn before losing it. Check that legitimate actions stay reachable before considering explanations. A partial result must stay distinguishable from a complete result.

**Strong default.** Exercise the complete editor transition. Change item A, select B, inspect B before editing, discard B and reopen it. Compare visible fields and persisted values for both items. Deliver A's delayed result after switching to B and ensure B keeps its own state. Repeat through keyboard and pointer entry points. Check focus, validation, accessible names, long translations and minimum usable size. Keep operation progress separate from the cost of estimating it.

- Read [Wording and layout](../ui/presentation.md) — captions, labels, control layout, style or feedback | [Keyboard and accessibility](../ui/access.md)
- Read [Keyboard and accessibility](../ui/access.md) — visible or interactive work
- Read [Interface verification](../ui/verify.md) — all interface changes and reviews
- Read [Journey and navigation](../ui/structure.md) — design, task sequence or navigation
- Read [Progress and workflow](../ui/progress.md) — state, progress, async interaction or notifications
- Read [Forms and editing](../ui/forms.md) — editable controls, input, defaults or validation
- Read [Lists and filtering](../ui/lists.md) — search, sort, grids, tables or selection
- Read [Decisions and risk](../ui/decisions.md) — user choices, destructive operations, warnings or sensitive actions
- Read [Help and responsiveness](../ui/experience.md) — onboarding, performance or telemetry
- Read [Interaction regression](../ui/interaction.md) — interaction, activation, refresh, focus or input
