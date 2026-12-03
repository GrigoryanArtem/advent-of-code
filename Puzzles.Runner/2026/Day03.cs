namespace Puzzles.Runner._2026;

using Mat = Mat2<bool>;

[Puzzle("Foggy Forest", 3, 2026)]
public class Day03(ILinesInputReader input) : IPuzzleSolver
{
    private Mat _mat = Mat.Null;
    private Vec2[] _poins = [];

    public void Init()
    {
        _mat = new Mat([.. input.Lines.SelectMany(x => x.Select(s => s == '#'))], input.Lines.Length);
        _poins = [.. _mat.WithIndex().Where(x => x.item).Select(x =>
        {
            var pos = _mat.D1toD2(x.index);
            return new Vec2(pos.x, pos.y);
        })];
    }

    public string SolvePart1()
    {
        var total = 0;

        for (int x1 = 0; x1 < _poins.Length; x1++)
        {
            var p1 = _poins[x1];

            for (int x2 = x1 + 1; x2 < _poins.Length; x2++)
            {
                var p2 = _poins[x2];

                if (p1.X != p2.X)
                    continue;

                var size = p2.Y - p1.Y;
                var bottom = p1.X + size;

                if (bottom >= _mat.Rows)
                    continue;

                if (_mat[bottom, p1.Y] && _mat[bottom, p2.Y])
                    total++;
            }
        }

        return total.ToString();
    }

    public string SolvePart2()
    {
        var total = 0;

        for (int x1 = 0; x1 < _poins.Length; x1++)
        {
            var p1 = _poins[x1];

            for (int x2 = x1 + 1; x2 < _poins.Length; x2++)
            {
                var p2 = _poins[x2];
                var d = p2 - p1;

                if (d.X < 0 || d.Y <= 0)
                    continue;

                var p = new Vec2(-d.Y, d.X);
                if (CheckPoint(p1 + p) && CheckPoint(p2 + p))
                    total++;
            }
        }

        return total.ToString();
    }

    private bool CheckPoint(Vec2 p) => p.X >= 0 && p.Y < _mat.Columns && _mat[p.X, p.Y];
}
