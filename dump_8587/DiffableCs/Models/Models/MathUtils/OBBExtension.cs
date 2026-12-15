namespace Models.MathUtils;

[Extension]
public static class OBBExtension
{

	public static AABB CalculateRegionAabb(IReadOnlyList<OBB> region) { }

	public static OBB CalculateTriangleOBB(in Vector3 a, in Vector3 b, in Vector3 c, float thickness = 0,01) { }

	public static bool Intersects(in OBB obb1, in OBB obb2) { }

	public static bool IsPointInsideRegion(IReadOnlyList<OBB> region, Vector3 point) { }

	[Extension]
	public static IReadOnlyList<OBB> Transform(IReadOnlyList<OBB> obbs, Vector3 worldPosition, Quaternion worldOrientation) { }

	[Extension]
	public static OBB Transform(OBB obb, Vector3 worldPosition, Quaternion worldOrientation) { }

}

