using System.Collections.Generic;
using BloonBook.Entries;

namespace BloonBook.Catalog;

/// <summary>The count of each power, and the tier of each Powers Pro power.</summary>
internal static class PowersCategory
{
    public const string Name = "Powers";

    /// <summary>Event powers that the game data has, but that the player cannot own.</summary>
    private static readonly HashSet<string> Hidden = new() { "DungeonStatue", "SpookyCreature" };

    public static IEnumerable<Entry> Build()
    {
        foreach (var power in Il2CppAssets.Scripts.Unity.Game.instance.model.powers)
        {
            if (Hidden.Contains(power.name)) continue;
            yield return new PowerEntry(power);
        }
    }
}
