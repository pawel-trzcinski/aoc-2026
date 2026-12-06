using aoc_2026.Day01;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026_tests.Day01
{
    [TestFixture]
    public class Day01SolutionTests
    {
        private const string puzzleInput = @"
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
";

        [Test]
        public void AlgorithmCheck()
        {
            // Arrange
            var solution = new Day01Solution();

            // Act
            var result = solution.Solve(puzzleInput);

            // Assert
            Assert.That(result.ThreeMostCommonProduct, Is.EqualTo(186276));
            Assert.That(result.ThreeLeastCommonProduct, Is.EqualTo(193050));
        }
    }
}
