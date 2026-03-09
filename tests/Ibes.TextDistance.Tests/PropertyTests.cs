using FsCheck;
using FsCheck.Xunit;

namespace Ibes.TextDistance.Tests;

public class PropertyTests
{
    private static int D(string a, string b) => Levenshtein.Distance(a, b);

    [Property(MaxTest = 200)]
    public bool NonNegativityHolds(NonNull<string> a, NonNull<string> b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        return D(a.Get, b.Get) >= 0;
    }


    [Property(MaxTest = 200)]
    public bool IdentityOfIndiscerniblesHolds(NonNull<string> a)
    {
        ArgumentNullException.ThrowIfNull(a);
        return D(a.Get, a.Get) == 0;
    }

    [Property(MaxTest = 200)]
    public bool SymmetryHolds(NonNull<string> a, NonNull<string> b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        return D(a.Get, b.Get) == D(b.Get, a.Get);
    }


    [Property(MaxTest = 100)]
    public bool TriangleInequalityHolds(NonNull<string> a, NonNull<string> b, NonNull<string> c)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        ArgumentNullException.ThrowIfNull(c);
        string x = a.Get; string y = b.Get; string z = c.Get;
        return D(x, z) <= D(x, y) + D(y, z);
    }

    [Property(MaxTest = 150)]
    public bool PrefixCaseHolds(NonNull<string> a, NonNull<string> b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        // If a is a prefix of a+b, then distance equals |b|
        string x = a.Get;
        string y = b.Get;
        string concat = x + y;
        return D(x, concat) == y.Length;
    }

    [Property(MaxTest = 100)]
    public bool CaseInsensitiveUpperLowerEquivalence(NonNull<string> a)
    {
        ArgumentNullException.ThrowIfNull(a);
        string x = a.Get;
        return Levenshtein.Distance(x, x.ToUpperInvariant(), ignoreCase: true) == 0 && Levenshtein.Distance(x, x.ToUpperInvariant().ToLower(System.Globalization.CultureInfo.CurrentCulture), ignoreCase: true) == 0;
    }
}
