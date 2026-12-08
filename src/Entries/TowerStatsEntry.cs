using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BloonBook.Game;
using BTD_Mod_Helper;
using Il2CppAssets.Scripts.Models.Profile;

namespace BloonBook.Entries;

/// <summary>
/// The profile stats of one tower or hero, for example its pops and its wins.
/// A tower that the player gave a name has a second copy of the stats. The mod sets both copies.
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

    private NamedMonkeyStats? Find() =>
        Basic.towerSpecificStats.TryGetValue(_towerId, out var stats) ? stats : null;

    /// <summary>The stats of the tower, and the stats of each named copy of it.</summary>
    private List<NamedMonkeyStats> Targets()
    {
        var stats = Find();
        if (stats == null)
        {
            stats = new NamedMonkeyStats(_towerId) { baseTower = _towerId };
            Basic.towerSpecificStats[_towerId] = stats;
        }

        var targets = new List<NamedMonkeyStats> { stats };
        foreach (var named in Basic.namedMonkeyStats.Values)
        {
            if (named.baseTower == _towerId) targets.Add(named);
        }
        return targets;
    }

    protected override IEnumerable<StatField> Fields() => Properties.Select(property => new StatField(property.Name,
        () => ReadProperty(Find(), property),
        value =>
        {
            var targets = Targets();
            foreach (var stats in targets) WriteProperty(stats, property, value);
            if (targets.Count > 1)
            {
                ModHelper.Msg<BloonBookMod>($"Set {property.Name} of {_towerId} and of {targets.Count - 1} named copies.");
            }
        }));

    public override string ValueText()
    {
        var pops = Find()?.totalPopCount?.ValueLong ?? 0;
        return $"{pops.ToString("N0", CultureInfo.InvariantCulture)} pops";
    }

    public override void Reset() => Basic.towerSpecificStats.Remove(_towerId);
}
