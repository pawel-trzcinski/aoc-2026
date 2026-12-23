using aoc_2026.Day07.Instructions;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Solvers
{
    public static class MiddleAndMoveSolver
    {
        public static int SolveMiddleAndMoveConjunction(Dictionary<string, Node> nodes)
        {
            var unsolvedMiddles = nodes
                .Values
                .SelectMany(n => n.Instructions)
                .Where(i => !i.IsSolved && i.NodeInstructionType == InstructionType.Middle)
                .Cast<MiddleInstruction>();

            int solvedCount = 0;
            foreach (var middle in unsolvedMiddles)
            {
                bool parentSolved = middle.ParentNode.IsSolved;
                bool dep0Solved = nodes.ContainsKey(middle.DependsOn[0]) && nodes[middle.DependsOn[0]].IsSolved;
                bool dep1Solved = nodes.ContainsKey(middle.DependsOn[0]) && nodes[middle.DependsOn[0]].IsSolved;

                if (!parentSolved && !dep0Solved && !dep1Solved)
                {
                    continue;
                }

                // find matching move
                var aMove = nodes
                    .Values
                .SelectMany(n => n.Instructions)
                .Where(i => !i.IsSolved && i.NodeInstructionType == InstructionType.Move)
                .Cast<MoveInstruction>()
                .FirstOrDefault(i =>
                    (i.ParentNode.Name == middle.ParentNode.Name && i.DependsOn[0] == middle.DependsOn[0])
                    ||
                    (i.ParentNode.Name == middle.DependsOn[0] && i.DependsOn[0] == middle.ParentNode.Name)
                    );
                if (aMove != null)
                {
                    // TOOD
                    ++solvedCount;
                    continue;
                }

                var bMove = nodes
                    .Values
                .SelectMany(n => n.Instructions)
                .Where(i => !i.IsSolved && i.NodeInstructionType == InstructionType.Move)
                .Cast<MoveInstruction>()
                .FirstOrDefault(i =>
                    (i.ParentNode.Name == middle.ParentNode.Name && i.DependsOn[0] == middle.DependsOn[1])
                    ||
                    (i.ParentNode.Name == middle.DependsOn[1] && i.DependsOn[0] == middle.ParentNode.Name)
                    );
                if (bMove != null)
                {
                    // TOOD
                    ++solvedCount;
                    continue;
                }

                var cMove = nodes
                    .Values
                .SelectMany(n => n.Instructions)
                .Where(i => !i.IsSolved && i.NodeInstructionType == InstructionType.Move)
                .Cast<MoveInstruction>()
                .FirstOrDefault(i =>
                    (i.ParentNode.Name == middle.DependsOn[0] && i.DependsOn[0] == middle.DependsOn[1])
                    ||
                    (i.ParentNode.Name == middle.DependsOn[1] && i.DependsOn[0] == middle.DependsOn[0])
                    );
                if (cMove != null)
                {
                    // TOOD
                    ++solvedCount;
                    continue;
                }

            }

            return solvedCount;
        }
    }
}
