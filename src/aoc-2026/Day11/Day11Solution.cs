using System.Collections.Concurrent;
using static System.Net.Mime.MediaTypeNames;

namespace aoc_2026.Day11
{
    public class Day11Solution : IDaySolution
    {
        public string Name => nameof(Day11);

        private readonly List<Instruction> instructions = new List<Instruction>();
        private readonly ConcurrentBag<long> reverseInputs = new ConcurrentBag<long>();
        private long pathDrillExecCount = 0;
        private long zeroReachedCount = 0;
        private long reverseInputsCount = 0;
        private const long expectedReverseResult = 2026;

        public void Solve()
        {
            SolveAsync().Wait();
        }

        public async Task SolveAsync()
        {
            ConstructInstructionsList(PuzzleInput.Input);

            var result = Solve(2026);
            Console.WriteLine($"result: locationId {result} for item number 2026");

            var resultReverse = await SolveReverse(2026, true);
            Console.WriteLine($"resultReverse: locationIdentifiers {resultReverse} for item number 2026");
        }

        private void ConstructInstructionsList(string puzzleInput)
        {
            instructions.Clear();
            string[] lines = puzzleInput
                .Split(Environment.NewLine)
                .Where(s => !String.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .ToArray();

            instructions.Add(Instruction.Parse(lines[0]));
            for(int i=1; i<lines.Length; ++i)
            {
                instructions.Add(Instruction.Parse(lines[i], instructions[i - 1]));
            }
        }

        public long Solve(long itemNumber, string puzzleInput)
        {
            ConstructInstructionsList(puzzleInput);
            return Solve(itemNumber);
        }

        public long Solve(long itemNumber)
        {
            return instructions.First().Solve(itemNumber);
        }

        public string SolveReverse(long locationId, string puzzleInput)
        {
            ConstructInstructionsList(puzzleInput);
            return SolveReverse(locationId, false).Result;
        }

        public async Task<string> SolveReverse(long locationId, bool withCountOnly)
        {
            reverseInputs.Clear();
            pathDrillExecCount = 0;
            zeroReachedCount = 0;
            reverseInputsCount = 0;
            await SolveReversePath(instructions.Count - 1, locationId, true, withCountOnly);

            return await Task.FromResult(withCountOnly ? reverseInputsCount.ToString() : String.Join(", ", reverseInputs.Distinct().OrderBy(p => p)));
        }

        private async Task SolveReversePath(int instructionIndex, long currentInput, bool firstIteration, bool withCountOnly)
        {
           Interlocked.Increment(ref pathDrillExecCount);

            var currentInstruction = instructions[instructionIndex];
            long newInput = currentInstruction.ExecuteReverse(currentInput);
            bool reversable = (!currentInstruction.IsConditional) || currentInstruction.Execute(newInput) == currentInput;

            if (instructionIndex != 0 && !reversable)
            {
                // we close this path, because we execute every jump at the end of this function
                // the 'for' loop in this function iterates through every depth
                return;
            }

            // if it's first instruction
            if (instructionIndex == 0)
            {
                Interlocked.Increment(ref zeroReachedCount);

                if (currentInstruction.Solve(newInput) == expectedReverseResult)
                {
                    if (withCountOnly)
                    {
                        long currentReverseInputsCount = Interlocked.Increment(ref reverseInputsCount);

                        long currentPathDrillExecCount = Interlocked.Read(ref pathDrillExecCount);
                        long currentZeroReachedCount = Interlocked.Read(ref zeroReachedCount);
                        if (currentReverseInputsCount % 1000000 == 0)
                        {
                            Console.WriteLine($"Current solutions count: {currentReverseInputsCount:#,0}{Environment.NewLine}  pathDrillExecCount: {currentPathDrillExecCount:#,0}{Environment.NewLine}  zeroReachedCount: {currentZeroReachedCount:#,0}");
                        }
                    }
                    else
                    {
                        reverseInputs.Add(newInput);
                        if (reverseInputs.Count % 1000000 == 0)
                        {
                            Console.WriteLine($"Current solutions count: {reverseInputs.Count}");
                        }
                    }
                }

                if (newInput != currentInput && currentInstruction.Solve(currentInput) == expectedReverseResult)
                {
                    if (withCountOnly)
                    {
                        long currentReverseInputsCount = Interlocked.Increment(ref reverseInputsCount);

                        long currentPathDrillExecCount = Interlocked.Read(ref pathDrillExecCount);
                        long currentZeroReachedCount = Interlocked.Read(ref zeroReachedCount);
                        if (currentReverseInputsCount % 1000000 == 0)
                        {
                            Console.WriteLine($"Current solutions count: {currentReverseInputsCount:#,0}{Environment.NewLine}  pathDrillExecCount: {currentPathDrillExecCount:#,0}{Environment.NewLine}  zeroReachedCount: {currentZeroReachedCount:#,0}");
                        }
                    }
                    else
                    {
                        reverseInputs.Add(currentInput);
                        if (reverseInputs.Count % 1000000 == 0)
                        {
                            Console.WriteLine($"Current solutions count: {reverseInputs.Count}");
                        }
                    }
                }

                return;
            }

            bool minusOneInstructionConditional = instructions[instructionIndex - 1].IsConditional;
            if (firstIteration)
            {
                await Parallel.ForAsync(0, instructionIndex, async (i, _) =>
                {
                    int properIndex = instructionIndex - 1 - i;

                    if (properIndex == 0 || properIndex == instructionIndex - 1)
                    {
                        await SolveReversePath(properIndex, newInput, false, withCountOnly);
                        return;
                    }

                    if (minusOneInstructionConditional)
                    {
                        await SolveReversePath(properIndex, newInput, false, withCountOnly);
                    }
                });
            }
            else
            {
                await SolveReversePath(instructionIndex - 1, newInput, false, withCountOnly);

                for (int i = instructionIndex - 2; i >= 0; --i)
                {
                    if (minusOneInstructionConditional)
                    {
                        await SolveReversePath(i, newInput, false, withCountOnly);
                    }
                }
            }
        }
    }
}
