using aoc_2026.Day02;

namespace aoc_2026_tests.Day02
{
    [TestFixture]
    public class Day02SolutionTests
    {
        [TestCase("roygbv", ExpectedResult = 11)]
        [TestCase("vbgyor", ExpectedResult = 30)]
        [TestCase("vvvvvv", ExpectedResult = 35)]
        public int AlgorithmCheckPart1(string puzzleInput)
        {
            // Arrange
            var solution = new Day02Solution();

            // Act
            var result = solution.SolvePart1(puzzleInput);

            // Assert
            return result;
        }

        [TestCase("rybryb", ExpectedResult = 32)]
        [TestCase("vrvbvg", ExpectedResult = 33)]
        [TestCase("groovyyoyo", ExpectedResult = 55)]
        [TestCase("roygbvroygbvroygbv", ExpectedResult = 103)]
        public int AlgorithmCheckPart2(string puzzleInput)
        {
            // Arrange
            var solution = new Day02Solution();

            // Act
            var result = solution.SolvePart2(puzzleInput);

            // Assert
            return result;
        }
    }
};
