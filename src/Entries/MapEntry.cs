using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;
using BloonBook.Core;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Data.MapSets;
using Il2CppAssets.Scripts.Models.Profile;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppAssets.Scripts.Utils;
using Il2CppTMPro;
using UnityEngine;

namespace BloonBook.Entries;

/// <summary>
/// The medals of one map, in single player or in co-op. For each game mode, the map keeps the wins,
/// the best round, and if the player won without a load of a save (the black border of CHIMPS).
/// In a file the value is { "Hard/Clicks": { "wins": 1, "best_round": 100, "exitless": true }, ... }.
/// </summary>
public sealed class MapEntry : Entry
{
    private sealed class ModeValues
    {
        public int Wins;
        public int BestRound;
        public bool Exitless;
    }

    private readonly MapDetails _details;
    private readonly bool _coop;

    public MapEntry(MapDetails details, bool coop)
        : base(Text.Of(details.id), details.mapSprite.AssetGUID, details.id)
    {
        _details = details;
        _coop = coop;
        Lockable(() => !Profile.Data.mapInfo.IsMapUnlocked(details.id), () => Profile.Data.mapInfo.UnlockMap(details.id));
    }

    public override string Kind => "map";

    public override string Help => "Object: for each mode key (Difficulty/Mode), wins, best_round, and exitless.";

    private MapModeInfo Mode(MapInfo map, MapMode mode) =>
        map.GetOrCreateDifficulty(mode.Difficulty).GetOrCreateMode(mode.Mode, _coop);

    private MapModeInfo? FindMode(MapMode mode) =>
        Profile.Data.mapInfo.GetMap(_details.id)?.GetDifficulty(mode.Difficulty)?.GetMode(mode.Mode, _coop);

    public override string ValueText()
    {
        var medals = MapModes.All.Count(m => (FindMode(m)?.timesCompleted ?? 0) > 0);
        var chimps = FindMode(MapModes.Find("Hard/Clicks")!);
        var text = $"{medals} of {MapModes.All.Count} medals";
        if (chimps is { timesCompleted: > 0, completedWithoutLoadingSave: true }) text += ", black CHIMPS";
        return text;
    }

    public override IEnumerable<EntryAction> Actions()
    {
        if (MapModes.All.Any(m => (FindMode(m)?.timesCompleted ?? 0) == 0))
        {
            yield return new EntryAction("All medals", () =>
            {
                var map = Profile.Data.mapInfo.GetMap(_details.id);
                foreach (var mode in MapModes.All)
                {
                    var info = Mode(map, mode);
                    info.timesCompleted = Math.Max(info.timesCompleted, 1);
                }
            });
        }
    }

    public override void Reset()
    {
        foreach (var mode in MapModes.All)
        {
            var info = FindMode(mode);
            if (info == null) continue;
            info.timesCompleted = 0;
            info.bestRound = 0;
            info.completedWithoutLoadingSave = false;
        }
    }

    protected override JsonNode? ExportValue()
    {
        var result = new JsonObject();
        foreach (var mode in MapModes.All)
        {
            var info = FindMode(mode);
            result[mode.Key] = new JsonObject
            {
                ["wins"] = info?.timesCompleted ?? 0,
                ["best_round"] = info?.bestRound ?? 0,
                ["exitless"] = info?.completedWithoutLoadingSave ?? false
            };
        }
        return result;
    }

    protected override void ImportValue(JsonNode? value)
    {
        var map = Profile.Data.mapInfo.GetMap(_details.id);
        foreach (var (key, modeValue) in JsonRead.Object(value))
        {
            var mode = MapModes.Find(key) ?? throw new FormatException($"Unknown map mode {key}.");
            var fields = JsonRead.Object(modeValue);
            var info = Mode(map, mode);
            if (fields.TryGetPropertyValue("wins", out var wins)) info.timesCompleted = Math.Max(JsonRead.Int(wins), 0);
            if (fields.TryGetPropertyValue("best_round", out var best)) info.bestRound = Math.Max(JsonRead.Int(best), 0);
            if (fields.TryGetPropertyValue("exitless", out var exitless)) info.completedWithoutLoadingSave = JsonRead.Bool(exitless);
        }
    }

