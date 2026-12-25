# WPF and MVVM

Check XAML bindings, commands, converters, event handlers, resource dictionaries and generated partial classes before removing an apparently unused member. Trace the data context to the property and exercise the binding or command. Distinguish an early availability hint from the fresh validation needed when an operation executes.

**Strong default.** Trace data context changes, binding mode, update trigger and validation through focus changes. Inspect property notifications, command availability, dispatcher affinity and cancellation on window close. Check collection view currency, recycled rows and shared selections. A stale completion must respect the current edit session.

Apply the [editor transition](ui.md) to a reused view. Exercise Enter in a text box and on a selected row, tab order, keyboard focus after a dialog, automation names, DPI scaling and virtualised items. Verify the bound value as well as the control. Use dispatcher-aware tests and distinguish them from desktop-driving tests subject to project permission.

## WPF/MVVM Checks

Apply all these checks when project or source evidence identifies WPF. Inspect the wiring even without desktop access. Confirm the results through the running view where permitted. A missing runtime check stays visible.

- MVVM boundaries are respected.
- ViewModels own UI state, commands, validation state, filters, selection, and display models.
- Application/services own workflow and backend policy.
- Infrastructure owns concrete filesystem, persistence, database, network, OS, external-process, and report implementations.
- Code-behind is limited to WPF-specific view mechanics.
- ViewModels do not perform backend execution, durable jobs, transfer, hashing, verification, finalization, database migrations, or long-running infrastructure work.
- Bindings are stable and not stringly typed where typed state is needed.
- Editable controls distinguish user input from framework synchronization. Audit binding modes/update triggers, `ComboBox.Text`, `SelectedItem`/`SelectedValue`, `IsSynchronizedWithCurrentItem`, default `ICollectionView` current position, `ItemsSource` replacement, and `DataContext` changes.
- Reusable item sources, collection views, dialogs, or ViewModels do not carry selection/current-item state from one record into another.
- Programmatic model loading, record navigation, window reuse, and window reopening cannot execute an edit path or make the form dirty without user input.
- Deferred dispatcher callbacks are cancelled, versioned, or identity-guarded so work scheduled for an old record cannot mutate the current one.
- `INotifyPropertyChanged`, `INotifyCollectionChanged`, commands, validation, and dispatcher/threading behavior are correct.
- Collection and property notifications occur on the appropriate thread. Check dispatcher use and any explicit collection synchronisation.
- Command availability updates when state changes.
- Cancellation, progress, and disabled reasons are visible.
- Styles/templates/resources do not create brittle visual coupling or inaccessible controls.
- FlaUI or other UI automation targets stable user-visible behavior rather than fragile layout details.

## Reproduce the binding lifecycle

Log or inspect the control value, selected item, collection currency, source object identity, dirty flag and persisted values across load, focus loss, save, discard and reuse. Give two records different keys and the same displayed text. Change the item source while validation is pending. Deliver a dispatcher callback after switching records. Verify that neither automatic selection nor a late callback commits a value to the new record.

Check per-monitor scaling, high contrast, automation peers, access keys, default buttons, routed commands and focus scopes. Recycle a virtualised row while a command is pending. Reopen a dialog and check handlers and collection subscriptions are released. For saved column widths test a user resize, relaunch, a narrower window and a schema with one added or removed column.
