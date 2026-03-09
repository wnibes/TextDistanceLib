using FluentAssertions;
using System.Runtime.CompilerServices;
using Xunit;

[assembly: InternalsVisibleToAttribute("Xunit")]
namespace Ibes.TextDistance.Tests;

public class LevenshteinTests
{
    [Theory]
    [InlineData("", "", 0)]
    [InlineData("", "abc", 3)]
    [InlineData("abc", "", 3)]
    [InlineData("kitten", "sitting", 3)]
    [InlineData("flaw", "lawn", 2)]
    [InlineData("Saturday", "Sunday", 3)]
    [InlineData("gumbo", "gambol", 2)]
    [InlineData("book", "back", 2)]
    public void DistanceKnownExamplesShouldMatch(string a, string b, int expected)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        Levenshtein.Distance(a, b).Should().Be(expected);
    }

    [Fact]
    public void DistanceEqualStringsShouldBeZero()
    {
        Levenshtein.Distance("same", "same").Should().Be(0);
    }

    [Fact]
    public void DistanceTranspositionShouldBeTwoForClassicLevenshtein()
    {
        // Note: Classic Levenshtein counts transposition as two edits
        Levenshtein.Distance("ab", "ba").Should().Be(2);
    }

    [Fact]
    public void DistanceCaseSensitivity()
    {
        Levenshtein.Distance("a", "A").Should().Be(1);
        Levenshtein.Distance("a", "A", ignoreCase: true).Should().Be(0);
        Levenshtein.Distance("HELLO", "hello").Should().Be(5);
        Levenshtein.Distance("Hello", "hello", ignoreCase: true).Should().Be(0);
    }

    [Fact]
    public void DistanceUmlautsOrdinal()
    {
        // Ordinal: "straße" vs "strasse" -> 'ß' vs 'ss' typically requires 2 edits
        Levenshtein.Distance("straße", "strasse").Should().Be(2);
    }

    [Fact]
    public void DistanceEmojiShouldWork()
    {
        Levenshtein.Distance("😀", "😃").Should().Be(1);
        Levenshtein.Distance("hello😀", "hello😃").Should().Be(1);
    }

    [Theory]
    [InlineData("flaw", "lawn", 0.5)]
    [InlineData("", "", 0.0)]
    public void NormalizedDistanceShouldBeExpected(string a, string b, double expected)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        Similarity.LevenshteinNormalized(a, b).Should().BeApproximately(expected, 1e-9);
    }

    [Theory]
    [InlineData("flaw", "lawn", 0.5)]
    [InlineData("", "", 1.0)]
    public void SimilarityRatioShouldBeExpected(string a, string b, double expected)
    {
        ArgumentNullException.ThrowIfNull(a, nameof(a));
        ArgumentNullException.ThrowIfNull(b, nameof(b));
        Similarity.LevenshteinRatio(a, b).Should().BeApproximately(expected, 1e-9);
    }
}
