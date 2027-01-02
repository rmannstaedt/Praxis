using System.Text.RegularExpressions;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Checks how clients find guidance to prevent hidden or duplicated skills.
internal static partial class IntegrationRoutes
{
    // Add and verify target entries, switch the shared routing section, retire
    // old entries, then publish the lock. Recovery reads this order backwards.
    internal static List<Image> Order(IEnumerable<Image> images) => images.OrderBy(i =>
        i.Path == LockPath ? 3 : i.After == null ? 2 : i.Path == LegacySkills.GuidancePath ? 1 : 0).ToList();

    // Bind unowned project controls to the preview without storing their contents.
    // The managed paths themselves have separate, exact journal images.
    internal static string Inspect(string root,IEnumerable<Image> images,bool managedGuidance,Pin? inventory = null,
        CancellationToken cancellation = default,ICollection<string>? warnings = null,bool restoring = false,
        ICollection<string>? collectConflicts = null,IReadOnlyCollection<string>? acceptedConflicts = null,
        bool preservesGuidance = false)
    {
        cancellation.ThrowIfCancellationRequested();
        var owned = images.Select(i => i.Path).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var marker = inventory == null ? images.Single(i => i.Path == LockPath) : null;
        var before = inventory ?? Pin.Read(marker!.Before);
        var after = inventory ?? Pin.Read(marker!.After);
        // Archived aliases may share a folder name with a personal entry in another client.
        // Derive identities from the managed releases only, never from backup paths.
        IEnumerable<string> Paths(Pin? pin) => pin?.Files.Keys.AsEnumerable() ?? [];
        var names = Paths(before).Union(Paths(after)).Where(p => p.EndsWith("/SKILL.md",StringComparison.Ordinal))
            .Select(p => p.Split('/')[2]).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var codex = before?.ToolIds.Contains(CodingTools.Codex) == true ||
            after?.ToolIds.Contains(CodingTools.Codex) == true;
        var claude = before?.ToolIds.Contains(CodingTools.ClaudeCode) == true ||
            after?.ToolIds.Contains(CodingTools.ClaudeCode) == true;
        // A preview authorises both publication and restoration. Only references
        // valid on both sides are safe to freeze into a managed transition.
        var changing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (before != null && after != null)
        {
            changing.UnionWith(before.Files.Keys);
            changing.SymmetricExceptWith(after.Files.Keys);
        }
        else
        {
            // Adoption may retire original engineering files. Removal must also
            // preserve dependencies on installed material that would disappear.
            // An ordinary first adoption does not break previously absent targets
            // by creating them. Replacements at the same path remain valid targets.
            foreach (var image in images)
            {
                if (image.Path is LockPath or LegacySkills.GuidancePath) continue;
                bool disappearing = image.Before != null && image.After == null;
                bool returningOriginal = before != null && image.Before == null && image.After != null;
                if (disappearing || returningOriginal) changing.Add(image.Path);
            }
        }
        var target = restoring ? before : after;
        // For confirmation retain both-sided dependencies. Actual recovery may safely
        // repair a link by returning its target; reject only files it would remove.
        var linkTargets = restoring && collectConflicts == null
            ? images.Where(image => image.Path is not (LockPath or LegacySkills.GuidancePath) &&
                image.Before == null && image.After != null).Select(image => image.Path).ToHashSet(StringComparer.OrdinalIgnoreCase)
            : changing;
        changing.UnionWith(linkTargets);
        var scope = new Scope(names,codex,claude,changing,root,cancellation,new(StringComparer.Ordinal),target,
            Paths(before).Union(Paths(after)).Any(p => p.StartsWith(".claude/skills/",StringComparison.Ordinal)),collectConflicts,acceptedConflicts)
            { LinkTargets = linkTargets };
        var proofs = new List<string> { InspectDirectory(root,images,owned,scope,managedGuidance,restoring,preservesGuidance,warnings) };
        InspectRelationships(scope,inventory == null,proofs);
        cancellation.ThrowIfCancellationRequested();
        foreach (var warning in scope.Warnings) warnings?.Add(warning);
        return Hash(Encode(new { proofs,warnings = scope.Warnings.ToArray() }));
    }

