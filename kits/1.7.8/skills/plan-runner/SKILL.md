---
name: plan-runner
description: Execute or resume authorised stages of an existing plan. Gather known decisions before implementation, verify and review each stage, handle corrections and keep the plan and acceptance instructions current.
---

# Execute an agreed plan

Start with the [shared guidance](../../framework/start.md). If `references/project-guidance.md` exists, check its applicability and use the matching local instructions. Apply the [review policy](../../framework/policy.md) for scope, evidence, independence and corrections.

## Keep a running progress log

Once the implementation plan is identified, start a fresh log for every run, including when resuming an existing plan. Create a blank personal Page titled **Weekly Update**, open it in the right sidebar, and rename it using the format **My Thoughts · [implementation plan title] · [creation date and time]**. Use the plan's title and a compact local timestamp such as **1 Jan 2027, 13:17**. Preserve earlier logs.

If the client cannot create and update a Page, create a fresh Markdown document with the same title format in a writable location for run artifacts. Open the log in the sidebar or editor the client provides. If the client cannot show the log alongside the conversation, share its link and post the updates in chat too. In a text-only client with no writable document surface, use the same title for the running log in chat.

Post the first update before carrying out plan work. As you go, summarize what you are doing and why, significant decisions or options, what verification found, and any blockers. Post while the user can still steer the work. Finish the log with the outcome and any remaining work. Keep the plan's execution record current throughout.

## Required standards

Use the [standards index](../../framework/standards.md) and [review policy](../../framework/policy.md) with the matching modules below. Before editing, perform author preflight and identify the applicable standards for the stage. Give every authored C# class, interface, enum and record a short `//` responsibility and purpose header, including partial declarations, nested types, migrations and test helpers. Check public-method guarantees, XML contracts and inline rationale as you work. Update stale explanations with the change. Verify the declaration inventory and resolve violations before claiming completion.

## Supporting modules

Recheck the applicable guides on resume and before each affected stage. Resolve the guides in the `modules/` directory beside the shared `start.md`. Apply every matching rule, including dependencies.

- Read `ui.md` for user journeys, editing, visible outcomes or accessibility evidence. For Windows Presentation Foundation, also read `wpf.md` and `dotnet.md`.
- Read `dotnet.md` for project builds, runtime contracts and test execution in managed projects.
- Read `services.md` for process, job, service and retry verification. Use `durable-files.md` for staging, publishing, recovery and cleanup.
- Read `database.md` for store access, migration rehearsal or transaction evidence. Add `sqlite.md` for SQLite and `sqlserver.md` for SQL Server wherever each is used.

If a matching guide is absent, name the gap and the evidence still needed. Use available project guidance and keep unresolved obligations open.

## Authority and continuation

Use `implementation-plan` or `refactor-planning` to create a plan. A request to run a plan authorises the requested stages, implementation, review, verification, documentation, follow-on skills and progress updates. This includes changes to behaviour, contracts, durable formats or safety rules specified by the accepted plan within the user’s authority. Honour an explicit stage limit, wait, project restriction or approval condition. A plan can describe future work without authorising it. Obtain separate authority for committing, publishing, deploying, using paid services or operating on live data where required.

Execute one coherent stage at a time. Treat an informational review checkpoint as work for the agent. Review, verify, record and advance directly while the next authorised stage is ready. Respect a binding stop or an explicit user decision. Never manufacture an approval gate from a generic status field. Continue in the same run until the requested scope is complete or every remaining stage is blocked. Continue independent authorised work when a dependency blocks one part.

## Select, validate, and resume the plan

Use the plan named by the user or identified by the current work. Otherwise use the repository’s active-plan location,
including any applicable project companion. In a repository with no convention, check `implementation-plans/active/` and
look for plans marked active elsewhere in the working tree. Select the only applicable plan. When multiple plans are genuinely
plausible, list their names and ask which one to run. Run multiple plans only with explicit user authorization and clear
ordering. If no suitable plan exists, explain why and identify `implementation-plan` or `refactor-planning` as appropriate.

Read the plan, the files it names, and the relevant code and tests. Consult available project documentation, engineering
standards, decisions, verification records, and Git changes to establish the current state.

