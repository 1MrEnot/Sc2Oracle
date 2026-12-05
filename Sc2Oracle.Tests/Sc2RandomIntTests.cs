using Sc2Oracle.Primitives;

namespace Sc2Oracle.Tests;

public class Sc2RandomIntTests
{
    [TestCase(0, -2147483647, 2147483647, ExpectedResult = -1765897559)]
    [TestCase(321, -2147483647, 2147483647, ExpectedResult = -1117559403)]
    [TestCase(unchecked((int)0xC0D95DA8), -2147483647, 214748364, ExpectedResult = -412859780)]
    public int IntIsCorrect(int seed, int min, int max)
    {
        var rng = Sc2Random.FromManualSetInCode(seed);
        return rng.RandomInt(min, max);
    }

    [TestCase(41, -74, 187, 6, ExpectedResult = new[] { -17, 92, -5, 47, 148, 42 })]
    [TestCase(1024, -321, 321, 6, ExpectedResult = new[] { 301, -283, 318, 199, 75, -114 })]
    public int[] IntSequenceIsCorrect(int seed, int min, int max, int count)
    {
        var rng = Sc2Random.FromEditorCustomMap(seed);
        var res = new int[count];
        for (int i = 0; i < count; i++)
        {
            res[i] = rng.RandomInt(min, max);
        }

        return res;
    }
}