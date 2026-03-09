using System.Runtime.CompilerServices;

namespace Ibes.TextDistance
{
    /// <summary>
    /// Provides basic processing helpers used by distance algorithms,
    /// such as span swapping and character comparison.
    /// </summary>
    public static class Hlp
    {
        /// <summary>
        /// Swaps two read-only character spans by reference.
        /// </summary>
        /// <param name="a">Reference to the first span which will receive the second span's value.</param>
        /// <param name="b">Reference to the second span which will receive the first span's value.</param>
        public static void Swap(ref ReadOnlySpan<char> a, ref ReadOnlySpan<char> b)
        {
            ReadOnlySpan<char> temp = a;
            a = b;
            b = temp;
        }

        /// <summary>
        /// Ensures the shorter span is placed first by swapping when necessary.
        /// </summary>
        /// <param name="a">Reference to the first span; will hold the shorter span after the call.</param>
        /// <param name="b">Reference to the second span; will hold the longer span after the call.</param>
        public static void SwapToShorterFirst(ref ReadOnlySpan<char> a, ref ReadOnlySpan<char> b)
        {
            if (a.Length > b.Length) Hlp.Swap(ref a, ref b);
        }

        /// <summary>
        /// Compares two characters for equality, optionally using case-insensitive comparison.
        /// </summary>
        /// <param name="x">The first character.</param>
        /// <param name="y">The second character.</param>
        /// <param name="ignoreCase">Whether comparison ignores case.</param>
        /// <returns><c>true</c> if the characters match; otherwise <c>false</c>.</returns> 
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool AreEqual(char x, char y, bool ignoreCase)
        {
            if (x == y) return true;
            if (!ignoreCase) return false;
            return char.ToUpperInvariant(x) == char.ToUpperInvariant(y)
            || char.ToLowerInvariant(x) == char.ToLowerInvariant(y);
        }

    }
}
