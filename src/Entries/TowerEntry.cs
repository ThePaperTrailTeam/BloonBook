using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using BloonBook.Core;
using BloonBook.Game;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.TowerSets;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Entries;

/// <summary>
/// The XP and the upgrades of one tower. The tower is locked until the player unlocks it.
/// In a file the value is { "xp": 1000, "upgrades": ["upgrade id", ...] }. A plain number sets only the XP.
/// </summary>
public sealed class TowerEntry : NumberEntry
{
    private readonly string _towerId;

    public TowerEntry(TowerDetailsModel tower) : base(Text.Of(tower.towerId), tower.GetTower().portrait.GetGUID(),
        () => Profile.ReadKey(Profile.Data.towerXp, tower.towerId),
        v => Profile.WriteKey(Profile.Data.towerXp, tower.towerId, v),
        id: tower.towerId,
        help: "Object: xp, and the list of owned upgrade ids. A number sets only the XP.")
    {
        _towerId = tower.towerId;
        Lockable(() => !Profile.Data.unlockedTowers.Contains(_towerId), () => TowerUnlock.Unlock(_towerId));
    }

    public override string Kind => "tower";

    /// <summary>Each upgrade of the three paths and the paragon, if the tower has one.</summary>
    private IEnumerable<string> AllUpgrades
    {
        get
        {
            var model = Il2CppAssets.Scripts.Unity.Game.instance.model;
            var upgrades = model.GetTower(_towerId, pathOneTier: 5).appliedUpgrades
                .Concat(model.GetTower(_towerId, pathTwoTier: 5).appliedUpgrades)
                .Concat(model.GetTower(_towerId, pathThreeTier: 5).appliedUpgrades)
                .Distinct();
            var paragon = model.GetParagonUpgrade(_towerId);
            return paragon != null ? upgrades.Append(paragon.name) : upgrades;
        }
    }

    private int OwnedCount => AllUpgrades.Count(u => Profile.Player.HasUpgrade(u));

    public override string ValueText() => $"{base.ValueText()} XP, {OwnedCount} of {AllUpgrades.Count()} upgrades";

    public override IEnumerable<EntryAction> Actions()
    {
        if (OwnedCount < AllUpgrades.Count())
        {
            yield return new EntryAction("All upgrades", () =>
            {
                foreach (var upgrade in AllUpgrades) Profile.Data.acquiredUpgrades.Add(upgrade);
            });
        }
    }

    protected override JsonNode? ExportValue()
    {
        var owned = new JsonArray();
        foreach (var upgrade in AllUpgrades.Where(u => Profile.Player.HasUpgrade(u))) owned.Add(upgrade);
        return new JsonObject { ["xp"] = Value, ["upgrades"] = owned };
    }

    protected override void ImportValue(JsonNode? value)
    {
        if (value is not JsonObject data)
        {
            Value = JsonRead.Number(value);
            return;
        }

        if (data.TryGetPropertyValue("xp", out var xp)) Value = JsonRead.Number(xp);
        if (data["upgrades"] is not JsonArray upgrades) return;

        var wanted = upgrades.Select(n => n?.GetValue<string>()).Where(n => n != null).ToHashSet();
        foreach (var upgrade in AllUpgrades)
        {
            if (wanted.Contains(upgrade)) Profile.Data.acquiredUpgrades.Add(upgrade);
            else Profile.Data.acquiredUpgrades.Remove(upgrade);
        }
    }
}
