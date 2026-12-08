using System;
using BloonBook.Game;
using Il2CppAssets.Scripts.Models.Store;

namespace BloonBook.Entries;

/// <summary>
/// A one-time store purchase, for example Double Cash. The game keeps the product id in the purchase list.
/// Some purchases also set a flag in the profile. The afterChange callback sets it.
/// </summary>
public class PurchaseEntry : ToggleEntry
{
    public PurchaseEntry(string label, string icon, string productId, Action<bool>? afterChange = null)
        : base(label, icon,
            () => Profile.Data.purchase.HasMadeOneTimePurchase(productId),
            owned =>
            {
                var purchase = Profile.Data.purchase;
                if (owned) purchase.AddOneTimePurchaseItem(productId, LootFrom.iap);
                else purchase.RemoveOneTimePurchaseItem(new[] { productId });
                afterChange?.Invoke(owned);
            },
            id: productId,
            help: $"Store product {productId}.")
    {
        ProductId = productId;
    }

    public string ProductId { get; }
}
