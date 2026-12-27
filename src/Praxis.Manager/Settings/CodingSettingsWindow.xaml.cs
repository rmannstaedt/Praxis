using System.IO;
using System.Windows;
using System.Windows.Controls;
using Praxis.Engine;

namespace Praxis.Desktop;

// Edits default and enabled tools without changing installed integrations.
public partial class CodingSettingsWindow : Window
{
    // Pairs a stable client identifier with its settings label so display text can vary.
    private sealed record Choice(string Id,string Label);
    private readonly string[] detected;
    private readonly HashSet<string> editedTools = new(StringComparer.Ordinal);
    private bool codingPreferencesEdited;
    private CheckBox[] ToolOptions => [EnableCodex,EnableClaude];
    internal WorkspaceSettings Settings { get; private set; }

    internal CodingSettingsWindow(WorkspaceSettings settings,string[] detected)
    {
        Settings = settings;
        this.detected = detected;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        foreach (var option in ToolOptions)
        {
            var id = (string)option.Tag;
            bool installed = detected.Contains(id);
            option.Content = CodingTools.Name(id) + (installed ? "" : " (not detected)");
            option.IsChecked = settings.CodingTools.ManualTools.Contains(id) ||
                (installed && settings.CodingTools.Enabled.Contains(id));
            option.ToolTip = installed ? "Offer this detected tool in Projects." :
                "Offer this tool in Projects for a custom, test or planned installation.";
        }
        UpdateToolVisibility();
        UpdateDefaults(settings.CodingTools.Default);
        DefaultTool.SelectionChanged += (_,_) => codingPreferencesEdited = true;
    }

    private void ShowKnownToolsClick(object sender,RoutedEventArgs e) => UpdateToolVisibility();

    private void UpdateToolVisibility()
    {
        foreach (var option in ToolOptions)
            option.Visibility = ShowKnownTools.IsChecked == true || detected.Contains((string)option.Tag) || option.IsChecked == true
                ? Visibility.Visible : Visibility.Collapsed;
        ToolsIntro.Text = detected.Length == 0 && EnabledTools().Length == 0
            ? "No supported coding tools were detected. Use Show all known tools to choose one."
            : "Enable the tools you want to use in Projects.";
    }

    private string[] EnabledTools() => ToolOptions.Where(option => option.IsChecked == true)
        .Select(option => (string)option.Tag).ToArray();

    private void EnabledChanged(object sender,RoutedEventArgs e)
    {
        codingPreferencesEdited = true;
        editedTools.Add((string)((CheckBox)sender).Tag);
        UpdateToolVisibility();
        UpdateDefaults(DefaultTool.SelectedValue as string);
    }

    private void UpdateDefaults(string? previous)
    {
        var choices = EnabledTools();
        DefaultPicker.Visibility = choices.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        DefaultTool.ItemsSource = choices.Select(id => new Choice(id,CodingTools.Name(id))).ToArray();
        DefaultTool.SelectedValue = choices.Contains(previous) ? previous : choices.FirstOrDefault();
    }

    internal WorkspaceSettings ReadChoices()
    {
        var choices = Settings.CodingTools;
        if (codingPreferencesEdited)
        {
            var justEnabled = EnabledTools().Where(editedTools.Contains).ToArray();
            var enabled = choices.Enabled.Except(editedTools).Concat(justEnabled).ToArray();
            var manual = choices.ManualTools.Except(editedTools).Concat(justEnabled.Where(id =>
                !detected.Contains(id) || choices.ManualTools.Contains(id))).ToArray();
            var selected = DefaultTool.SelectedValue as string ??
                (enabled.Contains(choices.Default) ? choices.Default : enabled.FirstOrDefault() ?? choices.Default);
            choices = new(selected,enabled) { ManualTools = manual };
        }
        return (Settings with { CodingTools = choices }).Validate();
    }

    private void SaveClick(object sender,RoutedEventArgs e)
    {
        try
        {
            Settings = ReadChoices();
            DialogResult = true;
        }
        catch (InvalidDataException error) { Error.Text = error.Message; }
    }
}
