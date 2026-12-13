using System.Globalization;

namespace Utils;

/// <summary>
/// Reusable mostly string or string array parser methods
/// </summary>
public static class Parser
{
    /// <summary>
    /// Convert a 1D array into a 2D array (jagged) based on the given delimiter.
    /// </summary>
    /// <remarks>Empty delimiter splits on each character.</remarks>
    public static T[][] ConvertTo2DArray<T>(ReadOnlySpan<string> input, ReadOnlySpan<char> delimiter) where T : ISpanParsable<T>
    {
        T[][] values = new T[input.Length][];

        for (int i = 0; i < input.Length; ++i)
        {
            ReadOnlySpan<char> line = input[i];
            T[] row;
            
            if (delimiter.IsEmpty)
            {
                row = new T[line.Length];
                for (int j = 0; j < line.Length; ++j)
                {
                    row[j] = T.Parse(line.Slice(j, 1), CultureInfo.InvariantCulture);
                }
            }
            else
            {
                row = new T[line.Count(delimiter) + 1];
                int j = 0;
                foreach (var r in line.Split(delimiter))
                {
                    row[j++] = T.Parse(line[r], CultureInfo.InvariantCulture);
                }
            }
            values[i] = row;
        }

        return values;
    }

    /// <summary>
    /// Split the given input string by the specified delimiter.
    /// </summary>
    /// <remarks>Empty delimiter splits on each character.</remarks>
    public static string[] SplitBy(string input, ReadOnlySpan<char> delimiter)
    {
        if (delimiter.IsEmpty)
            return [.. input.Select(el => el.ToString())];

        return input.Split(delimiter);
    }
}
