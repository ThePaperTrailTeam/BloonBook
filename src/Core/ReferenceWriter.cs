using System.Collections.Generic;
using System.Text;

namespace BloonBook.Core;

/// <summary>One row of the reference file.</summary>
public sealed record ReferenceRow(string Id, string Label, string Kind, string Value, string Help, bool Locked);

/// <summary>
/// Writes the reference file. The file tells a person or an agent which ids a book file can have,
/// the type of each value, and the current value.
/// </summary>
public static class ReferenceWriter
{
    public static string Write(IEnumerable<(string Category, IReadOnlyList<ReferenceRow> Rows)> categories,
        string? gameVersion)
    {
        var text = new StringBuilder();
        text.AppendLine("# BloonBook reference");
        text.AppendLine();
        text.AppendLine("The mod writes this file again each time that the profile loads and each time that the menu closes.");
        if (!string.IsNullOrEmpty(gameVersion)) text.AppendLine($"Game version: {gameVersion}.");
        text.AppendLine();
        text.AppendLine("A book file has this shape. It can have only some categories and only some entries:");
        text.AppendLine();
        text.AppendLine("```json");
        text.AppendLine("{ \"format\": \"bloonbook\", \"version\": 1, \"categories\": { \"General\": { \"monkey_money\": 5000 } } }");
        text.AppendLine("```");
        text.AppendLine();
        text.AppendLine("Put the file in the inbox folder. The mod imports it and writes the result next to it in inbox/done.");
        text.AppendLine("A locked entry has the value \"locked\". Any other value unlocks the entry first.");

        foreach (var (category, rows) in categories)
        {
            text.AppendLine();
            text.AppendLine($"## {category}");
            text.AppendLine();
            text.AppendLine("| Id | Name | Type | Value | Notes |");
            text.AppendLine("| --- | --- | --- | --- | --- |");
            foreach (var row in rows)
            {
                var value = row.Locked ? "locked" : row.Value;
                text.AppendLine($"| `{Cell(row.Id)}` | {Cell(row.Label)} | {Cell(row.Kind)} | {Cell(value)} | {Cell(row.Help)} |");
            }
        }

        return text.ToString();
    }

    /// <summary>Makes text safe for one cell of a Markdown table.</summary>
    public static string Cell(string text) =>
        text.Replace("\\", "\\\\").Replace("|", "\\|").Replace("\r", " ").Replace("\n", " ").Trim();
}
