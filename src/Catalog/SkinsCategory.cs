using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>The tower and hero skins that the player has unlocked. The default skins are not in this list.</summary>
internal static class SkinsCategory
{
    public const string Name = "Skins";

    public static IEnumerable<Entry> Build()
    {
        foreach (var skin in GameData.Instance.skinsData.SkinList.items)
        {
            if (skin.isDefaultTowerSkin) continue;
            yield return SetEntry.For(Text.Of(skin.skinName), skin.icon.AssetGUID, () => Profile.Data.unlockedTowerSkins,
                skin.name);
        }
    }
}
