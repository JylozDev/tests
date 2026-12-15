namespace Utils.SoftwareOcclusionCulling.Data;

[IsReadOnly]
public struct OcclusionObject
{
	private readonly quaternion _rotation; //Field offset: 0x0
	private readonly float3 _scale; //Field offset: 0x10
	private readonly float3 _boundsSize; //Field offset: 0x1C
	public readonly float3 Position; //Field offset: 0x28

	public OcclusionObject(Transform transform) { }

	public OcclusionObject(Transform transform, Vector3 boundsSize) { }

	public OcclusionObject(OrientedBoundingBoxData orientedBoundingBoxData) { }

	public OcclusionObject(OrientedBoundingBox orientedBoundingBox) { }

	public OcclusionObject(float3 position, quaternion rotation, float3 scale) { }

	public OcclusionObject(float3 position, quaternion rotation, float3 scale, float3 boundsSize) { }

	public float4x4 CalculateTRS() { }

	public bool Contains(float3 position) { }

	public Bounds GetBounds() { }

	private static float3 GetBoundsSize(quaternion rotation, float3 scale) { }

	private static quaternion NormalizeQuaternion(quaternion quaternion) { }

}

