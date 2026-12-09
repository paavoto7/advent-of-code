using System.Globalization;

namespace Utils;

/// <summary>
/// Reusable mostly string or string array parser methods
/// </summary>
public static class Parser
{
    /// <summary>
    /// Convert a 1D array into a 2D array based on the given delimiter.
    /// </summary>
    /// <remarks>Empty delimiter splits on each character.</remarks>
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

    /// <summary>
    /// Split the given input string by the specified delimiter.
    /// </summary>
    /// <remarks>Empty delimiter splits on each character.</remarks>
    public static string[] SplitBy(string input, string delimiter)
    {
        if (string.IsNullOrEmpty(delimiter))
            return [.. input.Select(el => el.ToString())];

        return input.Split(delimiter);
    }
}
