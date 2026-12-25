---
name: ui-review
description: Review user journeys, controls, visual layout, accessibility, editing, state leakage and interaction safety. Use for a UI audit, a redesigned workflow or a suspected interface regression.
---

# Review a user journey

Start with the [shared guidance](../../framework/start.md). Read this skill’s `references/project-guidance.md` if present and the applicable installed modules. Apply the [review policy](../../framework/policy.md) for scope, evidence, independence and corrections.

Use the [UI module](../../framework/modules/ui.md) and selected platform guidance. Remain read-only. Establish the user, intended task, relevant design decisions, supported environments, permissions and constraints. For a mock-up identify assumptions requiring a running implementation. For a change compare the prior journey with the proposed one.

For Focused, cover the named journey, affected shared controls, ways in and out and downstream effects. For Full, cover all surfaces, workflows and supported variants. Inspect source, binding or event wiring, assets, design guidance, tests and permitted runtime evidence.

## Review procedure

1. **Inventory the UI in scope.** Identify screens, windows, tabs, dialogs, overlays, menus, notifications, shared
   controls, and entry and exit paths. Map the workflows, reachable states, and variants across supported platforms,
   layouts, themes, locales, input methods, roles, permissions, and feature settings.
2. **Track coverage.** Map each surface or workflow to its applicable states, variants, and review aspects. Start with
   the areas below and add any the inventory reveals. Record the evidence, assessment, and open checks, including
   areas that work well and reasons for checks that are inapplicable.
3. **Review flows and transitions.** Trace user intent through navigation, commands, state changes, visible feedback,
   and any consequential persistence or service response. Assess normal, empty, loading, disabled, degraded, error,
   and recovery states where applicable. Check entry and return paths and how the UI behaves on repeated use.
4. **Finish all applicable passes.** Prioritize safety and accessibility for depth. Carry the inventory and coverage
   across passes until the requested scope is addressed. Continue where evidence is available and label the assessment
   partial if any applicable area remains unreviewed. Name the missing surface, state, or aspect, its blocker, and the
   evidence needed to finish. Record open runtime verification separately from source or visual review coverage.

### Minimum coverage areas

- **Navigation and workflow.** Discoverability, task flow, routing, orientation, back and close behavior, and recovery.
- **Visual design and layout.** Hierarchy, typography, spacing, alignment, consistency, readability, overflow, and
  adaptation to supported viewport sizes, density, scaling, and themes.
- **Interaction and feedback.** Controls, forms, commands, selection, editing, validation, focus, shortcuts, and
  supported input methods.
- **Accessibility.** Keyboard operation, assistive technology, names and roles, focus order, contrast, non-color cues,
  target size, and relevant platform accessibility settings.
- **Content and localization.** Labels, help, status and error messages, formats, localization, and text expansion.
- **State, outcomes, and safety.** Progress, availability, cancellation, failure, partial completion, truthful status,
  permissions, privacy, destructive actions, and the UI's relationship to durable state.
- **Responsiveness and implementation.** Startup and interaction latency, behavior under load, bounded rendering,
  state and binding ownership, consistency across shared controls, and verification at UI boundaries.

## Core Checks

Test each point against the actual behaviour and its contract.

- The screen explains what is happening now.
- Empty, loading, waiting, error, partial-success, cancelled, skipped, blocked, and success states are designed.
- Bounded workflow state is typed internally and display text is derived from state.
- Display text is not used as workflow state.
- Late, stale, partial, or out-of-order refresh data cannot regress visible state or overwrite the current selection.
- Progress is useful before it is precise and does not mislead.
- Copy, queue acceptance, save, submit, verification, finalization, and true success remain distinct where the distinction matters.
- Dangerous or irreversible work is visible before action.
- Primary and secondary actions are clear.
- Disabled commands have discoverable reasons.
- Selection, scroll position, sort, filters, expanded groups, and useful layout preferences are preserved where practical.
- Forms are labeled, validated, recoverable, and do not silently lose input.
- Status language is concrete and not contradictory.
- Technical IDs, internal enum names, artifact paths, raw exceptions, and implementation details stay out of the primary user path unless needed for action.
- Errors say what failed, what can be done, and where detail is available.
- Privacy, account, environment, tenant, destination, and trust boundaries are visible where relevant.
- The UI remains responsive during background work.
- Large lists/tables are virtualized or otherwise bounded where necessary.
- Layout survives expected window sizes, zoom levels, density, localization, and text expansion.
- Accessibility, keyboard navigation, focus, accessible names, contrast, target size, non-color cues, and platform accessibility settings are adequate.

