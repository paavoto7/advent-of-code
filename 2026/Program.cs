using System.Reflection;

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

            var instance = Activator.CreateInstance(type)
                ?? throw new Exception($"Could not create {nmspace}.Solution");

            var run = type.GetMethod("Run")
                ?? throw new Exception($"{nmspace}.Solution has no public static Run()");

            run.Invoke(instance, ParseCommandArguments(args, run));
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.Message);
            if (e.InnerException is not null)
                Console.Error.WriteLine($"{e.InnerException.StackTrace}: {e.InnerException.Message}");
            return 1;
        }
        return 0;
    }

    /// <summary>
    /// Parse arguments into the named arguments of method.
    /// </summary>
    /// <param name="args"></param>
    /// <param name="methodInfo"></param>
    /// <returns></returns>
    private static object?[] ParseCommandArguments(string[] args, MethodInfo methodInfo)
    {
        var parameters = methodInfo.GetParameters();

        object?[] givenParams = new object[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            var param = parameters[i];
            if (param.Name is not { } name)
                continue;

            object? value;
            int p = Array.FindIndex(args, c => c.AsSpan().TrimStart('-').Equals(name, StringComparison.OrdinalIgnoreCase));
            if (p >= 0)
            {
                Type t = param.ParameterType;

                string o = args[p].AsSpan().StartsWith("--") && p + 1 < args.Length
                    ? args[p+1]
                    : args[p];
                
                value = t switch
                {
                    _ when t == typeof(string) => o,
                    _ when t == typeof(bool) => true,
                    _ when t == typeof(int) => int.Parse(o),
                    _ => null
                };
            }
            else
                value = param.HasDefaultValue ? param.DefaultValue : null;

            givenParams[i] = value;
        }
        return givenParams;
    }
}

