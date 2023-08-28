using System.Collections.Concurrent;
using Sc2Oracle.Primitives;

namespace Sc2Oracle;

public static class RngSolver
{
    private static readonly DateTime BootTime;
    
    static RngSolver()
    {
        BootTime = DateTime.Now - TimeSpan.FromMilliseconds(Environment.TickCount);
    }
    
    public static GameStartupInfo? FindGameStartupInfoOrDefault(Sc2RandomSeed expectedSeed)
    {
        for (var i = 0; i < int.MaxValue; i++)
        {
            var seed = Sc2Random.InternalSeedForInitializing(i);
            if (seed == expectedSeed)
            {
                var ellapsedFromStartup = TimeSpan.FromMilliseconds(i);
                return new GameStartupInfo(
                    ellapsedFromStartup,
                    BootTime + ellapsedFromStartup,
                    i
                );
            }
        }
        
        return null;
    }
    
    public static int[] GetPossibleSeedsByIntSequence(int min, int max, params int[] values)
    {
        var possibleSeeds = new ConcurrentBag<int>();
        
        Parallel.For(0, int.MaxValue, i =>
        {
            var random = Sc2Random.FromEditorCustomMap(i);
            if (RandomProducesIntSequence(random, min, max, values))
                possibleSeeds.Add(i);
        });
        
        return possibleSeeds.Order().ToArray();
    }
    
    public static DateTime[] MapSeedsToPossibleStartTimes(int[] seeds)
    {
        var res = new DateTime[seeds.Length];

        for (int i = 0; i < seeds.Length; i++)
            res[i] = BootTime + TimeSpan.FromMilliseconds(seeds[i]);
        
        return res;
    }
    
    private static bool RandomProducesIntSequence<T>(T random, int min, int max, params int[] values) 
        where T : ISc2Random
    {
        foreach (var expectedValue in values)
        {
            var value = random.Random(min, max);
            if (value != expectedValue)
                return false;
        }
        
        return true;
    }
}

public record GameStartupInfo(TimeSpan EllapsedFromStartupToStart, DateTime ApproxGameStart, int EquivalentManualSeed);