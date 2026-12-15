namespace UMX3rdParty.Clipper2Lib;

public struct PointD
{
	public double x; //Field offset: 0x0
	public double y; //Field offset: 0x8
	public int vertexIndex; //Field offset: 0x10

	public PointD(PointD pt) { }

	public PointD(Point64 pt) { }

	public PointD(PointD pt, double scale) { }

	public PointD(Point64 pt, double scale) { }

	public PointD(long x, long y) { }

	public PointD(double x, double y, int index = -1) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public void Negate() { }

	public static bool op_Equality(PointD lhs, PointD rhs) { }

	public static bool op_Inequality(PointD lhs, PointD rhs) { }

	[IsReadOnly]
	[NullableContext(1)]
	public string ToString(int precision = 2) { }

}

