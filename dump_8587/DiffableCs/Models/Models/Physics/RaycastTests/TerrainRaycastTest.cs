namespace Models.Physics.RaycastTests;

public static class TerrainRaycastTest
{
	private static readonly TerrainSpatialTreeQueryResult _raycastQueryResult; //Field offset: 0x0

	private static TerrainRaycastTest() { }

	public static bool Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, Single[] terrainHeightData, Single[] terrainSpatialTreeData, Byte[] terrainSurfaceTypeData, out Vector3 contactPosition, out Vector3 contactNormal, out int aIndex, out int bIndex, out int cIndex) { }

}

