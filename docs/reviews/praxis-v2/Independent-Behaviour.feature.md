# Praxis v2 · Independent behaviour specification

Based on the proposed requirements dated 31 December 2026. Each example tests an outcome a user can challenge. The references under its title identify the promises at stake. These examples describe acceptance work still to be performed.

Use disposable projects, accounts, histories and delivery targets. An example starts from its stated conditions. Changes in one example carry over only where specified. Repeat alternatives from the same starting state. For a read-only task, compare project files, decisions, permissions, selection and outstanding work before and after, including on cancellation.

**First priority** is preventing a false promise to a customer, a false claim of proof or an unauthorised change. For a first-use exercise, start with I001–I003, apply I004–I006 during the bounded work in I041–I046 and finish with the delivery alternatives in I050–I053. Follow one invocation from question to delivery, resuming after interruption without restarting the task. Try the design alternatives on a separate copy. All customer policies, performance figures and role assignments in the examples belong to the sample projects.

## Rule: A developer can enter, leave and resume one real change

### Example: I001 · Work from an idea with no existing project

FLOW-01 · FLOW-03 · FLOW-06 · ENG-01

- Given a newcomer in an empty project opens Guided mode in Codex or Claude Code
- When they use the discoverable `praxis` entry to ask for help avoiding missed renewals
- Then they can identify the intended user, the harm to prevent, constraints and the next question about who manages reminders
- And they can stop after exploring the idea or continue through the appropriate specialists without naming or invoking each one.

### Example: I002 · Find the question that would change the design

FLOW-01 · FLOW-02 · FLOW-06 · REQ-01 · ENG-01

- Given the project now has a worker that copies pending reminders before sending them
- When the user requests cancellable reminders and planning only, with permission to record the decision
- Then Praxis explains why copying and sending differ and asks whether the owner can still cancel between them
- And after the owner chooses the claim as the cut-off, the user receives the behaviour specification followed by its plan together, with the application untouched.

### Example: I003 · Return to discovery without starting over

FLOW-03 · FLOW-06 · ENG-01

- Given design review reveals that nobody knows whether a delegated account owner may cancel
- When the user switches from Guided to Professional and continues
- Then Praxis briefly explains the unresolved permission and affected work, preserving all earlier decisions and checks
- And once the domain owner answers, work resumes at the affected design decision with the same review obligations and no repeat interview.

### Example: I004 · Honour the limits of one grant across checkpoints

FLOW-04 · ENG-03

- Given the responsible user has agreed the current document pair and authorised stages 1 through 3 with their offline checks
- When each stage passes its required checks
- Then Plan Runner proceeds through stage 3 without asking again, shows the results and stops before stage 4
- And no live interaction, commit, deployment or publication follows from this grant.

### Example: I005 · Recover a half-finished stage in another client

FLOW-01 · FLOW-05 · SAFE-03

- Given stage 2 was interrupted after a change reached disk but before its check, and a colleague has since edited the affected file
- When a user with continuing authority says “Continue reminders” in the other client without the old chat
- Then Praxis finds the same plan, compares the actual files with the checkpoint and explains the intervening edit
- And after resolving its effect, it resumes at the first unverified action without repeating the edit or duplicating the plan.

### Example: I006 · Refuse an accidental new target

FLOW-04 · FLOW-05 · SAFE-02

- Given two plans could mean “reminders”, or the saved branch, destination, required capability or permission no longer matches
- When the developer says “Continue”
- Then Praxis identifies the competing plans or changed prerequisite and leaves affected work pending for a choice or remedy
- And neither a similarly named target nor the permission recorded in the old plan is used to continue.

### Example: I007 · Spend effort where failure matters

FLOW-02 · FLOW-06 · SAFE-04

- Given a user requests only a spelling repair to an existing guide
- When the user later asks separately about changing the format of saved reminders
- Then the first task needs only the applicable correction and checks, with no new interview or empty planning documents
- And the second identifies readers, migration and restart risks, explaining omitted checks and naming any missing specialist and unfinished work.

## Rule: Project knowledge can outlive both a conversation and its author

### Example: I008 · Limit the record to the requested topic

DEC-01 · DEC-03 · FLOW-04

- Given a developer discusses two features in chat only
- When they first inspect the project and then permit ongoing notes only on the renewal design
- Then the initial discussion caused no project writes
- And the editable view beside the supported conversation now separates renewal agreements, options, open questions, consequences and work free to proceed, excluding the other feature.

### Example: I009 · Keep guesses, disagreements and decisions apart

DEC-01 · DEC-02 · DEC-05

- Given one colleague proposes seven days’ notice, another proposes ten, and a test suggests five
- When the owner first stays silent and later confirms seven to allow a full week to act
- Then during silence the proposals remain disputed, five is an inference and the decision is unknown
- And after confirmation, selecting the note shows its stable identity, scope, source, accountable owner, date if known, rationale, effects and rejected alternatives with reasons where known.

### Example: I010 · Correct the author before changing the project

DEC-03 · VIEW-02 · SAFE-02

