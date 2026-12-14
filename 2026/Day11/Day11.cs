using Utils;

namespace AoC2026.Day11;

// Day 11: Sprawling Warehouse
// Approach:
//  - General
//  - Part 1: 
//  - Part 2:
// Complexity:

/// <summary>
/// Solution for Advent of Code 2026 day 11.
/// </summary>
public sealed class Solution : Solution<string[], long>
{
    private static void Evaluate(ReadOnlySpan<char> line, Range[] slices, ref long acc)
    {
        if (slices.Length > 5)
        {
            long toCompare = long.Parse(line[slices[8]]);

            if (line[slices[7]].SequenceEqual(">") ? acc < toCompare : acc > toCompare) return;
            if (acc == toCompare) return;
        }

        int factor = line[slices[3]].SequenceEqual("+") ? 1 : -1;

        int toAddLoc = line[slices[4]].SequenceEqual("acc") ? 2 : 4;

        long toAdd = long.Parse(line[slices[toAddLoc]]);

        acc = toAddLoc == 2
            ? toAdd + (acc * factor)
            : acc + (toAdd * factor);
    }

    protected override long Part1(string[] input)
    {
        long acc = 2026;

        foreach (var line in input)
        {
            Evaluate(line, Parser.SplitToRanges(line, " "), ref acc);
            if (PrintDebug)
                Console.WriteLine($"{line} => {acc}");
        }

        return acc;
    }

    private readonly record struct RangeX(long Lo, long Hi);

    private static void MergeRanges(List<RangeX> cur, List<RangeX> next)
    {
        next.Clear();

        cur.Sort(static (a,b) => a.Lo.CompareTo(b.Lo));

        foreach (var range in cur)
        {
            if (range.Lo > range.Hi) continue; // Empty

            if (next.Count > 0 && range.Lo <= next[^1].Hi + 1)
            {
                next[^1] = new(next[^1].Lo, Math.Max(range.Hi, next[^1].Hi));
            }
            else
            {
                next.Add(range);
            }
        }
    }

    protected override long Part2(string[] input)
    {
        Range[][] slices = new Range[input.Length][];
        for (int j = 0; j < input.Length; ++j)
        {
            slices[j] = Parser.SplitToRanges(input[j], " ");
        }

        long goal = 2026;

        List<RangeX> current = [new(goal, goal)];
        List<RangeX> next = [];
        for (int i = input.Length - 1; i >= 0; --i)
        {
            var line = input[i].AsSpan();
            var slice = slices[i];

            // Parse once per line – same for every range
            bool isFlip = line[slice[4]].SequenceEqual("acc");
            long toAdd = long.Parse(line[slice[isFlip ? 2 : 4]]);
            int undoFactor = line[slice[3]].SequenceEqual("+") ? -1 : 1;

            bool hasCond = slice.Length > 5;
            bool isGreater = hasCond && line[slice[7]].SequenceEqual(">");
            long t = hasCond ? long.Parse(line[slice[8]]) : 0;

            next.Clear();
            foreach (var (lo, hi) in current)
            {
                long nlo, nhi;
                if (isFlip)
                {
                    nlo = toAdd - hi;
                    nhi = toAdd - lo;
                }
                else
                {
                    nlo = lo + toAdd * undoFactor;
                    nhi = hi + toAdd * undoFactor;
                }

                if (!hasCond)
                {
                    next.Add(new(nlo, nhi));
                    continue;
                }

                if (isGreater)
                {
                    next.Add(new(lo, Math.Min(hi, t)));
                    next.Add(new(Math.Max(nlo, t + 1), nhi));
                }
                else
                {
                    next.Add(new(Math.Max(lo, t), hi));
                    next.Add(new(nlo, Math.Min(nhi, t - 1)));
                }
            }

            MergeRanges(next, current);
        }

        return current.Aggregate(0L, static (acc, el) => acc + el.Hi - el.Lo + 1);
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
