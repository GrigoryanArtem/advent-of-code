namespace Puzzles.Runner._2026;

using Puzzles.Runner.Base;
using Mat8 = Mat2<char>;

[Puzzle("Unfathomable Workshop", 12, 2026)]
public class Day12(ILinesInputReader input, IRunInfo run) : IPuzzleSolver
{
    private const char START = 'T';
    private const char WALL = '#';
    private const long INF = Int64.MaxValue;

    private record Room(char Name, Mat8 Recursive, Mat8 Mundane);
    private record State(Room Room, DPos From, DPos To, int Depth);
    private record DPos(int Ddx, int Pos);

    private Dictionary<char, Room> _rooms = [];
    private DPos[] _exits = [];

    private DPos Up => _exits[Mat8.UP];
    private DPos Right => _exits[Mat8.RIGHT];
    private DPos Bottom => _exits[Mat8.DOWN];
    private DPos Left => _exits[Mat8.LEFT];

    public void Init()
    {
        _rooms = SplitByRooms().ToDictionary(x => x.Name, x => x);
        var sample = _rooms.First().Value.Mundane;

        var last = sample.Columns - 1;
        var half = sample.Columns / 2;

        _exits =
        [
            new(Mat8.UP,    sample.D2toD1(half, 0)),
            new(Mat8.RIGHT, sample.D2toD1(last, half)),
            new(Mat8.DOWN,  sample.D2toD1(half, last)),
            new(Mat8.LEFT,  sample.D2toD1(0, half))
        ];
    }

    private IEnumerable<Room> SplitByRooms()
    {
        var enumerator = input.Lines.AsEnumerable().GetEnumerator();

        while(true)
        {
            if (!SkipEmptyLines(enumerator))
                yield break;

            var line = enumerator.Current;
            var name = line[line.IndexOf('\"') + 1];

            var recursive = ParseMat(enumerator);
            var mundane = ParseMat(enumerator);

            yield return new(name, recursive, mundane);
        }
    }

    private static bool SkipEmptyLines(IEnumerator<string> enumerator) 
    {
        bool success;

        while ((success = enumerator.MoveNext()) && string.IsNullOrWhiteSpace(enumerator.Current));

        return success;
    }

    private static Mat8 ParseMat(IEnumerator<string> enumerator)
    {
        SkipEmptyLines(enumerator);

        var data = new List<char>();
        var columns = enumerator.Current.Length;

        do
        {
            data.AddRange(enumerator.Current);
        } while (enumerator.MoveNext() && !string.IsNullOrWhiteSpace(enumerator.Current));

        return new Mat8([.. data], columns);
    }

    public string SolvePart1()
    {
        var start = new State(_rooms[START], Left, Right, 9);
        return Solve(start, []).ToString();
    }

    private long Solve(State state, Dictionary<State, long> mem)
    {        
        if (mem.TryGetValue(state, out var saved))
            return saved;

        var map = state.Depth == 0
            ? state.Room.Mundane
            : state.Room.Recursive;

        var set = new HashSet<DPos>();
        var queue = new PriorityQueue<DPos, long>();
        queue.Enqueue(state.From, 0);

        while (queue.TryDequeue(out var pos, out var dist))
        {
            if (!set.Add(pos))
                continue;

            if (pos == state.To)
                return mem[state] = dist;

            for (var ddx = 0; ddx < map.DdxCount; ddx++)
            {
                DPos next;

                if (pos.Ddx == ddx)
                {                    
                    if (!CanMove(map, pos.Pos, ddx))
                        continue;

                    next = new DPos(map.InvDdx(ddx), pos.Pos + map.Directions[ddx]);
                }
                else
                {                    
                    next = new DPos(ddx, pos.Pos);
                }

                if (set.Contains(next))
                    continue;

                long cost;
                if (state.Depth == 0)
                {
                    cost = map[next.Pos] == WALL ? INF : next.Pos == pos.Pos ? 0 : 1;
                }
                else if (next.Pos == pos.Pos)
                {
                    var room = _rooms[map[pos.Pos]];

                    cost = Solve(new State(room, _exits[pos.Ddx], _exits[next.Ddx], state.Depth - 1 ), mem);
                }
                else
                {
                    cost = 1;
                }

                if (cost != INF && dist <= INF - cost)
                    queue.Enqueue(next, dist + cost);
            }
        }

        return mem[state] = INF;
    }

    private static bool CanMove(Mat8 map, int pos, int ddx) => ddx switch
    {
        Mat8.UP => pos >= map.Columns,
        Mat8.RIGHT => pos % map.Columns < map.Columns - 1,
        Mat8.DOWN => pos < map.Data.Length - map.Columns,
        Mat8.LEFT => pos % map.Columns > 0,

        _ => false
    };
}
