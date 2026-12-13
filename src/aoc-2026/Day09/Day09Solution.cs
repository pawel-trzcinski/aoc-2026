using System.Text;

namespace aoc_2026.Day09
{
    public class Day09Solution : IDaySolution
    {
        private static readonly Dictionary<char, char> inputToPipe = new Dictionary<char, char>()
        { { '|', '|'}, { '-','-'}, {'F', '┌'}, {'7', '┐'}, {'L', '└'}, {'J', '┘'}, { '.', '.'}, { '#', '#'} };
        private static readonly Dictionary<char, char> pipeToInput = inputToPipe.ToDictionary(k => k.Value, v => v.Key);
        private static readonly Dictionary<char, long> inputToTime = new Dictionary<char, long>()
        { { '.', 0}, { '#', 0}, {'|', 2}, {'-', 3}, {'F', 5}, {'7', 7}, {'L', 11}, {'J', 13} };
        private static readonly Dictionary<char, long> pipeToTime = inputToTime.ToDictionary(k => inputToPipe[k.Key], v => v.Value);

        private static readonly HashSet<char> connectingTopChars = new HashSet<char>() { '┐', '|', '┌' };
        private static readonly HashSet<char> connectingRightChars = new HashSet<char>() { '┘', '-', '┐' };
        private static readonly HashSet<char> connectingBottomChars = new HashSet<char>() { '└', '|', '┘' };
        private static readonly HashSet<char> connectingLeftChars = new HashSet<char>() { '┌', '-', '└' };

        public string Name => nameof(Day09);

        public void Solve()
        {
            Console.WriteLine(pipeToTime.Count);
            var result = Solve(PuzzleInput.Input);
            Console.WriteLine($"result: {result}");
        }

        public string Solve(string puzzleInput)
        {
            char[][] matrix = ReadMatrix(puzzleInput);
            Console.WriteLine(PrintMatrix(matrix, false));
            DeduceTraces(matrix);
            return CalculateTime(matrix).ToString();
        }

        private static int SolveEveryFieldOnce(char[][] matrix)
        {
            int solvedCount = 0;

            int width = matrix.Length;
            for (int x = 1; x < width - 1; ++x)
            {
                var column = matrix[x];
                int height = column.Length;
                for (int y = 1; y < width - 1; ++y)
                {
                    if (matrix[x][y] == '.')
                    {
                        if (SolveSingleCharacterForExistingConnections(matrix, x, y))
                        {
                            ++solvedCount;
                        }

                        if (SolveSingleCharacterByElimination(matrix, x, y))
                        {
                            ++solvedCount;
                        }
                    }
                }
            }

            //Console.WriteLine(PrintMatrix(matrix, false));
            //Console.WriteLine();

            return solvedCount;
        }

        private static bool SolveSingleCharacterForExistingConnections(char[][] matrix, int x, int y)
        {
            char c = matrix[x][y];

            bool topCharConnects = connectingTopChars.Contains(matrix[x][y-1]);
            bool rightCharConnects = connectingRightChars.Contains(matrix[x+1][y]);
            bool bottomCharConnects = connectingBottomChars.Contains(matrix[x][y+1]);
            bool leftCharConnects = connectingLeftChars.Contains(matrix[x-1][y]);

            if (topCharConnects)
            {
                if (rightCharConnects)
                {
                    matrix[x][y] = '└';
                    return true;
                }

                if (bottomCharConnects)
                {
                    matrix[x][y] = '|';
                    return true;
                }

                if (leftCharConnects)
                {
                    matrix[x][y] = '┘';
                    return true;
                }
            }

            if (rightCharConnects)
            {
                if (bottomCharConnects)
                {
                    matrix[x][y] = '┌';
                    return true;
                }

                if (leftCharConnects)
                {
                    matrix[x][y] = '-';
                    return true;
                }
            }

            if (bottomCharConnects && leftCharConnects)
            {
                matrix[x][y] = '┐';
                return true;
            }

            return false;
        }

