# Interface verification

### Testing and Review

Test UI behavior at the level where the risk lives.

- Use unit or ViewModel tests for state transitions, command availability, selection behavior, progress
  aggregation, display text decisions, and typed-state mapping.
- Use integration tests when UI state depends on service contracts, refresh timing, routing, authentication,
  permissions, or runtime topology.
- Use visual or screenshot checks for layout, blank waiting states, unstable sizing, clipping, overflowing text,
  and control placement.
- Use timed screenshots, recordings, or lightweight instrumentation when perceived delay, flicker, focus loss,
  or layout shift is the problem.
- Test cancellation, restart, refresh, selection changes, repeated runs, and interrupted work.
- Test that stale or out-of-order updates do not regress the UI.
- Test that bounded states map to display labels intentionally.
- Test keyboard navigation and visible focus for important workflows.
- Test critical workflows with assistive technology where accessibility risk is meaningful.

Do not consider a UI change complete merely because it compiles. A UI change is complete when its state,
interaction, layout, accessibility, and failure behavior have been checked at the right level of risk.

### Review Checklist

Before accepting a UI change, ask:

- Does the screen explain what is happening now?
- Does it avoid blank or misleading waiting states?
- Are workflow states bounded, typed, and stable?
- Can late data make the UI regress, flicker, overwrite selection, or show stale detail?
- Are empty, loading, error, partial-success, and success states designed?
- Are primary and secondary actions clearly separated?
- Are disabled commands understandable?
- Is dangerous work clearly visible before execution?
- Are copy, verification, and final success distinct where they matter?
- Is the user's selection, scroll position, filter, sort, and layout preserved where useful?
- Are forms labelled, validated, recoverable, and accessible?
- Can the workflow be operated with keyboard navigation?
- Are focus, accessible names, contrast, target size, and non-color cues adequate?
- Does the layout survive expected window sizes, zoom levels, density, localization, and text expansion?
- Are privacy, account, environment, destination, and trust boundaries visible where relevant?
- Are tests focused on the behavior most likely to regress?

### UI

- Does the screen explain what is happening now?
- Does it avoid blank or misleading waiting states?
- Are workflow states bounded, typed, and stable?
- Can late data regress the UI, flicker, overwrite selection, or show stale detail?
- Are empty, loading, error, partial-success, and success states designed?
- Are disabled commands understandable?
- Is dangerous work clearly visible before execution?
- Are copy, verification, and final success distinct where they matter?
- Is keyboard navigation adequate for important workflows?
- Are focus, accessible names, contrast, target size, and non-color cues adequate?
- Does the layout survive expected window sizes, zoom levels, density, localization, and text expansion?
