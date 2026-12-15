namespace System.Numerics;

[Intrinsic]
public static class Vector
{

	public static bool IsHardwareAccelerated
	{
		[Intrinsic]
		 get { } //Length: 3
	}

	[CLSCompliant(False)]
	public static Vector<UInt64> AsVectorUInt64(Vector<T> value) { }

	public static Vector<T> BitwiseOr(Vector<T> left, Vector<T> right) { }

	public static T Dot(Vector<T> left, Vector<T> right) { }

	public static Vector<T> Equals(Vector<T> left, Vector<T> right) { }

	[Intrinsic]
	public static bool get_IsHardwareAccelerated() { }

	public static Vector<T> LessThan(Vector<T> left, Vector<T> right) { }

	public static Vector<T> Multiply(Vector<T> left, Vector<T> right) { }

	public static Vector<T> Xor(Vector<T> left, Vector<T> right) { }

}

