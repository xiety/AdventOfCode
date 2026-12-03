namespace Advent.Common;

public static class MapData
{
    public static int[,] ParseMap(string[] lines)
        => ParseMap(lines, a => int.Parse($"{a}"));

    public static bool[,] ParseMap(string[] lines, char wall)
        => ParseMap(lines, a => a == wall);

    public static T[,] ParseMap<T>(string[] lines, Func<char, T> parse)
    {
        var height = lines.Length;
        var width = lines[0].Length;
        var data = new T[width, height];

        foreach (var y in height)
            foreach (var x in width)
                data[x, y] = parse(lines[y][x]);

        return data;
    }

    public static Pos FindPos(string[] lines, char c)
    {
        var height = lines.Length;
        var width = lines[0].Length;

        foreach (var y in height)
            foreach (var x in width)
                if (lines[y][x] == c)
                    return new(x, y);

        throw new("Not found");
    }
}
