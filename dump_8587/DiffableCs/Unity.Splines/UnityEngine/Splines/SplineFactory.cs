namespace UnityEngine.Splines;

public static class SplineFactory
{

	public static Spline CreateCatmullRom(IList<float3> positions, bool closed = false) { }

	internal static Spline CreateCatmullRom(IList<float3> positions, IList<quaternion> rotations, bool closed = false) { }

	public static Spline CreateCircle(float radius) { }

	public static Spline CreateHelix(float radius, float height, int revolutions) { }

	public static Spline CreateLinear(IList<float3> positions, bool closed = false) { }

	public static Spline CreateLinear(IList<float3> positions, IList<quaternion> rotations, bool closed = false) { }

	public static Spline CreatePolygon(float edgeSize, int sides) { }

	public static Spline CreateRoundedCornerSquare(float size, float cornerRadius) { }

	public static Spline CreateRoundedSquare(float radius, float rounding) { }

	public static Spline CreateSquare(float size) { }

	public static Spline CreateStarPolygon(float edgeSize, int corners, float concavity) { }

}

