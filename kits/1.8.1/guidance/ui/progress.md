# Progress and workflow

### State and Progress

UI state must be stable, bounded, and truthful.

- Represent bounded internal state with enums or dedicated typed models, not strings.
- Derive display text from typed state.
- Do not use human-readable labels as workflow state.
- Treat missing, stale, partial, or out-of-order data as input to the current state, not as permission to regress
  the display to an earlier state.
- Once the UI reaches a later workflow stage, do not bounce it back to an earlier stage unless the user explicitly
  navigates back or the workflow truly restarted.
- If data is temporarily unavailable, show a later-stage waiting message rather than reverting to an earlier
  visual state.
- Keep status aggregation deliberate and tested.

Progress display should be readable before it is precise.

- Avoid blank screens during long-running work.
- Show useful feedback immediately, even if exact totals are not known yet.
- Use indeterminate progress only while no meaningful measurement is available.
- Replace indeterminate progress with measured progress as soon as stable counters exist.
- Do not show misleading estimates. If ETA is not defensible, omit it or say what is still being discovered.
- Distinguish discovery, preparation, execution, verification, finalization, completion, and cleanup when those
  phases matter to the user.
- Preserve visible progress while new detail arrives; avoid flicker and disappearing text.
- Keep completed summaries visible long enough for the user to read them.

Response and feedback should match perceived delay.

- Immediate actions should visibly acknowledge input quickly.
- Longer operations should show ongoing status, not frozen controls.
- Very long operations should support leaving and returning, background continuation, cancellation, or notification
  where the product contract allows it.

### Workflow Screens

Workflow screens should have simple, governed stage transitions.

- Each screen should have one primary purpose.
- Each stage should have a clear heading, current status, primary action, secondary actions, and escape path.
- Do not create extra transient user-facing states merely because the implementation has intermediate tasks.
- Collapse noisy technical states into a smaller set of meaningful user-facing states.
- Show the current stage even while waiting for the first real data.
- Preserve completed stage summaries long enough for the user to read them.
- Do not auto-advance so quickly that important results flash by.
- When a stage has no work to do, state that clearly and explain whether the user can continue, review, or return.

Empty, loading, error, partial, and success states are part of the design.

- Empty states should explain why there is no data and what action, if any, is available.
- Loading states should explain what is being loaded or prepared.
- Error states should say what failed, where practical why it failed, and what can be done.
- Partial success should be shown as partial success, not success.
- Success states should say what changed or that nothing changed.

### Async and Concurrency UX

The UI should show concurrent work as coordinated progress.

- Do not serialize the user's perception merely because the implementation polls several sources.
- Let the owning backend/application component aggregate state when it is responsible for coordinating multiple
  workers.
- The UI should display aggregate state, not reconstruct it by parsing logs or guessing from independent
  fragments.
- If several workers are active, show combined progress and a concise list of active participants when useful.
- Avoid flicker caused by alternating between partial snapshots.
- Throttle or coalesce updates enough to be readable while still feeling live.

Refreshes must be selection-safe.

- Late responses should update only the screen, row, or detail pane they still belong to.
- Selection changes must not allow stale detail loads to overwrite the current selection.
- Background refresh should preserve selected rows, scroll position, filters, and expanded groups when practical.
- Stale data should be marked stale, refreshing, or temporarily unavailable rather than silently treated as current.

### Notifications, Dialogs, and Interruptions

Interruptions should be proportional to consequence.

- Use inline messages for local, recoverable issues.
- Use banners or toast notifications for cross-surface or background events that do not require immediate
  blocking attention.
- Use dialogs for decisions that require focus, confirmation, or interruption.
- Do not use modal dialogs for routine information that could be inline.
- Do not stack modals unless the platform interaction model explicitly supports it and the user can still
  understand where they are.
- Notifications should say what happened, whether action is required, and where to go next.
- Avoid auto-dismissing critical errors or safety warnings before the user can read them.

Keep planned, attempted, committed and verified results distinct where they have different meaning. Explain unknown totals and stale observations. Check fast completion, long pauses, partial failure, cancellation, retry and reopening. Aggregate progress once at its owner. A terminal result must survive late updates. Provide useful detail without forcing users to interpret internal work files.
