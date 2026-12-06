using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026
{
    public interface IDaySolution
    {
        string Name { get; }
        void Solve();
    }
}
