using System;
using System.Globalization;
using System.Text.Json.Nodes;

namespace BloonBook.Core;

/// <summary>
/// Reads values from a book file. A person or an agent can write the file by hand,
/// so the reader also accepts a number or a boolean as text.
/// </summary>
public static class JsonRead
{
    public static long Number(JsonNode? node)
    {
        if (node is JsonValue value)
        {
            if (value.TryGetValue<long>(out var whole)) return whole;
            if (value.TryGetValue<double>(out var real) && !double.IsNaN(real) && !double.IsInfinity(real))
            {
                var rounded = Math.Round(real);
                // (double)long.MaxValue rounds up to 2^63, so compare against
                // the exact bounds instead of the long values themselves.
                if (rounded >= 9223372036854775808.0 || rounded < -9223372036854775808.0)
                {
                    throw new FormatException($"The number {Describe(node)} is too large.");
                }
                return (long) rounded;
            }
            if (value.TryGetValue<string>(out var text) &&
                long.TryParse(text.Trim().Replace("_", "").Replace(",", ""), NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out var parsed))
            {
                return parsed;
            }
        }
        throw new FormatException($"Expected a number, but got {Describe(node)}.");
    }

    public static int Int(JsonNode? node)
    {
        var number = Number(node);
        if (number is < int.MinValue or > int.MaxValue)
        {
            throw new FormatException($"The number {number} is too large.");
        }
        return (int) number;
    }

    public static bool Bool(JsonNode? node)
    {
        if (node is JsonValue value)
        {
            if (value.TryGetValue<bool>(out var flag)) return flag;
            if (value.TryGetValue<string>(out var text))
            {
                switch (text.Trim().ToLowerInvariant())
                {
                    case "true" or "yes" or "on" or "1": return true;
                    case "false" or "no" or "off" or "0": return false;
                }
            }
            if (value.TryGetValue<long>(out var number) && number is 0 or 1) return number == 1;
        }
        throw new FormatException($"Expected true or false, but got {Describe(node)}.");
    }

    public static JsonObject Object(JsonNode? node) =>
        node as JsonObject ?? throw new FormatException($"Expected an object, but got {Describe(node)}.");

    private static string Describe(JsonNode? node) => node == null ? "null" : node.ToJsonString();
}
