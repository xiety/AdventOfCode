using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace Advent.Common;

[SuppressMessage("Design", "CA1000:Do not declare static members on generic types")]
public static class NumberExtension
{
    extension<T>(T)
        where T : INumber<T>
    {
        public static (T, T) MinMax(T a, T b)
            => (T.Min(a, b), T.Max(a, b));
    }
}
