namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeClass("Vector2f")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct Vector2 : IEquatable<Vector2>, IFormattable
{
	private static readonly Vector2 zeroVector; //Field offset: 0x0
	public const float kEpsilon = 1E-05; //Field offset: 0x0
	public const float kEpsilonNormalSqrt = 1E-15; //Field offset: 0x0
	private static readonly Vector2 oneVector; //Field offset: 0x8
	private static readonly Vector2 upVector; //Field offset: 0x10
	private static readonly Vector2 downVector; //Field offset: 0x18
	private static readonly Vector2 leftVector; //Field offset: 0x20
	private static readonly Vector2 rightVector; //Field offset: 0x28
	private static readonly Vector2 positiveInfinityVector; //Field offset: 0x30
	private static readonly Vector2 negativeInfinityVector; //Field offset: 0x38
	public float x; //Field offset: 0x0
	public float y; //Field offset: 0x4

	public static Vector2 down
	{
		 get { } //Length: 69
	}

	public float Item
	{
		[IsReadOnly]
		 get { } //Length: 114
		 set { } //Length: 114
	}

	public static Vector2 left
	{
		 get { } //Length: 69
	}

	public float magnitude
	{
		[IsReadOnly]
		 get { } //Length: 175
	}

	public static Vector2 negativeInfinity
	{
		 get { } //Length: 69
	}

	public Vector2 normalized
	{
		[IsReadOnly]
		 get { } //Length: 7
	}

	public static Vector2 one
	{
		 get { } //Length: 69
	}

	public static Vector2 positiveInfinity
	{
		 get { } //Length: 69
	}

	public static Vector2 right
	{
		 get { } //Length: 69
	}

	public float sqrMagnitude
	{
		[IsReadOnly]
		 get { } //Length: 22
	}

	public static Vector2 up
	{
		 get { } //Length: 69
	}

	public static Vector2 zero
	{
		 get { } //Length: 68
	}

	private static Vector2() { }

	public Vector2(float x, float y) { }

	public static float Angle(in Vector2 from, in Vector2 to) { }

	public static float Angle(Vector2 from, Vector2 to) { }

	public static Vector2 ClampMagnitude(Vector2 vector, float maxLength) { }

	public static float Distance(Vector2 a, Vector2 b) { }

	public static float Dot(in Vector2 lhs, in Vector2 rhs) { }

	public static float Dot(Vector2 lhs, Vector2 rhs) { }

	[IsReadOnly]
	public bool Equals(in Vector2 other) { }

	[IsReadOnly]
	public override bool Equals(Vector2 other) { }

	[IsReadOnly]
	public virtual bool Equals(object other) { }

	public static Vector2 get_down() { }

	[IsReadOnly]
	public float get_Item(int index) { }

	public static Vector2 get_left() { }

	[IsReadOnly]
	public float get_magnitude() { }

	public static Vector2 get_negativeInfinity() { }

	[IsReadOnly]
	public Vector2 get_normalized() { }

	public static Vector2 get_one() { }

	public static Vector2 get_positiveInfinity() { }

	public static Vector2 get_right() { }

	[IsReadOnly]
	public float get_sqrMagnitude() { }

	public static Vector2 get_up() { }

	public static Vector2 get_zero() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { }

	public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t) { }

	public static Vector2 Max(Vector2 lhs, Vector2 rhs) { }

	public static Vector2 Min(Vector2 lhs, Vector2 rhs) { }

	public static Vector2 Normalize(in Vector2 value) { }

	public void Normalize() { }

	public static Vector2 op_Addition(Vector2 a, Vector2 b) { }

	public static Vector2 op_Division(Vector2 a, Vector2 b) { }

	public static Vector2 op_Division(Vector2 a, float d) { }

	public static bool op_Equality(Vector2 lhs, Vector2 rhs) { }

	public static Vector3 op_Implicit(Vector2 v) { }

	public static Vector2 op_Implicit(Vector3 v) { }

	public static bool op_Inequality(Vector2 lhs, Vector2 rhs) { }

	public static Vector2 op_Multiply(Vector2 a, Vector2 b) { }

	public static Vector2 op_Multiply(Vector2 a, float d) { }

	public static Vector2 op_Multiply(float d, Vector2 a) { }

	public static Vector2 op_Subtraction(Vector2 a, Vector2 b) { }

	public static Vector2 op_UnaryNegation(Vector2 a) { }

	public static Vector2 Perpendicular(Vector2 inDirection) { }

	public static Vector2 Scale(Vector2 a, Vector2 b) { }

	public void set_Item(int index, float value) { }

	public static float SignedAngle(Vector2 from, Vector2 to) { }

	public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { }

	[ExcludeFromDocs]
	public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime) { }

	public static Vector2 SmoothDamp(in Vector2 current, in Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { }

	public static float SqrMagnitude(Vector2 a) { }

	[IsReadOnly]
	public virtual string ToString() { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

