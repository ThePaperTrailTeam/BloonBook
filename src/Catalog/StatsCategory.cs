using System;
using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Catalog;

/// <summary>
/// The numbers that the public profile shows, for example games won and bloons popped.
/// </summary>
internal static class StatsCategory
{
    public const string Name = "Stats";

    public static IEnumerable<Entry> Build()
    {
        var basic = (Func<Il2CppAssets.Scripts.Models.Profile.BasicStats>) (() => Profile.Data.analyticsKonFuze.basicStats);
        var analytics = (Func<Il2CppAssets.Scripts.Models.Profile.AnalyticsKonFuze>) (() => Profile.Data.analyticsKonFuze);

        yield return Big("Games Played", VanillaSprites.HomePlayBtn, () => basic().gamesPlayed);
        yield return Int("Games Won", VanillaSprites.TrophyIcon, () => Profile.Data.completedGame, v => Profile.Data.completedGame = v);
        yield return Int("Highest Round", VanillaSprites.BadIcon, () => Profile.Data.highestSeenRound, v => Profile.Data.highestSeenRound = v);
        yield return Int("Highest Round This Version", VanillaSprites.ZomgIcon,
            () => Profile.Data.highestSeenRoundCurrentVersion, v => Profile.Data.highestSeenRoundCurrentVersion = v);
        yield return Big("Monkeys Placed", VanillaSprites.DartMonkey000, () => basic().totalTowersPlaced);
        yield return Big("Bloons Popped", VanillaSprites.Red, () => basic().bloonsPopped);
        yield return Big("Co-Op Bloons Popped", VanillaSprites.Coop2PlayerIcon, () => analytics().coopBloonsPopped);
        yield return Big("Camo Bloons Popped", VanillaSprites.CamoBloonIcon, () => basic().camosPopped);
        yield return Big("Lead Bloons Popped", VanillaSprites.LeadBloonIcon, () => basic().leadPopped);
        yield return Big("Fortified Bloons Popped", VanillaSprites.FortifiedBloonsIcon, () => basic().fortifiedPopped);
        yield return Big("Purple Bloons Popped", VanillaSprites.PurpleBloonIcon, () => basic().purplesPopped);
        yield return Big("Regrow Bloons Popped", VanillaSprites.RegrowBloonIcon, () => basic().regrowPopped);
        yield return Big("Ceramic Bloons Popped", VanillaSprites.CeramicBloonIcon, () => basic().ceramicsPopped);
        yield return Big("MOABs Popped", VanillaSprites.MoabBloonIcon, () => basic().moabsPopped);
        yield return Big("BFBs Popped", VanillaSprites.BfbIcon, () => basic().bfbsPopped);
        yield return Big("ZOMGs Popped", VanillaSprites.ZomgIcon, () => basic().zomgsPopped);
        yield return Big("DDTs Popped", VanillaSprites.DdtIcon, () => basic().ddtsPopped);
        yield return Big("BADs Popped", VanillaSprites.BadIcon, () => basic().badsPopped);
        yield return Big("Bosses Popped", VanillaSprites.BossT5Icon, () => basic().bossesPopped);
        yield return Big("Damage To Bosses", VanillaSprites.BossT1Icon, () => basic().damageDoneToBosses);
        yield return Big("Bloons Leaked", VanillaSprites.LivesIcon, () => basic().bloonsLeaked);
        yield return Big("Cash Earned", VanillaSprites.StartingCash, () => basic().cashEarned);
        yield return Big("Co-Op Cash Given", VanillaSprites.GiftBoxIcon, () => analytics().coopCashGiven);
        yield return Big("Abilities Used", VanillaSprites.ActivatedAbilityIcon, () => basic().totalAbilitiesActivated);
        yield return Big("Powers Used", VanillaSprites.PowersIcon, () => basic().totalPowersActivated);
        yield return Big("Insta Monkeys Used", VanillaSprites.InstasIcon, () => basic().instaMonkeysUsed);
        yield return Big("Necro Bloons Reanimated", VanillaSprites.NecroBloonIcon, () => analytics().necroBloonsReanimated);
        yield return Int("Daily Chests Opened", VanillaSprites.DailyChestIcon, () => Profile.Data.dailyRewardIndex,
            v => Profile.Data.dailyRewardIndex = v);
        yield return Big("Daily Rewards Claimed", VanillaSprites.DailyChestIcon, () => analytics().dailyReidCount);
        yield return Int("Challenges Completed", VanillaSprites.ChallengesIcon, () => Profile.Data.totalDailyChallengesCompleted,
            v => Profile.Data.totalDailyChallengesCompleted = v);
        yield return Big("Challenges Played", VanillaSprites.ChallengesIcon, () => Profile.Data.challengesPlayed);
        yield return Big("Odysseys Completed", VanillaSprites.OdysseyStarIcon, () => Profile.Data.totalCompletedOdysseys);
        yield return Big("Lifetime Trophies", VanillaSprites.TrophyIcon, () => Profile.Data.lifetimeTrophies);
        yield return Int("Collection Chests Opened", VanillaSprites.CollectionEventLootIconChristmas,
            () => Profile.Data.collectionEventCratesOpened, v => Profile.Data.collectionEventCratesOpened = v);
        yield return Int("Golden Bloons Popped", VanillaSprites.GoldenBloonIcon, () => Profile.Data.goldenBloonsPopped,
            v => Profile.Data.goldenBloonsPopped = v);
        yield return Int("Monkey Teams Wins", VanillaSprites.MonkeyTeamsIcon, () => Profile.Data.monkeyTeamsWins,
            v => Profile.Data.monkeyTeamsWins = v);
        yield return Big("Continues Used", VanillaSprites.ContinueIcon, () => Profile.Data.continuesUsed);
        yield return Int("Co-Op Games Hosted", VanillaSprites.CoOpIcon, () => Profile.Data.hostedCoopGames,
            v => Profile.Data.hostedCoopGames = v);
    }

    /// <summary>A stat that the game keeps in a KonFuze value. It can be larger than an int.</summary>
    private static NumberEntry Big(string label, string icon, Func<KonFuze> source) =>
        NumberEntry.Konfuze(label, icon, source, max: long.MaxValue);

    /// <summary>A stat that the game keeps in an int field.</summary>
    private static NumberEntry Int(string label, string icon, Func<int> get, Action<int> set) =>
        new(label, icon, () => get(), v => set((int) v));
}
