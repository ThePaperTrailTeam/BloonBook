using System.Collections.Generic;
using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class ReferenceWriterTests
{
    private static string WriteOne(ReferenceRow row) =>
        ReferenceWriter.Write(new List<(string, IReadOnlyList<ReferenceRow>)> { ("General", new[] { row }) }, "58.0");

    [Fact]
    public void WriteHasAHeadingAndARowForEachEntry()
    {
        var text = WriteOne(new ReferenceRow("monkey_money", "Monkey Money", "number", "5,000", "", false));

        Assert.Contains("## General", text);
        Assert.Contains("| `monkey_money` | Monkey Money | number | 5,000 |  |", text);
        Assert.Contains("Game version: 58.0.", text);
    }

    [Fact]
    public void WriteShowsALockedEntryAsLocked()
    {
        var text = WriteOne(new ReferenceRow("logs", "Logs", "map", "3 medals", "", true));

        Assert.Contains("| `logs` | Logs | map | locked |", text);
    }

    [Theory]
    [InlineData("a|b", "a\\|b")]
    [InlineData("line\nbreak", "line break")]
    [InlineData(" x ", "x")]
    public void CellEscapesTheTableCharacters(string text, string expected)
    {
        Assert.Equal(expected, ReferenceWriter.Cell(text));
    }
}
