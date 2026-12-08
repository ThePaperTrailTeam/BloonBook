using System.Linq;
using BTD_Mod_Helper.Extensions;

namespace BloonBook.Game;

/// <summary>
/// Unlocks a tower. The game also has an unlock quest for some towers, so the mod marks that quest as done.
/// Without this, the game shows the quest again.
/// </summary>
internal static class TowerUnlock
{
    public static void Unlock(string towerId)
    {
        var game = Il2CppAssets.Scripts.Unity.Game.instance;
        game.towerGoalUnlockManager.CompleteGoalForTower(towerId);
        Profile.Data.UnlockTower(towerId);

        var quests = game.questTrackerManager.QuestData.TowerUnlockQuestsContainer.items.ToList()
            .Where(quest => quest.towerId == towerId);
        foreach (var quest in quests)
        {
            var save = Profile.Player.GetQuestSaveData(quest.unlockQuestId);
            save.hasSeenQuest = true;
            save.hasSeenQuestCompleteDialogue = true;
            save.hasCollectedRewards = true;

            foreach (var part in save.questPartSaveData)
            {
                part.hasSeenQuestPart = true;
                part.hasSeenQuestCompleteDialogue = true;
                part.hasCollectedRewards = true;
                part.completed = true;
                foreach (var task in part.tasksSaveData)
                {
                    task.hasCollectedRewards = true;
                    task.completed = true;
                }
            }

            foreach (var task in save.tasksSaveData)
            {
                task.hasCollectedRewards = true;
                task.completed = true;
            }

            Profile.Player.SetQuestSaveData(save);
        }
    }
}
