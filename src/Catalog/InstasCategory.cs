using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;

namespace BloonBook.Catalog;

/// <summary>The insta monkeys of each tower.</summary>
internal static class InstasCategory
{
    public const string Name = "Instas";

    public static IEnumerable<Entry> Build()
    {
        foreach (var tower in Towers.All()) yield return new InstaEntry(tower);
    }
}
