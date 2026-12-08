using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace aoc_2026.Day04
{
    public class Barcode
    {
        private char[] barcodeString;
        public int Length { get; }

        public char this[int index]
        {
            get => barcodeString[index];
            set
            {
                barcodeString[index] = value;
            }
        }

        public Barcode(string barcode)
        {
            // length with trimmed question marks
            Length = CalculateLength(barcode);

            barcodeString = new char[Length * 2];
            Array.Copy(barcode.ToArray(), 0, barcodeString, 0, Length);
            Array.Fill(barcodeString, '?', Length, Length);
        }

        private static int CalculateLength(string barcode)
        {
            for(int i=barcode.Length-1; i >=0; --i)
            {
                if (barcode[i] != '?')
                {
                    return i + 1;
                }
            }

            return 1;
        }
    }
}
