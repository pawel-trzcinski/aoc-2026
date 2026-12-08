using aoc_2026.Day05.Buttons;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026_tests.Day05.Buttons
{
    [TestFixture]
    public class MultiplyButtonTests
    {
        [TestCase(0, 11, ExpectedResult = 0)]
        [TestCase(123, 11, ExpectedResult = 1353)]
        public int Altering(int display, int a)
        {
            // Arrange
            var button = new MultiplyButton(a);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }

        [TestCase(0, "[*11]", ExpectedResult = 0)]
        [TestCase(123, "[*11]", ExpectedResult = 1353)]
        public int Constructing(int display, string input)
        {
            // Arrange
            var button = MultiplyButton.Construct(input);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }
    }
}
