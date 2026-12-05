namespace Sc2Oracle.Solver;

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("SC2 random seed solver");

        while (true)
        {
            var forCampaign = ReadLine("Is it a campaign mission? (y/[n]): ").Equals("y", StringComparison.OrdinalIgnoreCase);

            Console.WriteLine("Map generates numbers with RandomInt(min, max)");
            var min = ReadInt("Min: ");
            var max = ReadInt("Max: ", min);

            var solution = SolveSeed(forCampaign, min, max);
            if (solution is var (state, generatedCount))
            {
                Predict(state, generatedCount, min, max);
                return;
            }

            Console.WriteLine("Starting over");
        }
    }

    private static (Sc2RandomState State, int GeneratedCount)? SolveSeed(bool forCampaign, int min, int max)
    {
        Console.WriteLine("Enter numbers in the order they appeared in game, several numbers per line are allowed");

        var solver = new RngSolver(forCampaign);
        solver.SearchAllseeds += () => Console.Write("Searching all seeds...");
        solver.SearchStarting += recentTimespan => Console.Write($"Searching seeds from the last {recentTimespan}...");
        solver.SearchFinished += elapsed => Console.WriteLine($" done in {elapsed.TotalSeconds:0.0}s");
        solver.FallingBackToAllSeeds += recentTimespan => Console.WriteLine($"No seed from the last {recentTimespan} matches, falling back to all seeds");

        while (true)
        {
            var values = ReadValues(min, max);
            var result = solver.Add(min, max, values);

            switch (result.Status)
            {
                case RngSolveStatus.NotEnoughNumbers:
                    Console.WriteLine("Not enough numbers to start the search yet, enter more");
                    continue;
                case RngSolveStatus.NoSolution:
                    Console.WriteLine("No seed produces these numbers. Check map kind, min, max and entered numbers");
                    return null;
                case RngSolveStatus.NeedMoreNumbers:
                    Console.WriteLine($"Possible seeds left: {result.CandidatesCount}, enter more numbers");
                    continue;
                default:
                    PrintSeeds(result.Seeds);
                    return (result.State!.Value, solver.ObservedCount);
            }
        }
    }

    private static void PrintSeeds(int[] seeds)
    {
        Console.WriteLine($"Seed found: {string.Join(" or ", seeds)}");

        foreach (var seed in seeds)
        {
            var elapsed = TimeSpan.FromMilliseconds((uint)(Environment.TickCount - seed));
            if (elapsed.TotalMilliseconds <= Environment.TickCount64)
            {
                var mapStartTime = DateTime.Now - elapsed;
                Console.WriteLine($"As tick count, seed {seed}. Map started at {mapStartTime:G}");
            }
        }
    }

    private static void Predict(Sc2RandomState state, int generatedCount, int min, int max)
    {
        Console.WriteLine("Prediction mode: enter how many next numbers to predict, empty line to exit");

        var rng = Sc2Random.FromInternalSeed(state);
        while (true)
        {
            var line = ReadLine();
            if (line.Length == 0)
                return;

            if (!int.TryParse(line, out var count) || count <= 0)
            {
                Console.WriteLine("Enter a positive integer");
                continue;
            }

            for (var i = 0; i < count; i++)
                Console.WriteLine($"#{++generatedCount}: {rng.RandomInt(min, max)}");
        }
    }

    private static int[] ReadValues(int min, int max)
    {
        while (true)
        {
            var tokens = ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length > 0 && tokens.All(t => int.TryParse(t, out var value) && min <= value && value <= max))
                return tokens.Select(int.Parse).ToArray();

            Console.WriteLine($"Enter integers from {min} to {max}");
        }
    }

    private static int ReadInt(string prompt, int min = int.MinValue)
    {
        while (true)
        {
            if (int.TryParse(ReadLine(prompt), out var value) && value >= min)
                return value;

            Console.WriteLine($"Enter an integer not less than {min}");
        }
    }

    private static string ReadLine(string prompt = "> ")
    {
        Console.Write(prompt);
        var line = Console.ReadLine();
        if (line is null)
            Environment.Exit(0); // input stream is closed, just exit

        return line.Trim();
    }
}
