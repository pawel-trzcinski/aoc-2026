using aoc_2026.Day11;

namespace aoc_2026_tests.Day11
{

    [TestFixture]
    public class Day11SolutionTests
    {
        private const string puzzleInput = @"
acc = acc + 48 if acc < 460
acc = 1538 - acc
acc = 2109 - acc if acc > 1055
acc = acc + 513
acc = acc + -8 if acc > 1554
acc = 3937 - acc
acc = 4773 - acc if acc > 2385
acc = acc + 1 if acc > 2380
acc = 4765 - acc if acc < 2382
acc = acc + -1 if acc < 2384
acc = 4769 - acc if acc < 2385
acc = acc + -359
";

        private const string possibleInputsString = "412, 415, 416, 421, 422, 423, 424, 429, 430, 433, 438, 441, 442, 447, 448, 449, 450, 455, 456, 459, 460, 463, 464, 469, 470, 471, 472, 477, 478, 481, 486, 489, 490, 495, 496, 497, 498, 503, 504, 507";
        private static readonly long[] possibleInputs = possibleInputsString.Split(", ").Select(s => Convert.ToInt64(s)).ToArray();

        [TestCase(10, "acc = acc + 5", ExpectedResult = 15)]
        [TestCase(10, "acc = acc + -5", ExpectedResult = 5)]
        [TestCase(90, "acc = acc + 10 if acc < 100", ExpectedResult = 100)]
        [TestCase(100, "acc = acc + 10 if acc < 100", ExpectedResult = 100)]
        [TestCase(10, "acc = acc + -5 if acc > 5", ExpectedResult = 5)]
        [TestCase(5, "acc = acc + -5 if acc > 5", ExpectedResult = 5)]
        [TestCase(10, "acc = 100 - acc", ExpectedResult = 90)]
        [TestCase(10, "acc = -100 - acc", ExpectedResult = -110)]
        [TestCase(10, "acc = 100 - acc if acc < 11", ExpectedResult = 90)]
        [TestCase(10, "acc = -100 - acc if acc < 10", ExpectedResult = 10)]
        public long CheckInstruction(long acc, string line)
        {
            // Arrange
            var instruction = Instruction.Parse(line);

            // Act
            long result = instruction.Execute(acc);

            // Assert
            return result;
        }

        [Test]
        public void CheckAlgorithm()
        {
            // Arrange
            var solution = new Day11Solution();

            // Act
            var result = solution.Solve(2026, puzzleInput);

            // Assert
            Assert.That(result, Is.EqualTo(3545));
        }

        [Test]
        public void CheckReverseAlgorithm()
        {
            // Arrange
            var solution = new Day11Solution();

            // Act
            var result = solution.SolveReverse(2026, puzzleInput);

            // Assert
            Assert.That(result, Is.EqualTo(possibleInputsString));
        }

        [Test]
        public void CheckAlgorithmFromReverseValues([ValueSource(nameof(possibleInputs))]long possibleInput)
        {
            // Arrange
            var solution = new Day11Solution();

            // Act
            var result = solution.Solve(possibleInput, puzzleInput);

            // Assert
            Assert.That(result, Is.EqualTo(2026));
        }
    }
}
