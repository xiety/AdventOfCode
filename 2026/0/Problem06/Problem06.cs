using System.Numerics;

namespace A2026.Problem06;

public static class Solver
{
    [GeneratedTest<int>(6, 246)]
    public static int RunA(string[] lines)
    {
        var finder = CreateFinder(lines);
        return finder.GetElement(finder.Size / 2, finder.Size / 2);
    }

    [GeneratedTest<string>("12,22", "46,38")]
    public static string RunB(string[] lines, bool isSample)
    {
        int[] nodes = [1, 2, 3];
        Pos[] to = isSample
            ? [new(11, 20), new(10, 22), new(12, 20)]
            : [new(47, 30), new(29, 59), new(56, 35)];

        var finder = CreateFinder(lines);
        var from = nodes.ToArray(finder.GetPosition);
        var target = isSample ? 7 : 2026;
        var targetPos = finder.GetPosition(target);
        var matrix = GetMappingMatrix(from[0], from[1], from[2], to[0], to[1], to[2]);
        var transformed = Vector2.Transform(new(targetPos.X, targetPos.Y), matrix);

        return $"{transformed.X},{transformed.Y}";
    }

    static Matrix3x2 GetMappingMatrix(Pos s1, Pos s2, Pos s3, Pos t1, Pos t2, Pos t3)
    {
        var sourceMatrix = GetBasisMatrix(s1, s2, s3);
        var targetMatrix = GetBasisMatrix(t1, t2, t3);
        Matrix3x2.Invert(sourceMatrix, out var invSource);
        return invSource * targetMatrix;
    }

    static Matrix3x2 GetBasisMatrix(Pos p1, Pos p2, Pos p3)
    {
        var axisX = p2 - p1;
        var axisY = p3 - p1;
        return new(axisX.X, axisX.Y, axisY.X, axisY.Y, p1.X, p1.Y);
    }

    static Finder CreateFinder(string[] lines)
        => Finder.Create(GetConnections(lines));

    static ILookup<int, int> GetConnections(string[] lines)
        => lines.SelectMany(ParseLine).ToLookup(e => e.From, e => e.To);

    static IEnumerable<(int From, int To)> ParseLine(string line)
    {
        var parts = line.Split('-');
        var from = int.Parse(parts[0]);

        foreach (var s in parts[1].Split(','))
        {
            var to = int.Parse(s);
            yield return (from, to);
            yield return (to, from);
        }
    }
}

class Finder(Dictionary<int, int> Da, Dictionary<int, int> Dq, int Size)
{
    public int Size { get; } = Size;

    public Pos GetPosition(int target)
        => new((Da[target] + Dq[target] - (Size - 1)) / 2,
               (Da[target] - Dq[target] + (Size - 1)) / 2);

    public int GetElement(int x, int y)
        => Da.Keys.First(k => Da[k] == x + y && Dq[k] == x + Size - 1 - y);

    static Dictionary<int, int> BFS(ILookup<int, int> connections, int start)
    {
        var dist = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>([start]);

        while (queue.TryDequeue(out var v))
            foreach (var c in connections[v])
                if (dist.TryAdd(c, dist[v] + 1))
                    queue.Enqueue(c);

        return dist;
    }

    public static Finder Create(ILookup<int, int> connections)
    {
        var size = (int)double.Sqrt(connections.Count);
        var n = size - 1;
        var corners = connections.Where(g => g.Count() == 2).ToArray();
        var corner = corners[0].Key;
        var da = BFS(connections, corner);
        var second = corners.First(g => g.Key != corner && da[g.Key] == n).Key;
        var dq = BFS(connections, second);

        return new(da, dq, size);
    }
}
