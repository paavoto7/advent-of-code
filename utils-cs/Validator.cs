using System.Numerics;

namespace Utils;

public static class Validator
{
    /// <summary>
    /// Checks if the given row and column are within the bounds of a grid defined by maxR and maxC.
    /// </summary>
    /// <remarks><paramref name="maxR"/> and <paramref name="maxC"/> are non-inclusive.</remarks>
    public static bool IsInBounds<T>(T r, T c, T maxR, T maxC) where T : INumber<T>
        => !T.IsNegative(r) && r < maxR && !T.IsNegative(c) && c < maxC;
}
