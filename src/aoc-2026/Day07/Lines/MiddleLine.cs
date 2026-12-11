using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Lines
{
    internal class MiddleLine
    {
        public string A { get; set; } = string.Empty;
        public string B { get; set; } = string.Empty;
        public string C { get; set; } = string.Empty;
       
        public override string ToString()
        {
            return $"{A} is between {B} and {C}";
        }
    }
}
