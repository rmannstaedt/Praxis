using Praxis.Engine;
using Praxis.Desktop;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Xunit;

namespace Praxis.Tests;

// Exercises WPF interactions to verify visible state follows actual project and draft changes.
public sealed class DesktopTests
{
    [Fact]
    public void ChecklistAndPreviewWorkWithoutDrivingTheDesktop()
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            var lab = Directory.CreateTempSubdirectory("Praxis GUI ").FullName;
            try
            {
                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.Resources.MergedDictionaries.Add(new ResourceDictionary
                {
                    Source = new Uri("/Praxis.Manager;component/Theme.xaml",UriKind.Relative)
                });
                SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
                static MainWindow Open(WorkspaceStore settings) => new(settings,() => [..CodingTools.Supported]);
                var manager = new Manager(Bundle.BuiltIn);
                var names = new[]{"Audio catalogue","Client portal","Document tools","Library service","Notes","Photo archive","Studio"};
                foreach (var name in names)
                {
                    var path = Directory.CreateDirectory(Path.Combine(lab,name)).FullName;
                    File.WriteAllText(Path.Combine(path,name+".slnx"),"<Solution/>");
                }
                var project = Path.Combine(lab,names[0]);
                manager.Apply(manager.Plan(project,["ui"]));
                var conflict = Path.Combine(lab,names[3]);
                manager.Apply(manager.Plan(conflict));
                File.AppendAllText(Path.Combine(conflict,".agents/framework/start.md"),"local");
                var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
                var initial = Open(store);
                Await(initial.StartAsync());
                Assert.Equal($"v{Repository.ManagerVersion.ToString(3)}",initial.Edition.Text);
                Assert.Equal("1.7.2",initial.Release.Text);
                Assert.Equal(new[] {"_Coding tools…","_About","_User manual","Administrator's _guide"},
                    initial.SettingsButton.ContextMenu.Items.OfType<MenuItem>().Select(item => (string)item.Header));
                var about = new AboutWindow();
                Assert.Contains($"Version {Repository.ManagerVersion.ToString(3)}",about.Versions.Text);
                Assert.Contains("Included framework 1.7.2",about.Versions.Text);
                Assert.Equal("View license",Assert.IsType<Run>(Assert.Single(about.ViewLicense.Inlines)).Text);
                var licenses = new LicenseWindow();
                Assert.Equal(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"LICENSE")),licenses.PraxisLicense.Text);
                Assert.Contains("Praxis Professional License 1.0",licenses.PraxisLicense.Text);
                Assert.Equal(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"YamlDotNet-LICENSE.txt")),licenses.YamlLicense.Text);
                Assert.True(licenses.PraxisLicense.IsReadOnly && licenses.YamlLicense.IsReadOnly);
                foreach (var filename in new[] {ManagerDocuments.UserManual,ManagerDocuments.AdministratorsGuide})
                    Assert.Equal("%PDF-"u8.ToArray(),File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,filename))[..5]);
                Render(about,520,280,"about");
                Render(licenses,680,540,"licenses");
                Assert.Empty(initial.Rows.Items);
                Assert.False(initial.Review.IsEnabled);
                Assert.False(File.Exists(store.Location));
                Render(initial,1190,720,"first-start");
                Await(initial.SaveChoicesAsync(WorkspaceSettings.Empty with { Folders = [lab] }));
                Assert.Equal(names.Length,initial.Rows.Items.Count);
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
                Assert.Equal("Conflict",rows[3].Status);
                Assert.False(window.Review.IsEnabled);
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
                Assert.Equal("Apply to 2 projects",preview.Confirm.Content);
                Assert.False(File.Exists(Path.Combine(rows[1].Root,".agents/framework.lock.json")));
                var skipped = new ReviewWindow([ReviewItem.Prepare(manager,rows[3],Operation.Update)],Operation.Update,manager.Kit.Id);
                Assert.False(skipped.Confirm.IsEnabled);
                var undo = new ReviewWindow([ReviewItem.Prepare(manager,rows[0],Operation.Rollback)],Operation.Rollback,manager.Kit.Id);
                Assert.Equal("Roll back 1 project",undo.Confirm.Content);
                Render(window,1190,768,"projects");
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
                var partialFile = Path.Combine(pending.Root,".agents","framework","start.md");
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
                Assert.Equal(Visibility.Collapsed,offline.ErrorsButton.Visibility);
                var integrationRow = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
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
                    Assert.Contains("discards unapplied skill edits",discard.Detail);
                    Assert.Contains("UI Review",discard.Detail);
                    Assert.Contains("Cancel to keep them",discard.Detail);
                    var warning = new ReviewWindow([ReviewItem.Prepare(manager,adjacent,action),discard],action,manager.Kit.Id);
                    Assert.Contains("Unapplied skill edits will be discarded",warning.Summary.Text);
                    Assert.True(claude.Checked);
                    Assert.Equal(["ui-review"],claude.Skills);
                }
                manager.Apply(ReviewItem.Prepare(manager,claude,Operation.Rollback).Preview!);
                Await(switched.RefreshAfterApplyAsync([new Outcome(project,true,"Restored")]));
                Assert.DoesNotContain("Previous skill choices",switched.Notice.ToolTip as string ?? "");
                var restoredRow = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
                Assert.False(restoredRow.HasSkillEdits);
                Assert.Equal(["code-review"],restoredRow.Skills);
                var kept = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
                Assert.True(kept.Checked);
                Assert.Equal(["domain-analysis"],kept.Skills);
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
                    var actions = local.CreateBundleMenu(new Button()).Items.OfType<MenuItem>().ToArray();
                    Assert.DoesNotContain(actions,item => item.Header is string title && title.StartsWith("Import",StringComparison.Ordinal));
                    Assert.Contains(actions,item => Equals(item.Header,$"Local release   {kit.Version}"));
                    Await(local.SelectKitAsync(registration));
                    Assert.Equal(kit.Version,local.Release.Text);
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
                    Await(afterRestart.SelectKitAsync(registration));
                    Assert.Contains("manifest.json",afterRestart.Notice.Text);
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
                }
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
                Assert.Contains("Available coding tools or preferences changed",Assert.IsType<string>(filtered.Notice.ToolTip));
                available = [];
                Await(filtered.ScanAsync());
                filteredRow = filtered.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == discovered);
                Assert.Empty(filteredRow.ToolChoices);
                Assert.Empty(filteredRow.Tools);
                Assert.False(filteredRow.CanChooseTools);
                Assert.False(ReviewItem.Prepare(manager,filteredRow,Operation.Update).Ready);
                filtered.SelectAll.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.False(filtered.Review.IsEnabled);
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
                Assert.Empty(Assert.IsType<ProjectRow>(Assert.Single(afterOverride.Rows.Items)).ToolChoices);
                suggestion.Checked = true;
                suggestion.SetSkills(["domain-analysis"]);
                var previousSettings = discoveryStore.Load();
                Await(discovery.SaveChoicesAsync(previousSettings with
                {
                    CodingTools = new(CodingTools.Codex,[CodingTools.Codex])
                }));
                suggestion = discovery.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == discovered);
                Assert.Equal(["domain-analysis"],suggestion.Skills);
                Assert.Equal([CodingTools.Codex],suggestion.Tools);
                Assert.False(suggestion.Checked);
                Assert.Contains("Previous coding tool choices (Codex + Claude Code)",
                    Assert.IsType<string>(discovery.Notice.ToolTip));
                var manuallyAdded = discovery.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
                Assert.Contains("manually added project entry",discovery.DescribeRemoval([manuallyAdded,suggestion]));
                Assert.Contains("Skipped keeps a reference note",discovery.DescribeRemoval([suggestion]));
                Assert.Equal("Remove",discovery.RemoveProjects.Content);
                Assert.Contains("checked projects",Assert.IsType<string>(discovery.RemoveProjects.ToolTip));
                Await(discovery.RemoveProjectsAsync([manual,discovered]));
                Assert.Contains("Previous skill choices (Domain Analysis) are for reference only.",Assert.IsType<string>(discovery.Notice.ToolTip));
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
                VerifyBatchAndFailedRefresh(lab,manager);
                VerifySkillChoicesWithUnreadableSource(lab);
                VerifyFrameworkDraftWorkflow(lab);
                app.Shutdown();
            }
            catch(Exception e) { error=e; }
            finally
            {
                if (Directory.GetParent(lab)?.FullName==Path.TrimEndingDirectorySeparator(Path.GetTempPath()) &&
                    Path.GetFileName(lab).StartsWith("Praxis GUI ",StringComparison.Ordinal))
                    Directory.Delete(lab,true);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(45)));
        Assert.Null(error);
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
        Assert.True(window.Review.IsEnabled);
        Assert.Equal([CodingTools.Codex,CodingTools.ClaudeCode],Row(installed).Tools);
        var move = Assert.Single(ReviewItem.PrepareSelection(manager,[Row(installed)],Operation.Update));
        var moved = manager.ApplyBatch([move.Preview!]);
        Assert.True(Assert.Single(moved).Succeeded);
        Assert.Equal([CodingTools.Codex,CodingTools.ClaudeCode],manager.Inspect(installed).InstalledTools);
        Await(window.RefreshAfterApplyAsync(moved));
        Assert.True(window.ConfirmClose(() => false));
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
            Assert.Equal(Visibility.Collapsed,window.ErrorsButton.Visibility);
        }
        window.Close();
    }

    private static void VerifyFrameworkDraftWorkflow(string lab)
    {
        var library = Directory.CreateDirectory(Path.Combine(lab,"Framework library")).FullName;
        var preferences = new WorkspaceStore(Path.Combine(lab,"Framework preferences"));
        var manager = new MainWindow(preferences,() => [CodingTools.Codex]);
        Await(manager.StartAsync());
        var create = manager.CreateFrameworkDraftAsync(library);
        Await(create);
        var draft = Assert.IsType<FrameworkDraft>(create.GetAwaiter().GetResult());
        Assert.Equal(Path.Combine(library,"1.7.2-draft"),draft.Folder);
        Assert.Equal([draft.Folder],preferences.Load().FrameworkDrafts);
        Directory.Delete(Path.Combine(draft.Folder,"skills","code-review"),true);
        InstallerTests.WriteDraftSkill(draft.Folder,"release-sanity");
        var dialog = new FrameworkDraftWindow(FrameworkDraft.Open(draft.Folder));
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
        dialog.VersionInput.Text = "1.7.4";
        Await(dialog.PreviewUpdate);
        Assert.True(dialog.Save.IsEnabled,dialog.Status.Text);
        dialog.VersionInput.Text = "1.7.";
        Await(dialog.PreviewUpdate);
        Assert.False(dialog.Save.IsEnabled);
        Assert.Null(dialog.Reviewed);
        Assert.Contains("three-part framework version",dialog.Status.Text);
        dialog.VersionInput.Text = "1.7.4";
        Assert.False(dialog.Save.IsEnabled);
        dialog.VersionInput.Text = "1.7.3";
        Await(dialog.PreviewUpdate);
        Assert.Equal("1.7.3",dialog.Reviewed!.Version);
        const string edited = "skills/documentation-refresh/SKILL.md";
        File.AppendAllText(Path.Combine(draft.Folder,edited),"\nVerify the draft reload.\n");
        Assert.DoesNotContain("Update   " + edited,dialog.Changes.Items.Cast<string>());
        dialog.ReloadFiles.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Await(dialog.PreviewUpdate);
        Assert.Contains("Update   " + edited,dialog.Changes.Items.Cast<string>());
        Render(dialog,760,635,"framework-draft");
        Await(manager.SaveFrameworkVersionAsync(dialog.Reviewed!));
        Assert.Contains("Framework 1.7.3 is ready",manager.Notice.Text);
        Assert.Equal(Bundle.BuiltIn.Version,manager.Release.Text);
        var restarted = new MainWindow(preferences,() => [CodingTools.Codex]);
        Await(restarted.StartAsync());
        var registered = Assert.Single(preferences.Load().Kits);
        Assert.Equal("1.7.3",registered.Version);
        Assert.Contains(restarted.CreateBundleMenu(new Button()).Items.OfType<MenuItem>(),
            item => Equals(item.Header,"Local release   1.7.3"));
        Await(restarted.SelectKitAsync(registered));
        Assert.Equal("1.7.3",restarted.Release.Text);
        Assert.Empty(restarted.Rows.Items);
        VerifyDraftPicker(lab,manager,preferences,draft,registered);
        dialog.Close();
        manager.Close();
        restarted.Close();
    }

    private static void VerifyDraftPicker(string lab,MainWindow manager,WorkspaceStore preferences,
        FrameworkDraft draft,KitRegistration release)
    {
        var sibling = Directory.CreateDirectory(Path.Combine(lab,"Second library")).FullName;
        var stale = manager.CreateFrameworkDraftAsync(sibling);
        Await(stale);
        var missing = stale.GetAwaiter().GetResult()!;
        missing.PrepareDeletion().Delete();
        var actions = manager.CreateBundleMenu(new Button()).Items.OfType<MenuItem>();
        var resume = Assert.Single(actions,item => item.Header is string title && title.StartsWith("Resume",StringComparison.Ordinal));
        Assert.Equal("Resume draft…",resume.Header);
        var picker = manager.CreateDraftPicker();
        Await(picker.LoadAsync());
        var rows = picker.Drafts.Items.Cast<SavedDraft>().ToArray();
        Assert.Equal(2,rows.Length);
        Assert.Equal(Path.GetFileName(rows[0].Path),Path.GetFileName(rows[1].Path));
        picker.Drafts.SelectedItem = rows.Single(row => row.Draft == null);
        Assert.Contains("missing",picker.Status.Text,StringComparison.OrdinalIgnoreCase);
        Assert.True(picker.Forget.IsEnabled);
        Assert.False(picker.Resume.IsEnabled);
        Assert.False(picker.DeleteDraft.IsEnabled);
        Render(picker,780,465,"resume-draft");
        Await(picker.ForgetAsync((SavedDraft)picker.Drafts.SelectedItem));
        Assert.Equal([draft.Folder],preferences.Load().FrameworkDrafts);
        var available = Assert.IsType<SavedDraft>(Assert.Single(picker.Drafts.Items));
        picker.Drafts.SelectedItem = available;
        Assert.True(picker.Resume.IsEnabled);
        Assert.True(picker.DeleteDraft.IsEnabled);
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
