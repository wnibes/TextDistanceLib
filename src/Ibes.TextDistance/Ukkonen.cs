using System.Runtime.CompilerServices;

namespace Ibes.TextDistance;

/// <summary>
/// Ukkonen-Banding für Levenshtein-Distanz mit frühem Abbruch.
/// Rechnet nur Zellen innerhalb eines ±k-Bandes. Bricht ab, wenn Distanz > k.
/// </summary>
public static class Ukkonen
{
    /// <summary>
    /// Versucht die Distanz mit Maxdistanz k zu berechnen.
    /// Gibt true zurück, wenn Distanz ≤ k; sonst false (früher Abbruch).
    /// </summary>
    public static bool TryDistance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, int k, out int distance, bool ignoreCase = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);
        // Heuristik: wenn Längendifferenz größer als k, kann die Distanz k nicht unterschreiten
        int m = a.Length, n = b.Length;
        if (Math.Abs(m - n) > k)
        {
            distance = k + 1;
            return false;
        }

        if (m > n)
        {
            //(a, b, m, n) = (b, a, n, m); // m <= n
            ReadOnlySpan<char> c = a; a = b; b = c;
            int ibuf = n; n = m; m = ibuf;
        }

        if (m == 0)
        {
            distance = n <= k ? n : k + 1;
            return n <= k;
        }

        int INF = k + 1;

        Span<int> prev = m + 1 <= 256 ? stackalloc int[m + 1] : new int[m + 1];
        Span<int> curr = m + 1 <= 256 ? stackalloc int[m + 1] : new int[m + 1];

        // Init: erste Zeile (j=0)
        for (int i = 0; i <= m; i++)
            prev[i] = (i <= k) ? i : INF;

        for (int j = 1; j <= n; j++)
        {
            // curr[0]
            curr[0] = (j <= k) ? j : INF;

            // Bandgrenzen (Ukkonen)
            int iStart = Math.Max(1, j - k);
            int iEnd = Math.Min(m, j + k);

            // linkes Randkissen für iStart-1
            if (iStart > 1) curr[iStart - 1] = INF;

            int rowMin = curr[0];

            char bj = b[j - 1];

            for (int i = iStart; i <= iEnd; i++)
            {
                int cost = Hlp.AreEqual(a[i - 1], bj, ignoreCase) ? 0 : 1;

                int deletion = prev[i] + 1;   // aus a löschen
                int insertion = curr[i - 1] + 1;   // in a einfügen
                int substitution = prev[i - 1] + cost;

                int val = deletion < insertion ? deletion : insertion;
                if (substitution < val) val = substitution;

                curr[i] = val;
                if (val < rowMin) rowMin = val;
            }

            // Früher Abbruch, wenn komplette Zeile > k
            if (rowMin > k)
            {
                distance = INF;
                return false;
            }

            // swap rows
            var tmp = prev; prev = curr; curr = tmp;
        }

        distance = prev[m];
        return distance <= k;
    }

    /// <summary>
    /// Bequemer Wrapper: gibt Distanz zurück; wenn >k, dann int.MaxValue (signalisiert "abgebrochen").
    /// </summary>
    public static int Distance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, int maxDistance, bool ignoreCase = false)
        => TryDistance(a, b, maxDistance, out int d, ignoreCase) ? d : int.MaxValue;


}
