namespace Puzzles.Runner._2026;

using Mat32 = Mat2<int>;
using Mat8 = Mat2<char>;

[Puzzle("Icy Expanse", 10, 2026)]
public class Day10(ILinesInputReader input) : IPuzzleSolver
{
    private const char SHELTERS = 'S';
    private const char ROBOTS = '@';
    private const char CRYSTALS = '#';

    private Mat8[] _maps = [];

    public void Init() 
        => _maps = [..GetMapsData()];

    private IEnumerable<Mat8> GetMapsData()
    {
        List<char> data = [];
        var columns = 0;

        foreach(var line in input.Lines)
        {
            if (String.IsNullOrEmpty(line))
            {
                yield return new Mat8([..data], columns);
                data.Clear();
                continue;
            }

            columns = line.Length;
            data.AddRange(line);
        }

        if (data.Count != 0)        
            yield return new Mat8([.. data], columns);        
    }

    public string SolvePart1()
        => _maps.Mul(FindPathIndependently).ToString();    

    public string SolvePart2()
        => _maps.Mul(FindPathDependently).ToString();

    private int FindPathIndependently(Mat8 map)
    {
        var dmap = BuildDMap(map, SHELTERS);
        return map.FindAll(ROBOTS).Sum(x => dmap[x]);
    }

    private int FindPathDependently(Mat8 map)
    {
        var dmap = BuildDMap(map, SHELTERS);

        var queue = new PriorityQueue<int[], int>();
        var set = new HashSet<string>();

        var startState = map.FindAll(ROBOTS).ToArray();

        queue.Enqueue(startState, H(dmap, startState));
        while(queue.TryDequeue(out var state, out var h)){
            var hash = CreateHash(state);

            if (set.Contains(hash))
                continue;

            var md = H(dmap, state);
            var dist = h - md;

            if (md == 0)            
                return dist;

            set.Add(hash);
            foreach (var dir in map.Directions)
            {
                var next = state.Select(p => map[p + dir] != CRYSTALS ? p + dir : p).ToArray();

                if (!set.Contains(CreateHash(next)))                
                    queue.Enqueue(next, dist + 1 + H(dmap, next));                
            }
        }        
        

        return AOC.NOT_FOUND;
    }

    private static int H(Mat32 dMap, int[] state)
        => state.Max(x => dMap[x]);

    private static string CreateHash(int[] hash)
        => String.Join(',', hash);

    private Mat32 BuildDMap(Mat8 map, char target)
    {
        var distances = Mat2<int>.Empty(map.Columns, map.Rows);
        Array.Fill(distances.Data, -1);

        Span<int> queue = stackalloc int[map.Data.Length];

        var qh = 0;
        var qt = 0;

        foreach(var start in map.FindAll(target))
        {
            queue[qh++] = start;
            distances[start] = 0;
        }

        while (qh > qt)
        {
            var pos = queue[qt++];
            var distance = distances.Data[pos];

            foreach (var d in map.Directions)
            {
                var next = pos + d;
                var val = map[next];

                if (val == CRYSTALS || distances[next] >= 0)
                    continue;

                distances[next] = distance + 1;
                queue[qh++] = next;                
            }
        }

        return distances;
    }
}
