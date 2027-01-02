using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using Praxis.Engine;

namespace Praxis.Desktop;

// Compares a captured conflict and keeps the backup decision separate from final project approval.
public partial class FileConflictWindow : Window
{
    private readonly Preview preview;
    private readonly string path;
    private readonly Bundle? bundle;
    private readonly Action<FrameworkDraft>? rememberDraft;
    internal Preview? Resolved { get; private set; }

    internal FileConflictWindow(Preview preview,string path,Bundle? bundle,Action<FrameworkDraft>? rememberDraft)
    {
        this.preview = preview;
        this.path = path;
        this.bundle = bundle;
        this.rememberDraft = rememberDraft;
        InitializeComponent();
        Style = (Style)FindResource(typeof(Window));
        var conflict = preview.InspectConflict(path);
        FileName.Text = path;
        Local.Text = Display(conflict.Local,"The file is missing.");
        Proposed.Text = Display(conflict.Proposed,"The proposed change leaves this path empty.");
        Copy.IsEnabled = conflict.Local != null;
        Draft.Visibility = bundle != null && rememberDraft != null && FrameworkDraft.CanDraftConflict(bundle,preview,path)
            ? Visibility.Visible : Visibility.Collapsed;
        Replace.Visibility = conflict.CanReplace ? Visibility.Visible : Visibility.Collapsed;
        Status.Text = conflict.CanReplace ? "Save a separate copy before approving replacement. Closing this comparison leaves the conflict open." :
            "If reconciliation is needed, edit the current file and reopen the project preview. You can save a copy here for reference.";
        if (preview.LocalEdits.Any(edit => edit.Path == path))
        {
            CloseComparison.Content = "_Back to preview";
            Status.Text = "Review the proposed change here. Choose whether to back up your edits in the project preview.";
        }
    }

    private static string Display(byte[]? bytes,string absent)
    {
        if (bytes == null) return absent;
        try { return new UTF8Encoding(false,true).GetString(bytes); }
        catch (DecoderFallbackException) { return "Save a copy to inspect this file in an external editor."; }
    }

    private void CopyClick(object sender,RoutedEventArgs e) => SaveCopy(false);
    private void ReplaceClick(object sender,RoutedEventArgs e) => SaveCopy(true);

    internal SaveFileDialog CreateCopyDialog() => new()
    {
        Title = "Save a copy of the current file",
        InitialDirectory = Path.GetDirectoryName(Path.GetFullPath(path,preview.Project))!,
        FileName = Path.GetFileName(path) + ".local",
        OverwritePrompt = false,
        RestoreDirectory = true
    };

    private void SaveCopy(bool replace)
    {
        var dialog = CreateCopyDialog();
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            preview.SaveConflictCopy(path,dialog.FileName);
            Status.Text = $"Local copy saved to {dialog.FileName}";
            if (!replace) return;
            Resolved = preview.WithConflictBackup(path,dialog.FileName);
            DialogResult = true;
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Status.Text = error.Message;
        }
    }

    private async void DraftClick(object sender,RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Choose a folder for the new framework draft" };
        if (dialog.ShowDialog(this) != true) return;
        Draft.IsEnabled = false;
        try
        {
            var draft = await Task.Run(() => FrameworkDraft.FromConflict(bundle!,preview,path,dialog.FolderName));
            rememberDraft!(draft);
            Status.Text = $"Draft saved to {draft.Folder}";
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            Status.Text = error.Message;
        }
        finally { Draft.IsEnabled = true; }
    }
}
