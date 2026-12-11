namespace Puzzles.Runner._2026;

[Puzzle("Sprawling Warehouse", 11, 2026)]
public class Day11(ILinesInputReader input) : IPuzzleSolver
{
    private enum Condition { None, Less, Greater }
    private record Instruction(int Sign, long Diff, Condition Condition, long Threshold = 0);
    private readonly record struct Range(long From, long To)
    {
        public long Volume => To - From + 1;
    }

    private Instruction[] _instructions = [];

    public void Init() 
        => _instructions = [.. input.Lines.Select(S2I)];

    public string SolvePart1() 
        => RunProgram(2026L).ToString();

    public string SolvePart2()
        => CountInput(2026L).ToString();

    private long CountInput(long result)
    {
        var ranges = new List<Range>() { new(result, result) };
        var buffer = new List<Range>();

        foreach (var instr in _instructions.Reverse())
        {
            buffer.Clear();

            foreach (var range in ranges)
            {
                var from = 0L;
                var to = 0L;

                if (instr.Sign > 0)
                {
                    to = range.To - instr.Diff;
                    from = range.From - instr.Diff;
                }
                else
                {
                    to = instr.Diff - range.From;
                    from = instr.Diff - range.To;
                }

                switch (instr.Condition)
                {
                    case Condition.Less:
                        buffer.Add(new(Math.Max(range.From, instr.Threshold), range.To));
                        buffer.Add(new(from, Math.Min(to, instr.Threshold - 1)));
                        break;

                    case Condition.Greater:
                        buffer.Add(new(range.From, Math.Min(range.To, instr.Threshold)));
                        buffer.Add(new(Math.Max(from, instr.Threshold + 1), to));
                        break;

                    default:
                        buffer.Add(new(from, to));
                        break;
                }
            }

            Compress(buffer, ranges);
        }

        return ranges.Sum(r => r.Volume);
    }

    private static void Compress(List<Range> src, List<Range> dist)
    {
        dist.Clear();

        src.Sort(static (a, b) => a.From.CompareTo(b.From));

        foreach (var range in src)
        {
            if (range.From > range.To)
                continue;

            if (dist.Count > 0)
            {
                var last = dist[^1];

                if (range.From <= last.To + 1)
                {
                    dist[^1] = new Range(last.From, Math.Max(last.To, range.To));
                    continue;
                }
            }

            dist.Add(range);
        }
    }

    private long RunProgram(long acc)
    {        
        foreach (var instr in _instructions)
        {
            var update = instr.Condition switch
            {
                Condition.Less => acc < instr.Threshold,
                Condition.Greater => acc > instr.Threshold,

                _ => true
            };

            acc = update ? instr.Sign * acc + instr.Diff : acc;        
        }

        return acc;
    }

    private static Instruction S2I(string str)
    {
        var tokens = str.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        int sign;
        long diff;

        if (tokens[2] == "acc")
        {
            sign = 1;
            diff = Int64.Parse(tokens[4]);
        }
        else
        {
            sign = -1;
            diff = Int64.Parse(tokens[2]);
        }

        var condition = Condition.None;
        var threshold = 0L;

        if (tokens.Length > 5)
        {
            condition = tokens[7] == "<" ? Condition.Less : Condition.Greater;
            threshold = Int64.Parse(tokens[8]);
        }

        return new(sign, diff, condition, threshold);
    }
}
