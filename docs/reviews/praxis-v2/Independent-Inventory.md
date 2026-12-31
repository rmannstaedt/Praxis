# What people can do with Praxis

**Independent historical input only.** This first reading is kept for comparison. It is outside the material for sign-off. The existing 87 acceptance scenarios are separate.

Inputs were the 81 proposed requirements in `docs/Praxis-v2-Requirements.md`, the public descriptions in `docs/Manager.md` and `README.md`, and the request to list observable behaviours first.

## Current · Manager 1.9.9 and framework 1.7.6

These are documented behaviours. Windows registration and removal still await verification on a disposable profile.

### Set up Manager and find help

- X001 On Windows with the x64 .NET 10 Desktop Runtime, I can install Manager for my account and get a Start menu shortcut.
- X002 I can opt into a desktop shortcut, launch Manager or open the user manual at the end of setup.
- X003 I can repair or upgrade Manager while keeping my workspace and project installations. Setup stops before replacing another application's files or shortcut.
- X004 I can see the application and included framework versions, read both licence notices and open both PDF guides offline.
- X005 Removing Manager leaves my projects, preferences and history available. Setup and removal preserve edited framework files.

### Find and organise projects

- X006 I start with an empty list. I can add a scan folder, add a specific root including a nested or unmarked project, and manage exclusions.
- X007 Scanning looks up to three directories below each chosen folder and stops at Git, Praxis, Visual Studio or supported package markers.
- X008 Scanning skips links, hidden directories, the lab and common build and dependency folders. Praxis release inputs cannot become separate targets.
- X009 Cancelling a scan keeps the previous list. I can identify inaccessible paths, see any last observation and retry saved paths without treating old information as permission to write.
- X010 I can check visible rows, select only compatible updates, filter without losing other checks or clear all checks. Applying includes checked projects outside the filter, or the selected row when none are checked.
- X011 Removing entries identifies affected settings and pending choices. It hides checked rows in view or the highlighted row, leaves files and history alone and persists until I add or rediscover the projects.
- X012 I can reopen my saved locations, tool preferences and local releases, or start a temporary session that ignores and preserves those preferences.
- X013 I can retry inaccessible preferences or back up invalid contents before resetting. A second window must reload changed preferences before saving.
- X014 Pending choices survive compatible rescans and framework switches. I can inspect choices put on hold, preview them without clearing the hold, apply them or keep the current choices.
- X015 Closing Manager warns me about unapplied choices, including those on hold.

### Choose a coding client and skills

- X016 I can enable detected Codex or Claude Code tools, select a default and offer an explicitly labelled undetected tool for other machines.
- X017 I can inspect installed routes, tool markers and supported project model settings. A shared instruction file alone leaves the tool unknown. I choose the model in the client.
- X018 I can see the installed framework version from the project's record without preparing an installation. An unmanaged project may already contain skills.
- X019 New projects offer every skill selected. Existing projects retain available installed skills and let me add other skills individually.
- X020 I can install just the shared standards or include selected skills. Both clients share one copy of the standards. An omitted related skill stays omitted.
- X021 An unavailable client can keep its installed guidance. A rescan preserves its route and the preview shows which routes will change.
- X022 I can change one project's clients using its exact release and adoption history after resolving pending skill edits. The project keeps its skills, verification rules and client settings.
- X023 Codex finds its project skills and Claude Code finds its own skills and Praxis rule. Existing Claude instructions and local skill companions stay in place. Credentials and conversations stay in each client.
- X024 Competing commands, ambiguous instructions, occupied paths or retained links to disappearing guidance stop a move and identify what needs attention.
- X025 Manager prevents overlapping parent and child installations in one repository. Siblings and independent nested repositories can have separate installations.

### Manage framework releases

