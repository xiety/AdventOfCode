namespace A2026.Problem09;

public static class Solver
{
    [GeneratedTest<long>(1853455, 8055099007)]
    public static long RunA(string[] lines)
    {
        var map = MapData.ParseChar(lines);
        bool fix;

        do
        {
            fix = false;

            foreach (var pos in map.EnumeratePositionsOf('.'))
            {
                bool[][] items = [
                    Check(map, pos + new Pos(-1, 0), 1),
                    Check(map, pos + new Pos(+1, 0), 0),
                    Check(map, pos + new Pos(0, -1), 3),
                    Check(map, pos + new Pos(0, +1), 2),
                ];

                var u = vaults
                    .Where(a => (items[a.Value[0]][0] && items[a.Value[1]][0])
                             || (items[a.Value[2]][1] && items[a.Value[3]][1]))
                    .Select(a => a.Key)
                    .FirstOrDefault();

                if (u != '\0')
                {
                    map.Set(pos, u);
                    fix = true;
                }
            }
        }
        while (fix);

        map.Dump();

        return PrintTime(map);
    }

    static bool[] Check(char[,] map, Pos pos, int d)
    {
        var e = map.GetOrDefault(pos, '#');

        if (e == '#')
            return [false, true];

        if (e == '.')
            return [false, false];

        var s = vaults[e][0] == d
             || vaults[e][1] == d;

        return [s, !s];
    }

    static long PrintTime(char[,] map)
        => map.Enumerate()
            .Sum(a => printTime.TryGetValue(a.Item, out var time) ? (long)(time * (a.Pos.X * 1000 + a.Pos.Y + 1)) : 0);

    static readonly Dictionary<char, int[]> vaults = new()
    {
        ['7'] = [0, 3, 1, 2],
        ['F'] = [1, 3, 0, 2],
        ['L'] = [1, 2, 0, 3],
        ['J'] = [0, 2, 1, 3],
        ['-'] = [0, 1, 2, 3],
        ['|'] = [2, 3, 0, 1],
    };

    static readonly Dictionary<char, int> printTime = new()
    {
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13,
    };
}
