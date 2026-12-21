using System.Text;

namespace aoc_2026.Day08
{
    public class Day08Solution : IDaySolution
    {
        public string Name => nameof(Day08);

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            var result = Solve(PuzzleInput.Input);
            Console.WriteLine($"result: {result}");

            result = SolveWithReflections(PuzzleInput.Input, true);
            Console.WriteLine($"result long: {result}");
        }

        public string SolveWithReflections(string puzzleInput, bool startOverride)
        {
            string[] lines = puzzleInput.Split('\n').Select(p => p.Trim()).Where(p => !String.IsNullOrEmpty(p)).ToArray();
            string seed = lines[0].Substring("Seed: ".Length);
            long start = Convert.ToInt64(lines[1].Substring("Password start: ".Length));
            if (startOverride)
            {
                start += 100000000000000;
            }
            long startCorrected = start - 1;
            long passwordLength = Convert.ToInt64(lines[2].Substring("Password length: ".Length));
            long listTargetLength = startCorrected + passwordLength;

            var ranges = new List<Range>() { new Range() { Start = 0, OriginalStart = 0, Length = seed.Length } };
            long listLength = seed.Length;
            long iteration = 1;
            while (listLength < listTargetLength)
            {
                ranges.Add(new Range { Start = listLength, Length = iteration, OriginalStart = iteration - 1 });
                listLength += iteration;
                ++iteration;
            }

            var password = new List<char>();
            for(long i = 0; i < passwordLength; ++i)
            {
                long originalIndex = GetOriginalIndex(startCorrected + i, ranges);
                password.Add(seed[Convert.ToInt32(originalIndex)]);
            }

            return new string(password.ToArray());
        }

        private static long GetOriginalIndex(long charIndex, List<Range> ranges)
        {
            Range range = GetRangeBasedOnCharIndex(charIndex, ranges.Count - 1, ranges);
            // iterate down to the original range
            long index = charIndex;
            while(range.Start > 0)
            {
                long indexInRange = index - range.Start;
                long reverseIndex = range.Length - indexInRange - 1;
                index = range.OriginalStart + reverseIndex;

                range = GetRangeBasedOnCharIndex(index, Convert.ToInt32(range.OriginalStart), ranges);
            }

            return index;
        }

        private static Range GetRangeBasedOnCharIndex(long charIndex, int upperRangeIndex, List<Range> ranges)
        {
            long previousRangeIndex = Int64.MaxValue;
            for(int i = upperRangeIndex; i >= 0; --i)
            {
                var range = ranges[i];
                if (charIndex >= range.Start && charIndex < previousRangeIndex)
                {
                    return range;
                }

                previousRangeIndex = range.Start;
            }

            return ranges.First();
        }
    

        public string Solve(string puzzleInput)
        {
            string[] lines = puzzleInput.Split('\n').Select(p => p.Trim()).Where(p => !String.IsNullOrEmpty(p)).ToArray();
            string seed = lines[0].Substring("Seed: ".Length);
            Dictionary<char, int> seedDictionary = GetSeedDictionary(seed);
            long start = Convert.ToInt64(lines[1].Substring("Password start: ".Length));
            long startCorrected = start - 1;
            long length = Convert.ToInt64(lines[2].Substring("Password length: ".Length));
            long liatTargetLength = startCorrected + length;

            // init list
            var list = new LinkedList<char>();
            foreach(char c in seed)
            {
                list.AddLast(c);
            }

            // append until length is good enough
            Print(list);
            var starter = list.First;
            long lengthToAppend = 0;
            while (list.Count < liatTargetLength)
            {
                var ender = starter;
                for (long i = 0; i < lengthToAppend; ++i)
                {
                    ender = ender!.Next;
                }

                AppendFromLastToFirst(list, starter!, ender!);
                Print(list);

                starter = starter!.Next;
                ++lengthToAppend;
            }

            PrintToFile(list, seedDictionary);

            var password = list.First;
            for (long i = 1; i <= startCorrected; ++i)
            {
                password = password!.Next;
            }

            var sb = new StringBuilder(Convert.ToInt32(length));
            while(sb.Length < length)
            {
                sb.Append(password!.Value);
                password = password.Next;
            }

            return sb.ToString();
        }

        private static void AppendFromLastToFirst(LinkedList<char> list, LinkedListNode<char> start, LinkedListNode<char> end)
        {
            var current = end;
            while (current != start)
            {
                list.AddLast(current!.Value); 
                current = current.Previous;
            }

            list.AddLast(current.Value);
        }

        private static void Print(LinkedList<char> list)
        {
            var sb = new StringBuilder(list.Count);
            foreach(char c in list)
            {
                sb.Append(c);

                if(sb.Length > 5000)
                {
                    sb.Append("...");
                    break;
                }
            }

            Console.WriteLine(sb.ToString());
        }

        private static void PrintToFile(LinkedList<char> list, Dictionary<char, int> seedDictionary)
        {
            var sb = new StringBuilder(list.Count);
            sb.AppendLine("character");
            foreach (char c in list)
            {
                sb.AppendLine(seedDictionary[c].ToString());

                if (sb.Length > 5000)
                {
                    break;
                }
            }

            File.WriteAllText("Day08Chart.csv", sb.ToString());
        }

        private static Dictionary<char, int> GetSeedDictionary(string seed)
        {
            var result = new Dictionary<char, int>();
            for(int i = 0; i < seed.Length; ++i)
            {
                result[seed[i]] = i;
            }

            return result;
        }
    }
}