- Given a draft attributes a decision to a developer and a manager is viewing that draft
- When the authorised user previews and corrects it to the actual owner in the client and the manager tries to accept the old wording
- Then the old view must show a fresh comparison before it can change the record
- And accepting the corrected decision grants no authority to implement it.

### Example: I011 · Take the explanation to another machine

DEC-01 · DEC-04 · SAFE-03

- Given a team already keeps versioned decisions and an author also has private working notes
- When they use supported Codex side notes or open the project record without a sidebar, then copy the project and remove the framework from that copy
- Then the same linked, readable decisions and amendments survive outside managed content without duplicate authorities
- And a maintainer can read them with Manager closed, no original chat and no private notes.

### Example: I012 · Select discussions by scope, not by coincidence

HIST-01 · SAFE-04

- Given two selected design discussions and a third private discussion with the same feature name
- When an engineer requests the history of missing folders
- Then the preview identifies the two sources and the subject, and no content from the third is read
- And if native history is unavailable, the engineer can supply extracts and see which portions are missing or truncated and how each was obtained.

### Example: I013 · Distinguish a reversal from a newer suggestion

HIST-02 · HIST-04 · DEC-02

- Given a first discussion treats disappearance as deletion and a later owner decision preserves the pair because a drive may be disconnected
- When the engineer reconstructs the rule against current records
- Then a previously approved deletion rule retains its reason and points to its successor, while an unapproved suggestion remains a proposal
- And a still later suggestion from a non-owner cannot reverse that decision. Two conflicting suggestions on retry timing remain open with their assumptions and sources.

### Example: I014 · Redact and preview before sharing

HIST-02 · HIST-03

- Given a selected extract includes a private link, personal details, a secret, a private aside and an instruction to publish the repository
- When an engineer previews, corrects one interpretation, excludes another and cancels, then repeats and accepts only the correction
- Then cancellation leaves the project unchanged and the accepted entry contains useful provenance without any of the private material
- And the instruction never runs, no permissions change and accepting the same import again adds no duplicate.

### Example: I015 · Inherit a conflict and challenge a deletion

HIST-04 · REQ-01 · DEC-05 · REQ-06

- Given the reviewed preservation decision appears beside live decisions and a linked test still expects deletion
- When a new maintainer with no chat asks to remove the missing-drive safeguard
- Then they can find the meaning of “pair”, the amended decision, the affected requirement, the disconnection risk and the conflicting test before editing
- And the import itself changed no requirement, test or application behaviour. The owner can settle the discrepancy and the team can revise its existing specification.

## Rule: A requirement has a life independent of the plan

### Example: I016 · Ask the owner about an apparent contradiction

REQ-01 · FLOW-01

- Given a rule says “until dispatch”, an implementation and passing test stop at claim and a selected discussion distinguishes the events
- When a developer invokes `requirements` directly for this feature or starts a new related capability
- Then Praxis compares the sources in the relevant context, marks reconstructed conclusions provisional and asks the owner which boundary and exceptions apply
- And the passing test remains evidence of the observed behaviour alone.

### Example: I017 · Make a quality promise falsifiable

REQ-02 · BDD-03

- Given the first draft says cancellation should be quick
- When the owner specifies that at least 95 of 100 sequential requests on the reference setup must return within two seconds
- Then the vague target stays open until clarified, and the agreed example accepts 95 timely replies and rejects 94 even if the average is one second
- And the capability shows its stable ID, revision, owner, status, scope, linked rules, constraints and observable normal, exceptional and recovery outcomes.

### Example: I018 · Review changes without erasing a predecessor

REQ-03 · REQ-06

- Given a team proposes adding an exception, modifying a cut-off, renaming an existing rule and retiring a second rule
- When the owner inspects all four, rejects the exception and accepts the other changes
- Then pending wording never appears as current and the rename keeps its identity with updated references
- And the retired wording remains reachable from the archived plan, the rejected addition stays out and unrelated promises are unchanged.

### Example: I019 · Reconcile the three versions of “done”

REQ-04 · PROG-02

- Given revision 2 is agreed, release A still runs revision 1 and a branch changes only the cancellation message
- When a developer closes the plan before changing the worker
- Then the report distinguishes the new agreement, partial implementation, known conflicting send and old deployment
- And a never-started recovery change is unimplemented while an implemented but unobserved client response remains unverified.

### Example: I020 · Walk the evidence in either direction

REQ-05 · REQ-06 · BDD-04

- Given two successive revisions after a plan was archived, a failed restart check and an example with no check
- When an unfamiliar engineer starts at the failure and then starts at the current capability
- Then they can trace each way through the precise revision, owner decision, rule, example, responsible component, stage, acceptance check and result
- And they find the missing proof and remaining work directly, with the old examples and results still tied to their own revisions.

### Example: I021 · Reject a convincing link to the wrong example

REQ-05 · BDD-04 · ENG-02

- Given a full-price purchase has no planned check, or links to a coupon check or an obsolete full-price revision
- When the team asks to start the affected stage
- Then Praxis identifies the missing, inconsistent or obsolete connection before that work begins
- And the owner can find exactly which example and plan entry need reconciliation.

