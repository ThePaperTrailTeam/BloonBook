using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;

namespace BloonBook.Catalog;

/// <summary>The unlock, the XP, and the upgrades of each tower.</summary>
internal static class TowersCategory
{
    public const string Name = "Towers";

    public static IEnumerable<Entry> Build()
    {
        foreach (var tower in Towers.All()) yield return new TowerEntry(tower);
    }
}
