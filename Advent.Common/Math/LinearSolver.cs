using System.Numerics;

namespace Advent.Common;

public static class LinearSolver
{
    public sealed record Equation<T>(Dictionary<string, T> Coeffs, T Rhs)
        where T : IBinaryInteger<T>;

    public static Dictionary<string, T> SolveUnique<T>(Equation<T>[] equations)
        where T : IBinaryInteger<T>
    {
        var rows = equations
            .ToList(e => (Coeffs: new Dictionary<string, T>(e.Coeffs), e.Rhs));

        var variables = equations
            .SelectMany(e => e.Coeffs.Keys)
            .Distinct()
            .ToList();

        var pivot = 0;

        foreach (var variable in variables)
        {
            if (pivot >= rows.Count)
                break;

            var sel = rows.FindIndex(pivot, r =>
                r.Coeffs.TryGetValue(variable, out var v) && v != T.Zero);

            if (sel < 0)
                continue;

            (rows[pivot], rows[sel]) = (rows[sel], rows[pivot]);

            var (pivotCoeffs, pivotRhs) = rows[pivot];
            var pivotValue = pivotCoeffs[variable];

            foreach (var r in rows.Count)
            {
                if (r == pivot)
                    continue;

                var (rowCoeffs, rowRhs) = rows[r];
                if (!rowCoeffs.TryGetValue(variable, out var factor) || factor == T.Zero)
                    continue;

                foreach (var k in rowCoeffs.Keys.Union(pivotCoeffs.Keys).ToList())
                {
                    var next = rowCoeffs.GetValueOrDefault(k, T.Zero) * pivotValue
                             - pivotCoeffs.GetValueOrDefault(k, T.Zero) * factor;

                    if (next == T.Zero)
                        rowCoeffs.Remove(k);
                    else
                        rowCoeffs[k] = next;
                }

                rows[r] = (rowCoeffs, Reduce(rowCoeffs, rowRhs * pivotValue - pivotRhs * factor));
            }

            pivot++;
        }

        return rows
            .Where(r => r.Coeffs.Count == 1)
            .Select(r => (Pair: r.Coeffs.First(), r.Rhs))
            .Where(x => x.Pair.Value != T.Zero)
            .ToDictionary(x => x.Pair.Key, x => x.Rhs / x.Pair.Value);
    }

    static T Reduce<T>(Dictionary<string, T> coeffs, T rhs)
        where T : IBinaryInteger<T>
    {
        var gcd = T.Zero;

        foreach (var v in coeffs.Values.Append(rhs))
            if (v != T.Zero)
                gcd = gcd == T.Zero ? T.Abs(v) : MathExtensions.GCD(gcd, T.Abs(v));

        if (gcd <= T.One)
            return rhs;

        foreach (var k in coeffs.Keys.ToList())
            coeffs[k] /= gcd;

        return rhs / gcd;
    }
}
