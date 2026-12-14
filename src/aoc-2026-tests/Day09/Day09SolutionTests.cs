using aoc_2026.Day09;

namespace aoc_2026_tests.Day09
{
    [TestFixture]
    public class Day09SolutionTests
    {
        [TestCase(@"
...#..
......
F...F.
L..7..
......
...#..
", @"
########
#F-7#F7#
#L.....#
#F..JF.#
#L..7..#
#F.....#
#L-J#LJ#
########
")]
        [TestCase(@"
..........
.|.F..|...
..|....-..
...L.F-..J
L...#...-.
.....-...|
..7#L..|..
|.........
..||..-.-.
..........
", @"     
############
#F7F-.....7#
#|||F..|L..#
#..||FJL-..#
#...LJF-..J#
#L..7#L..-7#
#F..JF-.F7|#
#|F7#L..|||#
#|||F...JLJ#
#||||..---7#
#LJLJL----J#
############
")]
        public void CheckSimpleResolver(string puzzleInput, string expectedResult)
        {
            // Arrange
            Console.WriteLine(puzzleInput);

            // Act
            var result = Day09Solution.PrintDeducedTraces(puzzleInput, true);
            Console.WriteLine(result);

            // Assert
            Assert.That(result.Trim(), Is.EqualTo(expectedResult.Trim()));
        }

        [TestCase(@"
...#..
......
F...F.
L..7..
......
...#..
", @"
########
#F-7#F7#
#L7|FJ|#
#FJLJFJ#
#L7F7L7#
#FJ|L7|#
#L-J#LJ#
########
")]
        [TestCase(@"
..........
.|.F..|...
..|....-..
...L.F-..J
L...#...-.
.....-...|
..7#L..|..
|.........
..||..-.-.
..........
", @"     
############
#F7F-7F7F-7#
#|||FJ||L7|#
#||||FJL-J|#
#|LJLJF---J#
#L--7#L---7#
#F--JF-7F7|#
#|F7#L7||||#
#|||F7|LJLJ#
#|||||L---7#
#LJLJL----J#
############
")]
        public void CheckFullResolver(string puzzleInput, string expectedResult)
        {
            // Arrange
            Console.WriteLine(puzzleInput);

            // Act
            var result = Day09Solution.PrintDeducedTraces(puzzleInput, false);
            Console.WriteLine(result);

            // Assert
            Assert.That(result.Trim(), Is.EqualTo(expectedResult.Trim()));
        }

        [TestCase(@"
F-7#F7
L.....
F..JF.
L..7..
F.....
L-J#LJ
", ExpectedResult = "290521")]
        [TestCase(@"
F-7
|#|
L-J
", ExpectedResult = "50104")]
        [TestCase(@"
F7F-.....7
|||F..|L..
..||FJL-..
...LJF-..J
L..7#L..-7
F..JF-.F7|
|F7#L..|||
|||F...JLJ
||||..---7
LJLJL----J
", ExpectedResult = "1853455")]
        public string CheckTimeCounterForimpleSolved(string puzzleInput)
        {
            // Arrange
            var solution = new Day09Solution();

            // Act
            var result = new Day09Solution().Solve(puzzleInput, true);

            // Assert
            return result;
        }

        [TestCase(@"
F-7#F7
L.....
F..JF.
L..7..
F.....
L-J#LJ
", ExpectedResult = "662985")]
        [TestCase(@"
F-7
|#|
L-J
", ExpectedResult = "50104")]
        [TestCase(@"
F7F-.....7
|||F..|L..
..||FJL-..
...LJF-..J
L..7#L..-7
F..JF-.F7|
|F7#L..|||
|||F...JLJ
||||..---7
LJLJL----J
", ExpectedResult = "2663193")]
        public string CheckTimeCounterForFullSolved(string puzzleInput)
        {
            // Arrange
            var solution = new Day09Solution();

            // Act
            var result = new Day09Solution().Solve(puzzleInput, false);

            // Assert
            return result;
        }

        [TestCase(@"
...#..
......
F...F.
L..7..
......
...#..
", ExpectedResult = "290521")]
        [TestCase(@"
..........
.|.F..|...
..|....-..
...L.F-..J
L...#...-.
.....-...|
..7#L..|..
|.........
..||..-.-.
..........
", ExpectedResult = "1853455")]
        public string CheckTimeCounterForUnsolved(string puzzleInput)
        {
            // Arrange
            var solution = new Day09Solution();

            // Act
            var result = new Day09Solution().Solve(puzzleInput, true);

            // Assert
            return result;
        }
    }
}
