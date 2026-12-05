namespace Sc2Oracle.Primitives;

public interface IRegion
{
    Point RandomPoint(ISc2Random rnd);
    bool Contains(Point point);
    Boundaries Boundaries { get; }
}

public readonly record struct Boundaries(Fixed Xmin, Fixed Xmax, Fixed Ymin, Fixed Ymax);

public readonly record struct Point(Fixed X, Fixed Y)
{
    public Point Shifted(Fixed dx, Fixed dy) => new(X + dx, Y + dy);
}

public readonly record struct Circle(Point Center, Fixed Diameter) : IRegion
{
    public Fixed Radius => Diameter / 2;
    
    public Point RandomPoint(ISc2Random rnd) => RandomPointInGame(rnd);
    
    public bool Contains(Point point)
    {
        var dx = (double)(Center.X - point.X);
        var dy = (double)(Center.Y - point.Y);

        var distanceToCenter = Math.Sqrt(dx * dx + dy * dy);

        return distanceToCenter < Radius;
    }

    public Boundaries Boundaries => new(
        Center.X - Radius,
        Center.X + Radius,
        Center.Y - Radius,
        Center.Y + Radius
    );
    
    // close, but incorrect impl
    private Point RandomPointNaive(ISc2Random rnd)
    {
        var angleInDegrees = rnd.RandomAngle();
        var range = rnd.RandomFixed(Fixed.Zero, Radius);
        
        var angleInRadians = (float)angleInDegrees * MathF.PI / 180;
        var (sin, cos) = MathF.SinCos(angleInRadians);
        
        var dx = range * cos;
        var dy = range * sin;
        
        return Center.Shifted(dx, dy);
    }
    
    private Point RandomPointInGame(ISc2Random rnd)
    {
        var random8 = rnd.RandomFixed(Fixed.Zero, 8);
        var random1 = rnd.RandomFixed(Fixed.Zero, Fixed.One);
        
        var sine = FixedMath.DoubleRadiansSine(random1);
        var sineRad = sine * Radius;
        
        var dx = CalculateDelta(random8 + 2, sineRad);
        var dy = CalculateDelta(random8, sineRad);
        
        return Center.Shifted(dx, dy);
    }
    
    private static Fixed CalculateDelta(Fixed esiFixed, Fixed sinRad)
    {
        var esi = esiFixed.InnerRepr;
        esi <<= 17;
        
        var eax = CalculateDeltaInner(esi) >> 18;
        
        esi = (uint)((int)esi >> 31);
        eax ^= esi;
        eax -= esi;
        
        return sinRad * Fixed.FromRepr(eax);
    }
    
    private static uint CalculateDeltaInner(uint ecx)
    {
        var esi = (uint)((int)ecx >> 24) & 0x7F;
        
        var val0 = Arr1[esi * 2];
        var val1 = Arr1[esi * 2 + 1];
        var val3 = Arr1[esi * 2 + 3];

        ecx &= 0x00FFFFFF;
        ecx <<= 7;
        
        var mul1 = (uint)(Math.BigMul((int)val0, (int)ecx) >> 32);
        var arg = val3 + mul1 * 2 - val1 - val0;
        var mul2 = (uint)(Math.BigMul((int)arg, (int)ecx) >> 32);
        
        return val1 + 2 * mul2 + 8;
    }
    
    private static readonly uint[] Arr1 = {
        4294963328, 0, 4294955393, 26350943, 4294947465, 52686014, 4294939549, 78989348, 4294931650, 105245103,
        4294923773, 131437461, 4294915921, 157550647, 4294908101, 183568930, 4294900316, 209476638, 4294892572,
        235258165, 4294884872, 260897981, 4294877222, 286380642, 4294869627, 311690798, 4294862090, 336813204,
        4294854617, 361732725, 4294847211, 386434352, 4294839878, 410903206, 4294832622, 435124547, 4294825447,
        459083785, 4294818357, 482766489, 4294811357, 506158392, 4294804451, 529245403, 4294797643, 552013618,
        4294790937, 574449320, 4294784337, 596538995, 4294777848, 618269337, 4294771472, 639627257, 4294765215,
        660599890, 4294759079, 681174602, 4294753069, 701338999, 4294747188, 721080937, 4294741439, 740388522,
        4294735827, 759250124, 4294730354, 777654383, 4294725023, 795590212, 4294719839, 813046807, 4294714804,
        830013654, 4294709920, 846480531, 4294705192, 862437519, 4294700622, 877875008, 4294696212, 892783698,
        4294691966, 907154608, 4294687885, 920979082, 4294683973, 934248792, 4294680231, 946955747, 4294676662,
        959092290, 4294673269, 970651112, 4294670052, 981625250, 4294667015, 992008094, 4294664158, 1001793389,
        4294661484, 1010975241, 4294658994, 1019548120, 4294656690, 1027506861, 4294654573, 1034846670, 4294652645,
        1041563127, 4294650906, 1047652184, 4294649357, 1053110175, 4294648000, 1057933812, 4294646835, 1062120190,
        4294645864, 1065666785, 4294645086, 1068571463, 4294644502, 1070832474, 4294644113, 1072448454, 4294643918,
        1073418433, 4294643918, 1073741824, 4294644113, 1073418433, 4294644502, 1072448454, 4294645086, 1070832474,
        4294645864, 1068571463, 4294646835, 1065666785, 4294648000, 1062120190, 4294649357, 1057933812, 4294650906,
        1053110175, 4294652645, 1047652184, 4294654573, 1041563127, 4294656690, 1034846670, 4294658994, 1027506861,
        4294661484, 1019548120, 4294664158, 1010975241, 4294667015, 1001793389, 4294670052, 992008094, 4294673269,
        981625250, 4294676662, 970651112, 4294680231, 959092290, 4294683973, 946955747, 4294687885, 934248792,
        4294691966, 920979082, 4294696212, 907154608, 4294700622, 892783698, 4294705192, 877875008, 4294709920,
        862437519, 4294714804, 846480531, 4294719839, 830013654, 4294725023, 813046807, 4294730354, 795590212,
        4294735827, 777654383, 4294741439, 759250124, 4294747188, 740388522, 4294753069, 721080937, 4294759079,
        701338999, 4294765215, 681174602, 4294771472, 660599890, 4294777848, 639627257, 4294784337, 618269337,
        4294790937, 596538995, 4294797643, 574449320, 4294804451, 552013618, 4294811357, 529245403, 4294818357,
        506158392, 4294825447, 482766489, 4294832622, 459083785, 4294839878, 435124547, 4294847211, 410903206,
        4294854617, 386434352, 4294862090, 361732725, 4294869627, 336813204, 4294877222, 311690798, 4294884872,
        286380642, 4294892572, 260897981, 4294900316, 235258165, 4294908101, 209476638, 4294915921, 183568930,
        4294923773, 157550647, 4294931650, 131437461, 4294939549, 105245103, 4294947465, 78989348, 4294955393, 52686014,
        4294963328, 26350943, 3968, 0, 81
    };
}

