namespace A2026.Problem01;

delegate IEnumerable<T> SortDelegate<T>(IEnumerable<T> source, Func<T, int> keySelector);

public static class Solver
{
    [GeneratedTest<int>(186276, 687028804)]
    public static int RunA(string[] lines)
        => Calc(lines, Enumerable.OrderByDescending);

    [GeneratedTest<int>(193050, 312967830)]
    public static int RunB(string[] lines)
        => Calc(lines, Enumerable.OrderBy);

    static int Calc(string[] lines, SortDelegate<KeyValuePair<int, int>> sort)
        => lines.Select(int.Parse)
            .CountBy(a => a)
            .Apply(x => sort(x, a => a.Value))
            .Take(3)
            .Mul(a => a.Key);
}
