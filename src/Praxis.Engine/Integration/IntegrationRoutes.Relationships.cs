using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Compares client-visible neighbouring roots without taking ownership of their files.
internal static partial class IntegrationRoutes
{
    // On interrupted first adoption there is no earlier client route to restore.
    // Preserve references from retained documents to the new files recovery would remove.
    internal static void CheckFirstAdoptionRecoveryLinks(string root,IReadOnlyList<Image> images,
        ICollection<string>? warnings = null,string? removing = null)
    {
        var disappearing = images.Where(image => image.Path != LockPath && image is { Before:null, After:not null } &&
            (removing == null || image.Path == removing) &&
            File.Exists(Resolve(root,image.Path))).Select(image => image.Path).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (disappearing.Count == 0) return;
        var replaced = images.Where(image => Digest(image.Before) != Digest(image.After))
            .Select(image => image.Path).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var scope = new Scope([],false,false,disappearing,root,CancellationToken.None,new(StringComparer.Ordinal),null,false,null,null)
            { FirstAdoptionRecovery = true };
        var proofs = new List<string>();
        try
        {
            InspectRelated(root,scope,false,false,proofs,replaced:replaced);
            InspectRelationships(scope,true,proofs);
        }
        finally
        {
            if (warnings != null) foreach (var warning in scope.Warnings) warnings.Add(warning);
        }
    }

    private static void InspectRelationships(Scope scope,bool preview,List<string> proofs)
    {
        var (_,codex,claude,changing,root,cancellation,warnings,_,_,_,_) = scope;
        var ancestors = new List<string>();
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var directory = new DirectoryInfo(root);
        bool git = Projects.HasGitMarker(root);
        while (!git && directory.Parent is { } parent && parent.Parent != null)
        {
            cancellation.ThrowIfCancellationRequested();
            if (parent.FullName.Equals(home,StringComparison.OrdinalIgnoreCase))
            {
                // Personal configuration is not part of a selected project. Point out an actual nearby
                // user skill location without reading it or searching unrelated folders.
                if (claude && Directory.Exists(Path.Combine(parent.FullName,".claude","skills")))
                    warnings.Add($"Claude Code may see additional user skills above {root}; personal settings were not inspected.");
                break;
            }
            directory = parent;
            ancestors.Add(directory.FullName);
            git = Projects.HasGitMarker(directory.FullName);
        }

        if (claude && File.Exists(Path.Combine(directory.FullName,".git")) &&
            (!Directory.Exists(Path.Combine(directory.FullName,".claude","skills")) ||
             directory.FullName.Equals(root,StringComparison.OrdinalIgnoreCase) && scope.HasManagedClaudeSkills))
            warnings.Add($"Claude Code may inherit skills from a main worktree when local skills are absent at {directory.FullName}; the other checkout was not inspected.");

        bool codexAncestors = codex && git;
        var pending = Checkout.PendingInScope(directory.FullName);
        foreach (var ancestor in ancestors)
        {
            cancellation.ThrowIfCancellationRequested();
            if (codexAncestors || claude) Require(!pending(ancestor),$"Praxis has an enclosing pending change. Recover {ancestor} first.");
            if (codexAncestors || claude)
                InspectRelated(ancestor,scope,codexAncestors,claude,proofs);
            else if (changing.Count != 0 && HasRelatedEntries(ancestor,false,false,true,warnings))
                InspectRelated(ancestor,scope,false,false,proofs);
        }

        // Claude's startup skill scope and its enclosing instruction search differ.
        // Above the nearest Git marker, inspect only the specific instruction files,
        // without walking the enclosing tree or reading personal configuration.
        if (claude || scope.FirstAdoptionRecovery)
            for (var parent = directory.Parent; parent?.Parent != null &&
                !parent.FullName.Equals(home,StringComparison.OrdinalIgnoreCase); parent = parent.Parent)
            {
                cancellation.ThrowIfCancellationRequested();
                if (claude) Require(!pending(parent.FullName),$"Praxis has an enclosing pending change. Recover {parent.FullName} first.");
                InspectRelated(parent.FullName,scope,false,true,proofs,instructionsOnly:true);
            }

        // The parent never recursively discovers child project skills. A preview must
        // nevertheless check from a child's perspective before introducing inherited ones.
        if (!preview) return;
        foreach (var (child,visible) in Projects.RouteDescendants(root,cancellation,warnings))
        {
            if (visible && (codexAncestors || claude)) Require(!pending(child),$"Praxis has a nested pending change. Recover {child} first.");
            if (visible && HasRelatedEntries(child,codexAncestors,claude,changing.Count != 0,warnings))
                InspectRelated(child,scope,codexAncestors,claude,proofs);
        }
    }

