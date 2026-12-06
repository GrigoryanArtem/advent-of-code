using Puzzles.Runner.Base;
using System.Numerics;

namespace Puzzles.Runner._2026;

[Puzzle("Obscured Airfield", 6, 2026)]
public class Day06(ILinesInputReader input, IRunInfo info) : IPuzzleSolver
{
    private readonly int _targetId = info.IsExample ? 7 : 2026;
    private readonly Vector2[] _anchors = info.IsExample
        ? [new(11, 20), new(10, 22), new(12, 20)]
        : [new(47, 30), new(29, 59), new(56, 35)];


    private readonly Dictionary<int, List<int>> _connections = [];
    private int[] _corners = [];

    public void Init()
    {
        _connections.Clear();

        foreach (var line in input.Lines)
        {
            var enumerator = Parse.StringToNumbers(line).GetEnumerator();
            enumerator.MoveNext();

            var from = enumerator.Current;
            _connections.TryAdd(from, []);

            while (enumerator.MoveNext())
            {
                _connections[from].Add(enumerator.Current);
                _connections.GetOrAdd(enumerator.Current, []).Add(from);
            }
        }

        _corners = [.. _connections.Where(x => x.Value.Count == 2).Select(x => x.Key)];
    }

    public string SolvePart1()
    {
        Dictionary<int, int> distances = _corners.ToDictionary(x => x, _ => 0);

        Span<int> queue = stackalloc int[_connections.Count];

        var qh = 0;
        var qt = 0;

        foreach (var corner in _corners)
            queue[qh++] = corner;

        while(qh > qt)
        {
            var v = queue[qt++];

            foreach (var next in _connections[v])
                if (distances.TryAdd(next, distances[v] + 1))
                    queue[qh++] = next;
        }

        return distances.MaxBy(x => x.Value).Key.ToString();
    }

    public string SolvePart2()
    {
        var c1 = _corners[0];
        var d1 = FindDistances(c1);

        var c2 = _corners.Where(x => d1[x] > 0).MinBy(x => d1[x]);
        var d2 = FindDistances(c2);

        var ln = d1[c2];

        var transform = BuildTransform
        (
            D2G(d1[1], d2[1], ln),
            D2G(d1[2], d2[2], ln),
            D2G(d1[3], d2[3], ln),

            _anchors[0],
            _anchors[1],
            _anchors[2]
        );

        var result = Vector2.Transform(
            D2G(d1[_targetId], d2[_targetId], ln),
            transform
        );

        return result.ToString();
    }

    private static Vector2 D2G(int d1, int d2, int ln)
        => new((d1 - d2 + ln) / 2, (d1 + d2 - ln) / 2);

    private Dictionary<int, int> FindDistances(int start)
    {
        Dictionary<int, int> distances = new(_connections.Count)
        {
            [start] = 0
        };

        Span<int> queue = stackalloc int[_connections.Count];

        var qh = 0;
        var qt = 0;

        queue[qh++] = start;

        while (qh > qt)
        {
            var v = queue[qt++];

            foreach (var next in _connections[v])            
                if (distances.TryAdd(next, distances[v] + 1))
                    queue[qh++] = next;            
        }

        return distances;
    }

    private static Matrix3x2 BuildTransform(
        Vector2 g1, Vector2 g2, Vector2 g3,
        Vector2 w1, Vector2 w2, Vector2 w3)
    {
        var gu = g2 - g1;
        var gv = g3 - g1;

        var wu = w2 - w1;
        var wv = w3 - w1;

        var grid = new Matrix3x2
        (
            gu.X, gu.Y,
            gv.X, gv.Y,
            g1.X, g1.Y
        );

        var world = new Matrix3x2
        (
            wu.X, wu.Y,
            wv.X, wv.Y,
            w1.X, w1.Y
        );

        if (!Matrix3x2.Invert(grid, out var inverse))
            throw new ArgumentException("Collinear anchors");

        return inverse * world;
    }
}
