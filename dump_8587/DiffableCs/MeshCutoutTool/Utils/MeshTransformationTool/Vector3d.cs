namespace Utils.MeshTransformationTool;

[DefaultMember("Item")]
public struct Vector3d : IEquatable<Vector3d>
{
	public static readonly Vector3d zero; //Field offset: 0x0
	public const double Epsilon = 4,94065645841247E-324; //Field offset: 0x0
	public double x; //Field offset: 0x0
	public double y; //Field offset: 0x8
	public double z; //Field offset: 0x10

	public double Item
	{
		 get { } //Length: 157
		 set { } //Length: 157
	}

	public double Magnitude
	{
		 get { } //Length: 214
	}

	public double MagnitudeSqr
	{
		 get { } //Length: 35
	}

	public Vector3d Normalized
	{
		 get { } //Length: 104
	}

	private static Vector3d() { }

	public Vector3d(double value) { }

	public Vector3d(double x, double y, double z) { }

	public Vector3d(Vector3 vector) { }

	public static double Angle(ref Vector3d from, ref Vector3d to) { }

	public void Clamp(double min, double max) { }

	public static void Cross(ref Vector3d lhs, ref Vector3d rhs, out Vector3d result) { }

	public static double Dot(ref Vector3d lhs, ref Vector3d rhs) { }

	public override bool Equals(Vector3d other) { }

	public virtual bool Equals(object obj) { }

	public double get_Item(int index) { }

	public double get_Magnitude() { }

	public double get_MagnitudeSqr() { }

	public Vector3d get_Normalized() { }

	public virtual int GetHashCode() { }

	public static void Lerp(ref Vector3d a, ref Vector3d b, double t, out Vector3d result) { }

	public static void Normalize(ref Vector3d value, out Vector3d result) { }

	public void Normalize() { }

	public static Vector3d op_Addition(Vector3d a, Vector3d b) { }

	public static Vector3d op_Division(Vector3d a, double d) { }

	public static bool op_Equality(Vector3d lhs, Vector3d rhs) { }

	public static Vector3 op_Explicit(Vector3d v) { }

	public static Vector3d op_Implicit(Vector3 v) { }

	public static bool op_Inequality(Vector3d lhs, Vector3d rhs) { }

	public static Vector3d op_Multiply(double d, Vector3d a) { }

	public static Vector3d op_Multiply(Vector3d a, double d) { }

	public static Vector3d op_Subtraction(Vector3d a, Vector3d b) { }

	public static Vector3d op_UnaryNegation(Vector3d a) { }

	public void Scale(ref Vector3d scale) { }

	public static void Scale(ref Vector3d a, ref Vector3d b, out Vector3d result) { }

	public void Set(double x, double y, double z) { }

	public void set_Item(int index, double value) { }

	public virtual string ToString() { }

	public string ToString(string format) { }

	public Vector3 ToVector3() { }

}

