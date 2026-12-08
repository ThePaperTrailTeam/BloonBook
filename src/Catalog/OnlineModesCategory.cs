using System;
using System.Collections.Generic;
using BloonBook.Core;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Data.Boss;
using Il2CppAssets.Scripts.Models.Store.Loot;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Catalog;

/// <summary>
/// The medals of the online modes: Legends, bosses, boss and race leaderboards, and Contested Territory.
/// </summary>
internal static class OnlineModesCategory
{
    public const string Name = "Online Modes";

    /// <summary>The placings of the boss and race leaderboards, best first.</summary>
    private static readonly (LeaderboardBadgeType Badge, string Placing)[] EventPlacings =
    {
        (LeaderboardBadgeType.BlackDiamond, "1st"),
        (LeaderboardBadgeType.RedDiamond, "2nd"),
        (LeaderboardBadgeType.BlueDiamond, "3rd"),
        (LeaderboardBadgeType.GoldDiamond, "Top 50"),
        (LeaderboardBadgeType.DoubleGold, "Top 1%"),
        (LeaderboardBadgeType.GoldSilver, "Top 10%"),
        (LeaderboardBadgeType.DoubleSilver, "Top 25%"),
        (LeaderboardBadgeType.Silver, "Top 50%"),
        (LeaderboardBadgeType.Bronze, "Top 75%"),
    };

    private static readonly (LeaderboardBadgeType Badge, string Placing)[] CtLocalPlacings =
    {
        (LeaderboardBadgeType.BlackDiamond, "1st"),
        (LeaderboardBadgeType.RedDiamond, "2nd"),
        (LeaderboardBadgeType.BlueDiamond, "3rd"),
        (LeaderboardBadgeType.GoldDiamond, "4th to 10th"),
        (LeaderboardBadgeType.DoubleGold, "11th to 20th"),
        (LeaderboardBadgeType.Silver, "21st to 40th"),
        (LeaderboardBadgeType.Bronze, "41st to 60th"),
    };

    private static readonly (LeaderboardBadgeType Badge, string Placing)[] CtGlobalPlacings =
    {
        (LeaderboardBadgeType.BlueDiamond, "Top 25"),
        (LeaderboardBadgeType.GoldDiamond, "Top 100"),
        (LeaderboardBadgeType.DoubleGold, "Top 1%"),
        (LeaderboardBadgeType.GoldSilver, "Top 10%"),
        (LeaderboardBadgeType.DoubleSilver, "Top 25%"),
        (LeaderboardBadgeType.Silver, "Top 50%"),
        (LeaderboardBadgeType.Bronze, "Top 75%"),
    };

    public static IEnumerable<Entry> Build()
    {
        // The save has an entry for each Legends medal that the player has. The mod changes only these entries,
        // because the key format of a new entry is not known.
        foreach (var key in Profile.Data.legendsData.savedLegendMedals.Keys)
        {
            var medalKey = key;
            yield return new NumberEntry($"{key} Legends Medals", VanillaSprites.LegendRogueShop,
                () => Medal(medalKey) is { } m ? Profile.Read(m.normalBadges) : 0,
                v => { if (Medal(medalKey) is { } m) m.normalBadges = Profile.Write(m.normalBadges, v); },
                id: $"legends_{EntryId.FromLabel(key)}");
            yield return new NumberEntry($"{key} Legends Completed Medals", VanillaSprites.LegendFrontierShop,
                () => Medal(medalKey) is { } m ? Profile.Read(m.completedBadge) : 0,
                v => { if (Medal(medalKey) is { } m) m.completedBadge = Profile.Write(m.completedBadge, v); },
                id: $"legends_{EntryId.FromLabel(key)}_completed");
        }

        foreach (var boss in Enum.GetValues<BossType>())
        {
            var index = (int) boss;
            yield return new NumberEntry($"{boss} Normal Medals", Sprite($"{boss}Badge"),
                () => Profile.Data.bossMedals.TryGetValue(index, out var m) ? Profile.Read(m.normalBadges) : 0,
                v => BossMedal(index).normalBadges = Profile.Write(BossMedal(index).normalBadges, v),
                id: $"boss_{EntryId.FromLabel(boss.ToString())}_normal");
            yield return new NumberEntry($"{boss} Elite Medals", Sprite($"{boss}EliteBadge"),
                () => Profile.Data.bossMedals.TryGetValue(index, out var m) ? Profile.Read(m.eliteBadges) : 0,
                v => BossMedal(index).eliteBadges = Profile.Write(BossMedal(index).eliteBadges, v),
                id: $"boss_{EntryId.FromLabel(boss.ToString())}_elite");
        }

        foreach (var entry in Placings("Boss", "BossMedalEvent{0}Medal", EventPlacings, () => Profile.Data.bossLeaderboardMedals))
            yield return entry;
        foreach (var entry in Placings("Elite Boss", "EliteBossMedalEvent{0}Medal", EventPlacings, () => Profile.Data.bossLeaderboardEliteMedals))
            yield return entry;
        foreach (var entry in Placings("Race", "MedalEvent{0}Medal", EventPlacings, () => Profile.Data.raceMedalData))
            yield return entry;

        // Contested Territory needs the online data. Without it, the game has no map for these medals.
        if (Profile.Player.OnlineData == null) yield break;
        foreach (var entry in Placings("CT Local", "CtLocalPlayer{0}Medal", CtLocalPlacings, () => Profile.Player.GetCtLeaderboardBadges(false)))
            yield return entry;
        foreach (var entry in Placings("CT Global", "CtGlobalPlayer{0}Medal", CtGlobalPlacings, () => Profile.Player.GetCtLeaderboardBadges(true)))
            yield return entry;
    }

    private static Il2CppAssets.Scripts.Data.Legends.LegendMedalSaveData? Medal(string key) =>
        Profile.Data.legendsData.savedLegendMedals.TryGetValue(key, out var medal) ? medal : null;

    private static BossMedalSaveData BossMedal(int index)
    {
        var medals = Profile.Data.bossMedals;
        if (!medals.TryGetValue(index, out var medal))
        {
            medal = new BossMedalSaveData();
            medals[index] = medal;
        }
        return medal;
    }

    /// <summary>One number entry for each placing of a leaderboard. The sprite name has a place for the medal name.</summary>
    private static IEnumerable<Entry> Placings(string mode, string spriteFormat,
        IEnumerable<(LeaderboardBadgeType Badge, string Placing)> placings,
        Func<Il2CppSystem.Collections.Generic.Dictionary<int, KonFuze>> medals)
    {
        foreach (var (badge, placing) in placings)
        {
            var index = (int) badge;
            var medalName = badge == LeaderboardBadgeType.BlueDiamond ? "Diamond" : badge.ToString();
            yield return new NumberEntry($"{mode} {placing}", Sprite(string.Format(spriteFormat, medalName)),
                () => Profile.ReadKey(medals(), index),
                v => Profile.WriteKey(medals(), index, v),
                id: EntryId.FromLabel($"{mode} {placing}"));
        }
    }

    private static string Sprite(string name) =>
        VanillaSprites.ByName.TryGetValue(name, out var guid) ? guid : VanillaSprites.TrophyIcon;
}
