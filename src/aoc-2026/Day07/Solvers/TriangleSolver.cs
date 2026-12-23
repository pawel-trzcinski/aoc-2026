using aoc_2026.Day07.Instructions;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Solvers
{
    public static class TriangleSolver
    {
        public static int SolveAllUnsolvedTriangles(Dictionary<string, Node> nodes)
        {
            // we want three following:
            // n1 = (A+n2) / 2
            // n2 = (B+n3) / 2
            // n3 = (C+n1) / 2
            // Where:
            //   A, B, C - solved nodes
            //   n1, n2, n3 - unsolved nodes

            // As those ar llinear equations, they are good por calculating both X and Y coordinates

            // Solved equations:
            // n1 = (4A+2B+C)/7
            // n2 = (A+4B+2C)/7
            // n3 = (2A+B+4C)/7

            var unsolvedTriangle = FindAndSolveUnsolvedTriangle(nodes);
            int solvedTriangles = 0;
            while (FindAndSolveUnsolvedTriangle(nodes))
            {
                ++solvedTriangles;
            }

            return solvedTriangles;
        }

        private static bool FindAndSolveUnsolvedTriangle(Dictionary<string, Node> nodes)
        {
            var unsolvedMiddleInstructions = nodes
                .Values
                .Where(n => !n.IsSolved)
                .SelectMany(i => i.Instructions)
                .Where(i => !i.IsSolved && i.NodeInstructionType == InstructionType.Middle)
                .Cast<MiddleInstruction>();

            var triangleBordersCandidates = new List<(MiddleInstruction instruction, string? solvedDependency, string? unsolvedDependency)>();
            foreach (var instruction in unsolvedMiddleInstructions)
            {
                var analysis = AnalyzeDependencies(nodes, instruction);
                if (analysis.solvedDependency != null && analysis.unsolvedDependency != null)
                {
                    triangleBordersCandidates.Add(analysis);
                }
            }

            for (int n1Index = 0; n1Index < triangleBordersCandidates.Count; ++n1Index)
            {
                // x
                var xCandidate = triangleBordersCandidates[n1Index];
                string n1SolvedDependency = xCandidate.solvedDependency!; // A
                string n1UnsolvedDependency = xCandidate.unsolvedDependency!; // y

                foreach (var yCandidate in triangleBordersCandidates.Where(c => c.instruction.ParentNode.Name == n1UnsolvedDependency))
                {
                    // y
                    string n2SolvedDependency = yCandidate.solvedDependency!; // B
                    string n2UnsolvedDependency = yCandidate.unsolvedDependency!; // z

                    foreach (var zCandidate in triangleBordersCandidates.Where(c => c.instruction.ParentNode.Name == n2UnsolvedDependency))
                    {
                        // z
                        string n3SolvedDependency = zCandidate.solvedDependency!; // C
                        string n3UnsolvedDependency = zCandidate.unsolvedDependency!; // x

                        if (n3UnsolvedDependency == triangleBordersCandidates[n1Index].instruction.ParentNode.Name)
                        {
                            Console.WriteLine("Dasfg");
                            SolveTriangle(
                                xCandidate.instruction,
                                yCandidate.instruction,
                                zCandidate.instruction,
                                nodes[n1SolvedDependency],
                                nodes[n2SolvedDependency],
                                nodes[n3SolvedDependency]);
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static (MiddleInstruction instruction, string? solvedDependency, string? unsolvedDependency) AnalyzeDependencies(Dictionary<string, Node> nodes, MiddleInstruction instruction)
        {
            string? solvedDependency = null;
            string? unsolvedDependency = null;
            var solvedDependencies = instruction
                .DependsOn
                .Where(nodeName => nodes.ContainsKey(nodeName))
                .Select(nodeName => nodes[nodeName])
                .Where(n => n.IsSolved)
                .ToArray();
            if (solvedDependencies.Length == 1)
            {
                solvedDependency = solvedDependencies[0].Name;

                string otherDependency = instruction.DependsOn.Single(d => d != solvedDependency);
                if (!nodes.ContainsKey(otherDependency) || !nodes[otherDependency].IsSolved)
                {
                    unsolvedDependency = otherDependency;
                }
            }

            return (instruction, solvedDependency, unsolvedDependency);
        }

        private static void SolveTriangle(MiddleInstruction n1, MiddleInstruction n2, MiddleInstruction n3, Node A, Node B, Node C)
        {
            // n1 = (A + n2) / 2
            // n2 = (B + n3) / 2
            // n3 = (C + n1) / 2

            // n1 = (4A+2B+C)/7
            // n2 = (A+4B+2C)/7
            // n3 = (2A+B+4C)/7

            int n1x = (4 * A.X + 2 * B.X + 1 * C.X) / 7;
            int n2x = (1 * A.X + 4 * B.X + 2 * C.X) / 7;
            int n3x = (2 * A.X + 1 * B.X + 4 * C.X) / 7;

            int n1y = (4 * A.Y + 2 * B.Y + 1 * C.Y) / 7;
            int n2y = (1 * A.Y + 4 * B.Y + 2 * C.Y) / 7;
            int n3y = (2 * A.Y + 1 * B.Y + 4 * C.Y) / 7;

            n1.ParentNode.Solve(new EmptyInstruction(n1.ParentNode, n1x, n1y), new List<Node>());
            n2.ParentNode.Solve(new EmptyInstruction(n2.ParentNode, n2x, n2y), new List<Node>());
            n3.ParentNode.Solve(new EmptyInstruction(n3.ParentNode, n3x, n3y), new List<Node>());
        }
    }
}
