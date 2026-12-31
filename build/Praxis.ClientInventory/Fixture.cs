namespace Praxis.ClientInventory;

// Creates only synthetic skill layouts below the run's owned root, including isolated Git controls.
internal sealed class Fixture(string root,string client)
{
    internal static readonly string[] Cases = ["empty","plain-root","plain-child","plain-deep","git-root","git-child","git-deep",
        "git-sibling","nested-git","nested-git-deep","routes","extra-dir","worktree-main","worktree-missing","worktree-empty","worktree-own"];

    internal string Projects { get; } = Directory.CreateDirectory(Path.Combine(root,"projects")).FullName;
    internal string Cwd { get; private set; } = "";
    internal string? ExtraDirectory { get; private set; }
    private string Skills => client == "codex" ? ".agents/skills" : ".claude/skills";

    internal string Home(string name) => Directory.CreateDirectory(Path.Combine(root,"home-" + name)).FullName;

    internal static async Task<Fixture> CreateAsync(string root,string client,string layout)
    {
        var fixture = new Fixture(root,client);
        await fixture.PopulateAsync(layout);
        return fixture;
    }

    private async Task PopulateAsync(string layout)
    {
        if (layout == "empty") Cwd = Folder("empty");
        else if (layout is "routes" or "extra-dir") Routes(layout);
        else if (layout.StartsWith("worktree-",StringComparison.Ordinal)) await WorktreeAsync(layout);
        else await TreeAsync(layout);
    }

    private async Task TreeAsync(string layout)
    {
        var top = Folder("top");
        var child = Folder("top/app");
        var deep = Folder("top/app/src");
        var sibling = Folder("top/other");
        var inner = Folder("top/inner");
        Skill("top/" + Skills + "/px-top","parent");
        Skill("top/" + Skills + "/px-shared","parent-shared");
        Skill("top/app/" + Skills + "/px-child","child");
        Skill("top/app/" + Skills + "/px-shared","child-shared");
        Skill("top/other/" + Skills + "/px-sibling","sibling");
        Skill("top/inner/" + Skills + "/px-inner","nested-repository");
        if (!layout.StartsWith("plain-",StringComparison.Ordinal))
        {
            await GitAsync(top,"init","--quiet","--template=");
            await GitAsync(inner,"init","--quiet","--template=");
        }
        Cwd = layout switch
        {
            "plain-root" or "git-root" => top,
            "plain-child" or "git-child" => child,
            "plain-deep" or "git-deep" => deep,
            "git-sibling" => sibling,
            "nested-git" => inner,
            "nested-git-deep" => Folder("top/inner/src"),
            _ => throw new ArgumentException("Unknown tree layout.")
        };
    }

    private void Routes(string layout)
    {
        Cwd = Folder("routes");
        Skill("routes/.agents/skills/px-agent","codex-route");
        Skill("routes/.codex/skills/px-legacy","legacy-codex-route");
        Skill("routes/.agents/skills/group/px-codex-deep","deep-codex-route");
        Skill("routes/.claude/skills/px-skill","claude-route");
        Skill("routes/.claude/skills/px-both","skill-collision");
        Skill("routes/.claude/skills/px-alias-folder","folder-versus-name","px-declared");
        Skill("routes/.claude/skills/group/px-deep","deep-claude-route");
        Folder("routes/.claude/commands");
        Command("routes/.claude/commands/px-both.md","command-collision");
        Command("routes/.claude/commands/px-command.md","command-only");
        if (layout == "extra-dir")
        {
            ExtraDirectory = Folder("additional");
            Skill("additional/.claude/skills/px-extra","extra-directory");
        }
    }

    private async Task WorktreeAsync(string layout)
    {
        string main = Folder("main");
        await GitAsync(main,"init","--quiet","--template=");
        File.WriteAllText(Path.Combine(main,"seed.txt"),"Synthetic worktree fixture only.");
        await GitAsync(main,"add","seed.txt");
        await GitAsync(main,"-c","user.name=Praxis Inventory","-c","user.email=inventory@example.invalid",
            "-c","commit.gpgsign=false","commit","--quiet","-m","Synthetic fixture");
        string linked = Path.Combine(Projects,"linked");
        await GitAsync(main,"worktree","add","--quiet","--detach",linked,"HEAD");
        Skill("main/" + Skills + "/px-main","main-worktree-skill");
        if (layout is "worktree-empty" or "worktree-own") Folder("linked/" + Skills);
        if (layout == "worktree-own") Skill("linked/" + Skills + "/px-own","linked-worktree-skill");
        Cwd = layout == "worktree-main" ? main : linked;
    }

    private async Task GitAsync(string cwd,params string[] args)
    {
        string git = ClientProcess.FindExecutable("git") ?? throw new FileNotFoundException("Git is required for this layout.");
        await ClientProcess.TextAsync(git,cwd,Home("git"),["-c","core.hooksPath=NUL",..args]);
    }

    private string Folder(string path) => Directory.CreateDirectory(Path.Combine(Projects,path)).FullName;

    private void Skill(string path,string label,string? name = null)
    {
        string directory = Folder(path);
        File.WriteAllText(Path.Combine(directory,"SKILL.md"),
            $"---\nname: {name ?? Path.GetFileName(directory)}\ndescription: Praxis disposable inventory {label}\n---\nSynthetic inventory fixture only.\n");
    }

    private void Command(string path,string label) => File.WriteAllText(Path.Combine(Projects,path),
        $"---\ndescription: Praxis disposable command {label}\n---\nSynthetic inventory fixture only.\n");

    // Include all project directories, files and Git markers, but not the contents of Git metadata directories.
    internal string[] Snapshot()
    {
        DisposableDirectory.RequireOrdinaryDirectory(root);
        DisposableDirectory.RequireOrdinaryDirectory(Projects);
        return Entries(Projects).Order(StringComparer.Ordinal).ToArray();
    }

    private IEnumerable<string> Entries(string dir)
    {
        foreach (var path in Directory.EnumerateFileSystemEntries(dir))
        {
            var attributes = File.GetAttributes(path);
            if (attributes.HasFlag(FileAttributes.ReparsePoint)) throw new IOException("Unexpected fixture reparse point: " + path);
            string relative = Path.GetRelativePath(Projects,path);
            if (attributes.HasFlag(FileAttributes.Directory))
            {
                yield return relative + "/";
                if (Path.GetFileName(path) == ".git") continue;
                foreach (string entry in Entries(path)) yield return entry;
            }
            else
            {
                if (new FileInfo(path).Length > 1024 * 1024) throw new IOException("Unexpected large fixture file: " + path);
                yield return relative + ":" + Convert.ToBase64String(File.ReadAllBytes(path));
            }
        }
    }
}
