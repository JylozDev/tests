namespace System.Numerics;

public struct Vector2 : IEquatable<Vector2>, IFormattable
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4

	public static Vector2 UnitX
	{
		 get { } //Length: 20
	}

	public static Vector2 UnitY
	{
		 get { } //Length: 20
	}

	public static Vector2 Zero
	{
		 get { } //Length: 8
	}

	[Intrinsic]
	public Vector2(float x, float y) { }

	[Intrinsic]
	public Vector2(float value) { }

	[Intrinsic]
	public static float Dot(Vector2 value1, Vector2 value2) { }

	public virtual bool Equals(object obj) { }

	[Intrinsic]
	public override bool Equals(Vector2 other) { }

	public static Vector2 get_UnitX() { }

	public static Vector2 get_UnitY() { }

	public static Vector2 get_Zero() { }

	public virtual int GetHashCode() { }

	public float Length() { }

	public float LengthSquared() { }

	public static Vector2 Normalize(Vector2 value) { }

	[Intrinsic]
	public static Vector2 op_Addition(Vector2 left, Vector2 right) { }

	[Intrinsic]
	public static Vector2 op_Division(Vector2 left, Vector2 right) { }

	public static Vector2 op_Division(Vector2 value1, float value2) { }

	public static bool op_Equality(Vector2 left, Vector2 right) { }

	public static bool op_Inequality(Vector2 left, Vector2 right) { }

	[Intrinsic]
	public static Vector2 op_Multiply(Vector2 left, Vector2 right) { }

	[Intrinsic]
	public static Vector2 op_Multiply(Vector2 left, float right) { }

	[Intrinsic]
	public static Vector2 op_Subtraction(Vector2 left, Vector2 right) { }

	public static Vector2 op_UnaryNegation(Vector2 value) { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

	public virtual string ToString() { }

}

