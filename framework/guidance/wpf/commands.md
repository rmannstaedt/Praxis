# Commands and ownership

## WPF/MVVM Standards

Use this section for WPF projects and WPF-specific changes involving XAML, MVVM, ViewModels, commands, bindings, resources, dispatcher/threading, UI automation, WPF accessibility, or FlaUI tests.

Also read `ui.md` for generic UI design rules.

These standards apply only when the project uses WPF. Do not impose WPF/MVVM rules on non-WPF UI stacks.

### UI role

A WPF UI is a control and observation surface.

It may collect user intent, validate and display input, request application workflows, display progress/results/reports/errors, and support navigation and interaction.

It must not own durable backend execution, long-running transfer/import/export/verification/finalization/database migration, service or worker recovery, business policy that belongs in Domain/Application, or concrete Infrastructure implementation choices beyond composition root wiring.

### MVVM boundaries

Default ownership:

- View owns visual structure, bindings, WPF controls, templates, resources, and WPF-specific interaction.
- ViewModel owns presentation state, commands, validation state, selection, filters, sorting, and display models.
- Application owns workflows, use cases, validation policy, and result contracts.
- Infrastructure owns concrete filesystem, database, network, persistence, OS, and service implementations.
- Host/composition root wires dependencies.

ViewModels should depend on Application services and abstractions, not concrete Infrastructure implementations.

Do not put business rules in value converters, code-behind, event handlers, or XAML triggers.

### Code-behind

Code-behind is acceptable for WPF-specific mechanics that are awkward or inappropriate in the ViewModel, such as focus behavior, control-specific event bridging, drag/drop mechanics, window placement, scrolling behavior, visual tree interactions, view-specific keyboard shortcuts, and WPF API interop that should not leak into the ViewModel.

Code-behind should not contain backend execution, business workflow, persistence, service calls, hashing, transfer, finalization, database access, or policy decisions.

Keep code-behind narrow and name helper methods by interaction intent rather than control plumbing.

### ViewModels

ViewModels should be readable presentation models, not mini application services.

A ViewModel may own screen state, command availability, field validation display, selected item and detail state, filter/sort/view options, progress presentation, mapping typed application state to display text, and coordination of application service calls.

A ViewModel should not perform long-running I/O itself, access the filesystem directly except through project-approved UI boundaries such as file picker results, open database contexts, construct concrete infrastructure services, parse logs to infer workflow state, use strings as internal workflow state, or hide partial failure as success.

Keep ViewModels testable without starting WPF when practical.

### Commands

- Use clear verb names: `Run`, `Cancel`, `Save`, `Review`, `Export`, `Refresh`, `Apply`, `Retry`.
- Command availability should be derived from typed state.
- Disabled commands should have an understandable reason in the surrounding UI when the user is likely to need them.
- Commands that trigger long-running work should call application/services asynchronously and expose progress/cancellation state.
- Prevent double-submit or reentrancy unless repeated execution is intentionally supported.
- Dangerous commands must disclose scope and consequence before execution.
