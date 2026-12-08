using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppAssets.Scripts.Data.Legends;
using Il2CppAssets.Scripts.Unity.UI_New.Legends;
using BTD_Mod_Helper;

namespace BloonBook.Game;

/// <summary>
/// Reads and writes bananite. Bananite belongs to a Frontier Legends run save, and the profile does not hold it.
/// </summary>
internal static class Frontier
{
    public static long Bananite => (long) (FindSave()?.currency ?? 0);

    public static void SetBananite(long value)
    {
        var save = FindSave();
        if (save == null)
        {
            throw new InvalidOperationException(
                "No Frontier save is loaded. Open Frontier Legends one time, then set the bananite.");
        }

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

    /// <summary>The first run save that exists, in the order of <see cref="Candidates"/>.</summary>
    public static FrontierGameSaveData? FindSave() => Candidates().FirstOrDefault(save => save != null);

    /// <summary>
    /// The places that can hold a run save, best first: the save in the Frontier manager, the save that the
    /// profile marks as selected, and then each other save of the profile. The profile keeps a key for each
    /// save, but a key has no value before the game loads that save.
    /// </summary>
    private static IEnumerable<FrontierGameSaveData?> Candidates()
    {
        yield return ManagerSave();

        var legends = Profile.Data.legendsData;
        var saves = legends?.frontierSaves;
        if (saves == null) yield break;

        var selected = legends!.selectedFrontierSave;
        if (selected != null && saves.TryGetValue(selected, out var chosen)) yield return chosen;
        foreach (var save in saves.Values) yield return save;
    }

    /// <summary>
    /// The manager throws when Frontier Legends is not set up yet, for example just after the profile loads.
    /// That is an expected state, so the mod returns null and writes no log.
    /// </summary>
    private static FrontierGameSaveData? ManagerSave()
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
}
