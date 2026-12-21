namespace aoc_2026.Day10
{
    public class Day10Solution : IDaySolution
    {
        public string Name => nameof(Day10);

        private string puzzleInput = String.Empty;
        private List<string> regions = new List<string>();

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            var result = Solve(PuzzleInput.Input);
            Console.WriteLine($"result : {result}");
        }

        public long Solve(string puzzleInput)
        {
            this.puzzleInput = puzzleInput.Trim();

            CalculateRegions();

            long result = 1;
            foreach (var region in regions)
            {
                result *= FindShortestPathsSumInRegion(region);
            }

            return result;
        }

        private void CalculateRegions()
        {
            regions.Clear();
            regions = puzzleInput.Split($"{Environment.NewLine}{Environment.NewLine}").Select(s => s.Trim()).ToList();
        }

        public long FindShortestPathsSumInRegion(string region)
        {
            string[] lines = region.Split(Environment.NewLine);

            int width = lines[0].Length;
            int height = lines.Length;

            var regionNodes = new List<MazeNode>();

            MazeNode[,] neighboursMatrix = new MazeNode[width, height];

            // Create all nodes
            for( int x = 1; x < width - 1; ++x)
            {
                for (int y = 1; y < height - 1; ++y)
                {
                    char c = lines[y][x];
                    if(c!= '.' && c != '@' && c != 'S')
                    {
                        continue;
                    }

                    var node = new MazeNode()
                    {
                        X = x,
                        Y = y,
                        IsRobot = c == '@',
                        IsShelter = c == 'S'
                    };

                    regionNodes.Add(node);
                    neighboursMatrix[x, y] = node;
                }
            }

            // Connect all nodes
            foreach (MazeNode node in regionNodes)
            {
                var neighbour = neighboursMatrix[node.X - 1, node.Y];
                if (neighbour != null)
                {
                    node.Nodes.Add(neighbour);
                    node.NodeLeft = neighbour;
                }

                neighbour = neighboursMatrix[node.X + 1, node.Y];
                if (neighbour != null)
                {
                    node.Nodes.Add(neighbour);
                    node.NodeRight = neighbour;
                }

                neighbour = neighboursMatrix[node.X, node.Y - 1];
                if (neighbour != null)
                {
                    node.Nodes.Add(neighbour);
                    node.NodeUp = neighbour;
                }

                neighbour = neighboursMatrix[node.X, node.Y + 1];
                if (neighbour != null)
                {
                    node.Nodes.Add(neighbour);
                    node.NodeDown = neighbour;
                }
            }

            return GetShortestRouteToShelterForRegion(regionNodes);
        }
        private static long GetShortestRouteToShelterForRegion(List<MazeNode> nodes)
        {
            return nodes.Where(n => n.IsRobot).Sum(GetShortestRouteToShelterForSingleRobot);

        }
        
        private static long GetShortestRouteToShelterForSingleRobot(MazeNode startNode)
        {
            var queue = new Queue<MazeNode>();

            startNode.Visited = true;
            queue.Enqueue(startNode);
            while(queue.Count > 0)
            {
                var node = queue.Dequeue();
                if(node.IsShelter)
                {
                    return node.DistanceFromStart;
                }

                foreach(var connectingNode in node.Nodes.Where(n=>!n.Visited))
                {
                    connectingNode.DistanceFromStart = node.DistanceFromStart + 1;
                    connectingNode.Visited = true;
                    queue.Enqueue(connectingNode);
                }
            }

            throw new InvalidOperationException("Unable to find end");
        }
    }
}
