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
    
    public static GameStartupInfo? FindGameStartupInfoOrDefault(Sc2RandomState expectedState)
    {
        for (var i = 0; i < int.MaxValue; i++)
        {
            var seed = Sc2Random.InternalSeedForInitializing(i);
            if (seed == expectedState)
            {
                var elapsedFromStartup = TimeSpan.FromMilliseconds(i);
                return new GameStartupInfo(
                    elapsedFromStartup,
                    BootTime + elapsedFromStartup,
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

    public static HashSet<int> CollectPossibleSeeds()
    {
        var cts = new CancellationTokenSource();
        var seeds = new HashSet<int>(16000);
        
        Console.WriteLine("Press any button to start collecting timestamps");
        Console.ReadLine();
        
        Task.Run(() =>
        {
            while (!cts.IsCancellationRequested)
                seeds.Add(Environment.TickCount);
        });
        
        Console.WriteLine("Press any button to stop collecting");
        Console.ReadLine();
        cts.Cancel();
        
        Console.WriteLine($"Collected {seeds.Count} unique possible seeds");
        
        return seeds;
    }
    
    public static void FindInitialSeedByInternals(ISet<int> possibleSeeds)
    {
        Console.WriteLine("Enter seed in {seed0};{seed1} format");
        var line = Console.ReadLine();
        if (line is null)
            throw new NullReferenceException("Missing entered line");
        
        var seedParts = line.Split(';').Select(uint.Parse).ToArray();
        var seed = new Sc2RandomState(seedParts[0], seedParts[1]);

        var sortedUniqieSeeds = possibleSeeds.Order().ToArray();
        
        if (TryFindSeed(sortedUniqieSeeds, seed, out var foundSeed))
            Console.WriteLine(foundSeed);
        else
            Console.WriteLine("Not found");
    }

    private static bool TryFindSeed(int[] orderedSeeds, Sc2RandomState internalState, out int foundSeed)
    {
        var total = orderedSeeds.Length;
        
        for (var i = 0; i < total; i++)
        {
            var seed = orderedSeeds[i];
            var possibleSeed = Sc2Random.InternalSeedForInitializing(seed);
            if (possibleSeed == internalState)
            {
                Console.WriteLine($"Found, idx: {i}/{total}; {(double)i / total:P}");
                foundSeed = seed;
                return true;
            }
        }
        
        for (var seed = orderedSeeds[0]; seed < orderedSeeds[^1]; seed++)
        {
            var possibleSeed = Sc2Random.InternalSeedForInitializing(seed);
            if (possibleSeed == internalState)
            {
                Console.WriteLine("Bruteforced");
                foundSeed = seed;
                return true;
            }
        }
        
        foundSeed = 0;
        return false;
    }
    
    private static bool RandomProducesIntSequence<T>(T random, int min, int max, params int[] values) 
        where T : ISc2Random
    {
        foreach (var expectedValue in values)
        {
            var value = random.RandomInt(min, max);
            if (value != expectedValue)
                return false;
        }
        
        return true;
    }
}

public record GameStartupInfo(TimeSpan ElapsedFromStartupToStart, DateTime ApproxGameStart, int EquivalentManualSeed);