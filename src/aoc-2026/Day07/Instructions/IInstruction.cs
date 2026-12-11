using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Instructions
{
    public interface IInstruction
    {
        public InstructionType NodeInstructionType { get; }
        public IReadOnlyList<string> DependsOn { get; }
        public Node ParentNode { get; }
        public bool IsSolved { get; }
        (int x, int y) Solve(Node node, IReadOnlyList<Node> dependencies);
        (int x, int y) SolveReverted(Node node, IReadOnlyList<Node> dependencies);
    }
}
