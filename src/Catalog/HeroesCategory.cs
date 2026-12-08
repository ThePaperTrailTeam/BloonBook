using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>The heroes that the player has unlocked. The default skin of each hero is the hero.</summary>
internal static class HeroesCategory
{
    public const string Name = "Heroes";

    public static IEnumerable<Entry> Build()
    {
        foreach (var skin in GameData.Instance.skinsData.SkinList.items)
        {
            if (!skin.isDefaultTowerSkin) continue;
            yield return SetEntry.For(Text.Of(skin.name), skin.icon.AssetGUID, () => Profile.Data.unlockedHeroes, skin.name);
        }
    }
}
