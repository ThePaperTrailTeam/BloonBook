using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>The profile banner. The profile banners and the team banners are in one list.</summary>
internal static class BannersCategory
{
    public const string Name = "Banners";

    public static IEnumerable<Entry> Build()
    {
        var data = GameData.Instance;
        var choices = new List<Choice>();

        foreach (var banner in data.profileBanners.profileBanners)
        {
            var item = data.trophyStoreItems.GetStoreItem(banner.trophyStoreId);
            choices.Add(new Choice(banner.id, item?.GetLocalizedShortName() ?? "Default"));
        }

        foreach (var banner in data.teamsData.teamBanners.profileBanners)
        {
            var item = data.teamsData.teamsStoreItems.GetStoreItem(banner.trophyStoreId);
            if (item != null) choices.Add(new Choice(banner.id, $"{item.GetLocalizedShortName()} (team)"));
        }

        var defaultBanner = data.profileBanners.defaultBanner.id;
        yield return new ChoiceEntry("Profile Banner", VanillaSprites.TrophyIcon, choices,
            () => Profile.Data.profileBanner, id => Profile.Data.profileBanner = id, defaultBanner, "profile_banner");
    }
}
