using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace Praxis.Tests;

// Reconciles compiler inputs with repository sources so omissions cannot hide regressions.
public sealed class SourceQualityTests
{
    private static readonly string Root = Repository.Root;
    private static readonly string Configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
    private static readonly string Reports = Path.Combine(Root,"artifacts","quality",Configuration);
    private static readonly string[] Rules = ["CA1502","IDE0051"];
    private const string XunitCore = "xunit.v3.core.mtp-off/4.0.4";
    private static readonly string[] TestPackages = [
        "Microsoft.Bcl.AsyncInterfaces/11.0.1","Microsoft.NET.Test.Sdk/18.13.0",
        "xunit.runner.visualstudio/4.0.2","xunit.v3.mtp-off/4.0.4"];
    private static readonly string[] TestDependencies = [
        "Microsoft.CodeCoverage/18.13.0","Microsoft.TestPlatform.ObjectModel/18.13.0","Microsoft.TestPlatform.TestHost/18.13.0",
        "Microsoft.Win32.Registry/5.0.0","System.Security.AccessControl/6.0.1","xunit.analyzers/2.4.0",
        "xunit.v3.assert/4.0.4","xunit.v3.common/4.0.4",XunitCore,"xunit.v3.extensibility.core/4.0.4",
        "xunit.v3.runner.common/4.0.4","xunit.v3.runner.inproc.console/4.0.4"];
    private const string Yaml = "YamlDotNet/18.1.2";
    // Records expected dependency edges and their closure to expose unexpected build inputs.
    private record Project(string Path,string[] Direct,string[] Packages,string[] References,string[] Closure);
    private static readonly Project[] Projects = [
        new("build/Praxis.Build",[Yaml],[Yaml],[],[]),
        new("build/Praxis.ClientInventory",[],[],[],[]),
        new("build/Praxis.LegacyPermissionRepair",[],[Yaml],["Praxis.Engine"],["Praxis.Engine"]),
        new("src/Praxis.Engine",[Yaml],[Yaml],[],[]),
        new("src/Praxis.Manager",[],[Yaml],["Praxis.Engine"],["Praxis.Engine"]),
        new("tests/Praxis.Tests",TestPackages,[..TestPackages,..TestDependencies,Yaml],
            ["Praxis.Manager","Praxis.Build","Praxis.LegacyPermissionRepair"],
            ["Praxis.Engine","Praxis.Manager","Praxis.Build","Praxis.LegacyPermissionRepair"])
    ];

