using System;
using System.Collections.Generic;
using System.Linq;
using BloonBook.Core;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper;

namespace BloonBook;

/// <summary>A named group of entries, for example "Maps".</summary>
public sealed class Category
{
    public Category(string name, IReadOnlyList<Entry> entries)
    {
        Name = name;
        Entries = entries;
    }

    public string Name { get; }
    public IReadOnlyList<Entry> Entries { get; }
}

/// <summary>
/// All categories and entries of the profile. The entries come from the game data, so the book
/// builds them again after the profile loads and when the menu opens.
/// </summary>
public static class Book
{
    private static readonly List<(string Name, Func<IEnumerable<Entry>> Build)> Sources = new();
    private static List<Category> _categories = new();

    public static IReadOnlyList<Category> Categories => _categories;

    /// <summary>Adds a category. The order of the calls is the order in the menu and in a file.</summary>
    public static void Add(string name, Func<IEnumerable<Entry>> build) => Sources.Add((name, build));

    /// <summary>
    /// Builds all entries from the current game data. A category that fails stays empty,
    /// so a game update that breaks one category does not break the others.
    /// </summary>
    public static void Rebuild()
    {
        var categories = new List<Category>();
        foreach (var (name, build) in Sources)
        {
            var entries = new List<Entry>();
            try
            {
                entries.AddRange(build());
            }
            catch (Exception e)
            {
                ModHelper.Warning<BloonBookMod>($"Cannot build the category {name}: {e}");
            }

            var ids = new HashSet<string>();
            foreach (var entry in entries.Where(entry => !ids.Add(entry.Id)))
            {
                ModHelper.Warning<BloonBookMod>($"The category {name} has the id {entry.Id} two times. The file keeps the first one.");
            }

            categories.Add(new Category(name, entries));
        }
        _categories = categories;
    }

    public static Category? FindCategory(string name) => _categories.FirstOrDefault(c => c.Name == name);

    public static Entry? Find(string category, string id) =>
        FindCategory(category)?.Entries.FirstOrDefault(e => e.Id == id);

    /// <summary>Writes each entry into a new book file. An entry that fails is not in the file.</summary>
    public static BookFile Export(IEnumerable<Category>? only = null)
    {
        var file = new BookFile { GameVersion = Il2CppAssets.Scripts.Unity.Game.Version?.ToString() };
        foreach (var category in only ?? _categories)
        {
            var values = file.Category(category.Name);
            foreach (var entry in category.Entries)
            {
                if (values.ContainsKey(entry.Id)) continue;
                try
                {
                    values[entry.Id] = entry.Export();
                }
                catch (Exception e)
                {
                    ModHelper.Warning<BloonBookMod>($"Cannot export {category.Name}/{entry.Id}: {e.Message}");
                }
            }
        }
        return file;
    }

    /// <summary>
    /// Sets each entry that the file has. The file can have only some entries.
    /// The book saves the profile after the import.
    /// </summary>
    public static ImportReport Import(BookFile file)
    {
        var report = new ImportReport();
        foreach (var categoryName in file.Categories)
        {
            var category = FindCategory(categoryName);
            foreach (var (id, value) in file.Category(categoryName))
            {
                var entry = category?.Entries.FirstOrDefault(e => e.Id == id);
                if (entry == null)
                {
                    report.AddSkipped(categoryName, id,
                        category == null ? "This version has no category with this name." : "This version has no entry with this id.");
                    continue;
                }

                try
                {
                    entry.Import(value);
                    report.AddApplied();
                }
                catch (Exception e)
                {
                    report.AddFailed(categoryName, id, e.Message);
                }
            }
        }

        Profile.Save();
        return report;
    }
}
