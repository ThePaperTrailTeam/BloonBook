using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>
/// The trophy store items. An item that the player does not own is locked. The value tells if the owned item is on.
/// </summary>
internal static class TrophyStoreCategory
{
    public const string Name = "Trophy Store";

    public static IEnumerable<Entry> Build()
    {
        foreach (var item in GameData.Instance.trophyStoreItems.GetAllItems())
        {
            var id = item.Id;
            yield return new ToggleEntry(item.GetLocalizedShortName(), item.icon.AssetGUID,
                () => IsEnabled(id),
                on => Profile.Data.trophyStorePurchasedItems[id].enabled = on,
                id, help: "Locked until owned. The value tells if the item is on.")
                .Lockable(() => !Profile.Data.trophyStorePurchasedItems.ContainsKey(id),
                    () => Profile.Player.AddTrophyStoreItem(id));
        }
    }

    /// <summary>The game gives an Il2Cpp sequence, so the check uses the Il2Cpp LINQ.</summary>
    private static bool IsEnabled(string id) =>
        Il2CppSystem.Linq.Enumerable.Contains(Profile.Player.EnabledTrophyStoreItems(), id);
}
