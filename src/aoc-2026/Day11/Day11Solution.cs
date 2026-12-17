using aoc_2026.Day11.Instructions;

namespace aoc_2026.Day11
{
    public class Day11Solution : IDaySolution
    {
        public string Name => nameof(Day11);

        public void Solve()
        {
            var result = Solve(2026, PuzzleInput.Input);
            Console.WriteLine($"result : {result}");
        }

        public long Solve(long itemNumber, string puzzleInput)
        {
            var instructions = puzzleInput
                .Split(Environment.NewLine)
                .Where(s => !String.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .Select(Instruction.Parse);

            long acc = itemNumber;
            foreach(var instruction in instructions)
            {
                acc = instruction.Execute(acc);
            }

            return acc;
        }
    }
}
