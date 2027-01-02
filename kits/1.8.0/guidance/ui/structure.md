# Journey and navigation

## Inspect the interaction in context

Begin with the user's goal and prior knowledge. Check whether the opening state explains the next action, how to return, what is selected and what scope the primary action affects. Compare similar workflows for consistent language and command placement. Distinguish task-blocking failures, avoidable friction and preferences about styling.

- **Visual hierarchy.** Check grouping, alignment, typography, spacing, density, target sizes, focus visibility and contrast across supported themes and scales. Give error and recovery actions enough space. Preserve useful user sizing. Check both first use and restored preferences.
- **Forms.** Test empty and partially valid input, paste, undo, validation on submit and returning from an error. Preserve valid input. Associate errors with fields and make them accessible without relying on colour or hover.
- **Lists and search.** Exercise duplicate labels, case and accents, stable sorting, filtering to zero, clearing filters, paging and large data. Distinguish no matches from no data and failed loading. Verify which visible and hidden items a bulk action affects.
- **Feedback.** Test slow discovery before totals are known, a changing total and partial completion. Avoid forcing an expensive preliminary scan just to display a percentage. Check cancel availability, remaining work and whether recovery instructions remain available after reopening.
- **Input and access.** Complete the task with supported keyboard, pointer, touch and assistive paths. Check labels, roles, state changes, logical focus order and announcements. Avoid repeated announcements on every progress tick. Exercise long translations, numbers, dates and right-to-left layouts where supported.
- **Privacy.** Check visible account, environment and destination before sensitive actions. Review error details, copy and export actions, notifications and captured screenshots for unintended disclosure. Keep technical diagnostics accessible without crowding the normal task.

## UI Design Standards

Use this guidance when designing, reviewing, implementing, or refactoring user interfaces.

These standards are reusable across projects. They describe how to make product UIs clear, stable, trustworthy,
accessible, and pleasant to work in. They are not a visual theme guide and should not be applied mechanically to
force unnecessary redesigns.

Project-specific UI mechanics, platform conventions, or product behavior documents may add more specific rules.
Project-specific guidance should not contradict these standards unless the exception is intentional and documented.

### Applying These Standards

Apply these standards by consequence, not by taste.

Review should prioritize user trust, correctness, safety, accessibility, state truthfulness, recoverability, task
clarity, and maintainability. Do not block a change merely because it uses a different visual arrangement if the
interface remains clear, accessible, consistent, and fit for the workflow.

Automated review should be high-signal. It should not spend comments on cosmetic issues that belong to a formatter,
design system, or theme unless the issue affects clarity, accessibility, safety, consistency, or user-visible
behavior.

When making or reviewing UI changes, distinguish:

- blocking issues that can mislead users, hide risk, prevent access, lose work, or break the workflow contract;
- important issues that reduce clarity, accessibility, maintainability, or consistency;
- polish issues that may improve the UI but should not distract from higher-risk concerns;
- theme or style preferences that belong in a project design system rather than one-off review.

### Design Purpose

Good UI design helps users understand:

- what they are looking at;
- what state the system is in;
- what they can safely do now;
- what will happen next;
- what already happened;
- what requires attention.

The UI should reduce guessing. It should not make the user infer application state from console output, invisible
background work, changing button availability, contradictory status text, or implementation artifacts.

Operational tools should feel calm, compact, and work-focused. Prefer dense but readable information, restrained
visual styling, predictable navigation, and controls designed for repeated use.

Consumer or exploratory tools may be more spacious or visually expressive, but they must still keep state, action,
risk, and feedback clear.

### Product Mental Model

Start with the user's mental model, not the implementation's storage model.

- Name concepts the way users think about them.
- Prefer task and workflow concepts over implementation objects when the user is trying to complete work.
- Keep implementation details available for diagnostics, but do not make them primary navigation concepts unless
  they are the user's actual task.
- Keep the user's current object of attention stable across refreshes, selection changes, and background updates.
- Avoid exposing internal topology as unexplained noise.

If the system has multiple runtime actors, such as a UI, orchestrator, service, endpoint, remote process, or
worker, the UI should present their relationship in user-relevant terms. It should show enough state to explain
availability, ownership, responsibility, progress, and failure without forcing the user to understand the
implementation architecture.

### Information Architecture and Navigation

Navigation should match how users understand the task.

- Put the most common and highest-value paths first.
- Keep primary workflows discoverable without requiring knowledge of internal modules, artifact names, database
  tables, routes, queues, or worker names.
- Prefer stable navigation locations for stable product concepts.
- Avoid hiding safety-relevant views behind generic menus or diagnostics-only screens.
- Do not make the user navigate away from the current task merely to understand current state, validation errors,
  or progress.

Back, close, cancel, and exit are different actions.

- Back means navigation unless the screen explicitly says it will cancel or discard work.
- Cancel means stop or abandon a specific operation.
- Close means dismiss the current surface, not necessarily stop durable work.
- Exit means leave the application or product context.
- If any of these actions discard data, stop preparation, abandon a workflow, or leave work running, the UI must
  say so before the action matters.

Long-running durable work should be owned by the backend service or application workflow, not by the lifetime of
a window, tab, dialog, or route.
