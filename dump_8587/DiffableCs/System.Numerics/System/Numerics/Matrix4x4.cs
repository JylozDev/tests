namespace System.Numerics;

public struct Matrix4x4 : IEquatable<Matrix4x4>
{
	private static readonly Matrix4x4 _identity; //Field offset: 0x0
	public float M11; //Field offset: 0x0
	public float M12; //Field offset: 0x4
	public float M13; //Field offset: 0x8
	public float M14; //Field offset: 0xC
	public float M21; //Field offset: 0x10
	public float M22; //Field offset: 0x14
	public float M23; //Field offset: 0x18
	public float M24; //Field offset: 0x1C
	public float M31; //Field offset: 0x20
	public float M32; //Field offset: 0x24
	public float M33; //Field offset: 0x28
	public float M34; //Field offset: 0x2C
	public float M41; //Field offset: 0x30
	public float M42; //Field offset: 0x34
	public float M43; //Field offset: 0x38
	public float M44; //Field offset: 0x3C

	private static Matrix4x4() { }

	public Matrix4x4(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44) { }

	public static Matrix4x4 CreateFromQuaternion(Quaternion quaternion) { }

	public override bool Equals(Matrix4x4 other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

