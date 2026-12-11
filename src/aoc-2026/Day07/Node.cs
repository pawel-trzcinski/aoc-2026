using aoc_2026.Day07.Instructions;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07
{
    public class Node
    {
        public string Name { get; }

        private readonly HashSet<IInstruction> instructions = new HashSet<IInstruction>();
        public IReadOnlyList<IInstruction> Instructions => instructions.ToList();
        public bool IsSolved { get; private set; }

        public int X { get; private set; }
        public int Y { get; private set; }

        public Node(string name)
        {
            Name = name;
        }

        public void Solve(IInstruction instruction, IReadOnlyList<Node> dependencies)
        {
            (int x, int y) = instruction.Solve(this, dependencies);
            X = x;
            Y = y;
            IsSolved = true;
        }

        public void AddInstruction(IInstruction instruction)
        {
            if (instructions.Contains(instruction))
            {
                return;
            }

            instructions.Add(instruction);
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
