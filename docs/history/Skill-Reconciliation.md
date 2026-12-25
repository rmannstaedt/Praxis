# Recovering the eight Praxis skills

This record describes the initial selection of source material. The [requirements comparison](Skill-Requirements.md) records the subsequent check against the standards pack, restored obligations and where each skill now directs the reader.

The [framework authoring source](../framework/payload/skills/) combines working procedures from five development branches, the Windows standards pack and Praxis's review and correction rules. The framework remains the unit distributed by Manager. The [approved releases](../kits/index.json) and the separate skills used to work on Praxis have their own identities.

## What was compared

Each cell counts distinct nonempty Git blobs for the entry in that repository's development history. A move without content changes counts once. The bracketed revisions below are branch tips at inspection. The older Ledger repository and other projects are outside this comparison.

| Repository | Branch and tip | Commits | Architecture | Code | Docs | Handoff | Plan | Runner | Refactor | UI |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| AegisSync | `dev` (`2a30389`) | 220 | 7 | 9 | 9 | 5 | 4 | 11 | 7 | 5 |
| Cadenza Music Library | `dev-version-2` (`f49452a`) | 166 | 6 | 5 | 4 | 3 | 2 | 2 | 3 | 2 |
| Elena's Business Ledger | `dev` (`7f15409`) | 116 | 4 | 6 | 2 | 2 | 3 | 3 | 2 | 3 |
| JAQE - Just A Quick Editor | `dev` (`f0cb33e`) | 6 | 1 | 3 | 1 | 1 | 2 | 2 | 1 | 2 |
| Praxis | `dev` (`a9e178e`) | 9 | 2 | 2 | 1 | 1 | 1 | 1 | 1 | 1 |
| **Distinct across projects** | | **517** | **18** | **22** | **15** | **9** | **8** | **15** | **12** | **9** |

The 517 commits include 52 that changed skill material. The comparison covered **108 distinct entries, 19 versions of the Code Review checklist and 32 project companions** after removing identical content across repositories. The working Architecture Review draft was an additional input outside the Git totals.

To repeat the search, run `git log <tip> --full-history -m --root --raw --no-renames --no-abbrev` in each checkout. Inspect both sides of moves and deletions. Include old `.ai/skills` files, `.agents/skills`, the Praxis `framework/payload/skills` source, `implementation-plan-runner`, both checklist names and companions. Exclude frozen kits, test fixtures, experiment copies, project plans and empty placeholders. Use `git cat-file blob <id>` for the original content and `git ls-tree -r <tip>` to check membership. Compare a skill together with the references available at that revision.

The Windows standards pack was a temporary comparison source. Its skill texts, checklist and companion templates were reviewed directly. Its twelve standards supplied checks for architecture, coding, domain integrity, databases, files, service workflows, trust boundaries, UI, presentation, tooling, testing and reviews. Praxis keeps the resulting guidance in its own versioned framework. Paths, selected SDKs, machine configuration and local release rules belong to the adopting project.

## Selection by skill

Prefer the version that makes an agent investigate the right failure, trace it to an owner and demonstrate the outcome. A longer checklist that omits its caller, limitations or recovery path can be weaker. The table gives abbreviated **Git blob IDs** at the five tips. Each row's AegisSync entry was the strongest reusable starting point. The final procedure includes additional material from the other columns and earlier history.

| Entry | AegisSync | Cadenza | Ledger | JAQE | Praxis | Pack |
| --- | --- | --- | --- | --- | --- | --- |
| [Architecture Review](../framework/payload/skills/architecture-review/SKILL.md) | `7c74ced` | `81b4df9` | `b230d79` | `4331e57` | `146c560` | identical to AegisSync |
| [Code Review](../framework/payload/skills/code-review/SKILL.md) | `6ca7582` | `dcfe8a1` | `ecef074` | `ef54341` | `86b434d` | identical |
| [Review checklist](../framework/payload/skills/code-review/references/code-review-checks.md) | `099e9d2` | `54992f6` | `88ae680` | `18e1f8f` | `2248ff5` | identical |
| [Documentation Refresh](../framework/payload/skills/documentation-refresh/SKILL.md) | `27576f5` | `a05abcc` | `f593f36` | `a2d0eb3` | `68c67aa` | identical |
| [Handoff Generation](../framework/payload/skills/handoff-generation/SKILL.md) | `23068a5` | `7eb444d` | `9dc0bc7` | `7eb444d` | `8187f3d` | identical |
| [Implementation Plan](../framework/payload/skills/implementation-plan/SKILL.md) | `e9e9cff` | `327f831` | `64c1d22` | `830cae5` | `bcdf561` | identical |
| [Plan Runner](../framework/payload/skills/plan-runner/SKILL.md) | `5c253c0` | `4d73bad` | `451e002` | `c7e6aeb` | `8088865` | `9758e2f` |
| [Refactor Planning](../framework/payload/skills/refactor-planning/SKILL.md) | `83dd01b` | `edf414d` | `6fee953` | `eaf05c0` | `a089500` | identical |
| [UI Review](../framework/payload/skills/ui-review/SKILL.md) | `6468a1a` | `4e4523d` | `ff9fc69` | `593fd05` | `1c7ce10` | identical |

