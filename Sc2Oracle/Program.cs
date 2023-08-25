using Sc2Oracle.Primitives;

namespace Sc2Oracle;

public static class Program
{
    private const int Min = -2147483647;
    private const int Max = 2147483647;
    
    public static void Main(string[] args)
    {
        var rnd = Sc2Random.FromEditor(0);
        var circle = new Circle(new Point(50, 65), 15);
        
        while (true)
        {
            Console.WriteLine(rnd.RandomAngle());
            Console.ReadLine();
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
