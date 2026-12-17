using System.Text.RegularExpressions;

namespace aoc_2026.Day11.Instructions
{
    public abstract class Instruction
    {
        private static Regex rxInstruction = new Regex(
            @"acc\s=\s(?'adding'acc\s\+\s(?'addingNumber'-?\d+))?(?'subtracting'(?'subtractingNumber'-?\d+)\s-\sacc)?(?'if'\sif\sacc\s(?'ifType'[<>])\s(?'ifNumber'-?\d+))?",
            RegexOptions.Compiled);

        private static readonly Func<long, long, bool> AlwaysTrue = ((_,_) => true);
        private static readonly Func<long, long, bool> GreaterThan = ((acc, number) => acc > number);
        private static readonly Func<long, long, bool> LesserThan = ((acc, number) => acc < number);

        protected long Number { get; init; }
        private Func<long, long, bool> IsAllowedCheck { get; init; } = AlwaysTrue;
        private long AllowedCheckNumber { get; init; } = 0;

        public static Instruction Parse(string line)
        {
            var match = rxInstruction.Match(line);

            if (!match.Success)
            {
                throw new ArgumentException($"Unable to parse '{line}'", nameof(line));
            }

            bool adding = !String.IsNullOrEmpty(match.Groups["adding"].Value);
            long number = Convert.ToInt64(match.Groups[adding ? "addingNumber" : "subtractingNumber"].Value);
            Func<long, long, bool> isAllowedCheck;
            long ifNumber = 0;
            if (!String.IsNullOrEmpty(match.Groups["ifType"].Value))
            {
                isAllowedCheck = match.Groups["ifType"].Value == ">" ? GreaterThan : LesserThan;
                ifNumber = Convert.ToInt64(match.Groups["ifNumber"].Value);
            }
            else
            {
                isAllowedCheck = AlwaysTrue;
            }

            if (adding)
            {
                return new AddingInstruction()
                {
                    Number = number,
                    IsAllowedCheck = isAllowedCheck,
                    AllowedCheckNumber = ifNumber
                };
            }

            return new SubtractingInstruction()
            {
                Number = number,
                IsAllowedCheck = isAllowedCheck,
                AllowedCheckNumber = ifNumber
            };
        }

        public long Execute(long acc)
        {
            if (!IsAllowed(acc))
            {
                return acc;
            }

            return ExecuteInstruction(acc);
        }

        protected abstract long ExecuteInstruction(long acc);

        protected bool IsAllowed(long acc)
        {
            return IsAllowedCheck(acc, AllowedCheckNumber);
        }
    }
}
