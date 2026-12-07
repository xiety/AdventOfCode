using System.Text.RegularExpressions;

namespace A2026.Problem07;

public static class Solver
{
    [GeneratedTest<string>("10185,13797", "17803,19883")]
    public static string RunA(string[] lines)
        => Calc(lines, "SHOVEL");

    [GeneratedTest<string>("", "15163,11709")]
    public static string RunB(string[] lines, bool isSample)
        => !isSample ? Calc(lines, "X") : throw new NotImplementedException();

    static string Calc(string[] lines, string name)
    {
        var items = Parse(lines);
        var equations = Equations(items).ToArray();
        var r = LinearSolver.SolveUnique(equations);
        return $"{r[$"{name}x"]},{r[$"{name}y"]}";
    }

    static IEnumerable<LinearSolver.Equation<int>> Equations(Item[] items)
    {
        foreach (var item in items)
        {
            switch (item)
            {
                case ItemAt a:
                    yield return new(new() { [$"{a.Name}x"] = 1 }, a.X);
                    yield return new(new() { [$"{a.Name}y"] = 1 }, a.Y);
                    break;
                case ItemNear b:
                    yield return new(new() { [$"{b.Name}x"] = 1, [$"{b.Object}x"] = -1 }, b.X);
                    yield return new(new() { [$"{b.Name}y"] = 1, [$"{b.Object}y"] = -1 }, b.Y);
                    break;
                case ItemBetween b:
                    yield return new(new() { [$"{b.Name}x"] = 2, [$"{b.Object1}x"] = -1, [$"{b.Object2}x"] = -1 }, 0);
                    yield return new(new() { [$"{b.Name}y"] = 2, [$"{b.Object1}y"] = -1, [$"{b.Object2}y"] = -1 }, 0);
                    break;
            }
        }
    }

    static Item[] Parse(string[] lines)
        => lines.ToArray(ParseLine);

    static Item ParseLine(string line)
    {
        if (CompiledRegs.TryMapToRegexAt(line, out var at))
            return at;
        if (CompiledRegs.TryMapToRegexBetween(line, out var between))
            return between;
        return CompiledRegs.MapToRegexNear(line);
    }
}

closed record Item(string Name);
record ItemAt(string Name, int X, int Y) : Item(Name);
record ItemNear(string Name, int X, int Y, string Object) : Item(Name);
record ItemBetween(string Name, string Object1, string Object2) : Item(Name);

static partial class CompiledRegs
{
    [MapTo<ItemAt>]
    [GeneratedRegex(@$"^(?<{nameof(ItemAt.Name)}>.+) is at (?<{nameof(ItemAt.X)}>[-+]?\d+),(?<{nameof(ItemAt.Y)}>[-+]?\d+)$")]
    public static partial Regex RegexAt { get; }

    [MapTo<ItemNear>]
    [GeneratedRegex(@$"^(?<{nameof(ItemNear.Name)}>.+) is (?<{nameof(ItemNear.X)}>[-+]?\d+),(?<{nameof(ItemNear.Y)}>[-+]?\d+) from (?<{nameof(ItemNear.Object)}>.+)$")]
    public static partial Regex RegexNear { get; }

    [MapTo<ItemBetween>]
    [GeneratedRegex(@$"^(?<{nameof(ItemBetween.Name)}>.+) is between (?<{nameof(ItemBetween.Object1)}>.+) and (?<{nameof(ItemBetween.Object2)}>.+)$")]
    public static partial Regex RegexBetween { get; }
}
