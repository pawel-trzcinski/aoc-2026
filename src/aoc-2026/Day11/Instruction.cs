using System.Text.RegularExpressions;

namespace aoc_2026.Day11
{
    public sealed class Instruction
    {
        private static readonly Regex rxInstruction = new Regex(
            @"acc\s=\s(?'adding'acc\s\+\s(?'addingNumber'-?\d+))?(?'subtracting'(?'subtractingNumber'-?\d+)\s-\sacc)?(?'if'\sif\sacc\s(?'ifType'[<>])\s(?'ifNumber'-?\d+))?",
            RegexOptions.Compiled);

        private bool alwaysTrue = true;
        private bool greaterCheck = false;
        private long ifNumber = 0;

        public Instruction? next;

        private string originalLine = "undefined";
        private bool addingInstruction = true;
        private long number;
        public bool IsConditional;

        private Instruction()
        {
        }

        public static Instruction Parse(string line, Instruction? previous = null)
        {
            var match = rxInstruction.Match(line);

            if (!match.Success)
            {
                throw new ArgumentException($"Unable to parse '{line}'", nameof(line));
            }

            bool adding = !String.IsNullOrEmpty(match.Groups["adding"].Value);
            long number = Convert.ToInt64(match.Groups[adding ? "addingNumber" : "subtractingNumber"].Value);
         
            long ifNumber = 0;
            bool isConditional = false;
            bool alwaysTrue = true;
            bool greaterCheck = false;
            if (!String.IsNullOrEmpty(match.Groups["ifType"].Value))
            {
                alwaysTrue = false;
                greaterCheck = match.Groups["ifType"].Value == ">";
                ifNumber = Convert.ToInt64(match.Groups["ifNumber"].Value);
                isConditional = true;
            }

            if (adding)
            {
                var addingInstruction = new Instruction
                {
                    addingInstruction = true,
                    number = number,
                    IsConditional = isConditional,
                    originalLine = line,

                    alwaysTrue = alwaysTrue,
                    greaterCheck= greaterCheck,
                    ifNumber = ifNumber
                };

                previous?.next = addingInstruction;
                return addingInstruction;
            }

            var subtractingInstruction = new Instruction
            {
                addingInstruction = false,
                number = number,
                IsConditional = isConditional,
                originalLine = line,

                alwaysTrue = alwaysTrue,
                greaterCheck = greaterCheck,
                ifNumber = ifNumber
            };

            previous?.next = subtractingInstruction;
            return subtractingInstruction;
        }

        public long Execute(long acc)
        {
            if(!alwaysTrue && ((greaterCheck && acc <= ifNumber) || (!greaterCheck && acc >= ifNumber)))
            {
                return acc;
            }

            if (addingInstruction)
            {
                return acc + number;
            }
            else
            {
                return number - acc;
            }
        }

        public long ExecuteReverse(long acc)
        {
            if (addingInstruction)
            {
                return acc - number;
            }
            else
            {
                return number - acc;
            }
        }

        public long Solve(long input)
        {
            long thisResult = Execute(input);
            return next?.Solve(thisResult) ?? thisResult;
        }

        public override string ToString()
        {
            return originalLine;
        }
    }
}