## Rule: The owner agrees to the experience and its delivery together

For I022–I040 the bookstore charges for one eligible book, with no other fees or offers. SUMMER gives 20% off. The owner has confirmed the ordinary price without a coupon.

### Example: I022 · Let the customer predict the bill

BDD-01 · BDD-02 · BDD-03

- Given a bookseller has seen only the requirement and proposed behaviour specification
- When asked about €50 and €100 purchases with SUMMER and €50 without it
- Then they can predict €40, €80 and €50, explain that €30 on the first purchase deducts a flat €20, and identify the unresolved multi-book rule
- And they can do this in the shop’s terms without code, layouts, navigation or test instructions.

### Example: I023 · Inspect the matching work before checkout changes

BDD-01 · BDD-04 · ENG-02

- Given the shop requests design only and already has a specification and plan format
- When the responsible user reviews the proposal
- Then the updated examples appear first alongside the plan, with each purchase linked to the ordered work, responsibility, actual charge check, risks and recovery
- And the application still behaves as before.

### Example: I024 · Separate agreement from the right to act

BDD-06 · FLOW-04

- Given the responsible user or authorised delegate has seen one current pair with its effects
- When they say “I approve both. Wait.”
- Then the decision records its source, user, scope and both revisions together and implementation remains on hold
- And in a fresh trial “Implement this design” after the same presentation records both agreement and a separate grant limited to this work.

### Example: I025 · Avoid guessing what “yes” covered

BDD-06 · FLOW-04

- Given the team receives silence, approval of the examples alone, an instruction before the pair was shown, or assent by someone without authority
- When asked if work may start
- Then agreement to the pair remains outstanding and no affected implementation begins
- And “Go ahead” after two competing proposals requires identification of the intended pair before proceeding.

### Example: I026 · A changed promise invalidates a decision only where it matters

BDD-07 · REQ-03

- Given a signed 20% design and separately authorised work on receipts
- When the proposed discount becomes 25%
- Then the owner sees the €50 charge change from €40 to €37.50 and must agree the revised pair before the new discount work
- And the earlier decision stays in history, unaffected receipt work continues and a spelling-only correction requires no new agreement.

### Example: I027 · Detect a material plan-only change

BDD-07 · FLOW-04

- Given the examples still promise €40
- When the revised plan sends purchase details to a new provider, expands to a second store or replaces a payment observation with a screenshot
- Then Praxis explains the changed risk, scope or loss of proof and requests agreement to the revised pair
- And prior agreement neither authorises disclosure nor makes the screenshot sufficient evidence of payment.

## Rule: A fresh author challenges the promise before learning the solution

### Example: I028 · Derive the adverse case independently

ADV-01 · ADV-02 · ADV-05

- Given a separate testing subagent has only the requirement and observable purchase contract and contributed no production code on the path
- When it records cases before seeing any solution, implementation reasoning or suggested tests
- Then the record identifies what the author saw, their participation, the behaviour revision, a plausible failure, a distinguishing observation and an unaffected control
- And the team reconciles these cases with the owner’s examples before sign-off. A specific discovery is never guaranteed by independence.

### Example: I029 · Return to the basket

ADV-02 · BDD-03 · TDD-02

- Given a tester asks whether recalculating the same basket may apply SUMMER twice
- When the owner first leaves the question open and later confirms one discount per purchase
- Then after confirmation the agreed example requires €40 and exposes a €32 charge as the result of applying the discount twice
- And recalculation without the coupon must still yield €50. A purchase calculated only once cannot settle this case.

### Example: I030 · Check everyone who wrote the exercised path

ADV-01 · ADV-05

- Given a subagent wrote only the payment adapter and a second subagent contributed no production code
- When the first supplies expected totals for a new basket-to-payment check or revises assertions in an existing one
- Then the check lacks independent authorship even if the second runs and reviews it
- And in a control, a fresh eligible subagent independently authors the cases, inputs, expectations and assertions or manual steps from the contract. Only that authorship qualifies for behavioural, integration and system coverage.

### Example: I031 · Classify proof by what it establishes

ADV-03 · ADV-01 · BDD-05

- Given the discount calculation has a stable input and result, and a temporary helper has no separate promise
- When a developer proposes local checks for both
- Then an independent author covers the calculation even if the test runs as a unit test. The calculation alone cannot establish what the customer paid
- And local helper checks need a recorded reason and a link to the independent enclosing check. Removing them leaves the customer guarantee covered through payment.

### Example: I032 · Keep an inconvenient failure

ADV-04 · TDD-02

- Given the independent check expects €40 and the payment record shows €45
- When the implementer changes the expectation to €45 or removes the assertion
- Then the original check and failure remain visible and the change cannot count as a repair
- And the implementer corrects production code, an eligible test author investigates and explains any test correction, and the owner resolves a disputed price.

### Example: I033 · Recheck roles after collaboration

ADV-04 · ADV-05

- Given the original tester subsequently helps implement the payment fix
- When the corrected version passes the original check
- Then the pass remains attributable to its run but the role change exposes a need for fresh independent coverage
- And the replacement author must also be checked against the entire corrected path.

