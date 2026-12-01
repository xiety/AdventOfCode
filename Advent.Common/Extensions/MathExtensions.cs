using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace System;

[SuppressMessage("Design", "CA1000:Do not declare static members on generic types", Justification = "Requirement")]
public static class MathExtensions
{
    extension<T>(T)
        where T : IBinaryInteger<T>
    {
        public static T Mod(T x, T m)
        {
            var r = x % m;
            return r < T.Zero ? r + m : r;
        }

        public static T GCD(T a, T b)
        {
            while (b != T.Zero)
                (a, b) = (b, a % b);

            return T.Abs(a);
        }

        public static T GCD(params IEnumerable<T> numbers)
            => numbers.Aggregate(GCD);

        public static T LCM(T a, T b)
        {
            if (a == T.Zero || b == T.Zero)
                return T.Zero;

            return T.Abs(a / GCD(a, b) * b);
        }

        public static T LCM(params IEnumerable<T> numbers)
            => numbers.Aggregate(LCM);

        public static T ModPow<TWide>(T value, T exponent, T modulus)
            where TWide : IBinaryInteger<TWide>
        {
            if (modulus == T.One)
                return T.Zero;

            var result = T.One;
            value = Mod(value, modulus);

            while (exponent > T.Zero)
            {
                if ((exponent & T.One) == T.One)
                    result = MulMod<T, TWide>(result, value, modulus);

                value = MulMod<T, TWide>(value, value, modulus);
                exponent >>= 1;
            }

            return result;
        }

        public static T MulMod<TWide>(T a, T b, T mod)
            where TWide : IBinaryInteger<TWide>
        {
            var wa = TWide.CreateChecked(a);
            var wb = TWide.CreateChecked(b);
            var wmod = TWide.CreateChecked(mod);

            var res = (wa * wb) % wmod;

            return T.CreateChecked(res);
        }
    }

    extension(Enumerable)
    {
        public static IEnumerable<T> Primes<T>(T maxExcl)
            where T : INumber<T>
        {
            var two = T.One + T.One;

            if (maxExcl <= two)
                yield break;

            yield return two;

            HashSet<T> notPrimes = [];

            for (var i = two + T.One; i < maxExcl; i += two)
            {
                if (!notPrimes.Contains(i))
                {
                    yield return i;

                    for (var j = i + i; j < maxExcl; j += i)
                        notPrimes.Add(j);
                }
            }
        }

        public static IEnumerable<T[]> BinaryCounting<T>(int n)
        {
            var comb = (long)double.Pow(2, n);

            foreach (var i in comb)
            {
                var array = new T[n];

                foreach (var j in n)
                    array[j] = (T)Convert.ChangeType((i & 1L << j) >> j, typeof(T));

                yield return array;
            }
        }
    }
}
