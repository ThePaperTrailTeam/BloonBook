using System;
using System.Collections.Generic;
using BloonBook.Core;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Data.Boss;
using Il2CppAssets.Scripts.Models.Store.Loot;
using Il2CppAssets.Scripts.Utils;
using Medals = Il2CppSystem.Collections.Generic.Dictionary<int, Il2CppAssets.Scripts.Utils.KonFuze>;

namespace BloonBook.Catalog;

/// <summary>
/// The medal counts of the online modes: Legends, boss events, the event leaderboards, and Contested Territory.
/// </summary>
internal static class OnlineModesCategory
{
    public const string Name = "Online Modes";

    /// <summary>
    /// One leaderboard: the label at the start of each entry, the sprite name with a place for the medal,
    /// the placing text of each badge, and the medal counts in the save.
    /// </summary>
    private sealed record Board(string Mode, string Sprite, (LeaderboardBadgeType, string)[] Placings,
        Func<Medals> Counts, bool NeedsOnline = false);

    private static readonly (LeaderboardBadgeType, string)[] EventPlacings =
    {
        (LeaderboardBadgeType.BlackDiamond, "1st"), (LeaderboardBadgeType.RedDiamond, "2nd"),
        (LeaderboardBadgeType.BlueDiamond, "3rd"), (LeaderboardBadgeType.GoldDiamond, "Top 50"),
        (LeaderboardBadgeType.DoubleGold, "Top 1%"), (LeaderboardBadgeType.GoldSilver, "Top 10%"),
        (LeaderboardBadgeType.DoubleSilver, "Top 25%"), (LeaderboardBadgeType.Silver, "Top 50%"),
        (LeaderboardBadgeType.Bronze, "Top 75%"),
    };

    private static readonly (LeaderboardBadgeType, string)[] LocalCtPlacings =
    {
        (LeaderboardBadgeType.BlackDiamond, "1st"), (LeaderboardBadgeType.RedDiamond, "2nd"),
        (LeaderboardBadgeType.BlueDiamond, "3rd"), (LeaderboardBadgeType.GoldDiamond, "4th to 10th"),
        (LeaderboardBadgeType.DoubleGold, "11th to 20th"), (LeaderboardBadgeType.Silver, "21st to 40th"),
        (LeaderboardBadgeType.Bronze, "41st to 60th"),
    };

    private static readonly (LeaderboardBadgeType, string)[] GlobalCtPlacings =
    {
        (LeaderboardBadgeType.BlueDiamond, "Top 25"), (LeaderboardBadgeType.GoldDiamond, "Top 100"),
        (LeaderboardBadgeType.DoubleGold, "Top 1%"), (LeaderboardBadgeType.GoldSilver, "Top 10%"),
        (LeaderboardBadgeType.DoubleSilver, "Top 25%"), (LeaderboardBadgeType.Silver, "Top 50%"),
        (LeaderboardBadgeType.Bronze, "Top 75%"),
    };

    private static readonly Board[] Boards =
    {
        new("Boss", "BossMedalEvent{0}Medal", EventPlacings, () => Profile.Data.bossLeaderboardMedals),
        new("Elite Boss", "EliteBossMedalEvent{0}Medal", EventPlacings, () => Profile.Data.bossLeaderboardEliteMedals),
        new("Race", "MedalEvent{0}Medal", EventPlacings, () => Profile.Data.raceMedalData),
        // Contested Territory reads its medals through the online data. The game loads that data after the
        // profile. Until it is there, a read or a write of these entries fails, and an export leaves them out.
        // A read of 0 is not safe: an import of that 0 later removes the real medals. The ids stay the same.
        new("CT Local", "CtLocalPlayer{0}Medal", LocalCtPlacings, () => Profile.Player.GetCtLeaderboardBadges(false), true),
        new("CT Global", "CtGlobalPlayer{0}Medal", GlobalCtPlacings, () => Profile.Player.GetCtLeaderboardBadges(true), true),
    };

    public static IEnumerable<Entry> Build()
    {
        var entries = new List<Entry>();
        AddLegends(entries);
        AddBosses(entries);
        foreach (var board in Boards) AddBoard(entries, board);
        return entries;
    }

