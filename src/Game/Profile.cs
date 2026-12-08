using Il2CppAssets.Scripts.Models.Profile;
using Il2CppAssets.Scripts.Unity;
using Il2CppAssets.Scripts.Unity.Player;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Game;

/// <summary>
/// Gives access to the profile of the current player, and saves it.
/// </summary>
internal static class Profile
{
    public static Btd6Player Player => Il2CppAssets.Scripts.Unity.Game.Player;

    public static ProfileModel Data => Player.Data;

    /// <summary>The player is loaded. Before the profile loads, the menus cannot show values.</summary>
    public static bool IsLoaded => Il2CppAssets.Scripts.Unity.Game.instance != null && Player?.Data != null;

    /// <summary>Tells the game to write the profile to disk and to sync it.</summary>
    public static void Save()
    {
        var game = Il2CppAssets.Scripts.Unity.Game.instance;
        game.playerService.MarkDirty();
        Player.IsPendingSync = true;
        Player.IsPendingSave = true;
        game.playerService.FlushSaveAndSync();
        Player.SaveAndSync();
    }

    public static long Read(KonFuze? value) => value?.ValueLong ?? 0;

    /// <summary>Writes into a value that can be null. Makes a new value if it is null.</summary>
    public static KonFuze Write(KonFuze? target, long value)
    {
        if (target == null) return new KonFuze_NoShuffle(value);
        target.Value = value;
        return target;
    }

    public static long ReadKey<TKey, TValue>(Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue>? map, TKey key)
        where TKey : notnull where TValue : KonFuze
    {
        return map != null && map.TryGetValue(key, out var value) ? Read(value) : 0;
    }

    /// <summary>
    /// Writes a value into a map. With removeWhenZero, a value of 0 or less removes the key,
    /// because the game shows only the keys that a player has.
    /// </summary>
    public static void WriteKey<TKey, TValue>(Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue> map, TKey key,
        long value, bool removeWhenZero = false) where TKey : notnull where TValue : KonFuze
    {
        if (removeWhenZero && value <= 0)
        {
            map.Remove(key);
            return;
        }

        if (map.TryGetValue(key, out var existing) && existing != null)
        {
            existing.Value = value;
            return;
        }

        // The maps of the game hold KonFuze or KonFuze_NoShuffle. A KonFuze_NoShuffle fits both.
        map[key] = (TValue) (object) new KonFuze_NoShuffle(value);
    }
}
