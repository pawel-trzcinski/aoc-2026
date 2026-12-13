using aoc_2026.Day08;

namespace aoc_2026_tests.Day08
{
    [TestFixture]
    public class Day08SolutionTests
    {
        [TestCase(@"
Seed: abcde
Password start: 60
Password length: 8
", ExpectedResult = "dceacbed")]
        [TestCase(@"
Seed: abcdefghijk
Password start: 7
Password length: 9
", ExpectedResult = "ghijkacbe")]
        public string CheckPassword(string puzzleInput)
        {
            // Arrange
            var solution = new Day08Solution();

            // Act
            var result = solution.Solve(puzzleInput);

            // Assert
            return result;
        }

        [TestCase(@"
Seed: abcde
Password start: 60
Password length: 8
", false, ExpectedResult = "dceacbed")]
        [TestCase(@"
Seed: abcde
Password start: 60
Password length: 8
", true, ExpectedResult = "edebcaac")]
        [TestCase(@"
Seed: abcdefghijk
Password start: 7
Password length: 9
", false, ExpectedResult = "ghijkacbe")]
        public string CheckPasswordWithReflections(string puzzleInput, bool passwordOverride)
        {
            // Arrange
            var solution = new Day08Solution();

            // Act
            var result = solution.SolveWithReflections(puzzleInput, passwordOverride);

            // Assert
            return result;
        }
    }
};
