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

### Resources, styles, and templates

Use project design resources before introducing one-off styling. Prefer shared styles/templates for repeated controls. Keep resource names meaningful and scoped. Do not encode product behavior in styles in a way that hides workflow logic. Avoid fragile visual tree assumptions. Preserve readability of XAML; split resources when files become hard to scan.

### Accessibility

WPF accessibility is part of correctness for important workflows.

- Provide accessible names for important controls.
- Preserve visible focus.
- Keep tab order predictable.
- Support keyboard navigation for lists, grids, trees, menus, dialogs, and primary commands.
- Do not rely on color alone for status, warnings, validation, or selection.
- Ensure custom controls expose appropriate automation name, role, value, state, and change notifications.
- Test high DPI, text scaling, and high-contrast modes when the project profile requires them.
- Use automation properties intentionally when FlaUI or assistive technology needs stable identifiers.

### Performance

Keep UI thread work short. Virtualize large lists/grids. Avoid unnecessary property change storms. Coalesce high-frequency progress updates. Load expensive detail on demand while preserving layout and context. Avoid repeated re-rendering that causes flicker, lost focus, lost selection, or scroll jumps. Use asynchronous data loading with cancellation/versioning to prevent stale updates.

### UI automation and FlaUI

When the project uses FlaUI or similar UI automation:

- Prefer stable automation ids for important screens and controls.
- Test high-value user workflows rather than brittle visual details.
- Keep UI automation tests few, meaningful, and resilient.
- Use ViewModel tests for state logic where possible; reserve FlaUI for integration paths that need real WPF behavior.
- Avoid tests that depend on exact timing, incidental control order, or minor styling.
- When timing matters, use explicit wait conditions tied to state, not fixed sleeps.

### Testing posture

Prefer tests in this order when practical:

1. Pure unit tests for Domain/Application logic.
2. ViewModel tests for state transitions, command availability, validation display, selection safety, and progress mapping.
3. Integration tests for service/application/UI contract boundaries.
4. FlaUI tests for critical end-to-end WPF workflows.
5. Visual/manual checks for layout, accessibility, focus, high DPI, and perceived performance.

Do not consider a WPF change complete merely because it compiles. Check state, interaction, layout, accessibility, and failure behavior at the level of risk.

### Review checklist

Before accepting a WPF change, ask:

- Did ViewModels stay focused on presentation state and application coordination?
- Did code-behind stay limited to WPF mechanics?
- Are bounded states typed rather than strings?
- Can stale async results overwrite current UI state?
- Are commands reentrancy-safe?
- Does the UI remain responsive during work?
- Are progress, partial success, cancellation, and failure represented truthfully?
- Are binding errors avoided?
- Are selection, filters, sort, and layout preserved where useful?
- Can important workflows be used with the keyboard?
- Are automation ids stable where UI tests or accessibility need them?

## WPF editor and result-grid mechanics

Check these contracts on the matching surfaces. Map names such as Folder Tree, List files and Disc ID to the product’s grouped physical view, reveal command and group identifier. Preserve established keys, timings and modes. The literal keys and timings illustrate a catalogue contract and are mandatory where adopted. Elsewhere test the corresponding product binding or threshold. The media, catalogue and synchronisation examples apply only to products offering those behaviours. Do not add a feature to satisfy a conditional check.

Use this section when changing:

- `MainWindow.xaml`
- the main window code-behind
- `EditorWindow.xaml`
- the editor code-behind
- editable selector, binding, or record-transition behaviour
- result-grid behaviour
- navigation tree behaviour
- typed-jump behaviour
- live search behaviour
- keyboard routing
- scrolling
- result-row loading and publication
- column rebuilding
- column-width persistence
- layout mechanics involving WPF visuals

This file is not a general UI design guide. It exists to preserve hard-won WPF behaviour knowledge and prevent regressions.

### Ownership

- WPF-only mechanics may live in the main window code-behind.
- Business rules, filtering, projection, persistence, import, and validation must not move into code-behind.
- Layout policy belongs in Presentation view models/helpers such as the column view model and grid layout policy.
- View projection rules belong in Application, especially the application projector.
- Code-behind may coordinate WPF controls, visual-tree measurement, keyboard routing, dispatcher timing, scrolling, and hit testing.
- Code-behind must not decide domain meaning, persistence behaviour, or catalog/view rules.

