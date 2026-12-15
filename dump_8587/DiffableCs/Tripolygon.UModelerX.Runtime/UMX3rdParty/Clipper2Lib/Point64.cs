namespace UMX3rdParty.Clipper2Lib;

public struct Point64
{
	public long X; //Field offset: 0x0
	public long Y; //Field offset: 0x8
	public int vertexIndex; //Field offset: 0x10

	public Point64(Point64 pt) { }

	public Point64(long x, long y, int vertexIndex = -1, int loopIndex = -1) { }

	public Point64(double x, double y, int vertexIndex = -1, int loopIndex = -1) { }

	public Point64(PointD pt) { }

	public Point64(Point64 pt, double scale) { }

	public Point64(PointD pt, double scale) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Point64 op_Addition(Point64 lhs, Point64 rhs) { }

	public static bool op_Equality(Point64 lhs, Point64 rhs) { }

	public static bool op_Inequality(Point64 lhs, Point64 rhs) { }

	public static Point64 op_Subtraction(Point64 lhs, Point64 rhs) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

