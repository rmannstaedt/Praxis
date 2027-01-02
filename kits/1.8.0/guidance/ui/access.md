# Keyboard and accessibility

### Accessibility and Keyboard Use

Accessibility is not a separate polish pass. It is part of making state and action legible.

A good UI should be usable without precise mouse work.

- Provide keyboard navigation for lists, grids, tree views, menus, dialogs, forms, tabs, and primary commands.
- Preserve visible focus.
- Keep tab order predictable.
- Do not trap keyboard focus unless the user is in a modal surface that deliberately owns focus.
- Provide a reliable way to leave modal, popover, menu, and command surfaces with the keyboard.
- Make row selection, expand/collapse, filtering, sorting, and command activation keyboard-friendly.
- Use accessible names for important controls.
- Ensure custom controls expose appropriate name, role, value, state, and change notifications.
- Avoid relying on color alone for status, warnings, validation, or selection.
- Use readable contrast and text sizes.
- Keep hit targets large enough and sufficiently spaced for common interactions.
- Support text scaling, zoom, high-contrast modes, reduced-motion preferences, and platform accessibility settings
  where the platform provides them.

Accessibility requirements should be testable. Automated checks are useful but do not replace keyboard testing,
screen reader checks for critical workflows, or human review of meaning, focus order, and recovery.
