using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BloonBook.Game;
using Il2CppAssets.Scripts.Models.Profile;

namespace BloonBook.Entries;

/// <summary>
/// The stats of one Legends mode, for example Rogue or Frontier. The public profile shows them.
/// The keys of the basic stats start with "basicStats.".
/// </summary>
public sealed class LegendsStatsEntry : StatBlockEntry
{
    private const string BasicPrefix = "basicStats.";

    private static readonly PropertyInfo[] LegendProperties = KonfuzeProperties(typeof(LegendsStats));

    // gameID is an id, not a stat.
    private static readonly PropertyInfo[] BasicProperties = KonfuzeProperties(typeof(BasicStats), "gameID");

    private readonly string _legend;

    public LegendsStatsEntry(string legend, string icon) : base($"{legend} Stats", icon, legend.ToLowerInvariant())
    {
        _legend = legend;
    }

    private LegendsStats? Find()
    {
        var analytics = Profile.Data.analyticsKonFuze;
        if (analytics.legendsStatsByName != null && analytics.legendsStatsByName.TryGetValue(_legend, out var stats))
        {
            return stats;
        }
        return analytics.GetLegendsStatsByName(_legend);
    }

    protected override IEnumerable<StatField> Fields()
    {
        foreach (var property in LegendProperties)
        {
            yield return new StatField(property.Name, () => ReadProperty(Find(), property),
                value => { if (Find() is { } stats) WriteProperty(stats, property, value); });
        }

        foreach (var property in BasicProperties)
        {
            yield return new StatField(BasicPrefix + property.Name, () => ReadProperty(Find()?.basicStats, property),
                value =>
                {
                    if (Find() is not { } stats) return;
                    stats.basicStats ??= new BasicStats();
                    WriteProperty(stats.basicStats, property, value);
                });
        }
    }

    public override string ValueText()
    {
        var stats = Find();
        var tiles = stats?.tilesCaptured?.ValueLong ?? 0;
        var pops = stats?.basicStats?.bloonsPopped?.ValueLong ?? 0;
        return $"{tiles.ToString("N0", CultureInfo.InvariantCulture)} tiles, {pops.ToString("N0", CultureInfo.InvariantCulture)} pops";
    }

    public override void Reset() => Profile.Data.analyticsKonFuze.legendsStatsByName?.Remove(_legend);
}
