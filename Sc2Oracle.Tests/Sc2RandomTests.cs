using Sc2Oracle.Primitives;

namespace Sc2Oracle.Tests;

public class Sc2RandomTests
{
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
        var seed = Sc2Random.RollNextSeed(new Sc2RandomState(seed0, seed1));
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
        var seed = Sc2Random.RollNextSeed(new Sc2RandomState(seed0, seed1));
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
        var rng = Sc2Random.FromEditorCampaign(initialSeed);
        var expectedInternalSeed = new Sc2RandomState(0x51D1E34A, 0x5C1C30C4);
        
        Assert.That(rng.State, Is.EqualTo(expectedInternalSeed));
    }

    [Test]
    public void Foo()
    {
        var rng1 = Sc2Random.FromEditorCampaign(0);
        var rng2 = Sc2Random.FromEditorCampaign(0);
        
        var a = rng1.RandomFixed(0, 1000);
        var b = rng2.RandomFixed(1000, 2000);
    }
}