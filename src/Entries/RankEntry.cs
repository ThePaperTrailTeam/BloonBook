using System;
using System.Globalization;
using System.Text.Json.Nodes;
using BloonBook.Core;
using BloonBook.Game;
using BloonBook.Ui;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Entries;

/// <summary>
/// The player rank as one number. A number above the maximum rank becomes a veteran rank.
/// </summary>
public sealed class RankEntry : Entry
{
    public RankEntry() : base("Rank", BTD_Mod_Helper.Api.Enums.VanillaSprites.PlayerXPIcon) { }

    public override string Kind => "number";

    public override string Help => "The total rank. A value above the maximum rank sets the veteran rank.";

    private static int MaxRank => GameData.Instance.rankInfo.GetMaxRank();

    public int Total
    {
        get => RankMath.Join(Profile.Data.rank.ValueInt, Profile.Data.veteranRank.ValueInt, MaxRank);
        set
        {
            var data = Profile.Data;
            var info = GameData.Instance.rankInfo;
            var ranks = RankMath.Split(value, MaxRank);

            data.rank.Value = ranks.Rank;
            data.veteranRank.Value = ranks.VeteranRank;
            data.xp.Value = info.GetRankInfo(ranks.Rank - 1).totalXpNeeded;
            data.veteranXp.Value = (long) Math.Max(ranks.VeteranRank - 1, 0) * info.xpNeededPerVeteranRank;
            if (ranks.VeteranRank > 0) data.seenVeteranRankInfo = true;
        }
    }

    public override string ValueText()
    {
        var data = Profile.Data;
        var text = data.rank.ValueInt.ToString(CultureInfo.InvariantCulture);
        return data.veteranRank.ValueInt > 0 ? $"{text} (veteran {data.veteranRank.ValueInt})" : text;
    }

    public override void Edit(Action changed)
    {
        Prompts.AskNumber($"Rank (veteran after {MaxRank})", Total, value =>
        {
            Total = (int) Math.Clamp(value, 1, int.MaxValue);
            changed();
        });
    }

    public override void Reset() => Total = 1;

    protected override JsonNode? ExportValue() => JsonValue.Create(Total);

    protected override void ImportValue(JsonNode? value) => Total = Math.Max(JsonRead.Int(value), 1);
}
