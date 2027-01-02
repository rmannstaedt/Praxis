# Wording and layout

### Controls and Layout

Controls should be sized, placed, and named for the task.

- Size controls to their content, frequency, risk, and role.
- Avoid oversized dropdowns, columns, buttons, and empty panels unless they serve a clear scanning, editing, or
  touch-interaction purpose.
- Use compact controls in operational surfaces when compactness improves repeated use without harming readability
  or accessibility.
- Keep primary commands visible.
- Keep secondary technical actions in secondary menus, details panes, command palettes, or diagnostics surfaces.
- Use clear command labels with verbs, such as Run, Pause, Resume, Cancel, Review plan, View details, Apply
  changes, or Export report.
- Disable unavailable commands only when the unavailable state is understandable or explained.
- Prefer preventing impossible actions over letting users fail late, but do not hide important actions so
  completely that the user cannot discover how to become eligible.

Page structure should be steady.

- Avoid layout shifts caused by changing text, late-arriving data, progress bars, validation messages, or control
  visibility.
- Reserve stable space for progress, summaries, validation, and activity text when those elements are expected
  during a workflow.
- Use visual grouping to clarify relationships, not as decoration.
- Do not put cards inside cards unless the nested card represents a clearly distinct object and no simpler
  grouping works.
- Keep text readable inside controls at expected window sizes and zoom levels.
- Avoid making the user scroll, resize, or hover merely to understand the current state.

Preserve useful user-adjusted layout.

- Preserve column order, column widths, splitters, filters, sorting, density, and window size where the product
  benefits from repeated use.
- Default column order should match user importance, not implementation order.
- Remember user layout preferences between sessions when practical.
- Provide a reset path when persisted layout can become confusing.

### Visual Design and Design Systems

This document does not define a visual theme. It defines interaction and clarity standards.

When a project has a design system, component library, or visual token set:

- use the project system before inventing new component variants;
- prefer shared spacing, typography, color, elevation, radius, and motion tokens over one-off values;
- do not use visual novelty to solve an information architecture problem;
- do not create custom controls when standard controls meet the interaction and accessibility requirements;
- document intentional deviations when a new pattern becomes reusable.

Visual emphasis should match task importance and risk.

- The primary action should be visually clear, but not visually aggressive unless urgency is real.
- Destructive actions should be visually and textually distinct from routine actions.
- Status colors must be supported by text, icons, shape, position, or other non-color cues.
- Animation should clarify continuity or change; it should not hide delay, distract from work, or obscure state
  transitions.

### Status, Language, and Feedback

Status language should be direct, human-readable, and derived from truth.

- Avoid contradictory messages.
- Avoid vague status such as "estimating" when the system is really waiting, discovering, preparing, comparing,
  verifying, blocked, retrying, reconnecting, or finalizing.
- Prefer concrete messages such as "Preparing files", "Waiting for server response", "No changes found",
  "3 items need review", or "Verification failed".
- Use calm language for normal waiting and explicit language for risks or failures.
- Keep diagnostic IDs, artifact paths, raw enum names, internal task names, and implementation types out of the
  primary user path unless they are needed for action.
- Put technical details in details panes, advanced menus, logs, reports, diagnostics, or copyable error detail
  sections.

Display text should answer the user's next question.

- If work is happening, say what kind of work and where.
- If work is blocked, say what is blocking it and what action is available.
- If work is complete, say what changed or that nothing changed.
- If a command is disabled, the surrounding UI should make the reason discoverable.
- If the app is waiting for another component, name that component in user-relevant terms.
- If the user must make a decision, explain the consequence of each option.

Use consistent vocabulary.

- Use the same term for the same concept across navigation, headings, buttons, dialogs, logs, reports, and help
  text.
- Do not rename a concept merely because a different layer uses a different implementation term.
- Avoid ambiguous labels such as "keep both" when the actual action is "rename incoming" or "copy as numbered
  duplicate".

### Responsiveness, Density, and Device Fit

Design for the actual environments where the UI will run.

- Define expected minimum window sizes, viewport widths, zoom levels, and input modes.
- Support resizing without hiding primary state or primary actions.
- Prefer responsive reflow over horizontal scrolling for normal content.
- Use horizontal scrolling only where preserving a wide data structure is more useful than reflowing it.
- Do not assume pointer precision. Dense desktop surfaces may still be used with touch, trackpads, remote desktops,
  high DPI displays, or accessibility tools.
- Provide compact and comfortable density only when both are implemented intentionally.

### Internationalization and Localization

Reusable UI standards should assume that text, format, and reading direction may change.

- Do not hard-code user-facing strings in reusable UI components when the project supports localization.
- Leave room for translated text to expand.
- Avoid layouts that depend on fixed English text length.
- Use locale-appropriate date, time, number, currency, pluralization, and list formatting.
- Avoid embedding grammar assumptions in concatenated strings.
- Keep icons, metaphors, examples, and humor understandable across target cultures.
- Support right-to-left and bidirectional text when the product's locale scope requires it.
- Do not use raw internal enum names as localized UI labels.
