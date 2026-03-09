namespace Ibes.TextDistance
{
    /// <summary>
    /// Provides an implementation of the Damerau–Levenshtein distance
    /// using the Optimal String Alignment (OSA) variant.
    /// <para>
    /// OSA allows the following edit operations, each with a cost of 1:
    /// insertion, deletion, substitution, and transposition of two
    /// adjacent characters.
    /// </para>
    /// <para>
    /// Unlike unrestricted Damerau–Levenshtein, OSA does not allow
    /// non-adjacent transpositions nor multiple overlapping transpositions.
    /// </para>
    /// <para>
    /// The algorithm runs in O(min(m, n)) space by keeping only
    /// three DP rows (j - 2, j - 1, j).
    /// </para>
    /// </summary>
    public static class DamerauLevenshtein
    {
        /// <summary>
        /// Computes the Damerau–Levenshtein (OSA) distance between two strings.
        /// Adjacent transpositions are treated as a single edit operation.
        /// </summary>
        /// <param name="a">The first input string.</param>
        /// <param name="b">The second input string.</param>
        /// <param name="ignoreCase">
        /// Indicates whether character comparison should ignore case.
        /// </param>
        /// <returns>The edit distance between <paramref name="a"/> and <paramref name="b"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="a"/> or <paramref name="b"/> is <c>null</c>.
        /// </exception>
        public static int Distance(string a, string b, bool ignoreCase = false)
        {
            ArgumentNullException.ThrowIfNull(a, nameof(a));
            ArgumentNullException.ThrowIfNull(b, nameof(b));

            return Distance(a.AsSpan(), b.AsSpan(), ignoreCase);
        }

        /// <summary>
        /// Computes the Damerau–Levenshtein (OSA) distance between two character spans.
        /// </summary>
        /// <param name="a">The first string as a character span.</param>
        /// <param name="b">The second string as a character span.</param>
        /// <param name="ignoreCase">Indicates whether comparisons are case-insensitive.</param>
        /// <returns>The edit distance between the two character spans.</returns>
        /// <remarks>
        /// Since <see cref="ReadOnlySpan{T}"/> cannot be null, this method assumes
        /// that null-handling has already been performed by the string overload.
        /// </remarks>
        public static int Distance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, bool ignoreCase = false)
        {
            // Ensure we always iterate over the smaller span for optimal memory usage.
            Hlp.SwapToShorterFirst(ref a, ref b);

            int m = a.Length;
            int n = b.Length;

            if (m == 0) return n;
            if (n == 0) return m;

            // Allocate three DP rows: previous previous (j-2), previous (j-1), current (j).
            Span<int> prev2 = (m + 1 <= 256) ? stackalloc int[m + 1] : new int[m + 1];
            Span<int> prev1 = (m + 1 <= 256) ? stackalloc int[m + 1] : new int[m + 1];
            Span<int> curr = (m + 1 <= 256) ? stackalloc int[m + 1] : new int[m + 1];

            // Initialize j = 0 row: distance from a[0..i] to empty string.
            for (int i = 0; i <= m; i++)
            {
                prev1[i] = i;
            }


            // main DP loop
            for (int j = 1; j <= n; j++)
            {
                // Rotation: (prev2, prev1, curr) = (prev1, curr, prev2)
                Span<int> tmp = prev2;
                prev2 = prev1;
                prev1 = curr;
                curr = tmp;

                // Initialize first column for current row j
                curr[0] = j;

                char bj = b[j - 1];

                for (int i = 1; i <= m; i++)
                {
                    int cost = Hlp.AreEqual(a[i - 1], bj, ignoreCase) ? 0 : 1;
                    int deletion = prev1[i] + 1;
                    int insertion = curr[i - 1] + 1;
                    int substitution = prev1[i - 1] + cost;

                    int candidate = deletion < insertion ? deletion : insertion;
                    if (substitution < candidate)
                        candidate = substitution;

                    // Adjacent transposition
                    if (i > 1 && j > 1 &&
                        Hlp.AreEqual(a[i - 1], b[j - 2], ignoreCase) &&
                        Hlp.AreEqual(a[i - 2], b[j - 1], ignoreCase))
                    {
                        int transposition = prev2[i - 2] + 1;
                        if (transposition < candidate)
                            candidate = transposition;
                    }

                    curr[i] = candidate;
                }
            }
            return curr[m];
        }

    }
}
