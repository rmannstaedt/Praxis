# WPF and MVVM

Check XAML bindings, commands, converters, event handlers, resource dictionaries and generated partial classes before removing an apparently unused member. Trace the data context to the property and exercise the binding or command. Distinguish an early availability hint from the fresh validation needed when an operation executes.

**Strong default.** Trace data context changes, binding mode, update trigger and validation through focus changes. Inspect property notifications, command availability, dispatcher affinity and cancellation on window close. Check collection view currency, recycled rows and shared selections. A stale completion must respect the current edit session.

Apply the [editor transition](ui.md) to a reused view. Exercise Enter in a text box and on a selected row, tab order, keyboard focus after a dialog, automation names, DPI scaling and virtualised items. Verify the bound value as well as the control. Use dispatcher-aware tests and distinguish them from desktop-driving tests subject to project permission.
