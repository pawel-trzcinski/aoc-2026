using aoc_2026.Day07.Instructions;
using aoc_2026.Day07.Lines;
using aoc_2026.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_2026.Day07.Solvers.LineBased
{
    public static class LineBasedSolver
    {
        public static string Solve(string puzzleInput, string target)
        {
            var emptyLines = new List<EmptyLine>();
            var moveLines = new List<MoveLine>();
            var middleLines = new List<MiddleLine>();
            var connections = new Dictionary<string, HashSet<string>>();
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
                        emptyLines.Add(new EmptyLine
                        {
                            A = match.Groups[1].Value,
                            X = Convert.ToInt32(match.Groups[2].Value.Trim('+')),
                            Y = Convert.ToInt32(match.Groups[3].Value.Trim('+')),
                            IsSolved = true
                        });
                    }
                    else if ((match = MoveInstruction.ParsePattern.Match(line)).Success)
                    {
                        moveLines.Add(new MoveLine() 
                        { 
                            A = match.Groups[1].Value, 
                            XShift = Convert.ToInt32(match.Groups[2].Value.Trim('+')),
                            YShift = Convert.ToInt32(match.Groups[3].Value.Trim('+')), 
                            B = match.Groups[4].Value 
                        });
                    }
                    else if ((match = MiddleInstruction.ParsePattern.Match(line)).Success)
                    {
                        middleLines.Add(new MiddleLine() 
                        {
                            A = match.Groups[1].Value,
                            B = match.Groups[2].Value,
                            C = match.Groups[3].Value 
                        });
                    }
                    else
                    {
                        throw new Exception("Unrecognized line type");
                    }

                }
            }

            var allLines = new Dictionary<string, ConnectingLine>();
            foreach(var line in emptyLines)
            {
                allLines.Add(line.A, line);
            }
            foreach (var line in moveLines)
            {
                allLines.Add(line.A, line);
            }
            foreach (var line in middleLines)
            {
                allLines.Add(line.A, line);
            }

            foreach(var line in allLines.Values)
            {
                line.FillConnections();
                if(!connections.TryGetValue(line.A, out HashSet<string>? dependencies))
                {
                    dependencies = new HashSet<string>();
                    connections.Add(line.A, dependencies);
                }

                dependencies.AddMany(line.Connections);

                // we do this as not all lines are actually created; some of them are mentioned only in dependencies
                foreach(var dependency in line.Connections)
                {
                    if (!connections.TryGetValue(dependency, out HashSet<string>? set))
                    {
                        set = new HashSet<string>();
                        connections.Add(dependency, set);
                    }

                    set.Add(line.A);
                }
            }

            //add not rooted lines
            foreach (var line in allLines.Values.ToArray())
            {
                foreach(var dependency in line.Connections)
                {
                    if (!allLines.ContainsKey(dependency))
                    {
                        allLines.Add(dependency, new EmptyLine { A = dependency });
                    }
                }
            }

            Solve(allLines, connections);
            var xNode = allLines[target];
            return $"{xNode.X},{xNode.Y}";
        }

        private static void Solve(Dictionary<string, ConnectingLine> allLines, Dictionary<string, HashSet<string>> connections)
        {
            var queue = new Queue<ConnectingLine>();
            
            // start from all solved lines and go down
            foreach(var line in allLines.Values.Where(l=>!l.IsSolved))
            {
                queue.Enqueue(line);
            }

            int idleLoops = 0;
            while(queue.Count > 0 && idleLoops <= queue.Count)
            {
                var current = queue.Dequeue();
                if (LineIsSolvable(current, allLines))
                {
                    idleLoops = 0;
                    current.Solve(allLines);
                }
                else
                {
                    ++idleLoops;
                    queue.Enqueue(current);
                }
            }
        }

        private static bool LineIsSolvable(ConnectingLine line, Dictionary<string, ConnectingLine> allLines) 
        {
            if(!line.IsSolved && line.Connections.Count == 0)
            {
                return false;
            }

            // all dependencies are solved
            foreach(string dependency in line.Connections)
            {
                if (!allLines.ContainsKey(dependency))
                {
                    return false;
                }

                if (!allLines[dependency].IsSolved)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
