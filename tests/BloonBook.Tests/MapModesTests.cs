using System.Linq;
using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class MapModesTests
{
    [Fact]
    public void EachKeyIsUnique()
    {
        Assert.Equal(MapModes.All.Count, MapModes.All.Select(m => m.Key).Distinct().Count());
    }

    [Fact]
    public void EachDifficultyHasOneStandardMode()
    {
        foreach (var difficulty in MapModes.All.GroupBy(m => m.Difficulty))
        {
            Assert.Single(difficulty, m => m.IsStandard);
        }
    }

    [Fact]
    public void FindGetsAModeByItsKey()
    {
        var mode = MapModes.Find("Hard/Clicks");

        Assert.NotNull(mode);
        Assert.Equal("CHIMPS", mode!.Label);
        Assert.Null(MapModes.Find("Hard/Nothing"));
    }
}
