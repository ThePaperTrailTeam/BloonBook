using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>The count of each tower and each hero that the player placed.</summary>
internal static class TowersPlacedCategory
{
    public const string Name = "Towers Placed";

    public static IEnumerable<Entry> Build()
    {
        foreach (var tower in Towers.All())
        {
            var id = tower.towerId;
            yield return new NumberEntry(Text.Of(id), tower.GetTower().icon.AssetGUID,
                () => Profile.ReadKey(Profile.Data.analyticsKonFuze.basicStats.towersPlacedByBaseName, id),
                v => Profile.WriteKey(Profile.Data.analyticsKonFuze.basicStats.towersPlacedByBaseName, id, v, true),
                max: long.MaxValue, id: id);
        }

        foreach (var skin in GameData.Instance.skinsData.SkinList.items)
        {
            if (!skin.isDefaultTowerSkin) continue;
            var id = skin.baseTowerName;
            yield return new NumberEntry(Text.Of(skin.name), skin.icon.AssetGUID,
                () => Profile.ReadKey(Profile.Data.analyticsKonFuze.basicStats.heroesPlacedByName, id),
                v => Profile.WriteKey(Profile.Data.analyticsKonFuze.basicStats.heroesPlacedByName, id, v, true),
                max: long.MaxValue, id: id);
        }
    }
}