    /// <summary>
    /// Shows a popup with a mode list, the three values of the selected mode, and the maps to change.
    /// The popup keeps a copy of each mode, so the player can change many modes before Ok.
    /// </summary>
    public override void Edit(Action changed)
    {
        var values = MapModes.All.ToDictionary(m => m.Key, m =>
        {
            var info = FindMode(m);
            return new ModeValues
            {
                Wins = info?.timesCompleted ?? 0,
                BestRound = info?.bestRound ?? 0,
                Exitless = info?.completedWithoutLoadingSave ?? false
            };
        });
        var scope = 0;
        var selected = 0;

        PopupScreen.instance.SafelyQueue(screen =>
        {
            ModHelperInputField? wins = null;
            ModHelperInputField? best = null;
            ModHelperCheckbox? exitless = null;

            void Store()
            {
                var current = values[MapModes.All[selected].Key];
                current.Wins = ParseOrZero(wins!.CurrentValue);
                current.BestRound = ParseOrZero(best!.CurrentValue);
                current.Exitless = exitless!.CurrentValue;
            }

            void Load()
            {
                var current = values[MapModes.All[selected].Key];
                wins!.SetText(current.Wins.ToString(CultureInfo.InvariantCulture));
                best!.SetText(current.BestRound.ToString(CultureInfo.InvariantCulture));
                exitless!.SetChecked(current.Exitless);
            }

            var layout = screen.ShowPopup(PopupScreen.Placement.inGameCenter, $"{Label}{(_coop ? " (co-op)" : "")}",
                    "Pick a mode and change its values. Ok saves all modes.",
                    new Action(() =>
                    {
                        Store();
                        Apply(values, scope);
                        changed();
                    }), "Ok", new Action(() => { }), "Cancel", Popup.TransitionAnim.Scale,
                    PopupScreen.BackGround.Grey)
                .WaitForCompletion().FindObject("Layout");

            var form = layout.AddModHelperPanel(new Info("Form", 1600, 620), null, RectTransform.Axis.Vertical, 20);
            form.transform.MoveAfterSibling(layout.FindObject("Body").transform, true);

            var modeRow = Row(form, "Mode");
            modeRow.AddDropdown(new Info("Mode", 900, 110), MapModes.All.Select(m => m.Label).ToIl2CppList(), 800,
                new Action<int>(index =>
                {
                    Store();
                    selected = index;
                    Load();
                }), VanillaSprites.BlueInsertPanelRound, 50);

            wins = Row(form, "Wins").AddInputField(new Info("Wins", 900, 110), "0", VanillaSprites.BlueInsertPanelRound,
                null, 55, TMP_InputField.CharacterValidation.Integer);
            best = Row(form, "Best round").AddInputField(new Info("Best", 900, 110), "0",
                VanillaSprites.BlueInsertPanelRound, null, 55, TMP_InputField.CharacterValidation.Integer);
            exitless = Row(form, "No save load").AddCheckbox(new Info("Exitless", 110), false,
                VanillaSprites.SmallSquareDarkInner);

            Row(form, "Change").AddDropdown(new Info("Scope", 900, 110),
                new[] { "This map", $"All {_details.difficulty} maps", "All maps" }.ToIl2CppList(), 400,
                new Action<int>(index => scope = index), VanillaSprites.BlueInsertPanelRound, 50);

            layout.AddModHelperPanel(new Info("Space", 100)).transform.MoveAfterSibling(form.transform, true);
            Load();
        });
    }

    private static ModHelperPanel Row(ModHelperPanel form, string label)
    {
        var row = form.AddPanel(new Info(label) { Height = 110, FlexWidth = 1 }, null, RectTransform.Axis.Horizontal, 30);
        row.AddText(new Info("Label", 500, 110), label, 55, TextAlignmentOptions.MidlineRight);
        return row;
    }

    private static int ParseOrZero(string text) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? Math.Max(value, 0) : 0;

    /// <summary>The choices of the "Change" dropdown, in the same order.</summary>
    private enum Scope { ThisMap, SameDifficulty, AllMaps }

    /// <summary>Copies the form values to each map in the scope. The form holds one value for each mode.</summary>
    private void Apply(Dictionary<string, ModeValues> values, int choice)
    {
        var scope = (Scope) choice;
        foreach (var details in GameData.Instance.mapSet.StandardMaps.ToList())
        {
            var inScope = scope switch
            {
                Scope.AllMaps => true,
                Scope.SameDifficulty => details.difficulty == _details.difficulty,
                _ => details.id == _details.id,
            };
            if (!inScope) continue;

            var map = Profile.Data.mapInfo.GetMap(details.id);
            foreach (var mode in MapModes.All)
            {
                var wanted = values[mode.Key];
                var info = Mode(map, mode);
                info.timesCompleted = wanted.Wins;
                info.bestRound = wanted.BestRound;
                info.completedWithoutLoadingSave = wanted.Exitless;
            }
        }
    }
}