    private static readonly string[] ClaudeFolders = [".claude/skills",".claude/commands",".claude/rules"];
    private static readonly string[] ClaudeGuidance = ["CLAUDE.md","CLAUDE.local.md",".claude/CLAUDE.md"];

    // The same discovery rules serve inventory, both halves of a move and recovery.
    // In particular, names of unselected modules cannot identify copied Praxis files.
    internal static string? OrphanedClaudeEntry(string root,CancellationToken cancellation = default,ICollection<string>? warnings = null)
    {
        foreach (var path in ClaudeGuidance)
        {
            cancellation.ThrowIfCancellationRequested();
            if (Observe(path) is { } bytes && AdapterLayout.IsGenerated(bytes))
                return path;
        }
        if (!Directory.Exists(Path.Combine(root,".claude"))) return null;
        foreach (var folder in ClaudeFolders)
        foreach (var path in warnings == null ? Entries(root,folder,false,cancellation) : RouteEntries(root,folder,cancellation,warnings))
            if (Observe(path) is { } bytes && AdapterLayout.IsGenerated(bytes)) return path;
        return null;

        byte[]? Observe(string path)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                // A directory with an instruction filename is not a Claude instruction.
                // Resolve first so a linked object is not mistaken for ordinary absence.
                if (Directory.Exists(Resolve(root,path))) return null;
                return ReadCancellable(root,path,cancellation);
            }
            catch (Exception error) when (warnings != null && error is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                warnings.Add($"Cannot inspect client visibility at {Path.Combine(root,path)}: {error.Message}");
                return null;
            }
        }
    }

    internal static IEnumerable<string> Entries(string root,string folder,bool claude,CancellationToken cancellation,
        ICollection<string>? protectedVisibility = null)
    {
        cancellation.ThrowIfCancellationRequested();
        var location = Resolve(root,folder);
        if (!Directory.Exists(location)) yield break;
        var pending = new Stack<DirectoryInfo>();
        pending.Push(new(location));
        while (pending.TryPop(out var directory))
        {
            cancellation.ThrowIfCancellationRequested();
            if (Projects.HasGitMarker(directory.FullName))
            {
                if (protectedVisibility != null)
                {
                    // Codex descends its own skill tree even through a nested Git marker.
                    // Observe the immediate declared entry without enumerating the protected checkout.
                    var entry = Path.Combine(directory.FullName,"SKILL.md");
                    if (File.Exists(entry)) yield return Path.GetRelativePath(root,entry).Replace('\\','/');
                    protectedVisibility.Add($"Codex may discover additional entries in the protected skill directory {directory.FullName}; its contents were not traversed.");
                    continue;
                }
                Require(!claude,$"Cannot verify nested skill repository {folder}.");
                continue;
            }
            foreach (var item in directory.EnumerateFileSystemInfos())
            {
                cancellation.ThrowIfCancellationRequested();
                var path = Path.GetRelativePath(root,item.FullName).Replace('\\','/');
                Require(!item.Attributes.HasFlag(FileAttributes.ReparsePoint),$"Cannot verify linked entry {path}.");
                if (item is DirectoryInfo subdirectory)
                {
                    pending.Push(subdirectory);
                    continue;
                }
                if (!item.Extension.Equals(".md",StringComparison.OrdinalIgnoreCase)) continue;
                if (folder is ".claude/rules" or ".claude/commands" || path.LastIndexOf('/') == folder.Length ||
                    item.Name.Equals("SKILL.md",StringComparison.OrdinalIgnoreCase) || LegacySkills.IsProjectCompanion(path))
                    yield return path;
            }
        }
        cancellation.ThrowIfCancellationRequested();
    }

    // Extract direct Markdown destinations, definitions and @ imports. Keep
    // balanced parentheses and escaped punctuation inside a bare destination.
    // These are names to compare only. Never open a referenced document.
    private static IEnumerable<(int Start,int End,bool Import)> Destinations(string text,CancellationToken cancellation)
    {
        // Match only the opening markers. Whitespace between a definition
        // and its target can also introduce a separate @ import, and the (
        // of a Markdown link can begin a parenthesised import.
        foreach (Match match in Regex.Matches(text,@"\][(:]|@",RegexOptions.NonBacktracking))
        {
            cancellation.ThrowIfCancellationRequested();
            int start = match.Index + match.Length;
            bool import = text[match.Index] == '@';
            if (import)
            {
                if (match.Index > 0 && text[match.Index-1] != '(' && !char.IsWhiteSpace(text[match.Index-1]))
                    continue;
            }
            else
            {
                while (start < text.Length && (char.IsWhiteSpace(text[start]) || text[start] == '>')) start++;
            }
            if (start == text.Length) continue;
            char quote = text[start] switch
            {
                '<' => '>',
                '"' => '"',
                '\'' when import => '\'',
                _ => '\0'
            };
            if (quote != '\0') start++;
            int depth = 0, end = start;
            for (; end < text.Length; end++)
            {
                if (end % 4096 == 0) cancellation.ThrowIfCancellationRequested();
                char c = text[end];
                if (c is '\r' or '\n') break;
                if (c == '\\' && end+1 < text.Length && text[end+1] is '(' or ')' or ' ' or '<' or '>')
                {
                    end++;
                    continue;
                }
                if (quote != '\0')
                {
                    if (c == quote) break;
                    continue;
                }
                if (char.IsWhiteSpace(c) || c is '>' or '"') break;
                if (c == '(') depth++;
                if (c == ')' && depth-- == 0) break;
            }
            if (end > start) yield return (start,end,import);
        }
    }

    // Decode escapes and character references once, in source order. In
    // particular, an escaped ampersand cannot start a second reference.
    // WebUtility covers numeric and older HTML names. Handle common Markdown
    // path punctuation explicitly and stop on undecidable local names.
    private static string MarkdownName(string raw,string guidance,bool changing,bool literalHash = false,ICollection<string>? warnings = null)
    {
        if (Uri.TryCreate(raw,UriKind.Absolute,out var uri) && !uri.IsFile) return raw;
        const string token = @"\\([!-/:-@\[-`{-~ ])|&(?:#[xX][0-9a-fA-F]+|#[0-9]+|[a-zA-Z][a-zA-Z0-9]*);";
        return Regex.Replace(raw,token,match =>
        {
            string value = match.Value;
            string decoded = value[0] == '\\' ? value[1..] : value switch
            {
                "&lpar;" => "(", "&rpar;" => ")", "&sol;" => "/", "&bsol;" => "\\",
                "&period;" => ".", "&num;" => "#", "&quest;" => "?", "&percnt;" => "%", "&colon;" => ":",
                "&lowbar;" => "_", "&commat;" => "@", "&plus;" => "+", "&equals;" => "=",
                _ => System.Net.WebUtility.HtmlDecode(value)
            };
            if (changing && decoded == value)
            {
                var message = $"Reconcile the link in {guidance}. Replace {value} in the local path with literal or percent-encoded text.";
                if (warnings == null) throw new InvalidDataException(message);
                warnings.Add(message);
            }
            return literalHash && decoded == "#" ? "%23" : decoded;
        },RegexOptions.NonBacktracking);
    }

    private static IEnumerable<string> LocalNames(string raw,string guidance,bool changing,bool import,ICollection<string>? warnings = null)
    {
        // Check the literal Windows path as well as the Markdown spelling.
        // A backslash can introduce escaped punctuation or separate folders.
        var decoded = MarkdownName(raw,guidance,changing,warnings:warnings);
        // Markdown decodes entities before interpreting a URI fragment. Also
        // check the filename interpretation for paths containing a literal #.
        var literal = decoded != raw && decoded.Contains('#')
            ? MarkdownName(raw,guidance,changing,literalHash:true,warnings:warnings) : decoded;
        foreach (var spelling in new[]{raw,decoded,literal}.Distinct(StringComparer.Ordinal))
        {
            if (Uri.TryCreate(spelling,UriKind.Absolute,out var uri) && !uri.IsFile) continue;
            if (uri?.IsFile == true && spelling.StartsWith("file:",StringComparison.OrdinalIgnoreCase))
            {
                yield return uri.LocalPath;
                continue;
            }
            int fragment = spelling.IndexOfAny(['#','?']);
            // An @ import can include a literal # or % in a directory name.
            if (import || fragment != 0) yield return spelling;
            if (import && spelling.Contains('%')) yield return Uri.UnescapeDataString(spelling);
            if (fragment == 0) continue;
            string file = fragment < 0 ? spelling : spelling[..fragment];
            if (fragment >= 0) yield return file;
            if ((!import || fragment > 0) && file.Contains('%')) yield return Uri.UnescapeDataString(file);
        }
    }

    internal static IEnumerable<string> AssessmentLinks(string text,string path) =>
        Destinations(text,CancellationToken.None)
            .SelectMany(link => LocalNames(text[link.Start..link.End],path,false,link.Import));

    // Bounds route checks to affected skills and clients within one project.
    private sealed record Scope(HashSet<string> Names,bool Codex,bool Claude,HashSet<string> Changing,string ProjectRoot,
        CancellationToken Cancellation,SortedSet<string> Warnings,Pin? Target,bool HasManagedClaudeSkills,
        ICollection<string>? CollectConflicts,IReadOnlyCollection<string>? AcceptedConflicts)
    {
        internal HashSet<string> LinkTargets { get; init; } = Changing;
        internal bool FirstAdoptionRecovery { get; init; }
        internal bool Targets(string tool) => Target?.ToolIds.Contains(tool) == true;
        internal bool Targets(string tool,string name) => Targets(tool) && Target!.Files.Keys.Any(path =>
            path.Equals($"{(tool == CodingTools.Codex ? ".agents" : ".claude")}/skills/{name}/SKILL.md",StringComparison.OrdinalIgnoreCase));

        // A restoration may re-establish only a conflict whose exact observed bytes and
        // locations were present in the approved original state. Never waive link/ownership checks.
        internal void Competing(string message,byte[] content)
        {
            string evidence = Hash(Encode(new { message, content = Hash(content) }));
            if (CollectConflicts != null) { CollectConflicts.Add(evidence); return; }
            Require(AcceptedConflicts?.Contains(evidence) == true,message);
        }
    }

    private static string CheckLinks(Scope scope,string root,string path,string text)
    {
        var projectRoot = scope.ProjectRoot;
        var changing = scope.Changing;
        var document = Path.GetFullPath(path,root);
        var directory = Path.GetDirectoryName(document)!;
        var guidance = Path.GetRelativePath(projectRoot,document).Replace('\\','/');
        // Resolve in the containing document, compare in the selected project.
        // Ignore the BOM in this view only. Proofs bind the original bytes.
        text = text.TrimStart('\uFEFF');
        var prose = new System.Text.StringBuilder();
        int copied = 0;
        foreach (var (start,end,import) in Destinations(text,scope.Cancellation))
        {
            bool omitDestination = false;
            foreach (var file in LocalNames(text[start..end],guidance,changing.Count != 0,import,
                warnings:scope.FirstAdoptionRecovery ? scope.Warnings : null))
            {
                var absolute = Path.GetFullPath(file,directory);
                var target = Path.GetRelativePath(projectRoot,absolute).Replace('\\','/');
                Require(!scope.LinkTargets.Contains(target),
                    $"Reconcile the link in {guidance} before changing {target}. The target must remain available after the change and recovery.");
                omitDestination |= Path.IsPathRooted(target) || target.StartsWith("../",StringComparison.Ordinal) ||
                    changing.Contains(target) && !scope.LinkTargets.Contains(target);
            }
            // Omit sibling destinations and exact targets being restored from the
            // later prose check. Their actual dependencies were checked above.
            if (omitDestination && start >= copied)
            {
                prose.Append(text,copied,start-copied);
                copied = end;
            }
        }
        return copied == 0 ? text : prose.Append(text,copied,text.Length-copied).ToString();
    }

    private static string InspectDirectory(string root,IEnumerable<Image> images,HashSet<string> owned,Scope scope,
        bool managedGuidance,bool restoring,bool preservesGuidance,ICollection<string>? advisories)
    {
        var (names,codex,claude,changing,_,cancellation,_,_,_,_,_) = scope;
        var observations = new SortedDictionary<string,string?>(StringComparer.Ordinal);
        if (!claude && OrphanedClaudeEntry(root,cancellation,scope.Warnings) is { } orphan)
            throw new InvalidDataException($"Reconcile the remaining Praxis Claude Code file at {orphan}.");
        string[] controls = ["AGENTS.override.md","AGENTS.md",".agents/project-profile.md"];
        // A Codex-only module change can also retire a file used by a Claude
        // command. Include those references in the proof without reserving
        // Claude names or treating that client as active.
        bool inspectBoth = claude || changing.Count != 0;
        foreach (var path in inspectBoth ? controls.Concat(ClaudeGuidance) : controls)
        {
            cancellation.ThrowIfCancellationRequested();
            if (owned.Contains(path))
            {
                if (path == LegacySkills.GuidancePath)
                {
                    var route = images.Single(i => i.Path == path);
                    // The archived document is active only on the side without Praxis.
                    var sides = images.Any(i => GuidanceBackup.IsBackup(i.Path))
                        ? new[] { images.Single(i => i.Path == LockPath).Before == null ? route.After : route.Before }
                        : new[] { route.Before,route.After };
                    foreach (var side in sides)
                        if (side != null) CheckInstructions(path,side,true);
                }
                continue;
            }
            var bytes = Observe(path,true);
            // Bind the current document to the preview, but leave its routing to the owner.
            if (bytes == null || preservesGuidance && path == LegacySkills.GuidancePath) continue;
            if (!claude && ClaudeGuidance.Contains(path))
            {
                CheckLinks(scope,root,path,System.Text.Encoding.UTF8.GetString(bytes));
                continue;
            }
            if (path == ".agents/project-profile.md")
            {
                CheckProjectControl(path,bytes);
                continue;
            }
            if (path == "AGENTS.override.md" && !scope.Targets(CodingTools.Codex))
            {
                CheckLinks(scope,root,path,Utf8.GetString(bytes));
                continue;
            }
            if (path == "AGENTS.override.md" && !string.IsNullOrWhiteSpace(Utf8.GetString(bytes)) &&
                (managedGuidance || scope.Target != null && images.Any(image => image.Path == LegacySkills.GuidancePath &&
                    LegacySkills.HasExactRouting(restoring ? image.Before : image.After,scope.Target))))
                scope.Competing($"Reconcile the overriding {Path.Combine(root,path)} before activating Praxis.",bytes);
            if (path == LegacySkills.GuidancePath && managedGuidance)
            {
                // The verified paragraph stays in place. Local references remain the owner's choice.
                try { CheckInstructions(path,bytes,managed:true,checkSkillMentions:changing.Count != 0); }
                catch (InvalidDataException)
                {
                    // Undo may restore a link target. Bind the file bytes, not this directional advice.
                    advisories?.Add("AGENTS.md contains Praxis instructions or links that may need attention after applying. Praxis will keep the file as it is.");
                }
            }
            else CheckInstructions(path,bytes);
        }
        // A project companion outlives its optional module. Verify all known
        // companions without reserving inactive names in other clients.
        foreach (string name in LegacySkills.EngineeringNames.Union(names,StringComparer.OrdinalIgnoreCase))
        {
            var local = $".agents/skills/{name}/references/project-guidance.md";
            if (Observe(local,true) is { } content) CheckProjectControl(local,content);
            if (!claude) continue;
            var companion = $".claude/skills/{name}/references/project-guidance.md";
            var contentAtDestination = Observe(companion,true);
            if (contentAtDestination == null) continue;
            Require(!names.Contains(name),$"Resolve the competing project companion at {companion}.");
            CheckProjectControl(companion,contentAtDestination);
        }
        // Old skill locations retain local companions but cannot compete
        // for an active client name. Check all companions as project controls
        // before any client-specific checks, including during recovery.
        var folders = LegacySkills.Locations;
        foreach (var folder in inspectBoth ? folders.Concat(ClaudeFolders) : folders)
        foreach (var path in RouteEntries(root,folder,cancellation,scope.Warnings))
        {
            if (owned.Contains(path) || observations.ContainsKey(path)) continue;
            if (folder is not (".claude/rules" or ".claude/commands") && LegacySkills.IsProjectCompanion(path))
            {
                if (Observe(path,true) is { } companion) CheckProjectControl(path,companion);
                continue;
            }
            bool codexLocation = folder is ".agents/skills" or ".codex/skills";
            bool activeLocation = (codex && codexLocation) || (claude && ClaudeFolders.Contains(folder));
            if (!activeLocation)
            {
                if (changing.Count != 0 && Observe(path,true) is { } link) CheckLinks(scope,root,path,System.Text.Encoding.UTF8.GetString(link));
                continue;
            }
            bool protectiveRead = true;
            var bytes = Observe(path,protectiveRead);
            if (bytes == null) continue;
            if (folder == ".claude/rules")
            {
                CheckInstructions(path,bytes);
                continue;
            }
            string tool = codexLocation ? CodingTools.Codex : CodingTools.ClaudeCode;
            string? identity = VisibleNames(folder,path,bytes).FirstOrDefault(name => scope.Targets(tool,name));
            if (identity != null)
                scope.Competing($"Competing {(codexLocation ? "Codex" : "Claude Code")} skill '{identity}' at {Path.Combine(root,path)} and {Path.Combine(scope.ProjectRoot,codexLocation ? ".agents/skills" : ".claude/skills",identity,"SKILL.md")}.",bytes);
            Require(!AdapterLayout.IsGenerated(bytes),$"Resolve the remaining Praxis engineering entry at {Path.Combine(root,path)}.");
            // A project command or personal workflow may depend directly on a
            // managed checklist. Inspect the text without claiming the entry
            // or rejecting unrelated bytes outside its UTF-8 links.
            if (changing.Count != 0) CheckLinks(scope,root,path,System.Text.Encoding.UTF8.GetString(bytes));
        }
        return Hash(Encode(observations));

        byte[]? Observe(string path,bool protectedMetadata = false)
        {
            try
            {
                Require(protectedMetadata || !Projects.InsideNestedRepository(root,Path.GetDirectoryName(Resolve(root,path))!),
                    $"The integration would cross a nested checkout at {path}.");
                var bytes = ReadCancellable(root,path,cancellation);
                observations[path] = Digest(bytes);
                if (bytes != null && protectedMetadata) _ = Utf8.GetCharCount(bytes);
                return bytes;
            }
            catch (Exception error) when (protectedMetadata && error is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.DecoderFallbackException)
            {
                scope.Warnings.Add($"Cannot inspect the Codex entry {Path.Combine(root,path)}: {error.Message}");
                return null;
            }
        }

        void CheckProjectControl(string path,byte[] content)
        {
            var text = CheckLinks(scope,root,path,Utf8.GetString(content));
            Require(!AdapterLayout.IsGenerated(content) &&
                !text.Contains("# Praxis engineering workflows",StringComparison.OrdinalIgnoreCase) &&
                !text.Contains(".claude/rules/praxis.md",StringComparison.OrdinalIgnoreCase),
                $"Reconcile competing engineering instructions in {path}.");
        }

        void CheckInstructions(string path,byte[] content,bool managed = false,bool checkSkillMentions = true)
        {
            // Only the exact installed section is ours. A copied rule elsewhere in
            // the same document must still be checked, including during an undo.
            var text = Utf8.GetString(content);
            if (managed)
            {
                text = OutsideSection(text);
                content = Utf8.GetBytes(text);
            }
            Require(!AdapterLayout.IsGenerated(content),$"Reconcile competing engineering instructions in {path}.");
            text = CheckLinks(scope,root,path,text);
            Require(!text.Contains("# Praxis engineering workflows",StringComparison.OrdinalIgnoreCase) &&
                !text.Contains(".claude/rules/praxis.md",StringComparison.OrdinalIgnoreCase) &&
                (!checkSkillMentions || !names.Any(n => text.Contains("skills/" + n + "/",StringComparison.OrdinalIgnoreCase))),
                $"Reconcile competing engineering instructions in {path}.");
        }

    }

    private static string OutsideSection(string text)
    {
        var bytes = Utf8.GetBytes(text);
        if (LegacySkills.LocateGeneratedSection(bytes) is not { } route) return text;
        // Keep the boundary so an import following the generated section starts on its own line.
        return Utf8.GetString(bytes.AsSpan(0,route.Start)) + "\n" +
            Utf8.GetString(bytes.AsSpan(route.Start+route.Length));
    }
}