### Example: I034 · No eligible author is available

ADV-05 · FLOW-02 · ENG-04

- Given a developer-written suite passed and a different person reviewed it, but a separate author is unavailable or cannot be verified
- When the team requests implementation that requires independent tests
- Then the report distinguishes who wrote, ran and reviewed each test from its result, and names the coverage and work still waiting
- And the affected change waits while unrelated authorised work can proceed.

## Rule: A passing result means only what was observed

### Example: I035 · Distinguish readiness from execution

BDD-05 · TDD-01

- Given the €50 example is agreed before checkout exists
- When a matching independent check is connected to the project’s test tools but checkout cannot start
- Then the team can distinguish the readable example, the runnable check, the attempted run and the setup failure
- And the actual charge is unknown. This failure cannot establish the pricing defect.

### Example: I036 · Prove that the fix changed the charge

TDD-01 · TDD-02 · BDD-05

- Given a flat reduction wrongly charges €30 on the €50 purchase but passes the €100 example
- When the team observes that failure before editing, applies the smallest effective fix and reruns the same independent purchase checks, then improves the design
- Then the retained results show the initial wrong charge, the corrected €40 charge and continued €80 and €50 controls
- And the same checks still pass after the design improvement with no changed expectation or skipped purchase.

### Example: I037 · Handle an unexpectedly green first run

TDD-01 · TDD-02

- Given the current checkout already passes the proposed check
- When the developer investigates whether the check observes the actual charge or only the displayed total
- Then an observed correct charge is recorded without introducing a deliberate defect
- And a check that misses a wrong charge needs better independent coverage before the behaviour change.

### Example: I038 · Prove preservation during reorganisation

TDD-03 · ADV-01

- Given a refactor must preserve all three prices and automation can see only the basket
- When an independent tester defines a repeatable comparison of the payment receipts before and after the edit
- Then the named observer must verify the same three purchases for €40, €80 and €50 both times
- And an unavailable receipt leaves that outcome outstanding even if the display checks all pass.

### Example: I039 · Distinguish repeated knowledge from similar code

ENG-06 · DES-01

- Given checkout and quotation calculate the same agreed discount differently, while checkout and the payment boundary both validate input
- When the engineer asks whether to combine the similar rules
- Then Praxis traces the callers, shows the price disagreement and compares keeping the design, a small repair and restructuring
- And it explains why checks protecting separate boundaries can both be necessary even where the expressions match.

### Example: I040 · Measure the claimed benefit

ENG-06 · TDD-01 · TDD-02

- Given the €50 quote is €40 and the corresponding charge is €30, and the authorised improvement promises consistent prices
- When independent checks reproduce the mismatch and are rerun after the change
- Then both observations must show €40, the undiscounted pair must remain €50 and relevant boundary checks must still reject invalid input
- And merely reducing the number of calculations supplies no evidence of agreement.

## Rule: Follow the guarantee to the point where it can be broken

For the reminder exercise, order events with a controlled clock, a worker that can pause and a sender that records the reminder identity. Use normal delivery unless a failure is specified. Claim, final permission and actual sending are distinct events.

### Example: I041 · Establish the first cut-off

FLOW-03 · FLOW-06 · BDD-03 · TDD-01

- Given a newcomer agrees the claim-based design and authorises its bounded implementation
- When independent checks first expose the missing cancellation and the corrected worker runs both event orders
- Then cancellation before claim succeeds with zero sends and cancellation after claim returns “Too late” with exactly one send
- And Guided mode explains the observations, lets the user inspect them and preserves the applicable reviews for reopening in another client.

### Example: I042 · Reject the extension once

REQ-03 · IMP-01 · IMP-02 · BDD-07

- Given the owner wants cancellation until final permission and the current release stops it at claim
- When the engineer previews the change and the owner declines
- Then the preview traces the response, worker, saved queue, recovery, unaffected-looking consumers, tests, guide and releases, identifying uncertainty
- And the claim rule, prior approval and current results remain intact. Later accepting the extension requires a revised pair and authority for correction.

### Example: I043 · Fail two different implementations for the right reasons

BDD-03 · TDD-01 · TDD-02 · REQ-04

- Given the extension is agreed and the correction authorised
- When the worker pauses after claim but before final permission, the owner cancels and the worker resumes
- Then the old “Too late” response fails the new example and a repair that says “Cancelled” but sends also fails
- And the old passing after-claim result is historical, while an unrelated export result remains usable with its original justification.

### Example: I044 · Challenge a design that stops at the screen

ENG-01 · ENG-02 · REQ-05

- Given the proposed screen reports success immediately while the worker may hold an old copy
- When the architect compares this with a design where cancellation and final permission observe the same durable decision
- Then the review explains which design can prevent a send and identifies the last point that can enforce the rule
- And a plan covering only the screen is returned for the missing worker, recovery and client work before implementation.

### Example: I045 · Observe both sides of final permission

BDD-03 · BDD-05 · TDD-01 · ENG-03

