using System.Windows;

namespace Praxis.Desktop;

// Lets the user optionally label an existing version before adding it to the workspace list.
public partial class FrameworkAliasWindow : Window
{
    internal FrameworkAliasWindow(string version)
    {
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        Heading.Text = $"Add framework {version}";
    }

    private void AddClick(object sender,RoutedEventArgs e) => DialogResult = true;
}
