namespace Models.MathUtils;

public static class AABBExtension
{

	public static AABB CalculateBoxAABB(in Vector3 position, in Quaternion orientation, float width, float height, float length) { }

	public static void CalculateBoxAABB(in Vector3 position, in Quaternion orientation, float width, float height, float length, out float minX, out float minY, out float minZ, out float maxX, out float maxY, out float maxZ) { }

	public static AABB CalculateCapsuleAABB(in Vector3 position, in Quaternion orientation, float length, float radius) { }

	public static AABB CalculateFromOBB(in OBB obb) { }

}