    private static bool HasRelatedEntries(string root,bool codex,bool claude,bool links,ICollection<string> warnings)
    {
        return ((codex || links) && new[] {".agents",".codex","AGENTS.md","AGENTS.override.md"}.Any(Present)) ||
            ((claude || links) && new[] {".claude","CLAUDE.md","CLAUDE.local.md"}.Any(Present)) ||
            (links && LegacySkills.Locations.Any(Present));

        bool Present(string relative)
        {
            try { return Checkout.Exists(Resolve(root,relative)); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                warnings.Add($"Cannot inspect client visibility at {Path.Combine(root,relative)}: {error.Message}");
                return false;
            }
        }
    }

    private static void InspectRelated(string other,Scope scope,bool codex,bool claude,List<string> proofs,bool instructionsOnly = false,
        IReadOnlySet<string>? replaced = null)
    {
        var observations = new SortedDictionary<string,string?>(StringComparer.Ordinal);
        Pin? pin = null;
        try { if (!instructionsOnly) pin = Pin.Read(ReadRelated(LockPath)); }
        catch (InvalidDataException error) { scope.Warnings.Add($"Cannot interpret the neighbouring Praxis receipt at {other}: {error.Message}"); }
        var folders = new List<(string Path,string Client)>();
        if (!instructionsOnly && (codex || scope.Changing.Count != 0))
        {
            folders.Add((".agents/skills",CodingTools.Codex));
            folders.Add((".codex/skills",CodingTools.Codex));
        }
        if (!instructionsOnly && (claude || scope.Changing.Count != 0))
            folders.AddRange(ClaudeFolders.Select(f => (f,CodingTools.ClaudeCode)));
        if (!instructionsOnly && scope.Changing.Count != 0)
            folders.AddRange(LegacySkills.Locations.Where(f => f is not (".agents/skills" or ".codex/skills")).Select(f => (f,"")));
        foreach (var (folder,client) in folders)
        {
            bool visible = (client == CodingTools.Codex ? codex : client == CodingTools.ClaudeCode && claude) && scope.Targets(client);
            foreach (var path in RouteEntries(other,folder,scope.Cancellation,scope.Warnings))
            {
                if (ReadRelated(path) is not { } bytes) continue;
                if (folder == ".claude/rules")
                {
                    if (visible && AdapterLayout.IsGenerated(bytes) && !KnownRule(pin,path,bytes))
                        throw new InvalidDataException($"Resolve the competing Claude Code instructions at {Path.Combine(other,path)}.");
                }
                else if (visible && VisibleNames(folder,path,bytes).FirstOrDefault(name => scope.Targets(client,name)) is { } name)
                {
                    string label = client == CodingTools.Codex ? "Codex" : "Claude Code";
                    string target = Path.Combine(scope.ProjectRoot,client == CodingTools.Codex ? ".agents/skills" : ".claude/skills",name,"SKILL.md");
                    scope.Competing($"Competing {label} skill '{name}' at {Path.Combine(other,path)} and {target}.",bytes);
                }
                if (scope.Changing.Count != 0) CheckLinks(scope,other,path,Utf8.GetString(bytes));
            }
        }

        var controls = instructionsOnly ? new[] {"CLAUDE.md","CLAUDE.local.md"} :
            (codex || scope.Changing.Count != 0 ? new[] {"AGENTS.md","AGENTS.override.md",".agents/project-profile.md"} : [])
            .Concat(claude || scope.Changing.Count != 0 ? ClaudeGuidance : []);
        foreach (var path in controls)
        {
            if (ReadRelated(path) is not { } bytes) continue;
            bool visible = ClaudeGuidance.Contains(path) ? claude && scope.Targets(CodingTools.ClaudeCode) : codex && scope.Targets(CodingTools.Codex);
            bool known = path == LegacySkills.GuidancePath && pin != null && LegacySkills.HasExactRouting(bytes,pin.ToolIds);
            if (visible)
            {
                string text = Utf8.GetString(bytes);
                if (known) text = OutsideSection(text);
                text = CheckLinks(scope,other,path,text);
                Require(!AdapterLayout.IsGenerated(Utf8.GetBytes(text)) &&
                    !text.Contains("# Praxis engineering workflows",StringComparison.OrdinalIgnoreCase) &&
                    !text.Contains(".claude/rules/praxis.md",StringComparison.OrdinalIgnoreCase) &&
                    !scope.Names.Any(name => scope.Targets(ClaudeGuidance.Contains(path) ? CodingTools.ClaudeCode : CodingTools.Codex,name) &&
                        text.Contains("skills/" + name + "/",StringComparison.OrdinalIgnoreCase)),
                    $"Resolve the competing engineering instructions at {Path.Combine(other,path)} and {scope.ProjectRoot}.");
            }
            if (scope.Changing.Count != 0) CheckLinks(scope,other,path,Utf8.GetString(bytes));
        }
        // A non-visible neighbour contributes actual reverse-link checks, not a reservation
        // of unrelated files. Re-run those checks, but don't invalidate independent work.
        if ((codex || claude) && observations.Values.Any(value => value != null)) proofs.Add(Hash(Encode(new { other,observations })));

        byte[]? ReadRelated(string path)
        {
            scope.Cancellation.ThrowIfCancellationRequested();
            if (replaced?.Contains(path) == true) return null;
            try
            {
                var bytes = ReadCancellable(other,path,scope.Cancellation);
                observations[path] = Digest(bytes);
                if (bytes != null) _ = Utf8.GetCharCount(bytes);
                return bytes;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.DecoderFallbackException)
            {
                scope.Warnings.Add($"Cannot inspect client visibility at {Path.Combine(other,path)}: {error.Message}");
                return null;
            }
        }
    }

