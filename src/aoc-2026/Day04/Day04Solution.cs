using System.Buffers;
using System.Diagnostics;
using System.Text;

namespace aoc_2026.Day04
{
    public class Day04Solution : IDaySolution
    {
        public string Name => nameof(Day04);

        private static readonly char[] PossibleColors = "roygbv".ToArray();

        public Task SolveAsync()
        {
            Solve();
            return Task.CompletedTask;
        }

        public void Solve()
        {
            var result = Solve(PuzzleInput.Input, false);
            Console.WriteLine($"result multiple: {result}");

            result = Solve(PuzzleInput.Input, true);
            Console.WriteLine($"result single: {result}");
        }

        public int Solve(string puzzleInput, bool merge)
        {
            if (!merge)
            {
                var lines = puzzleInput.Trim().Split('\r', '\n').Where(p => !String.IsNullOrWhiteSpace(p)).Select(p => p.Trim()).ToArray();

                return lines.Sum(SolveSingleBarcode);
            }

            var sb = new StringBuilder(puzzleInput.Length);
            using (var reader = new StringReader(puzzleInput))
            {
                string? line;
                while ((line = reader.ReadLine()) is not null)
                {
                    if (String.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    sb.Append(line.Trim());
                }
            }

            return SolveSingleBarcode(sb.ToString()); 
        }


        public int SolveSingleBarcode(string barcodeInput)
        {
            var barcode = new Barcode(barcodeInput);

            for (int instructionLength = 1; instructionLength <= barcode.Length; ++instructionLength)
            {
                var stopwatch = Stopwatch.StartNew();
                try
                {
                    if (InstructionExists(barcode, instructionLength))
                    {
                        return instructionLength;
                    }
                }
                finally
                {
                    Console.WriteLine($"Executed instruction length {instructionLength} in {stopwatch.Elapsed}");
                }
            }

            return barcode.Length;
        }

        private bool InstructionExists(Barcode barcode, int instructionLength)
        {
            var instruction = new char[instructionLength];
            Array.Fill(instruction, '?');

            for (int i = 0; i < barcode.Length; i += instruction.Length)
            {
                if (!InstructionCoversChunk(barcode, i, instruction))
                {
                    return false;
                }
            }

            return true;
        }

        private bool InstructionCoversChunk(Barcode barcode, int positon, char[] instruction)
        {
            for (int i = 0; i < instruction.Length; ++i)
            {
                char barcodeChar = barcode[i + positon];
                char instructionChar = instruction[i];

                // anything fits
                if(barcodeChar == '?')
                {
                    continue;
                }

                // barcode has real letter, mutate and go forward
                if(instructionChar == '?')
                {
                    instruction[i] = barcodeChar;
                    continue;
                }

                if (barcodeChar != instructionChar)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
