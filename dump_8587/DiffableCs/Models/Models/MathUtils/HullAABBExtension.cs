namespace Models.MathUtils;

public static class HullAABBExtension
{
	public const float BoundingBoxExtension = 0,001; //Field offset: 0x0

	public static AABB CalculateFastAABB(in Vector3 position, in Quaternion orientation, in HullShapeData hull) { }

	public static void CalculateLocalBoundingBox(int vertexCount, in ReadOnlySpan<float3>& vertices, out float3 localBoundingBoxPosition, out float3 localBoundingBoxSize) { }

}

