namespace Tripolygon.UModelerX.Runtime;

public struct Vector2Long
{
	internal class Vector2LongComparer : IEqualityComparer<Vector2Long>
	{

		public Vector2LongComparer() { }

		public override bool Equals(Vector2Long a, Vector2Long b) { }

		public override int GetHashCode(Vector2Long edgeKey) { }

	}

	internal static Vector2Long zero; //Field offset: 0x0
	public const double VectorLongPrecision = 10000; //Field offset: 0x0
	public long x; //Field offset: 0x0
	public long y; //Field offset: 0x8

	private static Vector2Long() { }

	public Vector2Long(Vector2 vector) { }

	public Vector2Long(Point64 vector) { }

	public Vector2Long(long x, long y) { }

	public Vector2Long(double x, double y) { }

	internal static float Distance(Vector2Long min, Vector2Long max) { }

	public static Vector2Long op_Addition(Vector2Long a, Vector2Long b) { }

	public static Vector2Long op_Implicit(Vector2 v) { }

	public static Vector2 op_Implicit(Vector2Long v) { }

	public static double op_Multiply(Vector2Long a, Vector2Long b) { }

	public static Vector2Long op_Multiply(Vector2Long a, double b) { }

	public static Vector2Long op_Subtraction(Vector2Long a, Vector2Long b) { }

}

