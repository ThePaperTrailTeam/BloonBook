using System.Collections.Generic;
using System.Linq;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Data.Store;
using Il2CppAssets.Scripts.Models.Store;
using Il2CppNinjaKiwi.Common;
using Il2CppNinjaKiwi.Localization;

namespace BloonBook.Catalog;

/// <summary>
/// The DLC packs and the other one-time store packs. The list comes from the store items of the game,
/// so a new pack shows here without a mod update.
/// </summary>
internal static class DlcCategory
{
    public const string Name = "DLC";

    public static IEnumerable<Entry> Build()
    {
        // The General category already has some packs.
        var seen = GeneralCategory.Build().OfType<PurchaseEntry>().Select(e => e.ProductId).ToHashSet();
        var entries = new List<Entry>();
        var storeItems = GameData.Instance.storeItems.storeItems;

        foreach (var item in storeItems)
        {
            // IsDlc is true only for the Steam DLCs. The other packs are one-time items or prop packs.
            // A consumable, for example monkey money, is not a one-time item. A sale item points to its base item.
            var isPack = item.IsDlc || item.isOneTimeConsumable || item.isPropPack;
            if (!isPack || item.productType != ProductModelType.Standard || string.IsNullOrEmpty(item.loot) ||
                !string.IsNullOrEmpty(item.overridesProductID) || !seen.Add(item.productID)) continue;

            var title = item.GetLocalizedTitle(LocalizationManager.Instance.Cast<ILocProvider>());
            var product = item;
            entries.Add(new PurchaseEntry(string.IsNullOrEmpty(title) ? item.productID : title,
                item.icon?.AssetGUID ?? "", item.productID,
                // The loot holds the contents of the pack, for example prop packs and skins.
                owned =>
                {
                    if (owned) product.GetLootSet()?.Apply(LootFrom.iap);
                }));
        }

        ModHelper.Msg<BloonBookMod>($"Found {entries.Count} packs in {storeItems.Count} store items.");
        return entries;
    }
}
