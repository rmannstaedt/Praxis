# Interaction regression

### Lessons To Preserve

These lessons are deliberately concrete because they are easy to forget:

- Never make the user stare at a blank screen while the system is working.
- Never bounce the display between earlier and later states because refresh data arrived out of order.
- Never let display text become workflow state.
- Never make the user guess whether work is happening.
- Never expose internal artifacts as primary UI unless they are the user's actual task.
- Report the agreed result. Copying or queueing can succeed on its own. If later work is required, show the remaining steps and reserve end-to-end success for their completion.
- Never let convenience blur ownership: UI controls and observes; workflow owners execute and aggregate.
- Never make a dangerous action look routine.
- Never rely on color alone to convey meaning.
- Never treat accessibility as optional polish.

### Interaction regression checks

Use these checks for every applicable workflow, including keyboard, mouse and assistive input. Document deliberate platform exceptions.

Activation, refresh, and focus recovery must not consume the user's first intentional click. If the application regains focus because the user clicks a button, menu item, row, field, dropdown, picker, or icon, that same click must either perform the visible action or be blocked for a clear user-facing reason. Background or activation refresh work must be deferred, coalesced, cancelled, or made non-disruptive so it cannot disable controls, close popups, rebuild rows, clear selection, or otherwise invalidate that input.

Preserve useful user-adjusted layout such as column order, widths, splitters, filters, sorting, density, and window size where repeated use benefits from it. Provide a reset path when persisted layout can become confusing.

When an application preserves window size and position, restore windows inside the current visible screen area so windows are never stranded off-screen after monitor or resolution changes.

For selectable rows, make selection a deliberate contract: bind selected item/state where the platform supports it, keep selection visible, preserve it across refreshes by stable row identity, and verify that row clicks, double-clicks, embedded buttons, focus changes, and command handlers do not accidentally clear or steal selection.

Verify intentional resizing and ordinary clicks separately. Check for unintended mouse capture or resize handles that interfere with selection.

A detail pane should belong to the current selection. If the selection changes, stale detail responses must not replace visible detail.

Avoid hiding important warnings solely because a filter is active; provide a visible indication that hidden warnings or failures exist when that matters.

Sorting should be stable and understandable for numbers, dates, versions, severity, status, names, and mixed values. No-results states should distinguish no data, no matches, unavailable data, and errors.

Destructive or irreversible actions require explicit user intent. Defaults should favor inspection and safety over speed when the consequence of mistake is high. Confirmation text should name the actual action and object, not merely ask `Are you sure?`.

Let the owning backend/application component aggregate state when it coordinates multiple workers.

Use unit or ViewModel/presenter tests for state transitions, command availability, selection behavior, progress aggregation, display text decisions, and typed-state mapping. Use integration tests when UI state depends on service contracts, refresh timing, routing, authentication, permissions, or runtime topology. Use UI automation or manual checks for critical workflows, layout, blank waiting states, clipping, focus, keyboard navigation, accessibility, and stale/out-of-order update behavior.
