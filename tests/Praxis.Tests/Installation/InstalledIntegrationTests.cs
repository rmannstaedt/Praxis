using System.IO;
using Praxis.Engine;
using Xunit;

namespace Praxis.Tests;

// Exercises actual installer and client binaries when the caller provides isolated test inputs.
public sealed class InstalledIntegrationTests
{
    public static bool SetupEnabled => Environment.GetEnvironmentVariable("PRAXIS_VERIFY_SETUP") == "1";
    public static bool ClientsEnabled => Environment.GetEnvironmentVariable("PRAXIS_VERIFY_CODING_TOOLS") == "1";

    [Fact(Skip = "Set PRAXIS_VERIFY_SETUP=1 after building the isolated installers.",SkipUnless = nameof(SetupEnabled))]
    public void IsolatedSetupUpgradesRepairsAndUninstalls()
    {
        var launch = Environment.GetEnvironmentVariable("PRAXIS_VERIFY_SETUP_LAUNCH") == "1";
        SetupVerification.Run(Repository.Root,launch);
    }

    [Fact(Skip = "Set PRAXIS_VERIFY_SETUP=1 after building the 1.9.9 and current isolated installers.",SkipUnless = nameof(SetupEnabled))]
    public void IsolatedSetupRunsLegacyRepairOnlyOn199Upgrade() => SetupVerification.RunLegacyUpgrade(Repository.Root);

    [Fact(Skip = "Set PRAXIS_VERIFY_SETUP=1 with the 1.9.10 and current isolated installers.",SkipUnless = nameof(SetupEnabled))]
    public void IsolatedSetupUpgradesFrom1910WithoutRepeatingRepair() => SetupVerification.RunOwnerUpgrade(Repository.Root);

    [Fact(Skip = "Requires 1.9.11 and topic trial installers.",SkipUnless = nameof(TopicSetupEnabled))]
    public void IsolatedSetupUpgradesFrom1911ToTopics() => SetupVerification.RunTopicUpgrade(Repository.Root);

    [Fact(Skip = "Requires the retained private 1.8.0 trial and a build bundling 1.8.0.",SkipUnless = nameof(PrivateBundleSetupEnabled))]
    public void IsolatedSetupReplacesEarlierPrivateBundle() => SetupVerification.RunPrivateBundleReplacement(Repository.Root);

    [Fact(Skip = "Requires the earlier 1.10.0 trial and the current trial bundling 1.8.1.",SkipUnless = nameof(SameVersionSetupEnabled))]
    public void IsolatedSetupReplacesManagerWithNewerBundledKit() => SetupVerification.RunBundledKitUpgrade(Repository.Root);

    public static bool PrivateBundleSetupEnabled => SetupEnabled && Bundle.BuiltIn.Version == "1.8.0";
    public static bool SameVersionSetupEnabled => SetupEnabled && Bundle.BuiltIn.Version == "1.8.1";

    public static bool TopicSetupEnabled => SetupEnabled && Bundle.BuiltIn.Data.SchemaVersion == 3;

    [Fact(Skip = "Set PRAXIS_VERIFY_CODING_TOOLS=1 and provide the two client executables.",SkipUnless = nameof(ClientsEnabled))]
    public void NativeClientsDiscoverInstalledSkillsAcrossChanges() =>
        ClientIntegrationVerification.Run(Executable("PRAXIS_CODEX_EXE"),Executable("PRAXIS_CLAUDE_EXE"));

    private static string Executable(string input)
    {
        var path = Environment.GetEnvironmentVariable(input);
        Assert.True(!string.IsNullOrEmpty(path) && Path.IsPathFullyQualified(path) && File.Exists(path),
            $"Provide an absolute path to the executable in {input}.");
        return path;
    }
}