### Editable Controls And User Intent

Programmatic or framework-generated selection/current-item changes are not catalog edits. Loading a record, changing `DataContext`, replacing `ItemsSource`, moving an `ICollectionView` current item, resetting a selector, reusing a window, or reopening an editor must not write a value to the editable model unless a validated user action explicitly commits it.

For editable selectors and other stateful inputs:

- inventory every write path into the model, including binding update triggers, `SelectedItem`/`SelectedValue`, editable `ComboBox.Text`, validation/converters, event handlers, commands, selection/current-item synchronization, and deferred dispatcher callbacks;
- do not allow a long-lived suggestion collection or its default collection view to transfer mutable current-item/selection state between records or controls; disable implicit current-item synchronization or provide an explicitly isolated view as appropriate;
- when source updates are coordinated by view mechanics, use explicit source-update timing and refresh the target deliberately when the record changes;
- during record or `DataContext` replacement, close transient popups, clear stale selector state, and suppress edit handlers until the new model is fully established;
- deferred work must capture and validate the exact record/ViewModel identity for which it was scheduled before it writes or restores control state;
- discard/close must not leave a mutation in the persisted record, a reused ViewModel, a shared item source, or the next editor session.

A regression test for cross-record contamination must create the contaminating state before inspecting the target: edit and save record A, open record B, verify untouched fields, close/discard, reopen record B, and verify again. Exercise a further record transition when the same controls or item sources are reused. Verify both the visible form and persisted data. Source/XAML assertions are useful guards, but they do not replace this lifecycle scenario.

Run editable text completion only on insertion. Leave pure deletion and undo/redo alone. A caret at zero has no backward-search prefix; deleting initial selected lines can legitimately leave a leading CRLF. Keep these mechanics in a WPF helper. Preserve the `Text` binding with `SetCurrentValue` and suppress only the helper’s own reentrant changes through a `try/finally` guard. Windowless STA tests exercise native Delete/Backspace commands and routed text input; connected-editor native undo and desktop focus remain manual/UI acceptance checks.

### Result Grid

Treat the result grid as row-oriented, not cell-oriented.

Keep:

- full-row selection
- deterministic Shift+Up/Down and Shift-click range selection anchored to the visibly selected row
- suppressed cell focus rectangles
- hidden row headers
- ViewModel-owned sorting/grouping
- header-click sorting routed through the ViewModel so categories and subcategories remain intact
- rebuilt columns per selected view

WPF grouped views may retain group-header order from the underlying source arrival sequence even when `ListCollectionView` item enumeration follows numeric sort descriptions. Folder Tree bulk publication therefore preorders source rows by Disc ID and relative-folder group before replacing the collection. Regression tests for grouped ordering must assert `RowsView.Groups`, not only the flattened row enumeration.

Folder Tree owns a separate grouped physical-file grid. A catalog `List files` jump must align the requested Disc ID heading at the physical-row viewport top, keep the relative-folder heading directly above the selected resolved candidate file, and transfer keyboard focus into that grid. Use the ordinary catalog grid's measured previous-row anchor pattern: realize the row before the requested group, align it, advance by its measured height, then focus the grid and establish the requested selection/current cell before final placement. A distant grouped row may not be realized by the first `ScrollIntoView`; continue from actual layout and container-generation events while the newest positioning request remains current. Never use a fixed dispatcher-pass count as proof of success. The pending ViewModel request is versioned and remains pending until WPF confirms the exact measured invariant; unload cancels only the current visual attempt, not the request. A loaded reusable pane may change `DataContext` without another `Loaded` event, so persist the former pane state, replace the selection-event subscription, restore the new pane state, and replay its pending selection when `DataContext` changes. Only then may the command report `Showing files...`. Enable trailing scroll extent only for the `List files` operation that needs final-group top alignment, and release it before ordinary navigation or a superseding interaction. Intercept Up/Down, Page Up/Page Down, Home/End on the containing pane before `DataGrid` class handling. When Folder Tree is active, the main window must also route those six keys into the selected physical-file grid from startup/window, navigation-tree, tab-strip, and command-chrome focus. Do not intercept them from text-entry controls, and do not include Left/Right in this global route. Clamp page targets at collection boundaries; do not reuse a negative index as an unsupported-key sentinel.