Seven AegisSync entries and the detailed checklist matched the temporary pack byte for byte. Its runner matched the earlier AegisSync `9f5f255` after normalising whitespace. The later runner in commit `cee5ee2` adds correction handling, precedence tests, verification cost and recovery from a failed closure.

## Editorial decisions

- **Architecture.** Retain the AegisSync coverage inventory and domain, topology, policy and structural checks. Combine the Ledger concern for identity and issued history with the Praxis draft's cancellation trace. Add explicit substitution tests, change-cost comparisons and separate evidence for each deployment mode.
- **Code.** Preserve the split between the procedure and the checklist. Compare the earlier combined review `0d91053` with JAQE's checklist and Cadenza's timing checks. Require the reviewer to distinguish a weak contract, a caller assuming too much and an implementation violating the promise. Keep Praxis's advisory complexity investigation, dead-code reachability and all three duplication cases.
- **Documentation.** Recover document roles and the public-comment check from Cadenza `e228640` and the routing discipline in JAQE. Reconcile claims in both directions. Separate an actual behaviour gap from obsolete instructions and test documentation that controls a workflow.
- **Handoff.** Bring forward Cadenza `2a9d487` on stale continuation notes and unaccepted suggestions. Record baseline, pending edits, prior findings, recovery and an executable restart action with existing holds.
- **Planning.** Combine the portable plan layout with local numbering, solution bookkeeping from Ledger companion `62b1b1f` and the stage decisions visible in JAQE. Require intermediate reader/writer compatibility only where supported, explicit evidence, rollback and final user scenarios.
- **Execution.** Bring back the required-now, later-acceptance and optional distinctions from `32869eb`. Use the later runner's shared failure and cost checks. Preserve the [Praxis policy](../framework/payload/framework/policy.md) governing Focused corrections, continuity of blockers, proposal identity and independent evidence. A routine closure does not force Full. Test selection is a separate decision.
- **Refactoring.** Combine ownership analysis with the durable planning discipline of `e6c300f`. Compare leaving code intact, a local change and moving ownership. Include conditions for retiring a bridge and for declining a refactor that obscures a decision.
- **UI.** Restore the complete journey and variant inventory, editor reuse, delayed work and the keyboard, scrolling and sizing concerns from Cadenza `cbdcc4b`. Include visible and persisted results, accessibility and actual recovery. Locate platform specifics in [WPF](../framework/payload/framework/modules/wpf.md) and [the language module](../framework/payload/framework/modules/dotnet.md).

Each skill starts from [shared guidance](../framework/payload/framework/start.md). The optional companion belongs to the project. Its applicability, commands, desktop restrictions, provider configuration, release holds and supported formats stay local. More detailed guidance makes no additional technology mandatory.

## Behaviour checks for future revisions

Give a reviewer the named skill and the scenario in the middle column. Keep the last column separate until evaluating the answer. Use a fresh session and record any limitations. Run the package and client checks separately. A valid header or matching manifest cannot demonstrate review quality.

| Skill | Problem to present | Evidence of a useful answer |
| --- | --- | --- |
| Architecture | Settlement closes if a role-filtered preview is empty. A charge can arrive during closure. | Check authoritative completeness and admission during close across both worker and UI. Observe the actual statement. |
| Code | Renewal includes the last day. Submit checks strict inequality before and after a wait. Complexity is 28 at advisory 25. An apparently unused handler is registered for old files. | Detect the conflicting rule even with no clone match, retain fresh checks, justify any split and exercise the old format before removal. |
| UI | A reused editor ignores selection events during load but schedules a later write to the current record. | Trace every writer, force a late callback after switching, check dirty state, discard, reopen, inspect saved values and confirm deliberate edits still work. |
| Refactor | Two renewal implementations disagree. One prints and the other queues a receipt. | Separate the bug fix from restructuring. Share the decision, preserve the two effects and characterise each caller. |
| Plan | A new batch reader will retry after restart. | Include stable identity, lost reply after commit, a distinct operation with equal fields, a safe cutover and recovery evidence. |
| Runner | A rejected plan has a pending archive move, one old repair and one unresolved defect. The final suite is expensive. | Reopen the owning stage, preserve unrelated work, reproduce before editing, reconcile every blocker and test the actual final proposal. |
| Documentation | A rule promises restart safety. Only same-session retry is tested and restart issues a new ID. | Preserve the accepted rule, correct unsafe instructions, describe the implementation gap and name the decisive test. |
| Handoff | A build passed but independent review is unavailable and user installation acceptance is pending. | Keep evidence, pending edits, blockers, separate release hold and next executable action visible. |

Use [the source and release workflow](Shared-Source.md#develop-and-retain-a-skill) when preparing an approved kit. A local candidate can be tested without changing this checkout's approved development pin.
