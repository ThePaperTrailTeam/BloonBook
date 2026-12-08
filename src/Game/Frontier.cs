using System;
using Il2CppAssets.Scripts.Data.Legends;
using Il2CppAssets.Scripts.Unity.UI_New.Legends;
using BTD_Mod_Helper;

namespace BloonBook.Game;

/// <summary>
/// Finds the Frontier Legends save. The bananite currency is in this save, not in the profile.
/// </summary>
internal static class Frontier
{
    /// <summary>
    /// The save that the game has loaded. The game throws before it sets up Frontier Legends,
    /// for example at profile load. This is normal, so the mod does not log it.
    /// </summary>
    private static FrontierGameSaveData? TryGetLoadedSave()
    {
        try
        {
            return FrontierLegendsManager.FrontierSaveData;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// The loaded save. If no save is loaded, the selected save of the profile, then any loaded save of the profile.
    /// The profile has a key for each save, but the value is null until the game loads the save.
    /// </summary>
    public static FrontierGameSaveData? FindSave()
    {
        var loaded = TryGetLoadedSave();
        if (loaded != null) return loaded;

        var legends = Profile.Data.legendsData;
        if (legends?.frontierSaves == null) return null;
        if (legends.selectedFrontierSave != null &&
            legends.frontierSaves.TryGetValue(legends.selectedFrontierSave, out var selected) && selected != null)
        {
            return selected;
        }

        foreach (var save in legends.frontierSaves.Values)
        {
            if (save != null) return save;
        }
        return null;
    }

    public static long Bananite => (long) (FindSave()?.currency ?? 0);

    public static void SetBananite(long value)
    {
        var save = FindSave() ??
                   throw new InvalidOperationException("No Frontier save is loaded. Open Frontier Legends one time, then set the bananite.");
        save.currency = value;
        try
        {
            FrontierLegendsManager.SaveGame();
        }
        catch (Exception e)
        {
            ModHelper.Warning<BloonBookMod>($"Cannot save the Frontier save: {e.Message}");
        }
    }
}
