using System.Text;

namespace BloonBook.Core;

/// <summary>
/// Makes the id of an entry in a book file from a label.
/// </summary>
public static class EntryId
{
    /// <summary>
    /// Makes a lower case id. Letters and digits stay. Each other group of characters becomes one underscore.
    /// For example, "Highest Round (All Time)" becomes "highest_round_all_time".
    /// A percent sign becomes the word "percent", so "Top 50%" and "Top 50" get different ids.
    /// </summary>
    public static string FromLabel(string label)
    {
        label = label.Replace("%", " percent ");
        var builder = new StringBuilder(label.Length);
        var pendingSeparator = false;
        foreach (var character in label)
        {
            if (char.IsLetterOrDigit(character))
            {
                if (pendingSeparator && builder.Length > 0) builder.Append('_');
                pendingSeparator = false;
                builder.Append(char.ToLowerInvariant(character));
            }
            else
            {
                pendingSeparator = true;
            }
        }
        return builder.ToString();
    }
}
