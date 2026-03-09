using Ibes.TextDistance;
using System.Runtime.CompilerServices;

namespace Ibes.TextDistance;

/// <summary>
/// Gibt die verfügbaren Distanzalgorithmen an, die von der Pipeline unterstützt werden.
/// </summary>
public enum DistanceAlgorithm
{
    /// <summary>
    /// Klassischer Levenshtein-Abstand (Einfügen, Löschen, Ersetzen).
    /// </summary>
    Levenshtein,

    /// <summary>
    /// Damerau–Levenshtein mit Einschränkung auf benachbarte Transpositionen (Optimal String Alignment).
    /// </summary>
    DamerauOSA
}

/// <summary>
/// Pipeline für viele Distanzberechnungen mit Buffer-Reuse.
/// Thread-affin (nicht threadsafe). Für Parallelisierung mehrere Instanzen verwenden.
/// </summary>
public sealed class DistancePipeline : IDisposable
{
    private int[]? _rowA;
    private int[]? _rowB;
    private int[]? _rowC; // für OSA (dritte Zeile)
    private int _cap;

    /// <summary>
    /// Free's the internal used buffers.
    /// </summary>
    public void Dispose()
    {
        _rowA = _rowB = _rowC = null;
        _cap = 0;
    }

    /// <summary>Batch-API: schreibt Resultate in bereitgestellten Output-Span.</summary>
    public void ComputeBatch(
        IReadOnlyList<(string a, string b)> pairs,
        Span<int> results,
        DistanceAlgorithm algorithm = DistanceAlgorithm.Levenshtein,
        bool ignoreCase = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pairs, nameof(pairs));
        if (results.Length < pairs.Count) throw new ArgumentException("results too small", nameof(results));

        for (int idx = 0; idx < pairs.Count; idx++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (a, b) = pairs[idx];
            results[idx] = algorithm switch
            {
                DistanceAlgorithm.Levenshtein => DistanceLevenshtein(a.AsSpan(), b.AsSpan(), ignoreCase),
                DistanceAlgorithm.DamerauOSA => DistanceDamerauOSA(a.AsSpan(), b.AsSpan(), ignoreCase),
                _ => throw new ArgumentOutOfRangeException(nameof(algorithm))
            };
        }
    }

    /// <summary>Levenshtein mit 2 Zeilen, Buffer-Reuse.</summary>
    public int DistanceLevenshtein(ReadOnlySpan<char> a, ReadOnlySpan<char> b, bool ignoreCase = false)
    {
        if (a.Length > b.Length)
        {
            // (a, b) = (b, a);
            ReadOnlySpan<char> c = a;
            a = b; b = c;
        }
        int m = a.Length, n = b.Length;
        if (m == 0) return n;
        if (n == 0) return m;

        EnsureCapacity(m + 1, requireThreeRows: false);
        var prev = _rowA!;
        var curr = _rowB!;

        for (int i = 0; i <= m; i++) prev[i] = i;
        for (int j = 1; j <= n; j++)
        {
            curr[0] = j;
            char bj = b[j - 1];
            for (int i = 1; i <= m; i++)
            {
                int cost = Eq(a[i - 1], bj, ignoreCase) ? 0 : 1;
                int deletion = prev[i] + 1;
                int insertion = curr[i - 1] + 1;
                int substitution = prev[i - 1] + cost;

                int val = deletion < insertion ? deletion : insertion;
                if (substitution < val) val = substitution;
                curr[i] = val;
            }
            // swap
            var t = prev; prev = curr; curr = t;
        }
        return prev[m];
    }

    /// <summary>Damerau–Levenshtein (OSA) mit 3 Zeilen, Buffer-Reuse.</summary>
    public int DistanceDamerauOSA(ReadOnlySpan<char> a, ReadOnlySpan<char> b, bool ignoreCase = false)
    {
        // Ensure we always iterate over the smaller span for optimal memory usage.
        Hlp.SwapToShorterFirst(ref a, ref b);

        int m = a.Length;
        int n = b.Length;
        if (m == 0) return n;
        if (n == 0) return m;

        EnsureCapacity(m + 1, requireThreeRows: true);
        var prev2 = _rowA!;
        var prev1 = _rowB!;
        var curr = _rowC!;

        for (int i = 0; i <= m; i++) prev1[i] = i;

        for (int j = 1; j <= n; j++)
        {
            curr[0] = j;
            char bj = b[j - 1];

            for (int i = 1; i <= m; i++)
            {
                int cost = Eq(a[i - 1], bj, ignoreCase) ? 0 : 1;
                int deletion = prev1[i] + 1;
                int insertion = curr[i - 1] + 1;
                int substitution = prev1[i - 1] + cost;

                int val = deletion < insertion ? deletion : insertion;
                if (substitution < val) val = substitution;

                if (i > 1 && j > 1 &&
                    Eq(a[i - 1], b[j - 2], ignoreCase) &&
                    Eq(a[i - 2], b[j - 1], ignoreCase))
                {
                    int transposition = prev2[i - 2] + 1;
                    if (transposition < val) val = transposition;
                }

                curr[i] = val;
            }

            // rotate: prev2 <- prev1, prev1 <- curr
            var t = prev2; prev2 = prev1; prev1 = curr; curr = t;
        }

        return prev1[m];
    }

    private void EnsureCapacity(int needed, bool requireThreeRows)
    {
        if (needed <= _cap && (!requireThreeRows || _rowC is not null)) return;

        if (_cap < needed)
        {
            _rowA = new int[needed];
            _rowB = new int[needed];
            _cap = needed;
        }
        if (requireThreeRows && _rowC is null)
            _rowC = new int[Math.Max(needed, 2)];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Eq(char x, char y, bool ignoreCase)
    {
        if (x == y) return true;
        if (!ignoreCase) return false;
        return char.ToUpperInvariant(x) == char.ToUpperInvariant(y)
            || char.ToLowerInvariant(x) == char.ToLowerInvariant(y);
    }
}
