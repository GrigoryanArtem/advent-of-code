using Puzzles.Base.Entities;

namespace Puzzles.Base;
public static class AOC
{
    #region Constants

    public const double PI2 = Math.PI * 2;
    public const double HALF_PI = Math.PI / 2;
    public const string NO_ANSWER = "NO ANSWER";
    public const int NOT_FOUND = -1;

    #endregion

    private static readonly ulong[] digitsDividers;

    static AOC()
        => digitsDividers = InitDividers();

    public static ulong[] DigitsDividers => digitsDividers;

    #region Directions

    public static Vec2[] Directions2D =>
    [
        new Vec2(0, 1),  // UP
        new Vec2(1, 0),  // RIGHT
        new Vec2(0, -1), // DOWN
        new Vec2(-1, 0)  // LEFT
    ];

    public static Vec2[] Directions2DInv =>
    [
        new Vec2(0, -1), // UP
        new Vec2(1, 0),  // RIGHT
        new Vec2(0, 1),  // DOWN
        new Vec2(-1, 0)  // LEFT
    ];

    #endregion

    #region Math

    public static int Median(IEnumerable<int> input)
    {
        var list = new List<int>(input);

        list.Sort();
        int mid = list.Count / 2;

        return mid % 2 != 0 
            ? list[mid] 
            : (list[mid - 1] + list[mid]) / 2;
    }

    public static int GetDigits(ulong number)
       => (int)(Math.Log10(number) + 1);

    public static (ulong left, ulong right) SplitUInt64(ulong number, int size)
        => (number / digitsDividers[size], number % digitsDividers[size]);

    public static int Mod(int n, int m)
        => ((n % m) + m) % m;

    public static int ModInv(int n, int m)
    {
        int t = 0, nt = 1;
        int r = m, nr = n;

        while (nr != 0)
        {
            int q = r / nr;
            (r, nr) = (nr, r - q * nr);
            (t, nt) = (nt, t - q * nt);
        }

        return Mod(t, m);
    }

    public static long GCD(long a, long b)
    {
        while (b != 0)
            (a, b) = (b, a % b);

        return a;
    }

    public static long LCM(long a, long b)
        => a / GCD(a, b) * b;

    public static int Min3(int a, int b, int c)
        => Math.Min(a, Math.Min(b, c));

    public static int Max3(int a, int b, int c)
        => Math.Max(a, Math.Max(b, c));

    public static long Sqr(int a)
        => a > 0 ? 1L << (a - 1) : 0L;

    #endregion

    #region Sort

    public static void Sort2(ref int a, ref int b)
    {
        if (a > b)
            (b, a) = (a, b);
    }

    public static void Sort3(ref int a, ref int b, ref int c)
    {
        Sort2(ref a, ref b);
        Sort2(ref a, ref c);
        Sort2(ref b, ref c);
    }

    #endregion

    #region Vectors

    public static double Angle(Vec2 from, Vec2 to)
        => Angle(from.X, from.Y, to.X, to.Y);
    public static double Angle(int ax, int ay, int bx, int by)
        => Math.Atan2(by - ay, bx - ax);

    public static double EuclideanDistance(Vec3 from, Vec3 to)
        => EuclideanDistance(from.X, from.Y, from.Z, to.X, to.Y, to.Z);

    public static ulong SqrEuclideanDistance(Vec2 from, Vec2 to)
        => SqrEuclideanDistance((ulong)from.X, (ulong)from.Y, (ulong)to.X, (ulong)to.Y);

    public static ulong SqrEuclideanDistance(Vec3 from, Vec3 to)
        => SqrEuclideanDistance((ulong)from.X, (ulong)from.Y, (ulong)from.Z, (ulong)to.X, (ulong)to.Y, (ulong)to.Z);

    public static double EuclideanDistance(Vec2 from, Vec2 to)
        => EuclideanDistance(from.X, from.Y, to.X, to.Y);

    public static double EuclideanDistance(int ax, int ay, int bx, int by)
        => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));

    public static double EuclideanDistance(long ax, long ay, long az, long bx, long by, long bz)
        => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by) + (az - bz) * (az - bz));

    public static ulong SqrEuclideanDistance(ulong ax, ulong ay, ulong bx, ulong by)
        => (ax - bx) * (ax - bx) + (ay - by) * (ay - by) ;

    public static ulong SqrEuclideanDistance(ulong ax, ulong ay, ulong az, ulong bx, ulong by, ulong bz)
        => (ax - bx) * (ax - bx) + (ay - by) * (ay - by) + (az - bz) * (az - bz);

    public static int ManhattanDistance(int ax, int ay, int bx, int by)
        => Math.Abs(ax - bx) + Math.Abs(ay - by);

    public static int ChebyshevDistance(int ax, int ay, int bx, int by)
        => Math.Max(Math.Abs(ax - bx), Math.Abs(ay - by));

    public static long ArithmeticProgressionSum(int a1, int an, int n)
        => (n * (a1 + an)) / 2;

    /// <summary>
    /// <para>2 1 2</para>
    /// <para>1 x 1</para>
    /// <para>2 1 2</para>
    /// </summary>
    public static int ManhattanDistance(Vec2 from, Vec2 to)
        => ManhattanDistance(from.X, from.Y, to.X, to.Y);

    /// <summary>
    /// <para>1 1 1</para>
    /// <para>1 x 1</para>
    /// <para>1 1 1</para>
    /// </summary>
    public static int ChebyshevDistance(Vec2 from, Vec2 to)
        => ChebyshevDistance(from.X, from.Y, to.X, to.Y);

    public static int ManhattanDistance(int ax, int ay, int az, int bx, int by, int bz)
        => Math.Abs(ax - bx) + Math.Abs(ay - by) + Math.Abs(az - bz);

    public static int ManhattanDistance(Vec3 from, Vec3 to)
        => ManhattanDistance(from.X, from.Y, from.Z, to.X, to.Y, to.Z);

    #endregion

    #region Private methods

    private static ulong[] InitDividers()
    {
        var ulongDigits = GetDigits(ulong.MaxValue);
        var digitsDividers = new ulong[ulongDigits];

        digitsDividers[0] = 1UL;
        digitsDividers[1] = 10UL;

        for (int i = 2; i < ulongDigits; i++)
            digitsDividers[i] = digitsDividers[i - 1] * 10UL;

        return digitsDividers;
    }

    #endregion
}
