using System;
using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Models.Profile;
using Il2CppAssets.Scripts.Models.Store;
using Il2CppAssets.Scripts.Models.Store.Loot;
using StringSet = Il2CppSystem.Collections.Generic.HashSet<string>;

namespace BloonBook.Catalog;

/// <summary>
/// Social season content: one entry for each badge of each season, then one entry for each profile perk.
/// </summary>
internal static class SocialSeasonCategory
{
    public const string Name = "Social Season";

    public static IEnumerable<Entry> Build()
    {
        foreach (var entry in Badges()) yield return entry;
        foreach (var entry in Perks()) yield return entry;
    }

    /// <summary>
    /// The badge data has a season number only on the season-specific badges. A badge that every season has
    /// uses -1. So the highest number is the count of seasons, and each season gets the shared badges too.
    /// </summary>
    private static IEnumerable<Entry> Badges()
    {
        var data = GameData.Instance.socialSeasonBadges.badgeDatas;
        var lastSeason = 0;
        foreach (var badge in data) lastSeason = Math.Max(lastSeason, badge.seasonNumber);

        for (var season = 1; season <= lastSeason; season++)
        {
            foreach (var badge in data)
            {
                var forThisSeason = badge.seasonNumber < 0 || badge.seasonNumber == season;
                if (forThisSeason) yield return BadgeEntry(badge.badgeType, season);
            }
        }
    }

    /// <summary>
    /// The mod gives a badge through the game, so the game writes the save in its own format. No game call
    /// takes a badge away, so the entry stays locked until the player has the badge.
    /// </summary>
    private static Entry BadgeEntry(SocialSeasonBadgeType type, int season)
    {
        var shortName = type.ToString().Replace("Season", "");
        void Give() => Profile.Player.AddSocialSeasonBadge(type, season, LootFrom.unknown);

        var entry = new ToggleEntry($"Season {season} {shortName} Badge", BadgeSprite(type, shortName),
            () => Owns(type, season),
            on => { if (on && !Owns(type, season)) Give(); },
            $"season_{season}_{shortName.ToLowerInvariant()}",
            "Locked until the player has the badge. The game cannot remove a badge.");
        return entry.Lockable(() => !Owns(type, season), Give);
    }

    private static string BadgeSprite(SocialSeasonBadgeType type, string shortName)
    {
        if (type == SocialSeasonBadgeType.SeasonChampion) return VanillaSprites.SocialSeasonsChampionMedal;
        if (type != SocialSeasonBadgeType.SeasonUltimate &&
            VanillaSprites.ByName.TryGetValue($"SocialSeasons{shortName}Medal", out var guid)) return guid;
        return VanillaSprites.EventSocialSeasonsIcon;
    }

    /// <summary>The save keeps badges in three places. The badge is owned if any of them has it.</summary>
    private static bool Owns(SocialSeasonBadgeType type, int season) =>
        type.IsSequentialBadge()
            ? OwnsTier(type, season)
            : OwnsChampion(type, season) || OwnsLegacy(type, season);

    /// <summary>A tier badge: the save keeps only the best tier of each season, as a name.</summary>
    private static bool OwnsTier(SocialSeasonBadgeType type, int season)
    {
        var best = Profile.Data.socialSeasonBadgesSequential;
        if (best == null || !best.TryGetValue(season, out var name)) return false;
        return Enum.TryParse<SocialSeasonBadgeType>(name, out var bestType) && bestType >= type;
    }

    /// <summary>A champion badge: the save keeps the season numbers in their own set.</summary>
    private static bool OwnsChampion(SocialSeasonBadgeType type, int season)
    {
        var seasons = Profile.Data.championSocialSeasons;
        return type == SocialSeasonBadgeType.SeasonChampion && seasons != null && seasons.Contains(season);
    }

    /// <summary>
    /// The old badge map: a key holds the badge name and the season number. A save that the game moved to the
    /// new format can have no map.
    /// </summary>
    private static bool OwnsLegacy(SocialSeasonBadgeType type, int season)
    {
        var earned = Profile.Data.badgesEarned;
        if (earned == null) return false;

        var typeText = type.ToString();
        var seasonText = season.ToString();
        foreach (var key in earned.Keys)
        {
            if (key.Contains(typeText) && key.Contains(seasonText)) return true;
        }
        return false;
    }

    private static IEnumerable<Entry> Perks()
    {
        foreach (var perk in GameData.Instance.perkData.perkDatas)
        {
            var id = perk.Key;
            var model = perk.Value.model;
            yield return new ToggleEntry($"{Text.Of(model.title)} Perk",
                model.icon?.AssetGUID ?? VanillaSprites.EventSocialSeasonsIcon,
                () => Profile.Data.profilePerkData?.unlockedPerks?.Contains(id) ?? false,
                on =>
                {
                    var unlocked = PerkSave().unlockedPerks;
                    if (on) unlocked.Add(id);
                    else unlocked.Remove(id);
                },
                $"perk_{id}");
        }
    }

    /// <summary>
    /// The perk record of the profile. The game makes it only when the player joins a perk event, so the mod
    /// makes an empty record and empty sets when they are missing.
    /// </summary>
    private static ProfilePerkData PerkSave()
    {
        var data = Profile.Data;
        var perks = data.profilePerkData ??= new ProfilePerkData();
        perks.unlockedPerks ??= new StringSet();
        perks.activePerks ??= new StringSet();
        return perks;
    }
}
