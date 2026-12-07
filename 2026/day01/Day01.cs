using System.Runtime.InteropServices;
using Utils;

namespace AoC2026.Day01;

// Day 01: Dusty Shed
// Approach:
//  - The times each number appears is recorded in a dictionary.
//    They're then sorted and top three are taken to compute the result.
//  - Part 1: Order by descending
//  - Part 2: Order by ascending
// Complexity: O(n) counting, sorting O(n log n)

/// <summary>
/// Solution for Advent of Code 2026 day 1.
/// </summary>
public class Solution
{
    private long Part1(int[] input)
    {
        Dictionary<int, int> counts = [];

        foreach (var line in input)
            CollectionsMarshal.GetValueRefOrAddDefault(counts, line, out _)++;

        var topThree = counts.OrderByDescending(p => p.Value).Take(3);
        long result = 1;
        foreach (var (k, _) in topThree)
        {
            result *= k;
        }

        return result;
    }

    private long Part2(int[] input)
    {
        Dictionary<int, int> counts = [];

        foreach (var line in input)
            CollectionsMarshal.GetValueRefOrAddDefault(counts, line, out _)++;

        var topThree = counts.OrderBy(p => p.Value).Take(3);
        long result = 1;
        foreach (var (k, _) in topThree)
        {
            result *= k;
        }

        return result;
    }

    public static void Run(bool useTest = false)
    {
        var parts = typeof(Solution).Namespace!.Split('.');

        var day = int.Parse(parts[1][^2..]);
        var year = int.Parse(parts[0][^4..]);

        var dayPath = useTest ? "test" : $"day{day:00}";
        var inputFile = Path.Combine(Directory.GetCurrentDirectory(), $"{year}/inputs/{dayPath}.txt");

        var input = InputReader.ReadInputLines<int>(inputFile);

        // Warmup
        new Solution().Part1(input);
        new Solution().Part2(input);

        // Actual runs
        Timer.Time(static (input) => new Solution().Part1(input), input, "Part 1:");
        Timer.Time(static (input) => new Solution().Part2(input), input, "Part 2:");
    }
}
