using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_2026.Day07.Instructions
{
    public class MiddleInstruction : IInstruction
    {
        public InstructionType NodeInstructionType { get; } = InstructionType.Middle;

        //Z is between X and Y
        public static Regex ParsePattern { get; } = new Regex(@"([A-Z]+)\sis\sbetween\s([A-Z]+)\sand\s([A-Z]+)", RegexOptions.Compiled);

        public IReadOnlyList<string> DependsOn { get; }

        public Node ParentNode { get; }
        public bool IsSolved { get; private set; }

        public MiddleInstruction(Node node, IReadOnlyList<string> dependsOn)
        {
            ParentNode = node;
            DependsOn = dependsOn;
        }

        public (int x, int y) Solve(Node node, IReadOnlyList<Node> dependencies)
        {
            if (IsSolved)
            {
                throw new NotSupportedException();
            }

            if (dependencies.Count != 2)
            {
                throw new ArgumentException(nameof(dependencies));
            }

            IsSolved = true;

            Node node1 = dependencies[0];
            Node node2 = dependencies[1];

            return ((node1.X + node2.X) / 2, (node1.Y + node2.Y) / 2);
        }

        public (int x, int y) SolveReverted(Node node, IReadOnlyList<Node> dependencies)
        {
            throw new NotSupportedException();
        }
    }
}
