using System.Numerics;

namespace Utils;

public static class Validator
{

    public static bool IsInBounds<T>(T r, T c, T maxR, T maxC) where T : INumber<T>
        => !T.IsNegative(r) && r < maxR && !T.IsNegative(c) && c <= maxC;
}
