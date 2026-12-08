using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Profile;

namespace BloonBook.Game;

/// <summary>
/// Gives the player a tower. Some towers come from an unlock quest. If that quest stays open, the game shows it
/// again after the unlock, so the mod also closes the quest.
/// </summary>
internal static class TowerUnlock
{
    public static void Unlock(string towerId)
    {
        var game = Il2CppAssets.Scripts.Unity.Game.instance;
        // Close the unlock goal first. Then the profile gets the tower.
        game.towerGoalUnlockManager.CompleteGoalForTower(towerId);
        Profile.Data.UnlockTower(towerId);

        foreach (var quest in game.questTrackerManager.QuestData.TowerUnlockQuestsContainer.items.ToList())
        {
            if (quest.towerId != towerId) continue;
            var save = Profile.Player.GetQuestSaveData(quest.unlockQuestId);
            Close(save);
            Profile.Player.SetQuestSaveData(save);
        }
    }

    /// <summary>Marks the quest, its parts, and all their tasks as done, seen, and paid out.</summary>
    private static void Close(QuestSaveData quest)
    {
        quest.hasSeenQuest = quest.hasSeenQuestCompleteDialogue = quest.hasCollectedRewards = true;
        CloseTasks(quest.tasksSaveData);

        foreach (var part in quest.questPartSaveData)
        {
            part.completed = part.hasSeenQuestPart = true;
            part.hasSeenQuestCompleteDialogue = part.hasCollectedRewards = true;
            CloseTasks(part.tasksSaveData);
        }
    }

    private static void CloseTasks(Il2CppSystem.Collections.Generic.List<QuestTaskSaveData> tasks)
    {
        foreach (var task in tasks) task.completed = task.hasCollectedRewards = true;
    }
}
