using System;
using System.Collections.Generic;
using System.Linq;
using BloonBook.Core;
using Xunit;

namespace BloonBook.Tests;

public class BackupNameTests
{
    private static readonly DateTime Time = new(2026, 12, 28, 21, 3, 59);

    [Fact]
    public void SameTimeAndNameInUseGiveANewName()
    {
        var first = BackupName.Next(Time, Array.Empty<string>());
        var second = BackupName.Next(Time, new[] { first });

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void NamesSortByTextInBackupOrder()
    {
        var names = new List<string>();
        for (var i = 0; i < 3; i++)
        {
            names.Add(BackupName.Next(Time, names));
        }
        names.Add(BackupName.Next(Time.AddSeconds(1), names));

        Assert.Equal(names, names.OrderBy(name => name).ToList());
    }
}
