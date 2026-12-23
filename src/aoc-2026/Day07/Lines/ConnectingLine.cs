using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Lines
{
    public abstract class ConnectingLine
    {
        public string A { get; set; } = string.Empty;

        public List<string> Connections { get; } = new List<string>();
        public abstract void FillConnections();

        public bool IsSolved { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public abstract void Solve(Dictionary<string, ConnectingLine> allLines);
    }
}
