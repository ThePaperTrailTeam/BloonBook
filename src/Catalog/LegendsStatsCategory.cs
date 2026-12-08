using System;
using System.Collections.Generic;
using BloonBook.Entries;
using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Data.Legends;

namespace BloonBook.Catalog;

/// <summary>The stats of each Legends mode.</summary>
internal static class LegendsStatsCategory
{
    public const string Name = "Legends Stats";

    public static IEnumerable<Entry> Build()
    {
        foreach (var legend in Enum.GetValues<LegendsType>())
        {
            if (legend == LegendsType.None) continue;
            var icon = legend == LegendsType.Frontier ? VanillaSprites.LegendFrontierShop : VanillaSprites.LegendRogueShop;
            yield return new LegendsStatsEntry(legend.ToString(), icon);
        }
    }
}
