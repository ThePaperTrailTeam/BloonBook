using System;
using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Data.Feats;

namespace BloonBook.Catalog;

/// <summary>
/// The achievements and the Legends feats. Each one is a toggle: on means claimed with a full progress bar.
/// </summary>
internal static class AchievementsCategory
{
    public const string Name = "Achievements";

    public static IEnumerable<Entry> Build()
    {
        var data = GameData.Instance;

        foreach (var model in data.achievements.achievements)
        {
            var id = model.achievementId;
            var goal = model.achievementGoal;
            yield return Toggle(Text.Of(model.name), model.achievementIcon.AssetGUID, $"achievement_{id}",
                () => Profile.Data.achievementsClaimed.Contains(id),
                claimed => WriteAchievement(id, goal, claimed));
        }

        foreach (var legend in Enum.GetValues<LegendType>())
        {
            foreach (var model in data.GetLegendsFeatsData(legend).featDatas)
            {
                var id = model.featId;
                var goal = model.goal;
                yield return Toggle(Text.Of(model.name), model.icon.AssetGUID, $"feat_{id}",
                    () => Profile.Data.legendsData.featsClaimed.Contains(id),
                    claimed => WriteFeat(id, goal, claimed));
            }
        }
    }

    private static ToggleEntry Toggle(string label, string icon, string id, Func<bool> get, Action<bool> set) =>
        new(label, icon, get, set, id);

    /// <summary>
    /// The save keeps a claimed set and a progress map. The achievement manager keeps a live copy for the
    /// current session. Both copies must agree, or the game writes the old live state back to the save.
    /// </summary>
    private static void WriteAchievement(int id, int goal, bool claimed)
    {
        var save = Profile.Data;
        save.achievementsProgress[id] = claimed ? goal : 0;
        _ = claimed ? save.achievementsClaimed.Add(id) : save.achievementsClaimed.Remove(id);

        var manager = Il2CppAssets.Scripts.Unity.Game.instance.achievementManager;
        if (!manager.TryGetActiveAchievement(id, out var live) || live == null) return;
        live.currentProgress = claimed ? live.Goal : 0f;
        live.claimed = claimed;
    }

    /// <summary>
    /// A feat has the same two copies. An unclaimed feat has no progress key in the save.
    /// </summary>
    private static void WriteFeat(int id, int goal, bool claimed)
    {
        var save = Profile.Data.legendsData;
        if (claimed)
        {
            save.featsProgress[id] = goal;
            save.featsClaimed.Add(id);
        }
        else
        {
            save.featsProgress.Remove(id);
            save.featsClaimed.Remove(id);
        }

        var live = GameData.Instance.rogueData.featsData.GetActiveFeat(id);
        if (live is null) return;
        live.currentProgress = claimed ? live.Goal : 0;
        live.claimed = claimed;
    }
}
