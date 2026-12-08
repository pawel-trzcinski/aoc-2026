using aoc_2026.Day05;

namespace aoc_2026_tests.Day05
{
    [TestFixture]
    public class Day05SolutionTests
    {
        [TestCase("[9] [*9] [/2] [1->9] [oct] [bksp]", ExpectedResult = 4268)]
        public int CombinatoricsCheck(string puzzleInput)
        {
            // Arrange
            var solution = new Day05Solution();

            // Act
            var result = solution.SolveCombinatorics(puzzleInput);

            // Assert
            return result;
        }

        [TestCase("[9] [*9] [/2] [1->9] [oct] [bksp]", ExpectedResult = 35332647)]
        public int TreeTraversalCheck(string puzzleInput)
        {
            // Arrange
            var solution = new Day05Solution();

            // Act
            var result = solution.SolveTreeTraversal(puzzleInput);

            // Assert
            return result;
        }
    }
};
