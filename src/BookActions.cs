using System;
using System.IO;
using System.Linq;
using BloonBook.Core;
using BloonBook.Ui;
using BTD_Mod_Helper;

namespace BloonBook;

/// <summary>
/// The file actions of the mod: export, import, the state file, the reference file, and the inbox.
/// </summary>
public static class BookActions
{
    /// <summary>Writes state.json and reference.md, so that a reader outside the game sees the current profile.</summary>
    public static void WriteState()
    {
        var file = Book.Export();
        BookFolder.TryWrite(BookFolder.StateFile, file.Write());

        var categories = Book.Categories.Select(category => (category.Name,
            (System.Collections.Generic.IReadOnlyList<ReferenceRow>) category.Entries.Select(entry =>
            {
                string value;
                try
                {
                    value = entry.ValueText();
                }
                catch (Exception e)
                {
                    value = $"(cannot read: {e.Message})";
                }
                return new ReferenceRow(entry.Id, entry.Label, entry.Kind, value, entry.Help, SafeIsLocked(entry));
            }).ToList()));
        BookFolder.TryWrite(BookFolder.ReferenceFile, ReferenceWriter.Write(categories, file.GameVersion));
    }

    public static void Export(string name)
    {
        try
        {
            var path = BookFolder.WriteExport(name, Book.Export());
            Prompts.Tell($"The profile is exported to:\n{path}");
        }
        catch (Exception e)
        {
            ModHelper.Error<BloonBookMod>(e);
            Prompts.Tell($"The export failed: {e.Message}");
        }
    }

    public static void AskExport()
    {
        // The default name has the time, so two exports on one day do not replace each other.
        Prompts.AskText("Export", "Type a name for the file.", $"profile-{DateTime.Now:yyyy-MM-dd-HHmmss}", name =>
        {
            if (!File.Exists(BookFolder.ExportPath(name)))
            {
                Export(name);
                return;
            }

            Prompts.Confirm("Replace the file?",
                $"The export {BookFolder.SafeName(name)}.json exists. A new export replaces it.",
                "Replace", () => Export(name));
        });
    }

    /// <summary>
    /// Imports a file. Writes a backup of the full profile first, so that the player can go back.
    /// </summary>
    public static ImportReport ImportFile(string path)
    {
        var file = BookFile.Read(File.ReadAllBytes(path));
        var backup = BookFolder.WriteBackup(Book.Export());
        ModHelper.Msg<BloonBookMod>($"Wrote the backup {Path.GetFileName(backup)} before the import of {Path.GetFileName(path)}.");

        var report = Book.Import(file);
        ModHelper.Msg<BloonBookMod>($"Imported {Path.GetFileName(path)}: {report.Summary()}");
        foreach (var problem in report.Failed)
        {
            ModHelper.Warning<BloonBookMod>($"{problem.Category}/{problem.Id}: {problem.Message}");
        }

        WriteState();
        return report;
    }

    /// <summary>Imports a file and tells the player the result.</summary>
    public static void ImportWithResult(string path, Action? done = null)
    {
        try
        {
            var report = ImportFile(path);
            var text = $"Imported {Path.GetFileName(path)}.\n{report.Summary()}";
            if (report.Failed.Count > 0)
            {
                text += "\nThe MelonLoader console shows the entries that failed.";
            }
            Prompts.Tell(text);
        }
        catch (Exception e)
        {
            ModHelper.Error<BloonBookMod>(e);
            Prompts.Tell($"The import failed. The profile did not change.\n{e.Message}");
        }
        done?.Invoke();
    }

    /// <summary>
    /// Imports each file in the inbox, oldest first. Moves each file to inbox/done and writes a result file next to it.
    /// </summary>
    public static void ProcessInbox()
    {
        if (!Directory.Exists(BookFolder.Inbox)) return;

        var files = Directory.GetFiles(BookFolder.Inbox, "*.json").OrderBy(File.GetLastWriteTimeUtc).ToArray();
        if (files.Length == 0) return;

        Book.Rebuild();
        foreach (var path in files)
        {
            var name = Path.GetFileNameWithoutExtension(path);
            var stamp = DateTime.Now.ToString("yyyy-MM-dd-HHmmss");
            string result;
            try
            {
                result = ImportFile(path).ToJson();
            }
            catch (Exception e)
            {
                ModHelper.Warning<BloonBookMod>($"Cannot import the inbox file {name}: {e.Message}");
                var report = new ImportReport();
                report.AddFailed("", "", e.Message);
                result = report.ToJson();
            }

            BookFolder.TryWrite(Path.Combine(BookFolder.InboxDone, $"{name}.{stamp}.result.json"), result);
            try
            {
                File.Move(path, Path.Combine(BookFolder.InboxDone, $"{name}.{stamp}.json"));
            }
            catch (Exception e)
            {
                // A file that stays in the inbox is imported again, so remove it if it cannot move.
                ModHelper.Warning<BloonBookMod>($"Cannot move the inbox file {name}: {e.Message}");
                File.Delete(path);
            }
        }
    }

    private static bool SafeIsLocked(Entries.Entry entry)
    {
        try
        {
            return entry.IsLocked;
        }
        catch
        {
            return false;
        }
    }
}
