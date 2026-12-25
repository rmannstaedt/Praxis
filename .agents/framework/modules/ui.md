# User interfaces

Identify the actual presentation framework for each surface. For Windows Presentation Foundation, also read `wpf.md` and `dotnet.md` in this directory. Apply their checks to bindings, commands, dispatcher work and automation. Follow the [shared guidance](../start.md) for missing guides and other stacks.

**Hard requirement.** Show the operation, target, progress and remaining choices truthfully. Preserve unsaved input or warn before losing it. A disabled or destructive action needs a clear reason and an accurate target. A partial result must stay distinguishable from a complete result.

**Strong default.** Exercise the complete editor transition. Change item A, select B, inspect B before editing, discard B and reopen it. Compare visible fields and persisted values for both items. Deliver A's delayed result after switching to B and ensure B keeps its own state. Repeat through keyboard and pointer entry points. Check focus, validation, accessible names, long translations and minimum usable size. Keep operation progress separate from the cost of estimating it.

## Inspect the interaction in context

Begin with the user's goal and prior knowledge. Check whether the opening state explains the next action, how to return, what is selected and what scope the primary action affects. Compare similar workflows for consistent language and command placement. Distinguish task-blocking failures, avoidable friction and preferences about styling.

- **Visual hierarchy.** Check grouping, alignment, typography, spacing, density, target sizes, focus visibility and contrast across supported themes and scales. Give error and recovery actions enough space. Preserve useful user sizing. Check both first use and restored preferences.
- **Forms.** Test empty and partially valid input, paste, undo, validation on submit and returning from an error. Preserve valid input. Associate errors with fields and make them accessible without relying on colour or hover.
- **Lists and search.** Exercise duplicate labels, case and accents, stable sorting, filtering to zero, clearing filters, paging and large data. Distinguish no matches from no data and failed loading. Verify which visible and hidden items a bulk action affects.
- **Feedback.** Test slow discovery before totals are known, a changing total and partial completion. Avoid forcing an expensive preliminary scan just to display a percentage. Check cancel availability, remaining work and whether recovery instructions remain available after reopening.
- **Input and access.** Complete the task with supported keyboard, pointer, touch and assistive paths. Check labels, roles, state changes, logical focus order and announcements. Avoid repeated announcements on every progress tick. Exercise long translations, numbers, dates and right-to-left layouts where supported.
- **Privacy.** Check visible account, environment and destination before sensitive actions. Review error details, copy and export actions, notifications and captured screenshots for unintended disclosure. Keep technical diagnostics accessible without crowding the normal task.
