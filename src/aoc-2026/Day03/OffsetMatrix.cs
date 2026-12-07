using System;
using System.Collections.Generic;
using System.Text;

namespace aoc_2026.Day03
{
    public class OffsetMatrix
    {
        private const char Tree = '#';
        private const char Empty = '.';

        private int[][] matrix;

        public int XOffset { get; set; }
        public int YOffset { get; set; }

        public int Width { get; set; }
        public int Height { get; set; }

        public OffsetMatrix(string puzzleInput)
        {
            var lines = puzzleInput.Trim().Split('\r', '\n').Where(p => !String.IsNullOrWhiteSpace(p)).Select(p => p.Trim()).ToArray();

            Width = lines[0].Length;
            Height = lines.Length;

            matrix = new int[Width][];
            for (int i = 0; i < Width; ++i)
            {
                matrix[i] = new int[Height];
                for (int j = 0; j < Height; ++j)
                {
                    matrix[i][j] = lines[j][i] == Tree ? 1 : 0;
                }
            }

            TrimBorders();
        }

        public int ValueAt(int x, int y)
        {
            return matrix[XOffset + x][YOffset + y];
        }

        public bool TreeAt(int x, int y)
        {
            return ValueAt(x, y) == 1;
        }

        /// <summary>
        /// Resize the forest so that we do not iterate over empty edges.
        /// </summary>
        private void TrimBorders()
        {
            // trim top
            bool treeFound = false;
            int sizeChange = 0;
            for (int y = 0; y < Height; ++y)
            {
                for (int x = 0; x < Width; ++x)
                {
                    if (ValueAt(x, y) == 1)
                    {
                        treeFound = true;
                        break;
                    }
                }

                if (treeFound)
                {
                    break;
                }

                ++sizeChange;
            }

            YOffset += sizeChange;
            Height -= sizeChange;
            Console.WriteLine($"TrimmedTop{Environment.NewLine}{ToString()}");

            // trim bottom
            treeFound = false;
            sizeChange = 0;
            for (int y = Height - 1; y >= 0; --y)
            {
                for (int x = 0; x < Width; ++x)
                {
                    if (ValueAt(x, y) == 1)
                    {
                        treeFound = true;
                        break;
                    }
                }

                if (treeFound)
                {
                    break;
                }

                ++sizeChange;
            }

            Height -= sizeChange;
            Console.WriteLine($"TrimmedBottom{Environment.NewLine}{ToString()}");

            // trim left
            treeFound = false;
            sizeChange = 0;
            for (int x = 0; x < Width; ++x)
            {
                for (int y = 0; y < Height; ++y)
                {
                    if (ValueAt(x, y) == 1)
                    {
                        treeFound = true;
                        break;
                    }
                }

                if (treeFound)
                {
                    break;
                }

                ++sizeChange;
            }

            XOffset += sizeChange;
            Width -= sizeChange;
            Console.WriteLine($"TrimmedLeft{Environment.NewLine}{ToString()}");

            // trim right
            treeFound = false;
            sizeChange = 0;
            for (int x = Width - 1; x >= 0; --x)
            {
                for (int y = 0; y < Height; ++y)
                {
                    if (ValueAt(x, y) == 1)
                    {
                        treeFound = true;
                        break;
                    }
                }

                if (treeFound)
                {
                    break;
                }

                ++sizeChange;
            }

            Width -= sizeChange;
            Console.WriteLine($"TrimmedRight{Environment.NewLine}{ToString()}");
        }

        public override string ToString()
        {
            var sb = new StringBuilder((Width + 1) * Height);

            for (int y = 0; y < Height; ++y)
            {
                for (int x = 0; x < Width; ++x)
                {
                    sb.Append(ValueAt(x, y) == 1 ? Tree : Empty);
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}
