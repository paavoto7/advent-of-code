using System.Text;
using Utils;

namespace AoC2026.Day02;

// Day 02: Fulminating Farmland
// Approach:
//  - For finding the distance, looping over program and recording
//    distance and the current position in the pattern.
//  - Part 1: Does what is above
//  - Part 2: First records times instructions appear in given program.
//    Then adds Pattern first to new one with matching count and then
//    does same for the furthest i.e. pattern length - 1. Lastly calls
//    part 1 with the new program.
// Complexity: O(n) for both.

/// <summary>
/// Solution for Advent of Code 2026 day 2.
/// </summary>
public class Solution
{
    private static bool IsTest = false;
    private static readonly string Pattern = "roygbv";
    private static readonly int Len = Pattern.Length;

    private static readonly Dictionary<char, int> _positions =
        Pattern.Index().ToDictionary(kv => kv.Item, kv => kv.Index);

    private long Part1(string program)
    {
        long distance = 0;
        int curPos = 0;
        foreach (var c in program)
        {
            var targetPos = _positions[c];

            distance += targetPos <= curPos
                ? Len - curPos + targetPos
                : targetPos - curPos;

            curPos = targetPos;
        }

        return distance;
    }

    private long Part2(string program)
    {
        int[] counts = new int[Len];
        foreach (var c in program)
            counts[_positions[c]]++;

        StringBuilder newProgram = new(program.Length);
        // We start at Pattern 0
        newProgram.Append(Pattern[0], counts[0]);
        // Then add each instruction that would take us furthest
        for (int i = Len - 1; i > 0; --i)
            newProgram.Append(Pattern[i], counts[i]);

        string newProgramString = newProgram.ToString();
        if (IsTest)
            Console.WriteLine(newProgramString);

        return Part1(newProgramString);
    }

    /// <summary>
    /// Finds the character that maximises the distance travelled from current.
    /// </summary>
    private static (int, int) FindNextBestPos(ReadOnlySpan<char> program, int curPos)
    {
        // I used this initially to solve part 2, but it was sub-optimal
        int programPos = 0;
        int seqPos = 0;
        for (int i = 0; i < Len; ++i)
        {
            seqPos = curPos - i;
            if (seqPos < 0)
                seqPos += Len;

            programPos = program.IndexOf(Pattern[seqPos]);
            if (programPos >= 0)
                break;
        }

        return (programPos, seqPos);
    }

    public static void Run(bool useTest = false)
    {
        var parts = typeof(Solution).Namespace!.Split('.');

        var day = int.Parse(parts[1][^2..]);
        var year = int.Parse(parts[0][^4..]);

        IsTest = useTest;
        var dayPath = useTest ? "test" : $"day{day:00}";
        var inputFile = Path.Combine(Directory.GetCurrentDirectory(), $"{year}/inputs/{dayPath}.txt");

        var input = InputReader.ReadInput(inputFile);

        // Warmup
        new Solution().Part1(input);
        new Solution().Part2(input);

        // Actual runs
        Timer.Time(static (input) => new Solution().Part1(input), input, "Part 1:");
        Timer.Time(static (input) => new Solution().Part2(input), input, "Part 2:");
    }
}
