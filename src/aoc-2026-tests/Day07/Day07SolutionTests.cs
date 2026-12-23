using aoc_2026.Day07;
using aoc_2026.Day07.Solvers.LineBased;

namespace aoc_2026_tests.Day07
{
    [TestFixture]
    public class Day07SolutionTests
    {
        [TestCase(@"
A is at 10606,13707
XXX is at 10606,13707
B is +17,-161 from XXX
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B

ABC is between XXX and G
DEF is between C and XXX
XXX is 2,3 from SHOVEL

FA is between FB and FC
FA is between FB and FXXX

GA is between GB and GC
GA is between GC and GYYYY
")]
        public void SanitizationCheck(string puzzleInput)
        {
            // Arrange

            // Act
            var result = Sanitizer.SanitizeInput(puzzleInput);

            // Assert
            Assert.That(result, Does.Not.Contain("XXX is at 10606,13707"));

            Assert.That(result, Does.Not.Contain("ABC is between XXX and G"));
            Assert.That(result, Does.Not.Contain("DEF is between C and XXX"));
            Assert.That(result, Does.Not.Contain("XXX is 2,3 from SHOVEL"));
            Assert.That(result, Does.Contain("ABC is between A and G"));
            Assert.That(result, Does.Contain("DEF is between C and A"));
            Assert.That(result, Does.Contain("A is 2,3 from SHOVEL"));

            Assert.That(result, Does.Contain("FA is between FB and FC"));
            Assert.That(result, Does.Contain("GA is between GB and GC"));
            Assert.That(result, Does.Not.Contain("FA is betweem FB and FXXX"));
            Assert.That(result, Does.Not.Contain("GA is betweem GC and GYYYY"));
        }

        [TestCase(@"
A is at 10606,13707
XXX is at 10606,13707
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
            var result = solution.Solve(puzzleInput, "SHOVEL", out _);

            // Assert
            return result;
        }

        [TestCase(@"
A is at 10606,13707
XXX is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
", ExpectedResult = "10185,13797")]
        public string CheckShovelWithLines(string puzzleInput)
        {
            // Arrange

            // Act
            var result = LineBasedSolver.Solve(puzzleInput, "SHOVEL");

            // Assert
            return result;
        }
    }
};
