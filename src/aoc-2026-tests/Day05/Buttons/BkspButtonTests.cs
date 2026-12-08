using aoc_2026.Day05.Buttons;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026_tests.Day05.Buttons
{
    [TestFixture]
    public class BkspButtonTests
    {
        [TestCase(26, ExpectedResult = 2)]
        [TestCase(2, ExpectedResult = 0)]
        public int Altering(int display)
        {
            // Arrange
            var button = new BkspButton();

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }

        [TestCase(26, "[bksp]", ExpectedResult = 2)]
        [TestCase(2, "[bksp]", ExpectedResult = 0)]
        public int Constructing(int display, string input)
        {
            // Arrange
            var button = BkspButton.Construct(input);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }
    }
}
