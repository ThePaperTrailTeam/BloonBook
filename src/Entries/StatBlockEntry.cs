using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;
using BloonBook.Core;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppAssets.Scripts.Utils;
using Il2CppTMPro;
using UnityEngine;

namespace BloonBook.Entries;

/// <summary>One named number inside a stat block, with its read and its write.</summary>
public sealed record StatField(string Key, Func<long> Read, Action<long> Write);

/// <summary>
/// An entry that holds many numbers, for example all stats of one tower. A book file stores it as an object
/// from stat key to number. A partial object changes only its keys, and an unknown key does nothing.
/// </summary>
public abstract class StatBlockEntry : Entry
{
    protected StatBlockEntry(string label, string icon, string id) : base(label, icon, id) { }

    public override string Kind => "stats";

    public override string Help => "Object: a number for each stat key. The state file lists the keys.";

    protected abstract IEnumerable<StatField> Fields();

    /// <summary>
    /// The stats of a game class are its writable KonFuze properties. The mod finds them by reflection, so a
    /// stat that a game update adds shows without a mod change. The property name is the stat key.
    /// </summary>
    protected static PropertyInfo[] KonfuzeProperties(Type type, params string[] skip)
    {
        var found = new List<PropertyInfo>();
        foreach (var property in type.GetProperties())
        {
            if (!property.CanWrite || Array.IndexOf(skip, property.Name) >= 0) continue;
            if (typeof(KonFuze).IsAssignableFrom(property.PropertyType)) found.Add(property);
        }
        return found.ToArray();
    }

    /// <summary>A missing owner or a missing value reads as 0.</summary>
    protected static long ReadProperty(object? owner, PropertyInfo property) =>
        owner is null ? 0 : Profile.Read(property.GetValue(owner) as KonFuze);

    /// <summary>Changes the stored value in place. A stat with no value yet gets a new one.</summary>
    protected static void WriteProperty(object owner, PropertyInfo property, long value)
    {
        if (property.GetValue(owner) is not KonFuze stored)
        {
            property.SetValue(owner, new KonFuze_NoShuffle(value));
            return;
        }
        stored.Value = value;
    }

    protected override JsonNode? ExportValue()
    {
        var result = new JsonObject();
        foreach (var field in Fields()) result[field.Key] = field.Read();
        return result;
    }

    protected override void ImportValue(JsonNode? value)
    {
        var fields = Fields().ToDictionary(f => f.Key);
        foreach (var (key, number) in JsonRead.Object(value))
        {
            if (fields.TryGetValue(key, out var field)) field.Write(JsonRead.Number(number));
        }
    }

    /// <summary>Shows a popup with a stat list and the value of the selected stat. Ok writes the stats that changed.</summary>
    public override void Edit(Action changed)
    {
        var fields = Fields().ToList();
        if (fields.Count == 0) return;
        var values = fields.Select(f => f.Read()).ToArray();
        var original = values.ToArray();
        var selected = 0;

        PopupScreen.instance.SafelyQueue(screen =>
        {
            ModHelperInputField? input = null;

            void Store() =>
                values[selected] = long.TryParse(input!.CurrentValue, NumberStyles.Integer, CultureInfo.InvariantCulture,
                    out var number) ? Math.Max(number, 0) : 0;

            void Load() => input!.SetText(values[selected].ToString(CultureInfo.InvariantCulture));

            var layout = screen.ShowPopup(PopupScreen.Placement.inGameCenter, Label,
                    "Pick a stat and type its value. Ok saves all stats.",
                    new Action(() =>
                    {
                        Store();
                        for (var i = 0; i < fields.Count; i++)
                        {
                            if (values[i] != original[i]) fields[i].Write(values[i]);
                        }
                        changed();
                    }), "Ok", new Action(() => { }), "Cancel", Popup.TransitionAnim.Scale,
                    PopupScreen.BackGround.Grey)
                .WaitForCompletion().FindObject("Layout");

            var form = layout.AddModHelperPanel(new Info("Form", 1400, 300), null, RectTransform.Axis.Vertical, 30);
            form.transform.MoveAfterSibling(layout.FindObject("Body").transform, true);
            form.AddDropdown(new Info("Stat", 1200, 120), fields.Select(f => f.Key).ToIl2CppList(), 900,
                new Action<int>(index =>
                {
                    Store();
                    selected = index;
                    Load();
                }), VanillaSprites.BlueInsertPanelRound, 50);
            input = form.AddInputField(new Info("Value", 1200, 120), "0", VanillaSprites.BlueInsertPanelRound, null, 60,
                TMP_InputField.CharacterValidation.Integer);

            layout.AddModHelperPanel(new Info("Space", 100)).transform.MoveAfterSibling(form.transform, true);
            Load();
        });
    }
}