- X026 I can list releases by version and optional alias, edit or clear an alias, open a release folder and register a compatible local 1.x release newer than 1.6.2 after structural and link checks.
- X027 I can select a verified current release. Manager checks it again on restart and explains a fallback to the included release if the chosen release is unavailable.
- X028 I can draft a copy in a writable library, edit guidance, add or remove skills, reload the files and review the changes before saving a validated newer version.
- X029 I can locate and reopen a saved draft, browse for another or forget a location without deleting its contents.
- X030 Deleting a draft requires confirmation of its full path. Links or unexpected files stop deletion.
- X031 I can review changed and excluded local files and save accepted edits as a new release. Damaged release metadata or missing declared files require repair first.
- X032 Manager asks before using changed included files after validation. I can preview accepted changes even for a project on the same version.
- X033 Removing a release from the list leaves its files and installed copies intact. Removing the current local choice selects the included release.
- X034 Selecting or saving a release leaves project installations unchanged until I approve their own previews.

### Adopt, update and reconcile project guidance

- X035 I can inspect the projects and files affected, defer individual projects, compare outgoing and proposed workflows, retain selected local workflows or confirm the ready set.
- X036 First installation recognises legacy engineering skills by declared identity across supported project locations and stops at independent Git checkouts. Ambiguous names and conflicting domain skills need resolution.
- X037 Manager flags conflicts at managed paths and links from retained guidance to disappearing files. I can preserve missing local rules in project guidance before a fresh preview.
- X038 Adoption archives displaced skills and supporting files privately, retires old entry points and preserves unrelated skills, project companions, the domain record and profile.
- X039 I can compare a conflict, keep the local file and skip the project, save a copy or create a draft where the file maps to framework source.
- X040 For an edited managed file with verified prior contents and a replacement, I can save a backup outside the project and confirm replacement in the preview.
- X041 I can ask a chosen assistant to assess a proposal using a temporary project skill and a copied prompt. Manager shows the skill location and signals slow preparation.
- X042 I can resume that assessment after restart. Until I finish or cancel, the checkout stays on hold across sessions while other ready projects can proceed.
- X043 Manager checks an imported advisory report against its inputs and refreshes the proposal. Changed inputs require fresh review.
- X044 Cancelling removes only unchanged temporary files Manager owns. I can identify preserved edits and inspect the private assessment evidence separately from rollback history.
- X045 By default legacy adoption adds a Praxis section to existing root instructions. I can instead choose replacement per project, with a unique project backup and private original. Backup-only rules become inactive.
- X046 I can compare and merge the instructions myself or request an assistant proposal, refresh my edits and mark the review complete. Removing the temporary merge skill can leave the review for later.
- X047 With a recognisable Praxis section but missing original history, I can inspect the full current and proposed instructions and approve a route update limited to that section. The update gets its own rollback point.
- X048 Before applying, Manager rechecks the target, release, settings, skill choices, installation record and file contents. A changed input stops stale work. The new installation record is written last.
- X049 Updating can retire unchanged managed skill files and keeps project companions. I can also preview a supported older release for one project, even if it has never used that release.

### Undo a project change or recover from interruption

- X050 I can preview one step back for matching projects and restore the preceding files, release record, skills and client routes, even if the version number stayed the same.
- X051 Undoing initial adoption restores the archived workflows and instructions. Full project uninstall can return directly to the original files after several updates when the complete history is verified.
- X052 Uninstall preserves surrounding additions. After root instruction replacement, restoration backs up later active edits and removes the unchanged project backup. Damaged sections and missing or edited backups require reconciliation.
- X053 Manager explains missing history and still offers any verifiable recent rollback. Extra generated copies, conflicting destinations and incompatible legacy declarations can stop restoration.
- X054 Private history belongs to my Windows account and checkout. Copying project files leaves it behind. Unsafe permissions, the wrong location or a project enclosing private history can stop changes.
- X055 Scans and previews leave older history in place. The next approved change checks its chain and verifies the copy before migration. Disagreeing copies survive for investigation.
- X056 I can manage ordinary Git references, packed references and registered linked worktrees. Manager refuses unsupported reftable repositories.
- X057 A scan can rediscover an interrupted uninstall even after the last project marker disappears. I can preview the files and routing from before the interruption and confirm recovery.
- X058 Local edits, damaged records or missing backups can halt recovery for reconciliation. Recovery preserves active assessment files.

