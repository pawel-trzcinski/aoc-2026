using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_2026.Day05.Buttons
{
    public class ReplaceButton : IButton
    {
        public static Regex ButtonRegex { get; } = new Regex(@"\[(\d+)->(\d+)\]", RegexOptions.Compiled);

        public static Regex GetButtonRegex() => ButtonRegex;

        public static IButton Construct(string input)
        {
            var match = ButtonRegex.Match(input);
            if (!match.Success)
            {
                throw new ArgumentException("Regex does not match", nameof(input));
            }

            return new ReplaceButton(Convert.ToInt32(match.Groups[1].Value), Convert.ToInt32(match.Groups[2].Value));
        }

        private readonly int a;
        private readonly int b;
        private readonly char aChar;
        private readonly char bChar;

        public ReplaceButton(int a, int b)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(a);
            ArgumentOutOfRangeException.ThrowIfNegative(b);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(a, 9);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(b, 9);

            this.a = a;
            this.b = b;

            aChar = Convert.ToChar(a.ToString()[0]);
            bChar = Convert.ToChar(b.ToString()[0]);
        }

        public int AlterDisplay(int display)
        {
            return Convert.ToInt32(display.ToString().Replace(aChar, bChar));
        }
    }
}
