using aoc_2026.Day05.Buttons;
using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace aoc_2026.Day05
{
    public class Day05Solution : IDaySolution
    {
        public string Name => nameof(Day05);

        public void Solve()
        {
            var result = SolveCombinatorics(PuzzleInput.Input);
            Console.WriteLine($"result combinatorcs: {result}");

            result = SolveTreeTraversal(PuzzleInput.Input);
            Console.WriteLine($"result tree traversal: {result}");
        }

        public int SolveCombinatorics(string puzzleInput)
        {
            var buttons = ButtonsResolver.GetButtons(puzzleInput);

            var variations = new Combinatorics.Collections.Variations<IButton>(buttons, 3, Combinatorics.Collections.GenerateOption.WithRepetition);

            var numbers = new HashSet<int>();
            foreach(var variation in variations)
            {
                numbers.Add(ApplyButtonsToEmptyDisplay(variation));
            }

            return numbers.Sum();
        }

        private static int ApplyButtonsToEmptyDisplay(IReadOnlyList<IButton> buttons)
        {
            int display = 0;
            foreach(var button in buttons)
            {
                display = button.AlterDisplay(display);
            }

            return display;
        }

        public int SolveTreeTraversal(string puzzleInput)
        {
            var buttons = ButtonsResolver.GetButtons(puzzleInput);
            var numbers = new HashSet<int>();
            FanOut(buttons, 0, numbers);
            return numbers.Sum();
        }

        private static void FanOut(IReadOnlyCollection<IButton> buttons, int display, HashSet<int> numbers)
        {
            if (!numbers.Add(display))
            {
                // number already added; closing path
                // also prevents infinite cycles and duplication of substructures
                return;
            }

            int originalDisplay = display;

            foreach(var button in buttons)
            {
                int newDisplay = button.AlterDisplay(originalDisplay);

                if(newDisplay == originalDisplay)
                {
                    // no change in path; closing path
                    continue;
                }

                if(newDisplay > 9999)
                {
                    // to long result; closing path
                    continue;
                }

                FanOut(buttons, newDisplay, numbers);
            }
        }
    }
}
