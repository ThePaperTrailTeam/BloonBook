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
/// Adds a BloonBook button to the settings screen, in the top left corner below the back button.
/// The bottom right corner has buttons of the game, and the mod button covered them.
/// </summary>
[HarmonyPatch(typeof(SettingsScreen), nameof(SettingsScreen.Open))]
internal static class SettingsButton
{
    [HarmonyPostfix]
    private static void Postfix(SettingsScreen __instance)
    {
        var topLeft = new Vector2(0, 1);
        var panel = __instance.gameObject.AddModHelperPanel(new Info("BloonBookButton", 175, -450, 300, 320, topLeft),
            null, RectTransform.Axis.Vertical, 10);
        panel.LayoutGroup.childAlignment = TextAnchor.MiddleCenter;

        panel.AddButton(new Info("Open", 220), VanillaSprites.EditBtn,
            new Action(() => ModGameMenu.Open<BookMenu>()));
        panel.AddText(new Info("Label", 300, 80), "BloonBook", 50);
    }
}
