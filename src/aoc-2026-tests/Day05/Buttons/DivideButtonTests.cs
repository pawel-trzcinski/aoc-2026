using aoc_2026.Day05.Buttons;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026_tests.Day05.Buttons
{
    [TestFixture]
    public class DivideButtonTests
    {
        [TestCase(118, 7, ExpectedResult = 16)]
        [TestCase(16, 7, ExpectedResult = 2)]
        public int Altering(int display, int a)
        {
            // Arrange
            var button = new DivideButton(a);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }

        [TestCase(118, "[/7]", ExpectedResult = 16)]
        [TestCase(16, "[/7]", ExpectedResult = 2)]
        public int Constructing(int display, string input)
        {
            // Arrange
            var button = DivideButton.Construct(input);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }
    }
}
