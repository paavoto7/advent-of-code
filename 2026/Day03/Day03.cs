using Utils;

namespace AoC2026.Day03;

/// <summary>
/// Solution for Advent of Code 2026 day 3.
/// </summary>
public class Solution
{
    public static readonly char Tree = '#';
    public static readonly char Ground = '.';

    private static bool IsTest = false;

    /// <summary>
    /// Find the number of squares in the input grid starting from the given row and column.
    /// </summary>
    private static int IsSquare(string[] input, int row, int col)
    {
        List<int> trees = [];
        // Same row trees i.e. top right corner
        for (int i = col + 1; i < input[row].Length; ++i)
            if (input[row][i] == Tree)
                trees.Add(i);

        int treeCount = 0;
        foreach (var tree in trees)
        {
            int sideLen = tree - col;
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

        return treeCount;
    }

    private long Part1(string[] input)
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
        List<(int row, int col, int len)> trees = [];
        var startRowLen = input[row].Length;
        // This and the tree rule check could be combined
        for (int j = row; j < input.Length; ++j)
        {
            for (int k = col + 1; k < startRowLen; ++k)
            {
                if (input[j][k] == Tree)
                    trees.Add((j, k, k + j));
            }
        }

        if (IsTest)
            InputModifier.WriteToConsole(trees);

        int treeCount = 0;
        // TR = Top Right corner
        foreach (var treeTR in trees)
        {
            // These rules were formed by heuristic deduction

            // LB = Left Bottom corner
            int rowLB = treeTR.row != row + treeTR.len
                ? row + (treeTR.col - col)
                : row + treeTR.len;

            int colLB = treeTR.col != col
                ? col - (treeTR.row - row)
                : col;

            // RB = Right Bottom corner
            int rowRB = row + (treeTR.col - colLB);
            int colRB = colLB + (treeTR.col - col);
            
            if (IsTest)
            {
                Console.WriteLine($"r  {rowLB} c  {colLB}");
                Console.WriteLine($"r2 {rowRB} c2 {colRB}");
            }

            if (!Validator.IsInBounds(rowLB, colLB, input.Length, input[0].Length))
                continue;
            if (!Validator.IsInBounds(rowRB, colRB, input.Length, input[0].Length))
                continue;
            
            if (input[rowLB][colLB] != Tree)
                continue;

            if (input[rowRB][colRB] != Tree)
                continue;

            treeCount++;
        }

        return treeCount;
    }

    private long Part2(string[] input)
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

    public static void Run(bool useTest = false)
    {
        var parts = typeof(Solution).Namespace!.Split('.');

        var day = int.Parse(parts[1][^2..]);
        var year = int.Parse(parts[0][^4..]);

        var dayPath = useTest ? "test" : $"day{day:00}";
        IsTest = useTest;
        var inputFile = Path.Combine(Directory.GetCurrentDirectory(), $"{year}/inputs/{dayPath}.txt");

        var input = InputReader.ReadInputLines(inputFile);

        Timer.Time(static (input) => new Solution().Part1(input), input, "Part 1:");
        Timer.Time(static (input) => new Solution().Part2(input), input, "Part 2:");
    }
}
