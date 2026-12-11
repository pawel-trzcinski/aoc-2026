using aoc_2026.Day07;

namespace aoc_2026_tests.Day07
{
    [TestFixture]
    public class Day06SolutionTests
    {
        [TestCase(@"
A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
", ExpectedResult = "10185,13797")]
        public string CheckShovel(string puzzleInput)
        {
            // Arrange
            var solution = new Day07Solution();

            // Act
            var result = solution.Solve(puzzleInput, "SHOVEL");

            // Assert
            return result;
        }
    }
};
