using Microsoft.VisualBasic;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_2026.Day05.Buttons
{
    public class OctButton : IButton
    {
        public static Regex ButtonRegex { get; } = new Regex(@"\[oct\]", RegexOptions.Compiled);

        public static Regex GetButtonRegex() => ButtonRegex;

        public static IButton Construct(string input)
        {
            var match = ButtonRegex.Match(input);
            if (!match.Success)
            {
                throw new ArgumentException("Regex does not match", nameof(input));
            }

            return new OctButton();
        }

        public int AlterDisplay(int display)
        {
            return Convert.ToInt32(Conversion.Oct(display));
        }
    }
}
