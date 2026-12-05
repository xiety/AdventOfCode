namespace A2026.Problem05;

public static class Solver
{
    [GeneratedTest<int>(4268, 23972)]
    public static int RunA(string[] lines)
        => Calc(lines, 3);

    [GeneratedTest<int>(35332647, 41361389)]
    public static int RunB(string[] lines)
        => Calc(lines, 0);

    static int Calc(string[] lines, int maxDepth)
    {
        var buttons = Parse(lines);
        HashSet<int> results = [];
        Recurse(0, 0);
        return results.Sum();

        void Recurse(int screen, int depth)
        {
            if (screen <= 9999 && (depth < maxDepth || results.Add(screen) && maxDepth == 0))
                foreach (var button in buttons)
                    Recurse(button.Apply(screen), depth + 1);
        }
    }

    static Button[] Parse(string[] line)
        => line[0].Split(' ').ToArray(a => Button.Parse(a[1..^1]));
}

readonly union Button(ButtonOct, ButtonBksp, ButtonChange, ButtonDiv, ButtonMul, int)
{
    public int Apply(int value) => this switch
    {
        ButtonOct => int.Parse(Convert.ToString(value, toBase: 8)),
        ButtonBksp => value / 10,
        ButtonChange change => int.Parse($"{value}".Replace(change.A, change.B)),
        ButtonDiv div => value / div.A,
        ButtonMul mul => value * mul.A,
        int num => value * 10 + num,
    };

    public static Button Parse(string text) => text switch
    {
        "bksp" => new ButtonBksp(),
        "oct" => new ButtonOct(),
        _ when text.Contains("->") => text.Split("->").Apply(a => new ButtonChange(a[0], a[1])),
        _ when text.StartsWith('/') => new ButtonDiv(int.Parse(text[1..])),
        _ when text.StartsWith('*') => new ButtonMul(int.Parse(text[1..])),
        _ => int.Parse(text),
    };
}

record ButtonOct;
record ButtonBksp;
record ButtonChange(string A, string B);
record ButtonDiv(int A);
record ButtonMul(int A);
