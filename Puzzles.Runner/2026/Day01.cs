using Puzzles.Runner.Base;

namespace Puzzles.Runner._2026;

[Puzzle("Dusty Shed", 1, 2026)]
public class Day01(ILinesInputReader input, IRunInfo run) : IPuzzleSolver
{
    private readonly int[] _freq = new int[run.IsExample ? 100 : 1000];

    public void Init()
    {
        Array.Clear(_freq);

        foreach (var line in input.Lines)
            _freq[Int32.Parse(line)]++;
    }

    public string SolvePart1()
        => Product3(_freq.AsSpan()).ToString();

    public string SolvePart2()
        => Product3(_freq.AsSpan(), inv: true).ToString();

    private static long Product3(ReadOnlySpan<int> freq, bool inv = false)
    {
        Span<int> max = stackalloc int[3];
        Span<int> val = stackalloc int[3];

        max.Fill(Int32.MinValue);

        for (int i = 0; i < freq.Length; i++)
        {
            var f = inv ? -freq[i] : freq[i];

            if (f == 0 || f < max[2])
                continue;

            else if (f >= max[0])
            {
                (max[0], max[1], max[2]) = (f, max[0], max[1]);
                (val[0], val[1], val[2]) = (i, val[0], val[1]);
            }
            else if (f >= max[1])
            {
                (max[1], max[2]) = (f, max[1]);
                (val[1], val[2]) = (i, val[1]);
            }
            else if (f >= max[2])
            {
                max[2] = f;
                val[2] = i;
            }
        }

        return 1L * val[0] * val[1] * val[2];
    }
}
