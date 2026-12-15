namespace Models.Physics.SphereCastTests;

public static class TerrainSphereCastTest
{

	private static void AddContactToResult(int aIndex, int bIndex, int cIndex, in Vector3 contactPosition, in Vector3 contactNormal, float contactDistance, TerrainSphereCastTestResult result) { }

	public static void ClearResult(TerrainSphereCastTestResult result) { }

	public static bool TestOnShortDistance(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, Single[] terrainHeightData, Byte[] terrainSurfaceTypeData, bool isHitCheckOnly, TerrainSphereCastTestResult result) { }

}

