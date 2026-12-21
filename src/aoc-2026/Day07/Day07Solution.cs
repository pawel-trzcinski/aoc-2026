using aoc_2026.Day07.Instructions;
using aoc_2026.Day07.Lines;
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
            var resultShovel = Solve(PuzzleInput.Input, "SHOVEL");
            Console.WriteLine($"result shovel: {resultShovel}");

            var resultX = Solve(PuzzleInput.Input, "X");
            Console.WriteLine($"result X: {resultX}");
        }

        public string Solve(string puzzleInput, string targetName)
        {
            var nodes = GetAllNodes(puzzleInput);
            Console.WriteLine($"total nodes: {nodes.Count}");

            string? discoveredTarget = TraverseNodes(nodes, targetName);
            Console.WriteLine($"initial traversal nodes solved: {nodes.Count(v => v.Value.IsSolved)}");
            if (!String.IsNullOrEmpty(discoveredTarget))
            {
                return discoveredTarget;
            }

            // Or maybe let's find all solved nodes with unsolved translation instruction
            int translationSolved = SolveAllTranslationsInSolvedNodes(nodes);

            // Or maybe lets try to find a tirange in the unsolved nodes
            // we want three following:
            // n1 = (A+n2) / 2
            // n2 = (B+n3) / 2
            // n3 = (C+n1) / 2
            // Where:
            //   A, B, C - solved nodes
            //   n1, n2, n3 - unsolved nodes
            int trianglesSolved = SolveAllUnsolvedTriangles(nodes);

            // ord do reversal calcs for middles
            int middlesSolved = SolveAllMiddlesInSolvedNodes(nodes);

            // any unsolved circle
            int cyclesSolved = SolveCycle(nodes);

            // solved unsolved translation contained within unsolved middle where at leas one node is solved
            int middleAndMoveConjunctionSolved = SolveMiddleAndMoveConjunction(nodes);

            bool anySolved = translationSolved + trianglesSolved + middlesSolved > 0;
            while (anySolved)
            {
                discoveredTarget = TraverseNodes(nodes, targetName);
                if (!String.IsNullOrEmpty(discoveredTarget))
                {
                    return discoveredTarget;
                }

                translationSolved = SolveAllTranslationsInSolvedNodes(nodes);
                translationSolved = SolveAllUnsolvedTriangles(nodes);
                middlesSolved = SolveAllMiddlesInSolvedNodes(nodes);
                cyclesSolved = SolveCycle(nodes);
                middleAndMoveConjunctionSolved = SolveMiddleAndMoveConjunction(nodes);

                anySolved = translationSolved + trianglesSolved + middlesSolved + cyclesSolved + middleAndMoveConjunctionSolved > 0;
            }

            Console.WriteLine($"after reverse translation and tringles solved: {nodes.Count(v => v.Value.IsSolved)}");

            return "BUMMER, NO SOLUTION FOUND";
        }

        private static int SolveMiddleAndMoveConjunction(Dictionary<string, Node> nodes)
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
                if(aMove != null)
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

        private static int SolveCycle(Dictionary<string, Node> nodes)
        {
            var unsolvedMoves = nodes
                .Values
                .Where(n => !n.IsSolved)
                .SelectMany(n => n.Instructions)
                .Where(i => !i.IsSolved && i.NodeInstructionType == InstructionType.Move)
                .Cast<MoveInstruction>().ToList();

            if(unsolvedMoves.Count < 3)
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
                    if(next == first)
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

        private static int SolveAllMiddlesInSolvedNodes(Dictionary<string, Node> nodes)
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

        private static int SolveAllTranslationsInSolvedNodes(Dictionary<string, Node> nodes)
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

        private static int SolveAllUnsolvedTriangles(Dictionary<string, Node> nodes)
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
        private static IList<String> SanitizeInput(string puzzleInput)
        {
            var emptyLines = new List<EmptyLine>();
            var moveLines = new List<MoveLine>();
            var middleLines = new List<MiddleLine>();
            using (var reader = new StringReader(puzzleInput))
            {
                var instructions = new HashSet<string>();
                string? line;
                while ((line = reader.ReadLine()?.Trim()) is not null)
                {
                    if (String.IsNullOrEmpty(line))
                    {
                        continue;
                    }

                    if (!instructions.Add(line))
                    {
                        continue;
                    }

                    Match match;
                    if ((match = EmptyInstruction.ParsePattern.Match(line)).Success)
                    {
                        emptyLines.Add(new EmptyLine { A = match.Groups[1].Value, X = Convert.ToInt32(match.Groups[2].Value.Trim('+')), Y = Convert.ToInt32(match.Groups[3].Value.Trim('+')) });
                    }
                    else if ((match = MoveInstruction.ParsePattern.Match(line)).Success)
                    {
                        moveLines.Add(new MoveLine() { A = match.Groups[1].Value, X = Convert.ToInt32(match.Groups[2].Value.Trim('+')), Y = Convert.ToInt32(match.Groups[3].Value.Trim('+')), B = match.Groups[4].Value });
                    }
                    else if ((match = MiddleInstruction.ParsePattern.Match(line)).Success)
                    {
                        middleLines.Add(new MiddleLine() { A = match.Groups[1].Value, B = match.Groups[2].Value, C = match.Groups[3].Value });
                    }
                    else
                    {
                        throw new Exception("Unrecognized line type");
                    }
                }
            }

            var originals = new HashSet<string>();
            var translations = new Dictionary<string, string>();

            int emptyCorrections = 666;
            int moveCorrections = 666;
            int middleCorrections = 666;
            while(emptyCorrections > 0 || moveCorrections > 0 || middleCorrections > 0)
            {
                emptyCorrections = SanitizeEmptyLines(emptyLines, originals, translations);
                moveCorrections = SanitizeMoveLines(moveLines, originals, translations);
                middleCorrections = SanitizeMiddleLines(middleLines, originals, translations);
            }
           
            return emptyLines.Select(l => l.ToString()).Concat(moveLines.Select(l => l.ToString())).Concat(middleLines.Select(l => l.ToString())).Distinct().ToList();
        }

        private static int SanitizeEmptyLines(List<EmptyLine> emptyLines, HashSet<string> originals, Dictionary<string, string> translations)
        {
            int changes = 0;
            for (int firstOffset = 0; firstOffset < emptyLines.Count; ++firstOffset)
            {
                var first = emptyLines[firstOffset];
                TranslateEmptyLine(first, translations);
                for (int i = firstOffset + 1; i < emptyLines.Count; ++i)
                {
                    var current = emptyLines[i];
                    TranslateEmptyLine(current, translations);

                    if (current.A != first.A && current.X == first.X && current.Y == first.Y)
                    {
                        // the same coordinates with different A
                        originals.Add(first.A);

                        translations.TryAdd(current.A, first.A);
                        TranslateEmptyLine(current, translations);
                        ++changes;
                    }
                }
            }

            return changes;
        }
        
        private static void TranslateEmptyLine(EmptyLine line, Dictionary<string, string> translations)
        {
            if (translations.TryGetValue(line.A, out string? newA))
            {
                line.A = newA;
            }
        }

        private static int SanitizeMoveLines(List<MoveLine> moveLines, HashSet<string> originals, Dictionary<string, string> translations)
        {
            int changes = 0;
            for (int firstOffset = 0; firstOffset < moveLines.Count; ++firstOffset)
            {
                var first = moveLines[firstOffset];
                TranslateMoveLine(first, translations);
                for (int i = firstOffset + 1; i < moveLines.Count; ++i)
                {
                    var current = moveLines[i];
                    TranslateMoveLine(current, translations);

                    if(current.X == 0-first.X && current.Y == 0-first.Y &&(current.A == first.B || current.B == first.A))
                    {
                        ReverseMoveLine(current);
                    }

                    if (current.X == first.X && current.Y == first.Y)
                    {
                        if (current.A == first.A && current.B != first.B)
                        {
                            // the same A but with different B
                            originals.Add(first.B);

                            translations.TryAdd(current.B, first.B);
                            TranslateMoveLine(current, translations);
                            ++changes;
                        }
                        else if (current.A != first.A && current.B == first.B)
                        {
                            // the same B but with different A
                            originals.Add(first.A);

                            translations.TryAdd(current.A, first.A);
                            TranslateMoveLine(current, translations);
                            ++changes;
                        }
                    }
                }
            }

            return changes;
        }

        private static void ReverseMoveLine(MoveLine line)
        {
            var original = new MoveLine() { A = line.A, X = line.X, Y = line.Y, B = line.B };
            line.A = original.B;
            line.X = 0 - original.X;
            line.Y = 0 - original.Y;
            line.B = original.A;
        }

        private static void TranslateMoveLine(MoveLine line, Dictionary<string, string> translations)
        {
            if(translations.TryGetValue(line.A, out string? newA))
            {
                line.A = newA;
            }

            if (translations.TryGetValue(line.B, out string? newB))
            {
                line.B = newB;
            }
        }

        private static int SanitizeMiddleLines(List<MiddleLine> middleLines, HashSet<string> originals, Dictionary<string, string> translations)
        {
            int changes = 0;
            for (int firstOffset = 0; firstOffset < middleLines.Count; ++firstOffset)
            {
                var first = middleLines[firstOffset];
                TranslateMiddleLine(first, translations);
                for (int i = firstOffset + 1; i < middleLines.Count; ++i)
                {
                    var current = middleLines[i];
                    TranslateMiddleLine(current, translations);

                    if (current.B == first.C && current.C == first.B)
                    {
                        ReverseMiddleLine(current);
                    }

                    if (current.A != first.A && current.B == first.B && current.C == first.C)
                    {
                        // the same B and C but with different A
                        originals.Add(first.A);

                        translations.TryAdd(current.A, first.A);
                        TranslateMiddleLine(current, translations);
                        ++changes;
                    }
                }
            }

            return changes;
        }

        private static void ReverseMiddleLine(MiddleLine line)
        {
            var original = new MiddleLine() { A = line.A, B = line.B, C = line.C };
            line.A = original.B;
            line.B = original.C;
            line.C = original.B;
        }

        private static void TranslateMiddleLine(MiddleLine line, Dictionary<string, string> translations)
        {
            if (translations.TryGetValue(line.A, out string? newA))
            {
                line.A = newA;
            }

            if (translations.TryGetValue(line.B, out string? newB))
            {
                line.B = newB;
            }

            if (translations.TryGetValue(line.C, out string? newC))
            {
                line.C = newC;
            }
        }

        private static Dictionary<string, Node> GetAllNodes(string puzzleInput)
        {
            IList<string> sanitizedInput = SanitizeInput(puzzleInput);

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
                    node.Solve(new EmptyInstruction(node, Convert.ToInt32(match.Groups[2].Value.Trim('+')), Convert.ToInt32(match.Groups[3].Value.Trim('+'))), new List<Node>());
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
                    node.AddInstruction(new MiddleInstruction(node, new string[] { match.Groups[2].Value, match.Groups[3].Value }.ToList()));
                    continue;
                }
            }


            return result;
        }
    }
}
