using aoc_2026.Day05.Buttons;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_2026.Day05
{
    public static class ButtonsResolver
    {
        public static IReadOnlyCollection<IButton> GetButtons(string input)
        {
            var parsedButtons = new HashSet<string>();
            var result = new List<IButton>();

            foreach (Match match in AppendButton.GetButtonRegex().Matches(input))
            {
                if (!parsedButtons.Add(match.Value))
                {
                    continue;
                }

                result.Add(AppendButton.Construct(match.Value));
            }

            foreach (Match match in BkspButton.GetButtonRegex().Matches(input))
            {
                if (!parsedButtons.Add(match.Value))
                {
                    continue;
                }

                result.Add(BkspButton.Construct(match.Value));
            }

            foreach (Match match in DivideButton.GetButtonRegex().Matches(input))
            {
                if (!parsedButtons.Add(match.Value))
                {
                    continue;
                }

                result.Add(DivideButton.Construct(match.Value));
            }

            foreach (Match match in MultiplyButton.GetButtonRegex().Matches(input))
            {
                if (!parsedButtons.Add(match.Value))
                {
                    continue;
                }

                result.Add(MultiplyButton.Construct(match.Value));
            }

            foreach (Match match in OctButton.GetButtonRegex().Matches(input))
            {
                if (!parsedButtons.Add(match.Value))
                {
                    continue;
                }

                result.Add(OctButton.Construct(match.Value));
            }

            foreach (Match match in ReplaceButton.GetButtonRegex().Matches(input))
            {
                if (!parsedButtons.Add(match.Value))
                {
                    continue;
                }

                result.Add(ReplaceButton.Construct(match.Value));
            }

            return result;

        }
    }
}
