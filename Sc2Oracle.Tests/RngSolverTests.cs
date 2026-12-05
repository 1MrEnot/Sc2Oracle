namespace Sc2Oracle.Tests;

public class RngSolverTests
{
    [Test]
    public void FindsRecentSeedProducingValues()
    {
        var seed = Environment.TickCount - 500;
        var rng = Sc2Random.FromEditorCustomMap(seed);
        var values = Enumerable.Range(0, 3).Select(_ => rng.RandomInt(-74, 187)).ToArray();

        var solver = new RngSolver(false, TimeSpan.FromSeconds(1));
        var result = solver.Add(-74, 187, values);

        Assert.Multiple(() =>
        {
            Assert.That(result.Status, Is.EqualTo(RngSolveStatus.Solved));
            Assert.That(result.Seeds, Does.Contain(seed));
            Assert.That(result.State, Is.EqualTo(rng.State));
            Assert.That(solver.ObservedCount, Is.EqualTo(3));
        });
    }

    [Test]
    public void NarrowsCandidatesAsNumbersAreAdded()
    {
        var seed = Environment.TickCount - 500;
        var rng = Sc2Random.FromEditorCustomMap(seed);
        var values = Enumerable.Range(0, 4).Select(_ => rng.RandomInt(-74, 187)).ToArray();

        var solver = new RngSolver(false, TimeSpan.FromMinutes(1));

        var firstResult = solver.Add(-74, 187, values[0]);
        Assert.Multiple(() =>
        {
            Assert.That(firstResult.Status, Is.EqualTo(RngSolveStatus.NeedMoreNumbers));
            Assert.That(firstResult.CandidatesCount, Is.GreaterThan(0));
        });

        var secondResult = solver.Add(-74, 187, values[1..]);
        Assert.Multiple(() =>
        {
            Assert.That(secondResult.Status, Is.EqualTo(RngSolveStatus.Solved));
            Assert.That(secondResult.Seeds, Does.Contain(seed));
        });
    }

    [Test]
    public void HandlesDifferentBoundsPerBatch()
    {
        var seed = Environment.TickCount - 500;
        var rng = Sc2Random.FromEditorCustomMap(seed);
        var first = rng.RandomInt(0, 9);
        var second = rng.RandomInt(-1000, 1000);
        var third = rng.RandomInt(-1000, 1000);

        var solver = new RngSolver(false, TimeSpan.FromSeconds(1));

        var firstResult = solver.Add(0, 9, first);
        Assert.That(firstResult.Status, Is.EqualTo(RngSolveStatus.NeedMoreNumbers));

        var secondResult = solver.Add(-1000, 1000, second, third);
        Assert.Multiple(() =>
        {
            Assert.That(secondResult.Status, Is.EqualTo(RngSolveStatus.Solved));
            Assert.That(secondResult.Seeds, Does.Contain(seed));
            Assert.That(secondResult.State, Is.EqualTo(rng.State));
        });
    }

    [Test]
    public void FallsBackToAllSeedsWhenRecentSeedsDoNotMatch()
    {
        var solver = new RngSolver(false, TimeSpan.Zero);
        var fallbacksCount = 0;
        solver.FallingBackToAllSeeds += _ => fallbacksCount++;

        var result = solver.Add(0, 9, 5);

        Assert.Multiple(() =>
        {
            Assert.That(fallbacksCount, Is.EqualTo(1));
            Assert.That(result.Status, Is.EqualTo(RngSolveStatus.NotEnoughNumbers));
        });
    }

    [Test]
    [Explicit("Checks all 2^32 seeds, takes about half a minute")]
    public void FindsCampaignSeedAmongAllSeeds()
    {
        const int seed = 1234567;
        var rng = Sc2Random.FromEditorCampaign(seed);
        var values = Enumerable.Range(0, 3).Select(_ => rng.RandomInt(0, 10000)).ToArray();

        var solver = new RngSolver(true, TimeSpan.Zero);
        var result = solver.Add(0, 10000, values);

        Assert.Multiple(() =>
        {
            Assert.That(result.Status, Is.EqualTo(RngSolveStatus.Solved));
            Assert.That(result.Seeds, Does.Contain(seed));
            Assert.That(result.State, Is.EqualTo(rng.State));
        });
    }
}
