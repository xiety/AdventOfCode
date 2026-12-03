namespace A2026.Problem03;

public static class Solver
{
    [GeneratedTest<int>(2 * 2 * 2 * 2 * 5 * 30, 292)]
    public static int RunA(string[] lines)
        => Calc(lines, false);

    [GeneratedTest<int>(6 * 6 * 5 * 196, 1021)]
    public static int RunB(string[] lines)
        => Calc(lines, true);

    static int Calc(string[] lines, bool rotated)
        => lines
            .SplitBy(String.Empty)
            .Select(m => MapData.ParseBool(m, '#'))
            .Select(a => Calc(a, rotated))
            .Mul();

    static int Calc(bool[,] map, bool rotated)
        => (from p in map.EnumeratePositionsOf(true)
            from d1 in EnumerateOffsets(map, p, rotated)
            let d2 = new Pos(-d1.Y, d1.X)
            where map.Get(p + d1)
               && map.Get(p + d2)
               && map.Get(p + d1 + d2)
            select 1).Count();

    static IEnumerable<Pos> EnumerateOffsets(bool[,] map, Pos p, bool rotated)
        => from dx in Enumerable.Range(1, int.Min(map.Width - p.X - 1, map.Height - p.Y - 1))
           from dy in Enumerable.Range(0, rotated ? int.Min(p.X, map.Height - 1 - p.Y - dx) + 1 : 1)
           select new Pos(dx, dy);
}
