using aoc_2026.Extensions;
using System.Diagnostics;

namespace aoc_2026.Day06
{
    public class Day06Solution : IDaySolution
    {
        public string Name => nameof(Day06);

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            var resultCenter = SolveCenter(PuzzleInput.Input);
            Console.WriteLine($"result center: {resultCenter}");

            var resultCoordinates = SolveCoordinates(PuzzleInput.Input);
            Console.WriteLine($"result coordinates: {resultCoordinates}");
        }

        public int SolveCenter(string puzzleInput)
        {
            var nodesDictionary = GetFullyConnectedNodes(puzzleInput);

            int bordersCount = nodesDictionary.Values.Count(n => n.IsBorder);
            int squareWidth = bordersCount / 4 + 2;

            List<Node> topBorder = FindTopBorder(nodesDictionary);

            var currentBorder = topBorder;
            int targetLength = squareWidth / 2 + 1;
            var visited = new HashSet<int>();
            while (currentBorder.Count > targetLength)
            {
                currentBorder = FindTopInnerBorder(currentBorder, visited, 1);
            }

            return currentBorder.Last().Number;
        }

        public string SolveCoordinates(string puzzleInput)
        {
            var nodesDictionary = GetFullyConnectedNodes(puzzleInput);

            int bordersCount = nodesDictionary.Values.Count(n => n.IsBorder);
            int squareWidth = bordersCount / 4 + 2;

            var matrix = new Node[squareWidth][];
            for (int i = 0; i < squareWidth; ++i)
            {
                matrix[i] = new Node[squareWidth];
            }

            List<Node> topBorder = FindTopBorder(nodesDictionary);
            FillMatrixRow(matrix, 0, topBorder);

            var currentBorder = topBorder;
            var visited = new HashSet<int>();
            for(int i=1; i<squareWidth; ++i)
            {
                currentBorder = FindTopInnerBorder(currentBorder, visited, 0);
                FillMatrixRow(matrix, i, currentBorder);
            }

           
            for(int i=0; i<3; ++i)
            {
                if (CoordinatesOf123Match(matrix, out _, out _))
                {
                    break;
                }

                RotateMatrix(matrix);
            }

            if (!CoordinatesOf123Match(matrix, out int xOffset, out int yOffset))
            {
                throw new Exception("bummer");
            }

            (int x2026, int y2026) = FindCoordinatesOfNode(matrix, 2026);

            return $"{y2026 + yOffset},{x2026 + xOffset}";
        }

        private static (int x, int y) FindCoordinatesOfNode(Node[][] matrix, int number)
        {
            for (int i = 0; i < matrix.Length; ++i)
            {
                int index = FindIndexOfNumber(matrix[i], number);
                if(index >= 0)
                {
                    return (i, index);
                }
            }

            throw new NotSupportedException();
        }

        private static int FindIndexOfNumber(Node[] array, int number)
        {
            for (int i = 0; i < array.Length; ++i)
            {
                if (array[i].Number == number)
                {
                    return i;
                }
            }

            return -1;
        }

