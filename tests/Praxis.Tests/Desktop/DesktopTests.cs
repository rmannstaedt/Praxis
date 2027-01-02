using Praxis.Engine;
using Praxis.Desktop;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Xunit;

namespace Praxis.Tests;

// Exercises WPF interactions to verify visible state follows actual project and draft changes.
public sealed class DesktopTests(DesktopFixture fixture) : IClassFixture<DesktopFixture>
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ScanPreviewAndApplyNeedNoClientLaunch(bool clientsPresent) => fixture.Run(lab =>
    {
        var commands = Directory.CreateDirectory(Path.Combine(lab,"Client commands")).FullName;
        var sentinel = Path.Combine(commands,"client-launched.txt");
        if (clientsPresent)
        {
            // These represent the supported npm command layout. A launch would leave a trace.
            foreach (var (command,package) in new[] { ("codex","@openai/codex"),("claude","@anthropic-ai/claude-code") })
            {
                var packages = Directory.CreateDirectory(Path.Combine(commands,"node_modules",package)).FullName;
                File.WriteAllText(Path.Combine(packages,"package.json"),"{}");
                File.WriteAllText(Path.Combine(commands,command + ".cmd"),$"@echo launched > \"{sentinel}\"\r\n");
            }
        }
        var detected = CodingToolDetection.Find([commands],false);
        Assert.Equal(clientsPresent ? CodingTools.Supported : [],detected);
        var project = Directory.CreateDirectory(Path.Combine(lab,"Project")).FullName;
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        store.Load();
        store.Save(WorkspaceSettings.Empty with
        {
            Projects = [project],
            CodingTools = CodingToolPreferences.Initial with { ManualTools = [..CodingTools.Supported] }
        });
        var window = new MainWindow(store,detectTools:() => CodingToolDetection.Find([commands],false));
        Await(window.StartAsync());
        var row = Assert.Single(window.Rows.Items.Cast<ProjectRow>());
        Assert.Equal(project,row.Root);
        Assert.Equal(clientsPresent ? [] : CodingTools.Supported,row.UndetectedToolChoices);
        row.SetTools(CodingTools.Supported);
        // The actual Manager review and Engine apply operate on files with either detection result.
        var manager = new Manager(Bundle.BuiltIn);
        var review = ReviewItem.Prepare(manager,row,Operation.Update);
        Assert.True(review.Ready,review.Detail);
        manager.Apply(review.Preview!);
        Await(window.ScanAsync());
        Assert.Equal(CodingTools.Supported,manager.Inspect(project).InstalledTools);
        Assert.False(File.Exists(sentinel));
    });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void NestedInstallationPreviewNamesBothConflictingPaths(bool childFirst) => fixture.Run(lab =>
    {
        var parent = Directory.CreateDirectory(Path.Combine(lab,"Parent project")).FullName;
        var child = Directory.CreateDirectory(Path.Combine(parent,"Child project")).FullName;
        Directory.CreateDirectory(Path.Combine(parent,".git","refs","heads"));
        File.WriteAllText(Path.Combine(parent,".git","HEAD"),"ref: refs/heads/main\n");
        var installed = childFirst ? child : parent;
        var selected = childFirst ? parent : child;
        var manager = new Manager(Bundle.BuiltIn);
        manager.Apply(manager.PlanSkills(installed,["plan-runner"],[CodingTools.Codex]));
        var row = new ProjectRow(manager,selected);
        row.SetSkills(["plan-runner"]);
        var review = ReviewItem.Prepare(manager,row,Operation.Update);
        var dialog = new ReviewWindow([review],Operation.Update,manager.Kit.Id);
        var displayed = Assert.Single(dialog.Reviews);
        Assert.False(displayed.Ready);
        Assert.False(dialog.Confirm.IsEnabled);
        Assert.Contains("Codex",displayed.Detail);
        foreach (var root in new[] { installed,selected })
            Assert.Contains(root.Replace('\\','/') + "/.agents/skills/plan-runner/SKILL.md",
                displayed.Detail.Replace('\\','/'),StringComparison.OrdinalIgnoreCase);
        Assert.Null(manager.Inspect(selected).Version);
        Assert.Equal(manager.Kit.Version,manager.Inspect(installed).Version);
    });

    [Fact]
    public void AdvisoryRouteWarningsRemainInRefreshedReviewDescriptions() => fixture.Run(lab =>
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Project")).FullName;
        var control = Path.Combine(path,"AGENTS.override.md");
        File.WriteAllBytes(control,[0xff,0xff]);
        var manager = new Manager(Bundle.BuiltIn);
        var row = new ProjectRow(manager,path);
        var review = ReviewItem.Prepare(manager,row,Operation.Update);
        Assert.True(review.Ready,review.Detail);
        var warning = Assert.Single(review.Preview!.RouteWarnings,warning => warning.Contains(control,StringComparison.OrdinalIgnoreCase));
        Assert.Contains(warning,review.Detail);
        var refreshed = manager.Refresh(review.Preview!);
        Assert.True(refreshed.CanApply);
        // Conflict resolution and assessment preparation use this shared description.
        var (_,detail) = ReviewItem.DescribeOperation(refreshed,Operation.Update);
        Assert.Contains(warning,detail);
        Assert.Equal(1,detail.Split(warning,StringSplitOptions.None).Length - 1);
    });

    [Fact]
    public void UpdateChecksAreOptionalAndNotifyWithoutInstalling() => fixture.Run(lab =>
    {
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        using var handler = new UpdateReply();
        using var http = new System.Net.Http.HttpClient(handler);
        var checker = new ManagerUpdateCheck(http);
        var first = new MainWindow(store,updateCheck:checker);
        Await(first.CheckStartupUpdateAsync());
        Assert.False(first.StartupUpdatesItem.IsChecked);
        Assert.Equal(0,handler.Requests);
        Assert.Equal(Visibility.Collapsed,first.ManagerUpdateNotice.Visibility);
        first.SetStartupUpdatePreference(true);
        var second = new MainWindow(store,updateCheck:checker);
        Assert.True(second.StartupUpdatesItem.IsChecked);
        Await(second.CheckStartupUpdateAsync());
        Await(second.CheckStartupUpdateAsync());
        Assert.Equal(1,handler.Requests);
        Assert.Equal(Visibility.Visible,second.ManagerUpdateNotice.Visibility);
        Assert.Equal(Visibility.Visible,second.ManagerReleasePage.Visibility);
        Assert.Contains("download the installer manually",second.ManagerUpdateMessage.Text);
        Await(second.CheckManagerUpdateAsync(manual:true));
        Assert.Equal(2,handler.Requests);
        Assert.False(File.Exists(store.Location));
    });

    // Supplies a newer release without starting the browser, network or installer.
    private sealed class UpdateReply(string? response = null) : System.Net.Http.HttpMessageHandler
    {
        internal int Requests { get; private set; }
        protected override Task<System.Net.Http.HttpResponseMessage> SendAsync(System.Net.Http.HttpRequestMessage request,CancellationToken cancellationToken)
        {
            Requests++;
            Assert.Equal(ManagerUpdateCheck.Latest,request.RequestUri);
            const string release = """
                {"tag_name":"v99.0.0","draft":false,"prerelease":false,"html_url":"https://github.com/rmannstaedt/Praxis/releases/tag/v99.0.0","assets":[{"name":"PraxisManager-99.0.0-x64.exe","state":"uploaded","size":123}]}
                """;
            return Task.FromResult(new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new System.Net.Http.StringContent(response ?? release) });
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StartupDoesNotAnnounceCurrentOrUnavailableRelease(bool current) => fixture.Run(lab =>
    {
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        store.SaveUpdatePreference(true);
        using var handler = new UpdateReply(current ? "{\"tag_name\":\"v1.0.0\",\"draft\":false,\"prerelease\":false}" : "invalid json");
        using var http = new System.Net.Http.HttpClient(handler);
        var window = new MainWindow(store,updateCheck:new ManagerUpdateCheck(http));
        Await(window.CheckStartupUpdateAsync());
        Assert.Equal(1,handler.Requests);
        Assert.Equal(Visibility.Collapsed,window.ManagerUpdateNotice.Visibility);
        window.SetStartupUpdatePreference(false);
        Await(window.CheckManagerUpdateAsync(manual:true));
        Assert.Equal(2,handler.Requests);
        Assert.Equal(Visibility.Visible,window.ManagerUpdateNotice.Visibility);
        Assert.Equal(Visibility.Collapsed,window.ManagerReleasePage.Visibility);
    });

    [Fact]
    public void InFlightUpdateCheckReturnsControlAndSuppressesAnotherRequest() => fixture.Run(lab =>
    {
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        string project = Directory.CreateDirectory(Path.Combine(lab,"Empty project")).FullName;
        string local = Path.Combine(project,"notes.txt");
        File.WriteAllText(local,"User-owned notes.");
        store.Load();
        store.Save(WorkspaceSettings.Empty with { Projects = [project] });
        store.SaveUpdatePreference(true);
        using var handler = new DeferredUpdateReply();
        using var http = new System.Net.Http.HttpClient(handler);
        var window = new MainWindow(store,updateCheck:new ManagerUpdateCheck(http));
        Task first = window.CheckStartupUpdateAsync();
        Assert.False(first.IsCompleted);
        Assert.False(window.CheckUpdatesItem.IsEnabled);
        Assert.True(window.CheckManagerUpdateAsync(manual:true).IsCompletedSuccessfully);
        Assert.Equal(1,handler.Requests);
        Await(window.StartAsync());
        Assert.False(first.IsCompleted);
        Assert.Equal([project],new WorkspaceStore(Path.GetDirectoryName(store.Location)!).Load().Projects);
        Assert.Equal("User-owned notes.",File.ReadAllText(local));
        handler.Complete();
        Await(first);
        Assert.True(window.CheckUpdatesItem.IsEnabled);
        Assert.Equal(Visibility.Collapsed,window.ManagerUpdateNotice.Visibility);
        Assert.Equal([project],new WorkspaceStore(Path.GetDirectoryName(store.Location)!).Load().Projects);
        Assert.Equal("User-owned notes.",File.ReadAllText(local));
    });

    [Fact]
    public void InvalidStartupPreferenceDoesNotRequestMetadata() => fixture.Run(lab =>
    {
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        store.SaveUpdatePreference(true);
        File.WriteAllText(store.UpdatePreferenceLocation,"invalid");
        using var handler = new UpdateReply();
        using var http = new System.Net.Http.HttpClient(handler);
        var checker = new ManagerUpdateCheck(http);
        var window = new MainWindow(store,updateCheck:checker);
        Await(window.CheckStartupUpdateAsync());
        Assert.False(window.StartupUpdatesItem.IsChecked);
        Assert.Equal(0,handler.Requests);
        store.SaveUpdatePreference(true);
        using var locked = File.Open(store.UpdatePreferenceLocation,FileMode.Open,FileAccess.ReadWrite,FileShare.None);
        var unreadable = new MainWindow(store,updateCheck:checker);
        Await(unreadable.CheckStartupUpdateAsync());
        Assert.False(unreadable.StartupUpdatesItem.IsChecked);
        Assert.Equal(0,handler.Requests);
    });

    // Keeps a controlled metadata request outstanding until the offscreen test releases it.
    private sealed class DeferredUpdateReply : System.Net.Http.HttpMessageHandler
    {
        private readonly TaskCompletionSource<System.Net.Http.HttpResponseMessage> pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal int Requests { get; private set; }
        protected override Task<System.Net.Http.HttpResponseMessage> SendAsync(System.Net.Http.HttpRequestMessage request,CancellationToken cancellationToken)
        {
            Requests++;
            return pending.Task.WaitAsync(cancellationToken);
        }
        internal void Complete() => pending.SetResult(new(System.Net.HttpStatusCode.ServiceUnavailable));
    }

    private static MainWindow Open(WorkspaceStore store) => new(store,() => [..CodingTools.Supported]);

    private static readonly string[] Names = ["Audio catalogue","Client portal","Document tools","Library service","Notes","Photo archive","Studio"];

    [Fact]
    public void HeaderFitsTaglineBetweenBrandAndFrameworkControls() => fixture.Run(lab =>
    {
        var window = Open(new WorkspaceStore(Path.Combine(lab,"Settings")));
        Await(window.StartAsync());
        const string message = "AI ENGINEERING FOR SOFTWARE TEAMS";
        Assert.Equal(message,AutomationProperties.GetName(window.Tagline));
        Assert.Equal(message,window.Tagline.Text.Replace("\u200A",""));
        Assert.Equal(TextWrapping.NoWrap,window.Tagline.TextWrapping);
        Assert.False(window.Tagline.Focusable);

        void Check(int width,Visibility expected)
        {
            var surface = (Grid)window.Content;
            surface.Measure(new Size(width,720));
            surface.Arrange(new Rect(0,0,width,720));
            surface.UpdateLayout();
            double Left(FrameworkElement element) => element.TranslatePoint(new Point(),surface).X;
            double rightOfBrand = Left(window.Brand) + window.Brand.ActualWidth;
            var framework = (FrameworkElement)window.ReleaseSource.Parent;
            Assert.Equal(74,window.TaglineSpace.ActualHeight + 20);
            Assert.True(rightOfBrand < Left(framework));
            Assert.True(Left(framework) + framework.ActualWidth <= Left(window.ManageFrameworks));
            Assert.True(Left(window.SettingsButton) + window.SettingsButton.ActualWidth <= width);
            Assert.Equal(expected,window.Tagline.Visibility);
            if (expected == Visibility.Hidden) return;
            double leftGap = Left(window.Tagline) - rightOfBrand;
            double rightGap = Left(framework) - Left(window.Tagline) - window.Tagline.ActualWidth;
            Assert.True(leftGap >= 21 && rightGap >= 43);
            Assert.InRange(Math.Abs(2 * leftGap - rightGap),0,2);
            double Baseline(TextBlock text) => text.TranslatePoint(new Point(0,text.BaselineOffset),surface).Y;
            Assert.InRange(Math.Abs(Baseline(window.Edition) - Baseline(window.Tagline)),0,1);
        }

        Check(1220,Visibility.Visible);
        Check(980,Visibility.Hidden);
        Check(1220,Visibility.Visible);
        Check(1190,Visibility.Visible);
        var standard = window.Tagline.TranslatePoint(new Point(),window.Brand).X;
        window.ReleaseSource.Text = "Framework release: Extended team guidance and policy";
        Check(1190,Visibility.Visible);
        Assert.True(window.Tagline.TranslatePoint(new Point(),window.Brand).X < standard);
        Check(1060,Visibility.Hidden);
        window.ReleaseSource.Text = "Framework release";
        Check(1060,Visibility.Visible);
        window.ReleaseSource.Text = "QA";
        Check(980,Visibility.Visible);
    });

    private static void PrepareProjectFolders(string lab)
    {
        foreach (var name in Names)
        {
            var path = Directory.CreateDirectory(Path.Combine(lab,name)).FullName;
            File.WriteAllText(Path.Combine(path,name + ".slnx"),"<Solution/>");
        }
    }

    [Fact]
    public void ProjectsAndSelectionFollowWorkspaceAndFilesystemChanges() => fixture.Run(lab =>
    {
        var manager = new Manager(Bundle.BuiltIn);
        var names = Names;
        PrepareProjectFolders(lab);
        var project = Path.Combine(lab,names[0]);
        manager.Apply(manager.Plan(project,["ui"]));
        var conflict = Path.Combine(lab,names[3]);
        manager.Apply(manager.Plan(conflict));
        File.AppendAllText(Path.Combine(conflict,Repository.Shared + "/start.md"),"local");
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        var initial = Open(store);
        Await(initial.StartAsync());
        Assert.True(initial.UsingIncludedFramework,initial.Notice.Text);
        Assert.Equal("Praxis by Mannstaedt",initial.Title);
        Assert.Equal("Praxis",initial.BrandName.Text);
        Assert.Equal("by Mannstaedt",initial.BrandByline.Text);
        Assert.Equal($"v. {Repository.ManagerVersion.ToString(3)}",initial.Edition.Text);
        Assert.Equal(Bundle.BuiltIn.Version,initial.Release.Text);
        Assert.Equal("Framework release",initial.ReleaseSource.Text);
        Assert.Equal("Appl_y framework…",initial.Review.Content);
        Assert.StartsWith("Included framework\n",Assert.IsType<string>(initial.Release.Tag));
        Assert.IsAssignableFrom<BitmapSource>(initial.Icon);
        Assert.Equal(new[] {"_Coding tools…","_User manual","Administrator's _guide","Check for up_dates","Check for updates at _startup","_About"},
            initial.SettingsButton.ContextMenu.Items.OfType<MenuItem>().Select(item => (string)item.Header));
        var about = new AboutWindow();
        Assert.Equal("About Praxis by Mannstaedt",about.Title);
        Assert.Equal(initial.BrandName.Text,about.BrandName.Text);
        Assert.Equal(initial.BrandByline.Text,about.BrandByline.Text);
        Assert.Equal(initial.Edition.Text,about.Edition.Text);
        Assert.Equal($"Included framework {Bundle.BuiltIn.Version}",about.Versions.Text);
        Assert.Equal("View license",Assert.IsType<Run>(Assert.Single(about.ViewLicense.Inlines)).Text);
        var licenses = new LicenseWindow();
        Assert.Equal(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"LICENSE")),licenses.PraxisLicense.Text);
        Assert.Contains("Praxis Professional License 1.0",licenses.PraxisLicense.Text);
        Assert.Equal(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"YamlDotNet-LICENSE.txt")),licenses.YamlLicense.Text);
        Assert.True(licenses.PraxisLicense.IsReadOnly && licenses.YamlLicense.IsReadOnly);
        foreach (var filename in new[] {ManagerDocuments.UserManual,ManagerDocuments.AdministratorsGuide})
            Assert.Equal("%PDF-"u8.ToArray(),File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,filename))[..5]);
        Render(about,520,316,"about");
        Render(licenses,680,540,"licenses");
        Assert.Empty(initial.Rows.Items);
        Assert.False(initial.Review.IsEnabled);
        Assert.False(File.Exists(store.Location));
        Render(initial,1190,720,"first-start");
        Assert.InRange(initial.Surface.RowDefinitions[0].ActualHeight,73.5,74.5);
        Await(initial.SaveChoicesAsync(WorkspaceSettings.Empty with { Folders = [lab] }));
        Assert.Equal(names.Length,initial.Rows.Items.Count);
        initial.Rows.SelectedItem = initial.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
        Assert.Equal(Visibility.Visible,initial.Uninstall.Visibility);
        var history = Manager.History(project);
        var movedHistory = Path.Combine(lab,"Offline history");
        Directory.Move(history,movedHistory);
        Await(initial.ScanAsync());
        Assert.Equal(project,Assert.IsType<ProjectRow>(initial.Rows.SelectedItem).Root);
        Assert.True(initial.Review.IsEnabled);
        Assert.Equal($"Preview for {names[0]}",initial.Selection.Text);
        Assert.Contains("Uninstall can remove Praxis",initial.Previous.Text);
        Assert.Equal(Visibility.Visible,initial.Uninstall.Visibility);
        var withoutHistory = Assert.IsType<ProjectRow>(initial.Rows.SelectedItem);
        Assert.True(CheckToolPicker(initial,withoutHistory).IsEnabled);
        Assert.True(initial.Undo.IsEnabled);
        var fallback = ReviewItem.Prepare(manager,withoutHistory,Operation.Rollback);
        Assert.True(fallback.Ready,fallback.Detail);
        Assert.Equal(Operation.Uninstall,fallback.Preview!.Operation);
        Assert.Contains("previous installation record is unavailable",fallback.Detail);
        var rollbackReview = new ReviewWindow([fallback],Operation.Rollback,manager.Kit.Id);
        Assert.Equal("Uninstall Praxis",rollbackReview.Confirm.Content);
        rollbackReview.Close();
        var removal = ReviewItem.Prepare(manager,withoutHistory,Operation.Uninstall);
        Assert.True(removal.Ready,removal.Detail);
        Assert.Contains("The original installation history is missing",removal.Detail);
        Assert.Null(initial.FindName("Locate"));
        Directory.Move(movedHistory,history);
        Await(initial.ScanAsync());
        Assert.Equal(Visibility.Visible,initial.Uninstall.Visibility);
        var saved = File.ReadAllBytes(store.Location);
        Await(initial.SaveChoicesAsync(WorkspaceSettings.Empty with { Folders = [Path.GetPathRoot(lab)!] }));
        Assert.Equal(Visibility.Collapsed,initial.PreferenceWarning.Visibility);
        Assert.Contains("folder",initial.Notice.Text);
        Assert.Equal(names.Length,initial.Rows.Items.Count);
        Assert.Equal(saved,File.ReadAllBytes(store.Location));
        var window = Open(new WorkspaceStore(Path.Combine(lab,"Settings")));
        Await(window.StartAsync());
        Assert.Equal(names.Length,window.Rows.Items.Count);
        var rows = window.Rows.Items.Cast<ProjectRow>().ToArray();
        Assert.Equal("Standards update",rows[0].Status);
        Assert.Equal("Standards update · Local edits",rows[3].Status);
        VerifyApplyTargets(window,rows);
        window.SelectAll.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.All(rows,row => Assert.True(row.Checked));
        Assert.True(window.Undo.IsEnabled);
        window.ClearSelection.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.All(rows,row => Assert.False(row.Checked));
        window.Search.Text = "Client portal";
        Assert.Single(window.Rows.Items.Cast<ProjectRow>());
        window.SelectAll.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Single(rows,r => r.Checked);
        window.Search.Clear();
        window.Rows.SelectedIndex = 1;
        var skillOptions = window.SkillList.Children.OfType<CheckBox>().ToDictionary(box => (string)box.Tag);
        Assert.Equal(manager.Kit.Skills.Length,skillOptions.Count);
        Assert.All(skillOptions.Values,box =>
        {
            Assert.True(box.IsEnabled);
            Assert.True(box.IsChecked);
            Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(box)));
            Assert.Equal(Assert.IsType<string>(box.ToolTip),AutomationProperties.GetHelpText(box));
            Assert.True(ToolTipService.GetShowOnDisabled(box));
        });
        var uiReview = skillOptions["ui-review"];
        uiReview.IsChecked = false;
        uiReview.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
        Assert.DoesNotContain("ui-review",rows[1].Skills);
        Assert.True(window.Review.IsEnabled);
        rows[2].Checked = true;
        window.Rows.SelectedIndex = 2;
        var codeReview = window.SkillList.Children.OfType<CheckBox>().Single(b => (string)b.Tag=="code-review");
        codeReview.IsChecked = false;
        codeReview.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
        Assert.DoesNotContain("code-review",rows[2].Skills);
        window.Rows.SelectedIndex = 1;
        Assert.Equal("2 of 7 selected",window.Selection.Text);
        var reviews = rows.Where(p => p.Checked).Select(p => ReviewItem.Prepare(manager,p,Operation.Update)).ToArray();
        var preview = new ReviewWindow(reviews,Operation.Update,manager.Kit.Id);
        Assert.All(reviews,item => Assert.True(item.HasFiles));
        Assert.All(reviews,item => Assert.Contains(@"%LOCALAPPDATA%\Praxis by Mannstaedt\Manager\History\v3\",item.Detail));
        Assert.Equal("Apply to 2 projects",preview.Confirm.Content);
        Assert.False(File.Exists(Path.Combine(rows[1].Root,".agents/framework.lock.json")));
        var local = new ReviewWindow([ReviewItem.Prepare(manager,rows[3],Operation.Update)],Operation.Update,manager.Kit.Id);
        Assert.True(local.Confirm.IsEnabled);
        Render(local,870,640,"local-edits");
        var card = Assert.IsType<ContentPresenter>(local.Items.ItemContainerGenerator.ContainerFromIndex(0));
        var copyChoice = Assert.IsType<CheckBox>(local.Items.ItemTemplate.FindName("LocalCopyChoice",card));
        Assert.True(copyChoice.IsChecked);
        copyChoice.IsChecked = false;
        Assert.False(local.Reviews.Single().BackUpLocalEdits);
        Assert.Equal("Replace",Assert.Single(local.Reviews.Single().EditedFiles).LocalEffect);
        local.Close();
        var undo = new ReviewWindow([ReviewItem.Prepare(manager,rows[0],Operation.Rollback)],Operation.Rollback,manager.Kit.Id);
        Assert.Equal("Roll back 1 project",undo.Confirm.Content);
        Render(window,1190,768,"projects");
        VerifyProjectColours(window,rows,about);
        Render(window,980,620,"compact");
        Render(preview,870,640,"review");
        var other = new WorkspaceStore(Path.GetDirectoryName(store.Location)!);
        var existing = other.Load();
        other.Save(existing with { Folders = [lab,project] });
        Await(window.SaveChoicesAsync(existing));
        Assert.Equal(Visibility.Visible,window.PreferenceWarning.Visibility);
        Assert.Equal(Visibility.Collapsed,window.ResetPreferences.Visibility);
        Await(window.StartAsync());
        Assert.Equal(Visibility.Collapsed,window.PreferenceWarning.Visibility);
        Assert.Equal("2 of 7 selected",window.Selection.Text);
        Assert.DoesNotContain("ui-review",window.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[1]).Skills);
        using (File.Open(store.Location,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
        {
            Await(window.StartAsync());
            Assert.Equal("2 of 7 selected",window.Selection.Text);
            Assert.DoesNotContain("code-review",window.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[2]).Skills);
        }
        Await(window.StartAsync());
        var scanCancelled = window.ScanAsync();
        window.CancelScan();
        Await(scanCancelled);
        Assert.Contains("cancelled",window.Notice.Text);
        Assert.False(window.Review.IsEnabled);
        Await(window.ScanAsync());
        Assert.Equal("2 of 7 selected",window.Selection.Text);
        Assert.True(window.Review.IsEnabled);
        var manual = Directory.CreateDirectory(Path.Combine(project,"Custom nested project")).FullName;
        File.WriteAllText(Path.Combine(manual,"CLAUDE.md"),"local instructions");
        var pin = File.ReadAllBytes(Path.Combine(project,".agents/framework.lock.json"));
        Await(window.AddProjectsAsync([manual,manual]));
        var manualRow = window.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
        Assert.Equal("Claude Code",manualRow.Detected);
        Assert.Equal(8,window.Rows.Items.Count);
        Await(window.RemoveProjectAsync(project));
        Assert.Equal(7,window.Rows.Items.Count);
        Assert.DoesNotContain(window.Rows.Items.Cast<ProjectRow>(),r => r.Root == project);
        Assert.Equal(pin,File.ReadAllBytes(Path.Combine(project,".agents/framework.lock.json")));
        var again = Open(new WorkspaceStore(Path.GetDirectoryName(store.Location)!));
        Await(again.StartAsync());
        Assert.Equal(7,again.Rows.Items.Count);
        Assert.Single(again.Rows.Items.Cast<ProjectRow>(),r => r.Root == manual);
        Assert.DoesNotContain(again.Rows.Items.Cast<ProjectRow>(),r => r.Root == project);
        Await(again.AddProjectsAsync([project]));
        Assert.Equal(8,again.Rows.Items.Count);
        Assert.Equal(pin,File.ReadAllBytes(Path.Combine(project,".agents/framework.lock.json")));
        Render(again,1220,780,"inventory");
        var activeProject = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
        activeProject.Checked = true;
        activeProject.SetSkills(["architecture-review"]);
        using (File.Open(Path.Combine(project,".agents/framework.lock.json"),FileMode.Open,FileAccess.Read,FileShare.None))
        {
            Await(again.ScanAsync());
            Assert.False(again.Review.IsEnabled);
            var neighbor = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[1]);
            var touched = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[2]);
            neighbor.SetSkills(["domain-analysis"]);
            neighbor.Checked = true;
            manager.Apply(manager.Plan(touched.Root));
            Await(again.RefreshAfterApplyAsync());
            var retained = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[1]);
            Assert.True(retained.Checked);
            Assert.Equal(["domain-analysis"],retained.Skills);
            manager.Apply(manager.Undo(touched.Root));
            Await(again.RefreshAfterApplyAsync());
        }
        Await(again.ScanAsync());
        var resumed = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
        Assert.True(resumed.Checked);
        Assert.Equal(["architecture-review"],resumed.Skills);
    });

    [Fact]
    public void MissingHistoryCanReviewAnOlderReleaseAndCompareTheAvailableGuidanceBackup() => fixture.Run(lab =>
    {
        var manager = new Manager(Bundle.BuiltIn);
        var path = Directory.CreateDirectory(Path.Combine(lab,"With previous guidance")).FullName;
        File.WriteAllText(Path.Combine(path,"AGENTS.md"),"Use the project verification instructions.");
        manager.Apply(manager.PlanSkills(path,["plan-runner"],[CodingTools.Codex],replaceGuidance:true));
        Directory.Move(Manager.History(path),Path.Combine(lab,"Offline history"));
        var older = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.6","manifest.json")));
        var row = new ProjectRow(older,path);
        var item = ReviewItem.Prepare(older,row,Operation.Rollback);
        Assert.True(item.Ready,item.Detail);
        Assert.Equal(Operation.Downgrade,item.Preview!.Operation);
        Assert.Equal("1.7.6",item.Preview.Target);
        Assert.Contains("previous installation record is unavailable",item.Detail);
        var review = new ReviewWindow([item],Operation.Rollback,older.Kit.Id);
        Assert.Equal("Install older release",review.Confirm.Content);
        review.Close();

        var filename = Assert.Single(row.GuidanceBackups);
        var pair = GuidanceDocuments.CompareBackup(older,row.Info,filename);
        var viewer = new ProjectRoutingWindow(path,row.Name,filename,pair.Active,pair.Backup);
        Assert.Equal("Current _AGENTS.md",viewer.CurrentLabel.Content);
        Assert.Equal("AGENTS.bak",viewer.ProposedLabel.Content);
        Assert.Contains("record is unavailable",viewer.Summary.Text);
        Assert.Equal("Use the project verification instructions.",viewer.Proposed.Text);
        Assert.Equal(pair.Active,File.ReadAllText(Path.Combine(path,"AGENTS.md")));
        viewer.Close();
    });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UpgradeKeepsManuallyReviewedInstructionsWithoutRequiringSavedReview(bool editGeneratedParagraph) => fixture.Run(lab =>
    {
        Manager Release(string version) => new(Bundle.Open(Path.Combine(Repository.Root,"kits",version,"manifest.json")));
        var older = Release("1.8.0");
        var newer = Release("1.8.1");
        var path = Directory.CreateDirectory(Path.Combine(lab,"Manual instructions")).FullName;
        var file = Path.Combine(path,"AGENTS.md");
        File.WriteAllText(file,"Use the project verification instructions.");
        older.Apply(older.PlanSkills(path,["ui-review"],[CodingTools.Codex],replaceGuidance:true));
        var original = File.ReadAllText(file);
        var manual = editGeneratedParagraph
            ? original.Replace("For engineering workflows","For my workflows")
            : "For interface work, use .agents/skills/ui-review/SKILL.md.\n" + original;
        File.WriteAllText(file,manual);
        var row = new ProjectRow(newer,path);
        Assert.True(row.PendingGuidanceReview);
        Assert.Null(row.Info.Conflict);
        var item = ReviewItem.Prepare(newer,row,Operation.Update);
        Assert.True(item.Ready,item.Detail);
        Assert.Equal(editGeneratedParagraph,item.Preview!.PreservesGuidance);
        if (editGeneratedParagraph) Assert.Contains("keep your current AGENTS.md",item.Detail);
        Assert.DoesNotContain(item.Files,file => file.Name == "AGENTS.md");
        var another = Directory.CreateDirectory(Path.Combine(lab,"New project")).FullName;
        File.WriteAllText(Path.Combine(another,"AGENTS.md"),"This project has its own instructions.");
        var replacement = ReviewItem.Prepare(newer,new ProjectRow(newer,another),Operation.Update);
        Assert.True(replacement.Preview!.ReplacesGuidance);
        var review = new ReviewWindow([item,replacement],Operation.Update,newer.Kit.Id);
        Render(review,760,480,"edited-guidance-upgrade");
        Assert.True(review.Confirm.IsEnabled);
        if (editGeneratedParagraph) Assert.Contains("projects marked to keep AGENTS.md",review.Footer.Text);
        newer.Apply(item.Preview!);
        Assert.Equal("1.8.1",newer.Inspect(path).Version);
        Assert.Equal(manual,File.ReadAllText(file));
        review.Close();
    });

    [Fact]
    public void UninstallConflictShowsTheRequiredActionWithFileDecisionsClosed() => fixture.Run(lab =>
    {
        var manager = new Manager(Bundle.BuiltIn);
        var path = Directory.CreateDirectory(Path.Combine(lab,"Conflict preview")).FullName;
        const string retired = ".ai/skills/old-review/SKILL.md";
        var file = Path.Combine(path,retired);
        var directory = Directory.CreateDirectory(Path.GetDirectoryName(file)!).FullName;
        File.WriteAllText(file,"---\nname: code-review\ndescription: Old local workflow\n---\nRun the old review.");
        manager.Apply(manager.PlanSkills(path,["code-review"],[CodingTools.Codex]));
        const string current = "Project-owned file at the previous workflow's path.";
        File.WriteAllText(file,current);
        var item = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Uninstall);
        Assert.False(item.Ready);
        Assert.True(item.Files.Length > 20);
        var review = new ReviewWindow([item],Operation.Uninstall,manager.Kit.Id);
        Render(review,760,480,"uninstall-conflict");
        var row = Assert.IsType<ContentPresenter>(review.Items.ItemContainerGenerator.ContainerFromIndex(0));
        var decisions = Assert.IsType<Expander>(review.Items.ItemTemplate.FindName("FileDecisions",row));
        decisions.IsExpanded = false;
        Render(review,760,480,"uninstall-conflict");
        var selected = Assert.IsType<ConflictReview>(review.ConflictFiles.SelectedItem);
        Assert.Equal(retired,selected.File.Name);
        Assert.Equal(Visibility.Visible,review.ConflictPanel.Visibility);
        Assert.True(review.CompareConflict.IsEnabled && review.CompareConflict.IsTabStop);
        Assert.True(review.CompareConflict.TranslatePoint(new Point(),(Grid)review.Content).Y <
            review.Items.TranslatePoint(new Point(),(Grid)review.Content).Y);
        Assert.Contains("Review the file conflict above",review.Footer.Text);
        Assert.False(review.Confirm.IsEnabled);

        var preview = selected.Item.Preview!;
        var dialog = new FileConflictWindow(preview,selected.File.Name,null,null);
        Assert.Equal("_Current file",dialog.CurrentFileLabel.Content);
        Assert.Equal(current,dialog.Local.Text);
        var picker = dialog.CreateCopyDialog();
        Assert.Equal(directory,picker.InitialDirectory);
        Assert.Equal("SKILL.md.local",picker.FileName);
        var copy = Path.Combine(picker.InitialDirectory,picker.FileName);
        preview.SaveConflictCopy(retired,copy);
        Assert.Equal(current,File.ReadAllText(copy));
        Assert.Equal(current,File.ReadAllText(file));
        dialog.Close();
        review.Close();
    });

    [Fact]
    public void RecoveryAndDeferredChoicesStayWithTheirCheckout() => fixture.Run(lab =>
    {
        var manager = new Manager(Bundle.BuiltIn);
        var names = Names;
        PrepareProjectFolders(lab);
        var project = Path.Combine(lab,names[0]);
        manager.Apply(manager.Plan(project,["ui"]));
        var manual = Directory.CreateDirectory(Path.Combine(project,"Custom nested project")).FullName;
        File.WriteAllText(Path.Combine(manual,"CLAUDE.md"),"local instructions");
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        store.Save(store.Load() with { Folders = [lab], Projects = [manual,project] });
        var again = Open(store);
        Await(again.StartAsync());
        var pending = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[2]);
        pending.Checked = true;
        pending.SetSkills(["ui-review"]);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(manager.Plan(pending.Root), (step,index) =>
        {
            if (step == "published" && index == 1) throw new InterruptedWrite();
        }, TestContext.Current.CancellationToken));
        Await(again.ScanAsync());
        var interrupted = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == pending.Root);
        Assert.True(interrupted.Info.Recovery);
        manager.Apply(manager.Undo(pending.Root,true));
        Await(again.RefreshAfterApplyAsync());
        var afterRecovery = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == pending.Root);
        Assert.True(afterRecovery.Checked);
        Assert.Equal(["ui-review"],afterRecovery.Skills);
        Assert.Equal(["ui-review"],ReviewItem.Prepare(manager,afterRecovery,Operation.Update).Preview!.TargetSkills);
        Assert.False(interrupted.Checked);
        Assert.False(interrupted.Selectable);
        var partialFile = Path.Combine(pending.Root,Repository.Shared,"start.md");
        File.WriteAllText(partialFile,"Incomplete installation");
        Await(again.ScanAsync());
        var partial = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == pending.Root);
        Assert.False(partial.Checked);
        Assert.False(partial.Selectable);
        File.Delete(partialFile);
        var marker = Path.Combine(pending.Root,names[2] + ".slnx");
        File.Move(marker,marker + ".unavailable");
        Await(again.ScanAsync());
        Assert.DoesNotContain(again.Rows.Items.Cast<ProjectRow>(),r => r.Root == pending.Root);
        File.Move(marker + ".unavailable",marker);
        Await(again.ScanAsync());
        var retried = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == pending.Root);
        Assert.True(retried.Checked);
        Assert.Equal(["ui-review"],retried.Skills);
        var edited = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
        foreach (var row in again.Rows.Items.Cast<ProjectRow>()) row.ResetChoices();
        Assert.True(again.ConfirmClose(() => false));
        edited.SetSkills(["ui-review"]);
        edited.Checked = true;
        Assert.Contains("Unapplied skill edits",again.RemovalNotice(manual));
        again.Search.Text = "filter that matches no project";
        Assert.Contains("Cancel to keep them",again.RemovalNotice(lab));
        again.Search.Text = "";
        Assert.True(edited.HasSkillEdits);
        Directory.Move(manual,manual + " unavailable");
        Await(again.ScanAsync());
        Assert.Contains("Stale. Last seen",Assert.IsType<string>(again.Notice.ToolTip));
        Assert.DoesNotContain(again.Rows.Items.Cast<ProjectRow>(),r => r.Root == manual);
        Assert.Contains("Unapplied skill edits",again.RemovalNotice(manual));
        Assert.False(again.ConfirmClose(() => false)); // Only the deferred edit can trigger this warning.
        Assert.True(again.ConfirmClose(() => true));
        var offline = Open(new WorkspaceStore(Path.GetDirectoryName(store.Location)!));
        Await(offline.StartAsync());
        Assert.Contains("Saved project unavailable",Assert.IsType<string>(offline.Notice.ToolTip));
        Directory.Move(manual + " unavailable",manual);
        Await(again.ScanAsync());
        var resumedManual = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
        Assert.True(resumedManual.Checked);
        Assert.Equal(["ui-review"],resumedManual.Skills);
        var staleChoice = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
        staleChoice.SetSkills(["plan-runner"]);
        staleChoice.Checked = true;
        again.Search.Text = "filter that matches no project";
        manager.Apply(manager.PlanSkills(project,["code-review"],[CodingTools.Codex]));
        Await(again.RefreshAfterApplyAsync());
        Assert.Contains("Previous skill choices (Plan Runner)",Assert.IsType<string>(again.Notice.ToolTip));
        again.Search.Text = "";
        Await(again.ScanAsync());
        Assert.Contains("Previous skill choices (Plan Runner)",Assert.IsType<string>(again.Notice.ToolTip));
        Assert.Equal(["ui-review"],again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual).Skills);
        var changed = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
        Assert.False(changed.Checked);
        Assert.Equal(["code-review"],changed.Skills);
        Await(offline.ScanAsync());
        Assert.Single(offline.Rows.Items.Cast<ProjectRow>(),r => r.Root == manual);
        Assert.Null(offline.Notice.ToolTip);
        var integrationRow = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
        again.Rows.SelectedItem = integrationRow;
        Assert.True(integrationRow.ChoicesOnHold);
        Assert.Equal("On hold",integrationRow.Status);
        Assert.False(ReviewItem.Prepare(manager,integrationRow,Operation.Update).Ready);
        var pendingTask = again.CreateApplyReviewAsync();
        Await(pendingTask);
        var pendingWindow = pendingTask.GetAwaiter().GetResult();
        var heldItem = Assert.Single(pendingWindow.Reviews,item => item.Folder == project);
        Assert.False(heldItem.Ready);
        Assert.Contains("Plan Runner",heldItem.Pending!.Saved);
        Assert.Contains("Code Review",heldItem.Pending.Current);
        Render(pendingWindow,870,640,"apply-framework-on-hold");
        Await(pendingWindow.ChoosePendingAsync(heldItem,restore:true));
        Assert.True(Assert.Single(pendingWindow.Reviews,item => item.Folder == project).Ready);
        Assert.True(integrationRow.ChoicesOnHold);
        Assert.False(integrationRow.Checked);
        Assert.Equal(["code-review"],manager.Inspect(project).InstalledSkills);
        pendingWindow.Close();
        Assert.True(integrationRow.ChoicesOnHold);
        Assert.Equal(["code-review"],integrationRow.Skills);
        Assert.False(integrationRow.Checked);
        pendingTask = again.CreateApplyReviewAsync();
        Await(pendingTask);
        pendingWindow = pendingTask.GetAwaiter().GetResult();
        heldItem = Assert.Single(pendingWindow.Reviews,item => item.Folder == project);
        Await(pendingWindow.ChoosePendingAsync(heldItem,restore:false));
        Assert.False(integrationRow.ChoicesOnHold);
        pendingWindow.Close();
        integrationRow.SetSkills(["code-review"]);
        again.Rows.SelectedItem = null;
        again.Rows.SelectedItem = integrationRow;
        Assert.Equal(Visibility.Visible,again.MoveIntegration.Visibility);
        Assert.Equal("Move to Claude Code…",again.MoveIntegration.Content);
        Assert.True(again.MoveIntegration.IsEnabled);
        var previousSkills = integrationRow.Skills;
        integrationRow.SetSkills(["ui-review"]);
        again.Rows.SelectedItem = null;
        again.Rows.SelectedItem = integrationRow;
        Assert.False(again.MoveIntegration.IsEnabled);
        Assert.Contains("revert skill changes",again.MoveHint.Text);
        integrationRow.SetSkills(previousSkills);
        again.Rows.SelectedItem = null;
        again.Rows.SelectedItem = integrationRow;
        Assert.True(again.MoveIntegration.IsEnabled);
        Assert.Empty(again.MoveHint.Text);
        var move = ReviewItem.Prepare(manager,integrationRow,Operation.Move);
        Assert.True(move.Ready,move.Detail);
        Assert.Contains("Codex   →   Claude Code",move.Detail);
        Assert.Contains(".claude/skills/",move.Detail);
        var showMove = new ReviewWindow([move],Operation.Move,manager.Kit.Id);
        Assert.Equal("Move to Claude Code",showMove.Confirm.Content);
        Render(showMove,870,640,"move");
        manager.Apply(move.Preview!);
        var switched = Open(new WorkspaceStore(Path.Combine(lab,"Settings")));
        Await(switched.StartAsync());
        var claude = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
        switched.Rows.SelectedItem = claude;
        Assert.Equal("Claude Code",switched.Managed.Text);
        Assert.Equal("Move to Codex…",switched.MoveIntegration.Content);
        Assert.Contains("Roll back to Codex",switched.Previous.Text);
        Assert.Contains("Claude Code",ReviewItem.Prepare(manager,claude,Operation.Uninstall).Detail);
        var reverse = ReviewItem.Prepare(manager,claude,Operation.Rollback);
        Assert.True(reverse.Ready,reverse.Detail);
        Assert.Contains("Claude Code   →   Codex",reverse.Detail);
        Assert.False(ReviewItem.Prepare(manager,integrationRow,Operation.Move).Ready);
        Render(switched,1220,815,"claude");
        Assert.True(switched.ConfirmClose(() => false));
        claude.SetSkills(["ui-review"]);
        claude.Checked = true;
        var adjacent = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
        adjacent.SetSkills(["domain-analysis"]);
        adjacent.Checked = true;
        Assert.False(switched.ConfirmClose(() => false));
        switched.Rows.SelectedItem = adjacent;
        foreach (var action in new[] { Operation.Rollback,Operation.Uninstall })
        {
            var discard = ReviewItem.Prepare(manager,claude,action);
            Assert.True(discard.Ready,discard.Detail);
            Assert.Contains("Pending skill choices will be available",discard.Detail);
            Assert.Contains("UI Review",discard.Detail);
            var warning = new ReviewWindow([ReviewItem.Prepare(manager,adjacent,action),discard],action,manager.Kit.Id);
            Assert.Contains("Pending choices will be available",warning.Summary.Text);
            Assert.True(claude.Checked);
            Assert.Equal(["ui-review"],claude.Skills);
        }
        var rollbackWithEdits = ReviewItem.Prepare(manager,claude,Operation.Rollback);
        var restored = manager.ApplyBatch([rollbackWithEdits.Preview!]);
        Assert.True(Assert.Single(restored).Succeeded);
        Await(switched.PresentApplyResultsAsync(restored,[rollbackWithEdits],(_,_) => { }));
        Assert.Contains("Choose Apply framework to review projects on hold",switched.Notice.Text);
        Assert.Contains("Previous skill choices (UI Review)",switched.Notice.ToolTip as string ?? "");
        var restoredRow = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
        Assert.True(restoredRow.ChoicesOnHold);
        var kept = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
        Assert.True(kept.Checked);
        Assert.Equal(["domain-analysis"],kept.Skills);
        kept.Checked = false;
        switched.Search.Text = " ";
        Assert.True(switched.Review.IsEnabled);
        var mixedTask = switched.CreateApplyReviewAsync();
        Await(mixedTask);
        var mixedReview = mixedTask.GetAwaiter().GetResult();
        Assert.Equal(project,Assert.Single(mixedReview.Reviews,item => item.NeedsChoice).Folder);
        Assert.Equal(manual,Assert.Single(mixedReview.Reviews,item => item.Ready).Folder);
        mixedReview.Close();
        switched.Rows.SelectedItem = restoredRow;
        var keepTask = switched.CreateApplyReviewAsync();
        Await(keepTask);
        var keepWindow = keepTask.GetAwaiter().GetResult();
        var onlyHold = Assert.Single(keepWindow.Reviews);
        Assert.True(onlyHold.NeedsChoice);
        Assert.False(keepWindow.Confirm.IsEnabled);
        var currentSkills = restoredRow.Skills;
        Await(keepWindow.ChoosePendingAsync(onlyHold,restore:false));
        Assert.Empty(keepWindow.Reviews);
        Assert.Equal(currentSkills,restoredRow.Skills);
        Assert.Equal(currentSkills,manager.Inspect(project).InstalledSkills);
        Assert.False(restoredRow.ChoicesOnHold);
        Assert.True(restoredRow.CanEdit);
        Assert.False(restoredRow.Checked);
        keepWindow.Close();
        var separate = Open(new WorkspaceStore(Path.Combine(lab,"Separate")));
        Await(separate.StartAsync());
        Await(separate.SaveChoicesAsync(WorkspaceSettings.Empty with { Projects = [manual,project] }));
        separate.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual).SetSkills(["domain-analysis"]);
        separate.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project).SetSkills(["architecture-review"]);
        Await(separate.RemoveProjectAsync(manual));
        Assert.Contains("Previous skill choices (Domain Analysis)",Assert.IsType<string>(separate.Notice.ToolTip));
        Await(separate.AddProjectsAsync([manual]));
        Assert.False(separate.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual).HasSkillEdits);
        Assert.Equal(["architecture-review"],separate.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project).Skills);
        Assert.Contains("Previous skill choices (Domain Analysis)",Assert.IsType<string>(separate.Notice.ToolTip));
        Assert.False(separate.ConfirmClose(() => false));
    });

    [Fact]
    public void FrameworkSelectionAndLifecycleSurviveRestart() => fixture.Run(lab =>
    {
        var manager = new Manager(Bundle.BuiltIn);
        var project = Directory.CreateDirectory(Path.Combine(lab,"Lifecycle project")).FullName;
        File.WriteAllText(Path.Combine(project,"Project.slnx"),"<Solution/>");
        manager.Apply(manager.Plan(project,["ui"]));
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        store.Save(store.Load() with { Projects = [project] });
        using (var kitLab = new InstallerTests())
        {
            var manifest = kitLab.NextKit();
            var kit = Bundle.Open(manifest);
            var localPreferences = new WorkspaceStore(Path.Combine(lab,"Settings"));
            var registration = new KitRegistration(manifest,kit.Version,kit.Id);
            // Simulate a release registered by a previous Manager installation.
            localPreferences.Save(localPreferences.Load() with { Kits = [registration] });
            var local = Open(localPreferences);
            Await(local.StartAsync());
            Assert.Equal(Bundle.BuiltIn.Version,local.Release.Text);
            var frameworks = local.CreateFrameworkManagerWindow();
            var localRelease = Assert.Single(frameworks.Frameworks.Items.Cast<FrameworkListEntry>(),row => row.Version == kit.Version);
            Assert.Null(localRelease.Alias);
            Assert.False(frameworks.RemoveFramework.IsEnabled);
            Await(frameworks.UseAsync(localRelease));
            Assert.Equal(kit.Version,local.Release.Text);
            Assert.Equal(kit.Id,localPreferences.Load().CurrentFrameworkId);
            var restoredFramework = Open(new WorkspaceStore(Path.Combine(lab,"Settings")));
            Await(restoredFramework.StartAsync());
            Assert.Equal(kit.Version,restoredFramework.Release.Text);
            Assert.False(restoredFramework.UsingIncludedFramework);
            restoredFramework.Close();
            local.SelectUpdates.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(project,local.Rows.Items.Cast<ProjectRow>().Single(r => r.Checked).Root);
            var updated = new Manager(kit);
            updated.Apply(updated.Plan(project));
            var settingsBytes = File.ReadAllBytes(store.Location);
            var installedHash = updated.Inspect(project).LockHash;
            File.Move(manifest,manifest+".offline");
            var afterRestart = Open(new WorkspaceStore(Path.Combine(lab,"Settings")));
            Await(afterRestart.StartAsync());
            Assert.Equal(Bundle.BuiltIn.Version,afterRestart.Release.Text);
            Assert.Contains("Saved framework unavailable",afterRestart.Notice.Text);
            Assert.Contains("manifest.json",Assert.IsType<string>(afterRestart.Notice.ToolTip));
            var offlineFrameworks = afterRestart.CreateFrameworkManagerWindow();
            Await(offlineFrameworks.UseAsync(localRelease));
            Assert.Contains("manifest.json",offlineFrameworks.Status.Text);
            Assert.Equal(Bundle.BuiltIn.Version,afterRestart.Release.Text);
            Assert.Equal(settingsBytes,File.ReadAllBytes(store.Location));
            Assert.Equal(installedHash,manager.Inspect(project).LockHash);
            var selected = afterRestart.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
            afterRestart.Rows.SelectedItem = selected;
            Assert.Equal(Visibility.Visible,afterRestart.Downgrade.Visibility);
            Assert.Equal(Visibility.Visible,afterRestart.Uninstall.Visibility);
            Assert.Contains(kit.Version,afterRestart.Evidence.Text);
            Assert.False(ReviewItem.Prepare(manager,selected,Operation.Update).Ready);
            var down = ReviewItem.Prepare(manager,selected,Operation.Downgrade);
            var remove = ReviewItem.Prepare(manager,selected,Operation.Uninstall);
            Assert.True(down.Ready,down.Detail);
            Assert.True(remove.Ready,remove.Detail);
            var downWindow = new ReviewWindow([down],Operation.Downgrade,manager.Kit.Id);
            var removeWindow = new ReviewWindow([remove],Operation.Uninstall,manager.Kit.Id);
            Assert.Equal("Install older release",downWindow.Confirm.Content);
            Assert.Equal("Uninstall Praxis",removeWindow.Confirm.Content);
            Render(afterRestart,1220,815,"lifecycle");
            Render(downWindow,870,640,"downgrade");
            Render(removeWindow,870,640,"uninstall");
            File.Move(manifest+".offline",manifest);
            Await(afterRestart.SelectKitAsync(registration));
            Assert.Equal(kit.Version,afterRestart.Release.Text);
            Assert.Equal(installedHash,manager.Inspect(project).LockHash);
            Assert.Equal(settingsBytes,File.ReadAllBytes(store.Location));
            Assert.Equal(kit.Id,registration.Open().Id);
            File.AppendAllText(manifest,"\n");
            Assert.Throws<InvalidDataException>(() => registration.Open());
            Assert.Equal(kit.Version,manager.Inspect(project).Version);
            Await(offlineFrameworks.RemoveAsync(registration));
            Assert.Empty(localPreferences.Load().Kits);
            Assert.Null(localPreferences.Load().CurrentFrameworkId);
            Assert.True(File.Exists(manifest));
            Assert.Equal(Bundle.BuiltIn.Version,afterRestart.Release.Text);
            Assert.Equal(installedHash,manager.Inspect(project).LockHash);
            frameworks.Close();
            offlineFrameworks.Close();
        }
    });

    [Fact]
    public void ToolDiscoveryAndLocationRemovalRespectLocalPreferences() => fixture.Run(lab =>
    {
        var manager = new Manager(Bundle.BuiltIn);
        var manual = Directory.CreateDirectory(Path.Combine(lab,"Custom nested project")).FullName;
        File.WriteAllText(Path.Combine(manual,"CLAUDE.md"),"local instructions");
        var discoveryRoot = Path.Combine(lab,"Discovery");
        var discovered = Directory.CreateDirectory(Path.Combine(discoveryRoot,"Scratch editor")).FullName;
        File.WriteAllText(Path.Combine(discovered,"Editor.csproj"),"<Project><PropertyGroup><UseWPF>true</UseWPF></PropertyGroup></Project>");
        File.WriteAllText(Path.Combine(discovered,"Save.cs"),"File.Replace(staged, destination, backup);");
        Directory.CreateDirectory(Path.Combine(discovered,".codex"));
        File.WriteAllText(Path.Combine(discovered,".codex","config.toml"),"model = \"configured-model\"");
        var discoveryStore = new WorkspaceStore(Path.Combine(lab,"Discovery settings"));
        var discovery = Open(discoveryStore);
        Await(discovery.StartAsync());
        Await(discovery.SaveChoicesAsync(WorkspaceSettings.Empty with
        {
            Folders = [discoveryRoot],
            Projects = [manual],
            CodingTools = new(CodingTools.ClaudeCode,[CodingTools.Codex,CodingTools.ClaudeCode]),
            LegacyModelNotes = JsonSerializer.SerializeToElement(new { codex = "previous reminder" })
        }));
        Assert.Equal(CodingTools.ClaudeCode,discoveryStore.Load().CodingTools.Default);
        var settingsWindow = new CodingSettingsWindow(discoveryStore.Load(),[..CodingTools.Supported]);
        Render(settingsWindow,560,420,"coding-settings");
        var suggestion = discovery.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == discovered);
        Assert.Equal([CodingTools.ClaudeCode],suggestion.Tools);
        Assert.Contains("configured-model",suggestion.ConfiguredModelText);
        Assert.DoesNotContain("previous reminder",suggestion.ConfiguredModelText);
        Assert.Equal(manager.Kit.Skills,suggestion.Skills);
        Assert.False(suggestion.HasEdits);
        suggestion.SetTools(CodingTools.Supported);
        var combined = ReviewItem.Prepare(manager,suggestion,Operation.Update);
        Assert.True(combined.Ready,combined.Detail);
        Assert.Equal(CodingTools.Supported,combined.Preview!.TargetTools);
        Assert.Equal("Codex\nClaude Code",suggestion.ToolPickerText);
        CheckToolPicker(discovery,suggestion);
        Render(discovery,1190,720,"project-picker-multiple");
        string[] available = [CodingTools.Codex];
        var localSettings = new CodingSettingsWindow(discoveryStore.Load(),available);
        Assert.Equal(Visibility.Visible,localSettings.EnableCodex.Visibility);
        Assert.Equal(Visibility.Collapsed,localSettings.EnableClaude.Visibility);
        Assert.Equal(CodingTools.Codex,localSettings.DefaultTool.SelectedValue);
        var unchanged = localSettings.ReadChoices();
        Assert.Equal(CodingTools.ClaudeCode,unchanged.CodingTools.Default);
        Assert.Equal("previous reminder",unchanged.LegacyModelNotes?.GetProperty("codex").GetString());
        var filtered = new MainWindow(discoveryStore,() => available);
        Await(filtered.StartAsync());
        var filteredRow = filtered.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == discovered);
        Assert.Equal([CodingTools.Codex],filteredRow.ToolChoices);
        Assert.Equal("Codex",filteredRow.ToolPickerText);
        Assert.InRange(CheckToolPicker(filtered,filteredRow).ActualWidth,1,90);
        Render(filtered,1190,720,"project-picker-codex");
        filteredRow.Checked = true;
        available = [CodingTools.ClaudeCode];
        Await(filtered.ScanAsync());
        filteredRow = filtered.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == discovered);
        Assert.Equal([CodingTools.ClaudeCode],filteredRow.Tools);
        Assert.False(filteredRow.Checked);
        Assert.True(filteredRow.ChoicesOnHold);
        Assert.Contains("on hold",Assert.IsType<string>(filtered.Notice.ToolTip));
        available = [];
        Await(filtered.ScanAsync());
        filteredRow = filtered.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == discovered);
        Assert.Empty(filteredRow.ToolChoices);
        Assert.Empty(filteredRow.Tools);
        Assert.False(filteredRow.CanChooseTools);
        Assert.False(ReviewItem.Prepare(manager,filteredRow,Operation.Update).Ready);
        filtered.SelectAll.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.True(filtered.Review.IsEnabled);
        var unavailableChoice = filtered.CreateApplyReviewAsync();
        Await(unavailableChoice);
        var unavailableReview = unavailableChoice.GetAwaiter().GetResult();
        var unavailableItem = Assert.Single(unavailableReview.Reviews,item => item.Folder == discovered);
        Await(unavailableReview.ChoosePendingAsync(unavailableItem,restore:true));
        Assert.Contains("unavailable",Assert.Single(unavailableReview.Reviews,item => item.Folder == discovered).Detail);
        Assert.False(unavailableReview.Confirm.IsEnabled);
        Assert.Equal("On hold",filteredRow.Status);
        unavailableReview.Close();
        var manualWorkspace = WorkspaceSettings.Empty with
        {
            Projects = [discovered],
            CodingTools = new(CodingTools.Codex,[])
        };
        var manualSettings = new CodingSettingsWindow(manualWorkspace,[]);
        Assert.Equal(Visibility.Collapsed,manualSettings.EnableClaude.Visibility);
        manualSettings.ShowKnownTools.IsChecked = true;
        manualSettings.ShowKnownTools.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
        Assert.Equal(Visibility.Visible,manualSettings.EnableClaude.Visibility);
        Assert.Contains("not detected",Assert.IsType<string>(manualSettings.EnableClaude.Content));
        Assert.False(manualSettings.EnableClaude.IsChecked);
        Assert.Empty(manualSettings.ReadChoices().CodingTools.ManualTools);
        manualSettings.EnableClaude.IsChecked = true;
        manualSettings.EnableClaude.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
        var manualChoices = manualSettings.ReadChoices();
        Assert.Equal([CodingTools.ClaudeCode],manualChoices.CodingTools.ManualTools);
        Assert.Equal(CodingTools.ClaudeCode,manualChoices.CodingTools.Default);
        Render(manualSettings,560,420,"known-tools-settings");
        var overrideStore = new WorkspaceStore(Path.Combine(lab,"Manual tool settings"));
        var overrideWindow = new MainWindow(overrideStore,() => []);
        Await(overrideWindow.StartAsync());
        Await(overrideWindow.SaveChoicesAsync(manualChoices));
        var afterOverride = new MainWindow(overrideStore,() => []);
        Await(afterOverride.StartAsync());
        var overrideRow = Assert.IsType<ProjectRow>(Assert.Single(afterOverride.Rows.Items));
        Assert.Equal([CodingTools.ClaudeCode],overrideRow.UndetectedToolChoices);
        var manualPreview = ReviewItem.Prepare(manager,overrideRow,Operation.Update);
        Assert.True(manualPreview.Ready,manualPreview.Detail);
        Assert.Equal([CodingTools.ClaudeCode],manualPreview.Preview!.TargetTools);
        var removeOverride = new CodingSettingsWindow(overrideStore.Load(),[]);
        Assert.True(removeOverride.EnableClaude.IsChecked);
        removeOverride.EnableClaude.IsChecked = false;
        removeOverride.EnableClaude.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
        var withoutOverride = removeOverride.ReadChoices();
        Assert.Empty(withoutOverride.CodingTools.ManualTools);
        Assert.Empty(withoutOverride.CodingTools.Enabled);
        Await(afterOverride.SaveChoicesAsync(withoutOverride));
        afterOverride.Rows.SelectedItem = Assert.Single(afterOverride.Rows.Items);
        Assert.False(afterOverride.Review.IsEnabled);
        Assert.Empty(Assert.IsType<ProjectRow>(Assert.Single(afterOverride.Rows.Items)).ToolChoices);
        suggestion.Checked = true;
        suggestion.SetSkills(["domain-analysis"]);
        var previousSettings = discoveryStore.Load();
        Await(discovery.SaveChoicesAsync(previousSettings with
        {
            CodingTools = new(CodingTools.Codex,[CodingTools.Codex])
        }));
        suggestion = discovery.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == discovered);
        Assert.Equal(manager.Kit.Skills,suggestion.Skills);
        Assert.Equal([CodingTools.Codex],suggestion.Tools);
        Assert.False(suggestion.Checked);
        Assert.True(suggestion.ChoicesOnHold);
        Assert.Contains("coding tool choices (Codex + Claude Code)",
            Assert.IsType<string>(discovery.Notice.ToolTip));
        var manuallyAdded = discovery.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
        Assert.Contains("manually added project entry",discovery.DescribeRemoval([manuallyAdded,suggestion]));
        Assert.Contains("scan notes keep a reference",discovery.DescribeRemoval([suggestion]));
        Assert.Equal("Remove",discovery.RemoveProjects.Content);
        Assert.Contains("checked projects",Assert.IsType<string>(discovery.RemoveProjects.ToolTip));
        Await(discovery.RemoveProjectsAsync([manual,discovered]));
        var previousChoiceNote = Assert.IsType<string>(discovery.Notice.ToolTip);
        Assert.Contains("Previous skill choices (Domain Analysis)",previousChoiceNote);
        Assert.Contains("are for reference only.",previousChoiceNote);
        Assert.True(discovery.ConfirmClose(() => false));
        var reopened = Open(discoveryStore);
        Await(reopened.StartAsync());
        Assert.Empty(reopened.Rows.Items);
        Await(reopened.ScanAsync());
        Assert.Empty(reopened.Rows.Items);
        Await(reopened.ScanAsync(rediscover:true));
        Assert.Equal(discovered,Assert.IsType<ProjectRow>(Assert.Single(reopened.Rows.Items)).Root);
        Assert.Equal([manual],discoveryStore.Load().Excluded);
        Await(reopened.AddProjectsAsync([manual]));
        Assert.Equal(2,reopened.Rows.Items.Count);
        Assert.Empty(discoveryStore.Load().Excluded);
    });

    [Fact]
    public void InvalidPreferencesCanBeResetWithoutChangingTheProject() => fixture.Run(lab =>
    {
        var manager = new Manager(Bundle.BuiltIn);
        var project = Directory.CreateDirectory(Path.Combine(lab,"Existing project")).FullName;
        manager.Apply(manager.Plan(project));
        var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
        store.Save(store.Load() with { Projects = [project] });
        File.WriteAllText(store.Location,"{damaged");
        var broken = Open(store);
        using (File.Open(store.Location,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
        {
            Await(broken.StartAsync());
            Assert.Equal(Visibility.Visible,broken.PreferenceWarning.Visibility);
            Assert.DoesNotContain("back up",broken.PreferenceError.Text.ToLowerInvariant());
            Assert.Equal(Visibility.Collapsed,broken.ResetPreferences.Visibility);
        }
        Await(broken.StartAsync());
        Assert.Equal(Visibility.Visible,broken.PreferenceWarning.Visibility);
        Assert.Equal(Visibility.Visible,broken.ResetPreferences.Visibility);
        Assert.Empty(broken.Rows.Items);
        Assert.Equal("{damaged",File.ReadAllText(store.Location));
        Render(broken,980,620,"preferences-error");
        Await(broken.SaveChoicesAsync(WorkspaceSettings.Empty,true));
        Assert.Equal(Visibility.Collapsed,broken.PreferenceWarning.Visibility);
        Assert.Equal("{damaged",File.ReadAllText(Directory.GetFiles(Path.GetDirectoryName(store.Location)!,"*.bak").Single()));
        Assert.True(File.Exists(Path.Combine(project,".agents/framework.lock.json")));
    });

    [Fact]
    public void BatchApplyReportsIndependentOutcomes() => fixture.Run(lab => VerifyBatchAndFailedRefresh(lab,new(Bundle.BuiltIn)));

    [Fact]
    public void AdoptionReviewPreparesAndResumesAssessment() => fixture.Run(lab => VerifyAdoptionReview(lab,new(Bundle.BuiltIn)));

    [Fact]
    public void PreparedAssessmentLeavesSafeRecoveryAvailable() => fixture.Run(lab => VerifyAssessmentRecoveryPreview(lab,new(Bundle.BuiltIn)));

    [Fact]
    public void GuidanceReplacementOffersBackupAndMerge() => fixture.Run(lab => VerifyGuidanceBackupReview(lab,new(Bundle.BuiltIn)));

    [Fact]
    public void AReplacementCheckoutGetsItsOwnSelection() => fixture.Run(VerifySelectionWithReplacement);

    [Fact]
    public void UnreadableInstalledSkillsKeepPendingChoices() => fixture.Run(VerifySkillChoicesWithUnreadableSource);

    [Fact]
    public void DraftReviewSavesOnlyTheVerifiedRelease() => fixture.Run(VerifyFrameworkDraftWorkflow);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EditedFrameworkCanBeReviewedAndSelected(bool inArchive) => fixture.Run(lab => VerifyEditedFrameworkSelection(lab,inArchive));

    [Fact]
    public void PromotionKeepsOnlyTheMatchingBundledRegistration() => fixture.Run(VerifyPromotedFrameworkRegistration);

    [Fact]
    public void IncludedEditsNeedExactAcceptance() => fixture.Run(lab => VerifyIncludedChanges(lab,new(Bundle.BuiltIn)));

    private static void VerifyIncludedChanges(string lab,Manager standard)
    {
        var folder = Path.Combine(lab,"Included framework");
        var preferences = new WorkspaceStore(Path.Combine(lab,"Included framework preferences"));
        var project = Directory.CreateDirectory(Path.Combine(lab,"Framework edit target")).FullName;
        File.WriteAllText(Path.Combine(project,"Fixture.slnx"),"<Solution/>");
        standard.Apply(standard.PlanSkills(project,["code-review"],[CodingTools.Codex]));
        preferences.Load();
        preferences.Save(WorkspaceSettings.Empty with { Projects = [project] });
        bool accept = false;
        int decisions = 0;
        MainWindow Open() => new(preferences,() => [CodingTools.Codex],() => IncludedFramework.OpenFolder(folder),_ =>
        {
            decisions++;
            return accept;
        });
        var window = Open();
        Await(window.StartAsync());
        Await(window.ScanAsync());
        Assert.False(window.UsingIncludedFramework);
        Assert.Empty(window.Rows.Items);
        Assert.Equal(Visibility.Visible,window.GettingStarted.Visibility);
        Assert.Equal(Visibility.Collapsed,window.Details.Visibility);
        Assert.Contains("run the current Manager installer again",window.Notice.Text);
        foreach (var source in Directory.EnumerateFiles(IncludedFramework.Folder,"*",SearchOption.AllDirectories))
        {
            var destination = Path.Combine(folder,Path.GetRelativePath(IncludedFramework.Folder,source));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(source,destination);
        }
        Await(window.ScanAsync());
        var row = Assert.IsType<ProjectRow>(Assert.Single(window.Rows.Items));
        window.Rows.SelectedItem = row;
        Assert.Equal(Visibility.Collapsed,window.GettingStarted.Visibility);
        Assert.Equal(Visibility.Visible,window.Details.Visibility);
        row.Checked = true;
        var guidance = Path.Combine(folder,"guidance","start.md");
        File.AppendAllText(guidance,"\n[Broken link](absent.md)\n");
        Await(window.ScanAsync());
        Assert.Equal(0,decisions);
        Assert.True(row.Checked);
        Assert.False(window.Review.IsEnabled);
        File.Copy(Path.Combine(IncludedFramework.Folder,"guidance","start.md"),guidance,true);
        File.AppendAllText(guidance,"\nReviewed local guidance.\n");
        Await(window.ScanAsync());
        Assert.Equal(1,decisions);
        Assert.Null(preferences.Load().AcceptedIncluded);
        Assert.True(row.Checked);
        accept = true;
        Await(window.ScanAsync());
        Assert.Equal(2,decisions);
        var revised = new Manager(IncludedFramework.OpenFolder(folder));
        Assert.Equal(revised.Kit.Id,preferences.Load().AcceptedIncluded?.Content);
        var updated = Assert.IsType<ProjectRow>(Assert.Single(window.Rows.Items));
        Assert.True(updated.Checked);
        Assert.True(updated.IsUpdate);
        revised.Apply(revised.PlanSkills(project,["code-review"],[CodingTools.Codex]));
        var installed = Path.Combine(project,Repository.Shared,"start.md");
        Assert.Contains("Reviewed local guidance.",File.ReadAllText(installed));
        Assert.Equal(ReleaseSelection.Same,revised.Inspect(project).Selection);
        var restarted = Open();
        Await(restarted.StartAsync());
        Assert.Equal(2,decisions);
        Assert.True(restarted.UsingIncludedFramework);
        File.AppendAllText(guidance,"\nSecond edit.\n");
        Await(restarted.ScanAsync());
        Assert.Equal(3,decisions);
        revised.Apply(revised.Undo(project));
        Assert.DoesNotContain("Reviewed local guidance.",File.ReadAllText(installed));
        restarted.Close();
        row.Checked = false;
        updated.Checked = false;
        window.Close();
    }

    private static void VerifyAssessmentRecoveryPreview(string lab,Manager manager)
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Interrupted assessment project")).FullName;
        var plan = manager.Plan(path);
        Assert.Throws<InterruptedWrite>(() => manager.Execute(plan,(phase,_) =>
        {
            if (phase == "parked") throw new InterruptedWrite();
        },TestContext.Current.CancellationToken));
        var location = Path.Combine(lab,"Previous assessment state");
        var folder = Path.Combine(location,plan.Checkout.Id);
        HistoryAccess.Prepare(folder);
        var session = new AssessmentSession(Guid.NewGuid(),path,plan.Checkout.Id,CodingTools.Codex,"praxis-framework-adoption","",[]);
        File.WriteAllBytes(Path.Combine(folder,"active.json"),Storage.Encode(session));
        AssessmentHold.Begin(plan.Checkout,session.Id,session.Client,session.Name);
        var assessments = new AssessmentStore(location);
        var item = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Recover)
            .WithPreparedAssessment(manager,assessments,Operation.Recover);
        var recovery = new ReviewWindow([item],Operation.Recover,manager.Kit.Id,assessmentManager:manager,assessments:assessments);
        var row = Assert.Single(recovery.Reviews);
        Assert.True(row.HasPreparedAssessment);
        Assert.True(row.Ready,row.Detail);
        Assert.True(recovery.Confirm.IsEnabled);
        Assert.DoesNotContain("Complete or cancel",recovery.Footer.Text);
        manager.Apply(row.Preview!,TestContext.Current.CancellationToken);
        Assert.NotNull(new AssessmentStore(location).Resume(path));
        recovery.Close();
    }

    private static void VerifyGuidanceBackupReview(string lab,Manager manager)
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Local guidance")).FullName;
        var other = Directory.CreateDirectory(Path.Combine(lab,"Other guidance")).FullName;
        File.WriteAllText(Path.Combine(path,"AGENTS.md"),"See .agents/skills/code-review/SKILL.md for local rules.");
        File.WriteAllText(Path.Combine(other,"AGENTS.md"),"Keep other rules.");
        var legacy = Directory.CreateDirectory(Path.Combine(other,".ai","skills","code-review")).FullName;
        File.WriteAllText(Path.Combine(legacy,"SKILL.md"),"---\nname: code-review\ndescription: Local review\n---\nKeep other review rules.");
        var store = new AssessmentStore(Path.Combine(lab,"Merge sessions"));
        var rows = new[] { new ProjectRow(manager,path),new ProjectRow(manager,other) };
        var review = new ReviewWindow(ReviewItem.PrepareSelection(manager,rows,Operation.Update),Operation.Update,
            manager.Kit.Id,assessmentManager:manager,assessments:store);
        Assert.True(review.Reviews[0].Ready,review.Reviews[0].Detail);
        Assert.True(review.Reviews[0].CanChooseGuidance);
        Assert.True(review.Reviews[1].Ready);
        Assert.True(review.Reviews[1].ReplaceGuidance);
        Render(review,870,685,"guidance-replacement-checkbox");
        var row = Assert.IsType<ContentPresenter>(review.Items.ItemContainerGenerator.ContainerFromIndex(0));
        var replace = Assert.IsType<CheckBox>(review.Items.ItemTemplate.FindName("ReplaceGuidanceChoice",row));
        Assert.Equal("Replace AGENTS.md and back up the original as AGENTS.bak",replace.Content);
        Assert.Equal(FontWeights.Bold,replace.FontWeight);
        Assert.True(replace.Focusable);
        Assert.True(review.Reviews[0].ReplaceGuidance);
        Assert.True(replace.IsChecked);
        Assert.Contains("AGENTS.bak",review.Reviews[0].Detail);
        var compare = Assert.IsType<Button>(review.Items.ItemTemplate.FindName("CompareGuidance",row));
        Assert.Equal(Visibility.Visible,compare.Visibility);
        var item = review.Reviews[0];
        var comparison = new ProjectRoutingWindow(item.Name,item.Preview!,item.Ready);
        Assert.Equal(File.ReadAllText(Path.Combine(path,"AGENTS.md")),comparison.Current.Text);
        Assert.Equal(Storage.Utf8.GetString(item.Preview!.GuidanceImage!.After!),comparison.Proposed.Text);
        Assert.Contains("saves the current file as AGENTS.bak",comparison.Explanation.Text);
        Assert.DoesNotContain("local rules",comparison.Proposed.Text);
        comparison.Close();
        Assert.Equal("Accept and apply to 2 projects",review.Confirm.Content);
        Await(review.ChooseGuidanceAsync(review.Reviews[0],false));
        Assert.False(review.Reviews[0].Ready);
        Assert.False(review.Reviews[0].ReplaceGuidance);
        Assert.True(review.Reviews[1].ReplaceGuidance);
        Await(review.ChooseGuidanceAsync(review.Reviews[0],true));
        Await(review.ChooseGuidanceAsync(review.Reviews[1],false));
        var preserved = review.Reviews[1].Preview!;
        Assert.True(preserved.CanApply,preserved.Issue);
        Assert.False(preserved.ReplacesGuidance);
        var preserveSession = store.Prepare(manager,preserved,AdoptionEvidence.Capture(preserved),CodingTools.Codex);
        var preservedAgain = ReviewItem.Prepare(manager,rows[1],Operation.Update).WithPreparedAssessment(manager,store,Operation.Update);
        Assert.Equal(preserveSession.Id,preservedAgain.PreparedAssessment!.Id);
        Assert.False(preservedAgain.ReplaceGuidance);
        Assert.False(preservedAgain.Ready);
        Assert.Equal(preserveSession.ProposedInstall,Pin.Read(preservedAgain.Preview!.Images[^1].After)!.Identity);
        Assert.Equal(preserved.Changes.ToArray(),preservedAgain.Preview.Changes.ToArray());
        store.Cancel(preserveSession);
        Assert.Equal(preserved.Id,manager.Refresh(preservedAgain.Preview).Id);
        review.DeferWorkflowChange(review.Reviews[1]);
        Assert.False(review.Reviews[1].Ready);
        Assert.False(review.Reviews[1].CanChooseGuidance);
        Assert.False(File.Exists(Path.Combine(path,"AGENTS.bak")));
        var plan = review.Reviews[0].Preview!;
        var prepared = store.Prepare(manager,plan,AdoptionEvidence.Capture(plan),CodingTools.Codex);
        Assert.Equal(Pin.Read(plan.Images[^1].After)!.Identity,prepared.ProposedInstall);
        var reopened = ReviewItem.Prepare(manager,rows[0],Operation.Update).WithPreparedAssessment(manager,store,Operation.Update);
        var resumed = new ReviewWindow([reopened],Operation.Update,
            manager.Kit.Id,assessmentManager:manager,assessments:store);
        Assert.True(resumed.Reviews[0].ReplaceGuidance);
        Assert.False(resumed.Reviews[0].Ready);
        Assert.True(resumed.Reviews[0].OffersAssessment);
        var displayed = resumed.Reviews[0].Preview!;
        var assessment = store.OpenForReview(displayed);
        Assert.Equal(prepared.Id,assessment.Session!.Id);
        var continuing = new AdoptionReviewWindow(manager,store,displayed,assessment.Evidence,assessment.Session);
        Await(continuing.ReviewChoices());
        Assert.Equal(plan.Id,continuing.Reviewed!.Id);
        Assert.Null(store.Resume(path));
        continuing.Close();
        resumed.Close();
        manager.Apply(continuing.Reviewed);
        var installed = new ProjectRow(manager,path);
        Assert.True(installed.PendingGuidanceReview);
        Assert.False(ReviewItem.Prepare(manager,installed,Operation.Update).CanChooseGuidance);
        var pair = GuidanceDocuments.Open(manager,installed.Info);
        var dialog = new GuidanceReviewWindow(manager,store,pair,null);
        Assert.Contains("local rules",dialog.Original.Text);
        Assert.Contains("## Praxis engineering workflows",dialog.Active.Text);
        Assert.Equal(CodingTools.Codex,dialog.Clients.SelectedValue);
        Assert.Null(store.Resume(path));
        dialog.Close();
        review.Close();
    }

    private static void VerifyAdoptionReview(string lab,Manager manager)
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Adoption review")).FullName;
        var skill = Directory.CreateDirectory(Path.Combine(path,".agents","skills","code-review")).FullName;
        File.WriteAllText(Path.Combine(path,"Fixture.slnx"),"<Solution/>");
        File.WriteAllText(Path.Combine(path,"AGENTS.md"),"Keep project requirements. See [policy](Policy.md).\n");
        var policy = Path.Combine(path,"Policy.md");
        File.WriteAllText(policy,"Project verification requirements.");
        File.WriteAllText(Path.Combine(skill,"SKILL.md"),"---\nname: code-review\ndescription: Local review\n---\nRun the migration checks.\n");
        var window = new MainWindow(null,() => [CodingTools.Codex]);
        Await(window.SaveChoicesAsync(WorkspaceSettings.Empty with { Projects = [path] }));
        window.Rows.SelectedIndex = 0;
        var prepared = window.CreateApplyReviewAsync();
        Await(prepared);
        var review = prepared.Result;
        var item = Assert.Single(review.Reviews);
        Assert.True(item.AffectsLocalWorkflows);
        Assert.True(item.Ready);
        Assert.True(review.Confirm.IsEnabled);
        Assert.Equal("Accept and apply to 1 project",review.Confirm.Content);
        var pendingReview = new ReviewWindow([item with { Pending = new("Saved","Current") }],Operation.Update,manager.Kit.Id);
        Assert.Contains("0 skipped",pendingReview.Summary.Text);
        pendingReview.Close();
        VerifyApplyAllWorkflowChanges(lab,manager,item);
        var plan = item.Preview!;
        var evidence = AdoptionEvidence.Capture(plan);
        var store = new AssessmentStore(Path.Combine(lab,"Adoption assessment evidence"));
        var dialog = new AdoptionReviewWindow(manager,store,plan,evidence,null);
        Assert.Contains("Keep project requirements.",dialog.Before.Text);
        Assert.Contains("Praxis engineering workflows",dialog.After.Text);
        Assert.Contains("code-review",dialog.Keep.Items.Cast<string>());
        Assert.Null(store.Resume(plan));
        dialog.ReviewTabs.SelectedItem = dialog.AssistantTab;
        Await(dialog.EnsureAssessmentAsync());
        Assert.Equal(VerticalAlignment.Center,dialog.Clients.VerticalContentAlignment);
        Assert.True(dialog.Copy.IsEnabled);
        var automatic = store.Resume(plan)!;
        Assert.Contains("$" + automatic.Name,dialog.AssistantText.Text);
        Render(dialog,950,740,"framework-adoption-review");
        Assert.False(File.Exists(Path.Combine(path,".agents","framework.lock.json")));
        store.Cancel(automatic);
        dialog.Close();

        var session = store.Prepare(manager,plan,evidence,CodingTools.Codex);
        var current = manager.Refresh(plan);
        var preparedReview = new ReviewWindow([(item with { Preview = current }).WithPreparedAssessment(manager,store,Operation.Update)],Operation.Update,manager.Kit.Id,
            assessmentManager:manager,assessments:store);
        Assert.True(Assert.Single(preparedReview.Reviews).HasPreparedAssessment);
        Assert.False(preparedReview.Confirm.IsEnabled);
        var refused = (item with { Preview = null, Detail = "Resolve AGENTS.override.md." })
            .WithPreparedAssessment(manager,store,Operation.Update);
        var withoutPreview = new ReviewWindow([refused],
            Operation.Update,manager.Kit.Id,assessmentManager:manager,assessments:store);
        Assert.True(Assert.Single(withoutPreview.Reviews).HasPreparedAssessment);
        Assert.False(withoutPreview.Confirm.IsEnabled);
        withoutPreview.Close();
        var report = new AssessmentReport(1,session.Id,"Old assessment summary.",[]);
        File.WriteAllBytes(store.ReportPath(session),Storage.Encode(report));
        var assessed = new AdoptionReviewWindow(manager,store,current,evidence,session);
        Await(assessed.ImportReport(session,store.ReportPath(session)));
        Assert.Contains("Old assessment summary.",assessed.AssistantText.Text);
        File.AppendAllText(policy," New local condition.");
        Assert.Throws<InvalidDataException>(() => Await(assessed.ReviewChoices()));
        Assert.Null(assessed.Reviewed);
        Assert.DoesNotContain("Old assessment summary.",assessed.AssistantText.Text);
        Assert.Equal("_Review manually",assessed.Accept.Content);
        assessed.Close();
        preparedReview.Close();
        review.Close();
        window.Close();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReopenedAssessmentWithoutAgentsFileChecksOriginalEvidence(bool changed) => fixture.Run(lab =>
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Adoption")).FullName;
        var skill = Directory.CreateDirectory(Path.Combine(path,".ai","skills","code-review")).FullName;
        File.WriteAllText(Path.Combine(skill,"SKILL.md"),"---\nname: code-review\ndescription: Local review\n---\nRun the migration checks.\n");
        var profile = Path.Combine(path,".ai","project-profile.md");
        File.WriteAllText(profile,"Keep the original verification requirements.");
        var preferences = Path.Combine(lab,"Settings");
        var settings = new WorkspaceStore(preferences);
        var manager = new Manager(Bundle.BuiltIn);
        var first = Open(settings);
        Await(first.StartAsync());
        Await(first.SaveChoicesAsync(WorkspaceSettings.Empty with { Projects = [path] }));
        first.Rows.SelectedIndex = 0;
        var initial = first.CreateApplyReviewAsync();
        Await(initial);
        var item = Assert.Single(initial.Result.Reviews);
        Assert.False(item.CanChooseGuidance);
        Assert.True(item.OffersAssessment);
        var plan = item.Preview!;
        var store = AssessmentStore.For(settings);
        var session = store.Prepare(manager,plan,AdoptionEvidence.Capture(plan),CodingTools.Codex);
        File.WriteAllBytes(store.ReportPath(session),Storage.Encode(new AssessmentReport(1,session.Id,"Resumed assessment.",[])));
        initial.Result.Close();
        first.Close();

        if (changed) File.AppendAllText(profile," An extra verification requirement.");
        var reopened = Open(new WorkspaceStore(preferences));
        Await(reopened.StartAsync());
        reopened.Rows.SelectedIndex = 0;
        var continuing = reopened.CreateApplyReviewAsync();
        Await(continuing);
        var prepared = Assert.Single(continuing.Result.Reviews);
        Assert.Equal(session.Id,prepared.PreparedAssessment!.Id);
        Assert.False(prepared.Ready);
        Assert.False(prepared.CanChooseGuidance);
        var displayed = prepared.Preview!;
        var evidence = store.OpenForReview(displayed);
        var dialog = new AdoptionReviewWindow(manager,store,displayed,evidence.Evidence,evidence.Session);
        if (changed)
        {
            var failure = Assert.Throws<InvalidDataException>(() => Await(dialog.ImportReport(session,store.ReportPath(session))));
            Assert.Contains(".ai/project-profile.md",failure.Message);
        }
        else
        {
            Await(dialog.ImportReport(session,store.ReportPath(session)));
            Assert.Contains("Resumed assessment.",dialog.AssistantText.Text);
            Await(dialog.ReviewChoices());
            Assert.Equal(plan.Id,dialog.Reviewed!.Id);
        }
        Assert.Null(store.Resume(path));
        Assert.Null(Storage.Read(path,Storage.LockPath));
        dialog.Close();
        continuing.Result.Close();
        reopened.Close();
    });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PendingSkillAndToolChoicesRestoreTogether(bool toolsStillAvailable) => fixture.Run(lab =>
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Project with pending choices")).FullName;
        var window = new MainWindow(null,() => [..CodingTools.Supported]);
        var workspace = WorkspaceSettings.Empty with { Projects = [path] };
        Await(window.SaveChoicesAsync(workspace));
        var pending = Assert.IsType<ProjectRow>(Assert.Single(window.Rows.Items));
        pending.SetSkills(pending.Skills.Where(skill => skill != "ui-review"));
        pending.SetTools([CodingTools.ClaudeCode]);
        pending.Checked = true;

        var enabled = toolsStillAvailable ? CodingToolPreferences.Initial : new(CodingTools.Codex,[CodingTools.Codex]);
        Await(window.SaveChoicesAsync(workspace with { CodingTools = enabled }));
        var current = Assert.IsType<ProjectRow>(Assert.Single(window.Rows.Items));
        if (toolsStillAvailable)
        {
            Assert.False(current.ChoicesOnHold);
            Assert.True(current.Checked);
            Assert.Equal(pending.Skills,current.Skills);
            Assert.Equal(pending.Tools,current.Tools);
        }
        else
        {
            Assert.True(current.ChoicesOnHold);
            Assert.False(current.Checked);
            Assert.Equal(Bundle.BuiltIn.Skills,current.Skills);
            Assert.Equal([CodingTools.Codex],current.Tools);
            window.Rows.SelectedItem = current;
            var heldReview = window.CreateApplyReviewAsync();
            Await(heldReview);
            var item = Assert.Single(heldReview.Result.Reviews);
            Assert.Contains("Claude Code",item.Pending!.Saved);
            Assert.Contains("UI Review",item.Pending.Current);
            Await(heldReview.Result.ChoosePendingAsync(item,restore:false));
            Assert.False(current.ChoicesOnHold);
            heldReview.Result.Close();
        }
        var next = window.CreateApplyReviewAsync();
        Await(next);
        var plan = Assert.Single(next.Result.Reviews).Preview!;
        Assert.Equal(!toolsStillAvailable,plan.TargetSkills.Contains("ui-review"));
        Assert.Equal(current.Tools,plan.TargetTools);
        Assert.Null(Storage.Read(path,Storage.LockPath));
        next.Result.Close();
        window.Close();
    });

    [Fact]
    public void AssessmentPreparationReportsOnlyOutstandingWork() => fixture.Run(_ =>
    {
        var status = new TextBlock { Text = "Reviewing files…" };
        var dispatcher = Dispatcher.CurrentDispatcher;
        var working = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var property = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(TextBlock.TextProperty,typeof(TextBlock));
        void Observe(object? sender,EventArgs e)
        {
            if (status.Text == AssessmentPreparation.Working) working.TrySetResult();
        }
        property.AddValueChanged(status,Observe);
        try
        {
            var quick = AssessmentPreparation.RunAsync(() => 1,status);
            Await(quick);
            Assert.Equal(1,quick.Result);
            Assert.False(working.Task.IsCompleted);

            using var finish = new ManualResetEventSlim();
            var slow = AssessmentPreparation.RunAsync<int>(() =>
            {
                Assert.False(dispatcher.CheckAccess());
                Assert.True(finish.Wait(TimeSpan.FromSeconds(8)));
                throw new IOException("The assessment could not be read.");
            },status);
            Assert.Equal("Reviewing files…",status.Text);
            try
            {
                Await(working.Task.WaitAsync(TimeSpan.FromSeconds(6)));
                Assert.Equal(AssessmentPreparation.Working,status.Text);
                Assert.False(slow.IsCompleted);
            }
            finally { finish.Set(); }
            Assert.Throws<IOException>(() => Await(slow));
            Assert.Equal("Reviewing files…",status.Text);
        }
        finally { property.RemoveValueChanged(status,Observe); }
    });

    private static void VerifyApplyAllWorkflowChanges(string lab,Manager manager,ReviewItem adoption)
    {
        var copy = Directory.CreateDirectory(Path.Combine(lab,"Copied framework receipt")).FullName;
        File.WriteAllText(Path.Combine(copy,"Fixture.slnx"),"<Solution/>");
        var older = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.2","manifest.json")));
        foreach (var image in older.Plan(copy).Images)
        {
            var file = Storage.Resolve(copy,image.Path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file,image.After!);
        }
        var instructions = Path.Combine(copy,"AGENTS.md");
        var bytes = LegacySkills.WithRouting("Project instructions.\n"u8.ToArray(),Bundle.BuiltIn.Data.SchemaVersion,CodingTools.Codex);
        File.WriteAllBytes(instructions,bytes);
        var update = ReviewItem.Prepare(manager,new ProjectRow(manager,copy),Operation.Update);
        Assert.True(update.CanCompareGuidance,update.Detail);
        File.WriteAllBytes(instructions,LegacySkills.WithRouting("Project instructions.\n"u8.ToArray(),
            older.Kit.Data.SchemaVersion,CodingTools.Codex));
        var chooseTools = new ProjectRow(manager,copy);
        Assert.True(chooseTools.CanChooseTools);
        chooseTools.SetTools(CodingTools.Supported);
        var move = ReviewItem.Prepare(manager,chooseTools,Operation.Update);
        Assert.True(move.Ready,move.Detail);
        Assert.Equal(Operation.Move,move.Preview!.Operation);
        Assert.Contains($"Praxis 1.7.2 → {manager.Kit.Version}",move.Detail);
        File.WriteAllBytes(instructions,bytes);
        VerifyProjectRoutingViewer(manager,copy,update,bytes);
        var blocked = new ReviewItem("Conflicting project",Path.Combine(lab,"Conflict"),null,"Reconcile the overriding AGENTS.override.md.");
        var mixed = new ReviewWindow([adoption,update,blocked],Operation.Update,manager.Kit.Id);
        Assert.Equal("Accept and apply to 2 projects",mixed.Confirm.Content);
        Assert.Contains("2 ready   ·   1 skipped",mixed.Summary.Text);
        Assert.True(mixed.Confirm.IsEnabled);
        Assert.Equal([adoption.Folder,update.Folder],mixed.Reviews.Where(item => item.Ready).Select(item => item.Folder));
        Assert.Equal(bytes,File.ReadAllBytes(instructions));
        mixed.DeferWorkflowChange(update);
        Assert.Equal("Accept and apply to 1 project",mixed.Confirm.Content);
        Assert.Equal(adoption.Folder,Assert.Single(mixed.Reviews,item => item.Ready).Folder);
        mixed.Close();
    }

    [Fact]
    public void UpgradeReviewShowsActiveAndProposedGuidanceWithHistory() => fixture.Run(lab =>
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Upgrade with history")).FullName;
        const string userRules = "# Project rules\nRun the project checks before release.\n";
        var guidance = Path.Combine(path,"AGENTS.md");
        File.WriteAllText(guidance,userRules);
        var old = new Manager(Bundle.Open(Path.Combine(Repository.Root,"kits","1.7.7","manifest.json")));
        old.Apply(old.PlanSkills(path,["plan-runner"],[CodingTools.Codex],replaceGuidance:true));
        var active = userRules + File.ReadAllText(guidance);
        File.WriteAllText(guidance,active);
        var manager = new Manager(Bundle.BuiltIn);
        var item = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Update);
        Assert.True(item.Ready,item.Detail);
        Assert.Null(item.Preview!.ProjectRouting);
        if (Repository.GuideFolder == "framework")
        {
            Assert.False(item.CanCompareGuidance);
            return;
        }

        Assert.True(item.CanCompareGuidance);
        var comparison = new ProjectRoutingWindow(item.Name,item.Preview,item.Ready);
        Assert.Equal(active,comparison.Current.Text);
        Assert.Contains(".agents/framework/start.md",comparison.Current.Text);
        var proposed = active.Replace(".agents/framework/start.md",".agents/guidance/start.md",StringComparison.Ordinal);
        Assert.Equal(proposed,comparison.Proposed.Text);
        Assert.Equal(active,File.ReadAllText(guidance));
        Assert.Equal(userRules,File.ReadAllText(Path.Combine(path,"AGENTS.bak")));
        Render(comparison,950,630,"guidance-before-and-after");
        comparison.Close();
        manager.Apply(item.Preview);
        Assert.Equal(proposed,File.ReadAllText(guidance));

        var removal = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Uninstall);
        Assert.True(removal.Ready,removal.Detail);
        Assert.True(removal.CanCompareGuidance);
        var uninstall = new ReviewWindow([removal],Operation.Uninstall,manager.Kit.Id);
        Assert.Equal("Uninstall Praxis",uninstall.Confirm.Content);
        Assert.Contains("This ends the adoption",uninstall.Footer.Text);
        uninstall.Close();
    });

    [Fact]
    public void GuidanceComparisonHandlesAnOriginalFileWithAnotherEncoding() => fixture.Run(lab =>
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Non-UTF-8 guidance")).FullName;
        var file = Path.Combine(path,"AGENTS.md");
        byte[] original = [0xE9,0x0A];
        File.WriteAllBytes(file,original);
        var manager = new Manager(Bundle.BuiltIn);
        var item = ReviewItem.Prepare(manager,new ProjectRow(manager,path),Operation.Update);
        Assert.True(item.Ready,item.Detail);
        Assert.True(item.CanCompareGuidance);
        var comparison = new ProjectRoutingWindow(item.Name,item.Preview!,item.Ready);
        Assert.Contains("cannot display as UTF-8",comparison.Current.Text);
        Assert.Equal(Storage.Utf8.GetString(item.Preview!.GuidanceImage!.After!),comparison.Proposed.Text);
        Assert.Equal(original,File.ReadAllBytes(file));
        comparison.Close();
    });

    private static void VerifyProjectRoutingViewer(Manager manager,string folder,ReviewItem unchanged,byte[] instructions)
    {
        var path = Path.Combine(folder,"AGENTS.md");
        var view = new ProjectRoutingWindow(unchanged.Name,unchanged.Preview!,unchanged.Ready);
        Assert.Equal(path,view.FilePath.Text);
        Assert.Equal(Storage.Utf8.GetString(instructions),view.Current.Text);
        Assert.True(view.Current.IsReadOnly);
        Assert.Equal(Visibility.Collapsed,view.ProposedPanel.Visibility);
        Assert.Contains("leaves AGENTS.md as it is",view.Summary.Text);
        Assert.Contains("Accept and apply",view.NextStep.Text);
        Render(view,840,560,"project-routing-unchanged");
        view.GoToSection();
        Assert.Equal(view.Current.Text.IndexOf("## Praxis engineering workflows",StringComparison.Ordinal),view.Current.CaretIndex);
        view.Close();
        Assert.Equal(instructions,File.ReadAllBytes(path));

        byte[] before = [..LegacySkills.WithRouting("# Local instructions\r\n"u8.ToArray(),Bundle.BuiltIn.Data.SchemaVersion,CodingTools.ClaudeCode),.."\r\n## Verification\r\nBuild before release.\r\n"u8];
        File.WriteAllBytes(path,before);
        try
        {
            var changed = ReviewItem.Prepare(manager,new ProjectRow(manager,folder),Operation.Update);
            Assert.True(changed.Ready,changed.Detail);
            var comparison = new ProjectRoutingWindow(changed.Name,changed.Preview!,changed.Ready);
            Assert.Equal(Visibility.Visible,comparison.ProposedPanel.Visibility);
            Assert.True(comparison.Proposed.IsReadOnly);
            Assert.Contains(".claude/skills/",comparison.Current.Text);
            Assert.Contains(".agents/skills/",comparison.Proposed.Text);
            Assert.Contains("changes only the Praxis section",comparison.Summary.Text);
            Assert.Contains("Codex",comparison.Explanation.Text);
            Assert.StartsWith("# Local instructions",comparison.Proposed.Text);
            Assert.EndsWith("Build before release.\r\n",comparison.Proposed.Text);
            Render(comparison,670,460,"project-routing-comparison");
            comparison.GoToSection();
            Assert.Equal(comparison.Proposed.Text.IndexOf("## Praxis engineering workflows",StringComparison.Ordinal),comparison.Proposed.CaretIndex);
            comparison.Close();
            Assert.Equal(before,File.ReadAllBytes(path));
        }
        finally
        {
            File.WriteAllBytes(path,instructions);
        }
    }

    private static void VerifyBatchAndFailedRefresh(string lab,Manager manager)
    {
        string Create(string name)
        {
            var path = Directory.CreateDirectory(Path.Combine(lab,"Review corrections",name)).FullName;
            File.WriteAllText(Path.Combine(path,"Fixture.slnx"),"<Solution/>");
            return path;
        }
        var installed = Create("Installed");
        var second = Create("Second installed");
        var fresh = Create("Fresh");
        var conflicted = Create("Will change after preview");
        manager.Apply(manager.Plan(installed));
        manager.Apply(manager.Plan(second));
        bool failScan = false;
        var window = new MainWindow(null,() => failScan
            ? throw new IOException("Controlled inventory failure.") : [..CodingTools.Supported]);
        Await(window.SaveChoicesAsync(WorkspaceSettings.Empty with { Projects = [installed,second,fresh,conflicted] }));
        ProjectRow Row(string path) => window.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == path);
        var firstMove = Row(installed);
        firstMove.SetTools([CodingTools.Codex,CodingTools.ClaudeCode]);
        var secondMove = Row(second);
        secondMove.SetTools([CodingTools.ClaudeCode]);
        var pairOfMoves = ReviewItem.PrepareSelection(manager,[firstMove,secondMove],Operation.Update);
        Assert.All(pairOfMoves,item =>
        {
            Assert.False(item.Ready);
            Assert.Contains("individually",item.Detail);
        });
        secondMove.ResetChoices();
        var oneMove = Assert.Single(ReviewItem.PrepareSelection(manager,[firstMove],Operation.Update));
        Assert.True(oneMove.Ready,oneMove.Detail);
        Assert.Equal(Operation.Move,oneMove.Preview!.Operation);
        Assert.True(oneMove.Preview.RequiresIndividualReview);

        Row(fresh).SetSkills(["ui-review"]);
        var installs = ReviewItem.PrepareSelection(manager,[Row(fresh),Row(conflicted)],Operation.Update);
        Assert.All(installs,item => Assert.True(item.Ready,item.Detail));
        var mixed = ReviewItem.PrepareSelection(manager,[firstMove,Row(fresh),Row(conflicted)],Operation.Update);
        Assert.False(mixed[0].Ready);
        Assert.Contains("individually",mixed[0].Detail);
        Assert.Equal(2,mixed.Count(item => item.Ready));
        Assert.Equal([CodingTools.Codex,CodingTools.ClaudeCode],firstMove.Tools);
        foreach (var row in new[] { firstMove,Row(fresh),Row(conflicted) }) row.Checked = true;
        window.Search.Text = " ";
        Assert.True(window.Review.IsEnabled);

        File.WriteAllText(Path.Combine(conflicted,"AGENTS.override.md"),"Project-owned override added after review.");
        var results = manager.ApplyBatch(mixed.Where(item => item.Ready).Select(item => item.Preview!).ToArray());
        Assert.True(results[0].Succeeded,results[0].Detail);
        Assert.False(results[1].Succeeded);
        failScan = true;
        string[] report = [];
        Await(window.PresentApplyResultsAsync(results,mixed,(_,lines) => report = lines.ToArray()));
        Assert.Contains("1 completed",window.Notice.Text);
        Assert.Contains("1 failed",window.Notice.Text);
        Assert.Contains("1 skipped",window.Notice.Text);
        Assert.Contains("Rescan to enable changes",window.Notice.Text);
        Assert.Contains(report,line => line.Contains(fresh) && line.Contains(results[0].Detail));
        Assert.Contains(report,line => line.Contains(conflicted) && line.Contains(results[1].Detail));
        Assert.Contains(report,line => line.Contains(installed) && line.Contains("individually"));
        Assert.Contains(report,line => line.Contains("Controlled inventory failure."));
        Assert.False(window.Review.IsEnabled);
        Assert.Null(Row(fresh).Info.Version);
        Assert.Equal(manager.Kit.Version,manager.Inspect(fresh).Version);

        failScan = false;
        Await(window.ScanAsync());
        Assert.Equal(manager.Kit.Version,Row(fresh).Info.Version);
        Assert.False(Row(fresh).ChoicesOnHold);
        Assert.False(Row(fresh).Checked);
        Assert.Equal(["ui-review"],Row(fresh).Skills);
        Assert.True(window.Review.IsEnabled);
        Assert.Equal([CodingTools.Codex,CodingTools.ClaudeCode],Row(installed).Tools);
        var move = Assert.Single(ReviewItem.PrepareSelection(manager,[Row(installed)],Operation.Update));
        var moved = manager.ApplyBatch([move.Preview!]);
        Assert.True(Assert.Single(moved).Succeeded);
        Assert.Equal([CodingTools.Codex,CodingTools.ClaudeCode],manager.Inspect(installed).InstalledTools);
        Await(window.RefreshAfterApplyAsync(moved,[move]));
        Assert.True(window.ConfirmClose(() => false));

        var originalSkills = manager.Inspect(second).InstalledSkills;
        manager.Apply(manager.PlanSkills(second,[],[CodingTools.Codex]));
        Await(window.ScanAsync());
        var rollbackRow = Row(second);
        rollbackRow.Checked = true;
        window.Rows.SelectedItem = rollbackRow;
        Assert.False(rollbackRow.HasEdits);
        var rollback = ReviewItem.Prepare(manager,rollbackRow,Operation.Rollback);
        Assert.True(rollback.Ready,rollback.Detail);
        Assert.False(rollback.HoldsSkills || rollback.HoldsTools);
        var rolledBack = manager.ApplyBatch([rollback.Preview!]);
        Assert.True(Assert.Single(rolledBack).Succeeded);
        Await(window.PresentApplyResultsAsync(rolledBack,[rollback],(_,_) => { }));
        Assert.Equal(originalSkills,Row(second).Skills);
        Assert.False(Row(second).ChoicesOnHold);
        Assert.True(Row(second).CanEdit);
        Assert.False(Row(second).Checked);
        Assert.DoesNotContain("on hold",window.Selection.Text);
        Row(second).Checked = true;
        Assert.True(window.Review.IsEnabled);

        Row(second).SetSkills(["plan-runner"]);
        manager.Apply(manager.PlanSkills(second,["documentation-refresh"],[CodingTools.Codex]));
        Await(window.ScanAsync());
        foreach (var row in window.Rows.Items.Cast<ProjectRow>()) row.Checked = false;
        var choicesTask = window.CreateApplyReviewAsync();
        Await(choicesTask);
        var choicesWindow = choicesTask.GetAwaiter().GetResult();
        var heldReview = Assert.Single(choicesWindow.Reviews);
        Await(choicesWindow.ChoosePendingAsync(heldReview,restore:true));
        var prepared = Assert.Single(choicesWindow.Reviews);
        Assert.True(prepared.Ready,prepared.Detail);
        Assert.True(prepared.HasPendingChoices);
        Assert.Equal(["documentation-refresh"],manager.Inspect(second).InstalledSkills);
        var appliedChoices = manager.ApplyBatch([prepared.Preview!]);
        Assert.True(Assert.Single(appliedChoices).Succeeded);
        Await(window.PresentApplyResultsAsync(appliedChoices,[prepared],(_,_) => { }));
        Assert.Equal(["plan-runner"],Row(second).Skills);
        Assert.False(Row(second).ChoicesOnHold);
        Assert.False(Row(second).Checked);
        choicesWindow.Close();
        window.Close();
    }

    private static void VerifyApplyTargets(MainWindow window,ProjectRow[] rows)
    {
        window.Rows.SelectedItem = rows[1];
        Assert.True(window.Review.IsEnabled);
        Assert.All(rows,row => Assert.False(row.Checked));
        Assert.Equal($"Preview for {rows[1].Name}",window.Selection.Text);
        AssertOnlyTarget(rows[1]);
        Assert.False(File.Exists(Path.Combine(rows[1].Root,".agents/framework.lock.json")));

        window.Rows.SelectedItem = rows[2];
        AssertOnlyTarget(rows[2]);
        window.Search.Text = rows[2].Name;
        Assert.Same(rows[2],window.Rows.SelectedItem);
        window.SelectAll.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        window.Search.Text = rows[1].Name;
        window.Rows.SelectedItem = rows[1];
        Assert.Contains("1 outside filter",window.Selection.Text);
        AssertOnlyTarget(rows[2]);

        window.ClearSelection.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        AssertOnlyTarget(rows[1]);
        window.Search.Text = rows[2].Name;
        Assert.Null(window.Rows.SelectedItem);
        Assert.False(window.Review.IsEnabled);
        window.Search.Clear();
        Assert.Null(window.Rows.SelectedItem);
        Assert.False(window.Review.IsEnabled);

        void AssertOnlyTarget(ProjectRow expected)
        {
            var pending = window.CreateApplyReviewAsync();
            Await(pending);
            var preview = pending.GetAwaiter().GetResult();
            Assert.Equal(expected.Root,Assert.Single(preview.Reviews).Folder);
            Assert.True(preview.Confirm.IsEnabled);
            preview.Close();
        }
    }

    private static void VerifySelectionWithReplacement(string lab)
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Selected checkout")).FullName;
        File.WriteAllText(Path.Combine(path,"Project.csproj"),"<Project/>");
        var window = new MainWindow(null,() => [CodingTools.Codex]);
        Await(window.SaveChoicesAsync(WorkspaceSettings.Empty with { Projects = [path] }));
        var original = Assert.IsType<ProjectRow>(Assert.Single(window.Rows.Items));
        window.Rows.SelectedItem = original;
        Assert.True(window.Review.IsEnabled);

        Directory.Move(path,Path.Combine(lab,"Previous selected checkout"));
        Directory.CreateDirectory(path);
        File.WriteAllText(Path.Combine(path,"Project.csproj"),"<Project/>");
        Await(window.ScanAsync());
        var replacement = Assert.IsType<ProjectRow>(Assert.Single(window.Rows.Items));
        Assert.Equal(original.Root,replacement.Root);
        Assert.NotEqual(original.Info.CheckoutToken,replacement.Info.CheckoutToken);
        Assert.Null(window.Rows.SelectedItem);
        Assert.False(window.Review.IsEnabled);
        window.Rows.SelectedItem = replacement;
        Assert.True(window.Review.IsEnabled);
        window.Close();
    }

    private static void VerifySkillChoicesWithUnreadableSource(string lab)
    {
        var path = Directory.CreateDirectory(Path.Combine(lab,"Locked project source")).FullName;
        var source = Path.Combine(path,"JobStore.cs");
        File.WriteAllText(Path.Combine(path,"Fixture.csproj"),"<Project/>");
        File.WriteAllText(source,"File.WriteAllText(\"jobs.json\", \"[]\");");
        var window = new MainWindow(null,() => [CodingTools.Codex]);
        using (File.Open(source,FileMode.Open,FileAccess.Read,FileShare.None))
        {
            Await(window.SaveChoicesAsync(WorkspaceSettings.Empty with { Projects = [path] }));
            var row = Assert.IsType<ProjectRow>(Assert.Single(window.Rows.Items));
            Assert.Equal(Bundle.BuiltIn.Skills,row.Skills);
            Assert.Null(window.Notice.ToolTip);
        }
        window.Close();
    }

    private static void VerifyFrameworkDraftWorkflow(string lab)
    {
        var library = Directory.CreateDirectory(Path.Combine(lab,"Framework library")).FullName;
        var preferences = new WorkspaceStore(Path.Combine(lab,"Framework preferences"));
        var manager = new MainWindow(preferences,() => [CodingTools.Codex]);
        Await(manager.StartAsync());
        var create = manager.FrameworkLibrary.CreateFrameworkDraftAsync(Bundle.BuiltIn,library);
        Await(create);
        var draft = Assert.IsType<FrameworkDraft>(create.GetAwaiter().GetResult());
        Assert.Equal(Path.Combine(library,$"{Bundle.BuiltIn.Version}-draft"),draft.Folder);
        Assert.Equal([draft.Folder],preferences.Load().FrameworkDrafts);
        Directory.Delete(Path.Combine(draft.Folder,"skills","code-review"),true);
        InstallerTests.WriteDraftSkill(draft.Folder,"release-sanity");
        var dialog = new FrameworkDraftWindow(FrameworkDraft.Open(draft.Folder),manager.FrameworkLibrary.SaveFrameworkVersionAsync);
        dialog.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        Await(dialog.PreviewUpdate);
        Assert.True(dialog.Save.IsEnabled,dialog.Status.Text);
        Assert.Contains("Add   skills/release-sanity/SKILL.md",dialog.Changes.Items.Cast<string>());
        Assert.Contains("Retire   skills/code-review/SKILL.md",dialog.Changes.Items.Cast<string>());
        var newSkill = Assert.Single(dialog.Skills.Items.Cast<DraftSkill>(),row => row.Name == "release-sanity");
        var editor = (Border)dialog.Skills.ItemTemplate.LoadContent();
        editor.DataContext = newSkill;
        editor.Measure(new Size(650,double.PositiveInfinity));
        editor.Arrange(new Rect(0,0,650,editor.DesiredSize.Height));
        editor.UpdateLayout();
        Assert.Equal("release-sanity",Assert.IsType<TextBlock>(editor.Child).Text);
        var marker = Path.Combine(draft.Folder,FrameworkInventory.DraftMarker);
        using (File.Open(marker,FileMode.Open,FileAccess.Read,FileShare.None))
        {
            dialog.ReloadFiles.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Await(dialog.PreviewUpdate);
            Assert.False(dialog.Save.IsEnabled);
        }
        dialog.VersionInput.Text = InstallerTests.LaterRelease;
        Await(dialog.PreviewUpdate);
        Assert.True(dialog.Save.IsEnabled,dialog.Status.Text);
        dialog.VersionInput.Text = "1.7.";
        Await(dialog.PreviewUpdate);
        Assert.False(dialog.Save.IsEnabled);
        Assert.Null(dialog.Reviewed);
        Assert.Contains("three-part framework version",dialog.Status.Text);
        dialog.VersionInput.Text = InstallerTests.LaterRelease;
        Assert.False(dialog.Save.IsEnabled);
        dialog.VersionInput.Text = InstallerTests.NextRelease;
        Await(dialog.PreviewUpdate);
        Assert.Equal(InstallerTests.NextRelease,dialog.Reviewed!.Version);
        const string edited = "skills/documentation-refresh/SKILL.md";
        var skillPath = Path.Combine(draft.Folder,edited);
        var validSkill = File.ReadAllText(skillPath);
        File.AppendAllText(skillPath,"\n[Broken link](absent.md)\n");
        dialog.Save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Await(dialog.SaveUpdate);
        Assert.Contains("link",dialog.Status.Text,StringComparison.OrdinalIgnoreCase);
        Assert.False(Directory.Exists(Path.Combine(library,InstallerTests.NextRelease)));
        Assert.Empty(preferences.Load().Kits);
        dialog.ReloadFiles.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Await(dialog.PreviewUpdate);
        Assert.False(dialog.Save.IsEnabled);
        File.WriteAllText(skillPath,validSkill);
        dialog.ReloadFiles.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Await(dialog.PreviewUpdate);
        Assert.True(dialog.Save.IsEnabled,dialog.Status.Text);
        File.AppendAllText(skillPath,"\nVerify the draft reload.\n");
        Assert.DoesNotContain("Update   " + edited,dialog.Changes.Items.Cast<string>());
        dialog.ReloadFiles.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Await(dialog.PreviewUpdate);
        Assert.Contains("Update   " + edited,dialog.Changes.Items.Cast<string>());
        dialog.AliasInput.Text = "  Project guidance  ";
        File.AppendAllText(skillPath,"\nA change after review.\n");
        dialog.Save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Await(dialog.SaveUpdate);
        Assert.Contains("changed since the preview",dialog.Status.Text);
        Assert.Equal("  Project guidance  ",dialog.AliasInput.Text);
        Assert.Empty(preferences.Load().Kits);
        dialog.ReloadFiles.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Await(dialog.PreviewUpdate);
        Render(dialog,760,635,"framework-draft");
        Await(manager.FrameworkLibrary.SaveFrameworkVersionAsync(dialog.Reviewed!,dialog.AliasInput.Text));
        Assert.Equal(Bundle.BuiltIn.Version,manager.Release.Text);
        var restarted = new MainWindow(preferences,() => [CodingTools.Codex]);
        Await(restarted.StartAsync());
        var registered = Assert.Single(preferences.Load().Kits);
        Assert.Equal(InstallerTests.NextRelease,registered.Version);
        Assert.Equal("Project guidance",registered.Alias);
        VerifyDraftPicker(lab,manager,preferences,draft,registered);
        Await(restarted.StartAsync());
        VerifyFrameworkManagement(restarted,preferences,registered);
        dialog.Close();
        manager.Close();
        restarted.Close();
    }

    private static void VerifyEditedFrameworkSelection(string lab,bool inArchive)
    {
        var fixture = Directory.CreateDirectory(Path.Combine(lab,inArchive ? "Edited archive release" : "Edited local release")).FullName;
        var library = Directory.CreateDirectory(Path.Combine(fixture,"kits")).FullName;
        var baseline = FrameworkDraft.Create(Bundle.BuiltIn,library).Review(InstallerTests.NextRelease).Save();
        if (inArchive)
        {
            File.WriteAllText(Path.Combine(fixture,"Praxis.slnx"),"<Solution/>");
            var engine = Directory.CreateDirectory(Path.Combine(fixture,"src","Praxis.Engine"));
            File.WriteAllText(Path.Combine(engine.FullName,"Praxis.Engine.csproj"),"<Project/>");
        }
        var preferences = Path.Combine(fixture,"Preferences");
        var store = new WorkspaceStore(preferences);
        var manager = new MainWindow(store,() => [CodingTools.Codex]);
        Await(manager.StartAsync());
        var window = manager.CreateFrameworkManagerWindow();
        Await(window.AddReleaseAsync(baseline.Source!,baseline.Version,null));
        Await(window.UseAsync(Assert.IsType<FrameworkListEntry>(window.Frameworks.SelectedItem)));
        var row = Assert.IsType<FrameworkListEntry>(window.Frameworks.SelectedItem);
        var saved = Assert.Single(store.Load().Kits);
        Assert.Equal(saved.Version,manager.CurrentFrameworkVersion);
        Assert.True(window.UseCurrent.IsEnabled);
        const string guidance = "guidance/modules/ui.md";
        const string skill = "skills/ui-review/SKILL.md";
        var source = Path.GetDirectoryName(saved.Manifest)!;
        File.AppendAllText(Path.Combine(source,guidance),"\nVerify the selected row.\n");
        File.AppendAllText(Path.Combine(source,skill),"\nVerify the highlighted project.\n");
        File.WriteAllBytes(Path.Combine(source,skill + ".bak"),baseline.Sources[skill]);

        var managedLibrary = Path.Combine(preferences,"frameworks");
        var destination = inArchive ? managedLibrary : library;
        var offered = Assert.IsType<FrameworkDraft.ReleaseEdits>(saved.InspectEdits());
        Assert.Equal([guidance,skill],offered.Changes);
        var temporary = new MainWindow(null,() => [CodingTools.Codex]);
        Assert.Null(temporary.FrameworkLibrary.EditedFrameworkLibrary(offered));
        temporary.Close();
        Await(window.UseAsync(row,_ => false,_ => throw new InvalidOperationException("Review was declined.")));
        Assert.Equal("Review cancelled.",window.Status.Text);
        Assert.Empty(store.Load().FrameworkDrafts);
        if (inArchive)
        {
            Assert.Contains("protected",Assert.Throws<InvalidDataException>(() => offered.CreateDraft(library)).Message);
            File.WriteAllText(managedLibrary,"This file blocks creation of the draft library.");
            var blocked = window.UseAsync(row,_ => true,_ => throw new InvalidOperationException("The library was unavailable."));
            Await(blocked);
            Assert.False(blocked.GetAwaiter().GetResult());
            Assert.Contains(managedLibrary,window.Status.Text,StringComparison.OrdinalIgnoreCase);
            Assert.Empty(store.Load().FrameworkDrafts);
            Assert.Equal(saved.Version,manager.CurrentFrameworkVersion);
            File.Delete(managedLibrary);
        }

        var opened = window.UseAsync(row,edits =>
        {
            Assert.Equal([guidance,skill],edits.Changes);
            Assert.Equal(saved.Version,manager.CurrentFrameworkVersion);
            Assert.Equal(saved,Assert.Single(store.Load().Kits));
            Assert.Empty(store.Load().FrameworkDrafts);
            return true;
        },dialog =>
        {
            Assert.Equal(destination,Path.GetDirectoryName(Assert.Single(store.Load().FrameworkDrafts)));
            Assert.Equal(["Edited source   " + guidance,"Edited source   " + skill,"Excluded   " + skill + ".bak"],
                dialog.Changes.Items.Cast<string>());
            dialog.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
            Await(dialog.PreviewUpdate);
            Assert.True(dialog.Save.IsEnabled,dialog.Status.Text);
            Assert.Equal("_Add and use framework",dialog.Save.Content);
            Assert.Equal(["Update   " + guidance,"Update   " + skill,"Excluded   " + skill + ".bak"],
                dialog.Changes.Items.Cast<string>());
            Assert.Equal(saved.Version,manager.CurrentFrameworkVersion);
            Render(dialog,760,635,inArchive ? "edited-archive-framework" : "edited-framework");
            Await(window.SaveAndUseEditedFrameworkAsync(dialog.Reviewed!,null));
            dialog.Close();
            return true;
        });
        Await(opened);
        Assert.True(opened.GetAwaiter().GetResult(),window.Status.Text);

        Assert.Equal(InstallerTests.LaterRelease,manager.CurrentFrameworkVersion);
        Assert.Equal($"Framework {InstallerTests.LaterRelease} is current.",window.Status.Text);
        Assert.Contains(saved,store.Load().Kits);
        var published = store.Load().Kits.Single(kit => kit.Version == InstallerTests.LaterRelease).Open();
        Assert.Equal(published.Id,store.Load().CurrentFrameworkId);
        Assert.Equal(Path.Combine(destination,InstallerTests.LaterRelease,"manifest.json"),published.Source);
        Assert.Equal(File.ReadAllBytes(Path.Combine(source,guidance)),published.Sources[guidance]);
        Assert.DoesNotContain(skill + ".bak",published.Sources.Keys);
        Assert.Throws<InvalidDataException>(() => saved.Open());
        window.Close();
        manager.Close();
    }

    private static void VerifyPromotedFrameworkRegistration(string lab)
    {
        var included = Bundle.BuiltIn;
        var project = Directory.CreateDirectory(Path.Combine(lab,"Promotion project")).FullName;
        File.WriteAllText(Path.Combine(project,"Project.slnx"),"<Solution/>");
        var other = new KitRegistration(Path.Combine(lab,"Other","manifest.json"),InstallerTests.NextRelease,new string('B',64));
        foreach (bool matches in new[] { true,false })
        {
            var profile = Directory.CreateDirectory(Path.Combine(lab,matches ? "Promoted kit" : "Conflicting kit"));
            var store = new WorkspaceStore(profile.FullName);
            var saved = new KitRegistration(Path.Combine(lab,"Moved library","manifest.json"),included.Version,
                matches ? included.Id : new string('A',64)) { Alias = "Local framework" };
            var prior = WorkspaceSettings.Empty with
            {
                Projects = [project], Kits = [saved,other], CurrentFrameworkId = matches ? included.Id : null
            };
            File.WriteAllText(store.Location,JsonSerializer.Serialize(prior,new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
            var manager = new MainWindow(store,() => [CodingTools.Codex]);
            Await(manager.StartAsync());
            Assert.Equal(Visibility.Collapsed,manager.PreferenceWarning.Visibility);
            Assert.Equal(project,Assert.IsType<ProjectRow>(Assert.Single(manager.Rows.Items)).Root);
            Assert.Equal(included.Version,manager.CurrentFrameworkVersion);
            var dialog = manager.CreateFrameworkManagerWindow();
            var row = Assert.Single(dialog.Frameworks.Items.Cast<FrameworkListEntry>(),entry => entry.Version == included.Version);
            Assert.Null(row.Registration);
            Assert.Equal(matches ? saved.Alias : null,row.Alias);
            Assert.Equal(matches ? "" : $"A saved framework also uses version {included.Version}. Manager uses the included release for this version.",
                dialog.Status.Text);
            Assert.Equal(other,Assert.Single(manager.FrameworkLibrary.LocalFrameworks));
            manager.FrameworkLibrary.SetFrameworkAlias(included.Version,matches ? null : "Included framework");
            var loaded = store.Load();
            Assert.Equal(matches ? new[] { other } : [saved,other],loaded.Kits);
            Assert.Null(loaded.CurrentFrameworkId);
            Assert.Equal(matches ? null : "Included framework",loaded.IncludedAlias?.Alias);
            dialog.Close();
            manager.Close();
        }
    }

    private static void VerifyFrameworkManagement(MainWindow restarted,WorkspaceStore preferences,KitRegistration registered)
    {
        var frameworks = restarted.CreateFrameworkManagerWindow();
        var included = Assert.Single(frameworks.Frameworks.Items.Cast<FrameworkListEntry>(),row => row.Version == Bundle.BuiltIn.Version);
        Assert.True(restarted.UsingIncludedFramework);
        Assert.True(File.Exists(IncludedFramework.Manifest));
        Assert.Equal(IncludedFramework.Folder,included.Folder);
        Assert.Equal(IncludedFramework.Manifest,IncludedFramework.Open().Source);
        var cancelled = restarted.ScanAsync();
        restarted.CancelScan();
        Await(cancelled);
        Assert.Contains("cancelled",restarted.Notice.Text);
        EditFrameworkAlias(frameworks,included,"  Standard toolkit  ");
        Assert.Equal("Standard toolkit",included.Alias);
        Assert.Equal("Framework release: Standard toolkit",restarted.ReleaseSource.Text);
        Assert.Contains("Standard toolkit",frameworks.Current.Text);
        var release = Assert.Single(frameworks.Frameworks.Items.Cast<FrameworkListEntry>(),row => row.Version == InstallerTests.NextRelease);
        Assert.Equal("Project guidance",release.Alias);
        Assert.Equal(Path.GetDirectoryName(registered.Manifest),release.Folder);
        frameworks.Frameworks.SelectedItem = release;
        Assert.True(frameworks.UseCurrent.IsEnabled);
        Assert.True(frameworks.CreateDraft.IsEnabled);
        Assert.True(frameworks.RemoveFramework.IsEnabled);
        Render(frameworks,730,495,"manage-frameworks");
        Await(frameworks.UseAsync(release));
        Assert.Equal(InstallerTests.NextRelease,restarted.Release.Text);
        Assert.Equal("Framework release: Project guidance",restarted.ReleaseSource.Text);
        Render(restarted,980,660,"framework-header");
        Assert.InRange(restarted.Surface.RowDefinitions[0].ActualHeight,73.5,74.5);
        Assert.Empty(restarted.Rows.Items);
        Assert.Contains("Project guidance",frameworks.Current.Text);
        var current = Assert.IsType<FrameworkListEntry>(frameworks.Frameworks.SelectedItem);
        var manifest = File.ReadAllBytes(registered.Manifest);
        EditFrameworkAlias(frameworks,current,"  Team library  ");
        Assert.Same(current,frameworks.Frameworks.SelectedItem);
        Assert.Equal("Framework release: Team library",restarted.ReleaseSource.Text);
        Assert.Contains("Team library",frameworks.Current.Text);
        Assert.Equal(registered with { Alias = "Team library" },Assert.Single(preferences.Load().Kits));
        Assert.Equal(manifest,File.ReadAllBytes(registered.Manifest));
        EditFrameworkAlias(frameworks,current," ");
        Assert.Equal("Framework release",restarted.ReleaseSource.Text);
        Assert.Null(Assert.Single(preferences.Load().Kits).Alias);
        EditFrameworkAlias(frameworks,current,"Team library");
        Await(frameworks.RemoveAsync(registered));
        Assert.Equal(Bundle.BuiltIn.Version,restarted.Release.Text);
        Assert.True(restarted.UsingIncludedFramework);
        Assert.Equal("Framework release: Standard toolkit",restarted.ReleaseSource.Text);
        Assert.Empty(preferences.Load().Kits);
        Assert.True(File.Exists(registered.Manifest));
        var inspected = KitRegistration.InspectLocal(registered.Manifest);
        Await(frameworks.AddReleaseAsync(inspected.Manifest,inspected.Version,"  "));
        var added = Assert.Single(preferences.Load().Kits);
        Assert.Null(added.Alias);
        Assert.Equal(registered.Digest,added.Digest);
        Assert.Throws<InvalidDataException>(() => { Await(frameworks.AddReleaseAsync(inspected.Manifest,inspected.Version,null)); });
        Assert.Equal(added,Assert.Single(preferences.Load().Kits));
        Await(frameworks.UseAsync(Assert.IsType<FrameworkListEntry>(frameworks.Frameworks.SelectedItem)));
        Assert.Equal("Framework release",restarted.ReleaseSource.Text);
        Assert.Equal(InstallerTests.NextRelease,restarted.Release.Text);
        Render(frameworks,730,495,"manage-frameworks-empty-alias");
        using (File.Open(preferences.Location,FileMode.Open,FileAccess.Read,FileShare.None))
        {
            var unsaved = EditFrameworkAlias(frameworks,(FrameworkListEntry)frameworks.Frameworks.SelectedItem,"Unsaved name");
            Assert.Equal("Unsaved name",unsaved.Text);
            Assert.Contains("Could not save",frameworks.Status.Text);
            Assert.Equal("Framework release",restarted.ReleaseSource.Text);
        }
        frameworks.Close();
        var next = new MainWindow(preferences,() => [CodingTools.Codex]);
        Await(next.StartAsync());
        Assert.Equal(InstallerTests.NextRelease,next.Release.Text);
        Assert.Equal("Framework release",next.ReleaseSource.Text);
        Assert.Null(Assert.Single(preferences.Load().Kits).Alias);
        var afterRestart = next.CreateFrameworkManagerWindow();
        using (File.Open(preferences.Location,FileMode.Open,FileAccess.Read,FileShare.None))
        {
            Await(afterRestart.UseAsync(included));
            Assert.Contains("Could not save",afterRestart.Status.Text);
            Assert.Equal(InstallerTests.NextRelease,next.Release.Text);
        }
        Await(next.StartAsync());
        Await(afterRestart.UseAsync(included));
        Assert.Equal("Framework release: Standard toolkit",next.ReleaseSource.Text);
        Assert.Null(preferences.Load().CurrentFrameworkId);
        afterRestart.Close();
        next.Close();
    }

    private static TextBox EditFrameworkAlias(FrameworkManagerWindow window,FrameworkListEntry row,string alias)
    {
        var view = Assert.IsType<GridView>(window.Frameworks.View);
        var editor = Assert.IsType<TextBox>(view.Columns[1].CellTemplate.LoadContent());
        editor.DataContext = row;
        editor.SetCurrentValue(TextBox.TextProperty,alias);
        editor.RaiseEvent(new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice,0,editor,window.Frameworks)
        {
            RoutedEvent = Keyboard.LostKeyboardFocusEvent
        });
        return editor;
    }

    private static void VerifyDraftPicker(string lab,MainWindow manager,WorkspaceStore preferences,
        FrameworkDraft draft,KitRegistration release)
    {
        var sibling = Directory.CreateDirectory(Path.Combine(lab,"Second library")).FullName;
        var stale = manager.FrameworkLibrary.CreateFrameworkDraftAsync(Bundle.BuiltIn,sibling);
        Await(stale);
        var missing = stale.GetAwaiter().GetResult()!;
        missing.PrepareDeletion().Delete();
        var picker = new FrameworkDraftPicker(() => manager.FrameworkLibrary.DraftFolders,manager.FrameworkLibrary.ForgetDraft);
        Await(picker.LoadAsync());
        var rows = picker.Drafts.Items.Cast<SavedDraft>().ToArray();
        Assert.Equal(2,rows.Length);
        Assert.Equal(Path.GetFileName(rows[0].Path),Path.GetFileName(rows[1].Path));
        picker.Drafts.SelectedItem = rows.Single(row => row.Draft == null);
        Assert.Contains("missing",picker.Status.Text,StringComparison.OrdinalIgnoreCase);
        Assert.True(picker.Forget.IsEnabled);
        Assert.Equal("_Install",picker.InstallDraft.Content);
        Assert.False(picker.InstallDraft.IsEnabled);
        Assert.False(picker.DeleteDraft.IsEnabled);
        Await(picker.ForgetAsync((SavedDraft)picker.Drafts.SelectedItem));
        Assert.Equal([draft.Folder],preferences.Load().FrameworkDrafts);
        var available = Assert.IsType<SavedDraft>(Assert.Single(picker.Drafts.Items));
        picker.Drafts.SelectedItem = available;
        Assert.True(picker.InstallDraft.IsEnabled);
        Assert.True(picker.DeleteDraft.IsEnabled);
        Render(picker,780,465,"install-draft");
        Await(picker.DeleteAsync(available,_ => false));
        Assert.True(Directory.Exists(draft.Folder));
        Await(picker.DeleteAsync(available,path => path == draft.Folder));
        Assert.False(Directory.Exists(draft.Folder));
        Assert.Empty(preferences.Load().FrameworkDrafts);
        Assert.Equal(release.Digest,Bundle.Open(release.Manifest).Id);
        Assert.Contains("deleted",picker.Status.Text,StringComparison.OrdinalIgnoreCase);
        picker.Close();
    }

    private static void Await(Task task)
    {
        var frame = new DispatcherFrame();
        task.GetAwaiter().OnCompleted(() => frame.Continue=false);
        Dispatcher.PushFrame(frame);
        task.GetAwaiter().GetResult();
    }

    private static void VerifyProjectColours(MainWindow window,ProjectRow[] rows,AboutWindow about)
    {
        var accent = Assert.IsType<SolidColorBrush>(window.Review.Background);
        Assert.True(accent.Color.B > accent.Color.G && accent.Color.B > accent.Color.R);
        Assert.Same(accent,window.SelectAll.Foreground);
        Assert.Same(accent,about.ViewLicense.Foreground);

        Color Badge(ProjectRow row)
        {
            var item = Assert.IsType<ListBoxItem>(window.Rows.ItemContainerGenerator.ContainerFromItem(row));
            var surface = Assert.IsType<Border>(item.Template.FindName("Surface",item));
            var presenter = Assert.Single(Assert.IsType<Grid>(surface.Child).Children.OfType<ContentPresenter>());
            var label = Assert.IsType<TextBlock>(window.Rows.ItemTemplate.FindName("StatusLabel",presenter));
            Assert.Equal(row.Status,label.Text);
            return Assert.IsType<SolidColorBrush>(label.Foreground).Color;
        }

        var managed = Badge(rows[0]);
        var conflict = Badge(rows[3]);
        Assert.True(managed.B > managed.G && managed.B > managed.R);
        Assert.NotEqual(managed,Badge(rows[1]));
        Assert.True(conflict.R > conflict.B && conflict.R > conflict.G);
    }

    private static Button CheckToolPicker(MainWindow window,ProjectRow project)
    {
        var grid = (Grid)window.Rows.ItemTemplate.LoadContent();
        grid.DataContext = project;
        grid.Measure(new Size(650,double.PositiveInfinity));
        grid.Arrange(new Rect(0,0,650,grid.DesiredSize.Height));
        var picker = Assert.IsType<Button>(grid.FindName("ToolPicker"));
        Assert.Equal(4,Grid.GetColumn(picker));
        var top = picker.TranslatePoint(new Point(),grid).Y;
        Assert.InRange(Math.Abs(top - (grid.ActualHeight-picker.ActualHeight)/2),0,1);
        return picker;
    }

    private static void Render(Window window,int width,int height,string name)
    {
        var grid = (Grid)window.Content;
        grid.Background = window.Background;
        grid.Measure(new Size(width,height));
        grid.Arrange(new Rect(0,0,width,height));
        grid.UpdateLayout();
        var bitmap = new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        bitmap.Render(grid);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var output = File.Create(Path.Combine(AppContext.BaseDirectory,name+".png"));
        encoder.Save(output);
        Assert.True(output.Length > 8000);
    }
}
