namespace Puzzles.Runner._2026;

using Mat32 = Mat2<int>;
using Mat32U = Mat2<uint>;
using Mat8 = Mat2<char>;

[Puzzle("Icy Expanse", 10, 2026)]
public class Day10(ILinesInputReader input) : IPuzzleSolver
{
    private const char SHELTER = 'S';
    private const char ROBOT = '@';
    private const char CRYSTAL = '#';

    private record Atlas 
    {
        public Atlas(Mat8 map)
        {
            Map = map;
            Positions = map.CreateBuffer(-1);
            Id = Mat32U.Empty(map.Columns, map.Rows);

            Radix = 1U;
            for (int i = 0; i < map.Data.Length; i++)
            {
                if (map[i] != CRYSTAL)
                {
                    Id[i] = Radix;
                    Positions[Radix] = i;

                    Radix += 1;
                }
            }

            Transitions = [.. map.Directions.Select(d => Enumerable.Range(0, map.Data.Length)
                    .Select(pos => map[pos] == CRYSTAL ? pos : map[pos + d] != CRYSTAL ? pos + d : pos)
                    .ToArray())];
        }

        public Mat8 Map { get; }
        public Mat32U Id { get; }

        public int[] Positions { get; }
        public int[][] Transitions { get; }

        public uint Radix { get; }
    }

    private Atlas[] _atlases = [];    

    public void Init()
        => _atlases = [..GetMapsData().Select(m => new Atlas(m))];    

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
        => _atlases.Mul(FindPathIndependently).ToString();    

    public string SolvePart2()
        => _atlases.Mul(FindPathDependently).ToString();

    private int FindPathIndependently(Atlas atlas)
    {
        var dmap = BuildDMap(atlas.Map, SHELTER);
        return atlas.Map.FindAll(ROBOT).Sum(x => dmap[x]);
    }

    private int FindPathDependently(Atlas atlas)
    {
        var map = atlas.Map;
        var dmap = BuildDMap(map, SHELTER);

        var queue = new PriorityQueue<UInt128, int>();
        var set = new HashSet<UInt128>();

        var state = map.FindAll(ROBOT).ToArray();
        Span<int> next = stackalloc int[state.Length];

        queue.Enqueue(S2P(atlas, state), H(dmap, state));
        while(queue.TryDequeue(out var pack, out var h)){            
            if (!set.Add(pack))
                continue;

            P2S(atlas, pack, state);

            var md = H(dmap, state);
            var dist = h - md;

            if (md == 0)            
                return dist;

            foreach (var transition in atlas.Transitions)
            {                
                Move(transition, state, next);
                var nextPack = S2P(atlas, next);

                if (!set.Contains(nextPack))                
                    queue.Enqueue(nextPack, dist + 1 + H(dmap, next));                
            }
        }        
        

        return AOC.NOT_FOUND;
    }

    private static void Move(int[] transition, ReadOnlySpan<int> state, Span<int> next)
    {
        for(int i = 0; i < state.Length; i++)
            next[i] = transition[state[i]];
    }

    private static int H(Mat32 dMap, ReadOnlySpan<int> state)
    {
        var max = dMap[state[0]];
        for (int i = 1; i < state.Length; i++)
            max = Math.Max(max, dMap[state[i]]);

        return max;
    }        

    private static UInt128 S2P(Atlas atlas, ReadOnlySpan<int> state)
    {        
        UInt128 pack = 0;

        foreach (var pos in state)
            pack = pack * atlas.Radix + atlas.Id[pos];

        return pack;
    }

    private static void P2S(Atlas atlas, UInt128 pack, Span<int> state)
    {        
        for(int i = state.Length - 1; i >= 0; i--)
        {
            state[i] = atlas.Positions[(int)(pack % atlas.Radix)];
            pack /= atlas.Radix;
        }        
    }

    private Mat32 BuildDMap(Mat8 map, char target)
    {
        var distances = Mat32.Empty(map.Columns, map.Rows);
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

                if (val == CRYSTAL || distances[next] >= 0)
                    continue;

                distances[next] = distance + 1;
                queue[qh++] = next;                
            }
        }

        return distances;
    }
}
