using System;
using System.Collections.Generic;
using System.Linq;

namespace BloonBook.Core;

/// <summary>
/// The upgrade tiers that an insta monkey can have.
/// </summary>
public static class InstaTiers
{
    public const int PathCount = 3;
    public const int MaxTier = 5;
    public const int MaxCrossTier = 2;

    /// <summary>
    /// All tier sets that the game permits: two paths at most, and only one path above tier 2.
    /// The order is stable, so a file that the mod writes is always the same.
    /// </summary>
    public static IReadOnlyList<int[]> All { get; } = Build();

    public static bool IsValid(IReadOnlyList<int> tiers)
    {
        if (tiers.Count != PathCount) return false;
        if (tiers.Any(t => t < 0 || t > MaxTier)) return false;
        if (tiers.Count(t => t > 0) > 2) return false;
        return tiers.Count(t => t > MaxCrossTier) <= 1;
    }

    /// <summary>Writes tiers as text, for example "5-2-0".</summary>
    public static string Format(IReadOnlyList<int> tiers) => string.Join("-", tiers);

    /// <summary>Reads text such as "5-2-0". Returns false if the text is not a valid tier set.</summary>
    public static bool TryParse(string text, out int[] tiers)
    {
        tiers = Array.Empty<int>();
        var parts = text.Split('-', ',');
        if (parts.Length != PathCount) return false;

        var parsed = new int[PathCount];
        for (var i = 0; i < PathCount; i++)
        {
            if (!int.TryParse(parts[i].Trim(), out parsed[i])) return false;
        }

        if (!IsValid(parsed)) return false;
        tiers = parsed;
        return true;
    }

    private static IReadOnlyList<int[]> Build()
    {
        var result = new List<int[]>();
        for (var top = 0; top <= MaxTier; top++)
        for (var middle = 0; middle <= MaxTier; middle++)
        for (var bottom = 0; bottom <= MaxTier; bottom++)
        {
            var tiers = new[] { top, middle, bottom };
            if (IsValid(tiers)) result.Add(tiers);
        }
        return result;
    }
}
