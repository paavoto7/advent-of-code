using System.Collections;

namespace Utils;

public static class Printer
{
    /// <summary>
    /// Controls whether Printer methods output anything.
    /// </summary>
    public static bool Disabled { get; set; } = false;

    /// <summary>
    /// Write any dimension <see cref="IEnumerable"/> collection into console.
    /// </summary>
    public static void WriteToConsole(IEnumerable collection)
    {
        if (Disabled) return;

        foreach (var item in collection)
        {
            if (item is IEnumerable { } enumerable)
                WriteToConsole(enumerable);
            else
                Console.Write(item);
        }
        Console.Write(Environment.NewLine);
    }
}
