using System;
using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Data.Feats;

namespace BloonBook.Catalog;

/// <summary>The achievements and the Legends feats. A claimed achievement also has its full progress.</summary>
internal static class AchievementsCategory
{
    public const string Name = "Achievements";

    public static IEnumerable<Entry> Build()
    {
        foreach (var achievement in GameData.Instance.achievements.achievements)
        {
            var id = achievement.achievementId;
            var goal = achievement.achievementGoal;
            yield return new ToggleEntry(Text.Of(achievement.name), achievement.achievementIcon.AssetGUID,
                () => Profile.Data.achievementsClaimed.Contains(id), on => SetAchievement(id, goal, on), $"achievement_{id}");
        }

        foreach (var legend in Enum.GetValues<LegendType>())
        {
            foreach (var feat in GameData.Instance.GetLegendsFeatsData(legend).featDatas)
            {
                var id = feat.featId;
                var goal = feat.goal;
                yield return new ToggleEntry(Text.Of(feat.name), feat.icon.AssetGUID,
                    () => Profile.Data.legendsData.featsClaimed.Contains(id), on => SetFeat(id, goal, on), $"feat_{id}");
            }
        }
    }

    private static void SetAchievement(int id, int goal, bool claimed)
    {
        var data = Profile.Data;
        if (claimed) data.achievementsClaimed.Add(id);
        else data.achievementsClaimed.Remove(id);
        data.achievementsProgress[id] = claimed ? goal : 0;

        // The game also keeps the active achievements in memory.
        Il2CppAssets.Scripts.Unity.Game.instance.achievementManager.TryGetActiveAchievement(id, out var active);
        if (active == null) return;
        active.claimed = claimed;
        active.currentProgress = claimed ? active.Goal : 0;
    }

    private static void SetFeat(int id, int goal, bool claimed)
    {
        var legends = Profile.Data.legendsData;
        if (claimed)
        {
            legends.featsClaimed.Add(id);
            legends.featsProgress[id] = goal;
        }
        else
        {
            legends.featsClaimed.Remove(id);
            legends.featsProgress.Remove(id);
        }

        var active = GameData.Instance.rogueData.featsData.GetActiveFeat(id);
        if (active == null) return;
        active.claimed = claimed;
        active.currentProgress = claimed ? active.Goal : 0;
    }
}
