using System;
using System.IO;
using System.Linq;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppAssets.Scripts.Utils;
using UnityEngine;

namespace BloonBook.Ui;

/// <summary>
/// A popup that lists the exported files and the backups, newest first, and imports the one that the player picks.
/// </summary>
internal static class ImportPopup
{
    public static void Show(Action done)
    {
        var files = BookFolder.ImportableFiles();
        if (files.Length == 0)
        {
            Prompts.Tell($"There is no file to import. Put an exported file in:\n{BookFolder.Exports}");
            return;
        }

        var names = files.Select(Describe).ToList();
        var selected = 0;

        PopupScreen.instance.SafelyQueue(screen =>
        {
            var layout = screen.ShowPopup(PopupScreen.Placement.inGameCenter, "Import",
                    "Pick a file. The mod writes a backup of the profile before the import.",
                    new Action(() => BookActions.ImportWithResult(files[selected], done)), "Import",
                    new Action(() => { }), "Cancel", Popup.TransitionAnim.Scale, PopupScreen.BackGround.Grey)
                .WaitForCompletion().FindObject("Layout");

            var dropdown = layout.AddModHelperComponent(ModHelperDropdown.Create(new Info("File", 1400, 130),
                names.ToIl2CppList(), 900, new Action<int>(index => selected = index),
                VanillaSprites.BlueInsertPanelRound, 50));
            dropdown.transform.MoveAfterSibling(layout.FindObject("Body").transform, true);

            var space = layout.AddModHelperPanel(new Info("Space", 120));
            space.transform.MoveAfterSibling(dropdown.transform, true);
        });
    }

    private static string Describe(string path)
    {
        var folder = Path.GetFileName(Path.GetDirectoryName(path));
        var name = Path.GetFileNameWithoutExtension(path);
        return folder == "backups" ? $"Backup: {name}" : name;
    }
}
