using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Catalog;

/// <summary>
/// The currencies, the main unlocks, and the game mode unlocks.
/// </summary>
internal static class GeneralCategory
{
    public const string Name = "General";

    /// <summary>The key that the mod uses in a map that needs one key for its own value.</summary>
    private const string ModKey = "bloonbook";

    public static IEnumerable<Entry> Build()
    {
        yield return new PurchaseEntry("Double Cash", VanillaSprites.DoubleCashModeShop, "btd6_doublecashmode");
        yield return new PurchaseEntry("Fast Track", VanillaSprites.FastTrackModeIcon, "btd6_fasttrackpack",
            owned => Profile.Data.unlockedFastTrack = owned);
        yield return new PurchaseEntry("Rogue Legends", VanillaSprites.LegendRogueShop, "btd6_legendsrogue");
        yield return new PurchaseEntry("Frontier Legends", VanillaSprites.LegendFrontierShop, "btd6_legendsfrontier");
        yield return new PurchaseEntry("Map Editor", VanillaSprites.MapEditorBtn, "btd6_mapeditorsupporter_new",
            owned => Profile.Data.hasUnlockedMapEditor = owned);
        yield return new ToggleEntry("Creator Hub", VanillaSprites.CreatorHubUnlock,
            () => Profile.Data.hasUnlockedCreatorHub, v => Profile.Data.hasUnlockedCreatorHub = v);

        yield return NumberEntry.Konfuze("Monkey Money", VanillaSprites.MonkeyMoneyShop, () => Profile.Data.monkeyMoney,
            max: long.MaxValue);
        yield return new KnowledgeEntry();
        yield return new RankEntry();
        yield return new NumberEntry("Trophies", VanillaSprites.TrophyIcon,
            () => Profile.Data.trophies.ValueLong,
            v => Profile.Player.GainTrophies((int) (v - Profile.Data.trophies.ValueLong), ""));
        yield return new NumberEntry("Rogue XP", VanillaSprites.RogueXpShopIconLarge,
            () => Profile.Data.legendsData.rogueLegendXp, v => Profile.Data.legendsData.rogueLegendXp = (int) v);
        yield return new NumberEntry("Frontier Bananite", VanillaSprites.LegendFrontierShop,
            () => Frontier.Bananite, Frontier.SetBananite,
            help: "The currency of the selected Frontier Legends save. Open Frontier Legends one time first.");

        yield return Toggle("Big Bloons", VanillaSprites.BigBloonModeIcon, () => Profile.Data.unlockedBigBloons,
            v => Profile.Data.unlockedBigBloons = v);
        yield return Toggle("Small Bloons", VanillaSprites.SmallBloonModeIcon, () => Profile.Data.unlockedSmallBloons,
            v => Profile.Data.unlockedSmallBloons = v);
        yield return Toggle("Small Bosses", VanillaSprites.SmallBossModeIcon, () => Profile.Data.unlockedSmallBosses,
            v => Profile.Data.unlockedSmallBosses = v);
        yield return Toggle("Big Monkeys", VanillaSprites.BigMonkeysModeIcon, () => Profile.Data.unlockedBigTowers,
            v => Profile.Data.unlockedBigTowers = v);
        yield return Toggle("Small Monkeys", VanillaSprites.SmallMonkeysModeIcon, () => Profile.Data.unlockedSmallTowers,
            v => Profile.Data.unlockedSmallTowers = v);

        yield return new NumberEntry("Tower Gift Pops", VanillaSprites.GiftBoxIcon,
            () => Profile.ReadKey(Profile.Data.towerUnlockProgresses, GiftTower),
            v => Profile.WriteKey(Profile.Data.towerUnlockProgresses, GiftTower, v),
            help: "The pops toward the tower that the game gives next.");
        yield return new NumberEntry("Odyssey Stars", VanillaSprites.OdysseyStarIcon, () => OdysseyStars, SetOdysseyStars,
            help: "The total stars. The mod adds or removes stars with its own odyssey key.");
    }

    private static ToggleEntry Toggle(string label, string icon, System.Func<bool> get, System.Action<bool> set) =>
        new($"{label} Mode", icon, get, set);

    private static string GiftTower => Profile.Data.selectedTowerForUnlockProgression ?? ModKey;

    // The game gives 3 stars for each completed odyssey more than the stored value.
    private const int StarsPerOdyssey = 3;

    private static long OdysseyStars => SumStars(includeOwn: true);

    /// <summary>Counts the stars of each completed odyssey. The Il2Cpp map has no LINQ, so this is a loop.</summary>
    private static long SumStars(bool includeOwn)
    {
        long stars = 0;
        foreach (var odyssey in Profile.Data.completedOdysseys)
        {
            if (!includeOwn && odyssey.Key == ModKey) continue;
            stars += odyssey.Value.ValueLong + StarsPerOdyssey;
        }
        return stars;
    }

    private static void SetOdysseyStars(long total)
    {
        var others = SumStars(includeOwn: false);
        var own = total - others - StarsPerOdyssey;
        Profile.Data.completedOdysseys[ModKey] = new KonFuze_NoShuffle(own);
    }
}
