namespace A2026.Problem04;

public static class Solver
{
    [GeneratedTest<int>(16, 8023)]
    public static int RunA(string[] lines)
        => lines.Sum(Calc);

    [GeneratedTest<int>(16, 1524)]
    public static int RunB(string[] lines)
        => Calc(String.Concat(lines));

    static int Calc(string line)
        => Enumerable.Range(1, line.Length)
            .First(step => Enumerable.Range(0, step)
                .All(index => "roygbv".Any(p => line.Stride(index, step)
                    .All(c => c == '?' || c == p))));
}