## Exercise transitions that a single screenshot misses

| Start and action | Observable proof |
| --- | --- |
| First launch, then a slow refresh with cached results | Distinguish loading, empty, stale and failed states. Keep existing work visible when safe. Confirm the user knows what can be done. |
| Open A, edit and save. Open B without touching its fields, discard and reopen. Repeat after discarding A. | Compare the visible values, identity, dirty state and stored records at every step. Loading B must preserve B. |
| Start a search or validation on A, switch to B, finish B then A | Late work cannot overwrite B, steal focus, enable an invalid action or report completion for the wrong request. |
| Sort, filter, refresh or recycle a row between selecting it and acting | The action still addresses the intended identity. Check hidden selections, multi-select and a target removed elsewhere. |
| Use Enter on a selected row, inside text input and during editing | The intended action fires once. Text entry, composition, navigation and explicit cancellation still work. |
| Close a modal with keyboard only, return to its trigger, then remove the trigger and repeat | Focus returns to a meaningful, visible location. Verify the accessible name, role, value, state and announced result. |
| Resize, increase text size, change locale or theme, reopen on a smaller display | Primary and recovery actions remain reachable. Check restored widths, long unbroken labels, wrapping, zoom and contrast. |
| Double-activate a slow command, cancel near commit, close and reopen | Verify actual effect count, pending state, disabled reasons, recovery and the durable result. Check the progress denominator and the cost of computing it. |

For a suspected unintended edit, enumerate every writer including validation, formatting, selection synchronisation, event handlers, delayed callbacks and commands. Compare the lifetimes of the control and model. Locate the first transition where a value changes without user intent. Test the normal next edit as well as the unwanted change.

## Safety-Critical UI Checks

Apply these checks to irreversible, privileged, sensitive, financial or data-moving workflows.

- Action scope, count, affected object, account/environment/tenant/destination, and consequence are visible before action.
- Confirmation text names the actual action and object rather than only asking "Are you sure?".
- Defaults favor inspection and safety over speed when mistakes are costly.
- Partial, failed, skipped, cancelled, unverified, unauthorized, unstable, or incomplete states are not displayed as success.
- Warnings include concrete reason and affected scope where practical.
- Recovery, undo, rollback, restore, report, or audit path is available when the risk model requires it.

## Testing and Verification

Use interaction and rendering evidence where available and permitted, alongside source inspection and tests. Record
the surface, state, and environment exercised. A screenshot supports the visible state it shows. Verify interaction,
accessibility, responsiveness, and state transitions with evidence suited to those behaviors. Record separately what
was inspected, what existing tests cover, what was exercised in this review, and what still needs runtime verification.

Match each claim to evidence at the right level.

- ViewModel tests for state transitions, command availability, validation, selection behavior, progress aggregation, display text mapping, and stale update handling.
- Integration tests for UI state that depends on services, refresh timing, authentication, permissions, routing, IPC, database state, or runtime topology.
- UI automation for critical workflows where stable enough.
- Visual/screenshot/manual checks for layout, blank waiting states, clipping, overflow, focus, keyboard operation, high contrast, localization/text expansion, and accessibility risk.
- Cancellation, repeated runs, refresh, selection changes, and interrupted work.

Respect desktop availability, live-data restrictions and explicit permission. Use disposable fixtures. When automation fails, distinguish a test setup problem from a product defect by checking the active surface, focus, window state, timing and outcome. Keep only safe, relevant evidence.

If interaction is unavailable or automation cannot prove the sequence, provide a precise manual scenario with prerequisites, actions, expected visible and saved values, cleanup and what remains unverified. Keep any required acceptance test open. A build or static binding check cannot establish user-visible behaviour.

## Report

Lead with findings and evidence under the policy. Include the affected journey and users, environment, starting state, shortest action sequence, expected and observed result, consequence, smallest correction and regression test. Identify any problem with the underlying state owner. Separate measured usability or accessibility failures from optional design suggestions. Report sound areas, coverage limits and outstanding runtime checks even when the source review is clean.
