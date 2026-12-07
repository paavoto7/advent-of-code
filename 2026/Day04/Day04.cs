using System.Text;
using Utils;

namespace AoC2026.Day04;

// I will improve, performance and readability, of the program
// and provide documentation as soon as I have time.
// This is the initial version I solved day 4 with.

// Day 4: Perilous Pier
// Approach:
//  - General
//  - Part 1: 
//  - Part 2:
// Complexity:

/// <summary>
/// Solution for Advent of Code 2026 day 4.
/// </summary>
public sealed class Solution : Solution<string[], long>
{
    private static readonly char Illegible = '?';

    /// <summary>
    /// Run a window starting from ltrCount over the barcode and see if the
    /// length of substring is possible.
    /// </summary>
    private static int ProcessOne(string barcode, int ltrCount)
    {
        // Only question mark or additionally one character
        if (ltrCount < 2)
            return 1;

        int windowSize = ltrCount;
        char[] window = new char[barcode.Length];
        while (windowSize <= barcode.Length)
        {
            int start = 0;
            Array.Fill(window, '?');
        outer: while (true)
            {
                for (int i = 0; i < windowSize; i++)
                {
                    int ind = start + i;
                    if (ind >= barcode.Length)
                    {
                        return windowSize;
                    }
                    if (barcode[ind] != Illegible && window[i] == Illegible)
                    {
                        window[i] = barcode[ind];
                    }
                    else if (barcode[ind] != Illegible && window[i] != barcode[ind])
                    {
                        break outer;
                    }
                }
                start += windowSize;
            }
            windowSize++;
        }
        return 0;
    }

    protected override long Part1(string[] input)
    {
        long total = 0;
        for (int i = 0; i < input.Length; ++i)
        {
            var barcode = input[i];
            HashSet<char> unique = [];
            foreach (var instruction in barcode)
            {
                if (instruction == Illegible)
                    continue;
                unique.Add(instruction);
            }
            total += ProcessOne(barcode, unique.Count);
        }

        return total;
    }

    protected override long Part2(string[] input)
    {
        StringBuilder sb = new();
        HashSet<char> unique = [];
        foreach (var barcode in input)
        {
            sb.Append(barcode);
            foreach (var instruction in barcode)
                unique.Add(instruction);
        }

        return ProcessOne(sb.ToString(), unique.Count);
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
