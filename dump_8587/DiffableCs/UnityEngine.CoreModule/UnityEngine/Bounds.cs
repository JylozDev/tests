namespace UnityEngine;

[NativeClass("AABB")]
[NativeHeader("Runtime/Geometry/Ray.h")]
[NativeHeader("Runtime/Geometry/Intersection.h")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[NativeHeader("Runtime/Geometry/AABB.h")]
[NativeType(Header = "Runtime/Geometry/AABB.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct Bounds : IEquatable<Bounds>, IFormattable
{
	private Vector3 m_Center; //Field offset: 0x0
	[NativeName("m_Extent")]
	private Vector3 m_Extents; //Field offset: 0xC

	public Vector3 center
	{
		[IsReadOnly]
		 get { } //Length: 18
		 set { } //Length: 9314
	}

	public Vector3 extents
	{
		[IsReadOnly]
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 max
	{
		[IsReadOnly]
		 get { } //Length: 47
		 set { } //Length: 118
	}

	public Vector3 min
	{
		[IsReadOnly]
		 get { } //Length: 47
		 set { } //Length: 112
	}

	public Vector3 size
	{
		[IsReadOnly]
		 get { } //Length: 45
		 set { } //Length: 50
	}

	public Bounds(Vector3 center, Vector3 size) { }

	[IsReadOnly]
	public Vector3 ClosestPoint(Vector3 point) { }

	[IsReadOnly]
	public bool Contains(Vector3 point) { }

	public void Encapsulate(Vector3 point) { }

	public void Encapsulate(Bounds bounds) { }

	public void Encapsulate(in Vector3 point) { }

	[IsReadOnly]
	public virtual bool Equals(object other) { }

	[IsReadOnly]
	public override bool Equals(Bounds other) { }

	[IsReadOnly]
	public bool Equals(in Bounds other) { }

	public void Expand(float amount) { }

	[IsReadOnly]
	public Vector3 get_center() { }

	[IsReadOnly]
	public Vector3 get_extents() { }

	[IsReadOnly]
	public Vector3 get_max() { }

	[IsReadOnly]
	public Vector3 get_min() { }

	[IsReadOnly]
	public Vector3 get_size() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	[FreeFunction("BoundsScripting::ClosestPoint", HasExplicitThis = True, IsThreadSafe = True)]
	[IsReadOnly]
	private Vector3 Internal_ClosestPoint(in Vector3 point) { }

	private static void Internal_ClosestPoint_Injected(ref Bounds _unity_self, in Vector3 point, out Vector3 ret) { }

	[IsReadOnly]
	[NativeMethod("IsInside", IsThreadSafe = True)]
	private bool Internal_Contains(in Vector3 point) { }

	[FreeFunction("BoundsScripting::SqrDistance", HasExplicitThis = True, IsThreadSafe = True)]
	[IsReadOnly]
	private float Internal_SqrDistance(in Vector3 point) { }

	[IsReadOnly]
	public bool IntersectRay(Ray ray) { }

	[FreeFunction("IntersectRayAABB", IsThreadSafe = True)]
	private static bool IntersectRayAABB(in Ray ray, in Bounds bounds, out float dist) { }

	[IsReadOnly]
	public bool Intersects(Bounds bounds) { }

	public static bool op_Equality(Bounds lhs, Bounds rhs) { }

	public static bool op_Inequality(Bounds lhs, Bounds rhs) { }

	public void set_center(Vector3 value) { }

	public void set_extents(Vector3 value) { }

	public void set_max(Vector3 value) { }

	public void set_min(Vector3 value) { }

	public void set_size(Vector3 value) { }

	public void SetMinMax(in Vector3 min, in Vector3 max) { }

	public void SetMinMax(Vector3 min, Vector3 max) { }

	[IsReadOnly]
	public float SqrDistance(Vector3 point) { }

	[IsReadOnly]
	public virtual string ToString() { }

	[IsReadOnly]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

