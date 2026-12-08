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
/// Every pack that the player buys one time: the Steam DLCs, the one-time bundles, and the prop packs.
/// The mod reads them from the store data, so a pack that the game adds later also shows here.
/// </summary>
internal static class DlcCategory
{
    public const string Name = "DLC";

    public static IEnumerable<Entry> Build()
    {
        var items = GameData.Instance.storeItems.storeItems;

        // A product that the General category shows must not show two times.
        var taken = GeneralCategory.Build().OfType<PurchaseEntry>().Select(e => e.ProductId).ToHashSet();

        var entries = new List<Entry>();
        foreach (var item in items)
        {
            if (!IsOneTimePack(item) || !taken.Add(item.productID)) continue;
            entries.Add(ToEntry(item));
        }

        ModHelper.Msg<BloonBookMod>($"Found {entries.Count} packs in {items.Count} store items.");
        return entries;
    }

    /// <summary>
    /// True for a standard product that the player owns for ever and that gives loot.
    /// A sale copy names its base product in overridesProductID, so the mod skips the copy.
    /// Monkey money and other consumables are not one-time packs.
    /// </summary>
    private static bool IsOneTimePack(StoreItem item)
    {
        if (item.productType != ProductModelType.Standard) return false;
        if (string.IsNullOrEmpty(item.loot) || !string.IsNullOrEmpty(item.overridesProductID)) return false;
        return item.IsDlc || item.isPropPack || item.isOneTimeConsumable;
    }

    /// <summary>When the player gets the pack, the mod also gives the pack loot, for example its skins and props.</summary>
    private static PurchaseEntry ToEntry(StoreItem item)
    {
        var title = item.GetLocalizedTitle(LocalizationManager.Instance.Cast<ILocProvider>());
        var label = string.IsNullOrEmpty(title) ? item.productID : title;
        return new PurchaseEntry(label, item.icon?.AssetGUID ?? "", item.productID, owned =>
        {
            if (owned) item.GetLootSet()?.Apply(LootFrom.iap);
        });
    }
}
