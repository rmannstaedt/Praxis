# Managed UI

### MVVM And WPF Practices

- Keep ViewModels responsible for presentation state, commands, selected state, and coordination.
- Keep WPF code-behind limited to WPF mechanics.
- Do not move business rules into the main window code-behind.
- Do not move WPF controls or UI framework types into Domain or Application.
- Prefer binding-friendly properties and commands over direct view manipulation, unless the work is truly WPF mechanics.
- Treat toolkit-specific navigation, scrolling, keyboard routing, and visual-tree measurement as sharp-edged WPF areas.
- When changing WPF mechanics, preserve current user-visible behavior unless explicitly asked to change it.

### UI Code Boundaries

- When a project has a UI, keep UI code focused on presentation state, user interaction, commands, navigation,
  validation display, and coordination with application abstractions.
- UI code should request, control, and observe work. Application, domain, service, or workflow code should execute
  durable work, backend processing, transfer, hashing, verification, persistence, external calls, and finalization.
- UI state should expose typed state plus display text when needed.
- UI bindings should not force business or workflow state to become strings.
- UI state must not regress because of stale, partial, or out-of-order refresh data unless the contract explicitly
  allows that.

### WPF-Specific Code

- For WPF projects, use MVVM unless the project’s instructions define another pattern.
- Keep ViewModels focused on UI state, commands, presentation logic, and interaction with application abstractions.
- Code-behind should remain limited to WPF-specific mechanics that are awkward or inappropriate in the ViewModel.
- ViewModels should not perform backend execution work such as transfer, hashing, verification, finalization, durable
  job execution, or endpoint processing.
- Preserve user-visible behavior unless a behavior change is explicitly requested.
- Be careful with threading, dispatching, collection updates, command state, progress updates, and cancellation.
- ViewModels should expose typed state plus display text when needed, for example `Status` as an enum and `StatusText`
  for binding.
