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
public sealed class Solution : Solution<int[], long>
{
    protected override long Part1(int[] input)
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

    protected override long Part2(int[] input)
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

    protected override int[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines<int>(inputFile);
    }
}
