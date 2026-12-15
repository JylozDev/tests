namespace Tripolygon.UModelerX.Runtime;

public struct Vector2d
{
	public static Vector2d zero; //Field offset: 0x0
	public double x; //Field offset: 0x0
	public double y; //Field offset: 0x8

	public double absSize
	{
		 get { } //Length: 101
	}

	public double magnitude
	{
		 get { } //Length: 154
	}

	public Vector2d normalized
	{
		 get { } //Length: 233
	}

	public double sqrMagnitude
	{
		 get { } //Length: 113
	}

	private static Vector2d() { }

	public Vector2d(Vector3 vector) { }

	public Vector2d(double x, double y) { }

	public static double Dot(Vector2d a, Vector2d b) { }

	public double get_absSize() { }

	public double get_magnitude() { }

	public Vector2d get_normalized() { }

	public double get_sqrMagnitude() { }

	public static Vector2d op_Addition(Vector2d a, Vector2d b) { }

	public static Vector2d op_Division(Vector2d a, double b) { }

	public static Vector2 op_Implicit(Vector2d a) { }

	public static Vector3d op_Implicit(Vector2d a) { }

	public static double op_Multiply(Vector2d a, Vector2d b) { }

	public static Vector2d op_Multiply(Vector2d a, double b) { }

	public static Vector2d op_Multiply(double b, Vector2d a) { }

	public static Vector2d op_Subtraction(Vector2d a, Vector2d b) { }

}

