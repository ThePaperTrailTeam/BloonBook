using System;
using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using HarmonyLib;
using Il2CppAssets.Scripts.Unity.UI_New.Settings;
using UnityEngine;

namespace BloonBook.Ui;

/// <summary>
/// Adds a BloonBook button to the bottom right corner of the settings screen.
/// </summary>
[HarmonyPatch(typeof(SettingsScreen), nameof(SettingsScreen.Open))]
internal static class SettingsButton
{
    [HarmonyPostfix]
    private static void Postfix(SettingsScreen __instance)
    {
        var corner = new Vector2(1, 0);
        var panel = __instance.gameObject.AddModHelperPanel(new Info("BloonBookButton", -250, 250, 400, 400, corner),
            null, RectTransform.Axis.Vertical, 10);
        panel.LayoutGroup.childAlignment = TextAnchor.MiddleCenter;

        panel.AddButton(new Info("Open", 300), VanillaSprites.EditBtn,
            new Action(() => ModGameMenu.Open<BookMenu>()));
        panel.AddText(new Info("Label", 400, 90), "BloonBook", 60);
    }
}
