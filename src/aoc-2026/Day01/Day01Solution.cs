using Newtonsoft.Json;

namespace aoc_2026.Day01
{
    public class Day01Solution : IDaySolution
    {
        public string Name => nameof(Day01);

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            var result = Solve(PuzzleInput.Input);

            // and the result is
            Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
        }

        public Day01Result Solve(string puzzleInput)
        {
            // read all lines of input and put stats in linked list
            var resultList = new LinkedList<StatEntry>();
            var statsDic = new Dictionary<int, StatEntry>();
            using (var reader = new StringReader(puzzleInput))
            {
                string? line;
                while ((line = reader.ReadLine()) is not null)
                {
                    if (String.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    int value = int.Parse(line.Trim());

                    if (!statsDic.TryGetValue(value, out StatEntry? statEntry))
                    {
                        statEntry = new StatEntry() { Value = value };

                        statsDic.Add(value, statEntry);
                        resultList.AddFirst(statEntry);
                    }

                    ++statEntry.Count;
                }
            }

            // run 3 times through list to find 3 most common values and 3 least common values
            // linked list is chosen so that we can remove two found elements; this way  (given long input), we can scan entire list just 3 times
            const int mostCommonCount = 3;
            int threeMostCommonProduct = 1;
            int threeLeastCommonProduct = 1;

            for (int i = 0; i < mostCommonCount; ++i)
            {
                var current = resultList.First!;
                var mostCommon = current;
                var leastCommon = current;
                while(current.Next is not null)
                {
                    current = current.Next;

                    if(current.Value.Count > mostCommon.Value.Count)
                    {
                        mostCommon = current;
                    }

                    if (current.Value.Count < leastCommon.Value.Count)
                    {
                        leastCommon = current;
                    }
                }

                Console.WriteLine($"mostCommon: {mostCommon.Value.Value}");
                Console.WriteLine($"leastCommon: {leastCommon.Value.Value}");
                threeMostCommonProduct *= mostCommon.Value.Value;
                threeLeastCommonProduct *= leastCommon.Value.Value;
                resultList.Remove(mostCommon);
                resultList.Remove(leastCommon);
            }

            return new Day01Result() { ThreeMostCommonProduct = threeMostCommonProduct, ThreeLeastCommonProduct = threeLeastCommonProduct };
        }
    }
}