    private static bool KnownRule(Pin? pin,string path,byte[] content) =>
        pin != null && pin.Files.TryGetValue(path,out var expected) && TextHash(content) == expected;

    private static IEnumerable<string> VisibleNames(string folder,string path,byte[] content)
    {
        if (path[(folder.Length+1)..].Split('/').Any(part => part.StartsWith('.'))) yield break;
        if (folder == ".claude/commands")
        {
            if (path.Count(c => c == '/') == 2) yield return Path.GetFileNameWithoutExtension(path);
            yield break;
        }
        if (!path.EndsWith("/SKILL.md",StringComparison.OrdinalIgnoreCase)) yield break;
        bool codex = folder is ".agents/skills" or ".codex/skills";
        if (!codex && (folder != ".claude/skills" || path.Count(c => c == '/') != 3)) yield break;
        if (LegacySkills.DeclaredName(content,requireDescription:codex) is { } declared) yield return declared;
        if (!codex) yield return Path.GetFileName(Path.GetDirectoryName(path)!);
    }

    // Keep confirmed entries even if a different subtree is unreadable or linked. These
    // paths confer no write authority. The strict Entries walk still serves explicit ownership checks.
    private static IEnumerable<string> RouteEntries(string root,string folder,CancellationToken cancellation,ICollection<string> warnings)
    {
        string? location = Safe(() => Resolve(root,folder),folder);
        if (location == null) yield break;
        var pending = new Stack<DirectoryInfo>();
        pending.Push(new(location));
        while (pending.TryPop(out var directory))
        {
            cancellation.ThrowIfCancellationRequested();
            if (Projects.HasGitMarker(directory.FullName))
            {
                if (folder is ".agents/skills" or ".codex/skills")
                {
                    var entry = Path.Combine(directory.FullName,"SKILL.md");
                    if (File.Exists(entry)) yield return Path.GetRelativePath(root,entry).Replace('\\','/');
                }
                warnings.Add($"Client visibility inside the protected skill directory {directory.FullName} was not fully inspected.");
                continue;
            }
            var items = Safe(directory.GetFileSystemInfos,directory.FullName);
            if (items == null) continue;
            foreach (var item in items.OrderBy(i => i.FullName,StringComparer.OrdinalIgnoreCase))
            {
                cancellation.ThrowIfCancellationRequested();
                string path = Path.GetRelativePath(root,item.FullName).Replace('\\','/');
                if (item.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    warnings.Add($"Cannot inspect linked client entry {item.FullName}.");
                    continue;
                }
                if (item is DirectoryInfo subdirectory)
                {
                    if (!item.Name.StartsWith('.')) pending.Push(subdirectory);
                    continue;
                }
                if (item.Extension.Equals(".md",StringComparison.OrdinalIgnoreCase) &&
                    (folder is ".claude/rules" or ".claude/commands" || path.LastIndexOf('/') == folder.Length ||
                    item.Name.Equals("SKILL.md",StringComparison.OrdinalIgnoreCase) || LegacySkills.IsProjectCompanion(path)))
                    yield return path;
            }
        }

        T? Safe<T>(Func<T> read,string path) where T : class
        {
            try { return read(); }
            catch (DirectoryNotFoundException) { return null; }
            catch (FileNotFoundException) { return null; }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
            { warnings.Add($"Cannot inspect client visibility at {path}: {error.Message}"); return null; }
        }
    }
}