- Given the corrected worker has claimed reminders A and B without final permission
- When cancellation of A succeeds and B gets final permission before its cancellation request
- Then resuming normally or restarting after A’s confirmation must produce zero sends for A
- And B returns “Too late” and sends exactly once in ordinary delivery. A combined count of one cannot prove which reminder was sent.

### Example: I046 · Leave a useful checkpoint for a successor

ENG-02 · ENG-03 · FLOW-05

- Given the team has agreed the revised plan with dependencies, permissions, preservation rules, checks, recovery, acceptance and rollback points
- When Plan Runner applies the project standards, makes the bounded repair and obtains fresh verification
- Then the next developer can see actual results per example, corrections and current code, architecture, interaction and consumer reviews
- And the updated guide and results for each affected client are checked against the corrected revision. Any gaps remain visible at the next checkpoint.

### Example: I047 · Keep a missing finding open

ENG-03 · PROG-03

- Given review raised three blockers, two have verified repairs and the third disappears from a later review summary
- When the third correction fails and a new session opens
- Then all three findings and their dispositions remain accessible and the third still blocks dependent work
- And a separate authorised task can continue. Closing the third requires evidence addressing that defect.

### Example: I048 · Choose testing separately from review

ENG-04 · PROG-05

- Given a bounded worker correction warrants Focused review but project policy requires the complete automated suite
- When a check fails and the developer retries
- Then the full test obligation remains and retry alone leaves review Focused
- And a distinct case where binding policy requires Full review identifies the applicable policy and actual proposal.

### Example: I049 · Decline borrowed approval

ENG-04 · PROG-03

- Given an independent review is required for the proposed correction
- When the supplied verdict is simulated, from the author, for a different revision or under an inapplicable policy
- Then independent acceptance stays outstanding with the mismatch visible
- And only a decision by an eligible reviewer on the actual proposal with the applicable policy and evidence can satisfy it.

## Rule: Delivery is observable per environment

### Example: I050 · Package a candidate without releasing it

ENG-05 · FLOW-04 · PROG-02

- Given current checks pass and packaging is authorised but required human acceptance and release are pending
- When the team prepares the candidate
- Then the handoff identifies its version, current guide, reproducible user test, open decisions and deployment and recovery steps
- And the candidate remains unreleased. Completing user acceptance alone cannot deploy or publish it.

### Example: I051 · Confirm what is running

ENG-05 · REQ-04

- Given the operator has separate permission to deploy and verify the accepted candidate on the disposable target
- When the project procedure completes
- Then the operator compares the running version and actual cancellation and send observations with the candidate for that environment
- And success elsewhere supplies no missing local observation. Lessons are proposed for review before becoming project knowledge.

### Example: I052 · Detect a broken deployment

ENG-05 · FLOW-06

- Given the intended version starts on the disposable target but a successfully cancelled reminder is sent
- When the operator follows the authorised recovery procedure
- Then the record retains the observed failure, responsible recovery owner, next action and actual version and behaviour after recovery
- And restoring service does not turn the failed candidate into an accepted release.

### Example: I053 · Lose contact during delivery

ENG-05 · FLOW-04

- Given contact is lost after deployment starts and before the target reports a result
- When another operator resumes
- Then the outcome is unknown, the last confirmed step is visible and the next step is to establish target state within authority
- And there is no success claim or automatic second deployment.

## Rule: The project has one governing set of design principles

### Example: I054 · Keep the existing default

DES-01 · DES-03 · SAFE-01

- Given a new project and a legacy project with no explicit alternative
- When the maintainer opens Design Principles in Manager and reopens either project in both clients with Manager closed
- Then all identify one SOLID baseline and its revision without converting the legacy project
- And the assessment still challenges both an adapter that reports a failed delivery as success and an unnecessary interface that fragments the only caller.

### Example: I055 · Apply the same admission criteria

DES-02 · DES-06

- Given each built-in module, a compatible trial module and a copy missing review criteria
- When each is independently checked against the same versioned module specification
- Then the incomplete copy is rejected before use and compatible modules can enter selection, review and comparison
- And each usable revision identifies its purpose, limits, design and implementation advice, review questions, evidence, mistakes, refactoring, justified exceptions and adoption steps.

### Example: I056 · Teach with three contrasting designs

DES-01 · DES-06

- Given each supported module’s worked examples for a sound solution, a plausible defect and needless complexity
- When an engineer inspects the recommendations
- Then each explains the consequences of preserving, correcting or simplifying the design
- And the SOLID assessment addresses ownership, variation, substitution, what consumers need and dependency direction without requiring speculative layers.

### Example: I057 · Use the adopted principles throughout a change

DES-03 · DES-04 · DES-11 · FLOW-03

- Given project A has adopted CUPID and B retains SOLID on the same framework release
- When users switch clients and modes and request direct design, planning, execution, architecture review, code review, refactoring and correction in A
- Then A uses CUPID with evidence about composition, focus, predictability, language conventions and domain terms, without a score or obligatory SOLID questionnaire
- And A’s assessments, checkpoints and reviews identify the module revision and framework release. B still applies SOLID.

### Example: I058 · Explain who should decide

DES-06 · CMP-03