    private static IEnumerable<string> Inventory(string folder)
    {
        foreach (var path in Directory.EnumerateFileSystemEntries(folder))
        {
            if (Directory.Exists(path))
            {
                if (Path.GetFileName(path) is ".git" or ".vs" or "obj" or "bin" or "artifacts" or "releases" or "TestResults") continue;
                Assert.False(File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint),path);
                foreach (var item in Inventory(path)) yield return item;
            }
            else yield return Path.GetRelativePath(Root,path).Replace('\\','/');
        }
    }

    private static string[] Lines(string name,string kind) =>
        File.ReadAllLines(Path.Combine(Reports,name+"."+kind));

    private static void Same(IEnumerable<string> expected,IEnumerable<string> actual) =>
        Assert.Equal(expected.Order(StringComparer.Ordinal).ToArray(),actual.Order(StringComparer.Ordinal).ToArray());

    [Fact]
    public void WholeSolutionIsMeasured()
    {
        var sources = Inventory(Root).ToArray();
        Same(Projects.Select(p => $"{p.Path}/{Path.GetFileName(p.Path)}.csproj"),sources.Where(p => p.EndsWith(".csproj")));
        var measured = new HashSet<string>();
        var tokens = new List<Stream>();
        foreach (var project in Projects)
        {
            var name = Path.GetFileName(project.Path);
            var inputs = Lines(name,"inputs");
            Same([Path.Combine(Root,"CodeMetricsConfig.txt")],inputs.Where(p => p.EndsWith("CodeMetricsConfig.txt")));
            var configs = inputs.Where(p => p.EndsWith(".editorconfig") || p.EndsWith(".globalconfig")).ToArray();
            Assert.Contains(Path.Combine(Root,".editorconfig"),configs);
            var runnerSources = name == "Praxis.Tests" ? XunitRunnerSources(project) : [];
            foreach (var source in runnerSources) Assert.Contains(source,inputs);
            var code = inputs.Where(p => !runnerSources.Contains(p) && (p.EndsWith(".cs") || p.EndsWith(".xaml")))
                .Select(p => Path.GetRelativePath(Root,p).Replace('\\','/'))
                .Where(p => !p.StartsWith(project.Path+"/obj/",StringComparison.Ordinal)).ToArray();
            var expected = sources.Where(p => p.StartsWith(project.Path+"/",StringComparison.Ordinal) &&
                (p.EndsWith(".cs") || p.EndsWith(".xaml"))).ToList();
            if (name == "Praxis.Build") expected.AddRange(["src/Praxis.Engine/Frameworks/KitContract.cs","src/Praxis.Engine/Frameworks/MarkdownAnchors.cs",
                "src/Praxis.Engine/Frameworks/TopicIndex.cs"]);
            Same(expected,code);
            var csharp = code.Where(p => p.EndsWith(".cs")).ToArray();
            ValidateRules(configs.Select(p => AnalyzerConfig.Parse(File.ReadAllText(p),p)).ToArray(),csharp);
            ValidateReport(name);
            Dependencies(project,name);
            foreach (var path in csharp.Where(p => !measured.Contains(p)))
                tokens.Add(Parse(path,File.ReadAllText(Path.Combine(Root,path)),Lines(name,"defines")));
            measured.UnionWith(code);
        }
        Same(sources.Where(p => p.EndsWith(".cs") || p.EndsWith(".xaml")),measured);
        var copies = Copies(tokens,50).ToArray();
        File.WriteAllText(Path.Combine(Reports,"duplication.json"),JsonSerializer.Serialize(copies,new JsonSerializerOptions {WriteIndented=true}));
    }

    private static string[] XunitRunnerSources(Project project)
    {
        using var assets = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root,project.Path,"obj","project.assets.json")));
        var library = assets.RootElement.GetProperty("libraries").GetProperty(XunitCore).GetProperty("path").GetString()!;
        var folders = assets.RootElement.GetProperty("packageFolders").EnumerateObject().Select(p => p.Name).ToArray();
        string Source(string file) => folders
            .Select(folder => Path.GetFullPath(Path.Combine(folder,library,"_content",file)))
            .First(File.Exists);
        return [Source("DefaultResultWriters.cs"),Source("DefaultRunnerReporters.cs")];
    }

    private static void ValidateRules(AnalyzerConfig[] configs,string[] sources)
    {
        if (sources.Length == 0 || configs.Length == 0) throw new InvalidDataException("Missing compiler inputs.");
        var resolver = AnalyzerConfigSet.Create(configs);
        foreach (var source in sources)
        {
            var options = resolver.GetOptionsForSourcePath(Path.Combine(Root,source));
            if (!options.Diagnostics.IsEmpty || options.AnalyzerOptions.GetValueOrDefault("generated_code") == "true" ||
                Rules.Any(rule => !options.TreeOptions.TryGetValue(rule,out var value) || value != ReportDiagnostic.Warn))
                throw new InvalidDataException("Missing or overridden analyser settings in " + source);
        }
    }

    private static void ValidateReport(string name)
    {
        using var report = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Reports,name+".sarif")));
        var run = report.RootElement.GetProperty("runs")[0];
        var invocation = run.GetProperty("invocations")[0];
        Assert.True(invocation.GetProperty("executionSuccessful").GetBoolean());
        foreach (var rule in Rules)
        {
            Assert.Contains(run.GetProperty("tool").GetProperty("driver").GetProperty("rules").EnumerateArray(),
                r => r.GetProperty("id").GetString() == rule);
            Assert.Contains(invocation.GetProperty("ruleConfigurationOverrides").EnumerateArray(),r =>
                r.GetProperty("descriptor").GetProperty("id").GetString() == rule &&
                r.GetProperty("configuration").GetProperty("level").GetString() is "warning" or "error" &&
                (!r.GetProperty("configuration").TryGetProperty("enabled",out var enabled) || enabled.GetBoolean()));
        }
    }

    private static void Dependencies(Project project,string name)
    {
        using var assets = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root,project.Path,"obj","project.assets.json")));
        var json = assets.RootElement;
        var spec = json.GetProperty("project");
        // NuGet can include the default Windows platform version in the target key.
        var framework = spec.GetProperty("frameworks").EnumerateObject()
            .Single(entry => entry.Value.GetProperty("targetAlias").GetString() == "net10.0-windows");
        var target = json.GetProperty("targets").GetProperty(framework.Name);
        var packages = target.EnumerateObject().Where(p => p.Value.GetProperty("type").GetString() == "package").ToArray();
        Same(project.Packages,packages.Select(p => p.Name));
        Same(project.Closure,target.EnumerateObject().Where(p => p.Value.GetProperty("type").GetString() == "project")
            .Select(p => p.Name.Split('/')[0]));
        Same(project.Direct.Select(p => p.Split('/')[0]),framework.Value.TryGetProperty("dependencies",out var deps)
            ? deps.EnumerateObject().Select(p => p.Name) : []);
        var refs = spec.GetProperty("restore").GetProperty("frameworks").GetProperty(framework.Name).GetProperty("projectReferences");
        string ProjectFolder(string n) => Path.Combine(Root,Projects.Single(p => Path.GetFileName(p.Path) == n).Path);
        Same(project.References.Select(n => Path.GetFullPath(Path.Combine(ProjectFolder(n),n+".csproj"))),refs.EnumerateObject().Select(r => r.Name));
        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var package in packages)
        {
            if (!package.Value.TryGetProperty("compile",out var compile)) continue;
            var library = json.GetProperty("libraries").GetProperty(package.Name).GetProperty("path").GetString()!;
            foreach (var file in compile.EnumerateObject())
            foreach (var folder in json.GetProperty("packageFolders").EnumerateObject())
                allowed.Add(Path.GetFullPath(Path.Combine(folder.Name,library,file.Name)));
        }
        var references = Lines(name,"references");
        foreach (var dependency in project.Closure)
        {
            var path = Path.GetFullPath(Path.Combine(ProjectFolder(dependency),"obj",Configuration,"net10.0-windows","ref",dependency+".dll"));
            Assert.Contains(path,references);
            allowed.Add(path);
        }
        var packs = Lines(name,"packs").Single();
        if (name == "Praxis.Tests")
        {
            var sdk = Lines(name,"sdk").Single();
            foreach (var dll in new[] {"Microsoft.CodeAnalysis","Microsoft.CodeAnalysis.CSharp"})
            {
                var path = Path.GetFullPath(Path.Combine(sdk,"Roslyn","bincore",dll+".dll"));
                Assert.Contains(path,references,StringComparer.OrdinalIgnoreCase);
                allowed.Add(path);
            }
        }
        foreach (var reference in references.Where(p => !allowed.Contains(p)))
        {
            var relative = Path.GetRelativePath(packs,reference).Replace('\\','/');
            Assert.Matches(@"^Microsoft\.(NETCore|WindowsDesktop)\.App\.Ref/10\.0\.\d+/ref/net10\.0/[^/]+\.dll$",relative);
            if (name is "Praxis.Engine" or "Praxis.Build" or "Praxis.ClientInventory" or "Praxis.LegacyPermissionRepair")
                Assert.StartsWith("Microsoft.NETCore.",relative);
        }
    }

    [Theory]
    [InlineData("none")]
    [InlineData("silent")]
    [InlineData("suggestion")]
    public void SuppressedOrMissingAnalyzerAndUnexpectedDependencyAreDetected(string level)
    {
        var config = AnalyzerConfig.Parse($"[*.cs]\ndotnet_diagnostic.CA1502.severity = {level}\ndotnet_diagnostic.IDE0051.severity = warning",
            Path.Combine(Root,".editorconfig"));
        Assert.Throws<InvalidDataException>(() => ValidateRules([config],["Source.cs"]));
        Assert.Throws<InvalidDataException>(() => ValidateRules([],["Source.cs"]));
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Same([Yaml],[Yaml,"Unexpected"]));
    }

    // Retains tokens with source lines to map clone findings to original code.
    private record Stream(string File,(string Key,int Line)[] Tokens);
    // Pairs the locations and length of a repeated sequence for engineering review.
    private record Copy(string First,int Line,string Second,int OtherLine,int Tokens);

    // Roslyn attaches trivia to the first token, including an attribute when present.
    // The test checks presence only. Reviewers still have to verify the explanation.
    private static IEnumerable<string> MissingHeaders(SyntaxNode root,string path)
    {
        foreach (var type in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        {
            if (type is not (ClassDeclarationSyntax or InterfaceDeclarationSyntax or EnumDeclarationSyntax or RecordDeclarationSyntax))
                continue;
            var found = false;
            var lineBreaks = 0;
            foreach (var trivia in type.GetLeadingTrivia().Reverse())
            {
                if (trivia.IsKind(SyntaxKind.WhitespaceTrivia)) continue;
                if (trivia.IsKind(SyntaxKind.EndOfLineTrivia) && ++lineBreaks < 2) continue;
                if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                    trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                {
                    lineBreaks = 0;
                    continue;
                }
                found = trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) &&
                    trivia.ToString().TrimStart('/').Trim().Length > 0;
                break;
            }
            if (!found)
                yield return $"{path}:{type.GetLocation().GetLineSpan().StartLinePosition.Line+1} {type.Identifier.ValueText}";
        }
    }

    [Fact]
    public void HeadersDistinguishAuthoredPartsNestedTypesAndXmlDocumentation()
    {
        const string sample = """
            // Holds the original values to detect stale updates.
            /// <summary>A versioned input.</summary>
            [Serializable]
            partial class Request
            {
                interface IWriter { }
                // Groups outcomes for recovery.
                enum State { Failed, Complete }
                record struct Token(int Version);
            }
            /// <summary>A second part.</summary>
            partial class Request { }
            //
            record Result;
            // Detached from the type.

            class Migration { }
            """;
        var cancellation = TestContext.Current.CancellationToken;
        var root = CSharpSyntaxTree.ParseText(sample,cancellationToken:cancellation).GetRoot(cancellation);
        Assert.Equal(["Example.cs:6 IWriter","Example.cs:9 Token","Example.cs:12 Request",
            "Example.cs:14 Result","Example.cs:17 Migration"],MissingHeaders(root,"Example.cs"));
    }

    private static Stream Parse(string path,string source,string[] defines)
    {
        var tree = CSharpSyntaxTree.ParseText(source,CSharpParseOptions.Default.WithPreprocessorSymbols(defines));
        Assert.DoesNotContain(tree.GetDiagnostics(),d => d.Severity == DiagnosticSeverity.Error);
        Assert.Empty(MissingHeaders(tree.GetRoot(),path));
        var tokens = tree.GetRoot().DescendantTokens().Where(t => t.Text.Length > 0).ToArray();
        var locals = tokens.Where(t => t.IsKind(SyntaxKind.IdentifierToken) &&
            t.Parent is ParameterSyntax or VariableDeclaratorSyntax or ForEachStatementSyntax)
            .Select(t => t.Text).ToHashSet(StringComparer.Ordinal);
        return new(path,tokens.Select(t => ($"{t.RawKind}|{(locals.Contains(t.Text) ? "$local" : t.Text)}",
            t.GetLocation().GetLineSpan().StartLinePosition.Line+1)).ToArray());
    }

    private static IEnumerable<Copy> Copies(IEnumerable<Stream> streams,int minimum)
    {
        var symbols = new Dictionary<string,char>(StringComparer.Ordinal);
        char Intern(string key)
        {
            if (!symbols.TryGetValue(key,out var result)) symbols.Add(key,result=checked((char)symbols.Count));
            return result;
        }
        var seen = new Dictionary<string,List<(Stream Stream,string Data,int At)>>(StringComparer.Ordinal);
        foreach (var stream in streams)
        {
            var data = new string(stream.Tokens.Select(t => Intern(t.Key)).ToArray());
            for (int i=0;i+minimum<=data.Length;i++)
            {
                var window = data.Substring(i,minimum);
                if (!seen.TryGetValue(window,out var hits)) seen.Add(window,hits=[]);
                foreach (var (other,prior,j) in hits)
                {
                    if (i>0 && j>0 && data[i-1] == prior[j-1]) continue;
                    int count = minimum;
                    while (i+count<data.Length && j+count<prior.Length && data[i+count]==prior[j+count]) count++;
                    yield return new(other.File,other.Tokens[j].Line,stream.File,stream.Tokens[i].Line,count);
                }
                hits.Add((stream,data,i));
            }
        }
    }

    [Fact]
    public void CopyDetectionNormalizesRenamedLocalsAndRespectsThreshold()
    {
        var first = Parse("one","int F(int a) { return a + 1; }",[]);
        var second = Parse("two","int F(int b) { return b + 1; }",[]);
        Assert.Single(Copies([first,second],first.Tokens.Length));
        Assert.Empty(Copies([first,second],first.Tokens.Length+1));
    }
}
