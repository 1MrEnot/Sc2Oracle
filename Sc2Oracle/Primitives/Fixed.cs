using System.Diagnostics;

namespace Sc2Oracle.Primitives;

// Has slightly incorrect toString
public readonly struct Fixed : IEquatable<Fixed>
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

    public override bool Equals(object? obj) => obj is Fixed other && Equals(other);

    public override int GetHashCode() => _repr;
    
    // differs from original one, but still quite close
    public override string ToString()
    {
        return ((double)this).ToString();
    }
}

public static class FixedMath
{
    /// <summary>
    /// Calculate sin 
    /// </summary>
    /// <remarks>
    /// In-game sin implementation has high error, and we must have it too  
    /// </remarks>
    /// <param name="radians2">Value from 0 to 1.
    /// Zero represents angle of 0 rad, one represents angle of 2 radians</param>
    /// <returns>Sin of provided angle</returns>
    public static Fixed DoubleRadiansSin(Fixed radians2)
    {
        Debug.Assert(0 <= radians2 && radians2 <= 1, "Radians2 must be in [0; 1] range");

        var resRepr = InenrSin(radians2.InnerRepr);
        return Fixed.FromRepr(resRepr);
    }
    
    private static uint InenrSin(uint ecx)
    {
        uint edx = 0x1000;
        uint eax = 0;

        uint eaxAdd = 0x2000;
        uint edxAdd = 0x800;
        
        for (int i = 0; i < 13; i++)
        {
            if (ecx >= edx)
            {
                ecx -= edx;
                eax += eaxAdd;
            }

            edx = eax + edxAdd;
            ecx += ecx;

            eaxAdd >>= 1;
            edxAdd >>= 1;
        }

        if (ecx >= edx)
            eax += 2;
        eax >>= 1;
        
        return eax;
    }
}

