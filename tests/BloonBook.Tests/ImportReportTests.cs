using System.Text.Json.Nodes;
using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class ImportReportTests
{
    [Fact]
    public void AReportWithNoFailureSucceeds()
    {
        var report = new ImportReport();
        report.AddApplied();
        report.AddSkipped("General", "old_setting", "Unknown entry.");

        Assert.True(report.Succeeded);
        Assert.Equal("1 applied, 1 skipped, 0 failed.", report.Summary());
    }

    [Fact]
    public void AReportWithAFailureDoesNotSucceed()
    {
        var report = new ImportReport();
        report.AddFailed("General", "rank", "The value is not a number.");

        Assert.False(report.Succeeded);
    }

    [Fact]
    public void ToJsonHasEachProblem()
    {
        var report = new ImportReport();
        report.AddApplied();
        report.AddApplied();
        report.AddFailed("Maps", "logs", "Bad value.");

        var json = JsonNode.Parse(report.ToJson())!;

        Assert.False(json["succeeded"]!.GetValue<bool>());
        Assert.Equal(2, json["applied"]!.GetValue<int>());
        Assert.Empty(json["skipped"]!.AsArray());
        Assert.Equal("logs", json["failed"]![0]!["id"]!.GetValue<string>());
        Assert.Equal("Bad value.", json["failed"]![0]!["message"]!.GetValue<string>());
    }
}
