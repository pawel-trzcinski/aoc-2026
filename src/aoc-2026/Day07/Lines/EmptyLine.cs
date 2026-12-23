namespace aoc_2026.Day07.Lines
{
    public class EmptyLine : ConnectingLine
    {
        public override void FillConnections()
        {
            this.Connections.Clear();
        }

        public override void Solve(Dictionary<string, ConnectingLine> allLines)
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return $"{A} is at {X},{Y}";
        }
    }
}
