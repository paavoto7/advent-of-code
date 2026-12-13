using BenchmarkDotNet.Attributes;
using System.Numerics;

namespace Utils.Benchmarks;

public class MathXBenchmarks
{
    [Params(10, 100, 1000, 100000)]
    public int VecLen;

    private int[] _v1Int = [];
    private int[] _v2Int = [];

    [GlobalSetup]
    public void Setup()
    {
        var rng = new Random(Seed: 2077);
        _v1Int = new int[VecLen];
        _v2Int = new int[VecLen];
        for (int i = 0; i < VecLen; ++i)
        {
            _v1Int[i] = rng.NextInteger(1000);
            _v2Int[i] = rng.NextInteger(1000);
        }
    }

    [Benchmark]
    public int DotProduct_Int() => MathX.DotProduct(_v1Int, _v2Int);

    [Benchmark(Baseline = true)]
    public int DotProductOld_Int() => Helpers.DotProductOld(_v1Int, _v2Int);

    private static class Helpers
    {
        public static T DotProductOld<T>(IReadOnlyList<T> v1, IReadOnlyList<T> v2) where T : INumber<T>
        {
            if (v1.Count != v2.Count)
                throw new ArgumentException("Vectors are not the same length");

            T sum = T.Zero;
            for (int i = 0; i < v1.Count; ++i)
                sum += v1[i] * v2[i];

            return sum;
        }
    }

}
