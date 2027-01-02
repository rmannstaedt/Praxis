---
name: ui-review
description: Review the entire UI by default for usability, visual design, accessibility, interaction, truthful state, safety, responsiveness and implementation on any UI stack. Follow explicit limits and bounded change assignments.
---

# Review the user interface

Start with the [shared guidance](../../guidance/start.md). If `references/project-guidance.md` exists, check its applicability and use the matching local instructions. Apply the [review policy](../../guidance/policy.md) for scope, evidence, independence and corrections.

Remain read-only unless explicitly asked for fixes. An independent reviewer reports findings to the implementer. Review any UI stack for clarity, trust, truthful state, accessibility, safe interaction, recovery, maintainability and performance.

Use the [My Thoughts progress log](../../guidance/start.md#my-thoughts-progress-log) for longer UI reviews.

## Purpose and triggers

For each important state, can a user explain the following?

- What am I looking at and what is the system doing now?
- What can I safely do, and what will happen if I proceed?
- What has already happened and what needs my attention?
- What failed, was cancelled, was skipped, finished only partly or still needs verification?

Use this skill on request and for changes to screens, windows, navigation, dialogs, forms, grids, lists, menus, detail panes, settings or notifications. Include indirect changes to commands, view models, bindings, selection, filtering, sorting, validation, progress aggregation, permissions, service availability, retry and cancellation. Review accessibility, keyboard use, focus, high contrast, text scaling, localisation and screen reader behaviour.

Include templates, resources, styles, converters, dispatcher work, markup, code behind and UI automation. Check deletion, overwrite, export, permission changes, changes of target, tenant, account or environment and transfers across trust boundaries. A backend change warrants UI review when it affects what the user sees, understands or can do.

## Required standards

Follow the [standards index](../../guidance/index.md), matching prerequisites and [review policy](../../guidance/policy.md) for this assignment. Apply the relevant interface and interaction checks. For WPF cover editor transitions, focus, selection, layout persistence and grouped or virtualised navigation. Compare what users see with stored values and backend outcomes. Check comments explaining non-obvious WPF mechanics.

## User choice

First exercise legitimate actions from mouse and keyboard through command availability, validation and the real effect. Apply the five questions to hidden or disabled controls, then review explanations and recovery. Trace a justified refusal separately. Recheck scope when new effects appear, after a retry and on resumption. Read added topics before acting. Apply the common rules even when this is the only skill installed.

## Inputs and scope

Read the UI requirements, design references, accessibility standards, project conventions and relevant Git changes. Establish the user, task, expected outcome, supported environments, permissions and constraints. Inspect screens, commands, state, services, resources and tests. For a mock-up identify assumptions requiring a running implementation. For a change compare the previous journey with the proposed one.

**Full by default for a general review.** An unqualified request or invocation covers the entire user interface, all workflows, states and supported variants and all applicable aspects. “Review the UI, with extra attention to Settings” still requires Full. A recent diff, prior report, open file, screenshot or highlighted concern can guide the order and depth of checks. None alone narrows the assignment.

**Focused for a bounded assignment.** “Review only keyboard navigation in Settings” limits the assessment to that scope and the connected behaviour needed to judge it. Apply the review policy for implementation checks, corrections, explicit limits and binding obligations. Record the scope and reason. Choose test breadth independently.

For Focused, include shared controls, ways in and out, command and binding paths and downstream effects. Inspect the available source, assets and permitted runtime evidence in either scope.

## Review procedure

When a label, permission or transition expresses a business decision, use `domain-analysis` to identify the applicable rule and vocabulary for this context. Exercise the confirmed example and counterexample. Compare what users see, can do and can recover with the actual outcome. Flag disputed meanings separately from observed defects.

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
- When a user must act to proceed, show the enabled next action immediately in the view or dialog. Keep it visible at the initial scroll position and at supported window sizes. Put required actions outside collapsed sections and scrollable detail lists. When several items need attention, provide an immediately visible way to choose the item and take the required action.
- Disabled commands have discoverable reasons.
- Selection, scroll position, sort, filters, expanded groups, and useful layout preferences are preserved where practical.
- Forms are labeled, validated, recoverable, and do not silently lose input. Label comparisons by what each pane actually shows, such as **Current file** and **Proposed file**.
- A file picker starts from the task's relevant location. For saving a copy of an existing file, start in its folder and suggest a distinct name when that destination is supported. Preserve the user's ability to choose a different location.
- Status language is concrete and not contradictory.
- Technical IDs, internal enum names, artifact paths, raw exceptions, and implementation details stay out of the primary user path unless needed for action.
- Errors say what failed, what can be done, and where detail is available.
- Privacy, account, environment, tenant, destination, and trust boundaries are visible where relevant.
- Compare “Verified” or “Trusted” with the [evidence the operation actually requires](../../guidance/security/cryptography.md). A file that matches its supplied checksum may still have an unknown publisher. Check what the user sees and can do when evidence is missing or fails.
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
| Where lists support row or batch actions, try mouse and keyboard with a selected row, a checked batch and different targets | Follow the product’s selection contract. A batch-only action uses the checked items. Verify any row action reaches the intended row. Explain precedence where both exist. Compare preview and actual targets, including hidden items. |
| Sort, filter, refresh or recycle a row between selecting it and acting | The action still addresses the intended identity. Check hidden selections, multi-select and a target removed elsewhere. |
| Use Enter on a selected row, inside text input and during editing | The intended action fires once. Text entry, composition, navigation and explicit cancellation still work. |
| Close a modal with keyboard only, return to its trigger, then remove the trigger and repeat | Focus returns to a meaningful, visible location. Verify the accessible name, role, value, state and announced result. |
| Open a blocked dialog with a long list and all optional details collapsed | The first view shows what the user must do and an enabled control to do it. Exercise that control by keyboard and pointer without opening or scrolling the details. |
| Resize, increase text size, change locale or theme, reopen on a smaller display | Primary, required and recovery actions remain visible and reachable. Check restored widths, long unbroken labels, wrapping, zoom and contrast. |
| Double-activate a slow command, cancel near commit, close and reopen | Verify actual effect count, pending state, disabled reasons, recovery and the durable result. Check the progress denominator and the cost of computing it. |

For a suspected unintended edit, enumerate every writer including validation, formatting, selection synchronisation, event handlers, delayed callbacks and commands. Compare the lifetimes of the control and model. Locate the first transition where a value changes without user intent. Test the normal next edit as well as the unwanted change.

## Safety-Critical UI Checks

Apply these checks to destructive, irreversible, privileged, privacy-sensitive, security-sensitive, financial, file-sensitive or data-moving workflows. Include deletion, overwrite, export, permission changes and trust boundary crossings.

- Action scope, count, affected object, account/environment/tenant/destination, and consequence are visible before action.
- Confirmation text names the actual action and object rather than only asking "Are you sure?".
- Defaults favor inspection and safety over speed when mistakes are costly.
- Check each claim separately. A completed copy may be shown as copied. A failed check cannot be shown as verified. Preserve authorised continuation after an advisory mismatch and distinguish partial, skipped, cancelled, failed and uncertain effects.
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

Respect desktop availability, live-data restrictions and explicit permission. Use disposable fixtures. When automation fails, distinguish a test setup problem from a product defect by checking the active surface, focus, window state, timing and outcome. Record the active window and visible state. Retain a screenshot and relevant process logs when practical and safe to share. Redact private data and record any evidence gap.

For state leakage or unintended edits, the minimum regression is the complete A → B save, switch, inspect, discard and reopen sequence above. Verify the untouched fields before interacting with B and again after reopening. Check both visible values and stored records. Add transitions for shared controls, reused lists and late selection changes. Demonstrate that automatic updates cannot stand in for user intent.

**If reliable automation does not cover that lifecycle, record a mandatory manual acceptance test.** Specify the environment, harmless records, exact actions, expected visible and persisted values, cleanup and evidence. Keep the affected acceptance open until the test passes. If interaction is unavailable, state the blocker and preserve the scenario. Compilation, markup inspection and isolated binding assertions cannot prove the user-visible fix. Record other unverified interactions and their required checks separately.

For any required interaction that cannot be exercised now, describe the exact manual scenario. Include the environment and initial state, actions in order, visible and persisted outcomes where relevant, failure or recovery evidence and cleanup. State what remains open and why. Preserve the stricter record-transition checks above.

## Severity

Apply the project’s binding scale when defined. Otherwise use these discipline-specific levels. Cite the source and authority of each rule, weigh impact and likelihood, and distinguish blockers from optional improvements.

- **Critical.** UI can cause likely data loss, security/privacy exposure, destructive action confusion, false success, or inaccessible core workflow.
- **High.** UI can mislead users about state, risk, scope, failure, progress, verification, authorization, or command consequences. Serious MVVM boundary violation. Severe responsiveness/accessibility issue.
- **Medium.** Maintainability, clarity, testability, accessibility, layout, state stability, command discoverability, or workflow recovery issue that should be addressed soon.
- **Low.** Minor polish, wording, spacing, naming, or consistency issue that does not currently threaten clarity, accessibility, safety, or maintainability.

Do not inflate cosmetic issues. A different visual arrangement alone cannot block a clear, accessible, consistent interface that fits the workflow.

## Report

1. Give the reviewed baseline, scope and reason, coverage status and overall UI verdict supported by the evidence.
2. Group findings by severity. For each, include a stable ID, screen or symbol, affected users, environment, starting state, shortest action sequence, expected and actual result, evidence, impact, smallest safe correction and regression test.
3. Classify each finding by state, accessibility, layout, wording, presentation or MVVM responsibility, performance, safety or test coverage. Identify any underlying ownership defect.
4. Account for the inventory and applicable aspects, including sound areas and reasons for exclusions. Group related entries only where coverage stays clear.
5. Name unreviewed surfaces, states, variants and aspects with blockers and the evidence needed to finish.
6. Separate inspected sources, prior tests, checks run, runtime gaps and outstanding acceptance scenarios.
7. Say whether `code-review`, `architecture-review`, `refactor-planning` and `documentation-refresh` are warranted and why. Include open questions.
8. When no important issue was found, say so for the assessed scope and include coverage and verification limits.
