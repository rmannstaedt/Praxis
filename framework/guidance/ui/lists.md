# Lists and filtering

### Data Tables, Lists, and Detail Views

Data-dense views should support scanning, comparison, and safe action.

- Choose default columns by user importance, not internal model order.
- Use stable identifiers and meaningful names so rows remain recognizable across refreshes.
- Preserve selection, scroll position, sort, filters, expanded groups, and visible columns where practical.
- Do not let late detail loads overwrite the current selection.
- Show row-level status, warnings, and failures where the user makes row-level decisions.
- Establish what the action targets. A checked batch may be independent of the focused row. Support the actual selection contract with mouse, keyboard and assistive technology. Explain precedence where both exist. Keep availability, preview and execution consistent. Disclose hidden batch members.
- On filtering or refresh, preserve or clear selection according to the product contract. Never redirect a pending action to another object merely because it occupies the same position.
- Keep bulk actions visibly scoped to the selected or filtered set.
- Make dangerous bulk actions disclose count, scope, and consequence before execution.
- Provide copy/export paths for data users may need in reports or diagnostics.

A detail pane should belong to the current selection.

- If the selection changes, stale detail responses must not replace the visible detail.
- If the selected item disappears, show that it disappeared and preserve enough context for the user to understand
  why.
- Do not collapse the detail pane without explanation when data is temporarily unavailable.

### Search, Filtering, and Sorting

Search and filtering should be predictable.

- Make it clear whether search is local, server-side, exact, fuzzy, case-sensitive, or scoped.
- Show active filters and provide a clear way to remove them.
- Preserve filters when returning to a view if the user is likely continuing the same task.
- Avoid hiding important warnings solely because a filter is active; provide a visible indication that hidden
  matches, warnings, or failures exist when that matters.
- Sorting should be stable and understandable for numbers, dates, versions, severity, status, names, and mixed
  values.

No-results states should distinguish between no data, no matches, unavailable data, and errors.
