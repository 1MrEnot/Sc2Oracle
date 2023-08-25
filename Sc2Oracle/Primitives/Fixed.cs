namespace Sc2Oracle.Primitives;

// Has high float/double convertion errors and incorrect toString
public readonly struct Fixed : IEquatable<Fixed>
{
    public const int FixedPointFractionalBits = 12;
    private const int Multiplier = 1 << FixedPointFractionalBits;  // == 2^12 == 4096 
    
    private readonly int _repr;
    
    private Fixed(int repr) => _repr = repr;

    public static Fixed FromInnerRepr(int repr) => new(repr);
    public static Fixed FromInnerRepr(uint repr) => new((int)repr);
    public uint InnerRepr => (uint)_repr;
    
    public static Fixed FromValue(int value) => new(value * Multiplier);
    public static Fixed FromValue(float value) => new((int)Math.Round(value * Multiplier));
    public static Fixed FromValue(double value) => new((int)Math.Round(value * Multiplier));

    public static implicit operator Fixed(int value) => FromValue(value);
    public static implicit operator Fixed(float value) => FromValue(value);
    public static implicit operator Fixed(double value) => FromValue(value);

    public static implicit operator double(Fixed value) => (double)value._repr / Multiplier;
    
    public static Fixed Zero => new();
    public static Fixed One => new(Multiplier);
    
    public static Fixed operator +(Fixed value) => value;
    public static Fixed operator -(Fixed value) => new(-value._repr);
    
    public static Fixed operator ++(Fixed value) => new(value._repr + Multiplier);
    public static Fixed operator --(Fixed value) => new(value._repr - Multiplier);
    
    public static Fixed operator +(Fixed left, Fixed right) => new(left._repr + right._repr);
    public static Fixed operator -(Fixed left, Fixed right) => new(left._repr - right._repr);
    public static Fixed operator *(Fixed left, Fixed right) => new(left._repr * right._repr / Multiplier );
    public static Fixed operator /(Fixed left, Fixed right) => new(left._repr * Multiplier / right._repr );
    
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
