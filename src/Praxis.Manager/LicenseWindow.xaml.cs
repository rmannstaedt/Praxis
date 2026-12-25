using System.Windows;

namespace Praxis.Desktop;

public partial class LicenseWindow : Window
{
    public LicenseWindow()
    {
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        PraxisLicense.Text = ManagerDocuments.ReadLicense("LICENSE");
        YamlLicense.Text = ManagerDocuments.ReadLicense("YamlDotNet-LICENSE.txt");
    }
}