        private static void RotateMatrix(Node[][] matrix)
        {
            int width = matrix.Length;
            Node[][] res = new Node[width][];
            for (int i = 0; i < width; i++)
            {
                res[i] = new Node[width];
            }

            // Rotate the matrix 90 degrees counterclockwise
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    res[width - j - 1][i] = matrix[i][j];
                }
            }

            // Copy the result matrix back to original matrix
            for (int i = 0; i < width; i++)
            {
                Array.Copy(res[i], matrix[i], width);
            }
        }

        private static bool CoordinatesOf123Match(Node[][] matrix, out int xOffset, out int yOffset)
        {
            xOffset = 0;
            yOffset = 0;

            const int x1 = 30;
            const int y1 = 47;
            const int x2 = 59;
            const int y2 = 29;
            const int x3 = 35;
            const int y3 = 56;

            int xDiff1 = x2 - x1;
            int xDiff2 = x3 - x2;

            int yDiff1 = y2 - y1;
            int yDiff2 = y3 - y2;

            (int x1Found, int y1Found) = FindCoordinatesOfNode(matrix, 1);
            (int x2Found, int y2Found) = FindCoordinatesOfNode(matrix, 2);
            (int x3Found, int y3Found) = FindCoordinatesOfNode(matrix, 3);

            int xDiffFound1 = x2Found - x1Found;
            int xDiffFound2 = x3Found - x2Found;

            int yDiffFound1 = y2Found - y1Found;
            int yDiffFound2 = y3Found - y2Found;

            bool match = xDiff1 == xDiffFound1 && xDiff2 == xDiffFound2 && yDiff1 == yDiffFound1 && yDiff2 == yDiffFound2;

            if (match)
            {
                xOffset = x1 - x1Found;
                yOffset = y1 - y1Found;

                //Debug.Assert(xOffset == x2 - x2Found);
                //Debug.Assert(xOffset == x3 - x3Found);
                //Debug.Assert(xOffset == y2 - y2Found);
                //Debug.Assert(xOffset == y3 - y3Found);
            }

            return match;
        }

        private static void FillMatrixRow(Node[][] matrix, int rowIndex, List<Node> border)
        {
            for (int i = 0; i < border.Count; ++i)
            {
                matrix[i][rowIndex] = border[i];
            }
        }

        private static Dictionary<int, Node> GetFullyConnectedNodes(string puzzleInput)
        {
            var result = new Dictionary<int, Node>();

            using (var reader = new StringReader(puzzleInput))
            {
                string? line;
                while ((line = reader.ReadLine()) is not null)
                {
                    if (String.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    (int nodeNumber, int[] neighbours) = ParseNode(line);

                    if (!result.TryGetValue(nodeNumber, out Node? node))
                    {
                        node = new Node(nodeNumber);
                        result.Add(node.Number, node);
                    }

                    ConnectNodes(node, neighbours, result);
                }
            }

            int orphansCount = result.Values.Count(n => n.IsOrphan);
            int leafsCount = result.Values.Count(n => n.IsLeaf);
            int cornersCount = result.Values.Count(n => n.IsCorner);
            int bordersCount = result.Values.Count(n => n.IsBorder);
            int innersCount = result.Values.Count(n => n.IsInner);
            int invalidCount = result.Values.Count(n => n.IsInvalid);
            int squareWidth = bordersCount / 4 + 2;
            int squareField = squareWidth * squareWidth;

            Debug.Assert(orphansCount == 0);
            Debug.Assert(leafsCount == 0);
            Debug.Assert(cornersCount == 4);
            Debug.Assert(invalidCount == 0);
            Debug.Assert(result.Count == squareField);

            Console.WriteLine($"Nodes count: {result.Count}");
            Console.WriteLine($"Number of orphans: {orphansCount}");
            Console.WriteLine($"Number of leafs: {leafsCount}");
            Console.WriteLine($"Number of corners: {cornersCount}");
            Console.WriteLine($"Number of borders: {bordersCount}");
            Console.WriteLine($"Number of inners: {innersCount}");
            Console.WriteLine($"Number of invalids: {invalidCount}");
            Console.WriteLine($"Square width: {squareWidth}");
            Console.WriteLine($"Square field: {squareField}");

            return result;
        }

        private static void ConnectNodes(Node node, int[] neighbours, Dictionary<int, Node> nodesDictionary)
        {
            foreach (int neighbour in neighbours)
            {
                if (!nodesDictionary.TryGetValue(neighbour, out Node? neighbourNode))
                {
                    neighbourNode = new Node(neighbour);
                    nodesDictionary.Add(neighbourNode.Number, neighbourNode);
                }

                node.ConnectTo(neighbourNode);
            }
        }

        private static (int nodeNumber, int[] neighbours) ParseNode(string nodeLine)
        {
            nodeLine = nodeLine.Trim();
            int indexOfDash = nodeLine.IndexOf('-');
            int nodeNumber = Convert.ToInt32(nodeLine.Substring(0, indexOfDash));
            int[] neighbours = nodeLine.Substring(indexOfDash + 1).Split(',').Select(p => Convert.ToInt32(p)).ToArray();

            return (nodeNumber, neighbours);
        }

        private static List<Node> FindTopBorder(Dictionary<int, Node> nodesDictionary)
        {
            // we don't need no fancy graph algoritm, we just need to traverse border (simple line) to find path between two corners
            // we do it for different pairs as we might choose two on a diagonal

            Node[] corners = nodesDictionary.Where(n => n.Value.Nodes.Count == 2).Select(n => n.Value).ToArray();
            Debug.Assert(corners.Length == 4);

            var borders = new List<List<Node>>(3);
            var path1 = FindPathBetweenNodes(corners[0], corners[1]);
            var path2 = FindPathBetweenNodes(corners[0], corners[2]);

            return path1.Count <= path2.Count ? path1 : path2;
        }

        private static List<Node> FindPathBetweenNodes(Node node1, Node node2)
        {
            var path1 = FindOrderedPathBetweenNodes(node1, node2, true);
            var path2 = FindOrderedPathBetweenNodes(node1, node2, false);

            return path1.Count <= path2.Count ? path1 : path2;
        }

        private static List<Node> FindOrderedPathBetweenNodes(Node node1, Node node2, bool chooseFirst)
        {
            var path = new List<Node>();
            var visited = new HashSet<int>();

            path.Add(node1);
            visited.Add(node1.Number);

            var current = node1;
            while (true)
            {
                var notVisitedNeighbour =
                    chooseFirst
                    ? current.Nodes.First(n => !visited.Contains(n.Number) && (n.IsCorner || n.IsBorder))
                    : current.Nodes.Last(n => !visited.Contains(n.Number) && (n.IsCorner || n.IsBorder));

                path.Add(notVisitedNeighbour);
                if (notVisitedNeighbour.Number == node2.Number)
                {
                    break;
                }

                visited.Add(notVisitedNeighbour.Number);

                current = notVisitedNeighbour;
            }

            return path;
        }

        private static List<Node> FindTopInnerBorder(List<Node> topBorder, HashSet<int> visited, int lengthLimitingFactor)
        {
            visited.AddMany(topBorder.Select(n => n.Number));

            var result = new List<Node>(topBorder.Count - 1);
            for (int i = 0; i < topBorder.Count - lengthLimitingFactor; ++i)
            {
                result.Add(topBorder[i].Nodes.Single(n => !visited.Contains(n.Number)));
            }

            return result;
        }
    }
}
