namespace Utils.Geometry;

public struct OrientedBoundingBoxData : IEquatable<OrientedBoundingBoxData>
{
	public float3 Position; //Field offset: 0x0
	public quaternion Rotation; //Field offset: 0xC
	public float3 Scale; //Field offset: 0x1C

	public OrientedBoundingBoxData(Bounds bounds) { }

	public OrientedBoundingBoxData(Vector3 position, Quaternion rotation, Vector3 size) { }

	public OrientedBoundingBoxData(Transform transform) { }

	public OrientedBoundingBoxData(Transform transform, Bounds meshBounds) { }

	public OrientedBoundingBoxData(Transform transform, BoxCollider boxCollider) { }

	[IsReadOnly]
	public float4x4 CalculateTRS() { }

	public override bool Equals(OrientedBoundingBoxData other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(OrientedBoundingBoxData a, OrientedBoundingBoxData b) { }

	public static bool op_Inequality(OrientedBoundingBoxData a, OrientedBoundingBoxData b) { }

}