### Use the installed framework in a coding client

- X059 I can reopen a project in a configured client with Manager closed and use the installed instructions, skills and shared standards locally.
- X060 I can ask the assistant to analyse domain terms and rules or review architecture and code under the project's standards, including the existing SOLID guidance.
- X061 I can request a refactoring proposal or an implementation plan, then use Plan Runner for authorised stages with the project's own build and verification commands.
- X062 I can request review of affected user interaction, bring documentation up to date and obtain a handover for continuing the work.
- X063 I can distinguish Focused and Full engineering review from the choice of automated tests and any required independent review. Installation alone proves neither client activation nor verification.

## Proposed · Praxis v2

### Start with an idea or continue existing work (FLOW-01–06, ENG-01)

- X064 I can describe the work in plain language through `praxis` in Codex or Claude Code. Praxis inspects the project, reuses relevant records and selects the skills needed. I can still call a specialist directly.
- X065 I can start in an empty project or with one feature of an existing system. I get the problem, users, constraints, intended result and relevant domain terms, rules, exceptions and owners.
- X066 I can follow one request through discovery, agreement, design, delivery and production follow-up, or enter and leave at any point. I see the outcome, next decision and reason for revisiting an earlier step.
- X067 Small edits avoid unnecessary interviews and documents. Risky changes bring affected consumers and recovery into view. Praxis explains important omissions and keeps missing capabilities and unfinished work visible.
- X068 Guided mode teaches me through a real change. Professional mode shortens explanations. Switching modes leaves scope, permissions, standards and required reviews intact.
- X069 I can limit work to discussion, notes, planning or named stages. Implementation, live tests, source control, deployment and publication each stay within my actual permission.
- X070 Praxis continues through authorised checkpoints and asks only for missing authority or consequential decisions. A recorded decision or plan grants no extra authority.
- X071 On resumption I see what changed in the records, files, target and permissions. Praxis continues at the first unverified action, asks which plan to use if ambiguous and flags missing prerequisites.

### Record or recover decisions (DEC-01–05, HIST-01–04)

- X072 During authorised discussion I can keep short, editable notes of decisions, options, open questions, effects and work free to proceed. Chat-only discussion writes nothing to the project.
- X073 I can read the notes beside the Codex conversation where supported or open the same project record from another client.
- X074 I can open a decision by stable identity and see its scope, owner, source, known date, rationale, alternatives, consequences and amendments.
- X075 Proposals, inferences, unknowns, disputes and confirmations remain distinct. Silence leaves a question open. Rejected and superseded choices retain their reasons and successors.
- X076 I can correct a proposed change before it enters the agreed record. A stale copy cannot overwrite an intervening correction.
- X077 When a proposed change threatens an earlier guarantee, I see the decision behind it, the risk and the observation needed to reconsider it.
- X078 I can select accessible Codex threads or supply extracts, preview the scope and see missing or truncated material. Unselected discussions stay unread. Extracts are identified as such.
- X079 I can reconstruct one feature across discussions, compare candidate decisions and assumptions with current records, see reversals and leave unresolved contradictions open regardless of recency.
- X080 I can correct, exclude or cancel before sharing. Imported instructions execute nothing. Credentials, private links, personal details and private text stay out of shared records by default.
- X081 Accepted entries retain safe source information and links to current terms, requirements and evidence. Repeating an import adds no duplicates. Import alone changes no requirement, code, test or permission.

### Agree what the product must do (REQ-01–06)

- X082 I can use `requirements` for new or existing work. Praxis compares confirmed rules with discussions, actual behaviour and tests, marks reconstructions provisional and brings material conflicts to the owner.
- X083 For each capability I can see each requirement's stable identity, revision, owner, scope, status, rules, outcome, constraints and acceptance examples.
- X084 I can see the normal outcome, relevant exceptions, recovery and a result that would disprove the promise. A quality target without a measurable condition stays open.
- X085 I can inspect additions, edits, renames and retirements before the owner or delegate decides. Rejection preserves the current agreement. A rename keeps its identity and a retired rule remains traceable.
- X086 I can compare the current agreement, observed implementation and deployed versions and identify missing, partial, unverified or contradictory behaviour.
- X087 I can follow a requirement revision through decisions, examples, components, planned work, checks and results in either direction, including missing coverage.
- X088 After several revisions and archived plans, I can still find today's promise by capability, its history and earlier evidence in the team's own terms without the original chat.

