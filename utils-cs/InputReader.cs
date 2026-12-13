using System.Globalization;

namespace Utils;

/// <summary>
/// A class for reading input files.
/// </summary>
public static class InputReader
{
    /// <summary>
    /// Reads the entire content of an input file.
    /// </summary>
    /// <param name="filePath">The path to the input file.</param>
    /// <returns>The content of the input file.</returns>
    /// <exception cref="FileNotFoundException">Thrown when the input file is not found.</exception>
    public static string ReadInput(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Input file not found: {filePath}");
        }
        return File.ReadAllText(filePath);
    }

    /// <summary>
    /// Reads all lines from an input file.
    /// </summary>
    /// <param name="filePath"></param>
    /// <returns></returns>
    /// <exception cref="FileNotFoundException"></exception>
    public static string[] ReadInputLines(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Input file not found: {filePath}");
        }
        return [.. File.ReadAllLines(filePath)];
    }

    /// <summary>
    /// Reads all lines from an input file.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="filePath"></param>
    /// <returns></returns>
    /// <exception cref="FileNotFoundException"></exception>
    public static T[] ReadInputLines<T>(string filePath) where T: ISpanParsable<T>
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Input file not found: {filePath}");
        }

        return Array.ConvertAll(
            File.ReadAllLines(filePath),
                static l => T.Parse(l.AsSpan(), CultureInfo.InvariantCulture));
    }
}
