using Utils;

namespace AoC2026;

/// <summary>
/// Generic solution base for all days.
/// </summary>
/// <typeparam name="TInput"></typeparam>
/// <typeparam name="TOutput1"></typeparam>
/// <typeparam name="TOutput2"></typeparam>
public abstract class Solution<TInput, TOutput1, TOutput2>
{
    protected static bool PrintDebug { get; private set; } = false;
    protected static bool IsTest { get; private set; } = false;

    protected abstract TInput Parse(string inputFile);
    protected abstract TOutput1 Part1(TInput input);
    protected abstract TOutput2 Part2(TInput input);

    /// <summary>
    /// Run the solution for the day.
    /// </summary>
    /// <remarks>Named parameters are used to match to cli arguments.</remarks>
    /// <param name="test"></param>
    /// <param name="warmup"></param>
    public void Run(bool test = false, bool warmup = false, bool printDebug = false)
    {
        var parts = GetType().Namespace!.Split('.');

        var day = int.Parse(parts[1][^2..]);
        var year = int.Parse(parts[0][^4..]);

        var dayPath = test ? "test" : $"day{day:00}";
        PrintDebug = printDebug;
        IsTest = test;
        var inputFile = Path.Combine(Directory.GetCurrentDirectory(), $"{year}/inputs/{dayPath}.txt");

        var input = Parse(inputFile);

        // Warmup
        if (warmup)
        {
            var writer = Console.Out;
            Console.SetOut(TextWriter.Null);
            _ = Part1(input);
            _ = Part2(input);
            Console.SetOut(writer);
        }

        // Actual runs
        Timer.Time(Part1, input, "Part 1:");
        Timer.Time(Part2, input, "Part 2:");
    }
}

/// <inheritdoc/>
public abstract class Solution<TInput, TOutput>
    : Solution<TInput, TOutput, TOutput> { }
