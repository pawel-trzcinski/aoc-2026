using aoc_2026.Day07.Instructions;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Solvers
{
    public static class CycleSolver
    {
        public static int SolveCycle(Dictionary<string, Node> nodes)
        {
            var unsolvedMoves = nodes
                .Values
                .Where(n => !n.IsSolved)
                .SelectMany(n => n.Instructions)
                .Where(i => !i.IsSolved && i.NodeInstructionType == InstructionType.Move)
                .Cast<MoveInstruction>().ToList();

            if (unsolvedMoves.Count < 3)
            {
                return 0;
            }

            // find a cycle with at least 1 node solved - buuut, after I just wrote it, I realized I will ahve nothing here after traversal
            for (int i = 0; i < unsolvedMoves.Count; ++i)
            {
                var first = unsolvedMoves[i];
                var cycle = new List<MoveInstruction> { first };

                var next = unsolvedMoves.FirstOrDefault(p => p.ParentNode.Name == cycle.Last().DependsOn.Single());
                while (next != null)
                {
                    if (next == first)
                    {
                        // cycle found - bud I dobt it wil be here
                        throw new Exception("Unexpected ccle found");
                    }

                    cycle.Add(next);
                    next = unsolvedMoves.FirstOrDefault(p => p.ParentNode.Name == cycle.Last().DependsOn.Single());
                }
            }

            return 0;
        }
    }
}
