using System;

namespace BloonBook.Core;

/// <summary>
/// Converts between one total rank and the two ranks that the game keeps.
/// The game keeps a normal rank up to the maximum rank. After it, the game keeps a veteran rank.
/// The game stores veteran rank 1 at the maximum rank, so veteran rank N is total rank max + N - 1.
/// </summary>
public static class RankMath
{
    public readonly record struct Ranks(int Rank, int VeteranRank);

    /// <summary>Splits a total rank. A total below 1 becomes rank 1.</summary>
    public static Ranks Split(int total, int maxRank)
    {
        if (maxRank < 1) throw new ArgumentOutOfRangeException(nameof(maxRank));

        total = Math.Max(total, 1);
        if (total < maxRank) return new Ranks(total, 0);
        return new Ranks(maxRank, total - maxRank + 1);
    }

    /// <summary>Joins the two ranks of the game into one total rank.</summary>
    public static int Join(int rank, int veteranRank, int maxRank)
    {
        if (rank < maxRank) return Math.Max(rank, 1);
        return maxRank + Math.Max(veteranRank - 1, 0);
    }
}
