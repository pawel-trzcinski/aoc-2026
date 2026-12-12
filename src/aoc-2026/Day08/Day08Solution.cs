using System.Text;

namespace aoc_2026.Day08
{
    public class Day08Solution : IDaySolution
    {
        public string Name => nameof(Day08);

        public void Solve()
        {
            var result = Solve(PuzzleInput.Input);
            Console.WriteLine($"result: {result}");
        }

        public string Solve(string puzzleInput)
        {
            string[] lines = puzzleInput.Split('\n').Select(p => p.Trim()).Where(p => !String.IsNullOrEmpty(p)).ToArray();
            string seed = lines[0].Substring("Seed: ".Length);
            int start = Convert.ToInt32(lines[1].Substring("Password start: ".Length));
            int startCorrected = start - 1;
            int length = Convert.ToInt32(lines[2].Substring("Password length: ".Length));
            int liatTargetLength = startCorrected + length;

            // init list
            var list = new LinkedList<char>();
            foreach(char c in seed)
            {
                list.AddLast(c);
            }

            // append until length is good enough
            Print(list);
            var starter = list.First;
            int lengthToAppend = 0;
            while (list.Count < liatTargetLength)
            {
                var ender = starter;
                for (int i = 0; i < lengthToAppend; ++i)
                {
                    ender = ender.Next;
                }

                AppendFromLastToFirst(list, starter, ender);
                Print(list);

                starter = starter.Next;
                ++lengthToAppend;
            }

            var password = list.First;
            for (int i = 1; i <= startCorrected; ++i)
            {
                password = password!.Next;
            }

            var sb = new StringBuilder(length);
            while(sb.Length < length)
            {
                sb.Append(password.Value);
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
            }

            Console.WriteLine(sb.ToString());
        }
    }
}
