using System.IO;
using System.IO.Compression;

namespace Notchify.Core;

/// <summary>Portable backup of user settings and feature data; excludes transient caches.</summary>
public static class BackupService
{
    private static readonly string[] Folders = { "data", "clips", "shelf", "icons" };

    public static void Create(string destination)
    {
        SettingsStore.SaveNow();
        using var archive = ZipFile.Open(destination, ZipArchiveMode.Create);
        if (File.Exists(Paths.SettingsFile)) archive.CreateEntryFromFile(Paths.SettingsFile, "settings.json");
        foreach (var folder in Folders)
        {
            var source = Path.Combine(Paths.Root, folder);
            if (!Directory.Exists(source)) continue;
            foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
                archive.CreateEntryFromFile(file, Path.GetRelativePath(Paths.Root, file).Replace('\\', '/'));
        }
    }

    public static void Restore(string source)
    {
        var root = Path.GetFullPath(Paths.Root) + Path.DirectorySeparatorChar;
        using var archive = ZipFile.OpenRead(source);
        foreach (var entry in archive.Entries)
        {
            var destination = Path.GetFullPath(Path.Combine(Paths.Root, entry.FullName.Replace('/', Path.DirectorySeparatorChar)));
            if (!destination.StartsWith(root, StringComparison.OrdinalIgnoreCase) && !destination.Equals(Paths.SettingsFile, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Backup contains a path outside the Notchy data folder.");
            if (entry.FullName.EndsWith('/')) { Directory.CreateDirectory(destination); continue; }
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            entry.ExtractToFile(destination, overwrite: true);
        }
    }
}
