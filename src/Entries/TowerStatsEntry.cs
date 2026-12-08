using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BloonBook.Game;
using BTD_Mod_Helper;
using Il2CppAssets.Scripts.Models.Profile;

namespace BloonBook.Entries;

/// <summary>
/// The career stats of one tower or hero, for example pops and wins. When the player names a placed tower, the
/// game keeps a separate stat record for that name. A write goes to the main record and to each named record.
/// </summary>
public sealed class TowerStatsEntry : StatBlockEntry
{
    private static readonly PropertyInfo[] Properties = KonfuzeProperties(typeof(NamedMonkeyStats));

    private readonly string _towerId;

    public TowerStatsEntry(string label, string icon, string towerId) : base(label, icon, towerId)
    {
        _towerId = towerId;
    }

    private static BasicStats Basic => Profile.Data.analyticsKonFuze.basicStats;

    /// <summary>The main record, or null if the player never used the tower.</summary>
    private NamedMonkeyStats? Main() =>
        Basic.towerSpecificStats.TryGetValue(_towerId, out var stats) ? stats : null;

    /// <summary>The main record. A write needs one, so the mod makes it when it is missing.</summary>
    private NamedMonkeyStats MainForWrite()
    {
        if (Main() is { } existing) return existing;
        var made = new NamedMonkeyStats(_towerId) { baseTower = _towerId };
        Basic.towerSpecificStats[_towerId] = made;
        return made;
    }

    /// <summary>The records of the named towers that have this tower as their base.</summary>
    private IEnumerable<NamedMonkeyStats> NamedCopies()
    {
        foreach (var named in Basic.namedMonkeyStats.Values)
        {
            if (named.baseTower == _towerId) yield return named;
        }
    }

    private void WriteAll(PropertyInfo property, long value)
    {
        WriteProperty(MainForWrite(), property, value);
        var copies = 0;
        foreach (var named in NamedCopies())
        {
            WriteProperty(named, property, value);
            copies++;
        }
        if (copies > 0) ModHelper.Msg<BloonBookMod>($"Set {property.Name} of {_towerId} and of {copies} named copies.");
    }

    protected override IEnumerable<StatField> Fields() => Properties.Select(property =>
        new StatField(property.Name, () => ReadProperty(Main(), property), value => WriteAll(property, value)));

    public override string ValueText()
    {
        var pops = Main()?.totalPopCount?.ValueLong ?? 0;
        return $"{pops.ToString("N0", CultureInfo.InvariantCulture)} pops";
    }

    public override void Reset() => Basic.towerSpecificStats.Remove(_towerId);
}
