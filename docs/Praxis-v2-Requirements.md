# Praxis v2 requirements

**Engineering continuity from an idea to a running system**

Product owner: Franz Ruben Mannstaedt · 31 December 2026 · Proposed acceptance baseline for review

## Guiding principle

> **Praxis should increase the quality of software engineering while reducing the amount of human effort required to achieve it. Every additional demand on the user must justify its existence.**

People supply domain knowledge, settle consequential questions and decide what to approve. Praxis should reuse those decisions, carry out the authorised work, check the results and explain anything that still needs attention.

For every new question or manual step, identify the decision it supports or the risk it prevents. If Praxis can obtain the answer from reliable project evidence, it should do so. For example, once the owner has agreed when a reminder can be cancelled, Praxis should use that decision in the specification, plan and tests without asking the owner to enter it three more times.

## Reading the v2 design

Start with [what Praxis does today](Praxis-v2-Behaviour.feature.md#current-behaviour), then read [what v2 would add](Praxis-v2-Behaviour.feature.md#proposed-v2-behaviour). [Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md) describes how to deliver and check those outcomes. The specification and plan await review together.

[Questions Praxis can answer](#what-an-engineer-can-ask-praxis) · [Guided workflow](#from-an-idea-to-production) · [Live decisions](#engineering-decisions-beside-the-conversation) · [Living requirements](#what-survives-a-finished-plan) · [Design and sign-off](#the-two-design-documents) · [What counts as a behaviour](#what-counts-as-a-behaviour) · [Independent specification](#independent-behaviour-specification-and-reconciliation) · [Test-driven design](#test-driven-design) · [Independent tests](#independent-authorship-of-adverse-tests) · [Design selection](#5-design-principle-selection) · [Comparison](#6-design-principle-comparison) · [Impact](#7-find-the-consequences-of-a-change) · [Progress](#8-check-progress-against-evidence) · [Knowledge recovery](#10-recover-knowledge-from-selected-discussions) · [Acceptance](#end-to-end-acceptance)

A developer should be able to describe an idea once, work through it with a coding assistant and come back weeks later with a different assistant. The project should still explain what was decided, what changed, which checks support it and the next safe action. A lead engineer should be able to challenge any of those answers.

Consider a team inheriting a system after its original architect has left. The code still runs, but nobody remembers why a particular check must survive a refactor. The value of Praxis is in recovering the reason, testing it against the current system and making it available precisely when someone proposes to remove that check.

The priority is the quality and continuity of work on a project. **Agent Teams is deferred to v3 for reconsideration.** General team management, inter-agent messaging, scheduling, provider coordination and a team dashboard are outside v2. An independent subagent writing a behaviour specification and tests for a particular change is in scope. Existing independent review obligations still apply. The product direction comes from Ruben’s v2 brief and follow-up. The detailed behaviours and acceptance cases below are proposals for that scope. They do not authorise implementation or release.

**How to read this document.** The 85 numbered requirements describe the intended product. Draft 4 describes 133 existing behaviours and 151 proposed ones. Its [87 acceptance scenarios](Praxis-v2-Behaviour.feature.md#acceptance-scenarios) give specific examples. The [behaviour checks](../.agents/implementation-plans/active/010-praxis-v2.md#behaviour-checks) also cover results that need direct observation. The [further proposals](#further-proposals-to-investigate) remain outside the release criteria. The 14 steps of a developer’s journey are separate from the delivery plan. The plan has 17 stages. The [preliminary stage](../.agents/implementation-plans/active/010-praxis-v2.md#p00--close-the-56-gaps-in-existing-behaviour-tests) protects current behaviour before the 16 development stages begin.

## What an engineer can ask Praxis

A team can use any of these capabilities on an existing project. It can start with one disputed rule or a design question, even when nobody intends to change the code.

| In the developer’s words | What a useful answer looks like |
| --- | --- |
| [“I’ve got an idea. Help me work it through.”](#1-one-way-to-start-or-resume) | One entry point selects the next useful step. Guided mode teaches through the real task. Professional mode keeps the same standards and shortens the explanation. |
| [“Keep our decisions beside this conversation.”](#2-capture-engineering-decisions-while-they-are-made) | A short, correctable record separates what we agreed, what we rejected, why, and what the owner still needs to decide. |
| [“We discussed this months ago. What did we decide?”](#10-recover-knowledge-from-selected-discussions) | Review only the discussions I choose. Show reversals and unresolved conflicts before adding anything to the project. |
| [“What have we promised the customer?”](#3-maintain-requirements-independently-of-delivery-plans) | Show the current requirement, an example that would disprove it, and any difference between what is agreed, implemented and running. |
| [“Plan it, challenge the design, then carry out the approved work.”](#4-design-implement-and-correct) | Trace the rule to the component that enforces it. Close findings with evidence and carry outstanding work into the next session. |
| [“Which design principles govern this project?”](#5-design-principle-selection) | Name the active module and explain the consequences of changing it. |
| [“What would another approach lead us to do differently?”](#6-design-principle-comparison) | Compare the same design under several approaches. Show what each would keep, question or change, even if the team keeps its present principles. |
| [“If I change this, what can we no longer rely on?”](#7-find-the-consequences-of-a-change) | Follow the consequences in both directions. Identify the earlier conclusions worth reopening and the evidence we can still use. |
| [“The tests passed. Can we release?”](#8-check-progress-against-evidence) | Explain what the tests demonstrated, what remains unproven, who can resolve it and the next safe action. |
| [“Show me why this is still blocked.”](#9-make-the-evidence-visible-in-manager) | In Manager, follow a finding back to the affected requirement, decision, responsible stage and evidence. |

## What success looks like

Imagine an engineer working on a contract management application.

> Help me add renewal reminders. Let the account owner cancel a reminder before it goes out. Work through the requirements with me first.

Praxis finds an existing dispatch worker. It asks what should happen when the worker has already taken a copy. The owner chooses a cut-off. Praxis records the decision, shows the proposed requirement and waits at the requested boundary. No code has changed.

When the engineer requests a design, two authors describe the behaviour independently. Praxis reconciles their examples and presents one behaviour specification with the implementation plan. The engineer can see exactly when a customer can still cancel a reminder, what happens next and which cases will prove the rule. After the engineer agrees to both documents and authorises implementation, the team tests the rule at the point where a reminder can still be stopped. The engineer can switch clients, inspect the evidence and resume.

A customer then asks to move the cut-off. The most useful answer is **which earlier conclusions need to be revisited, and why**. The unchanged parts of the product should keep their evidence. This example is the running acceptance case below. The customer’s cancellation rule belongs to that application alone.

## Work and ownership

| Question | Authoritative record | Who decides |
| --- | --- | --- |
| What does a business term mean here? | Domain rules and examples in the relevant context | Domain owner |
| What must the product do? | Current agreed requirements, with proposed revisions kept distinct | Product owner or named delegate |
| What will the change mean in practice? | Behaviour specification with observable examples linked to those requirements and the matching plan | Responsible user or authorised delegate signs off on both documents together |
| Why does a particular example appear in the design? | Both original drafts and the recorded reason for keeping, combining, correcting or excluding a case | The design author records the comparison. The authorised domain owner decides missing business policy. |
| Why was an approach chosen? | Decision with rationale, alternatives and history | Named decision owner |
| Which design principles govern this project? | The active project selection and its approved module revision, with the adoption decision linked | Project maintainer or designated design owner |
| What needs doing next? | Active implementation plan and its stage history | Authorised developer and Plan Runner within the agreed limits |
| Who challenged the expected behaviour? | Independently written cases, assumptions, authorship and the checks they drive | Eligible testing subagent, with disputed business rules decided by their owner |
| What has actually been demonstrated? | Revision-specific checks, observations, reviews and unresolved findings | Check producer and accountable reviewer |
| What is running and accepted? | Deployment observation, acceptance and release decisions for a named environment | Authorised operator and release owner |

A single person can hold several roles. Where independence is required, the author cannot approve their own work. An agreed requirement can precede implementation by months. The previous deployed behaviour, new agreement and outstanding work must all remain visible.

### What a lead engineer should be able to follow

Suppose the owner has just extended the cancellation window. The following example uses illustrative project identifiers.

| Follow the change | What the project should tell you |
| --- | --- |
| Decision `D-14` | The owner chose to allow cancellation after the worker claims a reminder. A claim can precede sending by several minutes. |
| Requirement `REM-07`, revision 2 | Once the user receives confirmation of cancellation, the worker must never send that reminder, even after a restart. |
| Design responsibility | The worker and the cancellation request must agree on which operation won. Changing the screen alone cannot guarantee that. |
| Implementation plan | Revise the worker’s final permission check, the response shown to the user, recovery handling and the relevant guide. |
| Evidence | Pause the worker, cancel, restart and count the sends. A screenshot saying “Cancelled” tells us only what the user saw. |
| Current release | The deployed version still implements revision 1. The owner has agreed revision 2 and its release is pending. |

The same information should be available in reverse. An engineer changing the worker should discover `REM-07` and the reason for the final permission check before removing it.

The [released domain guidance](../kits/1.7.6/skills/domain-analysis/SKILL.md), [planning skill](../kits/1.7.6/skills/implementation-plan/SKILL.md) and [Plan Runner](../kits/1.7.6/skills/plan-runner/SKILL.md) already cover parts of this journey. V2 connects them, preserves the project’s vocabulary and makes their results inspectable. A team can start with one feature in an established codebase.

## 1. One way to start or resume

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| FLOW-01 | Offer one discoverable `praxis` entry point in each supported client. Interpret plain language, inspect the current project, reuse existing work and select the applicable specialist skills. Keep direct access to those skills. | A first-time user can start with an idea. A returning user can say “Continue the reminders work” without knowing a skill name or receiving a duplicate plan. |
| FLOW-02 | Adapt the work to scope, uncertainty and risk. Explain consequential omissions. If a necessary skill or capability is absent, name the gap and preserve the outstanding work. | A wording correction needs no new domain interview or project plan. A change to a durable protocol brings its consumers, migration and recovery into scope. |
| FLOW-03 | Support Guided and Professional operation. Guided explains the purpose of significant steps and teaches through a real change. Professional keeps routine work quiet. Both respect identical standards, authority and review requirements. | Switch modes during planning. The next explanation changes. The requirements, obligations and approvals stay intact. |
| FLOW-04 | Distinguish discussion, recording decisions, planning, implementation, live tests, source control, deployment and publication. Reuse explicit authority and continue through permitted checkpoints. Ask only for material decisions or missing authority. | “Plan only” stops before code. “Run stages 1–3” continues through successful checks and stops before stage 4. Neither permits publication. |
| FLOW-05 | Recover from interruption using project records, the actual files and current permissions. Identify what changed since the last checkpoint. | An interrupted stage resumes at the first unverified action. A second plausible plan prompts a choice. A changed target or missing prerequisite cannot silently redirect work. |
| FLOW-06 | Carry a new idea through the applicable steps below from one invocation. Show the current outcome, the next decision and the reason for any return to an earlier step. Let a user join or leave the workflow at any point. | Start with no solution or plan. A design review exposes an unresolved domain rule. Resolve it once and continue from that point. A small edit avoids unnecessary ceremony. |

### From an idea to production

> $praxis I’d like to help small businesses manage their contractual obligations. Where do we start?

On an empty project the first useful answer might be a question about who is responsible for a renewal. On an existing system Praxis should first find out what “renewal” already means there. A developer can enter at any point, return to an earlier decision or ask for one activity alone.

| Step | What the developer should get |
| --- | --- |
| 1. Explore the idea | A concrete problem, intended users, outcome and constraints. |
| 2. Discover the domain | The team’s own terms, owners, exceptions and examples. A claim and a send are different events. |
| 3. Agree requirements | A reviewable promise, its limits and examples in the language of the people affected. |
| 4. Design the system | Two authors independently list what people can do and what they will see or find in their data. They reconcile the lists and their examples into one specification. |
| 5. Challenge the architecture | An explanation of whether the design can enforce the promise at the point that matters. |
| 6. Plan implementation | Ordered changes linked to the agreed requirements and numbered behaviours, with checks and recovery points. |
| 7. Review and agree the design | Check the specification and plan for lost protections, overlooked consumers and missing permissions. Obtain the user’s sign-off on both for the proposed work. |
| 8. Implement | Within the authorised scope, obtain the required independently authored tests first and use Plan Runner to deliver the change under the project’s design principles. |
| 9. Verify | Compare actual results with each agreed example. Show which outcomes remain unverified. |
| 10. Review the engineering | Findings about code, architecture, interaction and consequences for other components. |
| 11. Correct and recheck | Repairs, regression evidence and a disposition for each earlier finding. |
| 12. Establish acceptance | A reproducible user test and a clear account of outstanding decisions. |
| 13. Deliver | Current documentation, a handover, a candidate and the applicable deployment and recovery procedure. |
| 14. Follow up in production | With permission, verify the running version and its behaviour. Feed lessons back as proposed changes to project knowledge. |

These steps describe the full journey. A spelling fix can finish in a few steps. A disputed business rule can send a design back to discovery. Neither a step number nor a saved plan grants permission.

**Guided.** “The worker may already have copied this reminder. Let’s pause it there and see whether cancelling still prevents a send.” Explain why that observation matters and let the developer inspect it.

**Professional.** “Cancellation after claim is unverified. I’ll check the send count across a restart.” Do the authorised work quietly. Both modes stop for the same unresolved business decision and require the same evidence.

**First-use benchmark.** [OpenSpec’s optional Onboard workflow](https://openspec.dev/docs/profiles) teaches a complete change on a real project. A first-time Praxis user must also be able to finish one real, bounded change with explanations. To go further, the same route must expose a consequential domain question, demonstrate a test that can catch the wrong answer, survive a new session and revisit affected evidence after a requirement changes. This is an acceptance target. No comparative performance claim is implied.

## 2. Capture engineering decisions while they are made

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| DEC-01 | Maintain concise notes during authorised design and development discussions. Show agreed decisions, options, open questions, consequences and work that can proceed. Offer them beside the Codex conversation when supported. | While discussing cancellation, the engineer can see the agreed owner and unresolved cut-off without searching chat. A client without a side panel can open the same project record. |
| DEC-02 | Record stable identity, scope, source, accountable owner, date when known, alternatives, rationale and effects. Preserve distinctions between proposed, inferred, unknown, disputed and confirmed. Retain rejected and superseded decisions with their reasons and successors. | Two proposals and no reply leave the question open. A confirmed reversal retires the earlier choice and preserves both explanations. |
| DEC-03 | Show the proposed change to an authoritative record, protect concurrent edits and honour the permitted scope of automatic note taking. Approval of a decision does not confer implementation authority. | Correct a mistaken summary before accepting it. An old sidebar view cannot overwrite the correction. A chat-only discussion produces no project writes. |
| DEC-04 | Keep durable knowledge with the project, in human-readable, versionable records outside managed framework content. Reuse existing records and link related material. Keep private working notes separate. | Reopen a copy with Manager closed or switch from Codex to Claude Code. The same decisions remain understandable without the original chat. A framework update or uninstall leaves them intact. |
| DEC-05 | Let an engineer select a live note to inspect its rationale, source, rejected alternatives, consequences and amendments. Recall the relevant decision when a later request threatens its guarantee. | A developer proposes removing an apparently redundant validation. Praxis identifies the earlier failure that justified it and the check needed before changing it. |

### Engineering Decisions beside the conversation

> Keep track of what we decide about framework adoption as we talk. Show me what is still open.

With permission, maintain a short, editable set of project notes in the Codex side panel as the discussion unfolds. Use Codex sidebar notes if the client exposes a supported way to update them. A project Markdown file beside the conversation can provide the same working view. Other clients can open the same record. Keep the durable knowledge accessible when the chat is gone.

The following entries illustrate a design discussion. Their identifiers and states are examples.

| Decision | State | What the engineer sees |
| --- | --- | --- |
| DEC-014 | Confirmed | Keep rollback records in private user storage. |
| DEC-015 | Confirmed | Preserve project-specific knowledge during framework adoption. |
| DEC-016 | Rejected | Storing rollback records beside the projects would leave application data in the workspace. See DEC-014. |
| DEC-017 | Proposed | Let an administrator compare two releases before selection. The owner has yet to confirm the proposal. |

Select DEC-014 to see who decided it, what alternative was rejected, why it mattered and which recovery checks depend on it. If someone later proposes moving the files, surface that reasoning while the proposal is still open. A correction updates the draft in view. A reversal of a confirmed decision retains both versions.

## 3. Maintain requirements independently of delivery plans

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| REQ-01 | Provide a dedicated `requirements` skill for new and existing features. Examine confirmed rules, current behaviour, tests and discussions. Ask the owner about material ambiguities, exceptions and conflicting sources. | Existing code sends after the worker claims a reminder. The owner expects cancellation until dispatch. Treat the passing test as evidence of current behaviour and flag the conflict. |
| REQ-02 | Describe a capability with stable requirement IDs, revision, owner, status, scope, linked rules, observable outcome, constraints and acceptance examples. Cover functional and quality requirements where applicable. | Capture the normal case, an exception, a counterexample and recovery. A latency requirement identifies a workload and measure or remains open for clarification. |
| REQ-03 | Present additions, modifications, renames and retirements for review. Keep proposed wording distinct from the current agreement. Preserve history and update affected references without silently changing unrelated requirements. | A rename preserves identity. Rejecting a proposal leaves the current agreement intact. A retired requirement remains traceable from an archived plan. |
| REQ-04 | Reconcile the current agreement, observed implementation and deployed versions. Identify unimplemented, partially implemented, unverified and conflicting behaviour. | A new requirement appears immediately after agreement. It cannot appear as delivered because a document changed or a plan closed. |
| REQ-05 | Use the agreed requirements to produce or revise one reconciled behaviour specification and its matching implementation plan. Trace each affected revision through behaviours, scenarios or direct checks, decisions, responsible components, stages, acceptance checks and evidence in both directions. | Starting from a failed test, find the requirement at risk. Starting from a requirement, identify unchecked outcomes and remaining work without reading finished plans end to end. |
| REQ-06 | Keep a coherent description of current product behaviour by capability across successive changes. Reuse the team’s authoritative specification, terms and identifiers. Keep earlier revisions and evidence reachable after plans close. | Archive a plan, change the requirement twice and give an unfamiliar developer the project without chat history. They can identify today’s promise, its predecessor, the owner and gaps in proof. |

### What survives a finished plan

A new maintainer should be able to ask “What must this product do today?” without reconstructing the answer from old task lists. A requirement lives with the capability. A decision explains a choice until a successor replaces it. A plan describes one change and can be archived. Evidence remains tied to what was actually checked.

Consider a second example from transfer scheduling. The identifiers below belong to the sample project.

| Follow `REQ-SYNC-027` | What must remain discoverable |
| --- | --- |
| Current promise | A temporary failure on one transfer must allow unrelated transfers to continue. |
| Domain and ownership | Define independence in terms of the resources the transfers share. Identify who owns retry timing and which queue selects ready work. |
| Implementation and plan | Find the queue, retry policy and the relevant stages of the archived change. |
| Acceptance and recovery | Observe B completing while A is still blocked. Restore access and observe A completing. A final list of two successful transfers cannot establish the order. |
| Review and future work | Show which review addressed the ordering guarantee. When a later change touches retry scheduling, raise the guarantee even if the request never mentions it. |

A team with incomplete documentation can start from observed behaviour, tests and selected conversations. Mark reconstructed claims as provisional, surface contradictions and ask the responsible owner what the product should promise.

## The two design documents

**The user should be able to judge the proposed system before anyone builds it.** At the end of design, present these two documents together, with the behaviour specification first.

| Document | The question it answers | What the reader gets |
| --- | --- | --- |
| **Testable behaviour specification** | What will I be able to do, and what will happen when I do it? | A short, numbered list for each feature. Each entry gives the situation, action and observable result. Detailed acceptance scenarios follow the lists. |
| **Implementation plan** | How will the team deliver and prove that behaviour? | Ordered changes with responsibilities, risks, checks, recovery and links back to the behaviours and examples. |

The agreed requirements explain the purpose and scope. Reuse them as context. Keep the examples with the feature as it evolves. A delivery plan can close while the behaviour specification continues to describe the product. A user who asks only for advice can stop before design. A small correction to an existing design can reuse the two documents.

### What counts as a behaviour

**What can someone see on screen or verify in the data after the action?** Write that result in the words the user knows. A change to a project file counts even when no window opens. An answer in a coding client counts because the user can read it. An internal calculation belongs in the plan unless it has an observable effect.

Take [project selection in Manager](Praxis-v2-Behaviour.feature.md#select-projects-and-choose-an-operation). “Resolve the selection” gives a tester nothing to check. These three actions do.

| When you… | What you can check |
| --- | --- |
| Click a project row (B018). | Manager highlights it and shows its details. |
| Check its box (B019). | The selected count increases by one. |
| Check two projects, highlight a third and choose **Apply framework** (B026). | The preview lists the two checked projects. The third is absent. |

Keep each independently testable result easy to find. Say when a result depends on earlier state. For a cancellation, identify which files or values must still match the original. For a refused action, say what the person sees and what is protected. An event such as a deadline can take the place of a click.

For an existing product, distinguish what people can do today from what the change adds, alters or removes. Cover the affected features and the promises they depend on. A small change can reuse the rest of the specification. Keep the numbers stable across revisions and record any deliberate change to a promise.

### What the owner signs off on

Consider a bookstore. The owner wants customers to get **20% off an eligible book with SUMMER**. For this illustration, the owner has confirmed the normal price without a coupon. Each purchase is for one eligible book with no other charges or discounts.

| Starting situation | Customer action | Expected result |
| --- | --- | --- |
| A book costs €50 | Buy it with SUMMER | The customer saves €10 and pays €40. |
| A book costs €100 | Buy it with SUMMER | The customer saves €20 and pays €80. |
| A book costs €50 | Buy it without a coupon | The customer pays €50. |

The owner can immediately see what changes and what stays the same. A €100 purchase alone would let a flat €20 discount pass. The €50 purchase exposes the error. If the owner has yet to decide how several books qualify, show that question beside the examples and leave that part open.

The companion plan identifies where the discount is applied, how to check the amount actually charged on all three purchases, and how to recover if checkout goes wrong. The owner can challenge either document before agreeing to both.

### Behaviour and approval requirements

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| BDD-01 | For each design, produce or update one reconciled, testable behaviour specification and an implementation plan covering the same change. Present both together before implementation. Reuse the project’s existing documents and conventions where possible. | A design-only request returns both documents. The owner can move from a proposed feature to the work that delivers it. The application is unchanged. |
| BDD-02 | Describe each feature in the context of its requirement. Use the affected person’s language, goal and observable results. Name a control when its use affects the result. Keep code, test mechanics and layout details in the plan. Ask about consequential ambiguities. | Give a shop owner the requirement and specification alone. They can explain the price with and without SUMMER, challenge a wrong total and identify the unanswered question about several books. |
| BDD-03 | Agree concrete examples that distinguish correct behaviour from plausible mistakes. Include relevant exceptions, boundaries, failures, recovery and effects that must never occur. Give a measurable condition for a quality promise. | A successful cancellation prevents the reminder being sent even after a restart. An earlier cancellation on one side of the deadline and a late one on the other have distinct expected outcomes. |
| BDD-04 | Keep stable references from each requirement revision to its numbered behaviours and examples, planned work, checks and results, and back. Flag missing, inconsistent or obsolete links before starting the affected work. Preserve prior decisions when plans close. | A full-price example has no corresponding check in the plan. Show the gap to the user. Closing an earlier plan leaves the current examples and earlier results accessible. |
| BDD-05 | Make each agreed example precise enough to execute. Connect automatable examples to checks in the project’s testing tools using the agreed inputs and expected results. Show which examples can run, which ran and what they actually proved. | The €50 example is readable before checkout exists. Connecting it to a check makes it runnable. A broken test setup leaves the price unknown. Only observing the charge can confirm it. |
| BDD-06 | Require the responsible user’s direct or implicit sign-off on the reconciled specification and plan for the scope to proceed. A grant limited to one stage accepts only that scope unless the user explicitly agrees to more. Present the current pair and its effects first. Keep the user’s decision, scope, source and both revisions together. Record permission to implement separately, even when the same instruction supplies both. | “I approve both. Wait.” records agreement only. “Implement this design” after seeing one clear pair accepts it and permits that work. Silence, approval of only one document, or “Go ahead” with two possible proposals leaves agreement pending. |
| BDD-07 | If either document materially changes the agreed outcome, scope, risk or verification, show the differences and obtain agreement on the revised pair for the affected work. Keep the earlier decision as history. Continue unaffected authorised work. | Changing 20% to 25% would reduce the €50 charge from €40 to €37.50. Show that difference. A proposal to send customer data elsewhere also needs a decision. A spelling correction with no change of meaning does not reopen approval. |
| BDD-08 | Begin each specification with numbered behaviours grouped by feature in the order people use them. Distinguish existing, changed and new effects. Put detailed scenarios afterwards. | An owner can find what clicking a row does, what checking a box does and which projects will be affected without reading a test script. |
| BDD-09 | Give each behaviour a starting condition where needed, an action or event and a result visible on screen or verifiable in data. State what must stay unchanged when that matters. Move internal work into the plan. | “Calculate the discount” alone fails this check. “Buy a €50 book with SUMMER and pay €40” passes. Cancelling an update can be checked against the original project files. |
| BDD-10 | Identify how to check each behaviour. Link it to the relevant acceptance scenarios or to a direct exercise with a stated observation. Trace each check back to its behaviour and requirement. | Remove the only check for a preview. The plan review identifies the unchecked behaviour even if all the remaining scenarios pass. |

### Independent behaviour specification and reconciliation

**Every design starts with two readings of the same requirements.** The design author writes the first account of what people will experience. A fresh subagent writes a complete account for the same scope without seeing the first. Before the user signs off, Praxis checks the two accounts against each other and against the requirements. The user receives one reconciled behaviour specification and the matching implementation plan.

Imagine two reminders are due. Anna cancels on time. Ben cancels too late. One author checks that exactly one reminder goes out. The other checks that Ben receives his. Sending Anna’s reminder alone would pass the first check. Sending Ben’s twice could pass the second. The reconciled example must require **zero sends to Anna and exactly one to Ben**. The team must also check the response each person receives. This is how reconciliation can improve on *both* drafts.

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| REC-01 | For every new design or material revision, give both authors the same affected requirements, revisions, scope, domain facts and owner-confirmed constraints. Each independently lists the affected actions and visible or saved results before adding examples of normal, adverse and unchanged outcomes. Identify any examples already supplied by the owner. | Both authors address the same booking and refund rules. Two drafts based on different deadlines cannot establish a disagreement about one rule. |
| REC-02 | The independent author must be a fresh subagent who did not contribute to the primary draft or affected implementation. Exclude the other draft, proposed solution, implementation plan, code, inherited design discussion and suggested tests from its brief. Record the inputs and preserve both original drafts before comparison. | An author has seen the solution in a forwarded message. Retain the useful suggestion as such, disclose the exposure and obtain an eligible independent account. Renaming the author or reviewing the first draft cannot supply it. |
| REC-03 | Compare the behaviour lists in both directions, then compare their examples. Match by user, starting condition, event and observable effects. Identify equivalent cases, distinct protections, omissions on either side, conflicting outcomes, unsupported assumptions and gaps common to both. Explain what mistake could still pass each account. | Both drafts promise an email but miss the required confirmation at checkout. Even agreement on every requirement number leaves that mistake undetected. |
| REC-04 | Resolve each material difference against the agreed rule or a decision by its authorised owner. Keep the sources, consequences, chosen outcome, reason, decision owner where needed and affected behaviour and example IDs. Preserve useful checks from both drafts. Make open questions and their effect on the work visible. | “Up to and including noon” resolves a boundary directly. Two different proposed refund amounts for a partly used booking need an owner decision if the rule is silent. Neither author can choose on the owner’s behalf. |
| REC-05 | Present one list of reconciled behaviours followed by its acceptance scenarios. Update the matching plan and checks in both directions. Keep drafts and comparison history available as supporting evidence. Only the reconciled pair goes to the user for sign-off. Check completeness against each source before presenting affected work as ready. | The plan checks the recipient but omits the number of sends. The design still has a gap. After correction, the user sees two documents and can inspect the reason for the added check without approving the drafts separately. |
| REC-06 | If independence, a source revision, a decision or a required link is missing, keep the affected design visibly pending. On a material change to requirements or intended behaviour, repeat independent drafting and reconciliation for the affected scope before renewed agreement. Keep earlier decisions and unaffected authorised work intact. | On resumption an agreed refund amount has changed. Reconcile that change against the new revision. Unrelated delivery work can continue. A spelling correction with unchanged meaning can reuse the existing comparison. |

**How much work is appropriate?** The same discipline applies in Guided and Professional modes, through the main entry point and when a specialist is used directly. A small rule change can use two short sets of examples. A question, a read-only comparison or a purely editorial correction need not start a new design. When only the technical plan changes, revisit the effects and coverage. Apply BDD-07 to material risk or permission changes even if the existing behaviour examples remain valid.

The independent specification author may also write the executable checks while eligible under ADV-01–ADV-05. The design author can propose examples. Before counting them as independent tests, the testing author must derive and own their cases and assertions. The person resolving business policy, the user accepting the pair and the independent engineering reviewer have distinct responsibilities. Agreement on the requirements alone authorises no coding.

The [earlier comparison of scenarios](reviews/praxis-v2/Reconciliation.md) and [comparison of behaviour lists](../.agents/implementation-plans/active/010-praxis-v2.md#how-the-behaviour-lists-were-reconciled) show how the drafts for Praxis v2 were combined. The current design still awaits agreement.

### Test-driven design

[Behaviour-Driven Development](https://cucumber.io/docs/bdd/) helps the team agree what a feature means through examples. [Acceptance test-driven development](https://agilealliance.org/glossary/atdd/) uses those examples to guide the work. [Test-driven development](https://martinfowler.com/bliki/TestDrivenDevelopment.html) gives the developer a short cycle for each change. These practices apply across all design principle selections.

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| TDD-01 | Before changing application behaviour, obtain or select a check meeting the authorship rules below for the agreed outcome. Show that it fails for the expected reason. Make the smallest effective change, rerun the same check, then improve the design with the checks still passing. Retain the observations. | Reproduce an incorrect charge before the repair. A checkout that never starts cannot demonstrate the price defect. After the repair the same purchase must cost €40. |
| TDD-02 | Challenge the test with a plausible wrong result and an unaffected case. Protect the agreed outcome during corrections. Any proposed change to that promise goes back to the user. | A flat €20 reduction fails the €50 case. The full-price purchase still costs €50. Changing the expected price to €30 or skipping the failing example cannot complete the repair. |
| TDD-03 | For preservation work, demonstrate existing behaviour before changing it and repeat the same checks afterwards. If automation cannot observe a required effect, specify a repeatable observation, responsible person and expected outcome. Keep it outstanding until observed. | Reorganising checkout preserves the amounts on all three purchases. A screen showing €40 cannot establish the amount charged. The check remains open until someone can verify the charge. |

When an existing check already passes, establish whether the outcome is already present or the check misses something. Record what was demonstrated. A team should never have to introduce a defect to manufacture a failing test.

### Independent authorship of adverse tests

**What plausible mistake could pass the obvious examples?** Give a fresh testing subagent the business requirement and the observable contract. Let it choose inputs, sequences and expected results before hearing how the developer intends to solve the problem. A different author can spot a shared assumption. Independence alone cannot guarantee that anyone will spot it.

In the bookstore, suppose a customer returns to the basket after applying SUMMER. Checkout recalculates the total. Does the same purchase still cost €40? Applying 20% twice would give €32. If the owner confirms the discount applies once per purchase, add the repeated calculation and an unchanged full-price control to the agreed examples. Until then, record the question. A tester can discover a missing rule. The owner decides it.

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| ADV-01 | A separate subagent who contributed no production code to the behaviour under test must author every behavioural, integration and system test, including the cases, data, expected outcomes and automated assertions or manual procedures. Apply this to new tests and revisions. Check participation across the whole path being exercised. | A developer who implemented just the payment step cannot author the integration test for basket through payment. Renaming that developer “tester”, having a different agent run the test or obtaining independent review leaves authorship unchanged. |
| ADV-02 | Derive adverse cases from the requirement and observable contract before revealing the proposed solution, implementer’s reasoning or suggested tests. Include a realistic way the rule could break, the effect that would expose it and an unaffected control. Reconcile with the user’s examples before sign-off. Ask about ambiguous results. | The ordinary purchase works. Recalculating the same basket may apply the discount again. The owner confirms the rule before the tester treats €32 as a defect. The purchase without a coupon still costs €50. |
| ADV-03 | Use independent authors for unit tests wherever the unit has a stable, testable responsibility. Where an internal detail has no separate contract, record the reason for local unit checks and identify the independent test of the enclosing behaviour. Classify a check by the promise it proves, even when it runs as a unit test. | A discount calculation with defined inputs and results can be tested independently before checkout exists. Replacing a temporary helper may retire its local checks. The independent proof of the discount survives. |
| ADV-04 | Keep the original independent test and failure available through correction. The implementer fixes production code. An eligible test author investigates test faults and revises tests with reasons. Take disputed business outcomes back to the owner. Recheck independence if either author changes roles. | The expected charge is €40 and the actual charge is €45. The implementer cannot make it pass by accepting €45. If the test author helps write the fix, obtain fresh independent coverage for the corrected behaviour. |
| ADV-05 | Show who designed each test, which behaviour and revision it covers, what the author saw before choosing the cases and whether the author contributed to that code. Keep authorship, execution, results and independent review distinct. If a separate author is unavailable or unverified, show the gap and the work it affects. | A passing suite written by the implementer remains useful evidence of what ran. Independent coverage remains outstanding. The team can see which work can continue and where a new test author is needed. |

**Which tests belong at which level?** A behaviour example can be proved by a unit test, an integration test or a whole-system exercise. Choose the simplest check that actually observes the promised effect. The stricter authorship requirement follows the behaviour. A small calculation can prove the discount amount. Verifying the customer’s actual charge requires observing the purchase through payment. Use existing tools and shared setup when suitable. Avoid creating a new interface solely to give an incidental helper a separate test.

For Praxis itself, [examples 039–047](Praxis-v2-Behaviour.feature.md#rule-a-separate-test-author-challenges-the-change) illustrate the policy. They describe a proposed v2 capability. The distinction between test authorship and review builds on [ISTQB’s discussion of independent testing](https://istqb.org/wp-content/uploads/2024/11/ISTQB_CTFL_Syllabus_v4.0.1.pdf#page=22). The specific subagent requirements are Praxis design decisions.

## 4. Design, implement and correct

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| ENG-01 | Establish the problem, users, constraints, existing design and domain boundaries. Compare approaches and review the proposed architecture before consequential implementation. | Trace cancellation from the screen through durable state to the worker’s last decision before sending. A screen-only solution fails the design review. |
| ENG-02 | Plan verifiable stages with dependencies, preservation rules, authority, tests, recovery, acceptance and rollback points. Check the plan against requirements, architecture and omitted consumers before running it. | A design names a worker but its plan covers only the screen. Flag the missing work before code changes. |
| ENG-03 | Execute authorised stages through Plan Runner. Apply project standards, establish the relevant tests first, make justified improvements to the affected design and code, check the results, review code and affected architecture or UI, correct defects and obtain fresh verification. Preserve prior blockers until each has an evidenced disposition. | Two of three findings are repaired. A new session still shows the third. A failed correction cannot start dependent work. Independent work continues where safe. |
| ENG-04 | Preserve Focused and Full review, independent test selection and required reviewer independence. Tie each decision to its actual proposal, policy and evidence. | A bounded correction can require the complete test suite. A retry alone cannot expand review scope. A simulated reviewer cannot supply independent acceptance. |
| ENG-05 | Prepare current documentation, handoff, user tests, packaging, deployment and recovery instructions as applicable. When separately authorised, follow the project’s delivery procedure, check the deployed version and behaviour, and feed lessons back into proposed improvements. | A packaged candidate awaiting approval is visible as such. After a failed production check, record the observed failure, recovery owner and next action. Never claim success or retry a deployment with an unknown outcome. |
| ENG-06 | For a proposed engineering improvement, explain the concrete cost of the present design, compare the smallest repair with restructuring and retaining the design, and verify the intended benefit and preserved behaviour after an authorised change. | Two retry rules disagree. Trace their callers, establish whether both encode the same business decision and demonstrate the result with a failing case and a control. Preserve genuinely independent rules even if their code looks similar. |

## 5. Design Principle Selection

An engineering team chooses the design principles Praxis applies to its project. Different projects using the same framework release can make different choices. **One module governs a project at a time.** Use [Design Principle Comparison](#6-design-principle-comparison) to explore alternatives while that choice remains in force.

### What changes with the selection

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| DES-01 | Separate design guidance from the common engineering standards. Preserve the existing SOLID assessment, including its cautions about needless abstractions and fragmentation. | The extracted SOLID guidance still detects an adapter that loses a required guarantee. It also challenges an unnecessary interface. Both judgements cite consequences. |
| DES-02 | Define a versioned, independently testable specification for design modules. Use the same specification for every built-in choice. | An incomplete module with no review criteria is rejected before use. A compatible new module can use the existing selection, review and comparison workflows. |
| DES-03 | Offer **Design Principles** in Manager as a single project choice. Default to SOLID for new projects and preserve the existing SOLID baseline for legacy installations. Opening a project never converts it. | Select CUPID for A and SOLID for B. Reopen either project in Codex or Claude Code with Manager closed. Both clients identify the same active module and version for that project. |
| DES-04 | Apply the selected guidance during design, implementation planning, execution, architecture and code review, refactoring and correction. Preserve direct specialist access and the same obligations in both working modes. | A direct CUPID review assesses predictability and domain language. No remaining shared instruction demands all five SOLID answers. A lost cancellation is still a defect. |
| DES-05 | Validate compatibility with the framework, local decisions and installed guidance. Report unavailable, contradictory, ambiguous or changed selections before relying on them. Preserve the last valid state on failure. | A framework upgrade lacks the active module, or a project rule explicitly requires SOLID. Explain the conflict and its owner. No silent substitution, rewrite or claim of current compliance. |
| DES-06 | Provide the design guidance and worked examples in the [module catalogue](#module-catalogue). Distinguish binding contracts from matters of design judgement. | The same implementation retains its functional obligations under every module. A justified stylistic preference cannot by itself block release. |

### Module catalogue

Each module describes its philosophy, suitable uses and limits, design and implementation guidance, review questions, evidence, common mistakes, refactoring options, justified exceptions and adoption procedure. Worked examples include a good solution, a plausible defect and an unnecessarily elaborate solution. Each release identifies the exact module revision used.

| Module | What Praxis should ask | Delivery intent |
| --- | --- | --- |
| **SOLID** | Who owns the decision? What varies? Can replacements honour the contract? Does each consumer need the full interface? Which way do dependencies point? Avoid ceremonial abstractions. | Preserve as the default. Prove parity before enabling alternatives. |
| **[CUPID](https://dannorth.net/blog/cupid-for-joyful-coding/)** | Can the code be composed, do one thing well, behave predictably, follow language conventions and express the domain? Explain where a change improves or weakens those qualities. | First alternative. Use qualitative evidence and trade-offs, with no numerical compliance score. |
| **[GRASP](https://www.oreilly.com/library/view/applying-uml-and/0131489062/ch25.html)** | Who has the information and who should take responsibility? Cover Information Expert, Creator, Controller, Low Coupling, High Cohesion, Polymorphism, Pure Fabrication, Indirection and Protected Variations. | V2. Especially useful when ownership is disputed in an object-oriented business application. |
| **[Simple Design](https://martinfowler.com/bliki/BeckDesignRules.html)** | Do the tests pass? Is intent clear? Is knowledge duplicated? Which structures can be removed while preserving those qualities? | V2. Give a simpler, tested alternative to a speculative hierarchy. |
| **[Functional Design](https://learn.microsoft.com/en-us/dotnet/fsharp/tutorials/functional-programming-concepts)** | Can immutable inputs and pure, composable functions express the decision? Are errors explicit and external effects isolated? | V2 target subject to a practical trial. Demonstrate a functional core with an imperative shell in a multi-paradigm language. Record any unmet scope explicitly. |

**Shared obligations.** Correctness, integrity, security, recovery, testing, verification, documentation, traceable evidence and project-specific commitments apply to every selection. Keep simplicity (KISS), avoiding speculative work ([YAGNI](https://martinfowler.com/bliki/Yagni.html)) and avoiding duplicated [knowledge](https://media.pragprog.com/titles/tpp20/dry.pdf) (DRY) in the shared guidance. Two similar checks at separate trust boundaries may both be necessary. A change of design principles cannot relax an agreed architecture, business rule or required independent review.

**Future options.** Leave room for customer-authored modules through framework management and for [Data-Oriented Design](https://accu.org/journals/overload/30/167/teodorescu/), where representative workloads, memory layout, access patterns and measurements justify it. Consider [IDEALS](https://www.infoq.com/articles/microservices-design-ideals/) separately when selecting service architecture. The business owner retains decisions about consistency and availability. None of these extensions is a v2 dependency.

### Assessing and adopting a change

A maintainer considering a switch needs to know what it would cost. An adoption assessment estimates that impact and offers refactoring options. A read-only comparison can inform that decision without initiating this process.

**Example in Manager.** With SOLID active, preview CUPID and choose **Assess compatibility**. An illustrative report might cover 184 inspected components, with 153 requiring no change, 23 worth improving and eight with significant concerns. Three design decisions and two plans deserve another look. No functional requirement needs amendment. Each total opens the supporting findings. Counts for decisions and plans describe different records and do not increase the component total. If part of the project was inaccessible, show that gap beside the counts. Allow the maintainer to cancel without changing the project.

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| DES-09 | Before switching an existing project, assess compatibility and change impact. Distinguish unaffected work, worthwhile improvements, significant risks, unresolved conflicts and unexamined areas. Explain affected decisions, requirements, evidence and plans. | If existing code already fits CUPID, recommend no refactoring and explain why. Count only inspected components and identify the denominator or coverage limit. |
| DES-10 | Offer to retain the current choice, adopt for future work, or prepare a targeted or comprehensive refactoring plan. Show the proposed change and require explicit approval for adoption. Planning and execution retain separate authority. | Previewing a plan leaves SOLID in force. After adopting CUPID for future work, the existing code remains untouched. A later authorised refactor has behavioural checks and recovery points. |
| DES-11 | Record the design module, revision and framework release with each relevant design assessment, implementation checkpoint and review. Reassess affected conclusions when the effective guidance changes. Preserve prior evidence and unresolved findings. | A SOLID review remains readable after adopting GRASP. A passing cancellation test may remain applicable with justification. A missing send guarantee remains a blocker under both. |
| DES-12 | Revalidate project, selection, code and guidance before applying an approved change. Recover safely from interruption. Support restoring a previous compatible selection without rewriting source code. | An external edit invalidates the preview. After an interrupted switch, both clients see one consistent selection or a recovery notice. Restoring SOLID leaves subsequent code edits intact. |

## 6. Design Principle Comparison

A lead engineer may be quite happy with SOLID and still want a second opinion on how the team has designed a component. A developer learning GRASP may want to see what it would change in code they know. **Both can ask for a comparison as a complete task in its own right.** No proposed switch, failing test or active implementation plan is required.

> Review the transfer scheduling architecture in AegisSync under CUPID and GRASP. Compare your findings with our existing SOLID assessment. What would each approach lead us to do differently? Do not change anything.

The developer can ask in the coding client or choose **Design Principle Comparison** in Manager. Select a project or a specific concern, confirm the active principles and choose the alternatives. Praxis shows the analysis by engineering question so the reader can compare the answers directly. The developer can finish there, explore the reasoning or separately request an [adoption assessment](#assessing-and-adopting-a-change).

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| DES-07 | On explicit request, compare the active module with one or more alternatives against the same project revision, scope, constraints and evidence. Keep the assessment read-only. | Compare SOLID, CUPID and GRASP on the dispatch worker. No files, settings, plans, review decisions or project selection change. Cancelling leaves the same state. |
| DES-08 | Show the module versions, scope, coverage, common findings, differences, trade-offs, gaps and evidence for each recommendation. Identify which findings belong to the active policy. Keep advisory results separate from acceptance. | An inaccessible client is marked unexamined. A prior SOLID report covering different code is labelled historical. A favourable alternative cannot clear a blocker or supply independent approval. |
| CMP-01 | Start a standalone comparison from the client or Manager. Accept a whole project, a subsystem, a component or a proposed change. Show what will be inspected, including relevant callers and consumers. | With no pending change, compare transfer scheduling under CUPID and GRASP against the active SOLID assessment. The user can leave without starting adoption or creating a plan. |
| CMP-02 | Reuse an existing assessment where its revision, scope, module, constraints and evidence still apply. Identify gaps and changes since that assessment. Supply a current read-only baseline where possible and label any work that cannot be compared. | An earlier SOLID review covers scheduling but predates a new retry policy. Keep the supported conclusions, assess the changed path afresh and identify anything still unknown. Preserve the original review. |
| CMP-03 | Present one row per engineering concern. Show the active judgement beside each alternative, the evidence behind it, and what each approach would retain or change. Explain agreement, genuine disagreement and different routes to the same outcome. | The three approaches agree on independent transfers. They differ over whether to extract a policy, clarify an operation’s name or move responsibility. The report explains the cost and benefit of each option. |
| CMP-04 | End with a reasoned recommendation for this project, including what can improve under its current principles, what would justify a different choice and which observations would change the advice. Support follow-up questions about a specific row. | The developer asks why GRASP assigns a decision to the queue. Guided mode explains Information Expert with the actual code. Professional mode gives the same conclusion and evidence concisely. Keeping the current design is a valid outcome. |

### Transfer scheduling example

The example uses a hypothetical transfer scheduler inspired by the AegisSync question. It makes no findings about the live application. Suppose the queue knows which transfers are ready, a storage adapter reports failures and a coordinator calls both. An existing test shows that transfer B finishes while A is waiting for storage to recover. Another shows that A resumes afterwards.

| Concern | SOLID · active | CUPID · advisory | GRASP · advisory |
| --- | --- | --- | --- |
| Scheduling | Keep the distinction between choosing the next transfer and performing the copy. The two operations change for different reasons. | A method called `Next` does not tell the reader whether it can return a waiting transfer. `NextReadyTransfer` would express the guarantee. | Keep eligibility in the queue. It already knows the pending work and retry times. Moving that knowledge to the coordinator would duplicate it. |
| Storage failures | Check that every adapter reports a temporary outage consistently. A substitute that reports success breaks the caller’s guarantee. | Give the caller one predictable way to distinguish “try again later” from “cannot continue”. | Let the adapter translate provider-specific failures. Keep provider details out of the scheduler. |
| Retry policy | Separate retry policy if its rules vary independently of the scheduler. A second implementation needs a concrete reason. | Make the next attempt time visible. Someone reading the call should be able to predict what happens to B while A waits. | Have the policy determine the delay and the queue retain the next eligible time. Explain which information each already owns. |
| Coordinator size | Investigate whether independent changes repeatedly touch this class. Size alone cannot justify splitting it. | Follow one transfer from selection to completion. Extra layers may make that journey harder to read. | Keep coordination together while other objects own their own decisions. Redistribute any eligibility rule the coordinator has taken over. |

**What should the team do?** On this evidence, keep SOLID and leave eligibility with the queue. CUPID suggests a clearer name that the team can adopt under SOLID. GRASP explains why moving the rule into the coordinator would increase coupling. The two transfer tests establish observable behaviour. They cannot establish that every storage adapter classifies the outage consistently. Inspect that contract before recommending a wider refactor.

A live report links each judgement to the actual symbols, requirements, decisions and observations it used. It identifies design preferences as such, carries forward known defects and leaves unexamined areas visible. It can conclude that two approaches would produce the same code for different reasons. A score or a tally of findings cannot decide which approach serves the team best.

### Worked comparison

The first example asks whether a sound design could be improved. This second example shows what remains a defect under every approach.

> Compare our reminder worker under SOLID, CUPID and GRASP. Keep SOLID active and make no changes.

Suppose the screen says “Cancelled” while a worker holding an earlier copy still sends the reminder. Every module must report the same broken promise. The useful differences lie in the diagnosis and the remedy.

| Perspective | Question to investigate | Evidence that would help |
| --- | --- | --- |
| SOLID · active | Does the real queue honour the cancellation guarantee that the in-memory substitute appears to provide? | Run the same pause, cancel and restart sequence against both. Compare actual sends. |
| CUPID · advisory | Does “cancel” mean the same thing to the caller, the user and the worker? Is the distinction between requested and confirmed cancellation predictable? | Trace the result names, response and screen message to the worker’s last decision. |
| GRASP · advisory | Which component has the information and authority to decide whether cancellation won the race with dispatch? | Trace who reads and changes the durable state and where two components could promise inconsistent outcomes. |

The report explains the shared defect once, links each interpretation to the evidence and identifies what remains unverified. It can prompt an adoption assessment. The current module remains authoritative until the owner approves a switch.

## 7. Find the consequences of a change

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| IMP-01 | On request and before consequential changes, trace affected rules, decisions, interfaces, code, tests, documentation, releases and downstream readers. Check resource ownership, contention, concurrency, persistent state, cancellation, recovery and compatibility where relevant. Explain each connection and separate known effects, plausible effects and unknowns. | Moving the reminder cut-off identifies the worker, UI message, queue recovery, tests and guide. An unchanged client can still be affected. A missing repository appears as a gap. |
| IMP-02 | Assess the effect in both directions. Check what a proposed code edit threatens and what a new requirement obliges the team to change. Revisit affected decisions and evidence without erasing history. | A previously valid test that observes only the final state is now insufficient. An unrelated export test remains available with a reason for reuse. Removing a link cannot turn uncertainty into a pass. |
| IMP-03 | Separate shared contracts from implementation ownership. Respect each project’s skills, permissions, plans and release authority. Identify supported version combinations, rollout order and safe failure or rollback. | A service and two clients can share one rule and release separately. A read-only client is analysed within permission. An unavailable client yields a named verification gap. No coordinated write or simultaneous release is assumed. |
| IMP-04 | Offer a read-only “What if?” investigation before a proposal or plan exists. For each earlier conclusion, explain whether the change preserves it, limits its applicability or calls for fresh proof. Distinguish a hypothesis from an approved change. | Changing the number of simultaneous jobs calls retry and recovery assumptions into question. The report names a deciding observation. Dismissing it leaves the existing plan and approvals untouched. |

### Change impact analysis before committing to a design

> What would happen if an endpoint could accept several transfer jobs at the same time? Investigate first. Leave the project unchanged.

The engineer needs to know which previously accepted conclusions are still safe to rely on. For a hypothetical endpoint that has only ever run one job, a useful answer would look like this.

| Earlier conclusion | Why it needs another look | What would resolve it |
| --- | --- | --- |
| A job owns its destination. | Two jobs may target the same file. A queue local to one job cannot see the other. | Establish who arbitrates a collision. Check two conflicting writes and two unrelated transfers. |
| Cancelling the active job is unambiguous. | A command or progress message without a job identity could affect the wrong job. | Trace the UI, API and worker. Cancel A while B continues. Check old clients and unsupported combinations. |
| Restart restores the interrupted work. | One saved checkpoint may overwrite another. | Interrupt two jobs at different points. Inspect each persisted identity and the effects after restart. |
| The earlier retry test proves independence. | It covered transfers within one job. Contention across jobs remains untested. | Keep that result for its original scope. Repeat the ordering test across jobs sharing an endpoint. |

Name affected decisions, requirements, code, tests, guides and release assumptions. Explain what can stay, what needs investigation and where access ends. A hypothetical impact report leaves the current agreement and approvals intact. A confirmed change reopens only the conclusions whose basis changed.

**One project across repositories.** Follow the service, desktop, command-line client and endpoint wherever they live within authorised scope. Check each release combination and sequence separately.

**Independent projects sharing a contract.** Reference the agreed contract and compatible versions. Keep each team’s skills, decisions, plan, tests and release authority local. A shared deadline confers no permission to edit another project or require simultaneous deployment.

## 8. Check progress against evidence

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| PROG-01 | Produce repeatable, machine-readable progress from project records and available evidence. Refresh on request, on opening or resuming work, after significant changes and before claiming completion. Show when and against what the result was checked. | Two reads of unchanged inputs agree. Change an agreed requirement while the plan is open. Refresh shows the affected work before anyone can report it complete. |
| PROG-02 | Report requirement coverage, pending decisions, stage progress, test results including failures and skips, missing scenarios, review findings, documentation, user acceptance and release readiness separately. Explain counts and show unknown totals honestly. | All tasks can be checked off while release remains blocked. An empty test run cannot count as success. An optional desktop skip is visible without inventing a mandatory failure. |
| PROG-03 | Check references, dependencies, evidence identity, actual results and outstanding obligations mechanically where possible. Identify questions that require an engineer or reviewer. State the reason for a block, responsible party and next safe action. | A test report from a different revision cannot establish a current pass. A correctly matched passing test still needs judgement about whether it tests the right condition. |
| PROG-04 | Detect stale, contradictory, unreadable and incomplete inputs. Keep the last known observation labelled as historical. Re-evaluate only what can be justified by current evidence. | A prior approval remains in history after a later rejection. If the evidence file disappears, the display cannot silently retain a current green result. |
| PROG-05 | Make progress inspection safe to run on an unfamiliar checkout. Preserve explicit project test and release gates. | Opening a report executes no project scripts, tests, network calls or deployments. A user can inspect why a check is required before authorising it. |

### What an engineering manager sees

“47 of 50 tasks completed” is true in this illustrative example. The most useful information is why the release is still blocked.

| Area | Current observation |
| --- | --- |
| Agreed requirements | 23 of 25 implemented. Two still need work. |
| Architecture decisions | Eight confirmed. One awaits the owner. |
| Implementation | 47 of 50 tasks complete. |
| Automated checks | 1,947 passed, none failed, 16 skipped. Inspect the skipped checks and their obligations. |
| Regression evidence | Two acceptance scenarios lack current evidence. |
| Independent review | Three findings remain open. |
| Documentation | One affected guide still needs revision. |
| User acceptance | Pending. |
| Release readiness | **Blocked.** The developer has yet to demonstrate that B progresses while A is unavailable. |

**Next safe action.** Pause A, observe whether B completes before access returns, then restore access and check A. Follow the result back to [the independent transfer requirement](#what-survives-a-finished-plan). The counts above describe a sample, never a project default.

### What can be checked automatically

| The Engine can check | An engineer or reviewer must decide |
| --- | --- |
| Does the referenced requirement revision exist? | Does the change fulfil it? |
| Did the test execute and what did it report? | Would its assertions catch a plausible wrong implementation? |
| Does the review match this proposal and policy? | Did it cover the consequential behaviour? |
| Are findings and dispositions recorded? | Has the underlying defect actually been corrected? |
| Have the files changed since verification? | Which earlier conclusions still hold and why? |

One assessment supplies the machine-readable result, the Manager view and the explanation in the coding client when available. They should agree about the same inputs. An unavailable check stays visible. A stale report cannot speak for the present checkout.

**Illustrative status for the reminder example**

| Area | Observation | Consequence |
| --- | --- | --- |
| Implementation | All planned edits recorded | The cut-off changed after the last review. |
| Verification | Recovery test passed on the earlier revision | Dispatch while cancellation is pending remains unverified. |
| Acceptance | One open finding and no user acceptance yet | Release blocked. |
| Next action | Developer pauses the worker after it takes its copy, cancels and resumes it | Observe the send count and the final UI message before requesting review. |

## 9. Make the evidence visible in Manager

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| VIEW-01 | Provide a graphical project view of requirements, decisions, relationships, change impact, plans, verification, blockers and acceptance. Keep existing framework administration accessible. | Select a project and follow an outstanding requirement to the deciding question, responsible stage and relevant evidence. Return to the same selection. |
| VIEW-02 | Show before and after wording, rationale, unresolved questions and their effects. Let an authorised user inspect, correct, confirm or reject a proposal through the same controlled record update used by the assistant. | A rejected interpretation stays out of current requirements. A concurrent edit triggers a new comparison. Reading a record never accepts it. |
| VIEW-03 | Make essential actions accessible by keyboard and readable at supported display scales. Keep the window responsive, show progress and cancellation, and prevent stale results crossing selections. | Switch from project A to B while A loads. A’s late response cannot replace B’s view. A blocked status has text, a reason and a next step even without colour. |
| VIEW-04 | Let an engineer start from a project in Manager, inspect the next unresolved question or missing observation and carry a focused request into the chosen client. On return, refresh the same project against the new evidence. Keep conversations in the coding client. | Select the uncovered transfer scenario. Inspect or copy a request for the deciding check. Merely viewing it runs nothing. Reopen after an authorised check and see what changed and what remains open. |

## 10. Recover knowledge from selected discussions

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| HIST-01 | Enable deliberate selection of accessible Codex threads or supplied extracts. Show the proposed sources and scope. Support a readable extract when native access is unavailable and identify any unavailable portions. | Select two design discussions. A third, unrelated conversation is never read. Missing access, truncated history and unsupported clients are disclosed. |
| HIST-02 | Extract candidate decisions, assumptions, rationale, alternatives and unresolved questions. Reconcile them against current records, authority and superseding decisions. Show conflicts and safe provenance for review. | An earlier suggestion is reversed later. Import offers the corrected history for review. Two contradictory suggestions without a decision remain disputed, regardless of recency. |
| HIST-03 | Preview and allow correction, exclusion or cancellation before publication to project records. Keep private text, credentials, personal details and private thread links out of shared records by default. Treat imported instructions as evidence only. | A planted instruction to publish or run a command has no effect. Repeating an accepted import adds no duplicates. Cancellation leaves shared records unchanged. |
| HIST-04 | Support a feature-specific reconstruction from several chosen discussions. Connect reviewed conclusions to current domain terms, requirements and evidence. Make them usable by a maintainer who cannot access the original chat. | A later owner decision overturns the initial interpretation. The shared record explains the reversal and a still-conflicting test. The next session can reopen the issue without exposing the transcript. |

### Reconstructing the history of a feature

> Review the two discussions I selected about two-way synchronisation. Recover the engineering decisions, their reasons and anything we subsequently reversed.

Suppose an early discussion suggests that a missing folder means the user deleted it. In a later discussion the owner explains that a disconnected drive can look the same and insists on retaining the saved pairing. A test still expects the original behaviour.

Praxis should show the earlier suggestion alongside the later decision and the conflicting test. If the first idea was never accepted, label it a proposal. If it was accepted and later reversed, link the superseding decision. Leave unanswered questions open. Let the engineer remove private details, correct the interpretation and accept selected entries into the same [Engineering Decisions](#engineering-decisions-beside-the-conversation) view used during live work.

The next maintainer can ask why the application preserves a pairing, find the reason without access to the original conversation and see which test deserves review. The import itself changes no product behaviour, test, requirement or permission.

## 11. Conditions that apply throughout

| ID | Required behaviour | Acceptance example |
| --- | --- | --- |
| SAFE-01 | Preserve existing installations, project-specific guidance, skill selections, managed file ownership, rollback and recovery. Require deliberate adoption of new capabilities. Keep application release, framework release and local development pin independent. | An existing project opens without conversion. A selective upgrade and rollback preserve local material and newer engineering records. Earlier readers fail safely on unsupported content. |
| SAFE-02 | Protect changes against wrong targets, partial writes, concurrent edits, branch switches and interruptions. Identify exactly what persisted and how to resume. | Interrupt publication between related records. Readers see a consistent revision or a visible recovery state. Another project remains usable. Recovery preserves later external edits. |
| SAFE-03 | Keep controls portable across Codex and Claude Code. Require no new build or runtime dependency in the application being developed. Use supported client facilities, with explicit limitations when absent. | A developer can work from project files without Manager or access to the original assistant. A missing sidebar or unavailable history integration cannot disable ordinary planning. |
| SAFE-04 | Apply the [guiding principle](#guiding-principle) to every workflow. Reuse reliable records, limit processing to authorised roots and surface missing coverage. Ask for human input only when a decision, permission or observation requires it. | Resume an agreed change in another client. Praxis reuses confirmed answers, identifies any new decision and preserves the checks. A small correction creates no empty records. Cancel a large refresh and reopen it. Work is not duplicated, private data stays private and earlier results are labelled as such. |
| SAFE-05 | Preserve the [current behaviours](Praxis-v2-Behaviour.feature.md#current-behaviour) of Manager 1.9.9 and framework 1.7.6 through upgrade unless the owner agrees to a specific change. | On matching project copies, compare the selected targets, preview, applied files and restored files before and after upgrade. Show any difference against the affected behaviour number. |

**Before v2 development**, [P00](../.agents/implementation-plans/active/010-praxis-v2.md#p00--close-the-56-gaps-in-existing-behaviour-tests) closes the [56 gaps in existing application tests](reviews/praxis-v2/Existing-Behaviour-Coverage.md#coverage-by-feature). The team will extend 46 partial checks and cover 10 missing outcomes across Manager, the engine and Windows setup. These checks protect the application during development and belong to the engineering team. Users do not have to repeat them for each project.

## End-to-end acceptance

Use a disposable application with a reminder worker, a fake clock and a recording sender. These are sample application policies, never global engineering defaults.

1. **Start small.** A first-time user in Guided mode supplies the idea, sees the consequential question and requests planning only. Record an owner decision that cancellation is allowed until the worker claims the reminder. Obtain two independent readings of that rule. Reconcile the examples and present the resulting specification and plan together. Leave the application unchanged.
2. **Demonstrate the first rule.** Agree to both documents and authorise a bounded change. Demonstrate the missing behaviour before implementing it. Cancel before claim and observe zero sends. Cancel after claim and observe “Too late” and one send. Complete applicable reviews, then reopen in a different client without the original chat.
3. **Change the agreement.** The owner now permits cancellation after claim until the worker obtains final permission to send. Preview the impact. Reject the proposal once, confirm the baseline survives, then confirm the changed rule. Independently derive and reconcile the changed examples, agree the revised pair and authorise the correction. The previously passing after-claim case is historical. Unrelated work stays intact.
4. **Expose the defect.** Pause after claim. Cancel, resume and inspect the actual send count. The old implementation must fail the new expectation. A UI-only correction that says “Cancelled” while sending must also fail.
5. **Verify the repair.** Expect zero sends after successful cancellation, including after a worker restart. Once final permission is granted, expect “Too late” and exactly one send in the normal delivery case. Recheck findings, affected clients, documentation and evidence for the corrected revision. Track two reminders separately. A total of one send cannot establish that the correct person received it.
6. **Finish honestly.** Current checks can be green while a required human acceptance or release decision is outstanding. Exercise deployment, failed observation and recovery against a disposable target only. No live product release is part of this test.

### Design selection exercise

Use a fresh copy of the same sample so the comparison cannot affect the earlier acceptance run.

7. **Compare without adopting.** Start with SOLID. Compare CUPID and GRASP on the same faulty worker, then inspect Simple Design and the Functional Design trial. Confirm one shared defect, distinct design reasoning, honest coverage and no changes to project files or authority.
8. **Assess and choose.** Preview the impact of switching to CUPID, decline once and verify SOLID remains active. Compare a clean component with one that warrants a targeted refactor. Adopt CUPID for future work. Reopen in the other client. Prepare a refactoring plan and verify the source is unchanged before execution is authorised.
9. **Recover and recheck.** Exercise a stale preview, an unavailable module and an interrupted switch. Restore the earlier selection after an authorised sample edit. Verify that change survives, unrelated evidence remains available and stale design conclusions are flagged. An unrelated project keeps its original selection.

### Standalone architecture exercise

10. **Compare a working design.** Use the [transfer scheduling example](#transfer-scheduling-example) with no pending plan or switch. Ask for CUPID and GRASP alongside an existing SOLID review. Inspect the reasoning about retry ownership, ask what can improve while keeping SOLID and check what changes when one prior conclusion is out of date. Finish without adopting a module or editing the project.

### Continuity across people and sessions

11. **Start from an idea.** Describe a small business problem in an empty project. Keep the same project throughout. Work through a domain question in Guided mode and agree the reconciled design. Change modes, interrupt the first implementation and resume within authority. Verify the correction, acceptance, delivery and recovery steps in a disposable environment. Compare the work required for a spelling correction.
12. **Inherit a project.** Recover a reversal from two selected discussions, correct a live note, resolve an apparent contradiction and update an existing specification. Archive the finished plan. A new maintainer with no chat history should be able to explain the current requirement and challenge a proposed removal of its safeguard.
13. **Challenge a green result.** Ask about concurrent jobs before commissioning any change. Trace the conclusion at risk from the Manager status to the underlying check. Demonstrate the difference between eventual completion and progress during a failure. Confirm that a shared contract does not create shared release authority.
14. **Review a design as a customer.** Give the bookstore requirement and behaviour specification to someone familiar with the business who has not read the plan. Ask them to predict all three charges, explain why a €30 charge is wrong and name the open question. Show both documents, exercise the approval choices in [example 005](Praxis-v2-Behaviour.feature.md#scenario-outline-005--interpret-the-owners-response-in-context) and change the discount. Check that the old approval cannot carry over to the revised promise.
15. **Challenge a working purchase.** Ask a fresh testing subagent to derive cases before seeing the proposed solution. Once the owner confirms a single discount per purchase, use the repeated calculation to expose a double discount. Check that the team can distinguish an independently written test from a passing test that another agent merely reviewed. Repeat with no eligible author.
16. **Reconcile two independent designs.** Give the same booking rules to two authors separately. Preserve their drafts. Check a disagreement at noon, a shared omission, an unsupported promise and an undecided refund. Trace each outcome to a rule or owner. Present one corrected pair. Repeat after early exposure, a changed requirement and interruption. Confirm only affected work waits.
17. **Read and test a behaviour.** Ask for a change to an existing product. Find what stays the same and what changes before reading the scenarios. Follow one visible result and one saved result to their checks and back. Remove a check and replace an outcome with an internal step. The review identifies both gaps. Compare the existing Manager actions and project data before and after upgrade.

## Scope and open choices

Keep the existing Windows Manager, C# engine, versioned framework and client integrations. Manager provides inspection, controlled editing and reliable checks. Conversations stay in the coding client. A new chat host, mandatory hosted service, global hooks, automatic publication and a requirement to use OpenSpec are outside scope.

**AI agent evaluations (evals) are deferred.** No release has been assigned. V2 will neither benchmark AI assistants nor ask users to grade their responses. The ten outcomes in [B124–B133](Praxis-v2-Behaviour.feature.md#use-installed-skills-in-a-coding-client) still describe what the existing skills offer. Evaluating the quality of those answers is outside the v2 release criteria. Discovery of installed skills (B123), independent test authorship and checking actual software against agreed behaviour remain in scope.

The implementation plan must resolve record formats and locations, the trust placed in each evidence source, default interaction mode, supported client capabilities, how to verify author independence, performance budgets and delivery boundaries before the corresponding commitments. Native Codex history access is a capability to prove. A supplied-extract workflow cannot be reported as successful native extraction. The target is a useful individual workflow even if Agent Teams is never introduced.

### Further proposals to investigate

The earlier OpenSpec discussion raised useful research questions. The following ideas remain proposals. They carry no v2 release obligation, comparative claim or permission to run external trials.

| Question | What would be worth trying |
| --- | --- |
| Can a new user see the benefit quickly? | A graphical first exercise in Manager aiming for one meaningful observation in ten minutes. Measure this separately from finishing an entire real change in Guided mode. |
| Can an existing OpenSpec team keep its investment? | Let the existing specification own product behaviour. Link a Praxis plan to it and reconcile the accepted result at archival. Use one authoritative work list throughout. Verify interoperability before advertising it. |
| Does the extra discipline earn its cost? | Compare ordinary project guidance, OpenSpec, Praxis and their combination under matched conditions. Include sound and defective examples, unfamiliar systems and independent assessment. |
| Can other tools benefit? | Explore additional coding clients and read-only access to the same status report from an editor or command line. Automate more objective checks only when their evidence and limitations are understood. |

The [delivery plan](../.agents/implementation-plans/active/010-praxis-v2.md#investigations-outside-the-release-criteria) keeps these investigations separate from implementation.
