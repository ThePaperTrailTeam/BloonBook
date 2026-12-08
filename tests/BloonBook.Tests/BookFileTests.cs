using System.Text.Json.Nodes;
using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class BookFileTests
{
    [Fact]
    public void WriteThenReadKeepsTheValues()
    {
        var file = new BookFile { GameVersion = "58" };
        file.Set("General", "monkey_money", 1234);
        file.Set("General", "double_cash", true);
        file.Set("Maps", "logs", new JsonObject { ["wins"] = 3 });

        var read = BookFile.Read(file.Write());

        Assert.Equal("58", read.GameVersion);
        Assert.Equal(new[] { "General", "Maps" }, read.Categories);
        Assert.True(read.TryGet("General", "monkey_money", out var money));
        Assert.Equal(1234, money!.GetValue<int>());
        Assert.True(read.TryGet("General", "double_cash", out var cash));
        Assert.True(cash!.GetValue<bool>());
        Assert.True(read.TryGet("Maps", "logs", out var map));
        Assert.Equal(3, map!["wins"]!.GetValue<int>());
    }

    [Fact]
    public void TryGetIsFalseForAMissingEntryOrCategory()
    {
        var file = new BookFile();
        file.Set("General", "trophies", 5);

        Assert.False(file.TryGet("General", "rank", out _));
        Assert.False(file.TryGet("Towers", "trophies", out _));
    }

    [Fact]
    public void WriteCanRunTwice()
    {
        var file = new BookFile();
        file.Set("General", "trophies", 5);

        Assert.Equal(file.Write(), file.Write());
    }

    [Fact]
    public void ReadIgnoresAByteOrderMark()
    {
        var file = new BookFile();
        file.Set("General", "trophies", 5);

        var read = BookFile.Read("﻿" + file.Write());

        Assert.True(read.TryGet("General", "trophies", out _));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("{\"General\": {}}")]
    [InlineData("{\"format\": \"other\", \"version\": 1}")]
    [InlineData("{\"format\": \"bloonbook\"}")]
    public void ReadRefusesAFileOfAnotherShape(string text)
    {
        Assert.Throws<BookFileException>(() => BookFile.Read(text));
    }

    [Fact]
    public void ReadRefusesANewerVersion()
    {
        var text = $"{{\"format\": \"bloonbook\", \"version\": {BookFile.CurrentVersion + 1}, \"categories\": {{}}}}";

        var error = Assert.Throws<BookFileException>(() => BookFile.Read(text));
        Assert.Contains("Update the mod", error.Message);
    }

    [Fact]
    public void ReadSkipsACategoryThatIsNotAnObject()
    {
        var text = "{\"format\": \"bloonbook\", \"version\": 1, \"categories\": {\"General\": 5, \"Maps\": {\"logs\": 1}}}";

        var read = BookFile.Read(text);

        Assert.Equal(new[] { "Maps" }, read.Categories);
    }
}