        private static bool SolveSingleCharacterByElimination(char[][] matrix, int x, int y)
        {
            var possibleChars = new HashSet<char>() { '|', '-', '┌', '┐', '└', '┘' };
            char c = matrix[x][y];

            char topChar = matrix[x][y - 1];
            char rightChar = matrix[x+1][y];
            char bottomChar = matrix[x][y + 1];
            char leftChar = matrix[x-1][y];

            bool topCharConnects = connectingTopChars.Contains(topChar);
            bool rightCharConnects = connectingRightChars.Contains(rightChar);
            bool bottomCharConnects = connectingBottomChars.Contains(bottomChar);
            bool leftCharConnects = connectingLeftChars.Contains(leftChar);

            if (!topCharConnects && topChar != '.')
            {
                possibleChars.RemoveWhere(x => connectingBottomChars.Contains(x));
            }

            if (!rightCharConnects && rightChar != '.' && possibleChars.Count > 1)
            {
                possibleChars.RemoveWhere(x => connectingLeftChars.Contains(x));
            }

            if (!bottomCharConnects && bottomChar != '.' && possibleChars.Count > 1)
            {
                possibleChars.RemoveWhere(x => connectingTopChars.Contains(x));
            }

            if (!leftCharConnects && leftChar != '.' && possibleChars.Count > 1)
            {
                possibleChars.RemoveWhere(x => connectingRightChars.Contains(x));
            }

            if(possibleChars.Count == 1)
            {
                matrix[x][y] = possibleChars.Single();
                return true;
            }

            return false;
        }

        private static long CalculateTime(char[][] matrix)
        {
            Console.WriteLine(5 * 1 + 3 * 1001 + 7 * 2001 + 2 * 2 + 2 * 2002 + 11 * 3 + 3 * 1003 + 13 * 2003);
            int width = matrix.Length;
            long time = 0;
            for (int x = 1; x < width - 1; ++x)
            {
                var column = matrix[x];
                int height = column.Length;
                for (int y = 1; y < height - 1; ++y)
                {
                    long timeShift = PositionFactorAt(x, y);
                    time += pipeToTime[matrix[x][y]] * timeShift;
                }
            }

            return time;
        }

        private static long PositionFactorAt(int x, int y)
        {
            long xFactor = 1 + (x - 1) * 1000;
            long yFactor = y - 1;
            return xFactor + yFactor;
        }

        /// <summary>
        /// Reads matrix into pipe representation
        /// </summary>
        private static char[][] ReadMatrix(string puzzleInput)
        {
            var lines = puzzleInput.Trim().Split('\n').Where(s => !String.IsNullOrWhiteSpace(s)).Select(s => $"#{s.Trim()}#").ToList();

            int width = lines[0].Length;
            lines.Insert(0, new String('#', width));
            lines.Add(new String('#', width));
            int height = lines.Count;

            var matrix = new char[width][];
            for (int i = 0; i < width; ++i)
            {
                matrix[i] = new char[height];
                for (int j = 0; j < height; ++j)
                {
                    matrix[i][j] = inputToPipe[lines[j][i]];
                }
            }

            return matrix;
        }

        /// <summary>
        /// Returns deduced matrix in input representation
        /// </summary>
        public static string PrintDeducedTraces(string puzzleInput)
        {
            char[][] matrix = ReadMatrix(puzzleInput);
            DeduceTraces(matrix);
            return PrintMatrix(matrix, true);
        }

        private static string PrintMatrix(char[][] matrix, bool translateToInput)
        {
            var result = new StringBuilder();
            for (int i = 0; i < matrix.Length; ++i)
            {
                int width = matrix[i].Length;
                for (int j = 0; j < width; ++j)
                {
                    result.Append(translateToInput ? pipeToInput[matrix[j][i]] : matrix[j][i]);
                }

                result.AppendLine();
            }

            return result.ToString();
        }

        /// <summary>
        /// Reads pipe-represented matrix and returns deduced, pipe-represented matrix
        /// </summary>
        private static void DeduceTraces(char[][] matrix)
        {
            int solvedFields = SolveEveryFieldOnce(matrix);
            while (solvedFields > 0)
            {
                solvedFields = SolveEveryFieldOnce(matrix);
            }
        }
    }
}
