using Utils;

namespace AoC2026.Day03;

// Day 03: Foggy Forest
// Approach:
//  - Loop over the grid and upon finding a tree, check if it's a part of a grid.
//  - Part 1: Does what is above, checking first on same row for top left corner,
//    then with that distance checks bottom corners.
//  - Part 2: Mostly similar approach, but instead of checking same row only,
//    probes length of row forward and down. One probe for example, if row len were n
//    goes 1 forward and n - 1 down.
// Complexity: O(n * m^2) for part 1, O(n^2 * m^2) for part 2, where n is height and m is width.

/// <summary>
/// Solution for Advent of Code 2026 day 3.
/// </summary>
public class Solution : Solution<string[], long>
{
    public static readonly char Tree = '#';

    /// <summary>
    /// Find the number of squares in the input grid starting from the given row and column.
    /// </summary>
    private static int IsSquare(string[] input, int row, int col)
    {
        int treeCount = 0;
        // (row, col) is a tree, we start there
        for (int i = col + 1; i < input[row].Length; ++i)
        {
            // Same row trees i.e. top right corner
            if (input[row][i] == Tree)
            {
                int sideLen = i - col;
                if (row + sideLen >= input.Length)
                    continue;

                var secondRow = input[row + sideLen];
                // Low left corner
                if (secondRow[col] != Tree)
                    continue;

                // Low right corner
                if (secondRow[col + sideLen] != Tree)
                    continue;

                treeCount++;
            }
        }

        return treeCount;
    }

    protected override long Part1(string[] input)
    {
        if (IsTest)
            InputModifier.WriteToConsole(input);

        long result = 0;
        for (int i = 0; i < input.Length; ++i)
        {
            var row = input[i];
            for (int j = 0; j < row.Length; ++j)
            {
                if (row[j] == Tree)
                    result += IsSquare(input, i, j);
            }
        }
        return result;
    }

    /// <summary>
    /// Find the number of squares in the input grid including rotated ones.
    /// </summary>
    private static int IsSquareAll(string[] input, int row, int col)
    {
        int treeCount = 0;
        int height = input.Length;
        for (int i = row; i < height; ++i)
        {
            for (int j = col + 1; j < input[row].Length; ++j)
            {
                // Top right corner
                if (input[i][j] == Tree)
                {
                    // These rules were formed by heuristic deduction

                    // LB = Left Bottom corner
                    int rowLB = row + (j - col);
                    int colLB = col - (i - row);

                    // RB = Right Bottom corner
                    int rowRB = row + (j - colLB);
                    int colRB = colLB + (j - col);

                    if (IsTest)
                    {
                        Console.WriteLine($"r  {rowLB} c  {colLB}");
                        Console.WriteLine($"r2 {rowRB} c2 {colRB}");
                    }

                    if (!Validator.IsInBounds(rowLB, colLB, height, input[0].Length))
                        continue;
                    if (!Validator.IsInBounds(rowRB, colRB, height, input[0].Length))
                        continue;

                    if (input[rowLB][colLB] != Tree)
                        continue;

                    if (input[rowRB][colRB] != Tree)
                        continue;

                    treeCount++;
                }
            }
        }

        return treeCount;
    }

    protected override long Part2(string[] input)
    {
        if (IsTest)
            InputModifier.WriteToConsole(input);

        long result = 0;
        for (int i = 0; i < input.Length; ++i)
        {
            var row = input[i];
            for (int j = 0; j < row.Length; ++j)
            {
                if (row[j] == Tree)
                    result += IsSquareAll(input, i, j);
            }
        }
        return result;
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
