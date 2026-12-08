using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class RankMathTests
{
    private const int Max = 155;

    [Theory]
    [InlineData(1, 1, 0)]
    [InlineData(100, 100, 0)]
    [InlineData(154, 154, 0)]
    [InlineData(155, 155, 1)]
    [InlineData(156, 155, 2)]
    [InlineData(300, 155, 146)]
    public void SplitGivesTheGameRanks(int total, int rank, int veteranRank)
    {
        Assert.Equal(new RankMath.Ranks(rank, veteranRank), RankMath.Split(total, Max));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void SplitMakesALowTotalRankOne(int total)
    {
        Assert.Equal(new RankMath.Ranks(1, 0), RankMath.Split(total, Max));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(154)]
    [InlineData(155)]
    [InlineData(156)]
    [InlineData(1000)]
    public void JoinUndoesSplit(int total)
    {
        var ranks = RankMath.Split(total, Max);
        Assert.Equal(total, RankMath.Join(ranks.Rank, ranks.VeteranRank, Max));
    }

    [Fact]
    public void JoinReadsAMaxRankSaveWithNoVeteranRank()
    {
        // A save that reached the maximum rank before veteran ranks existed has veteran rank 0.
        Assert.Equal(Max, RankMath.Join(Max, 0, Max));
    }
}
