using Sc2Oracle.Primitives;

namespace Sc2Oracle;

public static class Program
{
    private const int Min = -2147483647;
    private const int Max = 2147483647;
    
    public static void Main(string[] args)
    {
        var rnd = Sc2Random.FromManualSetInCode(0);
        var circle = new Circle(new Point(50, 65), 15);

        const int skip = 0;
        const int count = 15;

        for (int i = 0; i < skip; i++)
            rnd.RandomPoint(circle);

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(rnd.RandomPoint(circle));
        }
    }
    
    public static void Solve()
    {
        var seeds = RngSolver.GetPossibleSeedsByIntSequence(0, 10000,
            4033, 2071, 7333
        );
        var startTimes = RngSolver.MapSeedsToPossibleStartTimes(seeds);
        
        Console.WriteLine(string.Join(", ", startTimes));
    }
    
}
