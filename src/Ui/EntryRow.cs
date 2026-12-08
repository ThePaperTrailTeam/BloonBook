using System;
using BloonBook.Entries;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using Il2CppTMPro;
using UnityEngine;

namespace BloonBook.Ui;

/// <summary>
/// One row of the menu: the icon, the name, the value, the actions of the entry, and the edit and reset buttons.
/// </summary>
internal static class EntryRow
{
    public static ModHelperPanel Create(Entry entry, float height, Action changed)
    {
        var row = ModHelperPanel.Create(new Info(entry.Id) { Height = height, FlexWidth = 1 },
            VanillaSprites.MainBGPanelBlue, RectTransform.Axis.Horizontal, 30, 20);
        row.LayoutGroup.childAlignment = TextAnchor.MiddleLeft;

        if (!string.IsNullOrEmpty(entry.Icon))
        {
            row.AddImage(new Info("Icon", height - 30), entry.Icon);
        }
        else
        {
            row.AddPanel(new Info("Icon", height - 30));
        }

        var names = row.AddPanel(new Info("Names") { Height = height, FlexWidth = 4 }, null,
            RectTransform.Axis.Vertical, 0);
        names.LayoutGroup.childAlignment = TextAnchor.MiddleLeft;
        names.AddText(new Info("Label") { Height = height * 0.6f, FlexWidth = 1 }, entry.Label, 60,
            TextAlignmentOptions.MidlineLeft);
        names.AddText(new Info("Id") { Height = height * 0.3f, FlexWidth = 1 }, entry.Id, 35,
            TextAlignmentOptions.MidlineLeft);

        if (entry.IsLocked)
        {
            row.AddText(new Info("Value") { Height = height, FlexWidth = 3 }, "Locked", 60,
                TextAlignmentOptions.MidlineRight);
            var unlock = row.AddButton(new Info("Unlock", height - 40), VanillaSprites.GreenBtn,
                new Action(() =>
                {
                    entry.Unlock();
                    changed();
                }));
            unlock.AddImage(new Info("UnlockIcon", height - 90), VanillaSprites.LockIconOpen);
            return row;
        }

        foreach (var action in entry.Actions())
        {
            var button = row.AddButton(new Info(action.Label, 380, height - 50), VanillaSprites.GreenBtnLong,
                new Action(() =>
                {
                    action.Run();
                    changed();
                }));
            button.AddText(new Info("Label", 360, height - 70), action.Label, 40);
        }

        row.AddText(new Info("Value") { Height = height, FlexWidth = 3 }, SafeValueText(entry), 60,
            TextAlignmentOptions.MidlineRight);

        var edit = row.AddButton(new Info("Edit", height - 40), VanillaSprites.EditBtn,
            new Action(() => entry.Edit(changed)));
        edit.SetActive(true);

        var reset = row.AddButton(new Info("Reset", height - 40), VanillaSprites.RedBtn, new Action(() =>
            Prompts.Confirm("Reset", $"Reset \"{entry.Label}\" to the value of a new profile?", "Reset", () =>
            {
                entry.Reset();
                changed();
            })));
        reset.AddImage(new Info("ResetIcon", height - 90), VanillaSprites.RestartIcon);

        return row;
    }

    /// <summary>An entry that cannot read now, for example before the online data loads, shows a note.</summary>
    private static string SafeValueText(Entry entry)
    {
        try
        {
            return entry.ValueText();
        }
        catch (Exception)
        {
            return "Not available yet";
        }
    }
}
