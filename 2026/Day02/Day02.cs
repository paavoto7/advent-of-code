using System.Text;
using Utils;

namespace AoC2026.Day02;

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

    /// <summary>
    /// Finds the character that maximises the distance travelled from current.
    /// </summary>
    private static (int, int) FindNextBestPos(ReadOnlySpan<char> program, int curPos)
    {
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

    private long Part2(string program)
    {
        int curPos = 0;
        StringBuilder newProgram = new(program.Length);
        while (program.Length > 0)
        {
            var (charPos, newPos) = FindNextBestPos(program, curPos);

            newProgram.Append(program[charPos]);
            program = program.Remove(charPos, 1);

            curPos = newPos;
        }

        string newProgramString = newProgram.ToString();
        if (IsTest)
            Console.WriteLine(newProgramString);

        return Part1(newProgramString);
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
