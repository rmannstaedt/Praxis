# Binding lifecycle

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

### Binding and typed state

- Bind to typed state and explicit display properties.
- Do not make raw enum names, internal task names, artifact names, or implementation type names the user-facing label.
- Use display text derived from typed state.
- Keep binding paths stable and readable.
- Avoid complex business logic in XAML bindings, converters, or triggers.
- Converters should be small, deterministic, UI-specific formatting helpers.
- Binding failures are bugs; do not ignore noisy binding output in workflows under active development.

### Threading and dispatcher use

WPF UI state must be updated on the UI thread.

- Use async commands or equivalent patterns for UI-triggered async work.
- Do not block the UI thread with `.Result`, `.Wait()`, long loops, file I/O, network calls, database calls, sleeps, or synchronous waits.
- Use dispatcher marshaling only at UI boundaries.
- Keep application services UI-framework-agnostic where practical.
- Use cancellation tokens for long-running application calls.
- Throttle progress updates enough to keep the UI responsive.
- Protect against stale or out-of-order responses overwriting current selection or newer state.

### Observable collections and refresh

- Update `ObservableCollection<T>` on the UI thread.
- Prefer replacing snapshots for simpler refresh flows when item identity does not matter.
- Preserve selection, scroll position, expanded state, filters, and sort when the user is likely continuing the same task.
- Use stable row identifiers where background refresh updates a list.
- Virtualize large lists and grids.
- Do not let late detail loads overwrite the current detail pane after selection changes.

### Validation

Use WPF validation mechanisms intentionally: `INotifyDataErrorInfo`, validation rules, or project-approved validation patterns. Keep business validation in Application/Domain when it is not purely presentation-level. Surface field-level errors near the field and provide summaries when multiple errors matter. Preserve user input after validation failure unless unsafe. Do not silently correct user input when correction changes meaning.

### Navigation, windows, and dialogs

Define whether close dismisses a surface, navigates back, cancels work, or exits the application. Do not use window lifetime as backend job lifetime unless the project explicitly defines that contract. Dialogs should be proportional to consequence. Avoid modal dialogs for routine information that can be inline. Keep ownership of navigation state explicit.

### WPF selector write paths

Programmatic or framework-generated selection/current-item changes do not express user edit intent. Loading a record, changing `DataContext`, replacing `ItemsSource`, moving an `ICollectionView` current item, resetting a selector, reusing a window, or reopening an editor must not write a value to the editable model unless a validated user action explicitly commits it.

For editable selectors and other stateful inputs:

- inventory every write path into the model, including binding update triggers, `SelectedItem`/`SelectedValue`, editable `ComboBox.Text`, validation/converters, event handlers, commands, selection/current-item synchronization, and deferred dispatcher callbacks;
- do not allow a long-lived suggestion collection or its default collection view to transfer mutable current-item/selection state between records or controls; disable implicit current-item synchronization or provide an explicitly isolated view as appropriate;
- when source updates are coordinated by view mechanics, use explicit source-update timing and refresh the target deliberately when the record changes;
- during record or `DataContext` replacement, close transient popups, clear stale selector state, and suppress edit handlers until the new model is fully established;
- deferred work must capture and validate the exact record/ViewModel identity for which it was scheduled before it writes or restores control state;
- discard/close must not leave a mutation in the persisted record, a reused ViewModel, a shared item source, or the next editor session.
