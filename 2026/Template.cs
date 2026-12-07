using Utils;

namespace AoC2026;

// Day n: Name
// Approach:
//  - General
//  - Part 1: 
//  - Part 2:
// Complexity:

/// <summary>
/// Solution for Advent of Code 2026 day .
/// </summary>
public class Solution
{
    private long Part1(string[] input)
    {
        return 0;
    }

    private long Part2(string[] input)
    {
        return 0;
    }

    public static void Run(bool useTest = false)
    {
        var parts = typeof(Solution).Namespace!.Split('.');

        var day = int.Parse(parts[1][^2..]);
        var year = int.Parse(parts[0][^4..]);

        var dayPath = useTest ? "test" : $"day{day:00}";
        var inputFile = Path.Combine(Directory.GetCurrentDirectory(), $"{year}/inputs/{dayPath}.txt");

        var input = InputReader.ReadInputLines(inputFile);

        Timer.Time(static (input) => new Solution().Part1(input), input, "Part 1:");
        Timer.Time(static (input) => new Solution().Part2(input), input, "Part 2:");
    }
}
