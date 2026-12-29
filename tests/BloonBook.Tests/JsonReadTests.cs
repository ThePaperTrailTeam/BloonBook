using System;
using System.Text.Json.Nodes;
using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class JsonReadTests
{
    [Theory]
    [InlineData("5", 5)]
    [InlineData("-3", -3)]
    [InlineData("2.6", 3)]
    [InlineData("\"42\"", 42)]
    [InlineData("\"1,000,000\"", 1000000)]
    [InlineData("\"1_000\"", 1000)]
    [InlineData("9000000000", 9000000000)]
    public void NumberReadsANumberOrNumberText(string json, long expected)
    {
        Assert.Equal(expected, JsonRead.Number(JsonNode.Parse(json)));
    }

    [Theory]
    [InlineData("true")]
    [InlineData("\"abc\"")]
    [InlineData("{}")]
    [InlineData("null")]
    public void NumberRefusesAnotherValue(string json)
    {
        Assert.Throws<FormatException>(() => JsonRead.Number(JsonNode.Parse(json)));
    }

    [Theory]
    [InlineData("9223372036854775808")]
    [InlineData("10000000000000000000")]
    [InlineData("-10000000000000000000")]
    public void NumberRefusesATooLargeNumber(string json)
    {
        Assert.Throws<FormatException>(() => JsonRead.Number(JsonNode.Parse(json)));
    }

    [Fact]
    public void IntRefusesATooLargeNumber()
    {
        Assert.Throws<FormatException>(() => JsonRead.Int(JsonNode.Parse("9000000000")));
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("\"yes\"", true)]
    [InlineData("\"Off\"", false)]
    [InlineData("1", true)]
    [InlineData("0", false)]
    public void BoolReadsABooleanOrBooleanText(string json, bool expected)
    {
        Assert.Equal(expected, JsonRead.Bool(JsonNode.Parse(json)));
    }

    [Theory]
    [InlineData("2")]
    [InlineData("\"maybe\"")]
    [InlineData("null")]
    public void BoolRefusesAnotherValue(string json)
    {
        Assert.Throws<FormatException>(() => JsonRead.Bool(JsonNode.Parse(json)));
    }

    [Fact]
    public void ObjectRefusesAnArray()
    {
        Assert.Throws<FormatException>(() => JsonRead.Object(JsonNode.Parse("[]")));
    }
}
