namespace A2026.Problem08;

public static class Solver
{
    [GeneratedTest<string>("dceacbed", "hfcwjvcpqhvwjpqh")]
    public static string RunA(string[] lines)
    {
        var info = Parse(lines);
        var pass = info.Seed;
        var end = info.Start + info.Length - 1;

        for (var i = 0; pass.Length < end; ++i)
            pass += new string(pass[i..(i + i + 1)].Reverse().ToArray());

        return pass[(info.Start - 1)..end];
    }

    static (string Seed, int Start, int Length) Parse(string[] lines)
    {
        var seed = lines[0].Split(": ")[1];
        var start = lines[1].Split(": ")[1].ToInt32();
        var length = lines[2].Split(": ")[1].ToInt32();
        return (seed, start, length);
    }
}
