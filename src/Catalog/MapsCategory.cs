using System.Collections.Generic;
using BloonBook.Entries;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>The medals of each standard map in single player.</summary>
internal static class MapsCategory
{
    public const string Name = "Maps";

    public static IEnumerable<Entry> Build()
    {
        foreach (var details in GameData.Instance.mapSet.StandardMaps.ToIl2CppList())
        {
            yield return new MapEntry(details, coop: false);
        }
    }
}
