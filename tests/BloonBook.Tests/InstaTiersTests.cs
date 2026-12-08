using System.Linq;
using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class InstaTiersTests
{
    [Fact]
    public void AllHasTheSixtyFourTierSetsOfTheGame()
    {
        Assert.Equal(64, InstaTiers.All.Count);
        Assert.Equal(64, InstaTiers.All.Select(InstaTiers.Format).Distinct().Count());
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(5, 0, 0)]
    [InlineData(5, 2, 0)]
    [InlineData(0, 2, 5)]
    [InlineData(2, 0, 2)]
    public void IsValidPermitsAGameTierSet(int top, int middle, int bottom)
    {
        Assert.True(InstaTiers.IsValid(new[] { top, middle, bottom }));
    }

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(3, 3, 0)]
    [InlineData(6, 0, 0)]
    [InlineData(-1, 0, 0)]
    public void IsValidRefusesATierSetThatTheGameDoesNotHave(int top, int middle, int bottom)
    {
        Assert.False(InstaTiers.IsValid(new[] { top, middle, bottom }));
    }

    [Fact]
    public void IsValidRefusesTheWrongNumberOfPaths()
    {
        Assert.False(InstaTiers.IsValid(new[] { 1, 0 }));
    }

    [Theory]
    [InlineData("5-2-0", new[] { 5, 2, 0 })]
    [InlineData("0,2,5", new[] { 0, 2, 5 })]
    [InlineData(" 1 - 0 - 0 ", new[] { 1, 0, 0 })]
    public void TryParseReadsATierSet(string text, int[] expected)
    {
        Assert.True(InstaTiers.TryParse(text, out var tiers));
        Assert.Equal(expected, tiers);
    }

    [Theory]
    [InlineData("3-3-0")]
    [InlineData("5-2")]
    [InlineData("a-b-c")]
    public void TryParseRefusesBadText(string text)
    {
        Assert.False(InstaTiers.TryParse(text, out _));
    }

    [Fact]
    public void FormatThenTryParseGivesTheSameTiers()
    {
        foreach (var tiers in InstaTiers.All)
        {
            Assert.True(InstaTiers.TryParse(InstaTiers.Format(tiers), out var parsed));
            Assert.Equal(tiers, parsed);
        }
    }
}