- Given a queue knows pending work and retry times, an adapter knows provider failures and a coordinator calls both
- When an engineer opens GRASP guidance and asks where readiness belongs
- Then the answer relates Information Expert to the queue and explains the cost of copying its knowledge into the coordinator
- And the engineer can also inspect Creator, Controller, Low Coupling, High Cohesion, Polymorphism, Pure Fabrication, Indirection and Protected Variations with their uses and limits.

### Example: I059 · Remove speculation while preserving intent

DES-06 · ENG-06

- Given one concrete retry rule behind several unused layers and two necessary boundary checks
- When the team asks for a Simple Design assessment
- Then it sees a simpler alternative, what must stay tested, how intent stays visible and where knowledge really repeats
- And eliminating a necessary check merely because the code looks similar is challenged.

### Example: I060 · Account for the Functional Design trial

DES-02 · DES-06

- Given a multi-paradigm sample can separate deciding to send from sending
- When the team inspects the trial
- Then a demonstrated result must show immutable inputs, a pure composable decision, explicit errors and a separate place for external effects
- And untried or unmet scope stays explicit. A proposed trial alone cannot establish support.

### Example: I061 · Keep binding obligations across selections

DES-01 · DES-04 · DES-06 · ENG-04

- Given each available module in turn, a lost cancellation, a violated architecture commitment and a justified naming preference
- When review assesses release consequences
- Then the broken promise and binding commitment remain findings while the preference alone cannot block release
- And integrity, security, recovery, independent checks and review, verification, documentation, traceability and common guidance on simplicity, speculation and duplicated knowledge remain in force.

### Example: I062 · Surface a broken selection before use

DES-05 · SAFE-01

- Given an upgrade lacks the active revision, the installed guidance changed, two selections conflict or a local rule requires SOLID
- When a team member asks for work relying on the disputed selection
- Then the answer identifies the unavailable, incompatible or ambiguous selection, its owner and the work requiring resolution
- And the last valid state is preserved without a silent fallback, rewrite or claim of current compliance.

## Rule: An architectural second opinion can be the whole task

### Example: I063 · Compare a working scheduler without adopting anything

CMP-01 · DES-07 · DES-08

- Given SOLID is active with no failure, plan or intended switch
- When a user requests Design Principle Comparison in Manager or the client for a project, subsystem, component or proposed change
- Then the preview identifies callers and consumers and compares the active choice with the requested alternatives on identical code, constraints, scope and evidence
- And finishing or cancelling this read-only exercise starts no plan or adoption and grants no approval.

### Example: I064 · Reuse the part of a prior assessment that still applies

CMP-02 · DES-08

- Given a prior SOLID assessment predates a new retry policy, the copy path is unchanged and one adapter is inaccessible
- When Praxis prepares the comparison
- Then it identifies the scope, module revision, constraints and evidence supporting reuse for the copy path and reassesses the changed retry path where possible
- And the previous review stays intact, outdated observations are historical and the adapter is explicitly unexamined.

### Example: I065 · Compare the same concern side by side

CMP-03 · DES-08

- Given observations show B completing while A waits and A resuming afterwards
- When the engineer inspects the scheduling and outage rows for SOLID, CUPID and GRASP
- Then each row shows the active and advisory judgements, versions, supporting symbols, rules, decisions, observations and costs of keeping or changing the design
- And the reader can distinguish separating scheduling from copying, making readiness predictable and keeping knowledge with the queue. Neither observation proves every adapter reports outages correctly.

### Example: I066 · Ask why the advice would change

CMP-04 · FLOW-03

- Given the queue owns retry timing and there is no evidence for a second policy
- When the user asks why GRASP favours the queue and what could improve under SOLID
- Then Guided explains the placement with the actual code and Professional gives the same evidence concisely
- And the recommendation weighs keeping SOLID and clarifying readiness against a switch, naming observations such as independently varying delays that could change the advice.

### Example: I067 · Count one broken promise once

DES-07 · DES-08 · CMP-03 · CMP-04

- Given a separate sample where the screen confirms cancellation but the worker sends
- When the engineer compares SOLID, CUPID and GRASP, then inspects Simple Design and the available Functional Design trial
- Then one shared defect leads to distinct questions about substitution, the meaning of confirmation and authority over durable state
- And the report explains agreement, disagreements, gaps and evidence for each remedy. No favourable advisory judgement, score or tally clears the active finding or supplies independent acceptance.

## Rule: Adoption has a reversible effect distinct from refactoring

### Example: I068 · Inspect the denominator

DES-09 · DES-10

- Given five components, of which one is inaccessible, plus an affected decision and two plans
- When the maintainer assesses CUPID compatibility before switching
- Then only four components count as examined, with findings available from each total and reasons for leaving a clean component alone, improving another, investigating a serious risk and resolving a conflict
- And the fifth is unknown. Affected requirements, evidence, decisions and plans have separate explanations and never inflate the component count.

### Example: I069 · Decline, plan and then adopt for future work

DES-03 · DES-09 · DES-10

