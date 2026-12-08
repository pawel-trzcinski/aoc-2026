using aoc_2026.Day05.Buttons;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026_tests.Day05.Buttons
{
    [TestFixture]
    public class OctButtonTests
    {
        [TestCase(123, ExpectedResult = 173)]
        [TestCase(173, ExpectedResult = 255)]
        public int Altering(int display)
        {
            // Arrange
            var button = new OctButton();

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }

        [TestCase(123, "[oct]", ExpectedResult = 173)]
        [TestCase(173, "[oct]", ExpectedResult = 255)]
        public int Constructing(int display, string input)
        {
            // Arrange
            var button = OctButton.Construct(input);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }
    }
}