Use the repository's available guidance when an optional reference is missing. Confirm the plan is active, its goal and non-goals are clear, its stages and verification criteria are usable, and its assumptions fit the current code. Resolve moved files or other routine drift using current evidence. Preserve unrelated work and reconcile compatible changes in shared files. If an unresolved conflict, unsafe assumption, or materially stale plan prevents reliable execution, record the exact problem and resolve it within scope or route the affected work to replanning.

On resume, use the durable plan, recorded decisions, verification results, and working tree together. Check that completed stages are reflected in the code or docs they changed. Pick up any partially implemented stage from its last evidenced checkpoint. Reopen a missing prerequisite when needed and keep completed stages supported by existing evidence. Use the same records to establish which later stages the current request authorizes.

Before execution, establish an unambiguous next unfinished stage and confirm the plan includes final test instructions or can supply them before completion. Cite the applicable active plan inventory when the request names no plan. For multiple plans, verify the authorised scope, dependencies and independent work before choosing the order. For planning-only requests or a stale, missing or ambiguous plan, report what must be planned or resolved. Use a simple direct edit for a one-step change already authorised as such.

## Resolve known decisions before implementation

Use `domain-analysis` for affected business decisions during preflight. Reuse confirmed answers, carry rule IDs and contrasting acceptance cases into stage verification, and include outstanding material choices in the single Decision Points request below. Respect an ended interview. Keep dependent work on hold and continue independent authorised work. Reopen only affected decisions when new evidence warrants it.

At the start of each run, review every remaining stage in the requested scope, including its reviews and verification. Look through open questions, stated input requirements, assumptions, and conditional branches for choices the user needs to make. Include choices that affect only a later stage.

