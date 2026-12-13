using BenchmarkDotNet.Attributes;
using System.Globalization;

namespace Utils.Benchmarks;

public class ParserBenchmarks
{
    [Params(10, 1000)]
    public int Rows;

    [Params(10, 100)]
    public int Columns;

    [Params(",", "")]
    public string Delimiter = ",";

    private string[] _input = [];

    [GlobalSetup]
    public void Setup()
    {
        var rng = new Random(Seed: 2077);
        _input = new string[Rows];

        for (int i = 0; i < Rows; i++)
        {
            // Empty delimiter splits per character, so use single digits there
            var cells = Enumerable.Range(0, Columns)
                .Select(_ => Delimiter == ""
                    ? rng.Next(0, 10).ToString()
                    : rng.Next(0, 100000).ToString());

            _input[i] = string.Join(Delimiter, cells);
        }
    }

    [Benchmark]
    public int[][] ConvertTo2DArray_TypeAsInt() => Parser.ConvertTo2DArray<int>(_input, Delimiter);

    [Benchmark]
    public long[][] ConvertTo2DArray_TypeAsLong() => Parser.ConvertTo2DArray<long>(_input, Delimiter);

    [Benchmark(Baseline = true)]
    public int[][] ConvertTo2DArrayOld_TypeAsInt() => Helpers.ConvertTo2DArray<int>(_input, Delimiter);

    [Benchmark]
    public long[][] ConvertTo2DArrayOld_TypeAsLong() => Helpers.ConvertTo2DArray<long>(_input, Delimiter);

    private static class Helpers
    {
        public static T[][] ConvertTo2DArray<T>(string[] input, string delimiter) where T : IParsable<T>
        {
            T[][] values = new T[input.Length][];

            for (int i = 0; i < input.Length; ++i)
            {
                values[i] = [.. Parser.SplitBy(input[i], delimiter)
                .Select(el => T.Parse(el, CultureInfo.InvariantCulture))];
            }

            return values;
        }
    }
}
