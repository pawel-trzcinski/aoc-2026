using aoc_2026.Day05.Buttons;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026_tests.Day05.Buttons
{
    [TestFixture]
    public class AppendButtonTests
    {
        [TestCase(0, 3, ExpectedResult = 3)]
        [TestCase(3, 3, ExpectedResult = 33)]
        public int Altering(int display, int a)
        {
            // Arrange
            var button = new AppendButton(a);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }

        [TestCase(0, "[3]", ExpectedResult = 3)]
        [TestCase(3, "[3]", ExpectedResult = 33)]
        public int Constructing(int display, string input)
        {
            // Arrange
            var button = AppendButton.Construct(input);

            // Act
            var result = button.AlterDisplay(display);

            // Assert
            return result;
        }
    }
}
