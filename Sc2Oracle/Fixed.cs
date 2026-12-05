namespace Sc2Oracle;

/// <summary>
/// SC2 fixed type.
/// Q19.12 in <see href="https://en.wikipedia.org/wiki/Q_(number_format)">Q notation</see> + 1 sign bit.
/// </summary>
public readonly struct Fixed : IEquatable<Fixed>, IComparable<Fixed>
{
    public const int FixedPointFractionalBits = 12;
    private const int Multiplier = 1 << FixedPointFractionalBits;  // == 2^12 == 4096 
    
    private readonly int _repr;
    
    private Fixed(int repr) => _repr = repr;

    public static Fixed FromRepr(int repr) => new(repr);
    public static Fixed FromRepr(uint repr) => new((int)repr);
    public uint InnerRepr => (uint)_repr;
    
    public static Fixed Max(Fixed a, Fixed b) => a > b ? a : b;
    public static Fixed Min(Fixed a, Fixed b) => a > b ? b : a;
    
    public static Fixed FromValue(int value) => new(value * Multiplier);
    public static Fixed FromValue(float value) => new((int)Math.Round(value * Multiplier));
    public static Fixed FromValue(double value) => new((int)Math.Round(value * Multiplier));

    public static implicit operator Fixed(int value) => FromValue(value);
    public static implicit operator Fixed(float value) => FromValue(value);
    public static implicit operator Fixed(double value) => FromValue(value);

    public static implicit operator float(Fixed value) => (float)value._repr / Multiplier;
    public static implicit operator double(Fixed value) => (double)value._repr / Multiplier;
    
    public static Fixed Zero => new();
    public static Fixed One => new(Multiplier);
    
    public static Fixed operator +(Fixed value) => value;
    public static Fixed operator -(Fixed value) => new(-value._repr);
    
    public static Fixed operator ++(Fixed value) => new(value._repr + Multiplier);
    public static Fixed operator --(Fixed value) => new(value._repr - Multiplier);
    
    public static Fixed operator +(Fixed left, Fixed right) => new(left._repr + right._repr);
    public static Fixed operator -(Fixed left, Fixed right) => new(left._repr - right._repr);

    public static Fixed operator *(Fixed left, Fixed right)
    {
        var leftRepr = (ulong)left._repr;
        var res = leftRepr * (ulong)right._repr / Multiplier;
        
        return new((int)res);
    }
    
    public static Fixed operator /(Fixed left, Fixed right) => new(left._repr * Multiplier / right._repr);
    
    public bool Equals(Fixed other) => _repr == other._repr;

    public static bool operator ==(Fixed left, Fixed right) => left.Equals(right);

    public static bool operator !=(Fixed left, Fixed right) => !left.Equals(right);

    public int CompareTo(Fixed other)
    {
        return _repr.CompareTo(other._repr);
    }
    
    public override bool Equals(object? obj) => obj is Fixed other && Equals(other);

    public override int GetHashCode() => _repr;
    
    /// <remarks>
    /// Differs from the original one, but close enough for tests.
    /// In the real game ToString sometimes hides part of the fractional part: the number of
    /// visible fractional bits depends on the value itself, so the bigger the integer part,
    /// the coarser the fractional step that still makes it to the output.
    /// <code>
    /// integer part    visible fractional step
    /// 2^0  - 2^9      2^-12
    /// 2^10 - 2^12     2^-11
    /// 2^13            2^-10
    /// 2^14            2^-9
    /// 2^15            2^-8
    /// 2^16            2^-7
    /// 2^17            2^-6
    /// 2^18            2^-5
    /// </code>
    /// </remarks>
    public override string ToString()
    {
        return ((double)this).ToString();
    }
}

public static class FixedMath
{
    public static Fixed Sqrt(Fixed value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 0);

        var repr = SqrtInner(value.InnerRepr);
        return Fixed.FromRepr(repr);
    }
    
    private static uint SqrtInner(uint repr)
    {
        uint threshold = 0x1000;
        uint result = 0;

        uint resultStep = 0x2000;
        uint thresholdStep = 0x800;
        
        for (var i = 0; i < 13; i++)
        {
            if (repr >= threshold)
            {
                repr -= threshold;
                result += resultStep;
            }

            threshold = result + thresholdStep;
            repr += repr;

            resultStep >>= 1;
            thresholdStep >>= 1;
        }

        if (repr >= threshold)
            result += 2;
        result >>= 1;
        
        return result;
    }
}

