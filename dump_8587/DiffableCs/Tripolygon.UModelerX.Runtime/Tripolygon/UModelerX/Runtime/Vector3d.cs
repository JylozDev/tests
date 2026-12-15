namespace Tripolygon.UModelerX.Runtime;

public struct Vector3d : IEquatable<Vector3d>
{
	public static readonly Vector3d zero; //Field offset: 0x0
	public static readonly Vector3d one; //Field offset: 0x18
	public static readonly Vector3d up; //Field offset: 0x30
	public static readonly Vector3d down; //Field offset: 0x48
	public static readonly Vector3d left; //Field offset: 0x60
	public static readonly Vector3d right; //Field offset: 0x78
	public static readonly Vector3d forward; //Field offset: 0x90
	public static readonly Vector3d back; //Field offset: 0xA8
	public double x; //Field offset: 0x0
	public double y; //Field offset: 0x8
	public double z; //Field offset: 0x10

	public double absSize
	{
		 get { } //Length: 113
	}

	public double magnitude
	{
		 get { } //Length: 154
	}

	public Vector3d normalized
	{
		 get { } //Length: 242
	}

	public double sqrMagnitude
	{
		 get { } //Length: 146
	}

	private static Vector3d() { }

	public Vector3d(Vector3 vector) { }

	public Vector3d(double x, double y, double z) { }

	public static Vector3d Cross(Vector3d a, Vector3d b) { }

	internal static double Distance(Vector3d v, Vector3d p) { }

	public static double Dot(Vector3d a, Vector3d b) { }

	public virtual bool Equals(object obj) { }

	public double get_absSize() { }

	public double get_magnitude() { }

	public Vector3d get_normalized() { }

	public double get_sqrMagnitude() { }

	public virtual int GetHashCode() { }

	internal static Vector3d Lerp(Vector3d a, Vector3d b, double t) { }

	public static Vector3d op_Addition(Vector3d a, Vector3d b) { }

	public static Vector3d op_Division(Vector3d a, double b) { }

	public static bool op_Equality(Vector3d a, Vector3d b) { }

	public static Vector3 op_Implicit(Vector3d a) { }

	public static Vector2d op_Implicit(Vector3d a) { }

	public static bool op_Inequality(Vector3d a, Vector3d b) { }

	public static Vector3d op_Multiply(double b, Vector3d a) { }

	public static double op_Multiply(Vector3d a, Vector3d b) { }

	public static Vector3d op_Multiply(Vector3d a, double b) { }

	public static Vector3d op_Subtraction(Vector3d a, Vector3d b) { }

	public static Vector3d Project(Vector3d vector, Vector3d onNormal) { }

	private override bool System.IEquatable<Tripolygon.UModelerX.Runtime.Vector3d>.Equals(Vector3d other) { }

}

