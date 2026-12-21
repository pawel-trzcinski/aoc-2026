namespace aoc_2026.Day03
{
    public class Day03Solution : IDaySolution
    {
        public string Name => nameof(Day03);

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            var resultNotRotated = Solve(PuzzleInput.Input, false);
            var resultRotated = Solve(PuzzleInput.Input, true);

            Console.WriteLine($"result not rotated: {resultNotRotated}");
            Console.WriteLine($"result rotated: {resultRotated}");
        }

        public int Solve(string puzzleInput, bool includeRotation)
        {
            Console.WriteLine($"Input{Environment.NewLine}{puzzleInput.Trim()}");

            var forest = new OffsetMatrix(puzzleInput);
            Console.WriteLine($"Trimmed{Environment.NewLine}{forest}");

            const int squareMinSize = 2;
            int squareMaxSize = Math.Min(forest.Width, forest.Height);

            int sum = 0;
            for (int squareSize = squareMinSize; squareSize <= squareMaxSize; ++squareSize)
            {
                sum += CountSquares(forest, squareSize, includeRotation);
            }

            return sum;
        }

        private int CountSquares(OffsetMatrix forest, int squareSize, bool includeRotation)
        {
            int xSteps = forest.Width - squareSize + 1;
            int ySteps = forest.Height - squareSize + 1;

            int result = 0;
            for (int x = 0; x < xSteps; ++x)
            {
                for (int y = 0; y < ySteps; ++y)
                {
                    result += SquaresAt(forest, x, y, squareSize, includeRotation);
                }
            }

            return result;
        }

        private int SquaresAt(OffsetMatrix forest, int x, int y, int squareSize, bool includeRotation)
        {
            int result = 0;
            int rotationsCount = includeRotation ? squareSize - 1 : 1;

            for (int rotation = 0; rotation < rotationsCount; ++rotation)
            { 
                if(SquareAt(forest, x, y, squareSize, rotation))
                {
                    ++result;
                }
            }

            return result;
        }

        private bool SquareAt(OffsetMatrix forest, int x, int y, int squareSize, int rotation)
        {
            if (!forest.TreeAt(x + rotation, y))
            {
                return false;
            }

            if (!forest.TreeAt(x + squareSize - 1, y + rotation))
            {
                return false;
            }

            if (!forest.TreeAt(x, y + squareSize - 1 - rotation))
            {
                return false;
            }

            if (!forest.TreeAt(x + squareSize - 1 - rotation, y + squareSize - 1))
            {
                return false;
            }

            return true;
        }
    }
}
