using aoc_2026.Day05.Buttons;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026_tests.Day05.Buttons
{
    [TestFixture]
    public class ReplaceButtonTests
    {
        [TestCase(101, 1, 8, ExpectedResult = 808)]
        [TestCase(0, 0, 8, ExpectedResult = 8)]
        public int Altering(int display, int a, int b)
        {
            // Arrange
            var button = new ReplaceButton(a, b);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }

        [TestCase(101, "[1->8]", ExpectedResult = 808)]
        [TestCase(0, "[0->8]", ExpectedResult = 8)]
        public int Constructing(int display, string input)
        {
            // Arrange
            var button = ReplaceButton.Construct(input);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }
    }
}
