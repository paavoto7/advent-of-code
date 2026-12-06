namespace AoC2026;

public static class Program
{
    public static int Main(string[] args)
    {
        var day = args.Length > 0 ? int.Parse(args[0]) : DateTime.Now.Day;

        try
        {
            var nmspace = $"AoC2026.Day{day:00}";

            var type = Type.GetType($"{nmspace}.Solution")
                ?? throw new Exception($"No solution found for day {day} ({nmspace}.Solution)");

            var run = type.GetMethod("Run")
                ?? throw new Exception($"{nmspace}.Solution has no public static Run()");

            run.Invoke(null, [args.Any(c => c == "test")]);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.ToString());
            return 1;
        }
        return 0;
    }
}

