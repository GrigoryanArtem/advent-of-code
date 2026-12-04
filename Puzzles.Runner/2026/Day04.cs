using System.Text;

namespace Puzzles.Runner._2026;

[Puzzle("Perilous Pier", 4, 2026)]
public class Day04(ILinesInputReader input) : IPuzzleSolver
{
    private const char ILLEGIBLE_COLOR = '?';

    public string SolvePart1()
        => input.Lines.AsParallel().Sum(line => FindPrintValue(line)).ToString();

    public string SolvePart2()
        => FindPrintValue(input.Lines.Aggregate(
            new StringBuilder(), 
            (sb, line) => sb.Append(line)).ToString()).ToString();

    private static int FindPrintValue(ReadOnlySpan<char> barcode)
    {
        for (int size = 1; size < barcode.Length; size++)
            if (IsValid(barcode, size))
                return size;

        return barcode.Length;
    }

    private static bool IsValid(ReadOnlySpan<char> barcode, int size)
    {
        var end = Math.Min(size, barcode.Length - size);

        for (int offset = 0; offset < end; offset++)
        {
            var expected = barcode[offset];

            for (int i = offset + size; i < barcode.Length; i += size)
            {
                var val = barcode[i];

                if (val == ILLEGIBLE_COLOR)
                    continue;

                if (expected == ILLEGIBLE_COLOR)
                {
                    expected = val;
                }
                else if (expected != val)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
