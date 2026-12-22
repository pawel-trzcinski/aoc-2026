using System.Collections.Concurrent;
using static System.Net.Mime.MediaTypeNames;

namespace aoc_2026.Day12
{
    public class Day12Solution : IDaySolution
    {
        public string Name => nameof(Day12);


        public void Solve()
        {
            SolveAsync().Wait();
        }

        public async Task SolveAsync()
        {
            // TOFO

            var result = Solve(PuzzleInput.Input);
            Console.WriteLine($"result: locationId {result} for item number 2026");
        }

        private async Task<string> Solve(string puzzleInput)
        {
            // TODO

            return String.Empty;
        }
    }
}
