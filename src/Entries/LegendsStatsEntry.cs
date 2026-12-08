using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BloonBook.Game;
using Il2CppAssets.Scripts.Models.Profile;

namespace BloonBook.Entries;

/// <summary>
/// The stats of one Legends mode, Rogue or Frontier, as the public profile shows them. A Legends record also
/// holds a set of basic stats. Those keys get the prefix "basicStats." in a book file.
/// </summary>
public sealed class LegendsStatsEntry : StatBlockEntry
{
    private const string BasicPrefix = "basicStats.";

    private static readonly PropertyInfo[] OwnStats = KonfuzeProperties(typeof(LegendsStats));

    /// <summary>The basic stats, without gameID, because gameID names a game and does not count anything.</summary>
    private static readonly PropertyInfo[] BasicStatsOf = KonfuzeProperties(typeof(BasicStats), "gameID");

    private readonly string _legend;

    public LegendsStatsEntry(string legend, string icon) : base($"{legend} Stats", icon, legend.ToLowerInvariant())
    {
        _legend = legend;
    }

    /// <summary>The record in the save map. If the map has none, the game lookup can still give one.</summary>
    private LegendsStats? Record()
    {
        var analytics = Profile.Data.analyticsKonFuze;
        LegendsStats? stored = null;
        var found = analytics.legendsStatsByName?.TryGetValue(_legend, out stored) ?? false;
        return found ? stored : analytics.GetLegendsStatsByName(_legend);
    }

    protected override IEnumerable<StatField> Fields()
    {
        var own = OwnStats.Select(property => new StatField(property.Name,
            () => ReadProperty(Record(), property),
            value => { if (Record() is { } record) WriteProperty(record, property, value); }));

        var basic = BasicStatsOf.Select(property => new StatField(BasicPrefix + property.Name,
            () => ReadProperty(Record()?.basicStats, property),
            value =>
            {
                if (Record() is not { } record) return;
                WriteProperty(record.basicStats ??= new BasicStats(), property, value);
            }));

        return own.Concat(basic);
    }

    public override string ValueText()
    {
        var record = Record();
        var tiles = (record?.tilesCaptured?.ValueLong ?? 0).ToString("N0", CultureInfo.InvariantCulture);
        var pops = (record?.basicStats?.bloonsPopped?.ValueLong ?? 0).ToString("N0", CultureInfo.InvariantCulture);
        return $"{tiles} tiles, {pops} pops";
    }

    public override void Reset() => Profile.Data.analyticsKonFuze.legendsStatsByName?.Remove(_legend);
}
