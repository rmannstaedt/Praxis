# Windows Presentation Foundation

Check XAML bindings, commands, converters, event handlers, resource dictionaries and generated partial classes before removing an apparently unused member. Trace the data context to the property and exercise the binding or command. Distinguish an early availability hint from the fresh validation needed when an operation executes.

**Strong default.** Trace data context changes, binding mode, update trigger and validation through focus changes. Inspect property notifications, command availability, dispatcher affinity and cancellation on window close. Check collection view currency, recycled rows and shared selections. A stale completion must respect the current edit session.

Apply the [editor transition](ui.md) to a reused view. Exercise Enter in a text box and on a selected row, tab order, keyboard focus after a dialog, automation names, DPI scaling and virtualised items. Verify the bound value as well as the control. Use dispatcher-aware tests and distinguish them from desktop-driving tests subject to project permission.

When a default becomes persistent, add the binding, editing, relevant storage, compatibility and recovery routes before editing. Check restart and untouched preferences.

- Read [WPF presentation](../wpf/surface.md) — caption, layout, resources, access or presentation verification | [Keyboard and accessibility](../ui/access.md) | [Interface verification](../ui/verify.md)
- Read [Binding lifecycle](../wpf/state.md) — state, defaults, binding, selection or editor changes
- Read [Commands and ownership](../wpf/commands.md) — commands, command state, behaviour, code-behind or ViewModels | [Decisions and risk](../ui/decisions.md)
- Read [Refresh and virtualisation](../wpf/refresh.md) — selection, layout under refresh, search, scrolling or virtualised items | [Interaction regression](../ui/interaction.md) | [Binding lifecycle](../wpf/state.md)
