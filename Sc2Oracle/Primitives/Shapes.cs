namespace Sc2Oracle.Primitives;

public interface IShape
{
    Point RandomPoint(ISc2Random rnd);
}

public readonly record struct Point(Fixed X, Fixed Y)
{
    public Point Shifted(Fixed dx, Fixed dy) => new(X + dx, Y + dy);
}


public record struct Circle(Point Ceneter, Fixed Radius) : IShape
{
    // not really correct
    public Point RandomPoint(ISc2Random rnd)
    {
        var angleInDegrees = rnd.Random(Fixed.Zero, 8);
        var radius = rnd.Random(Fixed.Zero, Fixed.One) * Radius;
        
        var angleInRadians = (double)angleInDegrees * Math.PI / 4;
        var (sin, cos) = Math.SinCos(angleInRadians);
        
        var dx = radius * cos;
        var dy = radius * sin;
        
        return Ceneter.Shifted(dx, dy);
    }
}

public record struct Rectangle(Point Center, Fixed Width, Fixed Height) : IShape
{
    public Point RandomPoint(ISc2Random rnd)
    {
        var dx = rnd.Random(0, Width) - Width / 2;
        var dy = rnd.Random(0, Height) - Height / 2;
        
        return Center.Shifted(dx, dy);
    }
}

public record struct ComplexShape(params IShape[] Shapes) : IShape
{
    public Point RandomPoint(ISc2Random rnd)
    {
        // todo: implement RandomPoint
        throw new NotImplementedException();
    }
}