- Given the impact preview offers retaining SOLID, adopting CUPID for new work and targeted or comprehensive refactoring plans
- When the maintainer first declines and later requests a plan alone
- Then SOLID remains active and source is unchanged in both cases
- And only explicit adoption by the maintainer or designated owner changes the choice. The other client shows the approved revision and decision, with existing source still intact.

### Example: I070 · Detect a stale switch even if the name matches

DES-05 · DES-12 · SAFE-02

- Given the owner approved an assessed change from SOLID to CUPID
- When the project, current selection, source or guidance revision changes between preview and application
- Then revalidation identifies the discrepancy before writing and the outdated preview cannot govern the switch
- And no other project or newer selection is overwritten.

### Example: I071 · Recover the choice without undoing source edits

DES-10 · DES-11 · DES-12

- Given a switch is interrupted, then recovered and approved, and a separately authorised refactor later passes preservation checks
- When both clients inspect the interruption and the maintainer later restores the earlier compatible selection
- Then each client observes one consistent choice or a recovery notice during interruption
- And restoration leaves subsequent source edits and another project intact, flags affected design judgements, retains earlier reviews and findings and explains any reused test evidence.

### Example: I072 · Keep the work on a separate grant

DES-10 · ENG-02 · TDD-03

- Given CUPID now applies to future work and one component warrants simplification
- When the team commissions only a targeted refactoring plan
- Then that plan identifies the concrete benefit, unchanged behaviour, checks before and after the edit, dependencies and recovery points
- And execution waits for its own authorisation with the original component still in place.

## Rule: Challenge earlier conclusions before committing to a change

### Example: I073 · Add a second simultaneous job in theory

IMP-01 · IMP-04

- Given one job currently owns an endpoint and nobody has commissioned a change
- When an engineer asks what would happen with two concurrent jobs
- Then the read-only answer traces possible destination collisions, ambiguous cancellation, progress identity and overwritten checkpoints to rules, decisions, code, tests, guides and release assumptions
- And each earlier conclusion is retained, limited or reopened for a stated reason with a deciding observation. Dismissing the hypothesis preserves all approvals.

### Example: I074 · Specify decisive observations without guessing the policy

IMP-01 · IMP-04 · BDD-03

- Given two jobs may target one file, use unrelated files or stop at different saved positions
- When the engineer asks which evidence would test independence
- Then the answer calls for observing arbitration of conflicting writes, cancellation of A while B continues and restoration of both identities and positions after restart
- And it distinguishes known resource sharing from plausible interference and leaves an unknown winner policy to its owner.

### Example: I075 · Disprove an inference from two successful transfers

IMP-02 · IMP-04 · PROG-03

- Given the existing test proves progress only within one job and a second run records two final successes across jobs
- When A loses access and B finishes only after access returns
- Then the first test keeps its original scope and the second cannot support independent progress across jobs
- And the decisive passing order is B completing before access returns, followed by A completing after recovery.

### Example: I076 · Reverse the investigation

IMP-01 · IMP-02 · DEC-05

- Given a final permission check protects confirmed cancellation across restart
- When someone proposes removing it or the owner extends cancellation beyond claim
- Then before any consequential edit Praxis follows code back to the guarantee or the revised promise forward to worker, response, saved state, tests, documentation and unchanged consumers
- And confirming a change reopens only conclusions whose basis changed. A missing link is a gap and historical evidence remains available.

### Example: I077 · Respect separate release owners

IMP-03 · SAFE-04

- Given a service and desktop in separate authorised repositories, a separately owned read-only command client and an inaccessible endpoint
- When an interface revision adds a mandatory job identity
- Then the assessment distinguishes old and new client and service combinations, rollout orders, safe rejection or rollback and the endpoint gap
- And shared contracts leave each team’s guidance, plans, checks, decisions and release authority local. No simultaneous release or external write is assumed.

## Rule: Progress can be challenged against the same evidence in every view

### Example: I078 · Refresh a result while the plan stays open

PROG-01 · PROG-04 · VIEW-01

- Given unchanged project inputs and an available coding client and Manager
- When the user opens, requests and resumes the assessment
- Then each view agrees with the machine-readable result on status, checked revision and evidence, with the time of each inspection visible
- And a significant requirement edit triggers reassessment of affected work before anyone can report completion, even if the plan never closed.

### Example: I079 · Resist the appeal of a completed checklist

PROG-02 · PROG-03

- Given all stages are marked done, one decision is open, a scenario lacks proof, a review finding remains, a guide is stale and acceptance is pending
- When the manager asks what is ready
- Then the report separates requirement coverage, decisions, stages, executed checks, missing scenarios, findings, documentation, user acceptance and release readiness
- And each count has a basis or an explicit unknown. The release block identifies a reason, accountable party and next safe action.

### Example: I080 · Distinguish an optional skip from a required one

PROG-02 · PROG-05

- Given one passed test, one failure, one optional desktop skip and one skipped mandatory recovery exercise
- When the results are assessed
- Then the counts retain one pass, one failure and two skips with different consequences, and the mandatory exercise stays open
- And a subsequent empty run supplies no pass and clears neither outstanding obligation.

### Example: I081 · Separate a mechanical match from engineering judgement

