using System;
using System.Globalization;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppAssets.Scripts.Unity.UI_New.Utils;
using Il2CppTMPro;

namespace BloonBook.Ui;

/// <summary>
/// Small popups that ask the player for a value or tell the player a result.
/// </summary>
internal static class Prompts
{
    /// <summary>Asks for a whole number. The callback does not run if the text is not a number.</summary>
    public static void AskNumber(string title, long current, Action<long> done)
    {
        PopupScreen.instance.SafelyQueue(screen =>
        {
            screen.ShowSetNamePopup(title, "Type the new value.",
                new Action<string>(text =>
                {
                    if (long.TryParse(text.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture,
                            out var value))
                    {
                        done(value);
                    }
                    else
                    {
                        Tell($"\"{text}\" is not a whole number. The value did not change.");
                    }
                }),
                current.ToString(CultureInfo.InvariantCulture),
                new Action<InputFieldPopup>(popup =>
                {
                    popup.input.characterValidation = TMP_InputField.CharacterValidation.Integer;
                    popup.input.characterLimit = 19;
                }));
        });
    }

    /// <summary>Asks for text, for example a file name.</summary>
    public static void AskText(string title, string body, string current, Action<string> done)
    {
        PopupScreen.instance.SafelyQueue(screen =>
            screen.ShowSetNamePopup(title, body, new Action<string>(done), current));
    }

    /// <summary>Asks a yes or no question. The player cannot close it without an answer.</summary>
    public static void Confirm(string title, string body, string yes, Action onYes, string no = "Cancel",
        Action? onNo = null)
    {
        PopupScreen.instance.SafelyQueue(screen =>
            screen.ShowPopup(PopupScreen.Placement.inGameCenter, title, body,
                new Action(onYes), yes, new Action(() => onNo?.Invoke()), no,
                Popup.TransitionAnim.Scale, PopupScreen.BackGround.GreyNonDismissable));
    }

    public static void Tell(string body)
    {
        PopupScreen.instance.SafelyQueue(screen => screen.ShowOkPopup(body));
    }
}
