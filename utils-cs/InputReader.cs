namespace Utils;

public static class InputReader
{
    public static string ReadInput(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Input file not found: {filePath}");
        }
        return File.ReadAllText(filePath);
    }

    public static string[] ReadInputLines(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Input file not found: {filePath}");
        }
        return [.. File.ReadAllLines(filePath)];
    }
}
