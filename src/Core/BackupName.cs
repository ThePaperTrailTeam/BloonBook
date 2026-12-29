using System;
using System.Collections.Generic;
using System.Globalization;

namespace BloonBook.Core;

/// <summary>
/// Makes the name of a backup file. Two imports in the same second must not
/// use the same name, or the second backup replaces the first one. The
/// sequence number at the end keeps the names in time order when they are
/// sorted as text, which is how the mod finds the oldest backups.
/// </summary>
public static class BackupName
{
    public static string Next(DateTime time, IEnumerable<string> namesInUse)
    {
        var used = new HashSet<string>(namesInUse);
        var stamp = time.ToString("yyyy-MM-dd-HHmmss", CultureInfo.InvariantCulture);
        for (var sequence = 1; ; sequence++)
        {
            var name = $"backup-{stamp}-{sequence:D3}.json";
            if (!used.Contains(name)) return name;
        }
    }
}
