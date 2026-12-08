using Il2CppNinjaKiwi.Localization;

namespace BloonBook.Game;

/// <summary>Gets the text of the game in the language of the player.</summary>
internal static class Text
{
    /// <summary>Gets the text for a key. If the game has no text, returns the key.</summary>
    public static string Of(string key)
    {
        if (string.IsNullOrEmpty(key)) return key;
        var text = LocalizationManager.Instance.Format(key);
        return string.IsNullOrWhiteSpace(text) ? key : text;
    }
}
