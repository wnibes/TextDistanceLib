using Ibes.TextDistance;
using Xunit;

namespace Ibes.TextDistance.Tests
{
    public class DistanceAlgorithmsTests
    {
        // -----------------------------
        // Levenshtein
        // -----------------------------
        [Theory]
        [InlineData("kitten", "sitting", 3)]
        [InlineData("flaw", "lawn", 2)]
        [InlineData("abc", "abc", 0)]
        [InlineData("", "", 0)]
        [InlineData("a", "", 1)]
        public void LevenshteinComputesCorrectDistance(string first, string second, int expected)
        {
            int result = Levenshtein.Distance(first, second);
            Assert.Equal(expected, result);
        }

        // -----------------------------
        // Damerau (OSA)
        // -----------------------------
        [Theory]
        [InlineData("CA", "AC", 1)]     // reine benachbarte Transposition
        [InlineData("CA", "ABC", 2)]    // Transposition + Insert => 2
        [InlineData("abcd", "acbd", 1)] // typische Transposition
        [InlineData("abc", "abc", 0)]
        public void DamerauComputesCorrectDistance(string first, string second, int expected)
        {
            int result = DamerauLevenshtein.Distance(first, second);
            Assert.Equal(expected, result);
        }


        // -----------------------------
        // Pipeline: Levenshtein
        // -----------------------------
        [Theory]
        [InlineData("kitten", "sitten", 1)]
        [InlineData("abc", "yabc", 1)]
        [InlineData("abc", "abc", 0)]
        public void PipelineLevenshteinComputesCorrectDistance(string first, string second, int expected)
        {
            using var pipeline = new DistancePipeline();
            int result = pipeline.DistanceLevenshtein(first, second);
            Assert.Equal(expected, result);
        }

        // -----------------------------
        // Pipeline: Damerau
        // -----------------------------
        [Theory]
        [InlineData("abcd", "acbd", 1)]
        [InlineData("abc", "abc", 0)]
        [InlineData("ABC", "ACB", 1)]
        public void PipelineDamerauComputesCorrectDistance(string first, string second, int expected)
        {
            using var pipeline = new DistancePipeline();
            int result = pipeline.DistanceDamerauOSA(first, second);
            Assert.Equal(expected, result);
        }

        // -----------------------------
        // Ukkonen (bounded Levenshtein)
        // -----------------------------
        [Fact]
        public void UkkonenRespectsMaximumDistance()
        {
            const string a = "kitten";
            const string b = "sitting";   // echte Distanz = 3

            int resultWithLimitTwo = Ukkonen.Distance(a, b, maxDistance: 2);
            Assert.True(resultWithLimitTwo > 2);

            int resultWithLimitThree = Ukkonen.Distance(a, b, maxDistance: 3);
            Assert.Equal(3, resultWithLimitThree);
        }

        [Theory]
        [InlineData("abc", "abc", 0)]
        [InlineData("abc", "axc", 1)]
        public void UkkonenComputesCorrectDistance(string first, string second, int expected)
        {
            int result = Ukkonen.Distance(first, second, maxDistance: 10);
            Assert.Equal(expected, result);
        }
    }
}
