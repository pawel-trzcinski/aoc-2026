namespace aoc_2026.Day07.Lines
{
    internal class MiddleLine : ConnectingLine
    {
        public string B { get; set; } = string.Empty;
        public string C { get; set; } = string.Empty;

        public override void FillConnections()
        {
            this.Connections.Clear();
            Connections.Add(B);
            Connections.Add(C);
        }

        public override void Solve(Dictionary<string, ConnectingLine> allLines)
        {
            var node1 = allLines[B];
            var node2 = allLines[C];

            X = (node1.X + node2.X) / 2;
            Y = (node1.Y + node2.Y) / 2;
            IsSolved = true;
        }

        public override string ToString()
        {
            return $"{A} is between {B} and {C}";
        }
    }
}
