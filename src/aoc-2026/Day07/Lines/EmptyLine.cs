using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Lines
{
    public class EmptyLine
    {
        public string A { get; set; } = string.Empty;
        public int X { get; set; }
        public int Y { get; set; }

        public override string ToString()
        {
            return $"{A} is at {X},{Y}";
        }
    }
}