Standard vertical browsing belongs to one shared grid-navigation contract. Both ordinary and Folder Tree grids must resolve Up/Down/Page Up/Page Down/Home/End and Ctrl+Home/Ctrl+End through the same target calculation, page clamping, topmost-visible fallback when the remembered selection is absent, positioning generation, and boundary realization. Selecting the first/last item and calling `ScrollIntoView` is not sufficient in a large grouped grid with pixel virtualization: complete selection/current-cell state before final alignment, advance from observable layout/container state, and accept completion only when measured geometry satisfies the requested invariant. A narrowly scoped exact-target `RequestBringIntoView` guard must prevent late framework work from undoing completed placement, and must clear on a superseding request, changed selection, unload, cancellation, or direct pointer interaction. Folder Tree's trailing viewport reserve exists only to support explicit `List files` group-at-top positioning; it must not leave blank space beneath the final row during ordinary End, Down, or PageDown navigation.

Do not mutate one long-lived set of WPF `DataGridColumn` instances across views.

Columns should be rebuilt per selected view to avoid stale WPF visual or column state leaking between views.

Keep column virtualization disabled unless there is a measured reason to re-enable it and grouped/flat result views have been retested.

### Column Widths

- Persist widths per view in the product’s per-user settings (for example `column-widths.json`).
- Treat view/category names as persisted keys.
- Ignore saved widths below the layout policy’s minimum stored width.
- Save actual widths after resize completion.
- Do not reapply saved widths during every layout property notification.
- Do not let automatic layout refresh fight active user resize gestures.
- If column-width behaviour changes, test startup restore, view switching, manual resize, and persisted width reload.

### Navigation Tree

- The navigation tree is the source of selected views.
- Selecting a category opens its default `index` child view.
- Keep the selected tree row visibly selected when focus moves away.
- Full-row tree hit testing belongs to WPF mechanics.
- Do not require the user to click exactly on the tree item text.
- Be careful changing view/category names because they may be persisted in UI state or column settings.

### Typed Jump

Typed jump is a WPF interaction mechanic and is currently handled at the window level.

Rules:

- Handle typed jump at the window level so it works after startup and after selecting a view.
- Ignore text-entry controls such as search boxes, editor text boxes, and combo boxes.
- Accept letters and digits only.
- Buffer typed input until `max(500ms, Windows keyboard repeat delay)`.
- Resolve each completed typed prefix from the beginning of the current result set; the current selection does not constrain a new typed-jump sequence.
- A successful typed jump focuses the result grid so Enter and subsequent browsing keys operate on the matched row.
- Window-level Enter opens the selected result row after window-level navigation, but must not intercept Enter from buttons, menus, or text-entry controls.
- Main-window Ctrl+F, Ctrl+D, Ctrl+T, and Ctrl+E are routed before focus-specific browsing handling so they work from startup without a preparatory click.
- Main-window media play/pause is contextual playback, matching Ctrl+P for the active ordinary or Folder Tree surface. Consume native `WM_APPCOMMAND` at the window boundary in both modes; standard mode additionally accepts WPF `Key.MediaPlayPause`, while alternate mode is native-only.
- Media-key handling is foreground-window scoped and non-greedy: do not mark WPF input or a native window message handled unless the contextual playback command actually executes. When a native application command is handled, return Win32 `TRUE` as well as setting the WPF hook's handled flag so the command cannot fall through to the shell.
- Reloading an already-open detached editor from a view-pane selection change must not activate the editor or move keyboard focus away from the view pane.
- Grouped views match the view row’s category.
- Flat views match the first visible column.
- Folder Tree typed jump accepts digits only, matches the unpadded `DiscIndex` from the beginning of the active pane's currently filtered rows, selects the first matching physical row, preserves its group context, and focuses the physical grid. The same pane-owned mechanic must work in direct, tabbed, and detached Folder Tree surfaces.
- In grouped views, use measured previous-row anchoring to preserve category/subcategory headers.
- If the matched grouped row is the first displayed row, scroll to top and select it.
- Do not rely on `ScrollIntoView` placement; it guarantees visibility, not exact placement.

### Search And Complete-Result Publication

Live search is expected to feel responsive while still updating the displayed rows.

Rules:

