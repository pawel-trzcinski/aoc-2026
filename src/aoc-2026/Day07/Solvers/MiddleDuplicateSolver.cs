using aoc_2026.Day07.Instructions;
using aoc_2026.Day07.Lines;
using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day07.Solvers
{
    public static class MiddleDuplicateSolver
    {
        public static int RemoveMiddleDuplicates(Dictionary<string, Node> nodes)
        {
            //int result = 0;
            //Dictionary<string, string> translations = new Dictionary<string, string>();
            //HashSet<string> originals = new HashSet<string>();
            //foreach (var node in nodes.Values.Where(n => !n.IsSolved && n.Instructions.Count(i => i.NodeInstructionType == InstructionType.Middle) > 1))
            //{
            //    result += SanitizeNode(node, nodes, originals, translations);
            //}



            return 0;

        }

        private static int SanitizeNode(Node node, Dictionary<string, Node> nodes, HashSet<string> originals, Dictionary<string, string> translations)
        {
            var middleInstructions = node.Instructions.Where(i => i.NodeInstructionType == InstructionType.Middle).ToList();

            int changes = 0;
            for (int firstOffset = 0; firstOffset < middleInstructions.Count; ++firstOffset)
            {
                var first = middleInstructions[firstOffset];
                //TranslateMiddleLine(first, translations);

                for (int i = firstOffset + 1; i < middleInstructions.Count; ++i)
                {
                    var current = middleInstructions[i];
                    //TranslateMiddleLine(current, translations);

                    if (first.ParentNode != current.ParentNode)
                    {
                        continue;
                    }

                    if (first.DependsOn[0] == current.DependsOn[0] && first.DependsOn[1] != current.DependsOn[1])
                    {
                        originals.Add(first.DependsOn[1]);
                        translations.TryAdd(current.DependsOn[1], first.DependsOn[1]);
                        //TranslateMiddleLine(current, translations);
                        ++changes;
                    }
                    else if (first.DependsOn[0] == current.DependsOn[1] && first.DependsOn[1] != current.DependsOn[0])
                    {
                        originals.Add(first.DependsOn[1]);
                        translations.TryAdd(current.DependsOn[0], first.DependsOn[1]);
                        //TranslateMiddleLine(current, translations);
                        ++changes;
                    }
                }
            }

            return changes;
        }

        //private static void TranslateMiddleLine(IInstruction line, Dictionary<string, string> translations)
        //{
        //    if (translations.TryGetValue(line.A, out string? newA))
        //    {
        //        line.A = newA;
        //    }

        //    if (translations.TryGetValue(line.B, out string? newB))
        //    {
        //        line.B = newB;
        //    }

        //    if (translations.TryGetValue(line.C, out string? newC))
        //    {
        //        line.C = newC;
        //    }
        //}
    }
}
