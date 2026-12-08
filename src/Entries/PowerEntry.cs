using System.Collections.Generic;
using System.Text.Json.Nodes;
using BloonBook.Core;
using BloonBook.Game;
using Il2CppAssets.Scripts.Models.Powers;
using Il2CppAssets.Scripts.Models.Profile;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Entries;

/// <summary>
/// The count of one power. A Powers Pro power also has an upgrade tier, and it is locked until tier 1.
/// In a file the value is { "count": 10, "pro_tier": 3 }. A plain number sets only the count.
/// </summary>
public sealed class PowerEntry : NumberEntry
{
    public const int MaxProTier = 3;

    private readonly PowerModel _power;

    public PowerEntry(PowerModel power) : base(Text.Of(power.name), power.icon.AssetGUID,
        () => Profile.Player.GetPowerData(power.PowerId)?.Quantity ?? 0,
        count => SetCount(power, count), id: power.name,
        help: power.IsPowerPro
            ? "Object: count, and pro_tier from 0 to 3. A number sets only the count."
            : "The count. An object with count also works.")
    {
        _power = power;
        if (power.IsPowerPro) Lockable(() => ProTier == 0, () => ProTier = 1);
    }

    public override string Kind => _power.IsPowerPro ? "power_pro" : "power";

    private static void SetCount(PowerModel power, long count)
    {
        var data = Profile.Player.GetPowerData(power.PowerId);
        if (data != null && Profile.Player.IsPowerAvailable(power)) data.Quantity = (int) count;
        else Profile.Player.AddPower(power.PowerId, (int) count);
    }

    private int ProTier
    {
        get => Profile.Data.powersProSaveData.dataByPower.TryGetValue(_power.PowerId, out var save) && save != null
            ? save.unlockedTier.ValueInt
            : 0;
        set
        {
            var map = Profile.Data.powersProSaveData.dataByPower;
            if (value <= 0)
            {
                map.Remove(_power.PowerId);
                return;
            }
            if (!map.TryGetValue(_power.PowerId, out var save) || save == null)
            {
                save = new PowersProPowerSaveData();
                map[_power.PowerId] = save;
            }
            save.unlockedTier = Profile.Write(save.unlockedTier, System.Math.Min(value, MaxProTier));
        }
    }

    public override string ValueText() =>
        _power.IsPowerPro ? $"{base.ValueText()}, pro tier {ProTier}" : base.ValueText();

    public override IEnumerable<EntryAction> Actions()
    {
        if (_power.IsPowerPro && ProTier < MaxProTier)
        {
            yield return new EntryAction("Max pro tier", () => ProTier = MaxProTier);
        }
    }

    protected override JsonNode? ExportValue()
    {
        var result = new JsonObject { ["count"] = Value };
        if (_power.IsPowerPro) result["pro_tier"] = ProTier;
        return result;
    }

    protected override void ImportValue(JsonNode? value)
    {
        if (value is not JsonObject data)
        {
            Value = JsonRead.Number(value);
            return;
        }

        if (data.TryGetPropertyValue("count", out var count)) Value = JsonRead.Number(count);
        if (_power.IsPowerPro && data.TryGetPropertyValue("pro_tier", out var tier)) ProTier = JsonRead.Int(tier);
    }
}
