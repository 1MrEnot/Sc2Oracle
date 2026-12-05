using Sc2Oracle.Primitives;

namespace Sc2Oracle.Tests;

public class Sc2RandomFixedTests
{
    [TestCaseSource(nameof(FixedTestCases))]
    public void FixedIsCorrect(int seed, Fixed min, Fixed max, Fixed expected)
    {
        var rng = Sc2Random.FromEditorCustomMap(seed);
        var value = rng.RandomFixed(min, max);

        Assert.That(value, Is.EqualTo(expected));
    }
    
    // seed, min, max, expected
    private static readonly object[] FixedTestCases =
    [
        new object[] { 41, Fixed.FromValue(-321), Fixed.FromValue(321), Fixed.FromRepr(0x0001CFF2) },
        new object[] { 1024, Fixed.FromValue(-321), Fixed.FromValue(321), Fixed.FromRepr(0xFFFAE56E) }
    ];
}