# Refresh and virtualisation

### Performance

Keep UI thread work short. Virtualize large lists/grids. Avoid unnecessary property change storms. Coalesce high-frequency progress updates. Load expensive detail on demand while preserving layout and context. Avoid repeated re-rendering that causes flicker, lost focus, lost selection, or scroll jumps. Use asynchronous data loading with cancellation/versioning to prevent stale updates.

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

### Interaction after refresh

Preserve the intended record, focused control, edit buffer, selection, caret and scroll position across asynchronous refresh, reordering and recycled rows. Bind edit state to the record and distinguish programmatic updates from user intent. Wait for the relevant layout or container event before realising an item. Discard stale callbacks after selection changes or closure. Bound retries, handle unavailable items and avoid stealing focus. Use the application’s column sizing and navigation contract at supported scales.

For incremental search or keyboard navigation check repeat, pauses, modifiers, locale, missing matches and moving between views. Use platform and project timing. Avoid depending on a fixed sleep to prove readiness. Test cancellation, slow loading and out-of-order results. Publish coherent results and preserve a visible indication of partial data. Check offscreen items, renewed selection, keyboard and pointer access after activation, an intervening edit and the final realised state. Explain unusual event ordering close to the code.
