using Sc2Oracle.Primitives;

namespace Sc2Oracle.Tests;

public class Sc2RandomTests
{
    private const double MaxErr = 0.5;

    #region internal
    
    [Test]
    [TestCase(3835210082, ExpectedResult = (uint)1615898728)]
    [TestCase(4156597055, ExpectedResult = (uint)678461520)]
    [TestCase((uint)15518625, ExpectedResult = (uint)1614053544)]
    [TestCase((uint)1724268381, ExpectedResult = (uint)949010620)]
    public uint Seed1GeneratorIsCorrect(uint arg) => Sc2Random.GetInitialSeed1(arg);
    
    [TestCase((uint)1807573727, (uint)2896465028, ExpectedResult = (uint)2416916356)]
    [TestCase((uint)2416916356, (uint)2828563560, ExpectedResult = (uint)3724953294)]
    [TestCase((uint)3724953294, (uint)2760662092, ExpectedResult = (uint)2619095650)]
    [TestCase((uint)2619095650, (uint)2692760624, ExpectedResult = (uint)138610093)]
    [TestCase((uint)138610093, (uint)2624859156, ExpectedResult = (uint)360989302)]
    [TestCase((uint)360989302, (uint)2556957932, ExpectedResult = (uint)1826663012)]
    public uint Seed0RollIsCorrect(uint seed0, uint seed1)
    {
        var seed = Sc2Random.RollNextSeed(new Sc2RandomSeed(seed0, seed1));
        return seed.Seed0;
    }
    
    [TestCase((uint)0x713E0D6C, (uint)0x0CB480F0, ExpectedResult = (uint)0x8A868D4)]
    [TestCase((uint)0x3A77BE1E, (uint)0x6C5418C4, ExpectedResult = (uint)0x684800A8)]
    [TestCase((uint)381586089, (uint)3100169432, ExpectedResult = (uint)3032267964)]
    [TestCase((uint)1807573727, (uint)2896465028, ExpectedResult = (uint)2828563560)]
    [TestCase((uint)2416916356, (uint)2828563560, ExpectedResult = (uint)2760662092)]
    [TestCase((uint)3724953294, (uint)2760662092, ExpectedResult = (uint)2692760624)]
    [TestCase((uint)2619095650, (uint)2692760624, ExpectedResult = (uint)2624859156)]
    [TestCase((uint)138610093, (uint)2624859156, ExpectedResult = (uint)2556957932)]
    [TestCase((uint)360989302, (uint)2556957932, ExpectedResult = (uint)2489116880)]
    public uint Seed1RollIsCorrect(uint seed0, uint seed1)
    {
        var seed = Sc2Random.RollNextSeed(new Sc2RandomSeed(seed0, seed1));
        return seed.Seed1;
    }
    
    [TestCase((uint)0x000000A4, ExpectedResult = (uint)0x402A9A9E)]
    [TestCase((uint)0x0000008C, ExpectedResult = (uint)0xB64C298B)]
    [TestCase((uint)0x0000005C, ExpectedResult = (uint)0xC494A913)]
    public uint GetMemoIsCorrect(uint idx) => Sc2Random.GetMemo(idx);
    
    [TestCase((uint)0, ExpectedResult = 3065745373)]
    [TestCase((uint)16, ExpectedResult = 4157711408)]
    [TestCase((uint)41, ExpectedResult = 3046366705)]
    public uint InitialSeed0IsCorrect(uint seed)
    {
        return Sc2Random.GetInitialSeed0(seed, false);
    }
    
    [Test]
    public void CampaignEditorSetupIsCorrect()
    {
        var initialSeed = 0;
        var rng = Sc2Random.FromEditorCamgain(initialSeed);
        var expectedInternalSeed = new Sc2RandomSeed(0x51D1E34A, 0x5C1C30C4);
        
        Assert.AreEqual(expectedInternalSeed, rng.Seed);
    }
    
    #endregion

    #region int
    
