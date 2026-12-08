using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class EntryIdTests
{
    [Theory]
    [InlineData("Monkey Money", "monkey_money")]
    [InlineData("Highest Round (All Time)", "highest_round_all_time")]
    [InlineData("  Leading and trailing  ", "leading_and_trailing")]
    [InlineData("Top 1%", "top_1_percent")]
    [InlineData("Boss Top 50", "boss_top_50")]
    [InlineData("Boss Top 50%", "boss_top_50_percent")]
    [InlineData("Co-Op Pops", "co_op_pops")]
    [InlineData("", "")]
    public void FromLabelMakesALowerCaseId(string label, string id)
    {
        Assert.Equal(id, EntryId.FromLabel(label));
    }
}
