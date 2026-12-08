using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>The profile stats of each tower and each hero.</summary>
internal static class TowerStatsCategory
{
    public const string Name = "Tower Stats";

    public static IEnumerable<Entry> Build()
    {
        foreach (var tower in Towers.All())
        {
            yield return new TowerStatsEntry(Text.Of(tower.towerId), tower.GetTower().icon.AssetGUID, tower.towerId);
        }

        foreach (var skin in GameData.Instance.skinsData.SkinList.items)
        {
            if (!skin.isDefaultTowerSkin) continue;
            yield return new TowerStatsEntry(Text.Of(skin.name), skin.icon.AssetGUID, skin.baseTowerName);
        }
    }
}
