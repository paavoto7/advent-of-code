using System.Collections;
using System.Globalization;

namespace Utils;

public static class InputModifier
{
    public static T[][] ConvertTo2DArray<T>(string[] input, string delimiter) where T : IParsable<T>
    {
        T[][] values = new T[input.Length][];

        for (int i = 0; i < input.Length; ++i)
        {
            values[i] = [.. SplitBy(input[i], delimiter)
                .Select(el => T.Parse(el, CultureInfo.InvariantCulture))];
        }

        return values;
    }

    public static string[] SplitBy(string input, string delimiter)
    {
        if (string.IsNullOrEmpty(delimiter))
            return [.. input.Select(el => el.ToString())];

        return input.Split(delimiter);
    }

    public static void WriteToConsole(IEnumerable collection)
    {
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
