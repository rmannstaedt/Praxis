using Praxis.Engine;
using System.Windows;

namespace Praxis.Desktop;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Versions.Text = $"Version {typeof(AboutWindow).Assembly.GetName().Version!.ToString(3)}  ·  Included framework {Bundle.BuiltIn.Version}";
    }

    private void ViewLicenseClick(object sender,RoutedEventArgs e) =>
        new LicenseWindow { Owner = this }.ShowDialog();
}