- Typing in the search box must update the visible search text before expensive result updates run.
- The Clear button and Escape clear the search and return focus to the view pane.
- Folder Tree follows the same Clear/Escape focus-return rule. Its search controls remain left-aligned as one group, visually separated from the folder-conversion actions.
- Search result updates must not open, close, save, discard, or reload the editor window.
- Startup and view changes must not publish preview rows or an incomplete first batch before the complete current result is available.
- A scoped startup may show truthful non-modal filepath-loading status while SQL membership is unavailable, followed directly by the complete result.
- Background catalog/cache preload must not publish rows into the visible grid.
- A filepath snapshot notification must reload a scoped catalog view only when the selected scope's catalog-disc membership changed. A redundant notification must not cancel an in-flight current load.

Be careful with dispatcher priority changes. The final publication may yield at background priority first so already-queued input and truthful loading state can render before the complete collection replacement.
View models should use a render scheduler abstraction for render/background coordination; WPF dispatcher-priority details belong in the WPF executable implementation.
The row loader owns complete-result loading, atomic publication, scope-membership comparison, caching, and preload coordination; keep the browser view model focused on navigation, search text, grouping, and selection state.

### Scrolling And Realization

WPF scrolling and virtualization can be timing-sensitive.

Important lessons:

- `ScrollIntoView` may not place a row where expected.
- A row may need to be realized before it can be measured.
- Downward jumps must remain pending while realization/layout is incomplete. Advance from container/layout state and confirm the measured invariant at dispatcher idle; do not treat an elapsed delay or fixed dispatcher-pass count as proof.
- Avoid hardcoded header heights when measured WPF visuals are available.
- Prefer measuring realized visuals over guessing layout offsets.
- After scroll or realization changes, update layout before relying on visual measurements.
- Under recycling virtualization, a margin on the final `DataGridRow` does not create reliable usable scroll extent. If a command needs temporary trailing range, apply it to the virtualizing items panel and clear it before ordinary navigation.

### Manual Test Checklist

When changing result-grid, navigation, scrolling, or typed-jump mechanics, test:

- startup selected view restore
- selecting a category opens its default `index` child view
- selected navigation row remains visible when focus moves away
- grouped views
- flat views
- upward typed jump
- downward typed jump
- first-category typed jump
- nested grouped views such as `Music: Baroque > instrument`
- flat views such as `Music: Modern > index`
- category/subcategory headers remain visible after grouped jumps
- Folder Tree `List files` aligns the Disc ID/relative-folder context at the viewport top and preserves the exact selected resolved candidate file, including a distant final group
- Folder Tree Up/Down, Page Up/Page Down, Home/End navigation remains continuous across virtualized page jumps
- ordinary and Folder Tree Home/End share first/last boundary placement, with the final row at the viewport bottom rather than above a command-specific trailing reserve
- navigation with a remembered selection filtered out begins from the topmost displayed row in both result grids
- manual column resize
- persisted column widths after restart
- switching between views with different visible columns
- typing into text-entry controls does not trigger typed jump
- Shift+Up/Down extends and contracts a contiguous result-grid selection in both directions
- Shift-click selects a contiguous range from the visibly selected row after ordinary arrow navigation
- clicking a single row resets the Shift+Up/Down anchor to that row
- ordinary Up/Down navigation resets the Shift+Up/Down anchor to the newly selected row
- live search text remains responsive while results update
- startup/view switching publishes no transient preview or partial result set
- terminal startup-scan notification does not redraw a scoped catalog view when membership is unchanged
- ordinary double-click follows each remembered setting without falling back when the configured action is unavailable
- standard and alternate media-key modes each invoke contextual playback once, only from the active main window; handled native input returns `TRUE` and does not reach other media applications

When changing editor bindings, editable selectors, or record-transition mechanics, also test:

- edit and save record A, then open record B and confirm every untouched field retains B's value
- close/discard record B, reopen it, and confirm no transient selector or binding state was persisted
- move on to record C and confirm state from neither A nor B appears
- repeat with keyboard and pointer selection where both paths are supported
- verify the stored record as well as the visible control values

### Comments Near WPF Traps

When changing non-obvious WPF mechanics, add or maintain short comments explaining why the code is written that way.

Good comment targets:

- measured previous-row anchoring
- dispatcher-delayed scrolling
- suppression of cell focus visuals
- header sorting that preserves grouping
- disabled column virtualization
- column rebuilds per view
- avoiding repeated width reapplication

Avoid comments that merely restate obvious code.

A stale WPF mechanics comment is a regression risk.
