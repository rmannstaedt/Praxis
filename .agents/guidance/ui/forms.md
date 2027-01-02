# Forms and editing

### Editable Controls And User Intent

Distinguish a user edit from a change caused by loading, refresh, automatic selection or navigation. Trace every writer, including validation, deferred work, shared selection and formatting. Honour the agreed commit action, including intentional autosave. Replacing the current record must not transfer values or pending work from the previous one. Verify the record and control are still the intended targets before applying callbacks. Exercise an edit, release or discard, record switch and reopen. Check both the display and the stored result.

A regression test for cross-record contamination must create the contaminating state before inspecting the target: edit and save record A, open record B, verify untouched fields, close/discard, reopen record B, and verify again. Exercise a further record transition when the same controls or item sources are reused. Verify both the visible form and persisted data. Source/XAML assertions are useful guards, but they do not replace this lifecycle scenario.

### Forms, Input, and Validation

Forms are workflows, not just collections of fields.

- Group fields by user task and decision, not by database schema.
- Put required, risky, or high-value fields where users will see them before submitting.
- Use labels, hints, examples, and defaults to prevent errors before validation runs.
- Mark required fields clearly.
- Avoid placeholder-only labels.
- Preserve user input after validation errors unless preserving it would be unsafe.
- Do not clear a form after failure.
- Do not silently correct user input when the correction changes meaning; show the correction or ask for confirmation.

Validation should help the user recover.

- Validate as early as useful, but avoid noisy validation before the user has had a reasonable chance to enter the
  value.
- Put field-specific errors near the field and provide a summary when multiple errors matter.
- Error text should identify the field, describe the problem, and where possible explain how to fix it.
- Do not rely on color, icons, or borders alone to communicate validation errors.
- For irreversible or high-risk submissions, provide review, confirmation, undo, or recovery as appropriate to the
  risk.

Test two records. Save an edit to A, open B, inspect untouched fields, discard changes and reopen B. Check the stored values and the actual controls. Repeat through another route when reuse matters.
