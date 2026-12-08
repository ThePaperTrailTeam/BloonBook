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

namespace BloonBook.Catalog;

/// <summary>
/// The social season badges of each season, and the profile perks.
/// </summary>
internal static class SocialSeasonCategory
{
    public const string Name = "Social Season";

    public static IEnumerable<Entry> Build()
    {
        // The tier and champion badges have the season number -1, because each season has them.
        // The ultimate badges have a season number. The highest season number gives the number of seasons.
        var badges = GameData.Instance.socialSeasonBadges.badgeDatas;
        var seasons = 0;
        foreach (var badge in badges) seasons = Math.Max(seasons, badge.seasonNumber);

        for (var season = 1; season <= seasons; season++)
        {
            foreach (var badge in badges)
            {
                if (badge.seasonNumber == season || badge.seasonNumber < 0) yield return Badge(badge.badgeType, season);
            }
        }

        foreach (var perk in GameData.Instance.perkData.perkDatas)
        {
            var id = perk.Key;
            var model = perk.Value.model;
            yield return new ToggleEntry($"{Text.Of(model.title)} Perk",
                model.icon?.AssetGUID ?? VanillaSprites.EventSocialSeasonsIcon,
                () => Profile.Data.profilePerkData?.unlockedPerks?.Contains(id) ?? false,
                on =>
                {
                    // The game makes the perk data in a perks event. A player who did not play one has no perk data.
                    var data = Profile.Data;
                    data.profilePerkData ??= new ProfilePerkData();
                    data.profilePerkData.unlockedPerks ??= new Il2CppSystem.Collections.Generic.HashSet<string>();
                    data.profilePerkData.activePerks ??= new Il2CppSystem.Collections.Generic.HashSet<string>();

                    if (on) data.profilePerkData.unlockedPerks.Add(id);
                    else data.profilePerkData.unlockedPerks.Remove(id);
                }, $"perk_{id}");
        }
    }

    /// <summary>
    /// A badge. The game adds a badge with its own method, so the mod does not need the save format.
    /// The game cannot remove a badge, so a badge is locked until the player has it.
    /// </summary>
    private static Entry Badge(SocialSeasonBadgeType type, int season)
    {
        var name = type.ToString().Replace("Season", "");
        var sprite = type switch
        {
            SocialSeasonBadgeType.SeasonChampion => VanillaSprites.SocialSeasonsChampionMedal,
            SocialSeasonBadgeType.SeasonUltimate => VanillaSprites.EventSocialSeasonsIcon,
            _ => VanillaSprites.ByName.TryGetValue($"SocialSeasons{name}Medal", out var guid)
                ? guid
                : VanillaSprites.EventSocialSeasonsIcon
        };

        void Add() => Profile.Player.AddSocialSeasonBadge(type, season, LootFrom.unknown);

        return new ToggleEntry($"Season {season} {name} Badge", sprite,
                () => HasBadge(type, season),
                on =>
                {
                    if (on && !HasBadge(type, season)) Add();
                },
                $"season_{season}_{name.ToLowerInvariant()}",
                "Locked until the player has the badge. The game cannot remove a badge.")
            .Lockable(() => !HasBadge(type, season), Add);
    }

    private static bool HasBadge(SocialSeasonBadgeType type, int season)
    {
        var data = Profile.Data;

        // The tier badges are sequential. The game keeps the highest tier of each season.
        if (type.IsSequentialBadge())
        {
            return data.socialSeasonBadgesSequential != null &&
                   data.socialSeasonBadgesSequential.TryGetValue(season, out var highest) &&
                   Enum.TryParse<SocialSeasonBadgeType>(highest, out var highestType) && highestType >= type;
        }

        // The game keeps the seasons of the champion badges in championSocialSeasons.
        if (type == SocialSeasonBadgeType.SeasonChampion && data.championSocialSeasons != null &&
            data.championSocialSeasons.Contains(season)) return true;

        // An old save has the other badges as keys in badgesEarned. A migrated save can have no badgesEarned.
        if (data.badgesEarned == null) return false;
        foreach (var key in data.badgesEarned.Keys)
        {
            if (key.Contains(type.ToString()) && key.Contains(season.ToString())) return true;
        }
        return false;
    }
}
