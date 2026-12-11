using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Lines
{
    public class MoveLine
    {
        public string A { get; set; } = string.Empty;
        public int X { get; set; }
        public int Y { get; set; }
        public string B { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{A} is {X},{Y} from {B}";
        }
    }
}