public readonly record struct Rectangle(Point Center, Fixed Width, Fixed Height) : IRegion
{
    public Fixed HalfWidth => Width / 2;
    public Fixed HalfHeight => Height / 2;
    
    public Point RandomPoint(ISc2Random rnd)
    {
        var dx = rnd.RandomFixed(0, Width) - HalfWidth;
        var dy = rnd.RandomFixed(0, Height) - HalfHeight;
        
        return Center.Shifted(dx, dy);
    }
    
    public bool Contains(Point point)
    {
       return Center.X - HalfWidth < point.X && point.X < Center.X + HalfWidth && 
           Center.Y - HalfHeight < point.Y && point.Y < Center.Y + HalfHeight;
    }
    
    public Boundaries Boundaries => new (
        Center.X - HalfWidth,
        Center.X + HalfWidth,
        Center.Y - HalfHeight,
        Center.Y + HalfHeight
    );
}

public class ComplexRegion : IRegion
{
    private readonly IRegion[] _shapes;
    private readonly Boundaries _boundaries;

    private ComplexRegion(IRegion[] shapes)
    {
        _shapes = shapes;
        
        var boundaries = _shapes[0].Boundaries;
        for (int i = 1; i < _shapes.Length; i++)
        {
            var shape = _shapes[i];
            var (shapeXMin, shapeXmax, shapeYmin, shapeYmax) = shape.Boundaries;
            boundaries = new Boundaries(
                Fixed.Min(boundaries.Xmin, shapeXMin),
                Fixed.Max(boundaries.Xmax, shapeXmax),
                Fixed.Min(boundaries.Ymin, shapeYmin),
                Fixed.Max(boundaries.Ymax, shapeYmax)
            );
        }

        _boundaries = boundaries;
    }
    
    public static ComplexRegion FromShapes(params IRegion[] shapes) => FromShapes(shapes.AsEnumerable());
    
    public static ComplexRegion FromShapes(IEnumerable<IRegion> shapes)
    {
        var shapesArray = shapes.ToArray();
        if (shapesArray.Length == 0)
            throw new ArgumentOutOfRangeException(nameof(shapes), "At least one shape must be provided.");
        
        return new ComplexRegion(shapesArray);
    }
    
    public Point RandomPoint(ISc2Random rnd)
    {
        var (xmin, xmax, ymin, ymax) = Boundaries;
        
        while (true)
        {
            var x = rnd.RandomFixed(xmin, xmax);
            var y = rnd.RandomFixed(ymin, ymax);
            var point = new Point(x, y);
            if (Contains(point))
                return point;
        }
    }

    public bool Contains(Point point)
    {
        foreach (var shape in _shapes)
        {
            if (shape.Contains(point))
                return true;
        }
        
        return false;
    }

    public Boundaries Boundaries
    {
        get
        {
            if (_shapes is not { Length: > 0 })
                return new Boundaries();
            
            var res = _shapes[0].Boundaries;

            for (int i = 1; i < _shapes.Length; i++)
            {
                var shape = _shapes[i];
                var (shapeXMin, shapeXmax, shapeYmin, shapeYmax) = shape.Boundaries;
                res = new Boundaries(
                    Fixed.Min(res.Xmin, shapeXMin),
                    Fixed.Max(res.Xmax, shapeXmax),
                    Fixed.Min(res.Ymin, shapeYmin),
                    Fixed.Max(res.Ymax, shapeYmax)
                );
            }
            
            return res;
        }
    }
}
