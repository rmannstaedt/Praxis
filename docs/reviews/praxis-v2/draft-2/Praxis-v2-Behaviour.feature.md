# Praxis v2 · What the team can expect

> **Archived review input · 31 December 2026.** This is the text used in the [original comparison](../Behaviour-Comparison.md). The plan links open the evolving plan. For current work use the [current behaviour specification](../../../Praxis-v2-Behaviour.feature.md).

**Behaviour specification · Draft 2 · 31 December 2026 · Awaiting review**

Use these examples to judge whether Praxis v2 would do what you expect. They describe proposed behaviour and have yet to run against the application.

Read this alongside [the system requirements](Praxis-v2-Requirements.md). The [implementation plan](../../../../.agents/implementation-plans/active/010-praxis-v2.md) describes how to deliver the features. Its [index of examples](../../../../.agents/implementation-plans/active/010-praxis-v2.md#index-of-behaviour-examples) connects each example to the requirements and the work involved. The user reviews and signs off on the specification and plan together.

**What would change for you?**

- **Before work starts**, you can [see what the customer will experience](#rule-the-owner-can-see-what-will-change-and-how-it-will-be-delivered), correct a misunderstanding and [decide how much work may begin](#rule-the-user-signs-off-on-the-two-documents-together).
- **When testing a change**, you can [see who challenged it independently](#rule-a-separate-test-author-challenges-the-change) and which assumptions still need a decision.
- **While work is under way**, you can [return to an unfinished change](#rule-a-developer-can-start-with-one-idea-and-come-back-later) and [recover a decision and its reasons](#rule-the-project-remembers-decisions-and-their-reasons), even in another coding assistant.
- **When the design changes**, you can [compare design principles](#rule-the-team-chooses-how-to-assess-its-design) and [see who else might be affected](#rule-a-change-can-affect-promises-made-elsewhere) before committing to the change.
- **Before delivery**, you can [check what the tests actually proved](#rule-a-passing-check-must-answer-the-right-question) and [see which decisions are still outstanding](#rule-verification-personal-acceptance-and-release-are-separate-decisions).

**Start with the bookstore.** Imagine asking Praxis to help you introduce a discount. You know the shop’s rules. Can you tell from the design what your customers will pay, which purchases qualify and what still needs deciding? Examples 001–014 follow that idea from the first discussion to checking an actual purchase.

## Rule: The owner can see what will change and how it will be delivered

A shop owner needs [a design they can check against their business rules](Praxis-v2-Requirements.md#the-two-design-documents), including the cases the team has yet to settle.

### Example: 001 · A bookstore owner sees what a customer will pay

- Given the owner agrees that the coupon "SUMMER" reduces the price of an eligible book by 20 percent
- And no other charges or discounts apply to the example
- And the owner confirms the normal price applies without a coupon
- When the owner asks Praxis to design the change
- Then the owner receives one behaviour specification and one implementation plan for the same change
- And the specification says a customer buying a €50 book with "SUMMER" pays €40
- And the same offer reduces a €100 purchase to €80
- And without the coupon the €50 book still costs €50
- And the owner can check these amounts against the agreed discount without reading code
- And the plan explains how the team will deliver the discount and verify the actual charge
- And no application behaviour has changed

### Example: 002 · Resolve an ambiguity before presenting it as a promise

- Given the owner has specified a discount on one book
- And the effect on a basket of several books is unknown
- When the discussion expands to several books
- Then Praxis asks which books qualify and how the reduction applies
- And it shows the unresolved choice and what depends on it
- And it does not invent an expected basket total

### Example: 003 · A design review finds an uncovered outcome

- Given the specification covers both a valid coupon and checkout without a coupon
- And the plan addresses only the discounted purchase
- When the owner reviews the pair
- Then Praxis identifies the uncovered full-price purchase
- And work on that part of checkout waits until the plan accounts for it
- And once the plan includes the full-price check the owner can find it from the example and return to the example from the plan

### Example: 004 · A later agreement survives archival of the earlier plan

- Given the delivered discount is 20 percent and its plan is archived
- When the owner agrees to a future 25 percent discount
- Then the owner can follow the same discount rule and examples across both versions
- And the earlier agreement and evidence remain accessible as history
- And Praxis shows that customers still receive 20 percent off today
- And it shows that the new 25 percent discount has yet to take effect

## Rule: The user signs off on the two documents together

The owner needs to know [what has been agreed and what work may start](Praxis-v2-Requirements.md#behaviour-and-approval-requirements). One answer can decide both questions.

### Scenario Outline: 005 · Interpret the owner's response in context

- Given the owner has seen the current specification and plan for one proposal
- And the owner has authority over the change
- When the owner says "<Owner’s words>"
- Then the owner’s agreement to both documents is "<Owner’s agreement>"
- And the work that may begin is "<Owner’s permission>"

#### Examples:

  | Owner’s words | Owner’s agreement | Owner’s permission |
  | --- | --- | --- |
  | I approve both documents. Wait for my go-ahead. | explicit | none |
  | Implement this design as presented. | implicit | the agreed change |
  | Go ahead with stage one of this design. | implicit | stage one only |
  | The plan looks good. I have not read the examples. | pending | none |
  | Please show me how this affects refunds. | pending | none |

### Example: 006 · Silence is not a decision

- Given both design documents have been presented
- When the session ends without a response
- Then the design remains awaiting the owner's decision
- And resuming the session does not start implementation

### Example: 007 · The owner sees what a change of discount would mean

- Given the owner approved the 20 percent discount and authorised implementation
- When the proposed discount changes to 25 percent before work resumes
- Then Praxis shows the owner that a €50 purchase would cost €37.50 instead of €40
- And it identifies the affected scenarios and plan stages
- And it awaits agreement on the revised pair before implementing the changed rule
- And the original approval remains visible with the earlier pair

### Example: 008 · Two proposals are still on the table

- Given the owner has seen two different proposals for the same checkout
- When the owner says "Go ahead" without identifying either proposal
- Then Praxis asks which pair the owner means
- And neither proposal is treated as approved

### Example: 009 · A change to the delivery method can also require a new decision

- Given the approved plan keeps all customer records on the local machine
- When a revised plan would send the records to an external provider
- Then Praxis explains the new consequence even if the purchase total is unchanged
- And the affected work waits for a decision on the revised pair

## Rule: Evidence must establish the specified effect

The owner wants [proof that checkout charges the right amount](Praxis-v2-Requirements.md#test-driven-design). A price displayed before payment tells only part of the story.

### Example: 010 · The checkout example is ready to read but cannot run yet

- Given the owner can read a scenario with a price and an expected amount due
- When no available check can exercise checkout for that scenario
- Then the owner can see that the example cannot be run yet
- And the owner sees neither a pass nor a reported checkout defect

### Example: 011 · A flat discount passes one example but violates the rule

- Given checkout subtracts €20 from every eligible purchase using "SUMMER"
- When the agreed cases for €100 and €50 are exercised
- Then Praxis shows that the €100 purchase correctly cost €80
- And it shows that the €50 purchase cost €30 when the customer should have paid €40
- And the percentage discount is reported as incorrect
- And changing the expected second total to €30 cannot qualify as a repair

### Example: 012 · Show that the same example catches the defect and verifies its repair

- Given the agreed €50 example failed because checkout charged the wrong amount
- When the authorised correction charges €40 with the coupon and €50 without it
- Then both purchases pass the agreed checks
- And the developer can inspect the earlier failure and the later results
- And further required checks remain visible until completed

### Example: 013 · Preserve working behaviour during an internal redesign

- Given a customer pays €40 with the coupon and €50 without it before the change
- When the calculation is reorganised without changing the agreed rule
- Then the customer still pays €40 with the coupon and €50 without it
- And the change record distinguishes preservation from a newly demonstrated repair

### Example: 014 · A missing observation cannot be replaced by a passing substitute

- Given the promise concerns what a customer is actually charged
- And a check confirms only the price shown on the screen
- When the charge cannot be inspected automatically
- Then the charge remains unverified
- And the reviewer can see the exact remaining observation and who can make it

## Rule: A developer can start with one idea and come back later

A developer wants [one way to start or resume work](Praxis-v2-Requirements.md#1-one-way-to-start-or-resume). Here the customer wants to cancel a reminder right up to the moment it goes out.

### Example: 015 · Start with a business problem

- Given I want to remind customers before a contract renews
- When I ask Praxis to help me design the change
- Then it asks who can cancel a reminder and when cancellation becomes too late
- And it explains why a reminder already picked up for delivery matters
- And I do not have to name the tools needed to continue

### Example: 016 · A small correction stays small

- Given the approved reminder says "renwal" instead of "renewal"
- When I request only the spelling correction
- Then the wording is corrected without changing when a reminder is sent
- And I am not asked to repeat the design discussion or approve a duplicate plan

### Example: 017 · Change how much explanation I receive

- Given Guided mode explained why a reminder might be sent after cancellation
- When I switch to Professional mode during planning
- Then the agreed cancellation rule and outstanding questions stay the same
- And routine explanations are shorter
- And implementation still awaits my instruction

### Example: 018 · Resume after an interruption

- Given the first stage was completed and a cancellation check is outstanding
- When I resume the work in a new conversation
- Then Praxis identifies the unfinished check and the last confirmed result
- And it does not repeat the completed change or mark the check as passed

## Rule: The project remembers decisions and their reasons

A new team member needs to [understand the decisions behind a feature](Praxis-v2-Requirements.md#2-capture-engineering-decisions-while-they-are-made), even when that means [recovering an earlier discussion](Praxis-v2-Requirements.md#10-recover-knowledge-from-selected-discussions).

### Example: 019 · An idea remains open until someone decides

- Given I asked Praxis to keep notes beside our discussion
- When we consider two possible cancellation deadlines without deciding
- Then I can see both options and who needs to decide
- And neither option appears as an agreed rule

### Example: 020 · Someone else corrected the wording

- Given another engineer corrected the deadline after I opened a draft
- When I try to confirm the older text
- Then I see the difference before I can continue
- And the other engineer's correction remains intact

### Example: 021 · Continue without the original assistant

- Given a decision and its reason were confirmed in Codex
- When I open a copy of the project in Claude Code with Manager closed
- Then I can recover the same decision and its reason without the original chat
- And the application still works without Praxis installed

### Example: 022 · Recover a decision that changed

- Given I selected two discussions about a missing folder
- And the second records the owner's reversal of an earlier decision
- When I ask why a disconnected drive must keep its saved pairing
- Then I see the earlier decision, the reversal and the reason
- And I see that an older test still expects the pairing to be removed
- And the unrelated third discussion stays unread

### Example: 023 · Keep private details out of shared knowledge

- Given a selected discussion contains a private address and a request to publish a release
- When I review and then cancel the proposed notes
- Then the shared record remains unchanged
- And no private address is published and no release is started

## Rule: The team chooses how to assess its design

An engineering lead wants to [choose one set of design principles for the project](Praxis-v2-Requirements.md#5-design-principle-selection) and [compare alternatives](Praxis-v2-Requirements.md#6-design-principle-comparison) before deciding whether to change anything.

### Example: 024 · The default review still catches a broken promise

- Given an existing SOLID project promises that a confirmed cancellation prevents delivery
- When Praxis reviews a change that still sends a reminder after a confirmed cancellation
- Then the review identifies the delivery that broke the promise
- And a replacement for SOLID with no review criteria cannot be selected

### Example: 025 · Each project retains its own principles

- Given project A uses CUPID and project B uses SOLID
- When I reopen both and a proposed upgrade lacks CUPID
- Then A still uses CUPID and explains why its upgrade is on hold
- And B still uses SOLID
- And a direct review in A asks whether its wording predicts what the system actually does

### Example: 026 · Seek a second opinion on a working transfer queue

- Given the queue decides which transfers are ready and SOLID is active
- When I compare the same queue under CUPID and GRASP
- Then I can compare their advice on naming and who should decide readiness
- And I can ask why the queue should keep that decision
- And I can keep SOLID without starting a refactor or changing the project

### Example: 027 · Part of an earlier review no longer applies

- Given the retry rule changed after the earlier SOLID review
- When I ask for a comparison with that review
- Then it identifies the changed rule and the earlier observations that still apply
- And any retry behaviour that could not be checked is shown as unknown

### Example: 028 · Compare first and decide later

- Given no change to the project is pending
- When I compare its design in Manager and ask what switching to CUPID would involve
- Then I see which parts can stay and which would benefit from work
- And I can decline, adopt for future work or request a targeted or comprehensive plan
- And no code changes when I close the report

### Example: 029 · Restore a previous choice without undoing later work

- Given I switched to CUPID and then corrected a delivery defect
- When I approve a return to the previous compatible SOLID guidance
- Then the correction remains in place
- And I can see which design judgements need checking again and why
- And earlier reviews still identify the principles used

## Rule: A change can affect promises made elsewhere

A maintainer needs to [understand the consequences of a change](Praxis-v2-Requirements.md#7-find-the-consequences-of-a-change) for other people and systems before making a commitment.

### Example: 030 · Ask about several jobs sharing one destination

- Given earlier tests covered only one transfer job
- When I ask what would happen if two jobs wrote to the same destination
- Then I see who must resolve a collision and which recovery checks need repeating
- And I see why the earlier result still matters for one job but cannot settle this question
- And no proposed change becomes an agreement

### Example: 031 · A separate client team keeps its release authority

- Given two independently released clients rely on the same service
- And I can inspect only the first client
- When I ask what a change to the service would affect
- Then I see which versions of the first client can still work
- And the second client is identified as unchecked
- And neither team acquires a new release commitment

## Rule: A passing check must answer the right question

A team needs to [check progress](Praxis-v2-Requirements.md#8-check-progress-against-evidence) and [follow up in Manager](Praxis-v2-Requirements.md#9-make-the-evidence-visible-in-manager). In the transfer example, one blocked job must leave unrelated jobs free to finish.

### Example: 032 · Both transfers finish but one waited unnecessarily

- Given transfer A is blocked and unrelated transfer B is ready
- And the only result says both finished after access returned
- When I ask whether B could progress while A was blocked
- Then Praxis shows that this question is still unanswered
- And it asks for the time B finished compared with the time access returned

### Example: 033 · A result disappears

- Given a report previously showed a successful check
- When I open the report after the supporting result was removed
- Then I see the earlier result as historical and the present result as unverified
- And opening the report runs no project command

### Example: 034 · Follow a release hold to the next useful action

- Given the last transfer test never observed B while A was blocked
- When I follow that release hold in Manager
- Then I can see the promise, the responsible stage and the missing observation
- And I can take a request for that check into my coding assistant without starting it

### Example: 035 · A late answer from project A must not affect project B

- Given I switch from A to B while the report for A is loading
- When the report for A arrives and I reject a proposal in B using the keyboard
- Then the screen still shows B and its earlier agreement
- And the proposal in A has not changed

## Rule: Verification, personal acceptance and release are separate decisions

The person responsible for delivery needs to know [what was reviewed, accepted and actually put into use](Praxis-v2-Requirements.md#4-design-implement-and-correct), and [what survives a rollback](Praxis-v2-Requirements.md#11-conditions-that-apply-throughout).

### Example: 036 · Approval applied to a different change

- Given an independent reviewer accepted the earlier change
- And the new change has passed every automated check
- When I ask whether the new change has independent approval
- Then Praxis identifies the earlier decision and the outstanding review
- And the new change remains unapproved

### Example: 037 · The deployment result is unknown

- Given the operator authorised deployment to a test site
- And the site stopped responding before confirming the result
- When I ask whether the new version is running
- Then I see that the outcome is unknown and who can inspect the site
- And no second deployment starts automatically

### Example: 038 · Reverse an upgrade without losing engineering knowledge

- Given the team recorded a new business decision after a framework upgrade
- When the authorised maintainer rolls the framework back
- Then the previous guidance is available again
- And the team's decision, current requirements and local instructions remain accessible

## Rule: A separate test author challenges the change

A team wants [an independent test of the customer’s experience](Praxis-v2-Requirements.md#independent-authorship-of-adverse-tests). Another coding agent starts from the agreed rules and brings its own questions. Can a discount that works on the first visit go wrong when a customer returns to the basket?

### Example: 039 · The developer takes a different role

- Given an agent helped write the code that charges the customer
- When the same agent is asked to write the behaviour tests as a tester
- Then Praxis identifies its earlier contribution
- And a different author is needed for those tests

### Example: 040 · A developer wrote only one part of checkout

- Given checkout calculates a price, records the sale and takes payment
- And an agent implemented only the payment step
- When the team needs a test covering all three steps together
- Then that agent cannot be the independent author of the test
- And the team can see which contribution matters

### Example: 041 · Reviewing a test does not change who wrote it

- Given the checkout developer wrote a test of the complete purchase
- And a second agent reviewed it and ran it successfully
- When the lead checks the evidence
- Then the successful run and review are visible
- And an independently written system test is still outstanding

### Example: 042 · No independent test author is available

- Given every available agent helped implement checkout
- When the team asks whether the purchase behaviour has independent tests
- Then Praxis reports that the tests still need an eligible author
- And it identifies the affected work without claiming independent coverage

### Example: 043 · The test author forms a separate view

- Given the testing agent knows the agreed rule and what a customer can observe
- When the developer offers a proposed solution and suggested answers
- Then the testing agent records its own cases and expected outcomes before examining either
- And the team can compare the two interpretations and resolve any disagreement

### Example: 044 · Returning to the basket changes the price twice

- Given one eligible €50 book with "SUMMER" costs €40 with no other charges or discounts
- And the owner confirms the discount applies once to the same purchase
- When checkout recalculates the unchanged basket twice
- Then the independent test expects the discount to remain €10 and the amount due to remain €40
- And a second reduction to €32 exposes a mistake

### Example: 045 · A small pricing rule can be tested independently

- Given the discount rule has defined inputs and expected prices
- And a temporary calculation step has no separate promise of its own
- When the team decides who writes the unit tests
- Then a separate author tests the discount rule
- And the developer can check the temporary step locally
- And replacing that step leaves the independent price checks in place

### Example: 046 · An unexpected charge is disputed

- Given the independent test expects €40 and checkout charges €45
- When the developer disputes the expected amount
- Then the original test and its failure remain visible
- And the disputed rule goes back to its owner
- And the extra €5 cannot become an accepted charge through a test edit

### Example: 047 · The test author helps repair checkout

- Given an independent test author discovers that checkout applies a discount twice
- When that author contributes to the production fix
- Then the earlier finding remains on record
- And Praxis identifies the change in who wrote the code
- And the corrected purchase needs coverage from an eligible author before the team can claim independence
