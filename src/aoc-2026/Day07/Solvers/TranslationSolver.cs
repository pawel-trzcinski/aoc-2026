using aoc_2026.Day07.Instructions;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Solvers
{
    public static class TranslationSolver
    {
        public static int SolveAllTranslationsInSolvedNodes(Dictionary<string, Node> nodes)
        {
            int translationsSolved = 0;
            foreach (var node in nodes.Values.Where(n => n.IsSolved).ToArray())
            {
                foreach (MoveInstruction instruction in node.Instructions.Where(i => i.NodeInstructionType == InstructionType.Move && !i.IsSolved).Cast<MoveInstruction>())
                {
                    // get unsolved target node and solve it backwards
                    var dependentNodeName = instruction.DependsOn.Single();
                    if (!nodes.TryGetValue(dependentNodeName, out Node? dependentNode))
                    {
                        dependentNode = new Node(dependentNodeName);
                        nodes.Add(dependentNodeName, dependentNode);
                        ++translationsSolved;
                    }

                    dependentNode.Solve(new EmptyInstruction(dependentNode, 0 - instruction.XShift, 0 - instruction.YShift), new List<Node>() { node });
                }
            }

            return translationsSolved;
        }
    }
}
