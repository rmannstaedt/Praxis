using Praxis.Engine;
using Praxis.Installer;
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
                    Source = new Uri("/Praxis.Installer;component/Theme.xaml",UriKind.Relative)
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
                var window = new MainWindow();
                window.SetFolders([lab]);
                var frame = new DispatcherFrame();
                var scan = window.ScanAsync();
                scan.GetAwaiter().OnCompleted(() => frame.Continue=false);
                Dispatcher.PushFrame(frame);
                scan.GetAwaiter().GetResult();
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
                Assert.Contains("dotnet",rows[1].Plan!.Modules);
                Assert.Contains("ui",rows[1].Plan!.Modules);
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
                Assert.Equal("Apply to 2 projects",preview.Confirm.Content);
                Assert.False(File.Exists(Path.Combine(rows[1].Root,".agents/framework.lock.json")));
                var skipped = new ReviewWindow([ReviewItem.Prepare(manager,rows[3],Operation.Update)],Operation.Update,manager.Kit.Id);
                Assert.False(skipped.Confirm.IsEnabled);
                var undo = new ReviewWindow([ReviewItem.Prepare(manager,rows[0],Operation.Rollback)],Operation.Rollback,manager.Kit.Id);
                Assert.Equal("Roll back 1 project",undo.Confirm.Content);
                Render(window,1190,768,"projects");
                Render(window,980,620,"compact");
                Render(preview,870,640,"review");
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