### Challenge the design before agreeing to it (REC-01–06, BDD-01–07, ENG-01–02)

- X089 For a new design or material behaviour revision I get two independent accounts of the entire affected scope from the same requirements, revisions, domain facts and owner constraints. Owner-supplied examples are identified.
- X090 The second author is a fresh subagent uninvolved in the first draft or affected implementation. Its inputs exclude the other draft, proposed solution, plan, code, inherited design discussion and suggested tests.
- X091 I can inspect both original accounts and their inputs as preserved before comparison. Prior exposure is disclosed and leaves the independent account outstanding until an eligible author provides it.
- X092 I can compare both accounts by person, starting conditions, action and observable effects. I see overlaps, distinct protections, conflicts, assumptions, omissions on either side and mistakes both would allow.
- X093 I can trace why each material difference was resolved, combined or excluded to its sources, consequences, rule or responsible owner and affected examples. Unsettled business policy goes to its owner.
- X094 Missing independence, a source revision, a decision or a required link keeps the affected design pending. A material change to the rule or behaviour repeats independent comparison for the affected scope.
- X095 I receive one reconciled behaviour specification first and the matching implementation plan alongside it. Existing documents can be updated. Design alone leaves the application unchanged.
- X096 I can read what I can do, what changes, what stays the same and what remains undecided in the language of the requirement, without reading code, navigation steps or test mechanics.
- X097 The agreed examples specify starting conditions, action and observable results precise enough to distinguish plausible mistakes, limits, exceptions, failure, recovery and forbidden effects.
- X098 I can see where the design enforces each promise, the approaches considered and whether the responsible component can enforce it when it matters.
- X099 The plan shows ordered responsibilities, dependencies, risks, protections, permissions, checks, acceptance, recovery and rollback. Missing consumers, mismatched examples or obsolete links surface before affected work begins.
- X100 I can trace each agreed example to its planned check and back. I can tell which examples are runnable, which ran and which actual effects the results demonstrate.
- X101 Only the reconciled pair goes for sign-off after checking both sources and coverage. I can agree to both and withhold implementation permission.
- X102 An authorised instruction to implement one clearly presented pair can supply both decisions. The record distinguishes permission from sign-off and retains the source, scope and both revisions.
- X103 A stage-only instruction covers only that scope. Silence, approval of one document or an ambiguous instruction leaves agreement on the pair pending.
- X104 A material change to outcome, scope, risk or verification shows its effects and reopens agreement on the affected pair. Earlier approval stays in history. Unaffected authorised work and wording-only corrections can proceed.

### Demand independent checks and verify repairs (ADV-01–05, TDD-01–03)

- X105 A separate testing subagent authors new and revised behaviour, integration and system checks, including data, expectations and assertions or manual procedures. Anyone who wrote production code on the exercised path is ineligible.
- X106 Before seeing the solution, developer reasoning or proposed tests, the testing author derives a plausible failure, a revealing observation and an unaffected control from the requirement and observable contract.
- X107 The author reconciles cases with user examples before agreement and asks the owner to resolve ambiguous outcomes. An independent specification author can also author tests while eligible.
- X108 A stable unit responsibility gets independent checks. For an incidental internal detail, I can see why local checks suffice and where independent coverage proves the enclosing behaviour.
- X109 I can inspect who designed each check, its behaviour revision, prior exposure and code contributions separately from who ran or reviewed it and its result. Missing or uncertain independence leaves affected coverage open.
- X110 Before changing behaviour I can see the relevant independent check fail for the intended reason. A setup failure proves no defect. An existing pass prompts inspection of the behaviour and the check.
- X111 I can see the same check run after the smallest effective repair and after design improvements. A plausible wrong result must be caught and unaffected behaviour preserved.
- X112 Original checks and failures remain available. The implementer repairs the application. An eligible author explains any test corrections. Changing roles requires a fresh independence check.
- X113 A skipped example or relaxed expectation cannot settle a defect. A proposed change to the promise returns to the owner.
- X114 For preservation work I can compare observations from the same checks before and after the edit. Effects automation cannot observe stay open with repeatable instructions, expected results and a person responsible.

