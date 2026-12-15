namespace System.Numerics;

public struct Vector4 : IEquatable<Vector4>, IFormattable
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8
	public float W; //Field offset: 0xC

	[Intrinsic]
	public Vector4(float value) { }

	[Intrinsic]
	public Vector4(float x, float y, float z, float w) { }

	[Intrinsic]
	public static Vector4 Abs(Vector4 value) { }

	public static float DistanceSquared(Vector4 value1, Vector4 value2) { }

	[Intrinsic]
	public static float Dot(Vector4 vector1, Vector4 vector2) { }

	public virtual bool Equals(object obj) { }

	[Intrinsic]
	public override bool Equals(Vector4 other) { }

	public virtual int GetHashCode() { }

	public float LengthSquared() { }

	[Intrinsic]
	public static Vector4 Max(Vector4 value1, Vector4 value2) { }

	[Intrinsic]
	public static Vector4 op_Multiply(Vector4 left, Vector4 right) { }

	[Intrinsic]
	public static Vector4 op_Multiply(Vector4 left, float right) { }

	[Intrinsic]
	public static Vector4 op_Subtraction(Vector4 left, Vector4 right) { }

	public virtual string ToString() { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

}

