# WPF presentation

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
- Test high DPI, text scaling, and high-contrast modes when the project’s instructions require them.
- Use automation properties intentionally when FlaUI or assistive technology needs stable identifiers.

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
4. Project-approved automation for critical end-to-end WPF workflows.
5. Visual/manual checks for layout, accessibility, focus, high DPI, and perceived performance.

Do not consider a WPF change complete merely because it compiles. Check state, interaction, layout, accessibility, and failure behavior at the level of risk.

### WPF/MVVM

- Did ViewModels stay focused on presentation state and application coordination?
- Did code-behind stay limited to WPF mechanics?
- Are bindings simple and reliable?
- Are commands derived from typed state?
- Can stale async results overwrite current UI state?
- Are UI updates performed on the UI thread?
- Are large lists virtualized?
- Are automation ids stable where UI tests or accessibility need them?
- Are ViewModel tests used instead of brittle UI automation where appropriate?
