using Sc2Oracle.Primitives;

namespace Sc2Oracle.Tests;

public class FixedTests
{
    public static object[] SafeBinaryCases =
    {
        new object[] { 0, 1 },
        new object[] { 1, 1 },
        new object[] { 4, 5 },
        new object[] { 10, 5 },
        new object[] { 5, 10 },
        new object[] { 17, 2 },
    };
    
    [TestCaseSource(nameof(SafeBinaryCases))]
    public void AdditionIsCorrect(int left, int right)
    {
        // Arrange
        var expectedSumFixed = Fixed.FromValue(left + right);
        
        var leftFixed = Fixed.FromValue(left);
        var rightFixed = Fixed.FromValue(right);
        
        // Act
        var sumFixed = leftFixed + rightFixed;
        
        // Assert
        Assert.That(sumFixed, Is.EqualTo(expectedSumFixed));
    }
    
    [TestCaseSource(nameof(SafeBinaryCases))]
    public void SubstitutionIsCorrect(int left, int right)
    {
        // Arrange
        var expectedSumFixed = Fixed.FromValue(left - right);
        
        var leftFixed = Fixed.FromValue(left);
        var rightFixed = Fixed.FromValue(right);
        
        // Act
        var sumFixed = leftFixed - rightFixed;
        
        // Assert
        Assert.That(sumFixed, Is.EqualTo(expectedSumFixed));
    }
    
    [TestCaseSource(nameof(SafeBinaryCases))]
    public void MultiplicationIsCorrect(int left, int right)
    {
        // Arrange
        var expectedSumFixed = Fixed.FromValue(left * right);
        
        var leftFixed = Fixed.FromValue(left);
        var rightFixed = Fixed.FromValue(right);
        
        // Act
        var sumFixed = leftFixed * rightFixed;
        
        // Assert
        Assert.That(sumFixed, Is.EqualTo(expectedSumFixed));
    }
    
    [TestCaseSource(nameof(SafeBinaryCases))]
    public void DivisionIsCorrect(int left, int right)
    {
        // Arrange
        var expectedSumFixed = Fixed.FromValue((double)left / right);
        
        var leftFixed = Fixed.FromValue(left);
        var rightFixed = Fixed.FromValue(right);
        
        // Act
        var sumFixed = leftFixed / rightFixed;
        
        // Assert
        Assert.That((double)sumFixed, Is.EqualTo((double)expectedSumFixed).Within(0.1));
    }

    [TestCase(0)]
    [TestCase(0.2)]
    [TestCase(1)]
    [TestCase(Math.PI)]
    [TestCase(Math.E)]
    public void ReconvertIsStable(double val)
    {
        var fix = Fixed.FromValue(val);
        Assert.That((double)fix, Is.EqualTo(val).Within(1.0 / Fixed.FixedPointFractionalBits));
    }
    
    [TestCase(0x00000000, 0x00000000u)] // 0.0 => 0.0
    [TestCase(0x0000003D, 0x000003E6u)]
    [TestCase(0x00000296, 0x00000CDCu)]
    [TestCase(0x000002D5, 0x00000D76u)]
    [TestCase(0x000003A5, 0x00000F44u)]
    [TestCase(0x0000047A, 0x000010ECu)]
    [TestCase(0x00000540, 0x00001254u)]
    [TestCase(0x00000552, 0x00001272u)]
    [TestCase(0x00000688, 0x00001470u)]
    [TestCase(0x0000076D, 0x000015CCu)]
    [TestCase(0x00000800, 0x000016A0u)] // 0.5 => 0.707
    [TestCase(0x00000984, 0x000018ACu)]
    [TestCase(0x00000DDF, 0x00001DCAu)]
    [TestCase(0x00000ECC, 0x00001EC4u)]
    [TestCase(0x00001000, 0x00002000u)]  // 1.0 => 1.0
    public void CircleSinIsCorrect(int argument, uint doubledExtepectedRepr)
    {
        var arg = Fixed.FromRepr(argument);
        var expectedRepr = doubledExtepectedRepr / 2;
        var expected = Fixed.FromRepr(expectedRepr);
        
        var res = FixedMath.DoubleRadiansSine(arg);
        
        Assert.AreEqual(expected, res, 0.0005);
    }
}