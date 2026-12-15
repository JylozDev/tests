namespace Models.Physics.Manifolds.Tests;

public static class BoxTerrainManifoldTest
{
	public const int MaxContactsCount = 24; //Field offset: 0x0
	public static readonly ManifoldTestDelegate<BoxTerrainManifoldTestInput> TestDelegate; //Field offset: 0x0

	private static BoxTerrainManifoldTest() { }

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, Single[] terrainHeightData, Byte[] terrainSurfaceTypeData, bool calculateSurfaceTypes, in Span<ManifoldPoint>& manifolds) { }

	private static int Test(in BoxTerrainManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) { }

}