### Choose the project's design principles (DES-01–06, DES-09–12)

- X115 I can see one governing design module and revision per project in Manager and either client. SOLID remains the initial choice for new and existing projects. Opening a project changes nothing.
- X116 I can inspect each versioned module's uses, limits, design and review guidance, evidence, exceptions, refactoring advice and adoption process, with sound, defective and overly complex examples.
- X117 SOLID examines responsibilities, variation, substitution, consumer needs and dependencies, including the cost of unnecessary abstractions and fragmentation.
- X118 CUPID explains composition, single purpose, predictability, language conventions and domain fit through trade-offs without scoring.
- X119 GRASP explains who has the information and who should create, coordinate or own work, considering coupling, cohesion, polymorphism, fabrication, indirection and protection against variation.
- X120 Simple Design examines passing tests, clear intent, duplicate knowledge and removable structure.
- X121 I can see the Functional Design trial's evidence for immutable inputs, pure decisions, composition, explicit errors and separate external effects, including any scope still unmet.
- X122 The choice governs design, plans, execution, review, refactoring and correction, including direct specialist requests. Simplicity, avoiding speculative work and duplicated knowledge, architecture commitments, integrity, recovery, security, verification, documentation and independent review remain binding. Style alone cannot block release.
- X123 Every module must satisfy the same versioned criteria. Missing, incomplete, incompatible, ambiguous or changed guidance triggers an explanation and preserves the last valid choice without silent substitution.
- X124 Before switching, I can assess compatibility and inspect unaffected components, worthwhile improvements, significant risks, conflicts, affected decisions, requirements, plans and evidence. Counts show their basis and unexamined areas.
- X125 I can cancel, retain the current choice, explicitly adopt a new one for future work or request a targeted or comprehensive refactoring plan. Neither adoption nor planning rewrites source.
- X126 A stale project, selection, code or guidance invalidates the preview. An interrupted switch leaves a consistent choice or visible recovery instructions. Restoring a compatible earlier choice preserves subsequent code edits.
- X127 I can trace designs, checkpoints and reviews to their module revision and framework release. Changed guidance reopens affected conclusions while preserving history and outstanding defects.

### Compare alternatives without switching (DES-07–08, CMP-01–04)

- X128 I can request a comparison from Manager or a client for a project, subsystem, component or proposal without a plan, defect or intention to switch. I see which callers and consumers are included.
- X129 Praxis compares the active choice with selected alternatives using the same scope, revision, constraints and evidence. It identifies module versions, coverage, inaccessible areas and outdated conclusions.
- X130 I can reuse supported parts of an earlier assessment, see a fresh baseline where possible and identify what cannot be compared. The original assessment survives.
- X131 For each concern I can compare what each approach would keep or change, evidence, costs, agreement, differences and different reasons for reaching the same outcome.
- X132 I can question a particular judgement and see what could improve under the present choice, what would justify a switch and what evidence would change the advice.
- X133 Finishing or cancelling changes no files, settings, plans, approvals or active choice. Advisory findings cannot clear blockers or confer independent acceptance.

### Investigate the consequences of a change (IMP-01–04)

- X134 I can ask a read-only “What if?” question before proposing work. Dismissing it leaves existing decisions, plans and approvals untouched.
- X135 On request and before consequential changes I can trace a rule to the work it requires or an edit to the promises it threatens, including interfaces, downstream readers, tests, guides and releases.
- X136 I can see known, plausible and unknown effects on resource ownership, contention, concurrency, saved state, cancellation, recovery and compatibility, with reasons for each connection.
- X137 For each earlier conclusion I can see what still holds, what now has narrower scope and what observation would settle remaining doubt. Missing links cannot establish success.
- X138 I can follow shared contracts across authorised repositories, inspect version combinations, rollout order and safe failure or rollback, and see unavailable projects. Each project keeps its own rules, plans, checks and release authority.

