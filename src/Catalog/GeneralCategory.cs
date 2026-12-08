using System;
using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Catalog;

/// <summary>
/// The profile basics: currencies and progress, the paid unlocks, and the special game modes.
/// </summary>
internal static class GeneralCategory
{
    public const string Name = "General";

    /// <summary>
    /// Some values live in a map with one key for each item. When the mod needs a key of its own there,
    /// it uses this key.
    /// </summary>
    private const string OwnKey = "bloonbook";

    public static IEnumerable<Entry> Build()
    {
        foreach (var entry in Progress()) yield return entry;
        foreach (var entry in PaidUnlocks()) yield return entry;
        foreach (var entry in ModeUnlocks()) yield return entry;
    }

    private static IEnumerable<Entry> Progress()
    {
        yield return NumberEntry.Konfuze("Monkey Money", VanillaSprites.MonkeyMoneyShop, () => Profile.Data.monkeyMoney,
            max: long.MaxValue);
        yield return new KnowledgeEntry();
        yield return new RankEntry();
        yield return new NumberEntry("Trophies", VanillaSprites.TrophyIcon, () => Profile.Data.trophies.ValueLong,
            SetTrophies);
        yield return new NumberEntry("Rogue XP", VanillaSprites.RogueXpShopIconLarge,
            () => Profile.Data.legendsData.rogueLegendXp, v => Profile.Data.legendsData.rogueLegendXp = (int) v);
        yield return new NumberEntry("Frontier Bananite", VanillaSprites.LegendFrontierShop,
            () => Frontier.Bananite, Frontier.SetBananite,
            help: "The currency of the selected Frontier Legends save. Open Frontier Legends one time first.");
        yield return new NumberEntry("Tower Gift Pops", VanillaSprites.GiftBoxIcon,
            () => Profile.ReadKey(Profile.Data.towerUnlockProgresses, GiftKey),
            v => Profile.WriteKey(Profile.Data.towerUnlockProgresses, GiftKey, v),
            help: "The pops toward the tower that the game gives next.");
        yield return new NumberEntry("Odyssey Stars", VanillaSprites.OdysseyStarIcon, CountStars, SetStars,
            help: "The total stars. The mod adds or removes stars with its own odyssey key.");
    }

    private static IEnumerable<Entry> PaidUnlocks()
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
    }

    /// <summary>The size modes. Each label gets " Mode" at the end, and the id comes from the label.</summary>
    private static IEnumerable<Entry> ModeUnlocks()
    {
        var modes = new (string Label, string Icon, Func<bool> Get, Action<bool> Set)[]
        {
            ("Big Bloons", VanillaSprites.BigBloonModeIcon,
                () => Profile.Data.unlockedBigBloons, v => Profile.Data.unlockedBigBloons = v),
            ("Small Bloons", VanillaSprites.SmallBloonModeIcon,
                () => Profile.Data.unlockedSmallBloons, v => Profile.Data.unlockedSmallBloons = v),
            ("Small Bosses", VanillaSprites.SmallBossModeIcon,
                () => Profile.Data.unlockedSmallBosses, v => Profile.Data.unlockedSmallBosses = v),
            ("Big Monkeys", VanillaSprites.BigMonkeysModeIcon,
                () => Profile.Data.unlockedBigTowers, v => Profile.Data.unlockedBigTowers = v),
            ("Small Monkeys", VanillaSprites.SmallMonkeysModeIcon,
                () => Profile.Data.unlockedSmallTowers, v => Profile.Data.unlockedSmallTowers = v),
        };
        foreach (var mode in modes) yield return new ToggleEntry($"{mode.Label} Mode", mode.Icon, mode.Get, mode.Set);
    }

    /// <summary>The game adds trophies only through a gain call, so the mod gives the difference.</summary>
    private static void SetTrophies(long target)
    {
        var change = target - Profile.Data.trophies.ValueLong;
        if (change != 0) Profile.Player.GainTrophies((int) change, "");
    }

    /// <summary>The gift progress belongs to the selected tower. With no selection, the mod uses its own key.</summary>
    private static string GiftKey => Profile.Data.selectedTowerForUnlockProgression ?? OwnKey;

    /// <summary>A completed odyssey gives its stored value plus this bonus.</summary>
    private const int OdysseyBonus = 3;

    private static long CountStars()
    {
        long total = 0;
        foreach (var odyssey in Profile.Data.completedOdysseys) total += odyssey.Value.ValueLong + OdysseyBonus;
        return total;
    }

    /// <summary>
    /// Moves the total to the target. The mod changes only its own odyssey. If that odyssey does not exist,
    /// the new odyssey also brings its bonus, so the stored value is lower by the bonus.
    /// </summary>
    private static void SetStars(long target)
    {
        var odysseys = Profile.Data.completedOdysseys;
        var change = target - CountStars();
        var stored = odysseys.TryGetValue(OwnKey, out var own) ? own.ValueLong + change : change - OdysseyBonus;
        odysseys[OwnKey] = new KonFuze_NoShuffle(stored);
    }
}
