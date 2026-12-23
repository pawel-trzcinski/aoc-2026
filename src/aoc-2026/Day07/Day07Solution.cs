using aoc_2026.Day07.Instructions;
using aoc_2026.Day07.Lines;
using aoc_2026.Day07.Solvers;
using aoc_2026.Day07.Solvers.LineBased;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_2026.Day07
{
    public class Day07Solution : IDaySolution
    {
        public string Name => nameof(Day07);

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            Console.WriteLine("----------------------");
            var resultShovel = Solve(PuzzleInput.Input, "SHOVEL", out _);
            Console.WriteLine($"result shovel: {resultShovel}");

            Console.WriteLine("----------------------");
            var resultX = Solve(PuzzleInput.Input, "X", out bool targetReached);
            int solveCount = 0;
            while (!targetReached && solveCount < 10)
            {
                resultX = Solve(resultX, "X", out targetReached);
                ++solveCount;
            }

            if (!targetReached)
            {
                resultX = LineBasedSolver.Solve(PuzzleInput.Input, "X");
            }

            Console.WriteLine($"result X: {resultX}");
        }

        public string Solve(string puzzleInput, string targetName, out bool targetReached)
        {
            targetReached = true;
            var nodes = GetAllNodes(puzzleInput);
            Console.WriteLine($"total nodes: {nodes.Count}");
            Console.WriteLine($"Empty instructions count (after GetAllNodes): {nodes.Values.SelectMany(n => n.Instructions).Count(i => i.NodeInstructionType == InstructionType.Empty)}");

            string? discoveredTarget = TraverseNodes(nodes, targetName);
            if (!String.IsNullOrEmpty(discoveredTarget))
            {
                return discoveredTarget;
            }

            Console.WriteLine($"Empty instructions count (after traverse): {nodes.Values.SelectMany(n => n.Instructions).Count(i => i.NodeInstructionType == InstructionType.Empty)}");

            bool anySolved =
                    // Or maybe let's find all solved nodes with unsolved translation instruction
                    TranslationSolver.SolveAllTranslationsInSolvedNodes(nodes) +
                    // Or maybe lets try to find a tirange in the unsolved nodes
                    // we want three following:
                    // n1 = (A+n2) / 2
                    // n2 = (B+n3) / 2
                    // n3 = (C+n1) / 2
                    // Where:
                    //   A, B, C - solved nodes
                    //   n1, n2, n3 - unsolved nodes
                    TriangleSolver.SolveAllUnsolvedTriangles(nodes) +
                    // ord do reversal calcs for middles
                    MiddleSolver.SolveAllMiddlesInSolvedNodes(nodes) +
                    // any unsolved circle
                    CycleSolver.SolveCycle(nodes) +
                    // solved unsolved translation contained within unsolved middle where at leas one node is solved
                    MiddleAndMoveSolver.SolveMiddleAndMoveConjunction(nodes) +

                    // remove middles with the same A and B but different C
                    MiddleDuplicateSolver.RemoveMiddleDuplicates(nodes) > 0;
            
            Console.WriteLine($"Empty instructions count (before loop): {nodes.Values.SelectMany(n => n.Instructions).Count(i=>i.NodeInstructionType == InstructionType.Empty)}");
            while (anySolved)
            {
                discoveredTarget = TraverseNodes(nodes, targetName);
                if (!String.IsNullOrEmpty(discoveredTarget))
                {
                    return discoveredTarget;
                }

                anySolved = 
                    TranslationSolver.SolveAllTranslationsInSolvedNodes(nodes) + 
                    TriangleSolver.SolveAllUnsolvedTriangles(nodes) +
                    MiddleSolver.SolveAllMiddlesInSolvedNodes(nodes) + 
                    CycleSolver.SolveCycle(nodes) +
                    MiddleAndMoveSolver.SolveMiddleAndMoveConjunction(nodes) +
                    MiddleDuplicateSolver.RemoveMiddleDuplicates(nodes) > 0;

                Console.WriteLine($"Empty instructions count (in loop): {nodes.Values.SelectMany(n => n.Instructions).Count(i => i.NodeInstructionType == InstructionType.Empty)}");
            }

            //Console.WriteLine($"final nodes solved: {nodes.Count(v => v.Value.IsSolved)}");
            //Console.WriteLine($"final nodes unsolved: {nodes.Count(v => !v.Value.IsSolved)}");

            //Console.WriteLine("----------------------");
            //foreach (var node in nodes.Values.Where(n => !n.IsSolved))
            //{
            //    Console.WriteLine(node + (node.IsSolved ? " +" : ""));
            //    foreach (var instruction in node.Instructions)
            //    {
            //        Console.WriteLine($"  {instruction}{(instruction.IsSolved ? " +" : "")}");
            //    }
            //}

            //Console.WriteLine("----------------------");
            //foreach (var node in nodes.Values.Where(n => !n.IsSolved && n.Instructions.Count(i => !i.IsSolved && i.NodeInstructionType == InstructionType.Middle) > 1))
            //{
            //    Console.WriteLine(node + (node.IsSolved ? " +" : ""));
            //    foreach (var instruction in node.Instructions)
            //    {
            //        Console.WriteLine($"  {instruction.ToString(nodes)}{(instruction.IsSolved ? " +" : "")}");
            //    }
            //}

            //Console.WriteLine("----------------------");

            targetReached = false;
            var sb = new StringBuilder();
            foreach (var instruction in nodes.Values.SelectMany(n => n.Instructions))
            {
                sb.AppendLine(instruction.ToString());
            }

            return sb.ToString();
        }

        private static string? TraverseNodes(Dictionary<string, Node> nodes, string targetName)
        {
            var nodesQueue = new Queue<Node>(nodes.Values);
            int unsolvedCycles = 0;
            while (nodesQueue.Count > 0 && nodesQueue.Count >= unsolvedCycles)
            {
                Node node = nodesQueue.Dequeue();

                if (node.IsSolved)
                {
                    unsolvedCycles = 0;
                    continue;
                }

                bool allFakeInstructions = true;
                foreach (IInstruction instruction in node.Instructions)
                {
                    if (!instruction.DependsOn.All(d => nodes.ContainsKey(d)))
                    {
                        // fake instruction
                        continue;
                    }

                    allFakeInstructions = false;
                    if (instruction.DependsOn.All(d => nodes[d].IsSolved))
                    {
                        node.Solve(instruction, instruction.DependsOn.Select(d => nodes[d]).ToList());
                        unsolvedCycles = 0;
                        break;
                    }
                }

                if (allFakeInstructions)
                {
                    unsolvedCycles = 0;
                    continue;
                }

                if (node.IsSolved && node.Name == targetName)
                {
                    return $"{node.X},{node.Y}";
                }

                nodesQueue.Enqueue(node);
                ++unsolvedCycles;
            }

            return null;
        }
        
        private static Dictionary<string, Node> GetAllNodes(string puzzleInput)
        {
            IList<string> sanitizedInput = Sanitizer.SanitizeInput(puzzleInput);

            var result = new Dictionary<string, Node>();
            var instructions = new HashSet<string>();
            foreach (string line in sanitizedInput)
            {
                if (String.IsNullOrEmpty(line))
                {
                    continue;
                }

                if (!instructions.Add(line))
                {
                    continue;
                }

                string name = line.Substring(0, line.IndexOf(' '));
                if (!result.TryGetValue(name, out Node? node))
                {
                    node = new Node(name);
                    result.Add(name, node);
                }

                if (node.IsSolved)
                {
                    continue;
                }

                var match = EmptyInstruction.ParsePattern.Match(line);
                if (match.Success)
                {
                    IInstruction emptySolveInstruction = new EmptyInstruction(node, Convert.ToInt32(match.Groups[2].Value.Trim('+')), Convert.ToInt32(match.Groups[3].Value.Trim('+')));
                    node.AddInstruction(emptySolveInstruction);
                    node.Solve(emptySolveInstruction, new List<Node>());
                    continue;
                }

                match = MoveInstruction.ParsePattern.Match(line);
                if (match.Success)
                {
                    node.AddInstruction(new MoveInstruction(
                        node,
                        Convert.ToInt32(match.Groups[2].Value.Trim('+')),
                        Convert.ToInt32(match.Groups[3].Value.Trim('+')),
                        new string[] { match.Groups[4].Value }.ToList()));
                    continue;
                }

                match = MiddleInstruction.ParsePattern.Match(line);
                if (match.Success)
                {
                    node.AddInstruction(new MiddleInstruction(node, new string[] { match.Groups[2].Value, match.Groups[3].Value }.OrderBy(x => x).ToList()));
                    continue;
                }
            }


            return result;
        }
    }
}
