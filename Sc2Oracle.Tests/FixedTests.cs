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
        Assert.AreEqual(val, fix, 1 / (double)Fixed.FixedPointFractionalBits);
    }
}