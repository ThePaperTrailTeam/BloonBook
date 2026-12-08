using System.Collections.Generic;
using BloonBook.Entries;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>The medals of each standard map in co-op.</summary>
internal static class CoopMapsCategory
{
    public const string Name = "Co-Op Maps";

    public static IEnumerable<Entry> Build()
    {
        foreach (var details in GameData.Instance.mapSet.StandardMaps.ToIl2CppList())
        {
            yield return new MapEntry(details, coop: true);
        }
    }
}