    /// <summary>
    /// Legends medals. The mod shows only the keys that the save already has. The game makes these keys,
    /// and the mod cannot make a correct new one.
    /// </summary>
    private static void AddLegends(List<Entry> entries)
    {
        foreach (var key in Profile.Data.legendsData.savedLegendMedals.Keys)
        {
            var slot = key;
            var id = $"legends_{EntryId.FromLabel(slot)}";
            entries.Add(new NumberEntry($"{slot} Legends Medals", VanillaSprites.LegendRogueShop,
                () => LegendMedal(slot) is { } medal ? Profile.Read(medal.normalBadges) : 0,
                v => { if (LegendMedal(slot) is { } medal) medal.normalBadges = Profile.Write(medal.normalBadges, v); },
                id: id));
            entries.Add(new NumberEntry($"{slot} Legends Completed Medals", VanillaSprites.LegendFrontierShop,
                () => LegendMedal(slot) is { } medal ? Profile.Read(medal.completedBadge) : 0,
                v => { if (LegendMedal(slot) is { } medal) medal.completedBadge = Profile.Write(medal.completedBadge, v); },
                id: $"{id}_completed"));
        }
    }

    /// <summary>A normal and an elite count for each boss. The save gets a boss record at the first write.</summary>
    private static void AddBosses(List<Entry> entries)
    {
        foreach (var boss in Enum.GetValues<BossType>())
        {
            var slot = (int) boss;
            var id = $"boss_{EntryId.FromLabel(boss.ToString())}";
            entries.Add(new NumberEntry($"{boss} Normal Medals", SpriteOrTrophy($"{boss}Badge"),
                () => Profile.Data.bossMedals.TryGetValue(slot, out var saved) ? Profile.Read(saved.normalBadges) : 0,
                v => { var record = BossRecord(slot); record.normalBadges = Profile.Write(record.normalBadges, v); },
                id: $"{id}_normal"));
            entries.Add(new NumberEntry($"{boss} Elite Medals", SpriteOrTrophy($"{boss}EliteBadge"),
                () => Profile.Data.bossMedals.TryGetValue(slot, out var saved) ? Profile.Read(saved.eliteBadges) : 0,
                v => { var record = BossRecord(slot); record.eliteBadges = Profile.Write(record.eliteBadges, v); },
                id: $"{id}_elite"));
        }
    }

    private static void AddBoard(List<Entry> entries, Board board)
    {
        foreach (var (badge, placing) in board.Placings)
        {
            var slot = (int) badge;
            // The sprite names use "Diamond" for the blue diamond badge.
            var medal = badge == LeaderboardBadgeType.BlueDiamond ? "Diamond" : badge.ToString();
            var label = $"{board.Mode} {placing}";
            entries.Add(new NumberEntry(label, SpriteOrTrophy(string.Format(board.Sprite, medal)),
                () => Profile.ReadKey(CountsWhenReady(board), slot),
                v => Profile.WriteKey(CountsWhenReady(board), slot, v),
                id: EntryId.FromLabel(label)));
        }
    }

    /// <summary>The medal counts of a board. A board that needs the online data fails until the data is loaded.</summary>
    private static Medals CountsWhenReady(Board board)
    {
        if (board.NeedsOnline && Profile.Player.OnlineData == null)
        {
            throw new InvalidOperationException("The online data is not loaded yet. Try again in a few seconds.");
        }
        return board.Counts();
    }

    private static Il2CppAssets.Scripts.Data.Legends.LegendMedalSaveData? LegendMedal(string key) =>
        Profile.Data.legendsData.savedLegendMedals.TryGetValue(key, out var medal) ? medal : null;

    private static BossMedalSaveData BossRecord(int slot)
    {
        var records = Profile.Data.bossMedals;
        if (records.TryGetValue(slot, out var record)) return record;
        return records[slot] = new BossMedalSaveData();
    }

    private static string SpriteOrTrophy(string name) =>
        VanillaSprites.ByName.TryGetValue(name, out var guid) ? guid : VanillaSprites.TrophyIcon;
}