### Carry out, review and deliver work (ENG-03–06)

- X139 Plan Runner carries out authorised stages under project standards, checks results, reviews affected code, architecture and user interaction, corrects defects and obtains fresh evidence.
- X140 Each prior blocker remains visible across sessions until evidence explains its disposition. Failed corrections stop dependent work while safe independent work continues.
- X141 I can see why a review is Focused or Full, separately from the tests needed. A retry alone cannot expand review. Each verdict identifies the actual proposal, policy and evidence. A simulation cannot supply independent acceptance.
- X142 I can compare the concrete cost of keeping a design with a small repair or restructuring. After authorised work I can check both the intended benefit and preserved behaviour.
- X143 I can obtain updated documentation, a handover, repeatable user checks, a candidate and applicable deployment and recovery instructions. A prepared candidate can still await acceptance or release.
- X144 After separate permission I can check the running version and behaviour in the named environment. Failures show the observed result, recovery owner and next step. Unknown outcomes prevent a success claim or blind retry.
- X145 Production lessons return as proposals for project knowledge and require the appropriate decision before changing the agreement.

### Inspect progress and pick up the next action (PROG-01–05, VIEW-01–04)

- X146 I can refresh progress on demand. Opening, resuming, significant changes and completion claims trigger reassessment. The report identifies the inputs and observation time.
- X147 The machine-readable report, Manager and supported client explanation agree for the same inputs. I can distinguish requirement coverage, pending decisions, stage progress, checks, uncovered examples, findings, documentation, acceptance and release readiness.
- X148 Counts explain their totals and gaps. Failures, skips and unavailable checks remain visible. Empty runs cannot count as success. Optional skips and mandatory obligations stay distinct.
- X149 I can see whether references, dependencies, revisions, checks and results match, what needs human judgement and why work is blocked, who can resolve it and the next safe action.
- X150 Stale, contradictory, unreadable or incomplete evidence is flagged. Earlier observations remain historical. Lost evidence cannot silently sustain a current pass.
- X151 Inspecting progress on an unfamiliar checkout runs no scripts, tests, network calls or deployments. I can inspect the project's test and release conditions before authorising work.
- X152 In Manager I can follow a requirement or blocker to decisions, impact, plans, responsible stages, checks and acceptance, return to my selection and still manage frameworks.
- X153 I can compare old and new wording, reasons, open questions and effects. With authority I can correct, confirm or reject through the same process as the client. Reading alone accepts nothing. Concurrent edits force fresh comparison.
- X154 I can use essential actions by keyboard and read status and next steps at supported scales without relying on colour. Long operations show progress and cancellation. Late results cannot replace a different selection.
- X155 I can inspect or copy a focused request for a missing observation or decision, take it to my chosen client and refresh the same project on return. Previewing a request runs nothing. Conversation stays in the client.

### Keep control across upgrades, copies and interruptions (SAFE-01–04, DEC-04)

- X156 I can adopt new capabilities deliberately while preserving existing installations, local rules, selected skills, managed file ownership, rollback and recovery. The application version, framework release and development pin stay independent.
- X157 I can reopen human-readable project knowledge from a copy without Manager or chat access. Private notes stay separate. Framework replacement and removal preserve project knowledge. Older readers stop safely on unsupported content.
- X158 A changed target, branch, concurrent edit or interrupted write leaves a consistent revision or a visible recovery state. I can see what persisted and how to resume without losing later edits or blocking unrelated projects.
- X159 I can use project guidance across Codex and Claude Code without adding build or runtime dependencies to my application. Missing client facilities are disclosed and ordinary planning remains available.
- X160 Processing stays within authorised locations, reuses existing records and identifies missing coverage. I can cancel a large refresh and reopen without duplicating work, exposing private material or accepting stale results.
