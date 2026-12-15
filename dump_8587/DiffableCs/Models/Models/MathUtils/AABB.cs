namespace Models.MathUtils;

[BinarySerializable]
[IsReadOnly]
public struct AABB
{
	[CompilerGenerated]
	private readonly Vector3 <Min>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <Max>k__BackingField; //Field offset: 0xC

	public Vector3 Center
	{
		 get { } //Length: 208
	}

	public Vector3 Max
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 Min
	{
		[CompilerGenerated]
		 get { } //Length: 18
	}

	public Vector3 Size
	{
		 get { } //Length: 102
	}

	public AABB(Vector3 min, Vector3 max) { }

	public bool Contains(AABB other) { }

	public bool Contains(Vector3 point) { }

	public AABB Extend(float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

	public Vector3 get_Center() { }

	[CompilerGenerated]
	public Vector3 get_Max() { }

	[CompilerGenerated]
	public Vector3 get_Min() { }

	public Vector3 get_Size() { }

	public float GetPerimeter() { }

	public AABB GetUnion(AABB other) { }

	public bool Overlaps(AABB other) { }

	public bool Overlaps(float otherMinX, float otherMinY, float otherMinZ, float otherMaxX, float otherMaxY, float otherMaxZ) { }

}

