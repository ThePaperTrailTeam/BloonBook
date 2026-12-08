using System.Collections.Generic;
using System.Linq;

namespace BloonBook.Core;

/// <summary>One game mode of a map, for example Hard CHIMPS.</summary>
public sealed record MapMode(string Difficulty, string Mode, string Label)
{
    /// <summary>The key in a book file, for example "Hard/Clicks".</summary>
    public string Key => $"{Difficulty}/{Mode}";

    /// <summary>The first mode of each difficulty is the standard mode.</summary>
    public bool IsStandard => Mode == "Standard";
}

/// <summary>
/// The game modes that a map records. The names are the names that the save uses.
/// </summary>
public static class MapModes
{
    public static IReadOnlyList<MapMode> All { get; } = new[]
    {
        new MapMode("Easy", "Standard", "Easy"),
        new MapMode("Easy", "PrimaryOnly", "Primary Only"),
        new MapMode("Easy", "Deflation", "Deflation"),
        new MapMode("Medium", "Standard", "Medium"),
        new MapMode("Medium", "MilitaryOnly", "Military Only"),
        new MapMode("Medium", "Reverse", "Reverse"),
        new MapMode("Medium", "Apopalypse", "Apopalypse"),
        new MapMode("Hard", "Standard", "Hard"),
        new MapMode("Hard", "MagicOnly", "Magic Monkeys Only"),
        new MapMode("Hard", "AlternateBloonsRounds", "Alternate Bloons Rounds"),
        new MapMode("Hard", "DoubleMoabHealth", "Double HP MOABs"),
        new MapMode("Hard", "HalfCash", "Half Cash"),
        new MapMode("Hard", "Impoppable", "Impoppable"),
        new MapMode("Hard", "Clicks", "CHIMPS"),
    };

    public static MapMode? Find(string key) => All.FirstOrDefault(m => m.Key == key);
}
