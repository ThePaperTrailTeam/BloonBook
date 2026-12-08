using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;
using BloonBook.Core;
using BloonBook.Game;
using BloonBook.Ui;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.TowerSets;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppAssets.Scripts.Utils;
using Il2CppTMPro;
using UnityEngine;

namespace BloonBook.Entries;

/// <summary>
/// The insta monkeys of one tower. In a file the value is { "5-2-0": 3, ... } with one key for each tier set.
/// A file can have only some tier sets.
/// </summary>
public sealed class InstaEntry : Entry, IBulkNumber
{
    private readonly string _towerId;

    public InstaEntry(TowerDetailsModel tower) : base(Text.Of(tower.towerId), tower.GetTower().instaIcon.GetGUID(),
        tower.towerId)
    {
        _towerId = tower.towerId;
    }

    public override string Kind => "instas";

    public override string Help => "Object: the count for each tier set, for example \"5-2-0\": 3.";

    /// <summary>Reads a count without a change. GetInstaTower adds an empty entry for a tier set that the player does not have.</summary>
    private int Count(int[] tiers)
    {
        if (!Profile.Data.instaTowers.TryGetValue(_towerId, out var list) || list == null) return 0;
        foreach (var insta in list)
        {
            if (insta.TiersEqual(tiers)) return insta.Quantity;
        }
        return 0;
    }

    private void SetCount(int[] tiers, int count) =>
        Profile.Player.GetInstaTower(_towerId, tiers).Quantity = Math.Max(count, 0);

    public override string ValueText()
    {
        var owned = InstaTiers.All.Count(t => Count(t) > 0);
        var total = InstaTiers.All.Sum(Count);
        return $"{total.ToString("N0", CultureInfo.InvariantCulture)} instas, {owned} of {InstaTiers.All.Count} kinds";
    }

    public override IEnumerable<EntryAction> Actions()
    {
        yield return new EntryAction("Add 1 each", () =>
        {
            foreach (var tiers in InstaTiers.All) SetCount(tiers, Count(tiers) + 1);
            RemoveEmpty();
        });
    }

    public void SetAll(long value)
    {
        var count = (int) Math.Clamp(value, 0, int.MaxValue);
        foreach (var tiers in InstaTiers.All) SetCount(tiers, count);
        RemoveEmpty();
    }

    public override void Reset() => Profile.Data.instaTowers[_towerId]?.Clear();

    /// <summary>GetInstaTower adds an entry with count 0 for each tier set that it reads. The game does not need them.</summary>
    private void RemoveEmpty()
    {
        if (!Profile.Data.instaTowers.TryGetValue(_towerId, out var list) || list == null) return;
        var kept = list.ToList().Where(t => t.Quantity > 0).ToList();
        Profile.Data.instaTowers[_towerId] = kept.ToIl2CppList();
    }

    protected override JsonNode? ExportValue()
    {
        var result = new JsonObject();
        foreach (var tiers in InstaTiers.All) result[InstaTiers.Format(tiers)] = Count(tiers);
        return result;
    }

    protected override void ImportValue(JsonNode? value)
    {
        foreach (var (key, count) in JsonRead.Object(value))
        {
            if (!InstaTiers.TryParse(key, out var tiers)) throw new FormatException($"{key} is not a tier set of the game.");
            SetCount(tiers, JsonRead.Int(count));
        }
        RemoveEmpty();
    }

    /// <summary>Shows a popup with a tier set list and the count of the selected tier set.</summary>
    public override void Edit(Action changed)
    {
        var tierNames = InstaTiers.All.Select(InstaTiers.Format).ToList();
        var counts = InstaTiers.All.Select(Count).ToArray();
        var selected = 0;

        PopupScreen.instance.SafelyQueue(screen =>
        {
            ModHelperInputField? input = null;
            ModHelperImage? icon = null;

            void Store() =>
                counts[selected] = int.TryParse(input!.CurrentValue, out var count) ? Math.Max(count, 0) : 0;

            void Load()
            {
                input!.SetText(counts[selected].ToString(CultureInfo.InvariantCulture));
                var tiers = InstaTiers.All[selected];
                var model = Il2CppAssets.Scripts.Unity.Game.instance.model.GetTower(_towerId, tiers[0], tiers[1], tiers[2]);
                if (model != null) icon!.Image.SetSprite(model.instaIcon.AssetGUID);
            }

            var layout = screen.ShowPopup(PopupScreen.Placement.inGameCenter, $"{Label} instas",
                    "Pick a tier set and type its count. Ok saves all counts.",
                    new Action(() =>
                    {
                        Store();
                        for (var i = 0; i < counts.Length; i++) SetCount(InstaTiers.All[i], counts[i]);
                        RemoveEmpty();
                        changed();
                    }), "Ok", new Action(() => { }), "Cancel", Popup.TransitionAnim.Scale,
                    PopupScreen.BackGround.Grey)
                .WaitForCompletion().FindObject("Layout");

            var form = layout.AddModHelperPanel(new Info("Form", 1500, 420), null, RectTransform.Axis.Horizontal, 40);
            form.transform.MoveAfterSibling(layout.FindObject("Body").transform, true);

            icon = form.AddImage(new Info("Icon", 350), Icon);
            var fields = form.AddPanel(new Info("Fields", 1000, 400), null, RectTransform.Axis.Vertical, 30);
            fields.AddDropdown(new Info("Tiers", 900, 120), tierNames.ToIl2CppList(), 800,
                new Action<int>(index =>
                {
                    Store();
                    selected = index;
                    Load();
                }), VanillaSprites.BlueInsertPanelRound, 55);
            input = fields.AddInputField(new Info("Count", 900, 120), "0", VanillaSprites.BlueInsertPanelRound, null,
                60, TMP_InputField.CharacterValidation.Integer);

            layout.AddModHelperPanel(new Info("Space", 100)).transform.MoveAfterSibling(form.transform, true);
            Load();
        });
    }
}
