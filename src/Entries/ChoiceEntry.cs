using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using BloonBook.Ui;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Entries;

/// <summary>One option of a choice entry: the value in the save and the name that the player sees.</summary>
public sealed record Choice(string Value, string Label);

/// <summary>
/// One value from a list, for example the profile banner. In a file the value is the save value of the option.
/// </summary>
public sealed class ChoiceEntry : Entry
{
    private readonly IReadOnlyList<Choice> _choices;
    private readonly Func<string?> _get;
    private readonly Action<string> _set;
    private readonly string _default;

    public ChoiceEntry(string label, string icon, IReadOnlyList<Choice> choices, Func<string?> get, Action<string> set,
        string defaultValue, string? id = null) : base(label, icon, id)
    {
        _choices = choices;
        _get = get;
        _set = set;
        _default = defaultValue;
    }

    public override string Kind => "choice";

    public override string Help => "One of: " + string.Join(", ", _choices.Select(c => c.Value));

    public override string ValueText()
    {
        var value = _get();
        return _choices.FirstOrDefault(c => c.Value == value)?.Label ?? value ?? "";
    }

    public override void Edit(Action changed)
    {
        var current = _choices.ToList().FindIndex(c => c.Value == _get());
        var selected = Math.Max(current, 0);

        PopupScreen.instance.SafelyQueue(screen =>
        {
            var layout = screen.ShowPopup(PopupScreen.Placement.inGameCenter, Label, "Pick a value.",
                    new Action(() =>
                    {
                        _set(_choices[selected].Value);
                        changed();
                    }), "Ok", new Action(() => { }), "Cancel", Popup.TransitionAnim.Scale,
                    PopupScreen.BackGround.Grey)
                .WaitForCompletion().FindObject("Layout");

            var dropdown = layout.AddModHelperComponent(ModHelperDropdown.Create(new Info("Choice", 1400, 130),
                _choices.Select(c => c.Label).ToIl2CppList(), 900, new Action<int>(index => selected = index),
                VanillaSprites.BlueInsertPanelRound, 50));
            dropdown.Dropdown.SetValueWithoutNotify(selected);
            dropdown.transform.MoveAfterSibling(layout.FindObject("Body").transform, true);
            layout.AddModHelperPanel(new Info("Space", 120)).transform.MoveAfterSibling(dropdown.transform, true);
        });
    }

    public override void Reset() => _set(_default);

    protected override JsonNode? ExportValue() => JsonValue.Create(_get());

    protected override void ImportValue(JsonNode? value)
    {
        var text = value is JsonValue v && v.TryGetValue<string>(out var s) ? s : null;
        var choice = _choices.FirstOrDefault(c => c.Value == text) ??
                     _choices.FirstOrDefault(c => string.Equals(c.Label, text, StringComparison.OrdinalIgnoreCase)) ??
                     throw new FormatException($"Expected one of {Help[8..]}, but got {value?.ToJsonString() ?? "null"}.");
        _set(choice.Value);
    }
}