    [TestCase(0, -2147483647, 2147483647, ExpectedResult = -1765897559)]
    [TestCase(321, -2147483647, 2147483647, ExpectedResult = -1117559403)]
    [TestCase(unchecked((int)0xC0D95DA8), -2147483647, 214748364, ExpectedResult = -412859780)]
    public int IntIsCorrect(int seed, int min, int max)
    {
        var rng = Sc2Random.FromManualSetInCode(seed);
        return rng.Random(min, max);
    }
    
    [TestCase(41, -74, 187, 6, ExpectedResult = new[] { -17, 92, -5, 47, 148, 42})]
    [TestCase(1024, -321, 321, 6, ExpectedResult = new[] { 301, -283, 318, 199, 75, -114 })]
    public int[] IntSequenceIsCorrect(int seed, int min, int max, int count)
    {
        var rng = Sc2Random.FromEditorCustomMap(seed);
        var res = new int[count];
        for (int i = 0; i < count; i++)
        {
            res[i] = rng.Random(min, max);
        }

        return res;
    }
    
    #endregion

    #region fixed
    
    [TestCaseSource(nameof(FixedTestCases))]
    public void FixedIsCorrect(int seed, Fixed min, Fixed max, Fixed expected)
    {
        var rng = Sc2Random.FromEditorCustomMap(seed);
        var value = rng.Random(min, max);
        
        Assert.That(value, Is.EqualTo(expected));
    }

    #endregion

    #region shapes
    
    [Test]
    public void RandomCirclePointIsCorrect()
    {
        var shape = new Circle(new Point(50, 65), 15);
        
        var rng = Sc2Random.FromEditorCustomMap(0);
        var expectedPoints = new Point[]
        {
            new(50.3777, 65.49),
            new(48.3623, 61.5911),
            new(42.8228, 67.0562),
            new(50.8845, 59.0977),
            new(43.5176, 62.4089),
            new(55.3687, 67.1458),
            new(47.5647, 61.8704),
            new(50.9048, 64.8757),
            new(54.7712, 65.4175),
            new(50.0649, 69.2944),
            new(51.8247, 61.9233),
            new(48.2576, 67.4583),
            new(50.4436, 68.123),
            new(51.564, 60.137),
            new(45.6958, 64.603),
            new(56.5874, 67.9309),
            new(54.7256, 68.2529),
            new(49.178, 67.4141),
            new(56.0688, 60.9712),
            new(45.3074, 70.8079),
            new(53.5557, 70.0166),
            new(49.3286, 64.6477),
            new(45.6228, 63.613),
            new(53.3918, 66.6233),
            new(47.6968, 69.0662),
            new(56.9336, 63.5669),
            new(52.2258, 67.5723),
            new(51.7131, 67.6511),
            new(49.9014, 65.7698),
            new(55.1526, 64.3494),
            new(44.6838, 65.0154),
            new(52.3831, 66.1814),
            new(45.4902, 59.469),
            new(50.9233, 71.5002),
            new(49.0398, 66.0591),
            new(54.4692, 59.3621),
            new(45.2034, 66.2244),
            new(44.7764, 63.3198),
            new(53.7754, 68.5725),
            new(48.9788, 62.7251),
        };
        
        Assert.Multiple(() =>
        {
            foreach (var point in expectedPoints)
            {
                var rngPoint = rng.RandomPoint(shape);
                Assert.That((double)rngPoint.X, Is.EqualTo((double)point.X).Within(MaxErr));
                Assert.That((double)rngPoint.Y, Is.EqualTo((double)point.Y).Within(MaxErr));
            }
        });
    }
    
