using Praxis.Engine;
using System.Windows;

namespace Praxis.Desktop;

// Separates application and kit versions and provides access to the installed licence.
public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Edition.Text = $"v. {typeof(AboutWindow).Assembly.GetName().Version!.ToString(3)}";
        Versions.Text = $"Included framework {Bundle.BuiltIn.Version}";
    }

    private void ViewLicenseClick(object sender,RoutedEventArgs e) =>
        new LicenseWindow { Owner = this }.ShowDialog();
}
