namespace Advent.Common;

public static class MapData
{
    public static int[,] ParseInt(string[] lines)
        => Parse(lines, a => int.Parse($"{a}"));

    public static bool[,] ParseBool(string[] lines, char wall)
        => Parse(lines, a => a == wall);

    public static char[,] ParseChar(string[] lines)
        => Parse(lines, a => a);

    public static string[,] ParseString(string[] lines)
        => Parse(lines, a => a.ToString());

    public static T[,] Parse<T>(string[] lines, Func<char, T> parse)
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
        => FindPoses(lines, c).First();

    public static IEnumerable<Pos> FindPoses(string[] lines, char c)
    {
        var height = lines.Length;
        var width = lines[0].Length;

        foreach (var y in height)
            foreach (var x in width)
                if (lines[y][x] == c)
                    yield return new(x, y);
    }
}