    [Test]
    public void RandomRectPointIsCorrect()
    {
        const int side = 15;
        var shape = new Rectangle(new Point(50, 65), side, side);
        
        var rng = Sc2Random.FromEditorCustomMap(0);
        var expectedPoints = new Point[]
        {
            new(44.6826, 57.6025),
            new(52.6807, 61.3196),
            new(49.3335, 72.3718),
            new(54.1052, 67.0032),
            new(50.9082, 70.5042),
            new(43.4082, 66.4209),
            new(52.1716, 61.6968),
            new(57.1741, 57.7234),
            new(42.7087, 63.623),
            new(46.2134, 62.4219),
            new(55.0281, 60.9167),
            new(47.7222, 59.9243),
            new(45.9131, 60.155),
            new(54.4934, 64.4617),
            new(50.2197, 62.4878),
            new(43.4998, 71.3721),
            new(43.9392, 66.2817),
            new(47.0337, 59.2358),
            new(56.1011, 71.6614),
            new(47.8723, 72.3755),
            new(44.7778, 67.5891),
            new(51.1536, 57.6538),
            new(50.7324, 63.125),
            new(43.5657, 61.2756),
            new(47.4805, 63.3301),
            new(57.0129, 70.8704),
            new(44.5471, 60.5872),
            new(44.8804, 60.1587),
            new(46.554, 57.6611),
            new(57.1997, 64.696),
            new(49.9927, 65.0403),
            new(43.5986, 59.3896),
            new(52.1167, 71.0901),
            new(45.9131, 68.999),
            new(48.0078, 58.0457),
            new(55.3503, 71.3098),
            new(49.4031, 64.0405),
            new(50.7434, 65.531),
            new(44.3091, 64.707),
            new(52.7429, 59.1589),
        };

        Assert.Multiple(() =>
        {
            foreach (var point in expectedPoints)
            {
                var rngPoint = rng.RandomPoint(shape);
                Assert.That((double)rngPoint.X, Is.EqualTo((double)point.X).Within(MaxErr));
                Assert.That((double)rngPoint.Y, Is.EqualTo((double)point.Y).Within(MaxErr));
            }
        });
    }
    
    [Test]
    public void RandomComplexShapePointIsCorrect()
    {
        var rng = Sc2Random.FromManualSetInCode(0);
        var shape = new ComplexShape(
            new Rectangle(new Point(84, 64), 7, 9),
            new Circle(new Point(65, 68), 8)
        );

        var expectedPoints = new Point[]
        {
            new (65.0759, 67.6177),
            new (82.9387, 63.2537),
            new (62.4944, 65.637),
            new (67.3596, 65.1853),
            new (82.8547, 65.0571),
            new (68.2073, 66.052),
            new (85.3521, 59.6526),
            new (65.2441, 69.354),
            new (83.094, 66.9951),
            new (80.5579, 62.6279),
            new (83.0747, 63.1316),
            new (85.0608, 68.469),
            new (66.2339, 67.7549),
            new (63.4197, 68.3928),
            new (67.0557, 70.7639),
            new (67.4568, 68.0022),
            new (66.8875, 66.2961),
            new (83.2363, 68.0632),
            new (64.8494, 67.5291),
            new (67.6638, 68.228),
        };

        Assert.Multiple(() =>
        {
            foreach (var point in expectedPoints)
            {
                var rngPoint = rng.RandomPoint(shape);
                Assert.That((double)rngPoint.X, Is.EqualTo((double)point.X).Within(MaxErr));
                Assert.That((double)rngPoint.Y, Is.EqualTo((double)point.Y).Within(MaxErr));
            }
        });
    }
    
    #endregion
    
    // seed, min, max, expected
    public static object[] FixedTestCases =
    {
        new object[] { 41, Fixed.FromValue(-321), Fixed.FromValue(321), Fixed.FromRepr(0x0001CFF2) },
        new object[] { 1024, Fixed.FromValue(-321), Fixed.FromValue(321), Fixed.FromRepr(0xFFFAE56E) },
    };
    
    private static void FunctionsAreEqual<TRes>(Func<uint, TRes> f1, Func<uint, TRes> f2) 
        where TRes: IEquatable<TRes>
    {
        Parallel.For(int.MinValue, int.MaxValue, (i, state) =>
        {
            var el = (uint)i;
            
            var res1 = f1(el);
            var res2 = f2(el);
            
            if (!res1.Equals(res2))
            {
                state.Break();
                Assert.Fail("Functions result differ for {0}: {1} vs {2}", el, res1, res2);
            }
        }); 
    }
}