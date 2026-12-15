namespace System.Numerics;

public struct Vector3 : IEquatable<Vector3>, IFormattable
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8

	public static Vector3 One
	{
		 get { } //Length: 24
	}

	public static Vector3 UnitX
	{
		 get { } //Length: 16
	}

	public static Vector3 UnitY
	{
		 get { } //Length: 16
	}

	public static Vector3 UnitZ
	{
		 get { } //Length: 16
	}

	public static Vector3 Zero
	{
		 get { } //Length: 12
	}

	[Intrinsic]
	public Vector3(float value) { }

	[Intrinsic]
	public Vector3(float x, float y, float z) { }

	[Intrinsic]
	public static Vector3 Abs(Vector3 value) { }

	public static Vector3 Clamp(Vector3 value1, Vector3 min, Vector3 max) { }

	public static Vector3 Cross(Vector3 vector1, Vector3 vector2) { }

	public static float Distance(Vector3 value1, Vector3 value2) { }

	public static float DistanceSquared(Vector3 value1, Vector3 value2) { }

	[Intrinsic]
	public static float Dot(Vector3 vector1, Vector3 vector2) { }

	[Intrinsic]
	public override bool Equals(Vector3 other) { }

	public virtual bool Equals(object obj) { }

	public static Vector3 get_One() { }

	public static Vector3 get_UnitX() { }

	public static Vector3 get_UnitY() { }

	public static Vector3 get_UnitZ() { }

	public static Vector3 get_Zero() { }

	public virtual int GetHashCode() { }

	public float Length() { }

	public float LengthSquared() { }

	public static Vector3 Lerp(Vector3 value1, Vector3 value2, float amount) { }

	[Intrinsic]
	public static Vector3 Max(Vector3 value1, Vector3 value2) { }

	[Intrinsic]
	public static Vector3 Min(Vector3 value1, Vector3 value2) { }

	public static Vector3 Normalize(Vector3 value) { }

	[Intrinsic]
	public static Vector3 op_Addition(Vector3 left, Vector3 right) { }

	[Intrinsic]
	public static Vector3 op_Division(Vector3 left, Vector3 right) { }

	public static Vector3 op_Division(Vector3 value1, float value2) { }

	public static bool op_Inequality(Vector3 left, Vector3 right) { }

	[Intrinsic]
	public static Vector3 op_Multiply(Vector3 left, Vector3 right) { }

	[Intrinsic]
	public static Vector3 op_Multiply(Vector3 left, float right) { }

	[Intrinsic]
	public static Vector3 op_Multiply(float left, Vector3 right) { }

	[Intrinsic]
	public static Vector3 op_Subtraction(Vector3 left, Vector3 right) { }

	public static Vector3 op_UnaryNegation(Vector3 value) { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

	public virtual string ToString() { }

	public static Vector3 Transform(Vector3 value, Quaternion rotation) { }

}

