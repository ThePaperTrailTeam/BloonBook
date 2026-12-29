using System;
using System.IO;
using System.Linq;
using BloonBook.Core;
using BTD_Mod_Helper;
using MelonLoader.Utils;

namespace BloonBook;

/// <summary>
/// The folders that the mod reads and writes, in the game folder:
/// exports for the files that the player exports, backups for the automatic copies before an import,
/// and inbox for the files that the mod imports by itself.
/// </summary>
public static class BookFolder
{
    private const int BackupsToKeep = 20;

    public static string Root => Path.Combine(MelonEnvironment.GameRootDirectory, "BloonBook");
    public static string Exports => Path.Combine(Root, "exports");
    public static string Backups => Path.Combine(Root, "backups");
    public static string Inbox => Path.Combine(Root, "inbox");
    public static string InboxDone => Path.Combine(Inbox, "done");

    /// <summary>The full profile as a book file. The mod writes it again after each change.</summary>
    public static string StateFile => Path.Combine(Root, "state.json");

    /// <summary>A list of each category and entry, with the type of each value.</summary>
    public static string ReferenceFile => Path.Combine(Root, "reference.md");

    public static void Create()
    {
        Directory.CreateDirectory(Exports);
        Directory.CreateDirectory(Backups);
        Directory.CreateDirectory(InboxDone);
    }

    /// <summary>Makes a file name from text that a person typed. Removes the characters that a path cannot have.</summary>
    public static string SafeName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(name.Trim().Select(c => invalid.Contains(c) ? '_' : c).ToArray());
        return string.IsNullOrWhiteSpace(safe) ? "profile" : safe;
    }

    /// <summary>The path of the export file for a name that a person typed.</summary>
    public static string ExportPath(string name) => Path.Combine(Exports, SafeName(name) + ".json");

    public static string WriteExport(string name, BookFile file)
    {
        Create();
        var path = ExportPath(name);
        File.WriteAllText(path, file.Write());
        return path;
    }

    /// <summary>Writes a backup of the full profile, and removes the oldest backups.</summary>
    public static string WriteBackup(BookFile file)
    {
        Create();
        var namesInUse = Directory.GetFiles(Backups, "*.json").Select(path => Path.GetFileName(path)!);
        var path = Path.Combine(Backups, BackupName.Next(DateTime.Now, namesInUse));
        File.WriteAllText(path, file.Write());

        foreach (var old in Directory.GetFiles(Backups, "*.json").OrderByDescending(f => f).Skip(BackupsToKeep))
        {
            File.Delete(old);
        }
        return path;
    }

    /// <summary>The export and backup files, newest first.</summary>
    public static string[] ImportableFiles()
    {
        Create();
        return Directory.GetFiles(Exports, "*.json")
            .Concat(Directory.GetFiles(Backups, "*.json"))
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .ToArray();
    }

    public static void TryWrite(string path, string text)
    {
        try
        {
            Create();
            File.WriteAllText(path, text);
        }
        catch (Exception e)
        {
            ModHelper.Warning<BloonBookMod>($"Cannot write {path}: {e.Message}");
        }
    }
}
