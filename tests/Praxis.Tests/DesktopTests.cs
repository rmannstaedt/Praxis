using Praxis.Engine;
using Praxis.Desktop;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Xunit;

namespace Praxis.Tests;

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
                var manager = new Manager(Bundle.BuiltIn);
                var names = new[]{"Audio catalogue","Client portal","Document tools","Library service","Notes","Photo archive","Studio"};
                foreach (var name in names)
                {
                    var path = Directory.CreateDirectory(Path.Combine(lab,name)).FullName;
                    File.WriteAllText(Path.Combine(path,name+".slnx"),"<Solution/>");
                }
                var project = Path.Combine(lab,names[0]);
                manager.Apply(manager.Plan(project,["wpf"]));
                var conflict = Path.Combine(lab,names[3]);
                manager.Apply(manager.Plan(conflict));
                File.AppendAllText(Path.Combine(conflict,".agents/framework/start.md"),"local");
                var store = new WorkspaceStore(Path.Combine(lab,"Settings"));
                var initial = new MainWindow(store);
                Await(initial.StartAsync());
                Assert.Equal("v1.6.2",initial.Edition.Text);
                Assert.Equal("1.6.2",initial.Release.Text);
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
                var window = new MainWindow(new WorkspaceStore(Path.Combine(lab,"Settings")));
                Await(window.StartAsync());
                Assert.Equal(names.Length,window.Rows.Items.Count);
                var rows = window.Rows.Items.Cast<ProjectRow>().ToArray();
                Assert.Equal("Current",rows[0].Status);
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
                var wpf = window.ModuleList.Children.OfType<CheckBox>().Single(b => (string)b.Tag=="wpf");
                wpf.IsChecked = true;
                wpf.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
                Assert.Contains("dotnet",rows[1].ActiveModules);
                Assert.Contains("ui",rows[1].ActiveModules);
                Assert.True(window.Review.IsEnabled);
                rows[2].Checked = true;
                window.Rows.SelectedIndex = 2;
                var service = window.ModuleList.Children.OfType<CheckBox>().Single(b => (string)b.Tag=="services");
                service.IsChecked = true;
                service.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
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
                Assert.Contains("wpf",window.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[1]).Options);
                using (File.Open(store.Location,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
                {
                    Await(window.StartAsync());
                    Assert.Equal("2 of 7 selected",window.Selection.Text);
                    Assert.Contains("services",window.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[2]).Options);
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
                var again = new MainWindow(new WorkspaceStore(Path.GetDirectoryName(store.Location)!));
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
                activeProject.SetOptions(["services"]);
                using (File.Open(Path.Combine(project,".agents/framework.lock.json"),FileMode.Open,FileAccess.Read,FileShare.None))
                {
                    Await(again.ScanAsync());
                    Assert.False(again.Review.IsEnabled);
                    var neighbor = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[1]);
                    var touched = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[2]);
                    neighbor.SetOptions(["sqlite"]);
                    neighbor.Checked = true;
                    manager.Apply(manager.Plan(touched.Root));
                    Await(again.RefreshAfterApplyAsync());
                    var retained = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[1]);
                    Assert.True(retained.Checked);
                    Assert.Equal(["sqlite"],retained.Options);
                    manager.Apply(manager.Undo(touched.Root));
                    Await(again.RefreshAfterApplyAsync());
                }
                Await(again.ScanAsync());
                var resumed = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
                Assert.True(resumed.Checked);
                Assert.Equal(["services"],resumed.Options);
                var pending = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Name == names[2]);
                pending.Checked = true;
                pending.SetOptions(["wpf"]);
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
                Assert.Equal(["wpf"],afterRecovery.Options);
                Assert.Contains("wpf",ReviewItem.Prepare(manager,afterRecovery,Operation.Update).Preview!.Modules);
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
                Assert.Equal(["wpf"],retried.Options);
                var edited = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
                foreach (var row in again.Rows.Items.Cast<ProjectRow>()) row.SetOptions(row.Info.Modules);
                Assert.True(again.ConfirmClose(() => false));
                edited.SetOptions(["wpf"]);
                edited.Checked = true;
                Assert.Contains("Unapplied module edits",again.RemovalNotice(manual));
                again.Search.Text = "filter that matches no project";
                Assert.Contains("Cancel to keep them",again.RemovalNotice(lab));
                again.Search.Text = "";
                Assert.True(edited.HasModuleEdits);
                Directory.Move(manual,manual + " unavailable");
                Await(again.ScanAsync());
                Assert.Contains("Stale. Last seen",Assert.IsType<string>(again.Notice.ToolTip));
                Assert.DoesNotContain(again.Rows.Items.Cast<ProjectRow>(),r => r.Root == manual);
                Assert.Contains("Unapplied module edits",again.RemovalNotice(manual));
                Assert.False(again.ConfirmClose(() => false)); // Only the deferred edit can trigger this warning.
                Assert.True(again.ConfirmClose(() => true));
                var offline = new MainWindow(new WorkspaceStore(Path.GetDirectoryName(store.Location)!));
                Await(offline.StartAsync());
                Assert.Contains("Saved project unavailable",Assert.IsType<string>(offline.Notice.ToolTip));
                Directory.Move(manual + " unavailable",manual);
                Await(again.ScanAsync());
                var resumedManual = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
                Assert.True(resumedManual.Checked);
                Assert.Equal(["wpf"],resumedManual.Options);
                var staleChoice = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
                staleChoice.SetOptions(["sqlserver"]);
                staleChoice.Checked = true;
                again.Search.Text = "filter that matches no project";
                manager.Apply(manager.Plan(project,["ui"]));
                Await(again.RefreshAfterApplyAsync());
                Assert.Contains("Previous module choices (sqlserver)",Assert.IsType<string>(again.Notice.ToolTip));
                again.Search.Text = "";
                Await(again.ScanAsync());
                Assert.Contains("Previous module choices (sqlserver)",Assert.IsType<string>(again.Notice.ToolTip));
                Assert.Equal(["wpf"],again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual).Options);
                var changed = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
                Assert.False(changed.Checked);
                Assert.Equal(["ui"],changed.Options);
                Await(offline.ScanAsync());
                Assert.Single(offline.Rows.Items.Cast<ProjectRow>(),r => r.Root == manual);
                Assert.Equal(Visibility.Collapsed,offline.ErrorsButton.Visibility);
                var integrationRow = again.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
                again.Rows.SelectedItem = integrationRow;
                Assert.Equal(Visibility.Visible,again.MoveIntegration.Visibility);
                Assert.Equal("Move to Claude Code…",again.MoveIntegration.Content);
                Assert.True(again.MoveIntegration.IsEnabled);
                var previousOptions = integrationRow.Options;
                integrationRow.SetOptions(["wpf"]);
                again.Rows.SelectedItem = null;
                again.Rows.SelectedItem = integrationRow;
                Assert.False(again.MoveIntegration.IsEnabled);
                Assert.Contains("revert module changes",again.MoveHint.Text);
                integrationRow.SetOptions(previousOptions);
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
                var switched = new MainWindow(new WorkspaceStore(Path.Combine(lab,"Settings")));
                Await(switched.StartAsync());
                var claude = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
                switched.Rows.SelectedItem = claude;
                Assert.Equal("Claude Code  ·  Anthropic",switched.Managed.Text);
                Assert.Equal("Move to Codex…",switched.MoveIntegration.Content);
                Assert.Contains("Roll back to Codex",switched.Previous.Text);
                Assert.Contains("Claude Code",ReviewItem.Prepare(manager,claude,Operation.Uninstall).Detail);
                var reverse = ReviewItem.Prepare(manager,claude,Operation.Rollback);
                Assert.True(reverse.Ready,reverse.Detail);
                Assert.Contains("Claude Code   →   Codex",reverse.Detail);
                Assert.False(ReviewItem.Prepare(manager,integrationRow,Operation.Move).Ready);
                Render(switched,1220,815,"claude");
                Assert.True(switched.ConfirmClose(() => false));
                claude.SetOptions(["wpf"]);
                claude.Checked = true;
                var adjacent = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
                adjacent.SetOptions(["sqlite"]);
                adjacent.Checked = true;
                Assert.False(switched.ConfirmClose(() => false));
                switched.Rows.SelectedItem = adjacent;
                foreach (var action in new[] { Operation.Rollback,Operation.Uninstall })
                {
                    var discard = ReviewItem.Prepare(manager,claude,action);
                    Assert.True(discard.Ready,discard.Detail);
                    Assert.Contains("discards unapplied module edits",discard.Detail);
                    Assert.Contains("wpf",discard.Detail);
                    Assert.Contains("Cancel to keep them",discard.Detail);
                    var warning = new ReviewWindow([ReviewItem.Prepare(manager,adjacent,action),discard],action,manager.Kit.Id);
                    Assert.Contains("Unapplied module edits will be discarded",warning.Summary.Text);
                    Assert.True(claude.Checked);
                    Assert.Equal(["wpf"],claude.Options);
                }
                manager.Apply(ReviewItem.Prepare(manager,claude,Operation.Rollback).Preview!);
                Await(switched.RefreshAfterApplyAsync([new Outcome(project,true,"Restored")]));
                Assert.DoesNotContain("Previous module choices",switched.Notice.ToolTip as string ?? "");
                var restoredRow = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project);
                Assert.False(restoredRow.HasModuleEdits);
                Assert.Equal(["ui"],restoredRow.Options);
                var kept = switched.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual);
                Assert.True(kept.Checked);
                Assert.Equal(["sqlite"],kept.Options);
                var separate = new MainWindow(new WorkspaceStore(Path.Combine(lab,"Separate")));
                Await(separate.StartAsync());
                Await(separate.SaveChoicesAsync(WorkspaceSettings.Empty with { Projects = [manual,project] }));
                separate.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual).SetOptions(["sqlite"]);
                separate.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project).SetOptions(["services"]);
                Await(separate.RemoveProjectAsync(manual));
                Assert.Contains("Previous module choices (sqlite)",Assert.IsType<string>(separate.Notice.ToolTip));
                Await(separate.AddProjectsAsync([manual]));
                Assert.False(separate.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == manual).HasModuleEdits);
                Assert.Equal(["services"],separate.Rows.Items.Cast<ProjectRow>().Single(r => r.Root == project).Options);
                Assert.Contains("Previous module choices (sqlite)",Assert.IsType<string>(separate.Notice.ToolTip));
                Assert.False(separate.ConfirmClose(() => false));
                using (var kitLab = new InstallerTests())
                {
                    var manifest = kitLab.NextKit();
                    var kit = Bundle.Open(manifest);
                    var local = new MainWindow(new WorkspaceStore(Path.Combine(lab,"Settings")));
                    Await(local.StartAsync());
                    Await(local.ImportAsync(manifest,new string('0',64)));
                    Assert.Equal(Bundle.BuiltIn.Version,local.Release.Text);
                    Assert.Contains("independently",local.Notice.Text);
                    Await(local.ImportAsync(manifest,kit.Id));
                    Assert.Equal(kit.Version,local.Release.Text);
                    local.SelectUpdates.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Equal(project,local.Rows.Items.Cast<ProjectRow>().Single(r => r.Checked).Root);
                    var imported = new Manager(kit);
                    imported.Apply(imported.Plan(project));
                    var registration = new WorkspaceStore(Path.Combine(lab,"Settings")).Load().Kits.Single();
                    var settingsBytes = File.ReadAllBytes(store.Location);
                    var installedHash = imported.Inspect(project).LockHash;
                    File.Move(manifest,manifest+".offline");
                    var afterRestart = new MainWindow(new WorkspaceStore(Path.Combine(lab,"Settings")));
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
                File.WriteAllText(store.Location,"{damaged");
                var broken = new MainWindow(store);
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

    private static void Await(Task task)
    {
        var frame = new DispatcherFrame();
        task.GetAwaiter().OnCompleted(() => frame.Continue=false);
        Dispatcher.PushFrame(frame);
        task.GetAwaiter().GetResult();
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
