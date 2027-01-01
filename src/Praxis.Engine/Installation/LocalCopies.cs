using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Identifies optional copy failures before any publication, so only that project may be retried.
internal sealed class LocalCopyException(string message,Exception cause) : IOException(message,cause);

// Keeps user-readable copies separate from recovery journals and their cleanup.
internal static class LocalCopies
{
    private const string Folder = "Local edits";

    internal static string? Existing(Checkout checkout)
    {
        try
        {
            var path = Resolve(checkout.Destination,Folder);
            return Directory.Exists(path) ? Root(path) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            // An inaccessible optional folder must not affect project discovery.
            return null;
        }
    }

    internal static string? Save(Preview preview,Journal journal)
    {
        var files = journal.Images.Where(i => i.LocalBefore && i.Before != null && Digest(i.Before) != Digest(i.After)).ToArray();
        if (files.Length == 0) return null;
        string? pending = null;
        try
        {
            // Legacy slots are flat and may still need migration. Never put copies in a project.
            Require(preview.Checkout.Legacy == null,"History migration has not finished.");
            var name = FormattableString.Invariant($"{DateTime.Now:yyyy-MM-dd HH-mm-ss} {preview.Operation} {journal.Id}");
            var folder = Resolve(preview.Checkout.Destination,$"{Folder}/{name}");
            pending = Resolve(preview.Checkout.Destination,$"{Folder}/Incomplete {name}");
            Directory.CreateDirectory(pending);
            Root(pending);
            foreach (var file in files)
            {
                var path = Resolve(pending,file.Path);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                Create(Resolve(pending,file.Path),file.Before!);
            }
            foreach (var file in files)
            {
                Require(Digest(Read(pending,file.Path)) == Digest(file.Before),$"The saved copy differs at {file.Path}.");
            }
            Directory.Move(Root(pending),folder);
            return folder;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            var partial = pending != null && Directory.Exists(pending) ? $" Incomplete files remain in {pending}." : "";
            throw new LocalCopyException($"Could not complete the optional backup in {preview.Checkout.Destination}. " +
                $"Project files are unchanged. {error.Message}{partial}",error);
        }
    }
}