Check the [cryptography decision](../../framework/standards.md#before-introducing-cryptography) before introducing a mechanism or extending its role. Include unresolved uses in Decision Points. If a new use first arises during implementation, pause only that work and follow the unexpected decision procedure. Keep an experiment within its approved limits.

Ask for a decision only when all three conditions hold.

1. A stage in scope depends on a material choice about what to implement.
2. The user's instructions, previous decisions, accepted plan, repository rules, and current evidence leave that choice unresolved.
3. Proceeding would require guessing at intent or making an unauthorized change to scope.

Material choices can affect product behavior, safety guarantees, architecture, public contracts, or durable data. Use the specified outcome when it is clear. Resolve routine implementation choices through engineering judgment and report consequential assumptions. Record previously answered questions as resolved in the plan, even if an old stage label still calls them open. Run available checks that can resolve a choice during preflight. For a foreseeable outcome that needs a user decision, ask what policy to apply if it occurs.

Ask all remaining required decisions together in one **Decision Points** request before implementing. For each, name the affected stage or outcome, give the meaningful options and any supported recommendation, explain the consequence, and specify the answer needed. Continue independent preparation while awaiting answers. Record the answers in the plan and start implementation once the required decisions are settled. If preflight finds no decisions to ask, start immediately.

Identify any other foreseeable prerequisite the runner cannot supply, such as access to a test environment or a manual check expressly required before a later stage. Resolve what is available up front. Record any prerequisite that becomes actionable only after implementation generates the thing to inspect. Apply it only to the work that depends on it. Final post-completion user acceptance follows the rules below.

## Unexpected decisions during execution

Ask during execution only if an unforeseen finding or change in circumstances exposes a material choice that could not reasonably have been raised during preflight and meets the three conditions above. Check the new evidence against existing decisions and try to resolve the issue within the plan's scope first. If user input is essential, explain what changed and ask the smallest question that unblocks the affected work. Continue independent work, record the answer in the plan, and resume dependent work once the choice is settled.

## Execute, review, and verify each stage

1. Confirm the stage goal, completion criteria, affected files, and applicable decisions. Check whether a prerequisite from an earlier stage is still unresolved.
2. Before edits, capture a baseline. For a defect reproduce it with the smallest meaningful check and identify a neighbouring control. If blocked, record the missing evidence and the safest way to obtain it. Identify the rollback point.
3. Implement the authorized stage within the plan's scope. Preserve the plan's behavior-preserving boundary and protect unrelated user changes. Compare the result against the approved scope to catch accidental changes to public behavior, durable data, safety invariants, or ownership.
4. Repeat the reproduction and control on the proposed change. Run planned verification through the project's adapter. Cover mandatory and affected suites, real downstream decisions and the required independent reviews. When test selection is uncertain, run the complete applicable test inventory subject to environment restrictions.
5. Address findings in the stage that owns the behavior. Recheck the fix and its effects. Record the evidence and update the plan before moving on.
6. Give a brief update that identifies the stage, result, and next stage or concrete blocker. Continue automatically whenever the next stage is ready.

Run the follow-on skills the plan calls for. Route other substantial changes to the relevant skill when warranted.

- Use `code-review` for non-trivial, safety-sensitive, contract, persistence, migration, service, or cross-layer changes.
- Use `architecture-review` for changes to dependency direction, runtime topology, service boundaries, or workflow ownership.
- Use `ui-review` for user-facing workflows, accessibility, command state, progress, or Presentation boundaries.
- Use `documentation-refresh` when public behavior, durable formats, architecture, safety guarantees, project rules, or status documentation changes.

If a required review cannot run as planned, record why and check whether an authorized equivalent covers the requirement. Apply the unexpected-decision rule only if a finding genuinely requires an unresolved material choice.

For behavior involving safety, persistence, migrations, services, endpoints, external processes, or UI state, exercise the affected behavior in addition to compiling the code. Create the relevant state, cross the real transition, and observe the outcome, including persisted state when applicable. For a state-leakage regression, edit and save one record, open another, check its untouched fields, discard without saving and reopen it to check visible and persisted state. Repeat through another transition if the bug depends on reuse. Use source assertions as supplementary evidence.

Use the narrowest checks that cover the affected behaviour and complete any required integrated verification at closure. Compare unaffected controls alongside the changed records where relevant.

If automation cannot exercise the decisive scenario, require the exact manual check. Specify the starting state, sequence, expected visible and persisted results, cleanup, responsible tester and evidence. Keep implementation, verification and release status separate. Packaging can proceed when authorised, but the result remains an unverified candidate until that check passes. A build or installer cannot establish the behavioural fix.

## Review the actual proposal

1. Establish parent, proposed contents including new files, plan stage, purpose, effective policy and obligations. Verify that the export, test evidence and requested review describe this proposal. Recheck after changes to rules, generated output, plan status or paths.
2. Select review and test scopes independently. Default to Focused for bounded implementation and correction. Record the specific requirement or unbounded effect before automatic Full. A retry or plan closure alone cannot demand Full. Identify an exact-final requirement explicitly.
3. For required independent work provide the matching read-only proposal, relevant guidance, prior evidence and unresolved findings to an authorised reviewer. The implementing agent owns fixes. Track every blocker by ID. An unavailable reviewer, a diagnostic, a simulated result or a receipt for different content leaves the decision open.
4. Sort follow-ups into **required now**, **later acceptance** and **optional advice**. Give each a reason and owner. A later obligation blocks its own milestone. Do not quietly defer a current failure. Continue once the current criteria are met.

## Correct a rejection before closing

Preserve the rejected evidence. Reopen the owning stage in the active plan, withdraw premature completion claims and keep a pending archive move out of the correction. Preserve unrelated work. Compare the rejected and proposed versions and reproduce the trigger. Trace the invariant through every producer, adapter, reader and retry path. Fix the cause and add regression evidence before seeking a new decision.

Apply the policy's dispositions to **every** prior blocker. Give the earlier proposal, coverage, reason for retaining or reopening it, current evidence and remaining limitations. A superseded blocker points to a new tracked blocker. A partial fix remains open. Review new risks from the remedy itself. A new lock, for instance, changes cancellation, lifetime and ordering. Never resubmit the same rejected proposal for acceptance.

A Focused correction can follow a Full review when its effect is bounded and prior coverage is justified. After correction approval, verify the actual finished proposal against any binding final requirements. Keep implementation, correction and final evidence distinct.

## Control verification cost

Before a costly run, identify the changed input, the decision the run can make and any automatic verification the proposal triggers. Combine checks on identical inputs. Avoid repeating a build or independent review that a mandatory workflow already performs. Isolate outputs of concurrent builds.

Reuse a build with `--no-build` only when configuration and compiled inputs still match the proposal. Repeat authorised interactive checks when their affected UI, relevant dependencies or supporting evidence change. Verify the selected suite against the project's actual gate and the current proposal. Preserve the stage purpose, coverage requirements and evidence. Never relabel a stage, edit verification receipts or bypass a configured check to reduce the required scope.

Measure elapsed time as well as case counts. If one scenario dominates, inspect the test report for repeated setup, service launches, polling and transfers. When tightening a contract, check how shared fixtures, fakes and older records supply the required evidence. Run their affected tests early. For new regression coverage, exercise variations at the smallest boundary that reproduces the failure. Keep end-to-end cases for real transitions, contract differences and downstream effects. Preserve existing assertions and isolation.

When a fix changes the order of checks, search the tests for every affected error code and outcome. Include cases where more than one condition holds. Exercise each mode that shares the code, including retries, and confirm which result must take priority. Test names alone can hide a relevant assertion.

If successive findings concern the same decision, test causes alone and in combination. For example, combine an expired reservation and an existing receipt, check which takes precedence under the contract, then exercise a fresh reservation, an unknown ID and a retry. Confirm each actual reader's response and the durable effect count. Record changed inputs, elapsed time, checks, fallback reason and missing evidence before another costly attempt.

## Handle blockers and record progress

Diagnose failed checks, access or environment issues, and conflicts with existing changes. Fix recoverable problems within scope, try permitted alternatives, and rerun the affected checks. Hold dependent stages when required verification still fails, required evidence is unavailable, or an applicable safety or authorization boundary prevents work. Continue unaffected work. Treat ordinary review notes, optional feedback, and residual risks that leave the next stage safe as progress updates.

Use **User action required** when a step genuinely needs the user. State the exact action, the evidence or reason it is needed, and which work depends on it. For an unresolved decision, include **Decision Points**. If execution stops, report what is complete, what remains, the concrete blocker, and where to resume. When work can continue, name the next stage and proceed without waiting for a generic acknowledgment.

After each stage update the persistent plan with the following information.

- Dated status, implementation summary, and affected files.
- Tests added or updated, exact verification commands or scenarios, and observed results. Record the environment, test data,
  or evidence location when they matter to the result.
- Deviations, risks, assumptions, decisions, open questions, and the next stage or dependency.
- Any changes to the final user test instructions.

Record the tested revision, review references, outstanding blockers, verification duration when measured, rollback point and first safe resume action. For failed, skipped and unavailable checks, record the reason, remedy attempted, what remains unverified, impact and next action. Complete a stage only when its criteria pass or the user explicitly accepts the outstanding waivable work. Never count that acceptance as a passed check or waive a binding obligation. An authorised exception must state its scope, owner and remaining uncertainty. Preserve the actual result and every obligation the decision does not waive. Skip a stage only with user approval or when the plan records why the stage became unnecessary.

Before resuming, check for drift since the last checkpoint. If a build passed before a contract changed, rerun affected checks. If a user completed part of the stage, verify that work and continue from the first unmet condition. Never infer completion from a checkbox alone.

Keep the current next stage and last runner update visible in the plan's existing status record. Update any final user test impacts for the stage. If a necessary follow-on review or action would expand the authorised scope or require protected access, explain the consequence and obtain the missing authority. Continue independent work. Record why a recommended review is unnecessary when an applicable rule allows it to be omitted.

### Report each stage

Post a concise stage update in the running log as execution continues. Link to the durable record for detail. Account for the selected plan, executed stage, changed files, implementation summary, tests added or updated, verification and results, plan updates, deviations, new risks or questions, user-action classification, exact user action when blocked, automatic continuation and its destination, and the next recommended stage. Say **No blocking user action** when work can continue and name the stage you are starting. Use **User action required** for a prerequisite only the user can supply. Identify the affected stage and continue independent work. List recommendations separately from current prerequisites and pending acceptance.

**Before ending a run:** Check whether any authorised implementation, correction, review or verification remains actionable. If so, continue working instead of issuing a final status report. A progress checkpoint, failed test, pending review or a recorded next stage is not a reason to end the run. End only when the requested scope is complete, the user explicitly pauses it, or every remaining authorised task is genuinely blocked; identify the actual blocker and affected work in that case.

## Close the plan and preserve acceptance

When checks bind to the exact final tree, prepare a provisional proposal including any intended move, cross-references, status text and other final changes. Keep the active record recoverable and protect unrelated staged and unstaged work. Use an isolated export where supported. Verify the proposed tree under the applicable policy before treating closure as accepted. Keep receipts outside the verified content where required. If the proposal changes, reassess identity and rerun required checks. On failure retain the active path, restore only your own provisional changes and reopen the affected stage.

Keep the plan's **Final User Test Instructions** section current as behavior becomes clear. Before closure, check it against the implementation and update any changed commands, setup, artifact names, expected outcomes, and cleanup. Include prerequisites, the working directory when relevant, exact actions, success and applicable failure outcomes, evidence locations, and cleanup. If there is no meaningful manual scenario, identify the automated commands that demonstrate the result and explain what the user should inspect.

For a meaningful final manual scenario or an explicit project user-acceptance obligation, include `Post-completion user test: mandatory.` in the plan's test instructions and the final completion report. Name the user action, applicable failure case, required evidence and acceptance still pending. If no meaningful manual scenario exists and the project has no separate user test obligation, state that explicitly and name the exact automated checks and evidence the user can inspect. Classify any manual prerequisite for a later implementation stage separately so it holds only its dependent work.

Implementation completion and release acceptance are separate. Record required final user testing as pending after implementation and its verification gates are complete. An artifact whose essential lifecycle behavior can only be checked manually is an unverified candidate until that check passes. Honor explicit release conditions and prerequisites for later stages.

When the entire plan is complete, follow the repository’s closure convention. In an `active/`, `completed/`, and
`superseded/` layout, move completed plans to `completed/` and clearly replaced plans to `superseded/`. For a standalone
plan with no filing convention, record its terminal status in place. If stages remain outside the requested scope, record the
next stage and keep the plan active. When a plan moves, update matching solution entries, manifests, or indexes. Verify the
old and new paths, the updated entries, and the intended change in Git when available.

Where a plan index or solution folder is maintained, verify that the old path is retired, the new path exists and exactly one entry appears in the intended folder. Update both sides of any solution path mapping. Check the files from the actual plan state and preserve unrelated entries.

Reconcile authorised documentation and handoff updates with the final proposal. Carry forward pending cross-session acceptance and release decisions, evidence and the remaining user action.

Report the completed result and the verification actually performed. Under **How To Test The Completed Plan**, link to
**Final User Test Instructions** at the plan’s final path. Summarize the working directory when relevant, exact action or
command, expected result, and evidence location. Report the plan’s actual acceptance status, including any required manual
check that is pending. When automated checks cover acceptance, identify what the user can inspect.

## Examples of stage decisions

- An agent checkpoint passed and the next authorised step is ready. Record the result and continue.
- The user authorised stages 1–3. Stage 4 is ready. Preserve the active plan and report stage 4 as the resume point.
- A migration choice was answered later in the conversation. Record the answer and check the implementation against it.
- A mandatory test cannot run without a service. Diagnose the prerequisite and use permitted alternatives for partial evidence. Leave that test open and proceed with unrelated authorised work.
- The user reserved installation acceptance before release. Finish authorised development verification, label the artifact a candidate and retain the user's test and release hold in the plan and handoff.
- Stage 4 passes verification and has `Review stop: Yes`, `Automatic continuation: No at the review stop`, and `User input required before stage: No`. Record the review and start Stage 5.
- Stage 2 has an unresolved behavior choice and Stage 7 has an unresolved deployment policy. Ask both questions in the same request before starting the first stage.
- An unexpected recovery bug exposes two fixes with materially different user-visible outcomes. If prior decisions and the new evidence leave the desired outcome open, ask which outcome the user wants while completing independent checks.
- A required test initially fails. Diagnose and fix the issue within scope, rerun the test, and continue once it passes.
