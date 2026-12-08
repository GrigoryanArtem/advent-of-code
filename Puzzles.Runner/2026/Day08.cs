namespace Puzzles.Runner._2026;

[Puzzle("Word Pass", 8, 2026)]
public class Day08(ILinesInputReader input) : IPuzzleSolver
{
    private const long SHIFT = 100000000000000L;
    private readonly record struct Setup(string Seed, long Start, int Length);

    private Setup _setup;

    public void Init()
    {
        var seed = FetchData(input.Lines[0]);

        var start = Int32.Parse(FetchData(input.Lines[1]));
        var length = Int32.Parse(FetchData(input.Lines[2]));

        _setup = new(seed.ToString(), start, length);
    }

    public string SolvePart1()
        => GetPasword(_setup);

    public string SolvePart2()
        => GetPasword(_setup with { Start = _setup.Start + SHIFT});

    private static string GetPasword(Setup setup) => String.Create(setup.Length, setup, (span, s) =>
    {
        for (int i = 0; i < s.Length; i++)
            span[i] = FindChar(s.Seed, s.Start + i);
    });

    private static char FindChar(ReadOnlySpan<char> seed, long pos)
    {
        var n = seed.Length;

        while (pos > n)
        {
            var b = (long)Math.Ceiling((Math.Sqrt(8.0 * (pos - n) + 1) - 1) / 2);
            var length = n + b * (b + 1) / 2;

            pos = b + length - pos;
        }

        return seed[(int)(pos - 1)];
    }

    private static ReadOnlySpan<char> FetchData(ReadOnlySpan<char> line)
        => line[(line.IndexOf(':') + 1)..].TrimStart();
}
