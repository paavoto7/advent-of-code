using System.Text;
using Utils;

namespace AoC2026.Day08;

// Day 8: Word Pass
// Approach:
//  - General
//  - Part 1: Naive, works well for part 1
//  - Part 2: Using the actual formula underneath
// Complexity:

/// <summary>
/// Solution for Advent of Code 2026 day 8.
/// </summary>
public sealed class Solution : Solution<string[], string>
{
    private static string GenerateFromSeed(string seed, int maxLen)
    {
        int n = 0;
        StringBuilder sb = new(seed);
        while (sb.Length < maxLen)
        {
            for (int i = n;  i >= 0; --i)
                sb.Append(sb[n + i]);
            n++;
        }
        return sb.ToString();
    }

    protected override string Part1(string[] input)
    {
        string seed = input[0].Split(": ")[1];
        int passwordStart = int.Parse(input[1].Split(": ")[1]);
        int passwordLen = int.Parse(input[2].Split(": ")[1]);

        string generated = GenerateFromSeed(seed, passwordStart + passwordLen);
        if (PrintDebug)
            Console.WriteLine(generated);
        return generated.Substring(passwordStart - 1, passwordLen);
    }

    private static char GetCharAt(string seed, long p)
    {
        long seedLen = seed.Length;
        static long start(long n, long seedLen) => seedLen + (n * (n+1) / 2);

        while (p >= seedLen)
        {
            long n = 0;
            // Find the block n
            while (start(n + 1, seedLen) <= p) n++;

            // Take the offset of i.e. the start of block
            long j = p - start(n, seedLen);
            p = 2 * n - j;
        }

        return seed[(int)p];
    }

    protected override string Part2(string[] input)
    {
        string seed = input[0].Split(": ")[1];
        // A nice trillion made my initial one not feasible to say the least
        long passwordStart = int.Parse(input[1].Split(": ")[1]) + 100000000000000L;
        int passwordLen = int.Parse(input[2].Split(": ")[1]);

        StringBuilder sb = new(passwordLen);
        for (long p = passwordStart - 1; p < passwordStart - 1 + passwordLen; ++p)
            sb.Append(GetCharAt(seed, p));

        return sb.ToString();
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
