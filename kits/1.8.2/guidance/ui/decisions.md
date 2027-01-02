# Decisions and risk

### Safety-Critical UI

Safety-critical UI must make risk visible before action.

- Deletion, overwrite, replacement, conflict, unverified mode, suspicious batches, trust failures, permission
  failures, path-safety failures, payment/financial actions, privacy exposure, and irreversible changes require
  clear user-visible treatment.
- Do not hide dangerous actions behind generic success, progress, or completion messages.
- Copy success and verification success must remain distinct when verification matters.
- State which work succeeded and which failed, was skipped or remains uncertain. A successful ordinary copy can be reported as copied. If requested verification fails, report that separately. Never call it verified without the required evidence.
- Destructive or irreversible actions require explicit user intent.
- Defaults should favor inspection and safety over speed when the consequence of mistake is high.
- Warnings should include concrete counts, affected scope, and the reason for concern where practical.
- Confirmation text should name the actual action and object, not merely ask "Are you sure?".

Review surfaces should support safe decisions.

- Show why each action is proposed.
- Show ownership, source, destination, account, environment, or side clearly when relevant.
- Do not rely on indentation alone to convey ownership, hierarchy, or side.
- Keep failures and important skipped work inspectable after completion.
- Provide undo, rollback, restore, or audit trails when the product risk model requires them.

### Privacy, Security, and Trust

Trust-sensitive UI must make boundaries visible.

- Show account, workspace, environment, endpoint, tenant, device, or destination context when an action could
  affect the wrong scope.
- Do not display secrets, tokens, private keys, recovery codes, or sensitive personal data unless necessary for
  the user's task.
- Mask sensitive values by default and provide deliberate reveal/copy actions where appropriate.
- Make external links, downloads, uploads, sharing, publishing, permission grants, and data export explicit.
- Warn before crossing trust boundaries when the consequence is non-obvious.
- Avoid dark patterns that push users toward sharing, consenting, upgrading, or continuing without understanding
  the choice.

### Review before acting

Show relevant scope, ownership and consequences before commitment. A missing resource limits what is known. Keep configured identity distinct from availability. Test cancellation, deliberate removal and return. Where work is batched, show what will run, what is skipped and why. Derive warnings from actual consequences. Check retained choices and an ordinary action with no interruption. Avoid treating a size threshold as a prohibition without project authority.
