using aoc_2026.Day07.Instructions;
using aoc_2026.Day07.Lines;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace aoc_2026.Day07
{
    public static class Sanitizer
    {
        public static IList<String> SanitizeInput(string puzzleInput)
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
            int irerationsCount = 0;
            while ((emptyCorrections > 0 || moveCorrections > 0 || middleCorrections > 0) && irerationsCount < 500)
            {
                emptyCorrections = SanitizeEmptyLines(emptyLines, originals, translations);
                moveCorrections = SanitizeMoveLines(moveLines, originals, translations);
                middleCorrections = SanitizeMiddleLines(middleLines, originals, translations);

                // remmove middleLine tautologies
                middleLines = middleLines.Where(l => !IgnoreMiddleTautology(l)).ToList();

                ++irerationsCount;
                //Console.WriteLine($"{irerationsCount}: {emptyCorrections} {moveCorrections} {middleCorrections}");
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
                        if (originals.Add(first.A))
                        {
                            translations.TryAdd(current.A, first.A);
                            TranslateEmptyLine(current, translations);
                        }
                        else
                        {
                            originals.Add(current.A);
                            translations.TryAdd(first.A, current.A);
                            TranslateEmptyLine(first, translations);
                        }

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

                    if (current.X == 0 - first.X && current.Y == 0 - first.Y && (current.A == first.B || current.B == first.A))
                    {
                        ReverseMoveLine(current);
                    }

                    if (current.X == first.X && current.Y == first.Y)
                    {
                        if (current.A == first.A && current.B != first.B)
                        {
                            // the same A but with different B
                            if (originals.Add(first.B))
                            {
                                translations.TryAdd(current.B, first.B);
                                TranslateMoveLine(current, translations);
                            }
                            else
                            {
                                originals.Add(current.B);
                                translations.TryAdd(first.B, current.B);
                                TranslateMoveLine(first, translations);
                            }
                            ++changes;
                        }
                        else if (current.A != first.A && current.B == first.B)
                        {
                            // the same B but with different A
                            if (originals.Add(first.A))
                            {
                                translations.TryAdd(current.A, first.A);
                                TranslateMoveLine(current, translations);
                            }
                            else
                            {
                                originals.Add(current.A);
                                translations.TryAdd(first.A, current.A);
                                TranslateMoveLine(first, translations);
                            }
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
            if (translations.TryGetValue(line.A, out string? newA))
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

                if (IgnoreMiddleTautology(first))
                {
                    continue;
                }

                TranslateMiddleLine(first, translations);
                for (int i = firstOffset + 1; i < middleLines.Count; ++i)
                {
                    var current = middleLines[i];
                    if (IgnoreMiddleTautology(current))
                    {
                        continue;
                    }

                    TranslateMiddleLine(current, translations);

                    if (current.B == first.C && current.C == first.B)
                    {
                        ReverseMiddleLine(current);
                    }

                    if (current.A != first.A && current.B == first.B && current.C == first.C)
                    {
                        // the same B and C but with different A
                        if (originals.Add(first.A))
                        {
                            translations.TryAdd(current.A, first.A);
                            TranslateMiddleLine(current, translations);
                        }
                        else
                        {
                            originals.Add(current.A);
                            translations.TryAdd(first.A, current.A);
                            TranslateMiddleLine(first, translations);
                        }

                        ++changes;
                    }

                    // the same A but with one different B or C
                    if(first.A == current.A)
                    {
                        if(
                            first.ToString() == "PJD is between MBKT and SB"
                            &&
                            current.ToString() == "PJD is between PG and SB"
                            )
                        {
                            Console.WriteLine("No k...");
                        }

                        if (first.B == current.B && first.C != current.C)
                        {
                            if (originals.Add(first.C))
                            {
                                translations.TryAdd(current.C, first.C);
                                TranslateMiddleLine(current, translations);
                            }
                            else
                            {
                                originals.Add(current.C);
                                translations.TryAdd(first.C, current.C);
                                TranslateMiddleLine(first, translations);
                            }

                            ++changes;
                        }
                        else if (first.B != current.B && first.C == current.C)
                        {
                            if (originals.Add(first.B))
                            {
                                translations.TryAdd(current.B, first.B);
                                TranslateMiddleLine(current, translations);
                            }
                            else
                            {
                                originals.Add(current.B);
                                translations.TryAdd(first.B, current.B);
                                TranslateMiddleLine(first, translations);
                            }

                            ++changes;
                        }
                        else if(first.B == current.C && first.C != current.B)
                        {
                            if (originals.Add(first.C))
                            {
                                translations.TryAdd(current.B, first.C);
                                TranslateMiddleLine(current, translations);
                            }
                            else
                            {
                                originals.Add(current.B);
                                translations.TryAdd(first.C, current.B);
                                TranslateMiddleLine(first, translations);
                            }

                            ++changes;
                        }
                    }
                }
            }

            return changes;
        }

        private static bool IgnoreMiddleTautology(MiddleLine line)
        {
            return line.B == line.C || line.A == line.B || line.A == line.C;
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
    }
}
