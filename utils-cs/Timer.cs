namespace Utils;

/// <summary>
/// A utility class for timing the execution of functions.
/// </summary>
public static class Timer
{
    /// <summary>
    /// Times the execution of a function.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="func"></param>
    /// <param name="input"></param>
    /// <param name="text"></param>
    public static void Time<T, TResult>(Func<T, TResult> func, T input, string text)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var result = func(input);
        watch.Stop();
        Console.WriteLine($"{text} {result} - Time: {watch.Elapsed.TotalMilliseconds:F2} ms");
    }
}
