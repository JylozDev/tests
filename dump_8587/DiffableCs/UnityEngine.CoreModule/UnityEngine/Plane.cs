namespace UnityEngine;

[UsedByNativeCode]
public struct Plane : IEquatable<Plane>, IFormattable
{
	internal const int size = 16; //Field offset: 0x0
	private Vector3 m_Normal; //Field offset: 0x0
	private float m_Distance; //Field offset: 0xC

	public float distance
	{
		[IsReadOnly]
		 get { } //Length: 6
	}

	public Vector3 normal
	{
		[IsReadOnly]
		 get { } //Length: 18
	}

	public Plane(Vector3 inNormal, Vector3 inPoint) { }

	public Plane(Vector3 inNormal, float d) { }

	public Plane(Vector3 a, Vector3 b, Vector3 c) { }

	[IsReadOnly]
	public Vector3 ClosestPointOnPlane(Vector3 point) { }

	[IsReadOnly]
	public virtual bool Equals(object other) { }

	[IsReadOnly]
	public override bool Equals(Plane other) { }

	[IsReadOnly]
	public bool Equals(in Plane other) { }

	[IsReadOnly]
	public float get_distance() { }

	[IsReadOnly]
	public Vector3 get_normal() { }

	[IsReadOnly]
	public float GetDistanceToPoint(Vector3 point) { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	[IsReadOnly]
	public bool Raycast(Ray ray, out float enter) { }

	[IsReadOnly]
	public virtual string ToString() { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

