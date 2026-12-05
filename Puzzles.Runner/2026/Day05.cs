namespace Puzzles.Runner._2026;

[Puzzle("Rhythmic Factory", 5, 2026)]
public class Day05(IFullInputReader input) : IPuzzleSolver
{
    private enum OpCode : byte
    {
        None,
        Num,
        Mul,
        Div,
        Rep,
        Oct,
        Bksp
    }

    private readonly record struct Button(OpCode Code, int A1 = 0, int A2 = 0);
    private Button[] _buttons = [];

    public void Init()
    {
        var span = input.Text.AsSpan();
        List<Button> buttons = [];

        for (int i = 0; i < span.Length; i++)
        {
            if (span[i] == '[')
            {
                i += ParseButton(span[++i..], out var button);
                buttons.Add(button);
            }
        }

        _buttons = [.. buttons];
    }

    public string SolvePart1() 
        => DeepDive(3).ToString();    

    public string SolvePart2() 
        => DeepDive(Int32.MaxValue).ToString();

    private long DeepDive(int depth)
    {
        Span<bool> set = stackalloc bool[10000];
        Span<int> queue = stackalloc int[10000];

        var qh = 0;
        var qt = 0;

        queue[qh++] = 0;

        var total = 0L;
        for (var d = 0; d < depth && qh > qt; d++)
        {
            var count = qh - qt;

            for (int i = 0; i < count; i++)
            {
                var val = queue[qt++];

                foreach (var button in _buttons)
                {
                    var next = Simulate(val, button);

                    if (next > 9999 || set[next])
                        continue;

                    set[next] = true;
                    queue[qh++] = next;
                    total += next;
                }
            }
        }

        return total;
    }


    private static int Simulate(int value, Button button) => button.Code switch
    {
        OpCode.Bksp => value / 10,
        OpCode.Oct => Dec2Oct(value),

        OpCode.Mul => value * button.A1,
        OpCode.Div => value / button.A1,

        OpCode.Num => value * 10 + button.A1,
        OpCode.Rep => Replace(value, button.A1, button.A2),

        _ => value
    };

    private static int Dec2Oct(int val)
    {
        var multiplier = 1;

        var oct = 0;
        while (val > 0)
        {
            val = Math.DivRem(val, 8, out var rem);
            oct += rem * multiplier;
            multiplier *= 10;
        }

        return oct;
    }

    private static int Replace(int val, int a, int b)
    {
        var result = 0;
        var multiplier = 1;

        do
        {
            val = Math.DivRem(val, 10, out var rem);

            result += (rem == a ? b : rem) * multiplier;
            multiplier *= 10;
        }
        while (val > 0);

        return result;
    }

    private static int ParseButton(ReadOnlySpan<char> span, out Button button)
    {
        button = new(OpCode.None);

        int length;
        switch (span[0])
        {
            case 'o':
                button = new(OpCode.Oct);
                length = 3;
                break;
            case 'b':
                button = new(OpCode.Bksp);
                length = 4;
                break;
            case '*':
                button = new(OpCode.Mul, span[1] - '0');
                length = 2;
                break;
            case '/':
                button = new(OpCode.Div, span[1] - '0');
                length = 2;
                break;
            default:
                if (span[1] != '-')
                {
                    button = new(OpCode.Num, span[0] - '0');
                    length = 1;
                }
                else
                {
                    button = new(OpCode.Rep, span[0] - '0', span[3] - '0');
                    length = 4;
                }
                break;
        }

        return length + 1;
    }
}
