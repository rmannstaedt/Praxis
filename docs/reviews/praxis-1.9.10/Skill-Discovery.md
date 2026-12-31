# What Codex and Claude Code can discover

**31 December 2026 · Windows · Evidence for [Plan 011](../../plans/011-praxis-1.9.10.md) · Manager 1.9.9 · framework 1.7.6**

A user can select any supported folder, including an empty one. The client can only list a local skill once it has an entry to discover. To predict an overlap, specify the client, the working directory, its effective settings, the time in the session and the files each installation supplies. A project may also install standards with zero selected skills.

[Reproduced defect](#reproduced-defect) · [Codex](#codex) · [Inventory results](#inventory-results) · [Claude Code](#claude-code) · [Consequences for Praxis](#consequences-for-praxis) · [Remaining checks](#remaining-checks)

## Reproduced defect

Two disposable folders started with identical valid Markdown at `.agents/skills/other/SKILL.md`. Its YAML declared `name: plan-runner`. In the second fixture only, initialise an empty Git repository **inside `other`**. Start Codex from the outer folder in each case.

1. Codex CLI 0.107.0 listed the enabled `plan-runner` from `other` in both folders.
2. With the original files present, call `Manager.PlanSkills` for `codex` and `plan-runner`. The 1.9.9 engine proposed archiving the original and adding the managed entry in the first case. In the second it returned `CanApply = true` with no issue, proposed the new entry and omitted the existing skill from the changes.
3. Independently of Manager, simulate just the second entry in each disposable tree with a second valid `plan-runner` at `.agents/skills/plan-runner/SKILL.md`. Both inventories listed **two** enabled entries with distinct paths. Remove the simulation before preview. Neither preview was applied. All four fixture files, including Git metadata, matched before and after the paired previews.

The [adoption scan](../../../src/Praxis.Engine/Installation/LegacySkills.cs#L21) avoids taking ownership across a checkout. The [route scan](../../../src/Praxis.Engine/Integration/IntegrationRoutes.cs#L100) can also skip that subtree for Codex. The first precaution protects files. The second loses information needed to prevent competing activations. Preserve the existing skill and show the conflict or an explicit inspection gap before allowing a second copy. A successful preview alone does not demonstrate a completed installation.

## Codex

**Documented rules.** [OpenAI's skill guide](https://developers.openai.com/codex/skills/) describes project entries in `.agents/skills/<folder>/SKILL.md` along the working directory's ancestor chain through the project root. Other scopes include user, system and administrator skills. Two definitions sharing a name can both appear. Linked skill directories may be followed. A valid entry needs a name and description. Inventory, enabled status, picker visibility, invocation and successful use of referenced files are distinct observations.

**Root selection.** The [configuration guide](https://developers.openai.com/codex/config-advanced/) gives `.git` as the default marker. The loader chooses the nearest matching directory, including the starting directory. A custom `project_root_markers` list replaces the defaults. An empty list or no match limits the `.agents/skills` ancestor search to the working directory. Root selection uses non-project configuration layers. A local `.codex/config.toml` alone cannot establish the effective marker list. A Git file and a Git directory can both mark a boundary. This lookup does not need to resolve the current branch.

**Two different walks.** Starting at the parent does not cause a general search of child projects. Within a selected skills directory the 0.107.0 loader does descend through ordinary folders, skips dot-prefixed entries, follows directory symlinks with limits and deduplicates by path. A Git marker *inside* that tree does not stop that walk. The tested version also loads `.codex/skills` from project configuration layers. Keep this compatibility route separate from the documented `.agents/skills` destination. Never infer visibility from the mere presence of an old adoption source.

**Implementation evidence.** See the [0.107.0 loader](https://github.com/openai/codex/blob/rust-v0.107.0/codex-rs/core/src/skills/loader.rs#L168-L484), its [default markers](https://github.com/openai/codex/blob/rust-v0.107.0/codex-rs/core/src/config_loader/mod.rs#L563-L568), and a separate upstream snapshot [cfbdbdc](https://github.com/openai/codex/blob/cfbdbdcc4a6308425c91e70d30fca332f1bdd530/codex-rs/ext/skills/src/host_roots.rs#L193-L269). That snapshot [distinguishes an unreadable marker from absence](https://github.com/openai/codex/blob/cfbdbdcc4a6308425c91e70d30fca332f1bdd530/codex-rs/ext/skills/src/host_roots.rs#L390-L449). Its [tests](https://github.com/openai/codex/blob/cfbdbdcc4a6308425c91e70d30fca332f1bdd530/codex-rs/ext/skills/src/host_roots_tests.rs#L525-L552) exercise no matching marker and [project-layer skills](https://github.com/openai/codex/blob/cfbdbdcc4a6308425c91e70d30fca332f1bdd530/codex-rs/ext/skills/src/host_roots_tests.rs#L859-L895). Source inspection does not identify the version embedded in a desktop build.

**Instructions.** [AGENTS.md discovery](https://developers.openai.com/codex/guides/agents-md/) builds a chain from the root down to the working directory after global guidance. At each level an override has priority over the ordinary file, then configured alternatives. Empty files and a combined size limit matter. Seeing a skill says nothing about whether the client's instruction chain contains a particular Praxis section. A local conflict policy concerning an override needs its own justification.

## Inventory results

**Method.** 31 fresh local `codex app-server` inventories using Windows Codex CLI 0.107.0, Git 2.54.0.windows.1 and a temporary in-memory C# harness. Each used a disposable home and working tree, an allowlist of environment variables, no account, no prompt and no project commands. Each run checked its returned working directory and requested [`skills/list` with `forceReload`](https://developers.openai.com/codex/app-server/). We retained all fixture paths, including ancestors, with their declared names and enabled flags. The lists below exclude bundled and other non-fixture entries. All 31 returned zero inventory errors. All listed fixture entries were enabled. Snapshots of non-Git fixture files matched around the probes.

The engine comparisons used the existing Release DLL reporting `1.9.9+15697e7` and its embedded kit 1.7.6, with a disposable history profile. Engine, kit, framework and version inputs had no Git diff from that revision at `1b7af00`. Initial harness attempts needed the correct string argument type and the existing YamlDotNet assembly. Only results from successful initialisation are reported. This was a targeted experiment, without rebuilding Praxis or running the application test suite.

### Ordinary layouts, 11 inventories

Use a non-Git temporary parent with no enclosing marker. Give `plain` and `repo` the same tree. In each, place `px-root` and `px-shared` at the top, `px-app` and a second `px-shared` in `app`, and `px-other` in `other`. Each skill resides under the corresponding `.agents/skills`. Add `pom.xml`, `package.json`, `Example.slnx` and a file named `.boundary` to `app`. Initialise Git in `repo` and separately in `repo/inner`. Put `px-inner` in the latter. An empty `src` under a folder has no entries of its own.

- `empty` returned no fixture skills.
- `plain` and `repo` each returned only their two top entries.
- `plain/app` returned its two entries. `plain/app/src` returned none.
- `repo/app` and `repo/app/src` each returned four entries, including both paths for `px-shared`.
- `repo/other` returned its own entry and the two top entries. The sibling's skills were absent.
- `repo/inner` and `repo/inner/src` each returned only `px-inner`.
- A separate `routes` root returned `px-agent` from `.agents/skills`, `px-legacy` from `.codex/skills` and `px-deep` from `.agents/skills/group/renamed` even with Git initialised in `group`. Equivalent entries under `.claude/skills`, `.ai/skills`, `.github/skills` and `skills` did not appear.

### Changed configuration, four inventories

Set the marker list only in the disposable Codex home. With `[]`, `repo/app` returned only its two local entries and `repo/app/src` returned none. With `[".boundary", ".git"]`, both `repo/app/src` and `plain/app/src` returned only the two entries from their respective `app` folders.

### Compatibility and controls, 12 inventories

- A Git root and its child each contained one `.agents/skills` and one `.codex/skills` entry. Starting in the child and one level below it returned all four each time.
- A second child initialised with `git init --separate-git-dir` had a `.git` file. Starting there or one level below returned only its own entry. The 1.9.9 preview expected a registered linked worktree and refused this arrangement. This was a separate Git directory, **not** a linked-worktree test.
- A repository initialised with `git init --ref-format=reftable` returned its own skill from the root and a child. Engine preview reported unsupported reference storage.
- A skills tree returned its direct entry, a deeply nested entry and an aliased `plan-runner` in a nested checkout. An entry in a dot-prefixed folder did not appear.
- An empty child with `AGENTS.override.md` returned the two ancestral skills. Praxis refused activation due to its override policy. This is a separate instruction check.
- With defaults, the directory below a child containing `.boundary` saw the child's own entry and both parent entries. With `[".boundary"]` it saw only the child's entry. In the first child, which lacked that marker, the same setting yielded just its two local entries. With `[]` its empty grandchild returned none.

### Matched pair, four inventories

The [reproduced defect](#reproduced-defect) used two starting layouts and two simulated destinations. Each original returned one `plan-runner`. Each simulation returned two. Directory names and declared identities were recorded separately.

## Claude Code

**Documented rules.** [Anthropic's skill reference](https://code.claude.com/docs/en/skills) describes project skills at `.claude/skills/<folder>/SKILL.md`. A session starting in a package loads skills from that directory and its parents through the repository root. Beginning above the package initially omits its nested skills. A read or edit in the package can then load them for the rest of the session. With sandboxing on, that automatic nested load is suppressed, including until restart after turning it off. A session moved with `/cd` can acquire new skills from 2.1.246. Explicitly added directories can also contribute entries. These are separate observations from a fresh launch.

**Names.** Current documentation allows both root and nested definitions. The root can retain the ordinary command while a relative directory prefix distinguishes the nested one. Record the unqualified and qualified forms, folder name and frontmatter name. Personal and enterprise definitions can take precedence over project ones. A skill can supersede an older `.claude/commands` entry. Visibility in a menu also depends on invocation flags, path conditions, policy and the enabled setting sources. Symlinked directories may be discovered without conveying write authority to Praxis.

**Worktrees.** The upward walk ends at the worktree root. [Worktree sharing](https://code.claude.com/docs/en/worktrees) documents a fallback from 2.1.277 when the worktree lacks a root `.claude/skills` directory. The main checkout's skills can then appear. With its own directory, the worktree supplies its copy. Test missing, empty and populated separately. A temporary assessment skill or a leftover empty directory may change visibility. Never change another checkout to resolve this.

**Instructions.** [Claude Code memory and rules](https://code.claude.com/docs/en/memory) describes parent `CLAUDE.md` and `CLAUDE.local.md` files up the directory chain, excluding the filesystem root when checking parents, plus imports and on-demand child guidance. Unconditional project rules normally load at startup, child rules can load later, and path conditions, exclusions and settings affect the result. Test `.claude/rules/praxis.md` independently of the slash command inventory. Additional directories can provide skills without automatically providing all their instructions.

**Version limits.** At the initial investigation no Claude Code CLI was available. [Plan 004](../../../.agents/implementation-plans/active/004-praxis-manager.md#L380) records Codex 0.107.0 and Claude Code 2.1.143 in earlier adoption and move trials. Those results predate several documented features. After Ruben installed the CLI, the following startup checks confirmed specific behaviours on 2.1.358. Do not extrapolate to other versions, all settings or all phases of an interactive session.

### Observed startup inventory (Claude Code 2.1.358)

**Method.** 17 fresh inventories on Windows on 31 December 2026 using the standalone per-user Claude Code CLI 2.1.358. Each had a disposable working directory and home, project-only setting sources, an empty tools list, strict MCP configuration, no session persistence, nonessential traffic disabled and an unreachable loopback model endpoint. Send only the stream-JSON `initialize` control request, not a model or work prompt. All 17 returned successful command inventories, exit code zero and no unexpected user, assistant or result messages. The inventory supplied names, descriptions, source labels and aliases, not physical paths; unique synthetic descriptions distinguished definitions. All 23 expected non-Git project files matched their intended final contents, with no unexpected or missing files. This is a final fixture comparison, not a snapshot of every launch. No real project installation, desktop launch, account configuration change or Praxis build was involved.

**Ordinary layouts (11 inventories).** Use matching `plain` (no Git) and `repo` (Git) trees with parent skills `px-top` and `px-shared`, and `app` child skills `px-child` and a distinct `px-shared`. Add a `repo/other` sibling and an independent `repo/inner` Git repository, each with its own skill.

- An empty working directory listed no commands from the fixtures.
- Starting in `plain` or `repo` listed only the two parent entries, not the child entries.
- Starting in `plain/app`, `plain/app/src`, `repo/app` or `repo/app/src` listed `px-top` from the parent, `px-child` and a single `px-shared` from the child. In particular, Claude inherited the parent skill without Git. The child's shared name won in the startup command listing; no second or qualified command for the parent's shared name appeared there.
- `repo/other` listed `px-sibling` and both parent entries, not the `app` entries.
- `repo/inner` and `repo/inner/src` listed only `px-inner` in the nested repository.
- After adding `px-fresh` to `repo/app`, a fresh session there listed the new entry alongside the previous three.

**Routes and extra directories (two inventories).** A separate tree listed `px-skill` from `.claude/skills`, `px-command` from `.claude/commands`, `px-both` from the skill rather than the command with that name, and `px-declared` from a folder named `px-alias-folder`, with the latter exposed as an alias. `.claude/skills/group/px-deep/SKILL.md` and `.agents/skills/px-codex/SKILL.md` did not appear. Adding another directory explicitly with `--add-dir` contributed its `px-extra` skill to the same four entries.

**Linked worktree (four inventories).** Create a genuine linked worktree of a disposable Git repository, with the main checkout's untracked `.claude/skills/px-main/SKILL.md` present. The main worktree listed `px-main`. Starting in the linked worktree with no `.claude/skills` listed `px-main` too. Creating an empty `.claude/skills` there suppressed the fallback. Populating that directory with `px-own` listed only that skill.

**Limits of the observation.** The startup command inventory does not establish every model-visible skill, lazy loading, menu, invocation, enabled state, instructions or subsequent `/cd` behaviour. In particular, the observed single shared command is not evidence that two same-name commands were simultaneously ambiguous. A shadowed managed skill may still represent a concrete routing conflict if demonstrated. Keep the documented relative-qualified nested behaviour and later-loading checks distinct from this evidence. Use Claude sparingly; reuse these results rather than rerunning the whole matrix for each install or handover.

## Consequences for Praxis

- **Root choice.** `Add project` is an explicit choice. A Maven file, Git marker or JavaScript package can help suggest a location. A Java project with only `pom.xml` lacks a Java-specific scan hint in [1.9.9](../../../src/Praxis.Engine/Projects/Projects.cs#L50-L54). It remains selectable. A skill directory need not exist before the first installation.
- **Where Git matters.** Under default Codex settings the distinction between an ordinary Git parent and an unmarked tree often predicts the right result. Claude 2.1.358 inherited skills even without Git in the tested layout, while the nested Git repository excluded the outer entries. A client rule can legitimately use Git. A single repository-wide prohibition cannot represent every client and configuration. Git is not a condition of project eligibility.
- **A conflict requires a reason.** Multiple same-named definitions can be valid client behaviour. Praxis must decide whether its own managed routing would become ambiguous. A shared client name, a contradictory rule, an imported link to a retiring file, a shared physical target and an active recovery reservation have different remedies. Different tools alone prove neither safety nor conflict. [The generated Claude rule](../../../src/Praxis.Engine/Integration/AdapterLayout.cs#L9-L25) also references project guidance and shared files.
- **Prediction has limits.** A scan sees files at a particular time. Effective user settings, external worktrees, policies, plugins, additional directories and future file reads may be outside its scope. State assumptions explicitly. Never silently search a user's home, enumerate arbitrary parents, run a client during normal Manager use or equate an unreadable directory with absence.
- **Recovery has separate evidence.** The 1.9.9 reader recognises ordinary Git reference files and specific worktree registrations. A successful inventory cannot make an unsupported journal or revision safe. Plan 011 D4 removes Git-dependent transaction identity while preserving backwards compatibility and actual history safety. Do not confuse an unsupported Git layout with an unsafe Praxis journal.

## Remaining checks

Use the [standing permission](../../Verification.md#routine-isolated-checks) and extend the [existing isolated test](../../../tests/Praxis.Tests/Installation/ClientIntegrationVerification.cs) during authorised implementation. No work prompt is needed for startup inventories.

1. Accept an explicit working directory inside a disposable tree. Record version, effective fixture settings, mode, relative paths or source labels, names, multiplicity, enabled status and errors. Keep fixture evidence outside the selected child. The current Codex filter drops paths outside `Project`. Claude currently filters to expected bare names, so keep qualified and control names as well. If the interface omits provenance, use unique names and repeat with one source absent. Record any residual ambiguity.
2. The 31 Codex and 17 Claude startup inventories above are now recorded. Reuse matching evidence. The [standalone C# utility](../../Verification.md#standalone-startup-inventory) subsequently tested Codex 0.107.0 in a genuine linked worktree without its own `.agents/skills`; no fixture entries appeared, despite `px-main` in the main worktree. Its `git-child` control returned the four expected enabled entries including both `px-shared` paths. Claude 2.1.358 `plain-child` returned the three expected commands, including the child's `px-shared` and inherited parent entry. These three invocations completed and cleaned up their isolated fixtures under `D:\workspace`. During authorised implementation extend the independent client fixtures and preserve the combined lifecycle case. Retain the ordinary, markerless, nested Git, sibling, same-name, routes, fresh-session and linked-worktree controls; fill remaining relevant gaps (including the other Codex worktree variants) rather than repeating established observations unnecessarily. Keep versions distinct.
3. For Claude's later loading, first collect the parent inventory. Observe it again after reading a file in the child, then after leaving it, then in a fresh session. Compare sandbox on and off in isolated sessions if supported. Use an authorised interactive exercise only where the local inventory interface cannot produce that transition. Do not send a work prompt under inventory authority. Without that observation, label the result as documented and keep runtime confirmation open.
4. Distinguish a missing executable, failed request, partial enumeration, disabled entry, zero entries and a successful result. Check siblings and unrelated files, ensure no changes to real profiles, end only owned processes and clean up disposable fixtures. Keep a redacted record of outcomes in Plan 011. Never turn unobserved cases into a universal discovery guarantee.

## Separate 1.9.9 permissions observation

**Open verification issue for S04.** On the unchanged Release binaries built at `15697e7`, .NET 10.0.16, the same three cases passed and nine failed in each of two runs. The first used a disposable folder under Windows local Temp on C, the second a disposable workspace folder on D. Both ran inside the same Windows sandbox. Each used its own isolated test profiles. No restore or build took place. Run from the checkout root with the prebuilt test assembly for the revision being compared.

```powershell
dotnet test tests/Praxis.Tests -c Release --no-build --no-restore --filter "FullyQualifiedName~MoveIntegrationCannotOverlapManagedRootsInOneGitTree|FullyQualifiedName~MoveIntegrationNestedCodexCannotInheritManagedClaudeParent|FullyQualifiedName~MoveIntegrationNestedRootHonoursAncestorDiscoveryAndStopsAtGit|FullyQualifiedName~NonGitAncestorCannotHideChildHistory|FullyQualifiedName~ReftableIsRefusedInsteadOfAssumingAnUnbornBranch|FullyQualifiedName~AdoptionLeavesNestedRepositoriesAndTheirGuidanceAlone|FullyQualifiedName~AddedGitMarkerCannotHideAPendingTransaction|FullyQualifiedName~DiscoveryStopsAtProjectsAndSkipsDuplicateCheckouts" --logger 'console;verbosity=normal'
```

The reftable refusal, added Git marker during a pending operation, and discovery stop cases passed. The two managed-root orders, four non-Git history cases, inherited discovery, mixed-client nesting and preservation of nested repositories stopped at [`Manager.Park`](../../../src/Praxis.Engine/Installation/Transactions.cs#L286-L296) with `Project file permissions changed`. These lifecycle checks remain incomplete even where earlier preview assertions succeeded.

**Control.** In each disposable location create ordinary project and destination directories plus a [private history directory](../../../src/Praxis.Engine/Installation/HistoryAccess.cs) using the existing engine. A plain file moved from the project retained its access descriptor. For a second example create a staged file in history, move it into the project and apply [`ProjectFileAccess.Apply`](../../../src/Praxis.Engine/Installation/ProjectFileAccess.cs) with the normal new-file inputs. Read its access descriptor immediately before and after a same-volume move. The ordinary destination preserved the descriptor. On moving back into private history, the protected flag disappeared and three explicit rules became inherited. The file contents, trustees, allow/deny types and access masks matched in that control. A difference in inheritance can matter for later access changes.

There were no skills or discovery operations in the control. Earlier [1.9.7](../../../.agents/implementation-plans/active/004-praxis-manager.md#L800) and [documentation](../../../.agents/implementation-plans/active/004-praxis-manager.md#L852) trials describe similar sandbox symptoms that cleared under normal permissions. A separate normal Windows run of these exact cases is needed to distinguish a sandbox effect from a general defect. Do not waive access checks, change user permissions, treat these failures as a client incompatibility or assume they will pass elsewhere. Retain the observation through S04 and continue independent verification.
