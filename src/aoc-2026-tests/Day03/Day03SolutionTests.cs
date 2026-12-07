using aoc_2026.Day03;

namespace aoc_2026_tests.Day03
{
    [TestFixture]
    public class Day03SolutionTests
    {
        [TestCase(@"
#...#
.....
.....
.....
#...#", false, ExpectedResult = 1)]
        [TestCase(@"
.#..#
.....
.....
.#..#
.....", false, ExpectedResult = 1)]
        [TestCase(@"
.....
.....
.##..
.##..
.....", false, ExpectedResult = 1)]
        [TestCase(@"
#.###
.##.#
##.##
.#.#.
.##.#", false, ExpectedResult = 1)]
        [TestCase(@"
#..#
.##.
.##.
#..#", false, ExpectedResult = 2)]
        [TestCase(@"
#...#
.....
..#.#
.....
#.#.#", false, ExpectedResult = 2)]
        [TestCase(@"
#...#..
.......
..#...#
.......
#...#..
.......
..#...#", false, ExpectedResult = 2)]
        [TestCase(@"
.##..
.##.#
.....
#.##.
..##.", false, ExpectedResult = 2)]
        [TestCase(@"
#.#.#
.....
#.#.#
.....
#.#.#", false, ExpectedResult = 5)]
        [TestCase(@"
#####
#####
#####
#####
#####", false, ExpectedResult = 30)]

        [TestCase(@"
#...#
.....
.....
.....
#...#", true, ExpectedResult = 1)]
        [TestCase(@"
.#...
....#
.....
#....
...#.", true, ExpectedResult = 1)]
        [TestCase(@"
..#..
.....
#...#
.....
..#..", true, ExpectedResult = 1)]
        [TestCase(@"
....#..
.......
#......
.......
......#
.......
..#....", true, ExpectedResult = 1)]
        [TestCase(@"
#..#..#
.......
.......
#..#..#
.......
.......
#..#..#", true, ExpectedResult = 6)]
        [TestCase(@"
..#....
....#..
.#....#
...#...
#....#.
..#....
....#..", true, ExpectedResult = 6)]
        [TestCase(@"
#.###
.##.#
##.##
.#.#.
.##.#", true, ExpectedResult = 5)]
        [TestCase(@"
#######
#######
#######
#######
#######
#######
#######", true, ExpectedResult = 196)]

        public int AlgorithmCheck(string puzzleInput, bool includeRotation)
        {
            // Arrange
            var solution = new Day03Solution();

            // Act
            var result = solution.Solve(puzzleInput, includeRotation);

            // Assert
            return result;
        }
    }
};