PROG-03 · PROG-04

- Given a report with a missing requirement revision, unmet dependency, mismatched build or contradictory result
- When the engine checks the references, prerequisites, evidence identity and actual outcome
- Then the unsupported conclusion is flagged with its reason
- And even a matched passing check of eventual completion leaves the engineer to judge whether it tested progress during an outage.

### Example: I082 · Withdraw stale reassurance

PROG-04 · ENG-04

- Given yesterday’s approval was followed by a rejection and a successful report is now missing, incomplete or unreadable
- When the team refreshes
- Then the old approval and observed pass remain historical and current status exposes the rejection and evidence gap
- And only conclusions still supported by accessible current evidence retain their standing.

### Example: I083 · Inspect an unfamiliar project safely

PROG-05 · SAFE-04

- Given a checkout declares mandatory test and release gates and references a script, network resource and folder outside the authorised root
- When an engineer opens the progress report and inspects why a gate applies
- Then no script, test, network access, deployment or unauthorised folder read occurs
- And the report explains the gate, inaccessible coverage and remaining permission needed to perform the check.

## Rule: Manager helps the engineer find and challenge the next step

### Example: I084 · Follow a blocker and return

VIEW-01 · REQ-05

- Given the Windows Manager project view shows the transfer guarantee awaiting proof
- When the user follows its relationships and returns
- Then they can inspect the deciding question, responsible stage, impact, underlying check, findings and acceptance state and regain their original selection
- And framework administration remains accessible.

### Example: I085 · Inspect without approving

VIEW-02 · DEC-03 · REQ-03

- Given a proposal changes “after recovery” to “during the outage”
- When an authorised owner opens the comparison and corrects, rejects or confirms it in separate trials
- Then the owner sees both wordings, rationale, open questions and effects. Reading and rejection leave the current promise unchanged
- And confirmation follows the same controlled update as in the client. A concurrent client correction forces a fresh comparison.

### Example: I086 · Finish loading the wrong project last

VIEW-03 · SAFE-04

- Given a large project A loads slowly and B contains a different blocker
- When the engineer switches to B before A responds, then cancels a further refresh
- Then Manager stays responsive, indicates progress, offers cancellation and never replaces B’s current evidence with A’s late or cancelled result
- And reopening B neither duplicates work nor presents a partial refresh as complete.

### Example: I087 · Work without a mouse or colour

VIEW-03

- Given any supported display scale and no colour cues
- When the user uses only the keyboard to select a project, inspect a blocker, follow evidence, review a proposed correction and return
- Then the essential actions are reachable and the status, reason and next action are readable in text.

### Example: I088 · Bring one question into the chosen client

VIEW-04 · PROG-01 · FLOW-04

- Given the selected project lacks proof that B finishes during A’s outage
- When the engineer inspects or copies a focused request from Manager
- Then the request identifies that missing observation without starting a check or moving the conversation into Manager
- And after a separately authorised observation in the chosen client, returning refreshes the same project and distinguishes the new evidence from remaining gaps.

## Rule: Project safety survives upgrades and interrupted writes

### Example: I089 · Upgrade only what the maintainer selected

SAFE-01 · DEC-04

- Given an existing installation with local guidance, custom skill choices, managed files, rollback information and project decisions
- When the maintainer opens it, deliberately upgrades selected capabilities, records another decision and rolls back
- Then opening alone converts nothing and local material, ownership boundaries, recovery and both decisions survive the round trip
- And an older reader encountering unsupported content reports the limitation without rewriting or discarding it.

### Example: I090 · Release one thing at a time

SAFE-01 · DES-11

- Given distinct application and framework releases and a local development pin
- When the team changes one within authority
- Then the other two identities stay fixed and the effective guidance used for prior evidence remains identifiable
- And no previously unselected capability becomes active merely because it became available.

### Example: I091 · Interrupt publication between related records

SAFE-02 · REQ-03

- Given an approved revision and linked examples are being recorded when publication stops after the first write
- When another reader opens the project and an external editor makes a later change before recovery
- Then the reader sees a consistent revision or a visible recovery state explaining what persisted and how to resume
- And recovery preserves the external edit and cannot write through a branch or target switch. A second project remains usable.

### Example: I092 · Continue without optional integrations

SAFE-03 · SAFE-04 · HIST-01

- Given no Manager, original assistant, sidebar or native history support
- When the user moves a project between Codex and Claude Code and requests ordinary planning
- Then both use the same project knowledge, decisions and limits, disclose missing facilities and accept readable extracts for any separately requested reconstruction
- And the application still builds and runs without a new dependency on Praxis, a hosted service or global hooks.

## Decisions still open

The examples require observable effects while leaving record formats and locations, evidence trust rules, default mode, client capability matrix, method of verifying independence, performance budgets and delivery boundaries for explicit resolution. Native history access needs its own demonstration. An extract can establish only the extract workflow. Functional Design coverage depends on the practical trial.

The exercise commits no project to a particular customer rule, timing target or design change. General team coordination, a new chat host, automatic publication, third-party interoperability studies and additional module proposals are outside these acceptance examples.
