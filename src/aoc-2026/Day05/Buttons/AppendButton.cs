using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_2026.Day05.Buttons
{
    public class AppendButton : IButton
    {
        public static Regex ButtonRegex { get; } = new Regex(@"\[(\d+)\]", RegexOptions.Compiled);

        public static Regex GetButtonRegex() => ButtonRegex;

        public static IButton Construct(string input)
        {
            var match = ButtonRegex.Match(input);
            if (!match.Success)
            {
                throw new ArgumentException("Regex does not match", nameof(input));
            }

            return new AppendButton(Convert.ToInt32(match.Groups[1].Value));
        }

        private readonly int a;

        public AppendButton(int a)
        {
            this.a = a;
        }

        public int AlterDisplay(int display)
        {
            if (display == 0)
            {
                return a;
            }

            return display * 10 + a;
        }
    }
}
