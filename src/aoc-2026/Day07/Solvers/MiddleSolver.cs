using aoc_2026.Day07.Instructions;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Solvers
{
    public static class MiddleSolver
    {
        public static int SolveAllMiddlesInSolvedNodes(Dictionary<string, Node> nodes)
        {
            int middlesSolved = 0;
            foreach (var node in nodes.Values.Where(n => n.IsSolved).ToArray())
            {
                foreach (MiddleInstruction instruction in node.Instructions.Where(i => i.NodeInstructionType == InstructionType.Middle && !i.IsSolved).Cast<MiddleInstruction>())
                {
                    // If we have one dependency solved, then we can do it backwards
                    var solvedDependencies = instruction
                    .DependsOn
                    .Where(nodeName => nodes.ContainsKey(nodeName))
                    .Select(nodeName => nodes[nodeName])
                    .Where(n => n.IsSolved)
                    .ToArray();
                    if (solvedDependencies.Length == 1)
                    {
                        var solvedDependency = solvedDependencies[0];

                        string otherDependency = instruction.DependsOn.Single(d => d != solvedDependency.Name);
                        if (!nodes.ContainsKey(otherDependency) || !nodes[otherDependency].IsSolved)
                        {
                            var unsolvedDependency = otherDependency;

                            if (!nodes.TryGetValue(unsolvedDependency, out Node? unsolvedNode))
                            {
                                unsolvedNode = new Node(unsolvedDependency);
                                nodes.Add(unsolvedNode.Name, unsolvedNode);
                            }

                            unsolvedNode.Solve(new EmptyInstruction(unsolvedNode, 2 * node.X - solvedDependency.X, 2 * node.Y - solvedDependency.Y), new List<Node>());
                            ++middlesSolved;
                        }
                    }
                }
            }

            return middlesSolved;
        }
    }
}
