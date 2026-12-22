using aoc_2026.Day12;

namespace aoc_2026_tests.Day12
{
    [TestFixture]
    public class Day12SolutionTests
    {
        [Test]
        public void CheckAlgorithm()
        {
            // Arrange
            var solution = new Day12Solution();

            // Act
            var result = solution.Solve("xxx").Result;

            // Assert
            Assert.That(result, Is.EqualTo("x"));
        }
    }
}
