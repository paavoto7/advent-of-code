using System.Numerics;

namespace Utils;

/// <summary>
/// Reusable math/number utilities
/// </summary>
public static class MathX
{
    /// <summary>
    /// Checks if the given row and column are within the bounds of a grid defined by maxR and maxC.
    /// </summary>
    /// <remarks><paramref name="maxR"/> and <paramref name="maxC"/> are non-inclusive.</remarks>
    public static bool IsInBounds<T>(T r, T c, T maxR, T maxC) where T : INumber<T>
        => !T.IsNegative(r) && r < maxR && !T.IsNegative(c) && c < maxC;

    /// <summary>
    /// Find the amount of digits in a number.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="n"></param>
    /// <returns></returns>
    public static int DigitCount<T>(T n) where T : IBinaryInteger<T>
    {
        T ten = T.CreateChecked(10);
        int len = 1;
        while (!T.IsZero(n /= ten)) ++len;
        return len;
    }

    /// <summary>
    /// Calculate the dot product for two vectors
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="v1"></param>
    /// <param name="v2"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static T DotProduct<T>(ReadOnlySpan<T> v1, ReadOnlySpan<T> v2) where T : INumber<T>
    {
        if (v1.Length != v2.Length)
            throw new ArgumentException("Vectors are not the same length");

        T sum = T.Zero;
        int i = 0;

        // Use SIMD vectors to speed this up
        if (Vector.IsHardwareAccelerated && Vector<T>.IsSupported && v1.Length >= Vector<T>.Count)
        {
            var acc = Vector<T>.Zero;
            int upBound = v1.Length - Vector<T>.Count;
            for (; i <= upBound; i += Vector<T>.Count)
            {
                acc += Vector.Create(v1[i..]) * Vector.Create(v2[i..]);
            }
            sum += Vector.Sum(acc);
        }

        for (; i < v1.Length; ++i)
            sum += v1[i] * v2[i];
            
        return sum;
    }

    /// <summary>
    /// Split the number into upper and lower half.
    /// </summary>
    /// <remarks>Assumes an even digit count; odd counts split unevenly (123 → (1, 23)).</remarks>
    /// <typeparam name="T"></typeparam>
    /// <param name="number"></param>
    /// <returns></returns>
    public static (T Upper, T Lower) SplitNumber<T>(T number) where T : IBinaryInteger<T>
    {
        T ten = T.CreateChecked(10);
        T divider = ten;
        while (number / divider >= divider)
            divider *= ten;
        return (number / divider, number % divider);
    }

    /// <summary>
    /// Converts an enumerable of digits into a number.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="digits"></param>
    /// <returns></returns>
    public static T DigitsToNumber<T>(ReadOnlySpan<T> digits) where T : IBinaryInteger<T>
    {
        T ten = T.CreateChecked(10);
        T result = T.Zero;
        foreach (T d in digits)
            result = result * ten + d;
        return result;
    }

    /// <summary>
    /// Extracts each digit of a number into an array.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="number"></param>
    /// <returns></returns>
    public static (T[] Digits, bool IsNegative) NumberToDigits<T>(T number) where T : IBinaryInteger<T>
    {
        bool isNegative = false;
        if (T.IsNegative(number))
        {
            isNegative = true;
            number = T.Abs(number);
        }

        T ten = T.CreateChecked(10);
        int count = DigitCount(number);
        T[] digits = new T[count];

        while (!T.IsZero(number))
        {
            (number, digits[--count]) = T.DivRem(number, ten);
        }
        return (digits, isNegative);
    }
}
