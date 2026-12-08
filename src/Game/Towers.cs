using System.Collections.Generic;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.TowerSets;

namespace BloonBook.Game;

/// <summary>The towers that the player can own. The list has no heroes.</summary>
internal static class Towers
{
    public static IEnumerable<TowerDetailsModel> All()
    {
        foreach (var tower in Il2CppAssets.Scripts.Unity.Game.instance.GetTowerDetailModels())
        {
            // The Sheriff and the shop powers are towers in the data, but the player cannot own them.
            if (tower.towerId == "Sheriff" || tower.towerId.StartsWith("PowersInShop")) continue;
            yield return tower;
        }
    }
}
