namespace aoc_2026.Day02
{
    public class Day02Solution : IDaySolution
    {
        public string Name => nameof(Day02);

        private static readonly Dictionary<char, int> positionsDic = new Dictionary<char, int>
        {
            {'r', 0 },
            {'o', 1 },
            {'y', 2 },
            {'g', 3 },
            {'b', 4 },
            {'v', 5 }
        };

        // distance matrix [from][to] telling how much will it take to trvel from one color to another
        int[][] distances = InitializeDistances();


        private static int[][] InitializeDistances()
        {
            int[][] result = new int[               positionsDic.Count][];
            for (int i = 0; i < positionsDic.Count; i++)
            {
                result[i] = new int[positionsDic.Count];
                for (int j = 0; j < positionsDic.Count; j++)
                {
                    result[i][j] = i == j
                    ? positionsDic.Count
                    : (j - i + positionsDic.Count) % positionsDic.Count;
                }
            }

            return result;
        }

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            var result = SolvePart1(PuzzleInput.Input);
            Console.WriteLine($"result part 1: {result}");

            result = SolvePart2(PuzzleInput.Input);
            Console.WriteLine($"result part 2: {result}");
        }

        public int SolvePart1(string puzzleInput)
        {
            int currentPosition = 0;
            int distance = 0;
            for (int i = 0; i < puzzleInput.Length; ++i)
            {
                int nextPosition = positionsDic[puzzleInput[i]];
                distance += distances[currentPosition][nextPosition];
                currentPosition = nextPosition;
            }

            return distance;
        }

        public int SolvePart2(string puzzleInput)
        {
            // calculate how many different instructions are there
            int[] frequencies = new int[puzzleInput.Length];
            for(int i=0; i< puzzleInput.Length; ++i)
            {
                frequencies[positionsDic[puzzleInput[i]]] += 1;
            }

            // let's figure out groups order
            var existingFrequencies = new HashSet<int>();
            for (int i = 0; i < frequencies.Length; ++i)
            {
                if (frequencies[i] != 0)
                {
                    existingFrequencies.Add(i);
                }
            }
            var orderedFrequencies = new List<int>(existingFrequencies.Count);

            // find first non-zero frequency
            int currentFreq;
            if (frequencies[0] == 0)
            {
                for (int i = positionsDic.Count-1; i >= 0; --i)
                {
                    if (frequencies[i] != 0)
                    {
                        currentFreq = i;
                        break;
                    }
                }

                throw new NotSupportedException("Empty input is not supported");
            }
            else
            {
                currentFreq = 0;
            }

            orderedFrequencies.Add(currentFreq);
            existingFrequencies.Remove(currentFreq);

            // find next with farther distance
            while(existingFrequencies.Count > 0)
            {
                // find longest distance to current frequency
                currentFreq = (currentFreq - 1 + 6) % positionsDic.Count;
                if (existingFrequencies.Contains(currentFreq))
                {
                    orderedFrequencies.Add(currentFreq);
                    existingFrequencies.Remove(currentFreq);
                }
            }
                        
             // calculate final distnace         
            int distance = 0;
            int previousIndex = 0;
            foreach (int index in orderedFrequencies)
            {
                int frequency = frequencies[index];

                // initial distance
                distance += distances[previousIndex][index];

                // repeated max distances
                distance += (frequency - 1) * positionsDic.Count;

                previousIndex = index;
            }

            return distance;
        }
    }
}
