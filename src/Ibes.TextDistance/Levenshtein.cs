using System.Runtime.CompilerServices;

namespace Ibes.TextDistance;

/// <summary>
/// Provides methods to compute the classic Levenshtein edit distance between two strings.
/// Uses a memory-optimized dynamic programming approach with two rows (O(min(m,n)) memory).
/// </summary>
public static class Levenshtein
{
    /// <summary>
    /// Computes the Levenshtein distance between two strings using ordinal comparison.
    /// </summary>
    /// <param name="a">First string.</param>
    /// <param name="b">Second string.</param>
    /// <param name="ignoreCase">If true, uses ordinal ignore-case comparison.</param>
    /// <returns>Edit distance (0..max(len(a), len(b))).</returns>
    public static int Distance(string a, string b, bool ignoreCase = false)
    {
        //if (a is null) throw new ArgumentNullException(nameof(a));
        //if (b is null) throw new ArgumentNullException(nameof(b));
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        return Distance(a.AsSpan(), b.AsSpan(), ignoreCase);
    }

    /// <summary>
    /// Computes the Levenshtein distance between two spans of characters using ordinal comparison.
    /// </summary>
    /// <param name="a">First span.</param>
    /// <param name="b">Second span.</param>
    /// <param name="ignoreCase">If true, uses ordinal ignore-case comparison.</param>
    /// <returns>Edit distance.</returns>
    public static int Distance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, bool ignoreCase = false)
    {
        // Ensure we always iterate over the smaller span for optimal memory usage.
        Hlp.SwapToShorterFirst(ref a, ref b);

        int m = a.Length;
        int n = b.Length;

        if (m == 0) return n;
        if (n == 0) return m;

        // Allocate two rows
        Span<int> prev = m + 1 <= 256 ? stackalloc int[m + 1] : new int[m + 1];
        Span<int> curr = m + 1 <= 256 ? stackalloc int[m + 1] : new int[m + 1];

        for (int i = 0; i <= m; i++) prev[i] = i;

        for (int j = 1; j <= n; j++)
        {
            curr[0] = j;
            char bj = b[j - 1];
            for (int i = 1; i <= m; i++)
            {
                int cost = Hlp.AreEqual(a[i - 1], bj, ignoreCase) ? 0 : 1;
                int deletion = prev[i] + 1;       // delete from a
                int insertion = curr[i - 1] + 1;  // insert into a
                int substitution = prev[i - 1] + cost;
                int candidate = deletion < insertion ? deletion : insertion;
                if (substitution < candidate) candidate = substitution;
                curr[i] = candidate;
            }
            // swap rows
            var tmp = prev; prev = curr; curr = tmp;
        }

        return prev[m];
    }


}
