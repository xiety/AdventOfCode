namespace A2026.Problem10;

public static class Solver
{
    [GeneratedTest<long>(48384, 53528903680)]
    public static long RunA(string[] lines)
        => lines.SplitBy(String.Empty).Select(Calc).Mul();

    static long Calc(string[] lines)
    {
        var robots = MapData.FindPoses(lines, '@').ToArray();
        var s = MapData.FindPoses(lines, 'S').ToArray();
        var map = MapData.ParseBool(lines, '#').ToArray(a => a ? -1 : 1);

        return robots
            .Sum(r => s.Select(shelter => PathFinder.Length(map, r, shelter))
                .OfType<int>().First());
    }
}
