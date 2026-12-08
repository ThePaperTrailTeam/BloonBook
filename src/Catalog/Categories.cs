namespace BloonBook.Catalog;

/// <summary>
/// Adds each category to the book. The order here is the order in the menu and in a file.
/// </summary>
internal static class Categories
{
    public static void AddAll()
    {
        Book.Add(GeneralCategory.Name, GeneralCategory.Build);
        Book.Add(StatsCategory.Name, StatsCategory.Build);
        Book.Add(HeroesCategory.Name, HeroesCategory.Build);
        Book.Add(SkinsCategory.Name, SkinsCategory.Build);
        Book.Add(TrophyStoreCategory.Name, TrophyStoreCategory.Build);
        Book.Add(BannersCategory.Name, BannersCategory.Build);
        Book.Add(AchievementsCategory.Name, AchievementsCategory.Build);
        Book.Add(ArtifactsCategory.Name, ArtifactsCategory.Build);
        Book.Add(DlcCategory.Name, DlcCategory.Build);
        Book.Add(SocialSeasonCategory.Name, SocialSeasonCategory.Build);
        Book.Add(OnlineModesCategory.Name, OnlineModesCategory.Build);
        Book.Add(MapsCategory.Name, MapsCategory.Build);
        Book.Add(CoopMapsCategory.Name, CoopMapsCategory.Build);
        Book.Add(TowersCategory.Name, TowersCategory.Build);
        Book.Add(InstasCategory.Name, InstasCategory.Build);
        Book.Add(PowersCategory.Name, PowersCategory.Build);
        Book.Add(TowersPlacedCategory.Name, TowersPlacedCategory.Build);
        Book.Add(TowerStatsCategory.Name, TowerStatsCategory.Build);
        Book.Add(LegendsStatsCategory.Name, LegendsStatsCategory.Build);
    }
}
