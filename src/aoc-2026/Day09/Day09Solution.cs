using System.Diagnostics;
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

        private static readonly HashSet<char> notConnectingToTop = new HashSet<char>() { '┐', '┌' };
        private static readonly HashSet<char> notConnectingToRight = new HashSet<char>() { '┘', '┐' };
        private static readonly HashSet<char> notConnectingToBottom = new HashSet<char>() { '└', '┘' };
        private static readonly HashSet<char> notConnectingToLeft = new HashSet<char>() { '┌', '└' };

        private static readonly HashSet<char> connectors = new HashSet<char>() { '┌', '└', '┐', '┘', '-', '|' };

        private static readonly Dictionary<string, char[]> cyclePrototypes = new Dictionary<string, char[]>();

        public string Name => nameof(Day09);

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            var result = Solve(PuzzleInput.Input, true);
            Console.WriteLine($"result simple: {result}");

            result = Solve(PuzzleInput.Input, false);
            Console.WriteLine($"result full: {result}");
        }

        public string Solve(string puzzleInput, bool simpleRescanning)
        {
            char[][] matrix = ReadMatrix(puzzleInput);
            Console.WriteLine(PrintMatrix(matrix, false));
            DeduceTraces(matrix, simpleRescanning);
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

            return solvedCount;
        }

        private static bool SolveSingleCharacterForExistingConnections(char[][] matrix, int x, int y)
        {
            char c = matrix[x][y];

            bool topCharConnects = connectingTopChars.Contains(matrix[x][y - 1]);
            bool rightCharConnects = connectingRightChars.Contains(matrix[x + 1][y]);
            bool bottomCharConnects = connectingBottomChars.Contains(matrix[x][y + 1]);
            bool leftCharConnects = connectingLeftChars.Contains(matrix[x - 1][y]);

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

        private static HashSet<char> GetNearestPossibilities(char[][] matrix, int x, int y)
        {
            var possibleChars = new HashSet<char>() { '|', '-', '┌', '┐', '└', '┘' };
            char c = matrix[x][y];

            char topChar = matrix[x][y - 1];
            char rightChar = matrix[x + 1][y];
            char bottomChar = matrix[x][y + 1];
            char leftChar = matrix[x - 1][y];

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

            if (topCharConnects)
            {
                possibleChars.RemoveWhere(x => notConnectingToTop.Contains(x));
            }

            if (rightCharConnects)
            {
                possibleChars.RemoveWhere(x => notConnectingToRight.Contains(x));
            }

            if (bottomCharConnects)
            {
                possibleChars.RemoveWhere(x => notConnectingToBottom.Contains(x));
            }

            if (leftCharConnects)
            {
                possibleChars.RemoveWhere(x => notConnectingToLeft.Contains(x));
            }

            return possibleChars;
        }

        private static bool SolveSingleCharacterByElimination(char[][] matrix, int x, int y)
        {
            var possibleChars = GetNearestPossibilities(matrix, x, y);

            if (possibleChars.Count == 1)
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
        public static string PrintDeducedTraces(string puzzleInput, bool simpleRescanning)
        {
            char[][] matrix = ReadMatrix(puzzleInput);
            DeduceTraces(matrix, simpleRescanning);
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

        private static int CountUnsolvedFields(char[][] matrix)
        {
            int sum = 0;
            for (int i = 0; i < matrix.Length; ++i)
            {
                sum += matrix[i].Count(x => x == '.');
            }

            return sum;
        }

        /// <summary>
        /// Reads pipe-represented matrix and returns deduced, pipe-represented matrix
        /// </summary>
        private static void DeduceTraces(char[][] matrix, bool simpleRescanning)
        {
            int solvedFields = SolveEveryFieldOnce(matrix);
            while (solvedFields > 0)
            {
                solvedFields = SolveEveryFieldOnce(matrix);
            }

            if (simpleRescanning)
            {
                return;
            }

            // Do some more

            Console.WriteLine(PrintMatrix(matrix, false));
            Console.WriteLine();

            solvedFields = Int32.MaxValue;
            char[][] reductionMatrix = InitializeReductionMatrix(matrix);
            int iteration = 0;
            int fieldsRemaining = CountUnsolvedFields(matrix);
            int previousRemaining = -1;
            bool lateStageAlgorithm = false;
            while (fieldsRemaining > 0 && fieldsRemaining != previousRemaining && solvedFields > 0)
            {
                previousRemaining = fieldsRemaining;
                HashSet<char>[][] possibilitiesMatrix = CreatePossibilitiesMatrix(matrix);
                solvedFields = SolveFieldsByEliminatingCycles(matrix, possibilitiesMatrix);
                solvedFields += SolveEveryFieldOnce(matrix);
                solvedFields += ReduceMatrix(matrix, reductionMatrix);

                bool print = false;
                if (print)
                {
                    Console.WriteLine(PrintMatrix(matrix, false));
                    Console.WriteLine();
                }

                fieldsRemaining = CountUnsolvedFields(matrix);

                if (!lateStageAlgorithm && fieldsRemaining == previousRemaining)
                {
                    lateStageAlgorithm = true;
                }

                if (lateStageAlgorithm)
                {
                    solvedFields += SolveTracingCycles(matrix);
                    fieldsRemaining = CountUnsolvedFields(matrix);
                }

                Console.WriteLine($"Iteration {iteration} (latestage: {lateStageAlgorithm}); solved: {solvedFields}; remaining: {fieldsRemaining}");
                ++iteration;
            }

            Console.WriteLine("Reduced matrix");
            Console.WriteLine(PrintMatrix(matrix, false));
            Console.WriteLine();

            ExpandMatrix(matrix, reductionMatrix);

            Console.WriteLine("Expanded matrix");
            Console.WriteLine(PrintMatrix(matrix, false));
            Console.WriteLine();

            Console.WriteLine($"usolved fiels: {CountUnsolvedFields(matrix)}");
        }

        private static int SolveTracingCycles(char[][] matrix)
        {
            int width = matrix.Length;

            int height = matrix[0].Length;
            int solvedCyclesCount = 0;
            for (int x = 1; x < width-1; ++x)
            {
                for (int y = 1; y < height - 1; ++y)
                {
                    if (x == 32 && y == 40)
                    {
                        Debug.WriteLine($"x: {x}, y: {y}");
                        var sb = new StringBuilder();
                        for (int i = -1; i <= 2; ++i)
                        {
                            for (int j = -1; j <= 2; ++j)
                            {
                                sb.Append(x + j == 121 && y + i == 28 ? 'X' : matrix[x + j][y + i]);
                            }
                            sb.AppendLine();
                        }
                        Debug.WriteLine(sb.ToString());
                    }

                    if (IsHorizontalMeetingPoint(x, y, matrix))
                    {
                        if(CheckAndSolveTracingCycle(x, y, x + 1, y, matrix, true))
                        {
                            ++solvedCyclesCount;
                        }
                    }
                    
                    if (IsVerticalMeetingPoint(x, y, matrix))
                    {
                        if (CheckAndSolveTracingCycle(x, y, x, y + 1, matrix, false))
                        {
                            ++solvedCyclesCount;
                        }
                    }
                }
            }

            return solvedCyclesCount;
        }

        private static bool CheckAndSolveTracingCycle(int xStart, int yStart, int xEnd, int yEnd, char[][] matrix, bool horizontalConnection)
        {
            // we know that start and end have '.'
            // we know that start end end have exactly 1 connection
            int xCurrent = xStart;
            int yCurrent = yStart;
            // at start, we assume come from right, so that we don't check it at start
            Direction prevDirection = horizontalConnection ? Direction.Right : Direction.Bottom;
            int xPrevious = xEnd;
            int yPrevious = yEnd;
            bool connectorFound;

            do
            {
                connectorFound = false;
                if (prevDirection != Direction.Top && connectingTopChars.Contains(matrix[xCurrent][yCurrent - 1]))
                {
                    // go up
                    prevDirection = Direction.Bottom;
                    --yCurrent;
                    connectorFound = true;
                }
                else if (prevDirection != Direction.Right && connectingRightChars.Contains(matrix[xCurrent + 1][yCurrent]))
                {
                    // go right
                    prevDirection = Direction.Left;
                    ++xCurrent;
                    connectorFound = true;
                }
                else if (prevDirection != Direction.Bottom && connectingBottomChars.Contains(matrix[xCurrent][yCurrent + 1]))
                {
                    // go down
                    prevDirection = Direction.Top;
                    ++yCurrent;
                    connectorFound = true;
                }
                else if (prevDirection != Direction.Left && connectingLeftChars.Contains(matrix[xCurrent - 1][yCurrent]))
                {
                    // go left
                    prevDirection = Direction.Right;
                    --xCurrent;
                    connectorFound = true;
                }

                // if no connector in next field, then let's check if it's a '.' and if we can solve the cycle
                if (!connectorFound)
                {
                    //'┌', '└', '┐', '┘', '-', '|'
                    if (prevDirection == Direction.Right)
                    {
                        if(matrix[xCurrent][yCurrent] == '└')
                        {
                            --yCurrent;
                        }
                        else if (matrix[xCurrent][yCurrent] == '-')
                        {
                            --xCurrent;
                        }
                        else if(matrix[xCurrent][yCurrent] == '┌')
                        {
                            ++yCurrent;
                        }
                    }
                    else if (prevDirection == Direction.Bottom)
                    {
                        if (matrix[xCurrent][yCurrent] == '┐')
                        {
                            --xCurrent;
                        }
                        else if (matrix[xCurrent][yCurrent] == '|')
                        {
                            --yCurrent;
                        }
                        else if (matrix[xCurrent][yCurrent] == '┌')
                        {
                            ++xCurrent;
                        }
                    }
                    else if (prevDirection == Direction.Left)
                    {
                        if (matrix[xCurrent][yCurrent] == '┐')
                        {
                            ++yCurrent;
                        }
                        else if (matrix[xCurrent][yCurrent] == '-')
                        {
                            ++xCurrent;
                        }
                        else if (matrix[xCurrent][yCurrent] == '┘')
                        {
                            --yCurrent;
                        }
                    }
                    else if (prevDirection == Direction.Top)
                    {
                        if (matrix[xCurrent][yCurrent] == '┘')
                        {
                            --xCurrent;
                        }
                        else if (matrix[xCurrent][yCurrent] == '|')
                        {
                            ++yCurrent;
                        }
                        else if (matrix[xCurrent][yCurrent] == '└')
                        {
                            ++xCurrent;
                        }
                    }

                    if (matrix[xCurrent][yCurrent] == '.' && xCurrent == xEnd && yCurrent == yEnd)
                    {
                        Debug.WriteLine($"x: {xStart}, y: {yStart}, horizontal: {horizontalConnection}");
                        var sb = new StringBuilder();
                        for (int i = -1; i <= 2; ++i)
                        {
                            for (int j = -1; j <= 2; ++j)
                            {
                                sb.Append(matrix[xStart + j][yStart + i]);
                            }
                            sb.AppendLine();
                        }
                        Debug.WriteLine(sb.ToString());

                        // found cycle; try to drop it
                        return horizontalConnection
                            ? TrySolveHorizontalConnection(xStart, yStart, xEnd, yEnd, matrix)
                            : TrySolveVerticalConnection(xStart, yStart, xEnd, yEnd, matrix);
                    }
                }
            } while (connectorFound);

            return false;
        }

        private static bool TrySolveHorizontalConnection(int xStart, int yStart, int xEnd, int yEnd, char[][] matrix)
        {
            // left one

            // all chars not connecting right
            var possibleChars = connectors.Where(x => !connectingLeftChars.Contains(x));

            // if upper not connecting - remove
            if (matrix[xStart][yStart - 1] != '.' && !connectingTopChars.Contains(matrix[xStart][yStart - 1]))
            {
                possibleChars = possibleChars.Where(x => !connectingBottomChars.Contains(x));
            }

            // if left not connecting - remove
            if (matrix[xStart - 1][yStart] != '.' && !connectingLeftChars.Contains(matrix[xStart-1][yStart]))
            {
                possibleChars = possibleChars.Where(x => !connectingRightChars.Contains(x));
            }

            // if bottom not connecting - remove
            if (matrix[xStart][yStart + 1] != '.' && !connectingBottomChars.Contains(matrix[xStart][yStart + 1]))
            {
                possibleChars = possibleChars.Where(x => !connectingTopChars.Contains(x));
            }

            if(possibleChars.Count() != 1)
            {
                return false;
            }

            matrix[xStart][yStart] = possibleChars.Single();

            // right one

            // all chars not connecting left
            possibleChars = connectors.Where(x => !connectingRightChars.Contains(x));

            // if upper not connecting - remove
            if (matrix[xEnd][yEnd - 1] != '.' && !connectingTopChars.Contains(matrix[xEnd][yEnd - 1]))
            {
                possibleChars = possibleChars.Where(x => !connectingBottomChars.Contains(x));
            }

            // if right not connecting - remove
            if (matrix[xEnd + 1][yEnd] != '.' && !connectingRightChars.Contains(matrix[xEnd + 1][yEnd]))
            {
                possibleChars = possibleChars.Where(x => !connectingLeftChars.Contains(x));
            }

            // if bottom not connecting - remove
            if (matrix[xEnd][yEnd + 1] != '.' && !connectingBottomChars.Contains(matrix[xEnd][yEnd + 1]))
            {
                possibleChars = possibleChars.Where(x => !connectingTopChars.Contains(x));
            }

            if (possibleChars.Count() != 1)
            {
                return false;
            }

            matrix[xEnd][yEnd] = possibleChars.Single();

            return true;
        }

        private static bool TrySolveVerticalConnection(int xStart, int yStart, int xEnd, int yEnd, char[][] matrix)
        {
            if(matrix[xStart][yStart] == '.' && matrix[xStart][yStart + 1] == '.' && matrix[xStart + 1][yStart] == '.' && matrix[xStart + 1][yStart + 1] == '.')

            if(xStart == 119 && yStart == 28)
            {
                Console.WriteLine("asrgags");
            }

            // top one

            // all chars not connecting botton
            var possibleChars = connectors.Where(x => !connectingTopChars.Contains(x));

            // if left not connecting - remove
            if (matrix[xStart - 1][yStart] != '.' && !connectingLeftChars.Contains(matrix[xStart - 1][yStart]))
            {
                possibleChars = possibleChars.Where(x => !connectingRightChars.Contains(x));
            }

            // if top not connecting - remove
            if (matrix[xStart][yStart - 1] != '.' && !connectingTopChars.Contains(matrix[xStart][yStart - 1]))
            {
                possibleChars = possibleChars.Where(x => !connectingBottomChars.Contains(x));
            }

            // if right not connecting - remove
            if (matrix[xStart + 1][yStart] != '.' && !connectingRightChars.Contains(matrix[xStart + 1][yStart]))
            {
                possibleChars = possibleChars.Where(x => !connectingLeftChars.Contains(x));
            }

            if (possibleChars.Count() != 1)
            {
                return false;
            }

            matrix[xStart][yStart] = possibleChars.Single();

            // bottom one

            // all chars not connecting top
            possibleChars = connectors.Where(x => !connectingBottomChars.Contains(x));

            // if left not connecting - remove
            if (matrix[xEnd - 1][yEnd] != '.' && !connectingLeftChars.Contains(matrix[xEnd - 1][yEnd]))
            {
                possibleChars = possibleChars.Where(x => !connectingRightChars.Contains(x));
            }

            // if bottom not connecting - remove
            if (matrix[xEnd][yEnd + 1] != '.' && !connectingBottomChars.Contains(matrix[xEnd][yEnd + 1]))
            {
                possibleChars = possibleChars.Where(x => !connectingTopChars.Contains(x));
            }

            // if right not connecting - remove
            if (matrix[xEnd + 1][yEnd] != '.' && !connectingRightChars.Contains(matrix[xEnd + 1][yEnd]))
            {
                possibleChars = possibleChars.Where(x => !connectingLeftChars.Contains(x));
            }

            if (possibleChars.Count() != 1)
            {
                return false;
            }

            matrix[xEnd][yEnd] = possibleChars.Single();

            return true;
        }

        private static bool IsVerticalMeetingPoint(int x, int y, char[][] matrix)
        {
            if (matrix[x][y] != '.' || matrix[x][y + 1] != '.')
            {
                return false;
            }

            int topConnectingCellsCount = 0;
            
            if (connectingLeftChars.Contains(matrix[x - 1][y]))
            {
                ++topConnectingCellsCount;
            }

            if (connectingTopChars.Contains(matrix[x][y - 1]))
            {
                ++topConnectingCellsCount;
            }

            if (connectingRightChars.Contains(matrix[x + 1][y]))
            {
                ++topConnectingCellsCount;
            }

            if (topConnectingCellsCount != 1)
            {
                return false;
            }

            int bottoConnectingCellsCout = 0;

            if (connectingLeftChars.Contains(matrix[x - 1][y + 1]))
            {
                ++bottoConnectingCellsCout;
            }

            if (connectingBottomChars.Contains(matrix[x][y + 2]))
            {
                ++bottoConnectingCellsCout;
            }

            if (connectingRightChars.Contains(matrix[x + 1][y + 1]))
            {
                ++bottoConnectingCellsCout;
            }

            return topConnectingCellsCount == 1 && bottoConnectingCellsCout == 1;
        }

        private static bool IsHorizontalMeetingPoint(int x, int y, char[][] matrix)
        {
            if (matrix[x][y] != '.' || matrix[x + 1][y] != '.')
            {
                return false;
            }

            int leftConnectingCellsCount = 0;

            if (connectingLeftChars.Contains(matrix[x - 1][y]))
            {
                ++leftConnectingCellsCount;
            }

            if (connectingTopChars.Contains(matrix[x][y - 1]))
            {
                ++leftConnectingCellsCount;
            }

            if (connectingBottomChars.Contains(matrix[x][y + 1]))
            {
                ++leftConnectingCellsCount;
            }

            if (leftConnectingCellsCount != 1)
            {
                return false;
            }

            int rightConnectingCellsCout = 0;

            if (connectingTopChars.Contains(matrix[x + 1][y - 1]))
            {
                ++rightConnectingCellsCout;
            }

            if (connectingBottomChars.Contains(matrix[x + 1][y + 1]))
            {
                ++rightConnectingCellsCout;
            }

            if (connectingRightChars.Contains(matrix[x + 2][y]))
            {
                ++rightConnectingCellsCout;
            }

            return leftConnectingCellsCount == 1 && rightConnectingCellsCout == 1;
        }

        private static char[][] InitializeReductionMatrix(char[][] matrix)
        {
            int width = matrix.Length;
            int height = matrix[0].Length;
            char[][] result = new char[width][];
            for (int i = 0; i < width; ++i)
            {
                result[i] = new char[height];
                Array.Fill(result[i], '.');
            }

            return result;
        }

        private static void ExpandMatrix(char[][] matrix, char[][] reductionMatrix)
        {
            int width = matrix.Length;
            int height = matrix[0].Length;
            for (int i = 0; i < width; ++i)
            {
                for (int j = 0; j < height; ++j)
                {
                    if (reductionMatrix[i][j] != '.')
                    {
                        matrix[i][j] = reductionMatrix[i][j];
                    }
                }
            }
        }

        private static HashSet<char>[][] CreatePossibilitiesMatrix(char[][] matrix)
        {
            int width = matrix.Length;
            int height = matrix[0].Length;
            var result = new HashSet<char>[matrix.Length][];
            for (int x = 0; x < width; ++x)
            {
                result[x] = new HashSet<char>[height];
                for (int y = 0; y < height; ++y)
                {
                    char c = matrix[x][y];
                    result[x][y] = new HashSet<char>();

                    if (c != '.')
                    {
                        continue;
                    }

                    result[x][y] = GetNearestPossibilities(matrix, x, y);
                }
            }

            return result;
        }

        private static int ReduceMatrix(char[][] matrix, char[][] reductionMatrix)
        {
            int result = 0;
            int width = matrix.Length;
            int height = matrix[0].Length;
            for (int i = 1; i < width - 1; ++i)
            {
                for (int j = 1; j < height - 1; ++j)
                {
                    if (AttemptReduction(i, j, matrix, reductionMatrix))
                    {
                        ++result;
                    }
                }
            }

            return result;
        }

        private static bool AttemptReduction(int x, int y, char[][] matrix, char[][] reductionMatrix)
        {
            if (!AllConnectors(x, y, matrix))
            {
                return false;
            }

            return AttemptReductionTop(x, y, matrix, reductionMatrix) ||
                AttemptReductionRight(x, y, matrix, reductionMatrix) ||
                AttemptReductionBottom(x, y, matrix, reductionMatrix) ||
                AttemptReductionLeft(x, y, matrix, reductionMatrix);
        }

        private static bool AllConnectors(int x, int y, char[][] matrix)
        {
            // //'┌', '└', '┐', '┘', '-', '|'
            return connectors.Contains(matrix[x][y]) &&
                connectors.Contains(matrix[x + 1][y]) &&
                connectors.Contains(matrix[x][y + 1]) &&
                connectors.Contains(matrix[x + 1][y + 1]);
        }

        private static bool AttemptReductionTop(int x, int y, char[][] matrix, char[][] reductionMatrix)
        {
            if (matrix[x][y] != '┌' || matrix[x + 1][y] != '┐')
            {
                return false;
            }

            FillReductionMatrix(x, y, matrix, reductionMatrix);

            matrix[x][y + 1] = matrix[x][y + 1] == '|' ? '┌' : '-';
            matrix[x + 1][y + 1] = matrix[x + 1][y + 1] == '|' ? '┐' : '-';

            matrix[x][y] = '#';
            matrix[x + 1][y] = '#';

            return true;
        }

        private static bool AttemptReductionRight(int x, int y, char[][] matrix, char[][] reductionMatrix)
        {
            if (matrix[x + 1][y] != '┐' || matrix[x + 1][y + 1] != '┘')
            {
                return false;
            }

            FillReductionMatrix(x, y, matrix, reductionMatrix);

            matrix[x][y] = matrix[x][y] == '-' ? '┐' : '|';
            matrix[x][y + 1] = matrix[x][y + 1] == '-' ? '┘' : '|';

            matrix[x + 1][y] = '#';
            matrix[x + 1][y + 1] = '#';

            return true;
        }

        private static bool AttemptReductionBottom(int x, int y, char[][] matrix, char[][] reductionMatrix)
        {
            if (matrix[x][y + 1] != '└' || matrix[x + 1][y + 1] != '┘')
            {
                return false;
            }

            FillReductionMatrix(x, y, matrix, reductionMatrix);

            matrix[x][y] = matrix[x][y] == '|' ? '└' : '-';
            matrix[x + 1][y] = matrix[x + 1][y] == '|' ? '┘' : '-';

            matrix[x][y + 1] = '#';
            matrix[x + 1][y + 1] = '#';

            return true;
        }

        private static bool AttemptReductionLeft(int x, int y, char[][] matrix, char[][] reductionMatrix)
        {
            if (matrix[x][y] != '┌' || matrix[x][y + 1] != '└')
            {
                return false;
            }

            FillReductionMatrix(x, y, matrix, reductionMatrix);

            matrix[x + 1][y] = matrix[x + 1][y] == '-' ? '┌' : '|';
            matrix[x + 1][y + 1] = matrix[x + 1][y + 1] == '-' ? '└' : '|';

            matrix[x][y] = '#';
            matrix[x][y + 1] = '#';

            return true;
        }

        private static void FillReductionMatrix(int x, int y, char[][] matrix, char[][] reductionMatrix)
        {
            if (reductionMatrix[x][y] == '.')
            {
                reductionMatrix[x][y] = matrix[x][y];
            }

            if (reductionMatrix[x + 1][y] == '.')
            {
                reductionMatrix[x + 1][y] = matrix[x + 1][y];
            }

            if (reductionMatrix[x][y + 1] == '.')
            {
                reductionMatrix[x][y + 1] = matrix[x][y + 1];
            }

            if (reductionMatrix[x + 1][y + 1] == '.')
            {
                reductionMatrix[x + 1][y + 1] = matrix[x + 1][y + 1];
            }
        }

        private static int SolveFieldsByEliminatingCycles(char[][] matrix, HashSet<char>[][] possibilitiesMatrix)
        {
            int solvedFields = 0;

            int width = matrix.Length;
            int height = matrix[0].Length;

            for (int cycleWidth = 2; cycleWidth <= width - 2; ++cycleWidth)
            {
                for (int cycleHeight = 2; cycleHeight <= height - 2; ++cycleHeight)
                {
                    solvedFields += SolveFieldsByEliminatingCycles(cycleWidth, cycleHeight, matrix, possibilitiesMatrix);
                }
            }

            return solvedFields;
        }

        private static int SolveFieldsByEliminatingCycles(int cycleWidth, int cycleHeight, char[][] matrix, HashSet<char>[][] possibilitiesMatrix)
        {
            int solvedFields = 0;

            int width = matrix.Length;
            int height = matrix[0].Length;

            for (int x = 1; x < width - cycleWidth; ++x)
            {
                for (int y = 1; y < height - cycleHeight; ++y)
                {
                    if (SolveFieldsByEliminatingCycle(x, y, cycleWidth, cycleHeight, matrix, possibilitiesMatrix))
                    {
                        ++solvedFields;
                    }
                }
            }

            return solvedFields;
        }

        private static bool SolveFieldsByEliminatingCycle(int xStart, int yStart, int cycleWidth, int cycleHeight, char[][] matrix, HashSet<char>[][] possibilitiesMatrix)
        {
            char[]? actualCycle = GetActualCycle(xStart, yStart, cycleWidth, cycleHeight, matrix);
            if (actualCycle == null)
            {
                return false;
            }

            char[] cyclePrototype = GetCyclePrototype(cycleWidth, cycleHeight);
            var diff = GetCycleDiff(actualCycle, cyclePrototype);
            if (diff == null)
            {
                return false;
            }

            EliminateGap(xStart, yStart, cycleWidth, cycleHeight, matrix, possibilitiesMatrix, diff.Value.gapIndex, diff.Value.c1, diff.Value.c2);
            return true;
        }

        private static (int gapIndex, char c1, char c2)? GetCycleDiff(char[] actualCycle, char[] cyclePrototype)
        {
            // account for gap being at the edges
            if (actualCycle[0] == '.' && actualCycle[actualCycle.Length - 1] == '.')
            {
                bool equal = true;
                for (int i = 1; i < actualCycle.Length - 1; ++i)
                {
                    if (actualCycle[i] != cyclePrototype[i])
                    {
                        equal = false;
                        break;
                    }
                }

                if (equal)
                {
                    return (cyclePrototype.Length - 1, cyclePrototype[cyclePrototype.Length - 1], cyclePrototype[0]);
                }
            }

            // normal calculations
            int gapIndex = -1;
            char c1 = '#';
            char c2 = '#';
            for (int i = 0; i < actualCycle.Length; ++i)
            {
                if (actualCycle[i] == cyclePrototype[i])
                {
                    continue;
                }

                if (actualCycle[i] != cyclePrototype[i])
                {
                    if (actualCycle[i] != '.')
                    {
                        return null;
                    }

                    gapIndex = i;
                    c1 = cyclePrototype[i];
                    if (i + 1 >= actualCycle.Length)
                    {
                        return null;
                    }
                    c2 = cyclePrototype[i + 1];
                    break;
                }
            }

            if (gapIndex == -1)
            {
                return null;
            }

            // now that we found our 2-char gap, let's make sure that the rest is equal;
            for (int i = gapIndex + 2; i < actualCycle.Length; ++i)
            {
                if (actualCycle[i] != cyclePrototype[i])
                {
                    return null;
                }
            }

            return (gapIndex, c1, c2);
        }

        private static void EliminateGap(int xStart, int yStart, int cycleWidth, int cycleHeight, char[][] matrix, HashSet<char>[][] possibilitiesMatrix, int gapIndex, char c1, char c2)
        {
            int cycleLength = 2 * (cycleWidth - 1) + 2 * (cycleHeight - 1);
            (int x1, int y1) = FindGapIndexCoordinates(xStart, yStart, cycleWidth, cycleHeight, gapIndex);
            (int x2, int y2) = FindGapIndexCoordinates(xStart, yStart, cycleWidth, cycleHeight, (gapIndex + 1) % cycleLength);

            possibilitiesMatrix[x1][y1].Remove(c1);
            if (possibilitiesMatrix[x1][y1].Count == 1)
            {
                matrix[x1][y1] = possibilitiesMatrix[x1][y1].Single();
            }

            possibilitiesMatrix[x2][y2].Remove(c2);
            if (possibilitiesMatrix[x2][y2].Count == 1)
            {
                matrix[x2][y2] = possibilitiesMatrix[x2][y2].Single();
            }
        }

        private static (int x, int y) FindGapIndexCoordinates(int xStart, int yStart, int cycleWidth, int cycleHeight, int gapIndex)
        {
            int index = 0;
            int x = xStart;
            int y = yStart;
            for (int i = 0; i < cycleWidth - 1; ++i)
            {
                if (index++ == gapIndex)
                {
                    return (xStart + i, yStart);
                }
            }

            for (int i = 0; i < cycleHeight - 1; ++i)
            {
                if (index++ == gapIndex)
                {
                    return (xStart + cycleWidth - 1, yStart + i);
                }
            }

            for (int i = cycleWidth - 1; i > 0; --i)
            {
                if (index++ == gapIndex)
                {
                    return (xStart + i, yStart + cycleHeight - 1);
                }
            }

            for (int i = cycleHeight - 1; i > 0; --i)
            {
                if (index++ == gapIndex)
                {
                    return (xStart, yStart + i);
                }
            }

            return (x, y);
        }

        private static char[]? GetActualCycle(int xStart, int yStart, int cycleWidth, int cycleHeight, char[][] matrix)
        {
            char[] result = new char[2 * (cycleWidth - 1) + 2 * (cycleHeight - 1)];
            int index = 0;

            char c = matrix[xStart][yStart];
            if (c != '.' && c != '┌')
            {
                return null;
            }
            result[index++] = c;

            for (int i = 1; i < cycleWidth - 1; ++i)
            {
                c = matrix[xStart + i][yStart];
                if (c != '.' && c != '-')
                {
                    return null;
                }
                result[index++] = c;
            }

            c = matrix[xStart + cycleWidth - 1][yStart];
            if (c != '.' && c != '┐')
            {
                return null;
            }
            result[index++] = c;

            for (int i = 1; i < cycleHeight - 1; ++i)
            {
                c = matrix[xStart + cycleWidth - 1][yStart + i];
                if (c != '.' && c != '|')
                {
                    return null;
                }
                result[index++] = c;
            }

            c = matrix[xStart + cycleWidth - 1][yStart + cycleHeight - 1];
            if (c != '.' && c != '┘')
            {
                return null;
            }
            result[index++] = c;

            for (int i = cycleWidth - 2; i >= 1; --i)
            {
                c = matrix[xStart + i][yStart + cycleHeight - 1];
                if (c != '.' && c != '-')
                {
                    return null;
                }
                result[index++] = c;
            }

            c = matrix[xStart][yStart + cycleHeight - 1];
            if (c != '.' && c != '└')
            {
                return null;
            }
            result[index++] = c;

            for (int i = cycleHeight - 2; i >= 1; --i)
            {
                c = matrix[xStart][yStart + i];
                if (c != '.' && c != '|')
                {
                    return null;
                }
                result[index++] = c;
            }

            return result;
        }

        private static char[] GetCyclePrototype(int cycleWidth, int cycleHeight)
        {
            string prototypeKey = $"{cycleWidth},{cycleHeight}";
            if (!cyclePrototypes.TryGetValue(prototypeKey, out char[]? cycle))
            {
                cycle = CreateCyclePrototype(cycleWidth, cycleHeight);
                cyclePrototypes.Add(prototypeKey, cycle);
            }

            return cycle;
        }

        private static char[] CreateCyclePrototype(int cycleWidth, int cycleHeight)
        {
            List<char> result = new List<char>(2 * cycleWidth + 2 * cycleHeight);

            result.Add('┌');
            for (int i = 0; i < cycleWidth - 2; ++i)
            {
                result.Add('-');
            }

            result.Add('┐');
            for (int i = 0; i < cycleHeight - 2; ++i)
            {
                result.Add('|');
            }

            result.Add('┘');
            for (int i = 0; i < cycleWidth - 2; ++i)
            {
                result.Add('-');
            }

            result.Add('└');
            for (int i = 0; i < cycleHeight - 2; ++i)
            {
                result.Add('|');
            }

            return result.ToArray();
        }
    }
}
