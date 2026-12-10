using Utils;

namespace AoC2026.Day05;

// I will provide documentation as soon as I have time.
// This is the initial version I solved day 5 with.
// I may improve the ProcessButtonStr as well.

// Day 5: Rhythmic Factory
// Approach:
//  - General
//  - Part 1: 
//  - Part 2:
// Complexity:

/// <summary>
/// Solution for Advent of Code 2026 day 5.
/// </summary>
public sealed class Solution : Solution<string[], long>
{
    /// <summary>
    /// Handles the button strings directly
    /// </summary>
    private static long ProcessButtonStr(string strBtn, long currentVal)
    {
        // Removes [] around the button
        var button = strBtn.AsSpan(1, strBtn.Length - 2);

        if (button.Length == 1)
        {
            return currentVal * 10 + (button[0] - '0');
        }
        else if (button[0] == '*')
        {
            return currentVal * long.Parse(button[1..]);
        }
        else if (button[0] == '/')
        {
            return currentVal / long.Parse(button[1..]);
        }
        else if (button.Equals("oct", StringComparison.OrdinalIgnoreCase))
        {
            return DecimalToOctal(currentVal);
        }
        else if (button.Equals("bksp", StringComparison.OrdinalIgnoreCase))
        {
            return currentVal / 10;
        }
        else if (button[1..^1].SequenceEqual("->"))
        {
            return long.Parse(currentVal.ToString().Replace(button[0], button[^1]));
        }
        throw new Exception($"Button {button} doesn't match any valid ones. ");
    }

    private static long DecimalToOctal(long dec)
    {
        long result = 0;
        long place = 1;
        while (dec > 0)
        {
            result += (dec % 8) * place;
            place *= 10;
            dec /= 8;
        }

        return result;
    }

    protected override long Part2(string[] input)
    {
        const long upperLimit = 10000;
        long result = 0;

        HashSet<long> usedNums = [];
        Queue<long> queue = [];

        queue.Enqueue(0);
        while (queue.Count > 0)
        {
            var interVal = queue.Dequeue();
            foreach (var btn in input)
            {
                var val = ProcessButtonStr(btn, interVal);

                if (val <= upperLimit && usedNums.Add(val))
                {
                    result += val;
                    queue.Enqueue(val);
                }
            }
        }

        return result;
    }

    protected override long Part1(string[] input)
    {
        // This was quick and dirty, which obviously resulted in making a better solution for part 2.
        // I won't modify as it is what I solved part 1 with.
        
        long result = 0;
        HashSet<long> usedNums = [];
        
        foreach (var single in input)
        {
            long val = 0;
            var singleVal = ProcessButtonStr(single, val);
            if (usedNums.Add(singleVal))
                result += singleVal;
            if (singleVal == 0)
                continue;
            for (int i = 0; i < input.Length; ++i)
            {
                val = singleVal;
                var interVal = ProcessButtonStr(input[i], val);
                if (usedNums.Add(interVal))
                    result += interVal;
                for (int j = 0; j < input.Length; ++j)
                {
                    val = interVal;
                    val = ProcessButtonStr(input[j], val);
                    if (usedNums.Add(val))
                        result += val;
                }
            }
        }

        return result;
    }

    protected override string[] Parse(string inputFile)
    {
        return Parser.SplitBy(InputReader.ReadInput(inputFile), " ");
    }

    // I'll leave this here just for the sake of it. It should work, but causes stack overflow of course.
    private static long RunLoopRec(long val, string[] input, HashSet<long> usedNums, int maxDepth, int depth = 0)
    {
        if (depth == maxDepth)
            return 0;

        long startVal = val;
        long result = 0;
        for (int i = 0; i < input.Length; ++i)
        {
            val = startVal;
            val = ProcessButtonStr(input[i], val);
            if (val.ToString().Length > 4)
            {
                val = startVal;
            }
            if (usedNums.Add(val))
                result += val;
            result += RunLoopRec(val, input, usedNums, maxDepth, depth + 1);
        }
        return result;
    }
}
