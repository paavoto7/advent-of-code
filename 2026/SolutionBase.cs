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
    protected static bool IsTest { get; private set; } = false;

    protected abstract TInput Parse(string inputFile);
    protected abstract TOutput1 Part1(TInput input);
    protected abstract TOutput2 Part2(TInput input);

    /// <summary>
    /// Run the solution for the day.
    /// </summary>
    /// <param name="useTest"></param>
    public void Run(bool useTest = false)
    {
        var parts = GetType().Namespace!.Split('.');

        var day = int.Parse(parts[1][^2..]);
        var year = int.Parse(parts[0][^4..]);

        var dayPath = useTest ? "test" : $"day{day:00}";
        IsTest = useTest;
        var inputFile = Path.Combine(Directory.GetCurrentDirectory(), $"{year}/inputs/{dayPath}.txt");

        var input = Parse(inputFile);

        // Warmup
        // TODO: I need to add a cli arg for these
        //Printer.Disabled = true;
        //_ = Part1(input);
        //_ = Part2(input);
        //Printer.Disabled = false;

        // Actual runs
        Timer.Time(Part1, input, "Part 1:");
        Timer.Time(Part2, input, "Part 2:");
    }
}

/// <inheritdoc/>
public abstract class Solution<TInput, TOutput>
    : Solution<TInput, TOutput, TOutput> { }
