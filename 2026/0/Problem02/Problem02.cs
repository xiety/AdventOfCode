namespace A2026.Problem02;

public static class Solver
{
    [GeneratedTest<int>(16 * 11 * 30 * 35, 3604)]
    public static int RunA(string[] lines)
        => lines.Mul(Calc);

    [GeneratedTest<int>(32 * 33 * 55 * 103, 5965)]
    public static int RunB(string[] lines)
        => lines.Select(Conv).Mul(Calc);

    const string Pattern = "roygbv";
    const string Order = "rvbgyo";

    static IEnumerable<char> Conv(string program)
        => program.OrderBy(Order.IndexOf);

    static int Calc(IEnumerable<char> program)
        => program.Aggregate(0, Steps);

    static int Steps(int index, char target)
        => Enumerable.Range(index + 1, Pattern.Length)
            .First(i => Pattern[i % Pattern.Length] == target);
}
