namespace Ibes.TextDistance;

/// <summary>
/// Helpers to compute normalized distance and similarity ratios based on Levenshtein distance.
/// </summary>
public static class Similarity
{
    /// <summary>
    /// Returns the normalized distance in [0,1], defined as distance / max(len(a), len(b)).
    /// Returns 0.0 for two empty strings.
    /// </summary>
    public static double LevenshteinNormalized(string a, string b, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        int d = Levenshtein.Distance(a, b, ignoreCase);
        return CalcNormalized(a, b, d);
    }

    /// <summary>
    /// Returns a similarity ratio in [0,1], defined as 1 - normalized distance.
    /// Returns 1.0 for two empty strings.
    /// </summary>
    public static double LevenshteinRatio(string a, string b, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        int d = Levenshtein.Distance(a, b, ignoreCase);
        return CalcRatio(a, b, d);
    }

    /// <summary>
    /// Returns the normalized distance in [0,1], defined as distance / max(len(a), len(b)).
    /// Returns 0.0 for two empty strings.
    /// </summary>
    public static double DamerauLevenshteinNormalized(string a, string b, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        int d = DamerauLevenshtein.Distance(a, b, ignoreCase);
        return CalcNormalized(a, b, d);
    }

    /// <summary>
    /// Returns a similarity ratio in [0,1], defined as 1 - normalized distance.
    /// Returns 1.0 for two empty strings.
    /// </summary>
    public static double DamerauLevenshteinRatio(string a, string b, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        int d = DamerauLevenshtein.Distance(a, b, ignoreCase);
        return CalcRatio(a, b, d);
    }

    /// <summary>
    /// Returns the normalized distance in [0,1], defined as distance / max(len(a), len(b)).
    /// Returns 0.0 for two empty strings.
    /// </summary>
    public static double UkkonenNormalized(string a, string b, int maxDistance, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        int d = Ukkonen.Distance(a, b, maxDistance, ignoreCase);
        return CalcNormalized(a, b, d);
    }

    /// <summary>
    /// Returns a similarity ratio in [0,1], defined as 1 - normalized distance.
    /// Returns 1.0 for two empty strings.
    /// </summary>
    public static double UkkonenRatio(string a, string b, int maxDistance, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        int d = Ukkonen.Distance(a, b, maxDistance, ignoreCase);
        return CalcRatio(a, b, d);
    }
    private static double CalcNormalized(string a, string b, int distance)            
    {
        int max = Math.Max(a.Length, b.Length);
        if (max == 0) return 0.0;
        return (double)distance / max;
    }

    private static double CalcRatio(string a, string b, int distance)
    {
        int max = Math.Max(a.Length, b.Length);
        if (max == 0) return 1.0;
        return 1.0 - (double)distance / max;
    }



}
