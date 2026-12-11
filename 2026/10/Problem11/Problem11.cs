using System.Text.RegularExpressions;

namespace A2026.Problem11;

public static class Solver
{
    [GeneratedTest<long>(3545, 6410713)]
    public static long RunA(string[] lines)
        => Parse(lines).Aggregate(2026L, (acc, command) =>
            command.ConditionOperation switch
            {
                "" => true,
                ">" => acc > command.ConditionValue,
                "<" => acc < command.ConditionValue,
            }
            ? command.Operation switch
            {
                "+" => acc + command.Value,
                "-" => command.Value - acc,
            }
            : acc);

    [GeneratedTest<long>(40, 135989496682838)]
    public static long RunB(string[] lines)
        => Parse(lines)
            .Reverse()
            .Aggregate(new List<Item> { new(2026, 2026) }, Step)
            .Sum(a => a.Hi - a.Lo + 1);

    static List<Item> Step(List<Item> current, Command command)
    {
        var next = new List<Item>();
        var cv = command.ConditionValue;

        foreach (var range in current)
        {
            var (lo, hi) = range;
            var (plo, phi) = command.Operation == "+"
                ? (lo - command.Value, hi - command.Value)
                : (command.Value - hi, command.Value - lo);

            if (command.ConditionOperation != "")
            {
                if (command.ConditionOperation == "<")
                {
                    lo = long.Max(lo, cv);
                    phi = long.Min(phi, cv - 1);
                }
                else
                {
                    hi = long.Min(hi, cv);
                    plo = long.Max(plo, cv + 1);
                }

                if (lo <= hi)
                    next.Add(new(lo, hi));
            }

            if (plo <= phi)
                next.Add(new(plo, phi));
        }

        return Merged(next);
    }

    static List<Item> Merged(List<Item> groups)
    {
        var result = new List<Item>();

        foreach (var group in groups.OrderBy(g => g.Lo))
        {
            if (result is [.., var last] && group.Lo <= last.Hi + 1)
                result[^1] = last with { Hi = long.Max(last.Hi, group.Hi) };
            else
                result.Add(group);
        }

        return result;
    }

    static IEnumerable<Command> Parse(string[] lines)
        => from a in CompiledRegs.FromLinesRegexCommand(lines)
           let val = a.Operation is "+" ? long.Parse(a.Right) : long.Parse(a.Left)
           let cv = a.ConditionValue != "" ? long.Parse(a.ConditionValue) : 0
           select new Command(a.Operation, val, a.ConditionOperation, cv);
}

record struct Item(long Lo, long Hi);
record Command(string Operation, long Value, string ConditionOperation, long ConditionValue);
record CommandRaw(string Operation, string Left, string Right, string ConditionOperation, string ConditionValue);

static partial class CompiledRegs
{
    [MapTo<CommandRaw>]
    [GeneratedRegex(@$"^acc = (?<{nameof(CommandRaw.Left)}>[^\s]+) (?<{nameof(CommandRaw.Operation)}>[+-]) (?<{nameof(CommandRaw.Right)}>[^\s]+)(?: if acc (?<{nameof(CommandRaw.ConditionOperation)}>[\<\>]) (?<{nameof(CommandRaw.ConditionValue)}>[^\s]+))?$")]
    public static partial Regex RegexCommand { get; }
}
