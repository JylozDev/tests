namespace System.Numerics;

public struct Quaternion : IEquatable<Quaternion>
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8
	public float W; //Field offset: 0xC

	public static Quaternion Identity
	{
		 get { } //Length: 19
	}

	public bool IsIdentity
	{
		 get { } //Length: 60
	}

	public Quaternion(float x, float y, float z, float w) { }

	public static Quaternion Conjugate(Quaternion value) { }

	public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle) { }

	public static Quaternion CreateFromRotationMatrix(Matrix4x4 matrix) { }

	public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(Quaternion other) { }

	public static Quaternion get_Identity() { }

	public bool get_IsIdentity() { }

	public virtual int GetHashCode() { }

	public static Quaternion Inverse(Quaternion value) { }

	public float Length() { }

	public float LengthSquared() { }

	public static Quaternion Lerp(Quaternion quaternion1, Quaternion quaternion2, float amount) { }

	public static Quaternion Multiply(Quaternion value1, Quaternion value2) { }

	public static Quaternion Normalize(Quaternion value) { }

	public static bool op_Inequality(Quaternion value1, Quaternion value2) { }

	public static Quaternion op_Multiply(Quaternion value1, Quaternion value2) { }

	public static Quaternion Slerp(Quaternion quaternion1, Quaternion quaternion2, float amount) { }

	public virtual string ToString() { }

}

