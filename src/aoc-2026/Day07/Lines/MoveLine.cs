namespace aoc_2026.Day07.Lines
{
    public class MoveLine : ConnectingLine
    {
        public int XShift { get; set; }
        public int YShift { get; set; }
        public string B { get; set; } = string.Empty;

        public override void FillConnections()
        {
            Connections.Clear();
            Connections.Add(B);
        }

        public override void Solve(Dictionary<string, ConnectingLine> allLines)
        {
            var start = allLines[B];
            X = start.X + XShift;
            Y = start.Y + YShift;
            IsSolved = true;
        }

        public override string ToString()
        {
            return $"{A} is {XShift},{YShift} from {B}";
        }
    }
}
