namespace aoc_2026.Day10
{
    public class MazeNode
    {
        public int X { get; init;  }
        public int Y { get; init; }
        public bool Visited { get; set; }

        public List<MazeNode> Nodes { get; } = new List<MazeNode>();
        public MazeNode? NodeUp { get; set; }
        public MazeNode? NodeDown { get; set; }
        public MazeNode? NodeLeft { get; set; }
        public MazeNode? NodeRight { get; set; }

        public bool IsRobot { get; init; }
        public bool IsShelter { get; init; }

        public int DistanceFromStart { get; set; }
    }
}
