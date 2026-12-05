using System.Collections.Concurrent;
using System.Diagnostics;

namespace Sc2Oracle;

public enum RngSolveStatus
{
    NotEnoughNumbers,
    NeedMoreNumbers,
    Solved,
    NoSolution,
}

/// <param name="Status">What the solver can say about the observed values</param>
/// <param name="CandidatesCount">Seeds still producing all observed values</param>
/// <param name="Seeds">Equivalent seeds producing all observed values, filled once solved</param>
/// <param name="State">Rng state after all observed values, filled once solved</param>
public sealed record RngSolveResult(RngSolveStatus Status, int CandidatesCount, int[] Seeds, Sc2RandomState? State);

/// <summary> Finds seeds producing observed RandomInt(min, max) values </summary>
public class RngSolver
{
    private const long AllSeedsCount = 1L << 32;

    // Search runs once entered numbers are expected to leave at most this many seeds,
    // further numbers just filter remaining ones
    private const double MaxCandidatesToSearch = 1 << 20;

    // Real seed may be outside recent ones, so the last recent seed left must not be a coincidence
    private const double MaxCoincidenceChance = 0.001;

    private readonly bool _forCampaign;
    private readonly TimeSpan _recentLookupWindow;
    private readonly List<ObservedValue> _observed = [];

    // null until a search has actually run, meaning there are too few values to search by
    private List<SeedCandidate>? _candidates;
    private bool _searchAllSeeds;

    /// <param name="forCampaign">Campaign missions initialize the rng differently from custom maps</param>
    /// <param name="recentLookupWindow">How far back from now the seed is expected to be, 24 hours by default</param>
    public RngSolver(bool forCampaign, TimeSpan? recentLookupWindow = null)
    {
        _forCampaign = forCampaign;
        _recentLookupWindow = recentLookupWindow ?? TimeSpan.FromHours(24);
    }
    
    public int ObservedCount => _observed.Count;
    
    public event Action<TimeSpan>? SearchStarting;
    public event Action? SearchAllseeds;
    public event Action<TimeSpan>? SearchFinished;
    public event Action<TimeSpan>? FallingBackToAllSeeds;

    private long RecentSeedsCount => (long)_recentLookupWindow.TotalMilliseconds;

    /// <summary> Adds values in the order they appeared in game, with the bounds they were generated in </summary>
    public RngSolveResult Add(int min, int max, params int[] values)
    {
        var firstNewIndex = _observed.Count;
        foreach (var value in values)
            _observed.Add(new ObservedValue(min, max, value));

        _candidates = _candidates is null ? Search() : Filter(_candidates, firstNewIndex);

        if (_candidates is { Count: 0 } && !_searchAllSeeds)
        {
            FallingBackToAllSeeds?.Invoke(_recentLookupWindow);
            _searchAllSeeds = true;
            _candidates = Search();
        }

        return Result();
    }

    private List<SeedCandidate>? Search()
    {
        var (firstSeed, count) = _searchAllSeeds
            ? (firstSeed: 0, count: AllSeedsCount)
            : (firstSeed: Environment.TickCount - (int)RecentSeedsCount + 1, count: RecentSeedsCount);

        if (ExpectedMatches(count) > MaxCandidatesToSearch)
            return null;

        if (_searchAllSeeds)
            SearchAllseeds?.Invoke();
        else
            SearchStarting?.Invoke(_recentLookupWindow);
        
        var stopwatch = Stopwatch.StartNew();
        var candidates = new ConcurrentBag<SeedCandidate>();
        Parallel.For(0, count, i =>
        {
            var seed = firstSeed + (int)i;
            var candidate = new SeedCandidate(seed, Sc2Random.InternalSeedForInitializing(seed, _forCampaign));
            if (TryProduce(candidate, 0, out var next))
                candidates.Add(next);
        });

        SearchFinished?.Invoke(stopwatch.Elapsed);

        return candidates.OrderBy(c => c.Seed).ToList();
    }

    private List<SeedCandidate> Filter(List<SeedCandidate> candidates, int firstNewIndex)
    {
        var filtered = new List<SeedCandidate>();
        foreach (var candidate in candidates)
        {
            if (TryProduce(candidate, firstNewIndex, out var next))
                filtered.Add(next);
        }

        return filtered;
    }

    // Only the values starting from firstNewIndex are checked, candidates already produced the earlier ones
    private bool TryProduce(SeedCandidate candidate, int firstIndex, out SeedCandidate next)
    {
        var rng = Sc2Random.FromInternalSeed(candidate.State);

        for (var i = firstIndex; i < _observed.Count; i++)
        {
            var observed = _observed[i];
            if (rng.RandomInt(observed.Min, observed.Max) != observed.Value)
            {
                next = candidate;
                return false;
            }
        }

        next = candidate with { State = rng.State };
        return true;
    }

    private double ExpectedMatches(long seedsCount)
    {
        var outcomesCount = 1.0;
        foreach (var observed in _observed)
            outcomesCount *= (double)observed.Max - observed.Min + 1;

        return seedsCount / outcomesCount;
    }

    private RngSolveResult Result()
    {
        if (_candidates is null)
            return new(RngSolveStatus.NotEnoughNumbers, 0, [], null);

        if (_candidates.Count == 0)
            return new(RngSolveStatus.NoSolution, 0, [], null);

        // different seeds may lead to the same rng state, such seeds produce same numbers and are equivalent
        var state = _candidates[0].State;
        var isSolved = _candidates.All(c => c.State == state) &&
            (_searchAllSeeds || ExpectedMatches(RecentSeedsCount) <= MaxCoincidenceChance);
        
        if (!isSolved)
            return new(RngSolveStatus.NeedMoreNumbers, _candidates.Count, [], null);

        return new(RngSolveStatus.Solved, _candidates.Count, _candidates.Select(c => c.Seed).ToArray(), state);
    }

    private readonly record struct SeedCandidate(int Seed, Sc2RandomState State);

    private readonly record struct ObservedValue(int Min, int Max, int Value);
}
