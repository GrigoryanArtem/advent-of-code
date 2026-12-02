namespace Puzzles.Runner._2026;

[Puzzle("Fulminating Farmland", 2, 2026)]
public class Day02(IFullInputReader input) : IPuzzleSolver
{
    private int[] _program = [];

    public void Init() => _program = [.. input.Text.Select(P2I)];    

    public string SolvePart1()
    {
        var pos = 0;
        var cycles = 0;

        foreach(var next in _program)
        {            
            if (next <= pos)
                cycles++;

            pos = next;
        }

        return (cycles * 6 + pos).ToString();
    }

    public string SolvePart2()
    {
        var min = 6;

        foreach (var next in _program)
        {
            if (next == 1)
                return (6 * _program.Length - 5).ToString();

            if (next != 0 && next < min)
                min = next;
        }

        return (6 * _program.Length - 6 + min).ToString();
    }

    private static int P2I(char pos) => pos switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,

        _ => 5,
    };
}
